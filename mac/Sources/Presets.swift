// The same choices as Presets.cs on Windows. Keep the two in step.
import simd

struct Palette {
    let name: String
    let base, amplitude, frequency, phase: SIMD4<Float>   // w unused
}

struct Spot {
    let name: String
    let x, y: Double
}

struct Speed {
    let name: String
    let doublingsPerSecond: Double
}

struct Detail {
    let name: String
    let start, perDoubling: Int
}

enum Presets {
    static let speeds: [Speed] = [
        Speed(name: "Slow (about 6 minutes per dive)",    doublingsPerSecond: 0.035),
        Speed(name: "Normal (about 3½ minutes per dive)", doublingsPerSecond: 0.055),
        Speed(name: "Fast (about 2½ minutes per dive)",   doublingsPerSecond: 0.085),
    ]

    static let details: [Detail] = [
        Detail(name: "Low (easiest on the graphics card)", start: 200, perDoubling: 50),
        Detail(name: "Normal",                             start: 300, perDoubling: 100),
        Detail(name: "High (sharpest deep edges)",         start: 400, perDoubling: 170),
    ]

    static let palettes: [Palette] = [
        Palette(name: "Twilight",
                base: [0.08, 0.07, 0.15, 0], amplitude: [0.48, 0.42, 0.56, 0],
                frequency: [1.00, 0.82, 0.68, 0], phase: [0.10, 0.29, 0.54, 0]),
        Palette(name: "Ember",
                base: [0.30, 0.12, 0.05, 0], amplitude: [0.55, 0.38, 0.22, 0],
                frequency: [1.00, 0.90, 0.75, 0], phase: [0.00, 0.08, 0.18, 0]),
        Palette(name: "Sea Glass",
                base: [0.02, 0.12, 0.20, 0], amplitude: [0.30, 0.42, 0.45, 0],
                frequency: [0.70, 0.80, 0.90, 0], phase: [0.55, 0.40, 0.25, 0]),
        Palette(name: "Aurora",
                base: [0.10, 0.25, 0.20, 0], amplitude: [0.35, 0.55, 0.40, 0],
                frequency: [1.00, 0.85, 0.70, 0], phase: [0.65, 0.30, 0.15, 0]),
        Palette(name: "Silver",
                base: [0.30, 0.30, 0.32, 0], amplitude: [0.40, 0.40, 0.42, 0],
                frequency: [1.00, 1.00, 1.00, 0], phase: [0.00, 0.00, 0.02, 0]),
        Palette(name: "Neon",
                base: [0.20, 0.10, 0.30, 0], amplitude: [0.60, 0.55, 0.60, 0],
                frequency: [1.00, 1.00, 1.00, 0], phase: [0.80, 0.10, 0.45, 0]),
    ]

    static let spots: [Spot] = [
        Spot(name: "Seahorse Valley",    x: -0.743643887037151,  y:  0.131825904205330),
        Spot(name: "Seahorse spiral",    x: -0.77568377,         y:  0.13646737),
        Spot(name: "Top spiral",         x: -0.16070135,         y:  1.0375665),
        Spot(name: "Dendrite branch",    x: -0.10109636384562,   y:  0.95628651080914),
        Spot(name: "Left-side spiral",   x: -1.25066,            y:  0.02012),
        Spot(name: "Lower filaments",    x:  0.001643721971153,  y: -0.822467633298876),
        Spot(name: "Right-side spirals", x:  0.3602404434376143, y: -0.6413130610648031),
    ]
}
