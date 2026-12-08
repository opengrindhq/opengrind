namespace OpenGrind.App;

/// The orb's HLSL shader, compiled from source when the first orb is drawn (`SamOrbRenderer`): the Mac's Metal shader (SamOrbShader.swift)
/// line for line, with the same uniforms in the same layout, so one picture is drawn by both.
///
/// Source rather than a compiled file, as on the Mac: `d3dcompiler_47.dll` ships with Windows, and the Mac build tools can't make a shader
/// for Windows. The differences are only the language's: `mix` is `lerp`, `fract` is `frac`, a matrix is written out, `in` and `out` are
/// keywords (`pos`, `outer`), and a single value is cast to a vector instead of passed to its constructor.
///
/// One pixel shader draws everything: the sphere (a softly deformed outline, light flowing inside it through domain-warped simplex noise,
/// shading as on a glassy ball), the halo, and the ripples. Output is premultiplied alpha over a clear canvas, so it sits on any panel.
public static class SamOrbShader
{
    public const string VertexEntry = "orbVertex";
    public const string FragmentEntry = "orbFragment";

    public const string Source = """
    struct OrbUniforms {
        float2 resolution;
        float radius;
        float scale;
        float flow;
        float wobble;
        float deform;
        float glow;
        float hue;
        float gather;
        float swirl;
        float ripple;
        float ripplePhase;
        float brightness;
        float dark;
        float aura;
        float level;
        float pulse;
        // The colour theme's orb (sRGB; alpha unused): deep for this appearance, the body,
        // a middle tone between body and highlight, the highlight, and a pale ice.
        float4 deep;
        float4 body;
        float4 middle;
        float4 highlight;
        float4 ice;
    };

    cbuffer Uniforms : register(b0) { OrbUniforms u; };

    float4 orbVertex(uint vid : SV_VertexID) : SV_Position {
        float2 p = float2((float)((vid << 1) & 2), (float)(vid & 2));
        return float4(p * 2.0 - 1.0, 0.0, 1.0);
    }

    // Simplex noise in 3D (Ashima Arts / Stefan Gustavson, MIT).
    float3 mod289(float3 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
    float4 mod289(float4 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
    float4 permute(float4 x) { return mod289(((x * 34.0) + 10.0) * x); }
    float4 taylorInvSqrt(float4 r) { return 1.79284291400159 - 0.85373472095314 * r; }

    float snoise(float3 v) {
        const float2 C = float2(1.0 / 6.0, 1.0 / 3.0);
        const float4 D = float4(0.0, 0.5, 1.0, 2.0);
        float3 i = floor(v + dot(v, C.yyy));
        float3 x0 = v - i + dot(i, C.xxx);
        float3 g = step(x0.yzx, x0.xyz);
        float3 l = 1.0 - g;
        float3 i1 = min(g.xyz, l.zxy);
        float3 i2 = max(g.xyz, l.zxy);
        float3 x1 = x0 - i1 + C.xxx;
        float3 x2 = x0 - i2 + C.yyy;
        float3 x3 = x0 - D.yyy;
        i = mod289(i);
        float4 p = permute(permute(permute(i.z + float4(0.0, i1.z, i2.z, 1.0))
                  + i.y + float4(0.0, i1.y, i2.y, 1.0)) + i.x + float4(0.0, i1.x, i2.x, 1.0));
        float n_ = 0.142857142857;
        float3 ns = n_ * D.wyz - D.xzx;
        float4 j = p - 49.0 * floor(p * ns.z * ns.z);
        float4 x_ = floor(j * ns.z);
        float4 y_ = floor(j - 7.0 * x_);
        float4 x = x_ * ns.x + ns.yyyy;
        float4 y = y_ * ns.x + ns.yyyy;
        float4 h = 1.0 - abs(x) - abs(y);
        float4 b0 = float4(x.xy, y.xy);
        float4 b1 = float4(x.zw, y.zw);
        float4 s0 = floor(b0) * 2.0 + 1.0;
        float4 s1 = floor(b1) * 2.0 + 1.0;
        float4 sh = -step(h, (float4)0.0);
        float4 a0 = b0.xzyw + s0.xzyw * sh.xxyy;
        float4 a1 = b1.xzyw + s1.xzyw * sh.zzww;
        float3 p0 = float3(a0.xy, h.x);
        float3 p1 = float3(a0.zw, h.y);
        float3 p2 = float3(a1.xy, h.z);
        float3 p3 = float3(a1.zw, h.w);
        float4 nrm = taylorInvSqrt(float4(dot(p0, p0), dot(p1, p1), dot(p2, p2), dot(p3, p3)));
        p0 *= nrm.x; p1 *= nrm.y; p2 *= nrm.z; p3 *= nrm.w;
        float4 m = max(0.5 - float4(dot(x0, x0), dot(x1, x1), dot(x2, x2), dot(x3, x3)), 0.0);
        m = m * m;
        return 105.0 * dot(m * m, float4(dot(p0, x0), dot(p1, x1), dot(p2, x2), dot(p3, x3)));
    }

    // Metal's float2x2(float2(c, s), float2(-s, c)) times a vector, columns as written.
    float2 rotate(float a, float2 q) {
        float c = cos(a), s = sin(a);
        return float2(c * q.x - s * q.y, s * q.x + c * q.y);
    }

    // A soft pool of light: a gaussian round `c` of radius `rho`.
    float pool(float2 q, float2 c, float rho) {
        float2 d = q - c;
        return exp(-dot(d, d) / (rho * rho));
    }

    // Screen blend: light added the way light adds, never past white.
    float3 screen(float3 base, float3 light) {
        return 1.0 - (1.0 - base) * (1.0 - clamp(light, 0.0, 1.0));
    }

    float4 orbFragment(float4 pos : SV_Position) : SV_Target {
        float halfSide = 0.5 * min(u.resolution.x, u.resolution.y);
        float2 p = (pos.xy - 0.5 * u.resolution) / halfSide;
        p.y = -p.y;
        float px = 1.0 / halfSide;
        float r = length(p);
        float R = u.radius * u.scale;
        bool dark = u.dark > 0.5;

        // The colour theme's orb (sRGB). The names are Indigo's (indigo into cyan, a violet
        // between them, a pale ice for the brightest light); another theme brings its own.
        const float3 deepColor = u.deep.rgb;
        const float3 indigo = u.body.rgb;
        const float3 violet = u.middle.rgb;
        const float3 cyan   = u.highlight.rgb;
        const float3 ice    = u.ice.rgb;

        // The outline: a circle moved by slow, broad noise round its rim.
        float2 dir = float2(1.0, 0.0);
        if (r > 1e-4) dir = p / r;
        float n1 = snoise(float3(dir * 0.65, u.wobble));
        float n2 = snoise(float3(dir * 1.2 + 7.3, u.wobble * 1.31 + 4.0));
        float edge = R * (1.0 + u.deform * (0.8 * n1 + 0.2 * n2));
        float d = r - edge;
        float body = 1.0 - smoothstep(-px, px, d);

        // Inside: q on the unit disc, z the height of a sphere above it.
        float2 q = p / max(edge, 1e-4);
        float qr = min(length(q), 1.0);
        float z = sqrt(max(1.0 - qr * qr, 0.0));
        // Thinking twists the inside round the middle and turns it.
        float twist = u.swirl + u.gather * 2.0 * (1.0 - qr) * (1.0 - qr);
        float2 tq = rotate(twist, q);
        // A lens: light near the rim is seen at a slant and crowds together.
        float2 lq = tq * (1.0 + 0.35 * (1.0 - z));
        // A broad, slow warp, so the pools are fluid shapes rather than discs.
        float3 s = float3(lq * 0.9, u.flow * 0.6);
        float2 wq = lq + 0.26 * float2(snoise(s), snoise(s + float3(5.2, 1.3, 2.7)));

        // The body: deep at the rim and below, indigo where it faces us; the brand's
        // diagonal, indigo top left into cyan bottom right, faintly through it.
        float3 col = lerp(deepColor, indigo * (dark ? 0.82 : 0.92), smoothstep(0.0, 1.0, z) * 0.8);
        float diagonal = clamp(0.5 + 0.5 * (q.x - q.y) * 0.7, 0.0, 1.0);
        col = lerp(col, lerp(violet * 0.7, cyan * 0.75, diagonal), 0.22 * z);

        // Pools of light on slow orbits; thinking draws them in.
        float f = u.flow;
        float pull = 1.0 - 0.7 * u.gather;
        float2 c1 = pull * 0.44 * float2(sin(f * 0.83 + 0.6), cos(f * 0.61 + 2.1));
        float2 c2 = pull * 0.42 * float2(sin(f * 0.57 + 3.9), cos(f * 0.79 + 0.4));
        float2 c3 = pull * 0.30 * float2(sin(-f * 1.07 + 1.8), cos(f * 0.93 + 4.6));
        float grow = 1.0 + 0.22 * u.level;
        float a1 = pool(wq, c1, 0.52 * grow);
        float a2 = pool(wq, c2, 0.48 * grow);
        float a3 = pool(wq, c3, 0.26 * grow);
        // On a white panel the light inside has to carry further to read as light.
        float lighting = (0.5 + 0.5 * u.brightness) * (dark ? 1.0 : 1.15);
        col += cyan * a1 * (0.30 + 0.5 * u.hue) * lighting;
        col += violet * a2 * (0.50 - 0.25 * u.hue) * lighting;
        col = screen(col, ice * a3 * (0.14 + 0.24 * u.level) * lighting);
        // A filament of liquid light where the flow folds over.
        float fold = snoise(float3(wq * 1.1 + 2.0, f * 0.45 + 11.0));
        col += lerp(cyan, ice, 0.4) * exp(-fold * fold * 18.0) * (0.10 + 0.14 * u.level + 0.08 * u.hue) * z * lighting;
        // Thinking: light gathered into a slowly pulsing core.
        float core = exp(-qr * qr * (4.5 - 1.5 * u.pulse));
        col = screen(col, lerp(violet, ice, 0.55) * core * u.gather * (0.38 + 0.22 * u.pulse));

        // Shading: a fresnel rim of light, a soft highlight, the underside in shade.
        float fresnel = pow(1.0 - z, 2.6);
        col = screen(col, lerp(indigo, cyan, 0.35 + 0.55 * u.hue) * fresnel * (0.45 + 0.4 * u.glow));
        float2 hl = q - float2(-0.34, 0.42);
        col = screen(col, ice * exp(-dot(hl, hl) * 6.0) * (dark ? 0.18 : 0.24));
        col *= lerp(0.78, 1.0, smoothstep(-1.0, 0.3, q.y));
        col *= 0.7 + 0.3 * u.brightness;

        // Outside: the halo, fading before the canvas's edge.
        float outer = max(d, 0.0);
        float fade = 1.0 - smoothstep(0.82, 1.0, r);
        float halo = exp(-outer / (R * 0.30)) * fade;
        float3 haloColor = lerp(indigo, cyan, clamp(0.3 + 0.55 * u.hue + 0.15 * n1, 0.0, 1.0));
        float haloAlpha = u.glow * halo * (dark ? 0.6 : 0.32) * u.aura;

        // Ripples: soft rings leaving the surface.
        float rings = 0.0;
        [unroll] for (int k = 0; k < 3; k++) {
            float ph = frac(u.ripplePhase + float(k) / 3.0);
            float rr = edge + ph * R * 0.72;
            float width = R * (0.03 + 0.06 * ph);
            float x = (r - rr) / width;
            rings += exp(-x * x) * (1.0 - ph) * (1.0 - ph) * smoothstep(0.0, 0.12, ph);
        }
        float ringAlpha = rings * u.ripple * u.aura * fade * (dark ? 0.55 : 0.45);

        float3 outsideColor = haloColor * haloAlpha + cyan * ringAlpha;
        float outsideAlpha = min(haloAlpha * (dark ? 0.8 : 1.0) + ringAlpha, 1.0);
        float4 inside = float4(col, 1.0) * body;
        return inside + float4(outsideColor, outsideAlpha) * (1.0 - body);
    }
    """;
}
