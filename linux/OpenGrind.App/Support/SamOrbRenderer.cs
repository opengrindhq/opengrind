using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using Avalonia.Threading;
using OpenGrind.Session;
using SkiaSharp;

namespace OpenGrind.App;

/// Premultiplied BGRA8888 pixels rendered by `SamOrbRenderer.Image(...)` for still orb marks and tests.
public sealed record OrbPicture(byte[] Bgra, int Width, int Height);

/// Compiles `SamOrbShader.Source` once into a Skia `SKRuntimeEffect` and draws live or offscreen frames driven by
/// linked `OrbMotion` / `OrbUniforms`. Because Avalonia renders UI and Skia custom draw ops in one scene graph,
/// `WindowSnapshot` captures the exact shader output with no separate D3D/swapchain readback.
public sealed class SamOrbRenderer : IDisposable
{
    private static readonly Lazy<SamOrbRenderer?> shared = new(Create);
    public static SamOrbRenderer? Shared => shared.Value;

    private readonly SKRuntimeEffect effect;

    private SamOrbRenderer(SKRuntimeEffect effect)
    {
        this.effect = effect;
    }

    private static SamOrbRenderer? Create()
    {
        var compiled = SKRuntimeEffect.Create(SamOrbShader.Source, out var errors);
        if (compiled is null)
        {
            Log.Error($"SamOrb SkSL shader failed to compile: {errors}");
            return null;
        }
        return new SamOrbRenderer(compiled);
    }

    internal SKRuntimeEffectUniforms BuildUniforms(OrbUniforms u, float width, float height)
    {
        static float[] Vec4(Vector4 v) => [v.X, v.Y, v.Z, v.W];
        var uniforms = new SKRuntimeEffectUniforms(effect)
        {
            ["resolution"] = new[] { width, height },
            ["radius"] = u.Radius,
            ["scale"] = u.Scale,
            ["flow"] = u.Flow,
            ["wobble"] = u.Wobble,
            ["deform"] = u.Deform,
            ["glow"] = u.Glow,
            ["hue"] = u.Hue,
            ["gather"] = u.Gather,
            ["swirl"] = u.Swirl,
            ["ripple"] = u.Ripple,
            ["ripplePhase"] = u.RipplePhase,
            ["brightness"] = u.Brightness,
            ["dark"] = u.Dark,
            ["aura"] = u.Aura,
            ["level"] = u.Level,
            ["pulse"] = u.Pulse,
            ["deep"] = Vec4(u.Deep),
            ["body"] = Vec4(u.Body),
            ["middle"] = Vec4(u.Middle),
            ["highlight"] = Vec4(u.Highlight),
            ["ice"] = Vec4(u.Ice),
        };
        return uniforms;
    }

    internal SKShader? CreateGpuShader(OrbUniforms u, float width, float height)
    {
        var uniforms = BuildUniforms(u, width, height);
        return effect.ToShader(isOpaque: false, uniforms);
    }

    /// Draws the orb onto `canvas`. When backed by a Ganesh GPU `grContext`, executes the compiled SkSL
    /// `SKRuntimeEffect` directly on the GPU; on software surfaces (SkiaSharp 2.88 omits the CPU SkSL bytecode
    /// interpreter), evaluates the identical shader kernel into a premultiplied BGRA bitmap and blits it smoothly.
    public void Draw(SKCanvas canvas, SKRect rect, OrbUniforms u, GRContext? grContext = null)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        if (grContext is not null)
        {
            using var shader = CreateGpuShader(u, rect.Width, rect.Height);
            if (shader is not null)
            {
                using var paint = new SKPaint
                {
                    Shader = shader,
                    IsAntialias = true,
                    BlendMode = SKBlendMode.SrcOver,
                };
                canvas.Save();
                canvas.Translate(rect.Left, rect.Top);
                canvas.DrawRect(new SKRect(0, 0, rect.Width, rect.Height), paint);
                canvas.Restore();
                return;
            }
        }

