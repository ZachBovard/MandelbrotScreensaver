// The Windows GLSL shader (Program.cs) ported to Metal. Compiled at run time
// from this text, so building needs no Metal tools beyond swiftc.

// Must match `Uniforms` in the shader below, field for field.
struct Uniforms {
    var resolution: SIMD2<Float>     // drawing area in pixels
    var time: Float
    var journey: Float               // 0 ..< journeyLength, computed on the CPU in Double
    var journeyLength: Float
    var maxIterations: Int32         // grows with zoom depth
    var center: SIMD2<Float>         // the spot being zoomed into
    var paletteBase: SIMD4<Float>
    var paletteAmplitude: SIMD4<Float>
    var paletteFrequency: SIMD4<Float>
    var palettePhase: SIMD4<Float>
}

enum Shader {
    static let source = """
    #include <metal_stdlib>
    using namespace metal;

    struct Uniforms {
        float2 resolution;
        float  time;
        float  journey;
        float  journeyLength;
        int    maxIterations;
        float2 center;
        float4 paletteBase;
        float4 paletteAmplitude;
        float4 paletteFrequency;
        float4 palettePhase;
    };

    struct VertexOut { float4 position [[position]]; };

    // One triangle that covers the whole view.
    vertex VertexOut vertexMain(uint id [[vertex_id]])
    {
        const float2 vertices[3] = { float2(-1, -1), float2(3, -1), float2(-1, 3) };
        VertexOut out;
        out.position = float4(vertices[id], 0, 1);
        return out;
    }

    constant float LOG2 = 0.69314718056;

    static float3 palette(float value, constant Uniforms& u)
    {
        return u.paletteBase.xyz + u.paletteAmplitude.xyz *
            cos(6.28318530718 * (u.paletteFrequency.xyz * value + u.palettePhase.xyz));
    }

    // Smooth (fractional) escape count, or -1 for points inside the set.
    static float calculateMandelbrot(float2 c, int maxIterations)
    {
        float2 z = float2(0.0);

        for (int i = 0; i < maxIterations; i++)
        {
            float xx = z.x * z.x;
            float yy = z.y * z.y;

            if (xx + yy > 256.0)
            {
                float logMagnitude = 0.5 * log(xx + yy);
                float correction = log(logMagnitude / LOG2) / LOG2;
                return float(i) + 1.0 - correction;
            }

            z = float2(xx - yy + c.x, 2.0 * z.x * z.y + c.y);
        }

        return -1.0;
    }

    static float3 renderFractal(float2 coordinate, constant Uniforms& u)
    {
        float2 uv = (2.0 * coordinate - u.resolution) / u.resolution.y;

        float zoom = exp2(1.0 + u.journey);

        float2 drift = float2(sin(u.time * 0.035), cos(u.time * 0.029)) * (0.008 / zoom);

        float2 fractalCoordinate = u.center + drift + uv * (1.7 / zoom);

        float iterations = calculateMandelbrot(fractalCoordinate, u.maxIterations);

        if (iterations < 0.0)
            return float3(0.0015, 0.0020, 0.0070);

        float colorPosition = iterations * 0.018 + u.time * 0.0025;

        float3 color = mix(palette(colorPosition, u),
                           palette(colorPosition * 0.62 + 0.25, u),
                           0.25);

        color *= 0.86 + 0.14 * sin(iterations * 0.27);       // fine banding
        color *= 0.92 + 0.55 * exp(-iterations * 0.025);     // edge glow

        return color;
    }

    fragment float4 fragmentMain(VertexOut in [[stage_in]], constant Uniforms& u [[buffer(0)]])
    {
        // Metal counts pixels from the top; OpenGL (and the Windows version)
        // from the bottom. Flip so the image isn't upside down.
        float2 coordinate = float2(in.position.x, u.resolution.y - in.position.y);

        float3 color = renderFractal(coordinate, u);

        float2 screenPosition = (2.0 * coordinate - u.resolution) / u.resolution.y;

        float vignette = 1.0 - 0.11 * dot(screenPosition, screenPosition);
        color *= clamp(vignette, 0.45, 1.0);

        color = color / (1.0 + color);                       // tone map
        color = pow(max(color, float3(0.0)), float3(0.82));

        // Fade to black at the end of each journey and back in at the start.
        float fadeIn  = smoothstep(0.0, 0.3, u.journey);
        float fadeOut = 1.0 - smoothstep(u.journeyLength - 0.3, u.journeyLength, u.journey);
        color *= fadeIn * fadeOut;

        return float4(color, 1.0);
    }
    """
}
