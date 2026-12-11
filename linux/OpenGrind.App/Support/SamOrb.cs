using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The interviewer's presence: a sphere of moving light in the brand colours driven by the shared `OrbMotion` springs
/// and rendered with the SkSL shader (`SamOrbShader` / `SamOrbRenderer`) matching macOS Metal and Windows HLSL.
/// Still marks (`animated: false`) render a settled frame from the exact same shader; if Skia shader compilation ever
/// fails, the two-gradient flat stand-in draws in its place.
public sealed partial class SamOrb : UserControl
{
    public enum MoodType { Idle, Listening, Thinking, Speaking, Hearing }

    /// The orb's mood for what the interviewer is doing: hearing whenever the candidate speaks.
    public static MoodType MoodOf(InterviewerState state, bool candidateSpeaking)
    {
        if (candidateSpeaking) return MoodType.Hearing;
        return state switch
        {
            InterviewerState.Speaking => MoodType.Speaking,
            InterviewerState.Thinking => MoodType.Thinking,
            InterviewerState.Listening => MoodType.Listening,
            _ => MoodType.Idle,
        };
    }

    /// The canvas around the sphere: room for the halo, or a sliver for the surface's movement.
    public static double CanvasMargin(double size, bool aura) => aura ? size * 0.42 : size * 0.04;

    /// The theme's two brand colours as the orb's own flat stand-in draws them.
    public static Color[] Brand
    {
        get
        {
            var tones = ColorTheme.Current.Dark;
            return [tones.Accent.Color, tones.Accent2.Color];
        }
    }

    private readonly Canvas host = new() { ClipToBounds = false };
    private readonly double size;
    private readonly bool showsAura;
    private readonly bool animated;
    private MoodType mood;
    private double level;
    private VoiceLevelMeter? voice;
    private OrbColors colors = new(ColorTheme.Current);
    private SamOrbLayerView? live;
    private Image? still;
    private WriteableBitmap? stillBitmap;
    private Grid? flat;
    private bool built;

    private readonly RadialGradientBrush sphere = new()
    {
        Center = new RelativePoint(0.42, 0.4, RelativeUnit.Relative),
        GradientOrigin = new RelativePoint(0.42, 0.4, RelativeUnit.Relative),
        RadiusX = new RelativeScalar(0.66, RelativeUnit.Relative),
        RadiusY = new RelativeScalar(0.66, RelativeUnit.Relative),
    };
    private readonly RadialGradientBrush pool = new()
    {
        Center = new RelativePoint(0.66, 0.68, RelativeUnit.Relative),
        GradientOrigin = new RelativePoint(0.66, 0.68, RelativeUnit.Relative),
        RadiusX = new RelativeScalar(0.4, RelativeUnit.Relative),
        RadiusY = new RelativeScalar(0.4, RelativeUnit.Relative),
    };

    /// `size` is the sphere's diameter: the halo and ripples spill outside it without taking space.
    public SamOrb(MoodType mood = MoodType.Listening, double size = 132, bool showsAura = true, bool animated = true)
    {
        this.mood = mood;
        this.size = size;
        this.showsAura = showsAura;
        this.animated = animated;
        Width = size;
        Height = size;
        host.Width = size;
        host.Height = size;
        ClipToBounds = false;
        Content = host;
        Focusable = false;
        PaintFlat();
        Build();
        AttachedToVisualTree += (_, _) =>
        {
            Palette.Changed -= Changed;
            Palette.Changed += Changed;
            Changed();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            Palette.Changed -= Changed;
            DisposeStill();
        };
    }

    public MoodType Mood
    {
        get => mood;
        set
        {
            if (mood == value) return;
            mood = value;
            Apply();
            if (still is not null) DrawStill();
        }
    }

    /// The microphone's level, 0…1, used only while hearing.
    public double Level
    {
        get => level;
        set
        {
            var clamped = Math.Clamp(value, 0, 1);
            if (level == clamped) return;
            level = clamped;
            Apply();
        }
    }

    /// The interviewer's voice as it plays; null (or a meter given no audio) leaves speaking moving without a level.
    public VoiceLevelMeter? Voice
    {
        get => voice;
        set
        {
            if (ReferenceEquals(voice, value)) return;
            voice = value;
            Apply();
        }
    }

    public void SetMood(MoodType value) => Mood = value;
    public void SetLevel(double value) => Level = value;
    public void SetVoice(VoiceLevelMeter? meter) => Voice = meter;

    private static bool ReduceMotion => Motion.Reduced;
    private double Side => size + CanvasMargin(size, showsAura) * 2;

