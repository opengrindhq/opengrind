// Ported: the live orb (SamOrb, with SamOrbMotion, SamOrbRenderer and SamOrbShader beside it) and the still mark (`BrandMark`). The orb draws with
// Direct3D 11 where the Mac draws with Metal; with no device it draws the flat sphere that was its whole look before.
#if !OG_PURE
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;
using Path = Microsoft.UI.Xaml.Shapes.Path;
#endif
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The interviewer's presence: a sphere of moving light in the brand colours instead of a monogram, like a call tile whose camera is off but
/// whose person is clearly there.
///
/// One form in every state; what changes is how fast the light inside flows, how much the surface moves, the glow, the colour balance and the
/// scale, each eased by springs (`OrbMotion`). Speaking moves with the voice's real level as it leaves the speaker (`Voice`), with a short
/// breath in just before the first sound; thinking draws light into a turning core; listening breathes slowly; hearing the candidate sends
/// soft ripples out with the microphone's level; idle is dim and nearly still. Windows' animation effects being off keep the colours and glow
/// of each state and stop the flowing (the Mac's Reduce Motion).
///
/// Drawn by a pixel shader on its own thread (`SamOrbRenderer`), at the display's rate while something moves and 30 Hz while it only breathes.
/// The still marks (`animated: false`) are a picture from the same shader.
public sealed partial class SamOrb
{
    public enum MoodType { Idle, Listening, Thinking, Speaking, Hearing }

    /// The orb's mood for what the interviewer is doing (`SamOrb.Mood.init(_:candidateSpeaking:)` on the Mac): hearing whenever the candidate
    /// speaks.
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
}

#if !OG_PURE
/// The app's mark, the app icon's glyph: code brackets holding Sam's orb, drawn here so it stays sharp at 15 pt.
public sealed partial class BrandMark : UserControl
{
    private readonly LinearGradientBrush ink = new() { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
    private readonly RadialGradientBrush orb = new() { Center = new Point(11.3 / 24, 11.0 / 24), GradientOrigin = new Point(11.3 / 24, 11.0 / 24), MappingMode = BrushMappingMode.RelativeToBoundingBox };

    public BrandMark(double size = 22)
    {
        Width = size;
        Height = size;
        var unit = size / 24;
        var brackets = new PathGeometry();
        foreach (var (a, b, c) in new[] { ((8, 6), (3, 12), (8, 18)), ((16, 6), (21, 12), (16, 18)) })
        {
            var figure = new PathFigure { StartPoint = new Point(a.Item1 * unit, a.Item2 * unit), IsClosed = false };
            figure.Segments.Add(new LineSegment { Point = new Point(b.Item1 * unit, b.Item2 * unit) });
            figure.Segments.Add(new LineSegment { Point = new Point(c.Item1 * unit, c.Item2 * unit) });
            brackets.Figures.Add(figure);
        }
        // The gradient runs across the whole mark, not the brackets' own box, as the Mac's does.
        ink.MappingMode = BrushMappingMode.Absolute;
        ink.EndPoint = new Point(size, size);
        var canvas = new Canvas { Width = size, Height = size };
        canvas.Children.Add(new Path
        {
            Data = brackets, Stroke = ink, StrokeThickness = 2.6 * unit,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
        });
        // The orb's gradient reaches 4.5 units from its light spot across a circle of 6: radii relative to the 6-unit box.
        orb.RadiusX = 4.5 / 6;
        orb.RadiusY = 4.5 / 6;
        orb.Center = new Point((11.3 - 9) / 6, (11.0 - 9) / 6);
        orb.GradientOrigin = orb.Center;
        var dot = new Ellipse { Width = 6 * unit, Height = 6 * unit, Fill = orb };
        Canvas.SetLeft(dot, 9 * unit);
        Canvas.SetTop(dot, 9 * unit);
        canvas.Children.Add(dot);
        Content = canvas;
        IsTabStop = false;
        Paint();
        Palette.Changed += Paint;
        Unloaded += (_, _) => Palette.Changed -= Paint;
        Loaded += (_, _) => { Palette.Changed -= Paint; Palette.Changed += Paint; Paint(); };
    }

    private void Paint()
    {
        var colors = AccentColors.Current;
        ink.GradientStops.Clear();
        ink.GradientStops.Add(new GradientStop { Color = colors.AccentText, Offset = 0 });
        ink.GradientStops.Add(new GradientStop { Color = colors.AccentDeep, Offset = 0.5 });
        ink.GradientStops.Add(new GradientStop { Color = colors.Accent2, Offset = 1 });
        orb.GradientStops.Clear();
        var stops = OrbStops(ColorTheme.Current);
        for (var i = 0; i < stops.Length; i++) orb.GradientStops.Add(new GradientStop { Color = stops[i], Offset = i / 2.0 });
    }

    /// The small orb's three stops, light to deep: drawn for Indigo round its light `accent2` (#1FA5EE), and moved round the theme's own.
    public static Color[] OrbStops(ColorTheme theme)
    {
        Color[] drawn = [Color.FromArgb(255, 158, 227, 255), Color.FromArgb(255, 31, 166, 237), Color.FromArgb(255, 23, 135, 222)];
        return [.. drawn.Select(c => ThemeShift.Of(c, Palette.Hex(0x1FA5EE), theme.Light.Accent2.Color))];
    }
}

public sealed partial class SamOrb : UserControl
{
    private static readonly Windows.UI.ViewManagement.UISettings settings = new();

