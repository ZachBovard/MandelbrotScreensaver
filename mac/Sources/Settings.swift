// The choices from the Settings sheet, kept per user by macOS's
// screensaver defaults (the Mac version of the Windows registry key).
import ScreenSaver

enum ScreenMode: Int {
    case mainOnly = 0      // the fractal on the main display, other displays black
    case allDisplays = 1   // the fractal on every display
}

struct Settings {
    var screens = ScreenMode.mainOnly
    var speed = 1     // index into Presets.speeds
    var detail = 1    // index into Presets.details
    var colors = 0    // index into Presets.palettes
    var spot = -1     // -1 = a random spot each time, else Presets.spots

    private static var defaults: ScreenSaverDefaults? {
        let id = Bundle(for: MandelbrotScreensaverView.self).bundleIdentifier
            ?? "io.github.zachbovard.MandelbrotScreensaver"
        return ScreenSaverDefaults(forModuleWithName: id)
    }

    static func load() -> Settings {
        var settings = Settings()
        guard let d = defaults else { return settings }

        func read(_ key: String, _ fallback: Int, _ low: Int, _ high: Int) -> Int {
            guard d.object(forKey: key) != nil else { return fallback }
            return min(max(d.integer(forKey: key), low), high)
        }

        settings.screens = ScreenMode(rawValue: read("Screens", 0, 0, 1)) ?? .mainOnly
        settings.speed   = read("Speed", 1, 0, Presets.speeds.count - 1)
        settings.detail  = read("Detail", 1, 0, Presets.details.count - 1)
        settings.colors  = read("Colors", 0, 0, Presets.palettes.count - 1)
        settings.spot    = read("Spot", -1, -1, Presets.spots.count - 1)
        return settings
    }

    func save() {
        guard let d = Settings.defaults else { return }
        d.set(screens.rawValue, forKey: "Screens")
        d.set(speed, forKey: "Speed")
        d.set(detail, forKey: "Detail")
        d.set(colors, forKey: "Colors")
        d.set(spot, forKey: "Spot")
        d.synchronize()
    }
}