    private OrbInputs Inputs() => new()
    {
        Mood = mood,
        Microphone = level,
        ReduceMotion = ReduceMotion,
        Dark = Palette.IsDark,
        Aura = showsAura,
        Radius = (float)(size / Side),
        Colors = colors,
    };

    private void Build()
    {
        if (built) return;
        built = true;
        var margin = CanvasMargin(size, showsAura);
        var renderer = SamOrbRenderer.Shared;
        if (renderer is not null && animated)
        {
            live = new SamOrbLayerView(renderer, Inputs())
            {
                Width = Side,
                Height = Side,
            };
            Canvas.SetLeft(live, -margin);
            Canvas.SetTop(live, -margin);
            live.Watching += () =>
            {
                if (live is not null && live.ReduceMotionSeen != ReduceMotion) Apply();
            };
            host.Children.Add(live);
            Apply();
        }
        else if (renderer is not null)
        {
            still = new Image
            {
                Width = Side,
                Height = Side,
                Stretch = Stretch.Fill,
                IsHitTestVisible = false,
            };
            Canvas.SetLeft(still, -margin);
            Canvas.SetTop(still, -margin);
            host.Children.Add(still);
        }
        else
        {
            ShowFlat();
        }
    }

    private void Apply()
    {
        if (live is null) return;
        live.ReduceMotionSeen = ReduceMotion;
        live.Update(Inputs(), voice);
    }

    private void Changed()
    {
        PaintFlat();
        if (colors.Id != ColorTheme.Current.Id) colors = new OrbColors(ColorTheme.Current);
        Apply();
        if (still is not null) DrawStill();
    }

    private void DisposeStill()
    {
        if (still is not null) still.Source = null;
        stillBitmap?.Dispose();
        stillBitmap = null;
    }

    private void DrawStill()
    {
        if (still is null) return;
        var scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 2.0;
        var pixels = (int)Math.Max(1, Math.Round(Side * scale));
        var picture = SamOrbRenderer.Shared?.Image(OrbMotion.Still(Inputs()), pixels, pixels);
        if (picture is null)
        {
            ShowFlat();
            return;
        }
        var bitmap = new WriteableBitmap(
            new PixelSize(picture.Width, picture.Height),
            new Vector(96 * scale, 96 * scale),
            PixelFormat.Bgra8888,
            AlphaFormat.Premul);
        using (var fb = bitmap.Lock())
        {
            var stride = picture.Width * 4;
            if (fb.RowBytes == stride)
            {
                Marshal.Copy(picture.Bgra, 0, fb.Address, picture.Bgra.Length);
            }
            else
            {
                for (var y = 0; y < picture.Height; y++)
                    Marshal.Copy(picture.Bgra, y * stride, fb.Address + y * fb.RowBytes, stride);
            }
        }
        var previous = stillBitmap;
        stillBitmap = bitmap;
        still.Source = bitmap;
        previous?.Dispose();
    }

    private void ShowFlat()
    {
        if (flat is not null) return;
        DisposeStill();
        if (live is not null) host.Children.Remove(live);
        if (still is not null) host.Children.Remove(still);
        live = null;
        still = null;
        flat = new Grid { Width = size, Height = size };
        flat.Children.Add(new Ellipse { Width = size, Height = size, Fill = sphere, IsHitTestVisible = false });
        flat.Children.Add(new Ellipse { Width = size, Height = size, Fill = pool, IsHitTestVisible = false });
        host.Children.Add(flat);
        PaintFlat();
    }

    private void PaintFlat()
    {
        var orb = ColorTheme.Current.OrbColors;
        var body = orb.Body.Color;
        var deep = Palette.IsDark ? Mix(orb.DeepLight.Color, orb.DeepDark.Color, 0.5) : orb.DeepLight.Color;
        sphere.GradientStops.Clear();
        (Color Color, double Offset)[] stops = [(Mix(body, orb.Ice.Color, 0.25), 0), (body, 0.42), (Mix(body, deep, 0.55), 0.74), (deep, 0.95)];
        foreach (var (color, offset) in stops) sphere.GradientStops.Add(new GradientStop(color, offset));
        var cool = Mix(body, orb.Highlight.Color, 0.55);
        pool.GradientStops.Clear();
        pool.GradientStops.Add(new GradientStop(Palette.WithAlpha(cool, 0.85), 0));
        pool.GradientStops.Add(new GradientStop(Palette.WithAlpha(cool, 0), 1));
    }

    private static Color Mix(Color a, Color b, double t) => Color.FromArgb(
        255,
        (byte)Math.Round(a.R + (b.R - a.R) * t),
        (byte)Math.Round(a.G + (b.G - a.G) * t),
        (byte)Math.Round(a.B + (b.B - a.B) * t));
}