    private readonly Grid host = new();
    private readonly double size;
    private readonly bool showsAura;
    private readonly bool animated;
    private MoodType mood;
    private double level;
    private VoiceLevelMeter? voice;
    private OrbColors colors = new(ColorTheme.Current);
    private SamOrbLayerView? live;
    private Image? still;
    private Grid? flat;
    private bool built;
    // The flat stand-in: a calm body colour, a little lighter at the upper middle, a cool light pooled low on the right, and a deep rim; it
    // has no white highlight. Two radial lights draw that: the body, and the cool pool over it.
    private readonly RadialGradientBrush sphere = new() { MappingMode = BrushMappingMode.RelativeToBoundingBox, Center = new Point(0.42, 0.4), GradientOrigin = new Point(0.42, 0.4), RadiusX = 0.66, RadiusY = 0.66 };
    private readonly RadialGradientBrush pool = new() { MappingMode = BrushMappingMode.RelativeToBoundingBox, Center = new Point(0.66, 0.68), GradientOrigin = new Point(0.66, 0.68), RadiusX = 0.4, RadiusY = 0.4 };

    /// `size` is the sphere's diameter: the halo and ripples spill outside it without taking space.
    public SamOrb(MoodType mood = MoodType.Listening, double size = 132, bool showsAura = true, bool animated = true)
    {
        this.mood = mood;
        this.size = size;
        this.showsAura = showsAura;
        this.animated = animated;
        Width = size;
        Height = size;
        Content = host;
        IsTabStop = false;
        Paint();
        Palette.Changed += Changed;
        Unloaded += (_, _) => Palette.Changed -= Changed;
        Loaded += (_, _) =>
        {
            Palette.Changed -= Changed;
            Palette.Changed += Changed;
            Changed();
        };
        Build();
    }

    public MoodType Mood
    {
        get => mood;
        set
        {
            if (mood == value) return;
            mood = value;
            Apply();
        }
    }

