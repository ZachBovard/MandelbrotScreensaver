using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using System.Windows.Forms;

namespace MandelbrotScreensaver;

internal static class Program
{
    // One journey = JourneyLength doublings of zoom, then it fades out and
    // starts again. How fast it goes is set in the Settings dialog.
    private const double JourneyLength = 12.0;

    // Ignore mouse jitter for the first second, then exit on a 15 px move.
    private const double MouseGraceSeconds = 1.0;
    private const float MouseMoveThreshold = 15f;

    private static Settings settings = new();
    private static double zoomSpeed;
    private static Detail detail = Presets.Details[1];
    private static Palette palette = Presets.Palettes[0];
    private static Spot zoomTarget = Presets.Spots[0];

    private static IWindow? window;
    private static GL? gl;
    private static IInputContext? input;

    private static uint shaderProgram;
    private static uint vertexArray;

    private static int resolutionLocation;
    private static int originLocation;
    private static int timeLocation;
    private static int journeyLocation;
    private static int journeyLengthLocation;
    private static int maxIterationsLocation;
    private static int centerLocation;
    private static int paletteBaseLocation;
    private static int paletteAmplitudeLocation;
    private static int paletteFrequencyLocation;
    private static int palettePhaseLocation;

    // In "main monitor only" mode the OpenGL window covers just the main
    // monitor and the others get plain black windows, so OpenGL never
    // touches screens on a USB (DisplayLink) dock.
    private static System.Drawing.Rectangle screenBounds;
    private static readonly List<Form> blankForms = [];

    private static double startTime;
    private static System.Drawing.Point initialMouse;
    private static bool initialMouseSet;

    [STAThread]
    private static void Main(string[] args)
    {
        // Hint for NVIDIA Optimus laptops: a program that loads NVIDIA's API
        // library before creating its OpenGL window gets the GeForce instead
        // of the Intel chip. On PCs without NVIDIA this fails quietly.
        System.Runtime.InteropServices.NativeLibrary.TryLoad("nvapi64.dll", out _);

        // Must run before reading screen sizes, or the window won't cover
        // the screen when Windows display scaling is above 100%.
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

        // Windows passes /s (run), /c (settings, sometimes /c:1234) or
        // /p 1234 (the little preview). No argument means settings.
        string option = args.Length > 0
            ? args[0].Trim().ToLowerInvariant().Replace('-', '/')
            : "/c";

        settings = Settings.Load();

        if (option.StartsWith("/c"))
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using var form = new SettingsForm(settings);

            // Screen Saver Settings passes its own window as /c:1234 (or
            // "/c 1234"). Owning the dialog by that window keeps it in front
            // of it, instead of opening behind where it has to be found.
            nint owner = ParseWindowHandle(args, option);

            DialogResult result = owner != 0
                ? form.ShowDialog(new WindowHandle(owner))
                : form.ShowDialog();

            if (result == DialogResult.OK)
                form.Result.Save();

            return;
        }

        // The preview in Screen Saver Settings isn't drawn. Anything other
        // than /s must not open a full-screen window.
        if (!option.StartsWith("/s"))
            return;

        zoomSpeed = Presets.Speeds[settings.Speed].DoublingsPerSecond;
        detail = Presets.Details[settings.Detail];
        palette = Presets.Palettes[settings.Colors];
        zoomTarget = settings.Spot >= 0
            ? Presets.Spots[settings.Spot]
            : Presets.Spots[Random.Shared.Next(Presets.Spots.Length)];

        screenBounds = settings.Screens == ScreenMode.AllMonitors
            ? SystemInformation.VirtualScreen
            : Screen.PrimaryScreen?.Bounds ?? SystemInformation.VirtualScreen;

        WindowOptions options = WindowOptions.Default;
        options.Title = "Mandelbrot Screensaver";
        options.Size = new Vector2D<int>(screenBounds.Width, screenBounds.Height);
        options.Position = new Vector2D<int>(screenBounds.X, screenBounds.Y);
        options.WindowBorder = WindowBorder.Hidden;
        options.WindowState = WindowState.Normal;
        options.VSync = true;
        options.ShouldSwapAutomatically = true;
        options.API = new GraphicsAPI(
            ContextAPI.OpenGL,
            ContextProfile.Core,
            ContextFlags.Default,
            new APIVersion(3, 3));

