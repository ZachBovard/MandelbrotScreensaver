// The Options sheet: the same five choices as the Windows Settings dialog.
import AppKit

final class SettingsSheet: NSObject {
    let window: NSWindow

    private let screens = NSPopUpButton()
    private let speed = NSPopUpButton()
    private let detail = NSPopUpButton()
    private let colors = NSPopUpButton()
    private let spot = NSPopUpButton()

    init(settings: Settings) {
        window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 480, height: 260),
                          styleMask: [.titled], backing: .buffered, defer: false)
        super.init()

        window.title = Strings.t("Mandelbrot Screensaver Settings")

        screens.addItems(withTitles: [Strings.t("Main monitor only (others go black)"),
                                      Strings.t("All monitors")])
        speed.addItems(withTitles: Presets.speeds.map { Strings.t($0.name) })
        detail.addItems(withTitles: Presets.details.map { Strings.t($0.name) })
        colors.addItems(withTitles: Presets.palettes.map { Strings.t($0.name) })
        spot.addItems(withTitles: [Strings.t("A random spot each time")]
                      + Presets.spots.map { Strings.t($0.name) })

        let grid = NSGridView(views: [
            [label("Screens:"), screens],
            [label("Zoom speed:"), speed],
            [label("Detail:"), detail],
            [label("Colors:"), colors],
            [label("Zoom into:"), spot],
        ])
        grid.column(at: 0).xPlacement = .trailing
        grid.rowSpacing = 8
        grid.columnSpacing = 10

        let link = NSButton(title: "github.com/ZachBovard/MandelbrotScreensaver",
                            target: self, action: #selector(openRepo))
        link.isBordered = false
        link.contentTintColor = .linkColor

        let defaults = NSButton(title: Strings.t("Defaults"), target: self, action: #selector(useDefaults))
        let cancel = NSButton(title: Strings.t("Cancel"), target: self, action: #selector(cancel))
        cancel.keyEquivalent = "\u{1b}"
        let ok = NSButton(title: Strings.t("OK"), target: self, action: #selector(save))
        ok.keyEquivalent = "\r"

        let buttons = NSStackView(views: [defaults, NSView(), cancel, ok])
        buttons.orientation = .horizontal

        let stack = NSStackView(views: [grid, link, buttons])
        stack.orientation = .vertical
        stack.alignment = .leading
        stack.spacing = 14
        stack.edgeInsets = NSEdgeInsets(top: 20, left: 20, bottom: 20, right: 20)
        stack.translatesAutoresizingMaskIntoConstraints = false
        buttons.widthAnchor.constraint(equalTo: grid.widthAnchor).isActive = true

        let content = NSView()
        content.addSubview(stack)
        NSLayoutConstraint.activate([
            stack.leadingAnchor.constraint(equalTo: content.leadingAnchor),
            stack.trailingAnchor.constraint(equalTo: content.trailingAnchor),
            stack.topAnchor.constraint(equalTo: content.topAnchor),
            stack.bottomAnchor.constraint(equalTo: content.bottomAnchor),
        ])
        window.contentView = content

        show(settings)
    }

    private func label(_ english: String) -> NSTextField {
        NSTextField(labelWithString: Strings.t(english))
    }

    private func show(_ settings: Settings) {
        screens.selectItem(at: settings.screens.rawValue)
        speed.selectItem(at: settings.speed)
        detail.selectItem(at: settings.detail)
        colors.selectItem(at: settings.colors)
        spot.selectItem(at: settings.spot + 1)   // first entry is "random" = -1
    }

    @objc private func useDefaults() { show(Settings()) }

    @objc private func openRepo() {
        if let url = URL(string: "https://github.com/ZachBovard/MandelbrotScreensaver") {
            NSWorkspace.shared.open(url)
        }
    }

    @objc private func save() {
        var settings = Settings()
        settings.screens = ScreenMode(rawValue: screens.indexOfSelectedItem) ?? .mainOnly
        settings.speed = speed.indexOfSelectedItem
        settings.detail = detail.indexOfSelectedItem
        settings.colors = colors.indexOfSelectedItem
        settings.spot = spot.indexOfSelectedItem - 1
        settings.save()
        close()
    }

    @objc private func cancel() { close() }

    private func close() {
        if let parent = window.sheetParent {
            parent.endSheet(window)
        } else {
            window.close()
        }
    }
}