        // Software fallback: respect HiDPI scale up to a 160 px cap so small orbs stay crisp while animations stay responsive.
        var dpi = MathF.Max(1f, MathF.Max(MathF.Abs(canvas.TotalMatrix.ScaleX), MathF.Abs(canvas.TotalMatrix.ScaleY)));
        var scale = MathF.Min(dpi, 160f / MathF.Max(rect.Width, rect.Height));
        var w = Math.Max(1, (int)MathF.Round(rect.Width * scale));
        var h = Math.Max(1, (int)MathF.Round(rect.Height * scale));
        var pic = Image(u, w, h);
        if (pic is null) return;
        DrawPicture(canvas, rect, pic);
    }

    private static void DrawPicture(SKCanvas canvas, SKRect rect, OrbPicture pic)
    {
        var info = new SKImageInfo(pic.Width, pic.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
        var handle = GCHandle.Alloc(pic.Bgra, GCHandleType.Pinned);
        try
        {
            using var image = SKImage.FromPixelCopy(info, handle.AddrOfPinnedObject(), pic.Width * 4);
            if (image is null) return;
            using var paint = new SKPaint
            {
                IsAntialias = true,
                FilterQuality = SKFilterQuality.Medium,
                BlendMode = SKBlendMode.SrcOver,
            };
            canvas.DrawImage(image, rect, paint);
        }
        finally
        {
            handle.Free();
        }
    }

    /// Renders a single frame offscreen into premultiplied BGRA8888 bytes (`OrbPicture`), used for still marks,
    /// software canvases, and tests.
    public OrbPicture? Image(OrbUniforms uniforms, int width, int height)
    {
        width = Math.Max(1, width);
        height = Math.Max(1, height);
        return SamOrbSoftwareKernel.Render(uniforms, width, height);
    }

    public void Dispose() => effect.Dispose();
}

