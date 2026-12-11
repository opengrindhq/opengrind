using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The interviewer's presence: Signal's gradient sphere placeholder for Milestone 3 (Milestone 4 replaces the flat
/// rendering with the live Skia `SKRuntimeEffect` SkSL shader matching macOS Metal and Windows HLSL).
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

    private readonly double size;
    private readonly bool showsAura;
    private readonly Ellipse halo;
    private readonly Ellipse sphere;
    private readonly Ellipse pool;
    private MoodType mood;
    private double level;
    private VoiceLevelMeter? voice;

    public MoodType Mood { get => mood; set => SetMood(value); }
    public double Level { get => level; set => SetLevel(value); }
    public VoiceLevelMeter? Voice { get => voice; set => SetVoice(value); }

    public SamOrb(MoodType mood = MoodType.Listening, double size = 132, bool showsAura = true, bool animated = true)
    {
        _ = animated;
        this.mood = mood;
        this.size = size;
        this.showsAura = showsAura;

        Width = size;
        Height = size;
        Focusable = false;
        ClipToBounds = false;

        halo = new Ellipse
        {
            Width = size * 1.38,
            Height = size * 1.38,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
            IsVisible = showsAura,
        };
        sphere = new Ellipse
        {
            Width = size,
            Height = size,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
        };
        pool = new Ellipse
        {
            Width = size * 0.72,
            Height = size * 0.72,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false,
        };

        var host = new Grid
        {
            Width = size,
            Height = size,
            ClipToBounds = false,
            Children = { halo, sphere, pool },
        };
        Content = host;

        Paint();
        AttachedToVisualTree += (_, _) =>
        {
            Palette.Changed -= Paint;
            Palette.Changed += Paint;
            Paint();
        };
        DetachedFromVisualTree += (_, _) => Palette.Changed -= Paint;
    }

    public void SetMood(MoodType value)
    {
        if (mood == value) return;
        mood = value;
        Paint();
    }

    public void SetLevel(double value)
    {
        level = Math.Clamp(value, 0, 1);
        Paint();
    }

    public void SetVoice(VoiceLevelMeter? meter)
    {
        voice = meter;
        _ = voice;
    }

    private void Paint()
    {
        var accent = AccentColors.Current;
        var alpha = mood switch
        {
            MoodType.Idle => 0.45,
            MoodType.Speaking => 1.0,
            MoodType.Thinking => 0.92,
            MoodType.Hearing => 0.88,
            _ => 0.78,
        };
        sphere.Opacity = alpha;
        sphere.Fill = new RadialGradientBrush
        {
            Center = new RelativePoint(0.42, 0.38, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.42, 0.38, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.68, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.68, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(accent.Accent2, 0.0),
                new GradientStop(accent.Accent, 0.55),
                new GradientStop(accent.AccentDeep, 1.0),
            },
        };
        pool.Fill = new RadialGradientBrush
        {
            Center = new RelativePoint(0.65, 0.68, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.65, 0.68, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.55, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.55, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb((byte)(120 + level * 80), accent.Accent2.R, accent.Accent2.G, accent.Accent2.B), 0.0),
                new GradientStop(Color.FromArgb(0, accent.Accent2.R, accent.Accent2.G, accent.Accent2.B), 1.0),
            },
        };
        if (showsAura)
        {
            var haloAlpha = (byte)Math.Clamp((mood == MoodType.Idle ? 18 : 42) + level * 45, 0, 120);
            halo.Fill = new RadialGradientBrush
            {
                Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
                RadiusX = new RelativeScalar(0.5, RelativeUnit.Relative),
                RadiusY = new RelativeScalar(0.5, RelativeUnit.Relative),
                GradientStops =
                {
                    new GradientStop(Color.FromArgb(haloAlpha, accent.Accent.R, accent.Accent.G, accent.Accent.B), 0.25),
                    new GradientStop(Color.FromArgb(0, accent.Accent.R, accent.Accent.G, accent.Accent.B), 1.0),
                },
            };
        }
    }
}
