using Microsoft.Win32;

namespace MandelbrotScreensaver;

internal enum ScreenMode
{
    MainOnly = 0,     // fractal on the main monitor, other monitors black
    AllMonitors = 1,  // one fractal stretched across every monitor
}

// The choices from the Settings dialog, kept per user in
// HKEY_CURRENT_USER\Software\MandelbrotScreensaver.
internal sealed class Settings
{
    private const string KeyPath = @"Software\MandelbrotScreensaver";

    public ScreenMode Screens { get; set; } = ScreenMode.MainOnly;
    public int Speed { get; set; } = 1;    // index into Presets.Speeds
    public int Detail { get; set; } = 1;   // index into Presets.Details
    public int Colors { get; set; } = 0;   // index into Presets.Palettes
    public int Spot { get; set; } = -1;    // -1 = a random spot each time, else Presets.Spots

    public static Settings Load()
    {
        var settings = new Settings();

        try
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(KeyPath);

            if (key is null)
                return settings;

            settings.Screens = (ScreenMode)Clamp(Read(key, "Screens", 0), 0, 1);
            settings.Speed   = Clamp(Read(key, "Speed", 1), 0, Presets.Speeds.Length - 1);
            settings.Detail  = Clamp(Read(key, "Detail", 1), 0, Presets.Details.Length - 1);
            settings.Colors  = Clamp(Read(key, "Colors", 0), 0, Presets.Palettes.Length - 1);
            settings.Spot    = Clamp(Read(key, "Spot", -1), -1, Presets.Spots.Length - 1);
        }
        catch
        {
            // Settings that can't be read fall back to the defaults.
        }

        return settings;
    }

    public void Save()
    {
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(KeyPath);

        key.SetValue("Screens", (int)Screens, RegistryValueKind.DWord);
        key.SetValue("Speed", Speed, RegistryValueKind.DWord);
        key.SetValue("Detail", Detail, RegistryValueKind.DWord);
        key.SetValue("Colors", Colors, RegistryValueKind.DWord);
        key.SetValue("Spot", Spot, RegistryValueKind.DWord);
    }

    private static int Read(RegistryKey key, string name, int fallback) =>
        key.GetValue(name) is int value ? value : fallback;

    private static int Clamp(int value, int min, int max) =>
        Math.Min(Math.Max(value, min), max);
}
