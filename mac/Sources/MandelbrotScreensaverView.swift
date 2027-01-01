// The Mac screensaver. macOS makes one of these per display (plus a small
// one for the preview in System Settings) and calls animateOneFrame on a timer.
import ScreenSaver
import MetalKit
import QuartzCore

@objc(MandelbrotScreensaverView)
final class MandelbrotScreensaverView: ScreenSaverView, MTKViewDelegate {
    // One journey = journeyLength doublings of zoom, then it fades out and
    // starts again from the wide view.
    private static let journeyLength = 12.0

    // All displays dive into the same spot; picked once per start.
    private static var sharedSpot = Presets.spots[0]
    private static var sharedSpotPicked = 0.0

    private var metalView: MTKView?
    private var pipeline: MTLRenderPipelineState?
    private var queue: MTLCommandQueue?

    private var settings = Settings()
    private var spot = Presets.spots[0]
    private var startTime = CACurrentMediaTime()
    private var drawsBlack = false
    private var sheet: SettingsSheet?

    // macOS's own frame timer doesn't always fire when the screensaver starts
    // from the idle timer (it froze on one frame on macOS 27), so a timer of
    // our own also draws, at most once per frame between the two.
    private var frameTimer: Timer?
    private var lastDraw = 0.0

    override init?(frame: NSRect, isPreview: Bool) {
        super.init(frame: frame, isPreview: isPreview)
        animationTimeInterval = 1.0 / 60.0
        setUpMetal()

        // Since macOS 14 the screensaver process can keep running after it
        // is dismissed; stop drawing when macOS says it's stopping.
        DistributedNotificationCenter.default().addObserver(
            self, selector: #selector(screensaverWillStop),
            name: Notification.Name("com.apple.screensaver.willstop"), object: nil)
    }

    required init?(coder: NSCoder) {
        super.init(coder: coder)
        setUpMetal()
    }

    deinit {
        DistributedNotificationCenter.default().removeObserver(self)
    }

    private func setUpMetal() {
        guard let device = MTLCreateSystemDefaultDevice() else { return }

        let view = MTKView(frame: bounds, device: device)
        view.autoresizingMask = [.width, .height]
        view.colorPixelFormat = .bgra8Unorm
        view.isPaused = true                    // drawn from animateOneFrame
        view.enableSetNeedsDisplay = false
        view.delegate = self
        addSubview(view)

        do {
            let library = try device.makeLibrary(source: Shader.source, options: nil)
            let description = MTLRenderPipelineDescriptor()
            description.vertexFunction = library.makeFunction(name: "vertexMain")
            description.fragmentFunction = library.makeFunction(name: "fragmentMain")
            description.colorAttachments[0].pixelFormat = view.colorPixelFormat
            pipeline = try device.makeRenderPipelineState(descriptor: description)
            queue = device.makeCommandQueue()
            metalView = view
        } catch {
            NSLog("MandelbrotScreensaver: Metal setup failed: \(error)")
            view.removeFromSuperview()
        }
    }

    // MARK: - Start and stop

    override func startAnimation() {
        super.startAnimation()

        settings = Settings.load()
        startTime = CACurrentMediaTime()

        let now = Date().timeIntervalSince1970
        if now - Self.sharedSpotPicked > 2.0 {
            Self.sharedSpot = settings.spot >= 0
                ? Presets.spots[settings.spot]
                : Presets.spots.randomElement() ?? Presets.spots[0]
            Self.sharedSpotPicked = now
        }
        spot = Self.sharedSpot

        // "Main display only": every display but the main one stays black.
        let mainScreen = NSScreen.screens.first
        drawsBlack = settings.screens == .mainOnly && !isPreview
            && window?.screen != nil && window?.screen != mainScreen
        metalView?.isHidden = drawsBlack
        needsDisplay = true

        startFrameTimer()
        NSLog("MandelbrotScreensaver: start preview=%d black=%d", isPreview ? 1 : 0, drawsBlack ? 1 : 0)
    }

    override func stopAnimation() {
        super.stopAnimation()
        stopFrameTimer()
    }

    @objc private func screensaverWillStop() {
        NSLog("MandelbrotScreensaver: willstop preview=%d", isPreview ? 1 : 0)
        stopAnimation()
        metalView?.isHidden = true
    }

    private func startFrameTimer() {
        guard frameTimer == nil else { return }
        let timer = Timer(timeInterval: 1.0 / 60.0, repeats: true) { [weak self] _ in
            self?.drawFrame()
        }
        RunLoop.main.add(timer, forMode: .common)
        frameTimer = timer
    }

    private func stopFrameTimer() {
        frameTimer?.invalidate()
        frameTimer = nil
    }

    // MARK: - Drawing

    override func draw(_ rect: NSRect) {
        NSColor.black.setFill()
        bounds.fill()
    }

    override func animateOneFrame() {
        drawFrame()
    }

    private func drawFrame() {
        guard !drawsBlack, let view = metalView, !view.isHidden else { return }
        let now = CACurrentMediaTime()
        guard now - lastDraw > 0.012 else { return }   // already drawn this frame
        lastDraw = now
        view.draw()
    }

    func mtkView(_ view: MTKView, drawableSizeWillChange size: CGSize) {}

    func draw(in view: MTKView) {
        guard let pipeline, let queue,
              let pass = view.currentRenderPassDescriptor,
              let drawable = view.currentDrawable,
              let commands = queue.makeCommandBuffer(),
              let encoder = commands.makeRenderCommandEncoder(descriptor: pass)
        else { return }

        let elapsed = CACurrentMediaTime() - startTime
        let speed = Presets.speeds[settings.speed].doublingsPerSecond
        let detail = Presets.details[settings.detail]
        let palette = Presets.palettes[settings.colors]

        // Wrap in Double on the CPU so the zoom stays smooth no matter how
        // long the screensaver has been running.
        let journey = (elapsed * speed).truncatingRemainder(dividingBy: Self.journeyLength)

        // Deeper zoom needs more iterations to keep edges detailed.
        let maxIterations = detail.start + Int(journey * Double(detail.perDoubling))

        var uniforms = Uniforms(
            resolution: SIMD2(Float(view.drawableSize.width), Float(view.drawableSize.height)),
            time: Float(elapsed),
            journey: Float(journey),
            journeyLength: Float(Self.journeyLength),
            maxIterations: Int32(maxIterations),
            center: SIMD2(Float(spot.x), Float(spot.y)),
            paletteBase: palette.base,
            paletteAmplitude: palette.amplitude,
            paletteFrequency: palette.frequency,
            palettePhase: palette.phase)

        encoder.setRenderPipelineState(pipeline)
        encoder.setFragmentBytes(&uniforms, length: MemoryLayout<Uniforms>.stride, index: 0)
        encoder.drawPrimitives(type: .triangle, vertexStart: 0, vertexCount: 3)
        encoder.endEncoding()

        commands.present(drawable)
        commands.commit()
    }

    // MARK: - Settings sheet (System Settings → Screen Saver → Options…)

    override var hasConfigureSheet: Bool { true }

    override var configureSheet: NSWindow? {
        let sheet = SettingsSheet(settings: Settings.load())
        self.sheet = sheet
        return sheet.window
    }
}