/// CPU evaluation of the exact `SamOrbShader` formula (3D simplex noise, orbiting light pools, liquid fold filament,
/// pulsing thinking core, fresnel rim, halo and three outgoing ripple rings). Used whenever Skia is running without a
/// GPU `GRContext` (offscreen still marks, `Avalonia.Headless`, software X11/Xvfb), because SkiaSharp 2.88's Linux
/// `libSkiaSharp.so` is compiled without the CPU SkSL bytecode interpreter.
internal static class SamOrbSoftwareKernel
{
    public static OrbPicture Render(OrbUniforms u, int width, int height)
    {
        var bgra = new byte[width * height * 4];
        var halfSide = 0.5f * MathF.Min(width, height);
        var invHalfSide = 1f / halfSide;
        var halfW = 0.5f * width;
        var halfH = 0.5f * height;
        var px = invHalfSide;
        var R = u.Radius * u.Scale;
        var dk = Math.Clamp(u.Dark, 0f, 1f);
        var maxEdgeBound = R * (1f + MathF.Abs(u.Deform) * 1.25f) + px;

        var deep = new Vector3(u.Deep.X, u.Deep.Y, u.Deep.Z);
        var indigo = new Vector3(u.Body.X, u.Body.Y, u.Body.Z);
        var violet = new Vector3(u.Middle.X, u.Middle.Y, u.Middle.Z);
        var cyan = new Vector3(u.Highlight.X, u.Highlight.Y, u.Highlight.Z);
        var ice = new Vector3(u.Ice.X, u.Ice.Y, u.Ice.Z);

        var f = u.Flow;
        var pull = 1f - 0.7f * u.Gather;
        var c1 = new Vector2(MathF.Sin(f * 0.83f + 0.6f), MathF.Cos(f * 0.61f + 2.1f)) * (pull * 0.44f);
        var c2 = new Vector2(MathF.Sin(f * 0.57f + 3.9f), MathF.Cos(f * 0.79f + 0.4f)) * (pull * 0.42f);
        var c3 = new Vector2(MathF.Sin(-f * 1.07f + 1.8f), MathF.Cos(f * 0.93f + 4.6f)) * (pull * 0.30f);

        var grow = 1f + 0.22f * u.Level;
        var invRho1Sq = 1f / ((0.52f * grow) * (0.52f * grow));
        var invRho2Sq = 1f / ((0.48f * grow) * (0.48f * grow));
        var invRho3Sq = 1f / ((0.26f * grow) * (0.26f * grow));

        var lighting = (0.5f + 0.5f * u.Brightness) * Lerp(1.15f, 1.0f, dk);
        var indigoLit = indigo * Lerp(0.92f, 0.82f, dk);
        var violetSoft = violet * 0.7f;
        var cyanSoft = cyan * 0.75f;
        var cyanPool = cyan * ((0.30f + 0.5f * u.Hue) * lighting);
        var violetPool = violet * ((0.50f - 0.25f * u.Hue) * lighting);
        var icePool = ice * ((0.14f + 0.24f * u.Level) * lighting);
        var foldTint = Vector3.Lerp(cyan, ice, 0.4f) * ((0.10f + 0.14f * u.Level + 0.08f * u.Hue) * lighting);
        var coreTint = Vector3.Lerp(violet, ice, 0.55f) * (u.Gather * (0.38f + 0.22f * u.Pulse));
        var coreTightness = 4.5f - 1.5f * u.Pulse;
        var fresnelTint = Vector3.Lerp(indigo, cyan, 0.35f + 0.55f * u.Hue) * (0.45f + 0.4f * u.Glow);
        var hlTint = ice * Lerp(0.24f, 0.18f, dk);
        var brightnessMul = 0.7f + 0.3f * u.Brightness;

        var haloInvScale = 1f / MathF.Max(R * 0.30f, 1e-5f);
        var haloDarkScale = u.Glow * Lerp(0.32f, 0.6f, dk) * u.Aura;
        var haloAlphaDark = Lerp(1.0f, 0.8f, dk);
        var ringScale = u.Ripple * u.Aura * Lerp(0.45f, 0.55f, dk);
        var ph0 = Fract(u.RipplePhase);
        var ph1 = Fract(u.RipplePhase + 1f / 3f);
        var ph2 = Fract(u.RipplePhase + 2f / 3f);
        var wob1 = u.Wobble;
        var wob2 = u.Wobble * 1.31f + 4.0f;
        var flowZ = f * 0.6f;
        var foldZ = f * 0.45f + 11.0f;

        void RenderRow(int y)
        {
            var py = -((y + 0.5f - halfH) * invHalfSide);
            var rowOffset = y * width * 4;
            for (var x = 0; x < width; x++)
            {
                var pxCoord = (x + 0.5f - halfW) * invHalfSide;
                var r = MathF.Sqrt(pxCoord * pxCoord + py * py);
                if (r >= 1.0f && r > maxEdgeBound) continue;

                var p = new Vector2(pxCoord, py);
                var dir = r > 1e-4f ? p / r : new Vector2(1f, 0f);
                var n1 = SNoise(new Vector3(dir.X * 0.65f, dir.Y * 0.65f, wob1));
                var n2 = SNoise(new Vector3(dir.X * 1.2f + 7.3f, dir.Y * 1.2f + 7.3f, wob2));
                var edge = R * (1f + u.Deform * (0.8f * n1 + 0.2f * n2));
                var d = r - edge;
                var bodyMask = 1f - SmoothStep(-px, px, d);

                var outRgb = Vector3.Zero;
                var outA = 0f;

                if (bodyMask > 0f)
                {
                    var invEdge = 1f / MathF.Max(edge, 1e-4f);
                    var q = p * invEdge;
                    var qr = MathF.Min(q.Length(), 1f);
                    var z = MathF.Sqrt(MathF.Max(1f - qr * qr, 0f));
                    var oneMinusQr = 1f - qr;
                    var twist = u.Swirl + u.Gather * 2f * oneMinusQr * oneMinusQr;
                    var tq = Rotate2D(twist, q);
                    var lq = tq * (1f + 0.35f * (1f - z));
                    var s = new Vector3(lq.X * 0.9f, lq.Y * 0.9f, flowZ);
                    var wq = lq + 0.26f * new Vector2(SNoise(s), SNoise(s + new Vector3(5.2f, 1.3f, 2.7f)));

                    var col = Vector3.Lerp(deep, indigoLit, SmoothStep(0f, 1f, z) * 0.8f);
                    var diagonal = Math.Clamp(0.5f + 0.5f * (q.X - q.Y) * 0.7f, 0f, 1f);
                    col = Vector3.Lerp(col, Vector3.Lerp(violetSoft, cyanSoft, diagonal), 0.22f * z);

                    var a1 = Pool(wq, c1, invRho1Sq);
                    var a2 = Pool(wq, c2, invRho2Sq);
                    var a3 = Pool(wq, c3, invRho3Sq);
                    col += cyanPool * a1;
                    col += violetPool * a2;
                    col = ScreenBlend(col, icePool * a3);

                    var fold = SNoise(new Vector3(wq.X * 1.1f + 2f, wq.Y * 1.1f + 2f, foldZ));
                    col += foldTint * (MathF.Exp(-fold * fold * 18f) * z);

                    if (u.Gather > 1e-4f)
                    {
                        var core = MathF.Exp(-qr * qr * coreTightness);
                        col = ScreenBlend(col, coreTint * core);
                    }

                    var fresnel = MathF.Pow(MathF.Max(1f - z, 1e-5f), 2.6f);
                    col = ScreenBlend(col, fresnelTint * fresnel);

                    var hl = q - new Vector2(-0.34f, 0.42f);
                    col = ScreenBlend(col, hlTint * MathF.Exp(-Vector2.Dot(hl, hl) * 6f));
                    col *= Lerp(0.78f, 1.0f, SmoothStep(-1f, 0.3f, q.Y));
                    col *= brightnessMul;

                    outRgb += col * bodyMask;
                    outA += bodyMask;
                }

                var outsideMask = 1f - bodyMask;
                if (outsideMask > 0f && u.Aura > 1e-4f && r < 1.0f)
                {
                    var outer = MathF.Max(d, 0f);
                    var fade = 1f - SmoothStep(0.82f, 1.0f, r);
                    var halo = MathF.Exp(-outer * haloInvScale) * fade;
                    var haloColor = Vector3.Lerp(indigo, cyan, Math.Clamp(0.3f + 0.55f * u.Hue + 0.15f * n1, 0f, 1f));
                    var haloAlpha = halo * haloDarkScale;

                    var ringAlpha = 0f;
                    if (ringScale > 1e-4f)
                    {
                        var rings = RippleRing(ph0, edge, R, r)
                                  + RippleRing(ph1, edge, R, r)
                                  + RippleRing(ph2, edge, R, r);
                        ringAlpha = rings * ringScale * fade;
                    }

                    var outsideColor = haloColor * haloAlpha + cyan * ringAlpha;
                    var outsideAlpha = MathF.Min(haloAlpha * haloAlphaDark + ringAlpha, 1f);
                    outRgb += outsideColor * outsideMask;
                    outA += outsideAlpha * outsideMask;
                }

                var idx = rowOffset + x * 4;
                bgra[idx + 0] = ToByte(outRgb.Z);
                bgra[idx + 1] = ToByte(outRgb.Y);
                bgra[idx + 2] = ToByte(outRgb.X);
                bgra[idx + 3] = ToByte(outA);
            }
        }

        if (height >= 32)
            Parallel.For(0, height, RenderRow);
        else
            for (var y = 0; y < height; y++) RenderRow(y);

        return new OrbPicture(bgra, width, height);
    }

