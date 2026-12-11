namespace OpenGrind.App;

/// The orb's SkSL shader, compiled once by `SamOrbRenderer` (`SKRuntimeEffect.Create`): ports the macOS Metal
/// (`SamOrbShader.swift`) and Windows HLSL (`SamOrbShader.cs`) shaders line for line with identical uniforms and math,
/// expressed in branchless, loop-free straight-line SkSL so Skia 2.88's CPU and GPU pipelines execute it identically.
public static class SamOrbShader
{
    public const string Source = """
    uniform float2 resolution;
    uniform float radius;
    uniform float scale;
    uniform float flow;
    uniform float wobble;
    uniform float deform;
    uniform float glow;
    uniform float hue;
    uniform float gather;
    uniform float swirl;
    uniform float ripple;
    uniform float ripplePhase;
    uniform float brightness;
    uniform float dark;
    uniform float aura;
    uniform float level;
    uniform float pulse;
    uniform float4 deep;
    uniform float4 body;
    uniform float4 middle;
    uniform float4 highlight;
    uniform float4 ice;

    // Simplex noise in 3D (Ashima Arts / Stefan Gustavson, MIT).
    float3 mod289_3(float3 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
    float4 mod289_4(float4 x) { return x - floor(x * (1.0 / 289.0)) * 289.0; }
    float4 permute(float4 x) { return mod289_4(((x * 34.0) + 10.0) * x); }
    float4 taylorInvSqrt(float4 r) { return 1.79284291400159 - 0.85373472095314 * r; }

    float3 step3(float3 edge, float3 x) { return clamp(sign(x - edge) + 1.0, 0.0, 1.0); }
    float4 step4(float4 edge, float4 x) { return clamp(sign(x - edge) + 1.0, 0.0, 1.0); }
    float sstep(float e0, float e1, float x) {
        float t = clamp((x - e0) / (e1 - e0), 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }

    float snoise(float3 v) {
        const float2 C = float2(1.0 / 6.0, 1.0 / 3.0);
        const float4 D = float4(0.0, 0.5, 1.0, 2.0);
        float3 i = floor(v + dot(v, C.yyy));
        float3 x0 = v - i + dot(i, C.xxx);
        float3 g = step3(x0.yzx, x0.xyz);
        float3 l = 1.0 - g;
        float3 i1 = min(g.xyz, l.zxy);
        float3 i2 = max(g.xyz, l.zxy);
        float3 x1 = x0 - i1 + C.xxx;
        float3 x2 = x0 - i2 + C.yyy;
        float3 x3 = x0 - D.yyy;
        i = mod289_3(i);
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
        float4 sh = -step4(h, float4(0.0));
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

    float2 rotate2d(float a, float2 q) {
        float c = cos(a), s = sin(a);
        return float2(c * q.x - s * q.y, s * q.x + c * q.y);
    }

    float pool(float2 q, float2 c, float rho) {
        float2 d = q - c;
        return exp(-dot(d, d) / (rho * rho));
    }

    float3 screenBlend(float3 base, float3 light) {
        return 1.0 - (1.0 - base) * (1.0 - clamp(light, 0.0, 1.0));
    }

    float rippleRing(float ph, float edge, float R, float r) {
        float rr = edge + ph * R * 0.72;
        float width = R * (0.03 + 0.06 * ph);
        float x = (r - rr) / width;
        return exp(-x * x) * (1.0 - ph) * (1.0 - ph) * sstep(0.0, 0.12, ph);
    }

    half4 main(float2 fragCoord) {
        float halfSide = 0.5 * min(resolution.x, resolution.y);
        float2 p = (fragCoord - 0.5 * resolution) / halfSide;
        p.y = -p.y;
        float px = 1.0 / halfSide;
        float r = length(p);
        float R = radius * scale;
        float dk = clamp(dark, 0.0, 1.0);

        float3 deepColor = deep.rgb;
        float3 indigo = body.rgb;
        float3 violet = middle.rgb;
        float3 cyan = highlight.rgb;
        float3 iceCol = ice.rgb;

        // The outline: a circle moved by slow, broad noise round its rim.
        float hasR = clamp(sign(r - 1e-4) + 1.0, 0.0, 1.0);
        float2 dir = mix(float2(1.0, 0.0), p / max(r, 1e-4), hasR);
        float n1 = snoise(float3(dir * 0.65, wobble));
        float n2 = snoise(float3(dir * 1.2 + 7.3, wobble * 1.31 + 4.0));
        float edge = R * (1.0 + deform * (0.8 * n1 + 0.2 * n2));
        float d = r - edge;
        float bodyMask = 1.0 - sstep(-px, px, d);

        // Inside: q on the unit disc, z the height of a sphere above it.
        float2 q = p / max(edge, 1e-4);
        float qr = min(length(q), 1.0);
        float z = sqrt(max(1.0 - qr * qr, 0.0));
        float twist = swirl + gather * 2.0 * (1.0 - qr) * (1.0 - qr);
        float2 tq = rotate2d(twist, q);
        float2 lq = tq * (1.0 + 0.35 * (1.0 - z));
        float3 s = float3(lq * 0.9, flow * 0.6);
        float2 wq = lq + 0.26 * float2(snoise(s), snoise(s + float3(5.2, 1.3, 2.7)));

        // The body: deep at the rim and below, indigo where it faces us; the brand's diagonal through it.
        float3 col = mix(deepColor, indigo * mix(0.92, 0.82, dk), sstep(0.0, 1.0, z) * 0.8);
        float diagonal = clamp(0.5 + 0.5 * (q.x - q.y) * 0.7, 0.0, 1.0);
        col = mix(col, mix(violet * 0.7, cyan * 0.75, diagonal), 0.22 * z);

        // Pools of light on slow orbits; thinking draws them in.
        float f = flow;
        float pull = 1.0 - 0.7 * gather;
        float2 c1 = pull * 0.44 * float2(sin(f * 0.83 + 0.6), cos(f * 0.61 + 2.1));
        float2 c2 = pull * 0.42 * float2(sin(f * 0.57 + 3.9), cos(f * 0.79 + 0.4));
        float2 c3 = pull * 0.30 * float2(sin(-f * 1.07 + 1.8), cos(f * 0.93 + 4.6));
        float grow = 1.0 + 0.22 * level;
        float a1 = pool(wq, c1, 0.52 * grow);
        float a2 = pool(wq, c2, 0.48 * grow);
        float a3 = pool(wq, c3, 0.26 * grow);
        float lighting = (0.5 + 0.5 * brightness) * mix(1.15, 1.0, dk);
        col += cyan * a1 * (0.30 + 0.5 * hue) * lighting;
        col += violet * a2 * (0.50 - 0.25 * hue) * lighting;
        col = screenBlend(col, iceCol * a3 * (0.14 + 0.24 * level) * lighting);

        // A filament of liquid light where the flow folds over.
        float fold = snoise(float3(wq * 1.1 + 2.0, f * 0.45 + 11.0));
        col += mix(cyan, iceCol, 0.4) * exp(-fold * fold * 18.0) * (0.10 + 0.14 * level + 0.08 * hue) * z * lighting;

        // Thinking: light gathered into a slowly pulsing core.
        float core = exp(-qr * qr * (4.5 - 1.5 * pulse));
        col = screenBlend(col, mix(violet, iceCol, 0.55) * core * gather * (0.38 + 0.22 * pulse));

        // Shading: a fresnel rim of light, a soft highlight, the underside in shade.
        float fresnel = exp(2.6 * log(max(1.0 - z, 1e-5)));
        col = screenBlend(col, mix(indigo, cyan, 0.35 + 0.55 * hue) * fresnel * (0.45 + 0.4 * glow));
        float2 hl = q - float2(-0.34, 0.42);
        col = screenBlend(col, iceCol * exp(-dot(hl, hl) * 6.0) * mix(0.24, 0.18, dk));
        col *= mix(0.78, 1.0, sstep(-1.0, 0.3, q.y));
        col *= 0.7 + 0.3 * brightness;

        // Outside: the halo, fading before the canvas's edge.
        float outer = max(d, 0.0);
        float fade = 1.0 - sstep(0.82, 1.0, r);
        float halo = exp(-outer / (R * 0.30)) * fade;
        float3 haloColor = mix(indigo, cyan, clamp(0.3 + 0.55 * hue + 0.15 * n1, 0.0, 1.0));
        float haloAlpha = glow * halo * mix(0.32, 0.6, dk) * aura;

        // Ripples: three soft rings leaving the surface.
        float rings = rippleRing(fract(ripplePhase), edge, R, r)
                    + rippleRing(fract(ripplePhase + 0.33333334), edge, R, r)
                    + rippleRing(fract(ripplePhase + 0.66666669), edge, R, r);
        float ringAlpha = rings * ripple * aura * fade * mix(0.45, 0.55, dk);

        float3 outsideColor = haloColor * haloAlpha + cyan * ringAlpha;
        float outsideAlpha = min(haloAlpha * mix(1.0, 0.8, dk) + ringAlpha, 1.0);
        float4 inside = float4(col, 1.0) * bodyMask;
        return half4(inside + float4(outsideColor, outsideAlpha) * (1.0 - bodyMask));
    }
    """;
}
