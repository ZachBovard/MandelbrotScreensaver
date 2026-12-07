using System.Numerics;

namespace MandelbrotScreensaver;

// A color scheme: color = Base + Amplitude * cos(2π * (Frequency * t + Phase)).
internal sealed record Palette(string Name, Vector3 Base, Vector3 Amplitude, Vector3 Frequency, Vector3 Phase);

// A detailed spot on the edge of the set to zoom into.
internal sealed record Spot(string Name, double X, double Y);

internal sealed record Speed(string Name, double DoublingsPerSecond);

// Iteration budget: Start at the wide view, plus PerDoubling for each
// doubling of zoom, so deep zooms keep their edges sharp.
internal sealed record Detail(string Name, int Start, int PerDoubling);

// Everything the Settings dialog offers. The index of each entry is what is
// stored in the registry, so add new entries at the end.
internal static class Presets
{
    public static readonly Speed[] Speeds =
    [
        new("Slow (about 6 minutes per dive)",     0.035),
        new("Normal (about 3½ minutes per dive)",  0.055),
        new("Fast (about 2½ minutes per dive)",    0.085),
    ];

    public static readonly Detail[] Details =
    [
        new("Low (easiest on the graphics card)", 200, 50),    // ~200 → ~800
        new("Normal",                             300, 100),   // ~300 → ~1500
        new("High (sharpest deep edges)",         400, 170),   // ~400 → ~2440
    ];

    public static readonly Palette[] Palettes =
    [
        new("Twilight",
            new(0.08f, 0.07f, 0.15f), new(0.48f, 0.42f, 0.56f),
            new(1.00f, 0.82f, 0.68f), new(0.10f, 0.29f, 0.54f)),
        new("Ember",
            new(0.30f, 0.12f, 0.05f), new(0.55f, 0.38f, 0.22f),
            new(1.00f, 0.90f, 0.75f), new(0.00f, 0.08f, 0.18f)),
        new("Sea Glass",
            new(0.02f, 0.12f, 0.20f), new(0.30f, 0.42f, 0.45f),
            new(0.70f, 0.80f, 0.90f), new(0.55f, 0.40f, 0.25f)),
        new("Aurora",
            new(0.10f, 0.25f, 0.20f), new(0.35f, 0.55f, 0.40f),
            new(1.00f, 0.85f, 0.70f), new(0.65f, 0.30f, 0.15f)),
        new("Silver",
            new(0.30f, 0.30f, 0.32f), new(0.40f, 0.40f, 0.42f),
            new(1.00f, 1.00f, 1.00f), new(0.00f, 0.00f, 0.02f)),
        new("Neon",
            new(0.20f, 0.10f, 0.30f), new(0.60f, 0.55f, 0.60f),
            new(1.00f, 1.00f, 1.00f), new(0.80f, 0.10f, 0.45f)),
    ];

    // Known detailed spots. (A truly random point is usually plain black or
    // plain color, so it would be a boring zoom.)
    public static readonly Spot[] Spots =
    [
        new("Seahorse Valley",    -0.743643887037151,   0.131825904205330),
        new("Seahorse spiral",    -0.77568377,          0.13646737),
        new("Top spiral",         -0.16070135,          1.0375665),
        new("Dendrite branch",    -0.10109636384562,    0.95628651080914),
        new("Left-side spiral",   -1.25066,             0.02012),
        new("Lower filaments",     0.001643721971153,  -0.822467633298876),
        new("Right-side spirals",  0.3602404434376143, -0.6413130610648031),
    ];
}