    private static byte ToByte(float v) => (byte)(Math.Clamp(v, 0f, 1f) * 255f + 0.5f);
    private static float Lerp(float a, float b, float t) => a + (b - a) * t;
    private static float Fract(float x) => x - MathF.Floor(x);

    private static float SmoothStep(float e0, float e1, float x)
    {
        var t = Math.Clamp((x - e0) / (e1 - e0), 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    private static Vector2 Rotate2D(float a, Vector2 q)
    {
        var c = MathF.Cos(a);
        var s = MathF.Sin(a);
        return new Vector2(c * q.X - s * q.Y, s * q.X + c * q.Y);
    }

    private static float Pool(Vector2 q, Vector2 c, float invRhoSq)
    {
        var d = q - c;
        return MathF.Exp(-Vector2.Dot(d, d) * invRhoSq);
    }

    private static Vector3 ScreenBlend(Vector3 b, Vector3 light)
    {
        var clamped = Vector3.Clamp(light, Vector3.Zero, Vector3.One);
        return Vector3.One - (Vector3.One - b) * (Vector3.One - clamped);
    }

    private static float RippleRing(float ph, float edge, float R, float r)
    {
        var rr = edge + ph * R * 0.72f;
        var width = R * (0.03f + 0.06f * ph);
        var x = (r - rr) / width;
        return MathF.Exp(-x * x) * (1f - ph) * (1f - ph) * SmoothStep(0f, 0.12f, ph);
    }

    private static Vector3 Floor3(Vector3 v) => new(MathF.Floor(v.X), MathF.Floor(v.Y), MathF.Floor(v.Z));
    private static Vector4 Floor4(Vector4 v) => new(MathF.Floor(v.X), MathF.Floor(v.Y), MathF.Floor(v.Z), MathF.Floor(v.W));
    private static Vector3 Mod289(Vector3 x) => x - Floor3(x * (1f / 289f)) * 289f;
    private static Vector4 Mod289(Vector4 x) => x - Floor4(x * (1f / 289f)) * 289f;
    private static Vector4 Permute(Vector4 x) => Mod289((x * 34f + new Vector4(10f)) * x);
    private static Vector4 TaylorInvSqrt(Vector4 r) => new Vector4(1.79284291400159f) - r * 0.85373472095314f;

    private static float SNoise(Vector3 v)
    {
        const float cx = 1f / 6f;
        const float cy = 1f / 3f;

        var i = Floor3(v + new Vector3(Vector3.Dot(v, new Vector3(cy))));
        var x0 = v - i + new Vector3(Vector3.Dot(i, new Vector3(cx)));

        var g = new Vector3(x0.X >= x0.Y ? 1f : 0f, x0.Y >= x0.Z ? 1f : 0f, x0.Z >= x0.X ? 1f : 0f);
        var l = Vector3.One - g;
        var lZxy = new Vector3(l.Z, l.X, l.Y);
        var i1 = Vector3.Min(g, lZxy);
        var i2 = Vector3.Max(g, lZxy);

        var x1 = x0 - i1 + new Vector3(cx);
        var x2 = x0 - i2 + new Vector3(cy);
        var x3 = x0 - new Vector3(0.5f);

        i = Mod289(i);
        var p = Permute(
            Permute(
                Permute(new Vector4(i.Z, i.Z + i1.Z, i.Z + i2.Z, i.Z + 1f))
                + new Vector4(i.Y, i.Y + i1.Y, i.Y + i2.Y, i.Y + 1f))
            + new Vector4(i.X, i.X + i1.X, i.X + i2.X, i.X + 1f));

        const float nsX = 2f * 0.142857142857f;
        const float nsY = 0.5f * 0.142857142857f - 1f;
        const float nsZ = 1f * 0.142857142857f;
        var j = p - 49f * Floor4(p * (nsZ * nsZ));
        var x_ = Floor4(j * nsZ);
        var y_ = Floor4(j - 7f * x_);
        var x = x_ * nsX + new Vector4(nsY);
        var y = y_ * nsX + new Vector4(nsY);
        var h = Vector4.One - Vector4.Abs(x) - Vector4.Abs(y);

        var b0 = new Vector4(x.X, x.Y, y.X, y.Y);
        var b1 = new Vector4(x.Z, x.W, y.Z, y.W);
        var s0 = Floor4(b0) * 2f + Vector4.One;
        var s1 = Floor4(b1) * 2f + Vector4.One;
        var sh = new Vector4(h.X <= 0f ? -1f : 0f, h.Y <= 0f ? -1f : 0f, h.Z <= 0f ? -1f : 0f, h.W <= 0f ? -1f : 0f);

        var a0 = new Vector4(b0.X, b0.Z, b0.Y, b0.W) + new Vector4(s0.X, s0.Z, s0.Y, s0.W) * new Vector4(sh.X, sh.X, sh.Y, sh.Y);
        var a1 = new Vector4(b1.X, b1.Z, b1.Y, b1.W) + new Vector4(s1.X, s1.Z, s1.Y, s1.W) * new Vector4(sh.Z, sh.Z, sh.W, sh.W);

        var p0 = new Vector3(a0.X, a0.Y, h.X);
        var p1 = new Vector3(a0.Z, a0.W, h.Y);
        var p2 = new Vector3(a1.X, a1.Y, h.Z);
        var p3 = new Vector3(a1.Z, a1.W, h.W);

        var nrm = TaylorInvSqrt(new Vector4(Vector3.Dot(p0, p0), Vector3.Dot(p1, p1), Vector3.Dot(p2, p2), Vector3.Dot(p3, p3)));
        p0 *= nrm.X;
        p1 *= nrm.Y;
        p2 *= nrm.Z;
        p3 *= nrm.W;

        var m = Vector4.Max(
            new Vector4(0.5f) - new Vector4(Vector3.Dot(x0, x0), Vector3.Dot(x1, x1), Vector3.Dot(x2, x2), Vector3.Dot(x3, x3)),
            Vector4.Zero);
        m *= m;
        return 105f * Vector4.Dot(m * m, new Vector4(Vector3.Dot(p0, x0), Vector3.Dot(p1, x1), Vector3.Dot(p2, x2), Vector3.Dot(p3, x3)));
    }
}

/// Live SkSL orb control: advances `OrbMotion` on a paced `DispatcherTimer` (60 Hz while active, 30 Hz while breathing,
/// stopped when detached or settled under Reduce Motion) and renders directly onto Avalonia's Skia canvas.
public sealed class SamOrbLayerView : Control
{
    private readonly SamOrbRenderer renderer;
    private readonly OrbMotion motion;
    private readonly DispatcherTimer timer;
    private readonly Stopwatch clock = new();
    private OrbInputs inputs;
    private OrbUniforms frame;
    private VoiceLevelMeter? voice;
    private double lastTick;
    private bool attached;

    public bool ReduceMotionSeen { get; set; }
    public event Action? Watching;

    public SamOrbLayerView(SamOrbRenderer renderer, OrbInputs initial)
    {
        this.renderer = renderer;
        inputs = initial;
        motion = new OrbMotion(initial.Mood);
        frame = motion.Step(0, initial, null);
        IsHitTestVisible = false;
        ClipToBounds = false;

        timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        timer.Tick += (_, _) => Tick();

        AttachedToVisualTree += (_, _) =>
        {
            attached = true;
            clock.Restart();
            lastTick = 0;
            frame = motion.Step(0, inputs, voice?.Reading);
            InvalidateVisual();
            Schedule();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            attached = false;
            timer.Stop();
            clock.Stop();
        };
        EffectiveViewportChanged += (_, _) =>
        {
            if (attached && IsEffectivelyVisible) Schedule();
        };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsVisibleProperty && attached) Schedule();
    }

    public void Update(OrbInputs next, VoiceLevelMeter? voiceMeter)
    {
        inputs = next;
        voice = voiceMeter;
        frame = motion.Step(0, inputs, voice?.Reading);
        InvalidateVisual();
        if (attached) Schedule();
    }

    private void Tick()
    {
        Watching?.Invoke();
        if (!attached || !IsEffectivelyVisible)
        {
            timer.Stop();
            return;
        }
        var now = clock.Elapsed.TotalSeconds;
        var dt = now - lastTick;
        lastTick = now;
        frame = motion.Step(dt, inputs, voice?.Reading);
        InvalidateVisual();
        Schedule();
    }

    private void Schedule()
    {
        if (!attached || !IsEffectivelyVisible)
        {
            timer.Stop();
            return;
        }
        if (inputs.ReduceMotion && motion.IsSettled(inputs))
        {
            timer.Stop();
            return;
        }
        var wanted = motion.WantsFullRate && !inputs.ReduceMotion
            ? TimeSpan.FromMilliseconds(16)
            : TimeSpan.FromMilliseconds(33);
        if (timer.Interval != wanted) timer.Interval = wanted;
        if (!timer.IsEnabled)
        {
            if (!clock.IsRunning) clock.Restart();
            lastTick = clock.Elapsed.TotalSeconds;
            timer.Start();
        }
    }

    public override void Render(DrawingContext context)
    {
        var rect = new Rect(0, 0, Bounds.Width, Bounds.Height);
        if (rect.Width <= 0 || rect.Height <= 0) return;
        context.Custom(new OrbDrawOp(rect, renderer, frame));
    }

    private sealed class OrbDrawOp(Rect bounds, SamOrbRenderer renderer, OrbUniforms uniforms) : ICustomDrawOperation
    {
        public Rect Bounds => bounds;
        public void Dispose() { }
        public bool Equals(ICustomDrawOperation? other) => false;
        public bool HitTest(Point p) => false;

        public void Render(ImmediateDrawingContext context)
        {
            var feature = context.TryGetFeature<ISkiaSharpApiLeaseFeature>();
            if (feature is null) return;
            using var lease = feature.Lease();
            renderer.Draw(lease.SkCanvas, new SKRect(0, 0, (float)bounds.Width, (float)bounds.Height), uniforms, lease.GrContext);
        }
    }
}