        window = Window.Create(options);

        window.Load += OnLoad;
        window.Render += OnRender;
        window.Closing += OnClosing;

        window.Run();
        window.Dispose();
    }

    private static void OnLoad()
    {
        if (window is null)
            return;

        IWindow w = window;

        gl = GL.GetApi(w);
        startTime = w.Time;

        input = w.CreateInput();

        foreach (IKeyboard keyboard in input.Keyboards)
        {
            keyboard.KeyDown += (_, _, _) => w.Close();
        }

        foreach (IMouse mouse in input.Mice)
        {
            mouse.Cursor.CursorMode = CursorMode.Hidden;
            mouse.MouseDown += (_, _) => w.Close();
            mouse.Scroll += (_, _) => w.Close();
        }

        // Black out every monitor the fractal window doesn't cover, with a
        // plain window (no OpenGL). In "all monitors" mode there are none.
        foreach (Screen screen in Screen.AllScreens)
        {
            if (screenBounds.Contains(screen.Bounds))
                continue;

            var blank = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                Bounds = screen.Bounds,
                BackColor = System.Drawing.Color.Black,
                ShowInTaskbar = false,
                TopMost = true
            };

            blank.KeyDown += (_, _) => w.Close();
            blank.MouseDown += (_, _) => w.Close();
            blank.Show();

            blankForms.Add(blank);
        }

        System.Windows.Forms.Cursor.Hide();

        const string vertexShaderSource = """
            #version 330 core

            const vec2 vertices[3] = vec2[](
                vec2(-1.0, -1.0),
                vec2( 3.0, -1.0),
                vec2(-1.0,  3.0)
            );

            void main()
            {
                gl_Position = vec4(vertices[gl_VertexID], 0.0, 1.0);
            }
            """;

        const string fragmentShaderSource = """
            #version 330 core

            out vec4 FragColor;

            uniform vec2  uResolution;     // size of the drawing area
            uniform vec2  uOrigin;         // its bottom-left corner in window pixels
            uniform float uTime;
            uniform float uJourney;        // 0 .. uJourneyLength, computed on CPU in double
            uniform float uJourneyLength;
            uniform int   uMaxIterations;  // grows with zoom depth
            uniform vec2  uCenter;         // the spot being zoomed into

            // The color scheme chosen in Settings.
            uniform vec3  uPaletteBase;
            uniform vec3  uPaletteAmplitude;
            uniform vec3  uPaletteFrequency;
            uniform vec3  uPalettePhase;

            const float LOG2 = 0.69314718056;

            vec3 palette(float value)
            {
                return uPaletteBase + uPaletteAmplitude *
                    cos(6.28318530718 * (uPaletteFrequency * value + uPalettePhase));
            }

            // Smooth (fractional) escape count, or -1.0 for points inside the set.
            float calculateMandelbrot(vec2 c)
            {
                vec2 z = vec2(0.0);

                for (int i = 0; i < uMaxIterations; i++)
                {
                    float xx = z.x * z.x;
                    float yy = z.y * z.y;

                    if (xx + yy > 256.0)
                    {
                        float logMagnitude = 0.5 * log(xx + yy);
                        float correction = log(logMagnitude / LOG2) / LOG2;
                        return float(i) + 1.0 - correction;
                    }

                    z = vec2(xx - yy + c.x, 2.0 * z.x * z.y + c.y);
                }

                return -1.0;
            }

            vec3 renderFractal(vec2 coordinate)
            {
                vec2 uv = (2.0 * coordinate - uResolution) / uResolution.y;

                float zoom = exp2(1.0 + uJourney);

                vec2 drift = vec2(
                    sin(uTime * 0.035),
                    cos(uTime * 0.029)
                ) * (0.008 / zoom);

                vec2 fractalCoordinate = uCenter + drift + uv * (1.7 / zoom);

                float iterations = calculateMandelbrot(fractalCoordinate);

                if (iterations < 0.0)
                    return vec3(0.0015, 0.0020, 0.0070);

                float colorPosition = iterations * 0.018 + uTime * 0.0025;

                vec3 color = mix(
                    palette(colorPosition),
                    palette(colorPosition * 0.62 + 0.25),
                    0.25);

                color *= 0.86 + 0.14 * sin(iterations * 0.27);       // fine banding
                color *= 0.92 + 0.55 * exp(-iterations * 0.025);     // edge glow

                return color;
            }

            void main()
            {
                vec2 coordinate = gl_FragCoord.xy - uOrigin;

                vec3 color = renderFractal(coordinate);

                vec2 screenPosition =
                    (2.0 * coordinate - uResolution) / uResolution.y;

                float vignette = 1.0 - 0.11 * dot(screenPosition, screenPosition);
                color *= clamp(vignette, 0.45, 1.0);

                color = color / (1.0 + color);                       // tone map
                color = pow(max(color, vec3(0.0)), vec3(0.82));

                // Fade to black at the end of each journey and back in at the
                // start, instead of snapping from deep zoom to wide view.
                float fadeIn  = smoothstep(0.0, 0.3, uJourney);
                float fadeOut = 1.0 - smoothstep(uJourneyLength - 0.3, uJourneyLength, uJourney);
                color *= fadeIn * fadeOut;

                FragColor = vec4(color, 1.0);
            }
            """;

        uint vertexShader = CompileShader(ShaderType.VertexShader, vertexShaderSource);
        uint fragmentShader = CompileShader(ShaderType.FragmentShader, fragmentShaderSource);

        shaderProgram = gl.CreateProgram();

        gl.AttachShader(shaderProgram, vertexShader);
        gl.AttachShader(shaderProgram, fragmentShader);
        gl.LinkProgram(shaderProgram);

        gl.GetProgram(shaderProgram, ProgramPropertyARB.LinkStatus, out int linkStatus);

        if (linkStatus == 0)
        {
            throw new Exception(
                "Shader link error:\n" + gl.GetProgramInfoLog(shaderProgram));
        }

        gl.DetachShader(shaderProgram, vertexShader);
        gl.DetachShader(shaderProgram, fragmentShader);
        gl.DeleteShader(vertexShader);
        gl.DeleteShader(fragmentShader);

        // Look these up once instead of every frame.
        resolutionLocation       = gl.GetUniformLocation(shaderProgram, "uResolution");
        originLocation           = gl.GetUniformLocation(shaderProgram, "uOrigin");
        timeLocation             = gl.GetUniformLocation(shaderProgram, "uTime");
        journeyLocation          = gl.GetUniformLocation(shaderProgram, "uJourney");
        journeyLengthLocation    = gl.GetUniformLocation(shaderProgram, "uJourneyLength");
        maxIterationsLocation    = gl.GetUniformLocation(shaderProgram, "uMaxIterations");
        centerLocation           = gl.GetUniformLocation(shaderProgram, "uCenter");
        paletteBaseLocation      = gl.GetUniformLocation(shaderProgram, "uPaletteBase");
        paletteAmplitudeLocation = gl.GetUniformLocation(shaderProgram, "uPaletteAmplitude");
        paletteFrequencyLocation = gl.GetUniformLocation(shaderProgram, "uPaletteFrequency");
        palettePhaseLocation     = gl.GetUniformLocation(shaderProgram, "uPalettePhase");

        vertexArray = gl.GenVertexArray();
        gl.BindVertexArray(vertexArray);

        gl.ClearColor(0f, 0f, 0f, 1f);
    }

    private static void OnRender(double deltaTime)
    {
        if (window is null || gl is null || shaderProgram == 0)
            return;

        // Exit on a real mouse move anywhere, on any monitor. During the
        // grace period keep re-anchoring, so the jitter from the
        // screensaver starting is absorbed.
        System.Drawing.Point mouse = System.Windows.Forms.Cursor.Position;

        if (!initialMouseSet || window.Time - startTime < MouseGraceSeconds)
        {
            initialMouse = mouse;
            initialMouseSet = true;
        }
        else
        {
            int dx = mouse.X - initialMouse.X;
            int dy = mouse.Y - initialMouse.Y;

            if (dx * dx + dy * dy > MouseMoveThreshold * MouseMoveThreshold)
            {
                window.Close();
                return;
            }
        }

        Vector2D<int> framebuffer = window.FramebufferSize;

        if (framebuffer.X <= 0 || framebuffer.Y <= 0)
            return;

        // Draw across the whole window.
        int areaX = 0;
        int areaY = 0;
        int areaWidth = framebuffer.X;
        int areaHeight = framebuffer.Y;

        double elapsed = window.Time - startTime;

        // Wrap in double on the CPU so the zoom stays smooth no matter how
        // long the screensaver has been running.
        double journey = (elapsed * zoomSpeed) % JourneyLength;

        // Deeper zoom needs more iterations to keep edges detailed.
        int maxIterations = detail.Start + (int)(journey * detail.PerDoubling);

        gl.Viewport(areaX, areaY, (uint)areaWidth, (uint)areaHeight);

        gl.UseProgram(shaderProgram);
        gl.BindVertexArray(vertexArray);

        gl.Uniform2(resolutionLocation, (float)areaWidth, (float)areaHeight);
        gl.Uniform2(originLocation, (float)areaX, (float)areaY);
        gl.Uniform1(timeLocation, (float)elapsed);
        gl.Uniform1(journeyLocation, (float)journey);
        gl.Uniform1(journeyLengthLocation, (float)JourneyLength);
        gl.Uniform1(maxIterationsLocation, maxIterations);
        gl.Uniform2(centerLocation, (float)zoomTarget.X, (float)zoomTarget.Y);

        gl.Uniform3(paletteBaseLocation, palette.Base.X, palette.Base.Y, palette.Base.Z);
        gl.Uniform3(paletteAmplitudeLocation, palette.Amplitude.X, palette.Amplitude.Y, palette.Amplitude.Z);
        gl.Uniform3(paletteFrequencyLocation, palette.Frequency.X, palette.Frequency.Y, palette.Frequency.Z);
        gl.Uniform3(palettePhaseLocation, palette.Phase.X, palette.Phase.Y, palette.Phase.Z);

        gl.DrawArrays(PrimitiveType.Triangles, 0, 3);
    }

    private static uint CompileShader(ShaderType type, string source)
    {
        if (gl is null)
            throw new InvalidOperationException();

        uint shader = gl.CreateShader(type);

        gl.ShaderSource(shader, source);
        gl.CompileShader(shader);

        gl.GetShader(shader, ShaderParameterName.CompileStatus, out int compileStatus);

        if (compileStatus == 0)
        {
            string log = gl.GetShaderInfoLog(shader);
            gl.DeleteShader(shader);

            throw new Exception("Shader compilation error:\n" + log);
        }

        return shader;
    }

    private static void OnClosing()
    {
        if (gl is not null)
        {
            if (vertexArray != 0)
                gl.DeleteVertexArray(vertexArray);

            if (shaderProgram != 0)
                gl.DeleteProgram(shaderProgram);
        }

        foreach (Form blank in blankForms)
            blank.Close();

        System.Windows.Forms.Cursor.Show();

        input?.Dispose();
    }

    // The window handle after /c, as "/c:1234" or "/c 1234"; 0 if none.
    private static nint ParseWindowHandle(string[] args, string option)
    {
        string text = option.Length > 3 && option[2] == ':'
            ? option[3..]
            : args.Length > 1 ? args[1] : "";

        return long.TryParse(text, out long value) ? (nint)value : 0;
    }

    // Lets a raw window handle from Windows be a dialog's owner.
    private sealed class WindowHandle(nint handle) : IWin32Window
    {
        public nint Handle { get; } = handle;
    }
}