    /// The microphone's level, 0…1, used only while hearing.
    public double Level
    {
        get => level;
        set
        {
            if (level == value) return;
            level = value;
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

    /// The theme's two brand colours as the orb's own flat stand-in draws them (its dark tones in either appearance): Indigo's indigo into cyan.
    public static Color[] Brand
    {
        get
        {
            var tones = ColorTheme.Current.Dark;
            return [tones.Accent.Color, tones.Accent2.Color];
        }
    }

    /// Windows' animation effects are off, or the app's own Reduce animations is on (`Motion.Enabled`, read here from one `UISettings`).
    private static bool ReduceMotion => Motion.Reduced || !settings.AnimationsEnabled;

    private double Side => size + CanvasMargin(size, showsAura) * 2;

    private OrbInputs Inputs() => new()
    {
        Mood = mood, Microphone = level, ReduceMotion = ReduceMotion, Dark = Palette.IsDark, Aura = showsAura,
        Radius = (float)(size / Side), Colors = colors,
    };

    private void Build()
    {
        if (built) return;
        built = true;
        var margin = CanvasMargin(size, showsAura);
        var renderer = SamOrbRenderer.Shared;
        if (renderer is not null && animated)
        {
            live = new SamOrbLayerView(renderer)
            {
                Width = Side, Height = Side, Margin = new Thickness(-margin),
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            };
            live.Failed += ShowFlat;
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
                Width = Side, Height = Side, Margin = new Thickness(-margin), Stretch = Stretch.Fill, IsHitTestVisible = false,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            };
            host.Children.Add(still);
            DrawStill();
        }
        else
        {
            ShowFlat();
        }
    }

    /// Tells the live orb what it shows now; the render thread takes it up on its next frame.
    private void Apply()
    {
        if (live is null) return;
        live.ReduceMotionSeen = ReduceMotion;
        live.Loop.Update(Inputs(), voice);
    }

    private void Changed()
    {
        Paint();
        if (colors.Id != ColorTheme.Current.Id) colors = new OrbColors(ColorTheme.Current);
        Apply();
        if (still is not null) DrawStill();
    }

    /// The shader's settled frame for the mood at the display's scale, as a picture (the still marks).
    private void DrawStill()
    {
        if (still is null) return;
        var rasterization = XamlRoot?.RasterizationScale ?? 2;
        var pixels = (int)Math.Max(1, Math.Round(Side * rasterization));
        var picture = SamOrbRenderer.Shared?.Image(OrbMotion.Still(Inputs()), pixels, pixels);
        if (picture is null)
        {
            ShowFlat();
            return;
        }
        var bitmap = new WriteableBitmap(pixels, pixels);
        bitmap.PixelBuffer.AsStream().Write(picture.Bgra, 0, picture.Bgra.Length);
        bitmap.Invalidate();
        still.Source = bitmap;
    }

    /// The flat stand-in, for when there is no Direct3D device, or it was lost.
    private void ShowFlat()
    {
        if (flat is not null) return;
        if (live is not null) host.Children.Remove(live);
        if (still is not null) host.Children.Remove(still);
        live = null;
        still = null;
        flat = new Grid { Width = size, Height = size };
        flat.Children.Add(new Ellipse { Width = size, Height = size, Fill = sphere });
        flat.Children.Add(new Ellipse { Width = size, Height = size, Fill = pool });
        host.Children.Add(flat);
        Paint();
    }

    private void Paint()
    {
        var orb = ColorTheme.Current.OrbColors;
        var body = orb.Body.Color;
        var deep = Palette.IsDark ? Mix(orb.DeepLight.Color, orb.DeepDark.Color, 0.5) : orb.DeepLight.Color;
        sphere.GradientStops.Clear();
        (Color Color, double Offset)[] stops = [(Mix(body, orb.Ice.Color, 0.25), 0), (body, 0.42), (Mix(body, deep, 0.55), 0.74), (deep, 0.95)];
        foreach (var (color, offset) in stops) sphere.GradientStops.Add(new GradientStop { Color = color, Offset = offset });
        var cool = Mix(body, orb.Highlight.Color, 0.55);
        pool.GradientStops.Clear();
        pool.GradientStops.Add(new GradientStop { Color = Palette.WithAlpha(cool, 0.85), Offset = 0 });
        pool.GradientStops.Add(new GradientStop { Color = Palette.WithAlpha(cool, 0), Offset = 1 });
    }

    private static Color Mix(Color a, Color b, double t) => Color.FromArgb(255,
        (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));
}
#endif
