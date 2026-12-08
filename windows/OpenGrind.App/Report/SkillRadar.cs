// Drawn with XAML shapes in place of SwiftUI's Canvas: the rings, the shape and its points are polygons and ellipses on a Canvas, the glow
// under the shape is two wider, fainter strokes (no blur filter), and the entrance is redrawn on each frame the way the Mac's is.
using OpenGrind.Core;
#if !OG_PURE
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;
#endif

namespace OpenGrind.App;

/// One skill as a radar draws it: an interview report's rubric dimension out of 5, or a Codebase review's out of 4.
public sealed record SkillScore
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Score { get; set; }

    public SkillScore(string id, string name, int score)
    {
        Id = id; Name = name; Score = score;
    }

    public SkillScore(RubricDimension dimension, int score) : this(RawEnum.Of(dimension), Format.RubricDimension(dimension), score) { }
}

/// Where everything on the radar goes, as plain geometry so it is tested without a window. The
/// first skill is straight up and the rest go clockwise.
public sealed record RadarGeometry
{
    /// A place on the chart, in points from its top left (Swift's `CGPoint`).
    public readonly record struct Point(double X, double Y);

    public Point Center { get; set; }
    public double Radius { get; set; }
    public int Count { get; set; }
    /// The top score, the outer ring: 5 for an interview's skills, 4 for a Codebase round's. Every scale fills the same circle,
    /// so a full mark reaches the same ring whichever it is.
    public int MaxScore { get; set; } = 5;

    public RadarGeometry(Point center, double radius, int count, int maxScore = 5)
    {
        Center = center; Radius = radius; Count = count; MaxScore = maxScore;
    }

    public double Angle(int index) => -Math.PI / 2 + 2 * Math.PI * index / Math.Max(Count, 1);

    /// The point `value` (0 to the top score) out along a skill's axis.
    public Point PointAt(int index, double value)
    {
        var distance = Radius * (value / MaxScore);
        return new Point(Center.X + distance * Math.Cos(Angle(index)), Center.Y + distance * Math.Sin(Angle(index)));
    }

    /// Where a skill's label is anchored, outside the outer ring.
    public Point LabelPoint(int index, double gap) =>
        new(Center.X + (Radius + gap) * Math.Cos(Angle(index)), Center.Y + (Radius + gap) * Math.Sin(Angle(index)));

    /// Where a label of this width starts: out from the chart on the side its axis points to, and never left of the chart's frame, which is the page's margin.
    public double LabelX(int index, double gap, double width)
    {
        var anchor = LabelPoint(index, gap).X;
        var side = Math.Cos(Angle(index));
        var start = Math.Abs(side) < 0.25 ? anchor - width / 2 : side > 0 ? anchor : anchor - width;
        return Math.Max(start, 0);
    }

    /// Where a label of this size goes, before any clamping: out from the chart on the side its axis points to, standing on its anchor above
    /// the chart and hanging from it below.
    public (double X, double Y, double Width, double Height) LabelBox(int index, double gap, (double Width, double Height) size)
    {
        var at = LabelPoint(index, gap);
        double side = Math.Cos(Angle(index)), sine = Math.Sin(Angle(index));
        var x = Math.Abs(side) < 0.25 ? at.X - size.Width / 2 : side > 0 ? at.X : at.X - size.Width;
        var y = sine < -0.5 ? at.Y - size.Height : sine > 0.5 ? at.Y : at.Y - size.Height / 2;
        return (x, y, size.Width, size.Height);
    }

    /// A chart of `radius` with its labels (each one's size, in axis order) set `gap` out, moved so the chart and every label sit inside a frame
    /// from its top left, and that frame's size: nothing to spare round the edges.
    public static (RadarGeometry Geometry, double Width, double Height) Fitted(double radius, List<(double Width, double Height)> labels, double gap, int maxScore = 5)
    {
        var origin = new RadarGeometry(new Point(0, 0), radius, labels.Count, maxScore);
        if (labels.Count == 0) return (origin, 0, 0);
        double minX = double.PositiveInfinity, minY = double.PositiveInfinity, maxX = double.NegativeInfinity, maxY = double.NegativeInfinity;
        for (var index = 0; index < labels.Count; index++)
        {
            var p = origin.PointAt(index, maxScore);
            var label = origin.LabelBox(index, gap, labels[index]);
            minX = Math.Min(minX, Math.Min(p.X, label.X));
            minY = Math.Min(minY, Math.Min(p.Y, label.Y));
            maxX = Math.Max(maxX, Math.Max(p.X, label.X + label.Width));
            maxY = Math.Max(maxY, Math.Max(p.Y, label.Y + label.Height));
        }
        var geometry = new RadarGeometry(new Point(-minX, -minY), radius, labels.Count, maxScore);
        return (geometry, Math.Ceiling(maxX - minX), Math.Ceiling(maxY - minY));
    }

    /// The axis a point is over: near the chart, and closest by angle. Null away from it.
    public int? Axis(Point location, double reach)
    {
        double dx = location.X - Center.X, dy = location.Y - Center.Y;
        var distance = Math.Sqrt(dx * dx + dy * dy);
        if (!(Count > 0 && distance > 8 && distance <= Radius + reach)) return null;
        var angle = Math.Atan2(dy, dx);
        double Gap(int i)
        {
            var d = Math.Abs(angle - Angle(i)) % (2 * Math.PI);
            return Math.Min(d, 2 * Math.PI - d);
        }
        // `min` keeps the first of equals, as Swift's does.
        int? best = null;
        for (var i = 0; i < Count; i++) if (best is null || Gap(i) < Gap(best.Value)) best = i;
        return best;
    }
}

/// The report's centrepiece: a person's skills as one shape, so the strong and the weak sides show
/// at a glance. Hovering an axis, or the skill's row beside it, picks that skill out in both.
public sealed partial class SkillRadar
#if !OG_PURE
    : UserControl
#endif
{
    /// The earlier attempt's score on each skill in order, or null unless it scored every one: a shape with a missing corner
    /// would say a zero that wasn't given.
    public static List<int>? EarlierScores(List<SkillScore> skills, Dictionary<string, int>? earlier)
    {
        if (earlier is null || skills.Count == 0) return null;
        var values = skills.Where(s => earlier.ContainsKey(s.Id)).Select(s => earlier[s.Id]).ToList();
        return values.Count == skills.Count ? values : null;
    }
}

#if !OG_PURE
public sealed partial class SkillRadar : UserControl
{
    private readonly List<SkillScore> skills;
    private readonly int maxScore;
    private readonly Size frameSize;
    private readonly List<int>? earlier;
    private readonly Action<string?>? onFocus;
    private readonly RadarGeometry layout;
    private string? focused;
    private double progress;

    /// The chart's radius, and how far out its labels stand: with five skills' names the whole chart is about 270 points across, a
    /// small picture beside the page's words, not its centrepiece.
    public const double Radius = 62;
    public const double LabelGap = 8;

    /// The chart's frame for these skills: the chart and its labels, nothing more, so a note under it and words beside it sit close.
    public static Size FrameSize(List<SkillScore> skills, int maxScore = 5)
    {
        var fit = Fit(skills, maxScore);
        return new Size(fit.Width, fit.Height);
    }

    private static (RadarGeometry Geometry, double Width, double Height) Fit(List<SkillScore> skills, int maxScore) =>
        RadarGeometry.Fitted(Radius, skills.Select(s => LabelSize(s.Name)).ToList(), LabelGap, maxScore);

    /// A label's size at its picked-out weight and scale, so picking it out never pushes it past the frame.
    public static (double Width, double Height) LabelSize(string name)
    {
        var text = Ui.Text(name, 12.5, Palette.Label2, FontWeights.SemiBold);
        text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return (Math.Ceiling(text.DesiredSize.Width * 1.04), Math.Ceiling(text.DesiredSize.Height));
    }

    // What is drawn
    private readonly Canvas canvas = new() { Background = new SolidColorBrush(Colors.Transparent) };
    private readonly List<Polygon> bands = [];
    private readonly List<Polygon> levels = [];
    private readonly List<Line> spokes = [];
    private Polygon? earlierShape;
    private readonly Polygon glowWide = new() { StrokeLineJoin = PenLineJoin.Round };
    private readonly Polygon glowNear = new() { StrokeLineJoin = PenLineJoin.Round };
    private readonly Polygon fill = new();
    private readonly Polygon edge = new() { StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
    private readonly List<(Ellipse Halo, Ellipse Dot)> points = [];
    private readonly List<TextBlock> labels = [];
    private readonly LinearGradientBrush fillBrush = Diagonal();
    private readonly LinearGradientBrush edgeBrush = Diagonal();

    private static LinearGradientBrush Diagonal() => new()
    {
        StartPoint = new Point(0, 0), EndPoint = new Point(1, 1),
        GradientStops = { new GradientStop { Offset = 0 }, new GradientStop { Offset = 1 } },
    };

    public SkillRadar(List<SkillScore> skills, Action<string?>? onFocus = null, int maxScore = 5, Dictionary<string, int>? earlier = null)
    {
        this.skills = skills;
        this.onFocus = onFocus;
        this.maxScore = maxScore;
        this.earlier = EarlierScores(skills, earlier);
        var fit = Fit(skills, maxScore);
        layout = fit.Geometry;
        frameSize = new Size(fit.Width, fit.Height);
        var size = frameSize;
        canvas.Width = size.Width;
        canvas.Height = size.Height;
        // From the top left: a long label on the right would otherwise widen the stack and move the whole chart past the page's margin.
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Top;
        Width = size.Width;
        Height = size.Height;
        IsTabStop = false;
        Content = canvas;
        Build();
        AutomationProperties.SetName(this, $"Skills out of {maxScore}");
        AutomationProperties.SetFullDescription(this, string.Join(", ", skills.Select(s => $"{s.Name} {s.Score}"))
            + (this.earlier is { } e ? "; last time " + string.Join(", ", skills.Zip(e, (s, v) => $"{s.Name} {v}")) : ""));

        canvas.PointerMoved += (_, a) =>
        {
            var at = a.GetCurrentPoint(canvas).Position;
            var index = layout.Axis(new RadarGeometry.Point(at.X, at.Y), 44);
            Pick(index is { } i ? skills[i].Id : null);
        };
        canvas.PointerExited += (_, _) => Pick(null);
        Loaded += (_, _) => { Palette.Changed += Repaint; Repaint(); Enter(); };
        Unloaded += (_, _) => { Palette.Changed -= Repaint; Rendering(false); };
    }

    /// The skill picked out, here or on its row beside the chart. Setting it picks the same skill out in the chart.
    public string? Focused
    {
        get => focused;
        set
        {
            if (focused == value) return;
            focused = value;
            Restyle();
        }
    }

    private void Pick(string? id)
    {
        if (focused == id) return;
        Focused = id;
        onFocus?.Invoke(id);
    }

    private int? FocusedIndex => skills.FindIndex(s => s.Id == focused) is var i && i >= 0 ? i : null;

    private static Windows.Foundation.Point Pt(RadarGeometry.Point p) => new(p.X, p.Y);

    private static PointCollection Ring(RadarGeometry geometry, IEnumerable<int> indices, Func<int, double> value)
    {
        var points = new PointCollection();
        foreach (var i in indices) points.Add(Pt(geometry.PointAt(i, value(i))));
        return points;
    }

    private void Build()
    {
        var all = Enumerable.Range(0, skills.Count).ToList();
        // Bands, outermost first, so each step reads as a level to reach.
        for (var level = maxScore; level >= 1; level--)
        {
            var band = new Polygon { Points = Ring(layout, all, _ => level), Fill = level % 2 == 1 ? Palette.RadarBand : Palette.Panel };
            bands.Add(band);
            canvas.Children.Add(band);
        }
        for (var level = 1; level <= maxScore; level++)
        {
            var outer = level == maxScore;
            var ring = new Polygon { Points = Ring(layout, all, _ => level), Stroke = outer ? Palette.Line2 : Palette.Line, StrokeThickness = 1 };
            levels.Add(ring);
            canvas.Children.Add(ring);
        }
        foreach (var index in all)
        {
            var end = layout.PointAt(index, maxScore);
            var spoke = new Line { X1 = layout.Center.X, Y1 = layout.Center.Y, X2 = end.X, Y2 = end.Y, Stroke = Palette.Line, StrokeThickness = 1 };
            spokes.Add(spoke);
            canvas.Children.Add(spoke);
        }
        // No numbers on the rings: at this size they crowd the middle, and the skills' rows give each score.
        // The earlier attempt: a dashed outline, quiet, so this attempt's shape reads first and the change shows against it.
        if (earlier is { } scores)
        {
            earlierShape = new Polygon
            {
                Points = Ring(layout, all, i => scores[i]), Stroke = Palette.Faded(Palette.Label3, 0.8), StrokeThickness = 1.5,
                StrokeLineJoin = PenLineJoin.Round, StrokeDashArray = [4 / 1.5, 3 / 1.5],
            };
            canvas.Children.Add(earlierShape);
        }
        glowWide.StrokeThickness = 9;
        glowNear.StrokeThickness = 5;
        fill.Fill = fillBrush;
        edge.Stroke = edgeBrush;
        edge.StrokeThickness = 2.5;
        foreach (var shape in new[] { glowWide, glowNear, fill, edge }) canvas.Children.Add(shape);
        foreach (var _ in all)
        {
            var halo = new Ellipse { Width = 26, Height = 26, Fill = Palette.AccentTint, Stroke = Palette.AccentRing, StrokeThickness = 1, Visibility = Visibility.Collapsed };
            var dot = new Ellipse { Fill = Palette.Panel, StrokeThickness = 2.5 };
            points.Add((halo, dot));
            canvas.Children.Add(halo);
            canvas.Children.Add(dot);
        }
        foreach (var skill in skills)
        {
            var label = Ui.Text(skill.Name, 12.5, Palette.Label2, FontWeights.Medium);
            label.RenderTransformOrigin = new Point(0.5, 0.5);
            label.RenderTransform = new ScaleTransform { ScaleX = 1, ScaleY = 1 };
            labels.Add(label);
            canvas.Children.Add(label);
        }
        Place();
        Restyle();
    }

    /// How far out a point has come, 0 to 1 and a touch past it before settling.
    private double Reach(int index)
    {
        var count = Math.Max(skills.Count, 1);
        var start = 0.32 * index / count;
        var t = Math.Min(Math.Max((progress - start) / (1 - start), 0), 1);
        // Ease out with a small overshoot.
        const double s = 1.25;
        var u = t - 1;
        return u * u * ((s + 1) * u + s) + 1;
    }

    /// The shape and its points at the entrance's progress.
    private void Place()
    {
        var all = Enumerable.Range(0, skills.Count).ToList();
        // One collection for each shape: a XAML collection has one owner.
        foreach (var shape in new[] { glowWide, glowNear, fill, edge }) shape.Points = Ring(layout, all, i => skills[i].Score * Reach(i));
        for (var i = 0; i < skills.Count; i++)
        {
            var p = layout.PointAt(i, skills[i].Score * Reach(i));
            var on = i == FocusedIndex;
            var r = on ? 6 : 4.5;
            var (halo, dot) = points[i];
            Canvas.SetLeft(halo, p.X - 13);
            Canvas.SetTop(halo, p.Y - 13);
            dot.Width = dot.Height = 2 * r;
            Canvas.SetLeft(dot, p.X - r);
            Canvas.SetTop(dot, p.Y - r);
        }
        // Gradients run over the shape's own box.
        PlaceLabels();
    }

    /// The skill's name, set out from the chart on the side its axis points to. Its score is on its row beside the chart.
    private void PlaceLabels()
    {
        for (var i = 0; i < labels.Count; i++)
        {
            var label = labels[i];
            label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var (w, h) = (label.DesiredSize.Width, label.DesiredSize.Height);
            var gap = LabelGap;
            var at = layout.LabelPoint(i, gap);
            // Above the chart, the label stands on its anchor; below, it hangs from it.
            var sine = Math.Sin(layout.Angle(i));
            var top = sine < -0.5 ? at.Y - h : sine > 0.5 ? at.Y : at.Y - h / 2;
            Canvas.SetLeft(label, layout.LabelX(i, gap, w));
            Canvas.SetTop(label, top);
        }
    }

    /// What follows the focus: the picked axis and its point, the name set out and the others dimmed.
    private void Restyle()
    {
        var focusedIndex = FocusedIndex;
        for (var i = 0; i < skills.Count; i++)
        {
            var on = i == focusedIndex;
            spokes[i].Stroke = on ? Palette.AccentRing : Palette.Line;
            spokes[i].StrokeThickness = on ? 1.5 : 1;
            var (halo, dot) = points[i];
            halo.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
            dot.Stroke = on ? Palette.AccentColor : Palette.AccentStroke;
            var label = labels[i];
            Font.Ui(label, 12.5, on ? FontWeights.SemiBold : FontWeights.Medium);
            label.Foreground = on ? Palette.Label : Palette.Label2;
            label.Opacity = focused is not null && !on ? 0.45 : 1;
            var scaleTransform = (ScaleTransform)label.RenderTransform;
            scaleTransform.ScaleX = scaleTransform.ScaleY = on ? 1.04 : 1;
        }
        Place();
    }

    /// The accent's own colours: read again after a change of theme or appearance.
    private void Repaint()
    {
        var dark = Palette.IsDark;
        var accent = Palette.AccentColor.Color;
        var accent2 = Palette.Accent2.Color;
        fillBrush.GradientStops[0].Color = Palette.WithAlpha(accent, dark ? 0.42 : 0.26);
        fillBrush.GradientStops[1].Color = Palette.WithAlpha(accent2, dark ? 0.26 : 0.18);
        edgeBrush.GradientStops[0].Color = accent;
        edgeBrush.GradientStops[1].Color = accent2;
        // The shadow under the edge, in two strokes each fainter and wider than the one before.
        var glow = dark ? 0.55 : 0.32;
        glowNear.Stroke = new SolidColorBrush(Palette.WithAlpha(accent, glow * 0.35));
        glowWide.Stroke = new SolidColorBrush(Palette.WithAlpha(accent, glow * 0.16));
    }

    // The entrance: from the middle outward, each point a little after the one before it.

    private DateTimeOffset begun;
    private bool rendering;

    private const double Duration = 1.05, Delay = 0.1;

    private void Enter()
    {
        if (progress > 0) return;
        if (!Motion.Enabled || HomeArtClock.Still) { progress = 1; Place(); return; }
        begun = DateTimeOffset.Now;
        Place();
        Rendering(true);
    }

    private void Rendering(bool on)
    {
        if (on == rendering) return;
        rendering = on;
        if (on) CompositionTarget.Rendering += Frame; else CompositionTarget.Rendering -= Frame;
    }

    private void Frame(object? sender, object e)
    {
        var t = ((DateTimeOffset.Now - begun).TotalSeconds - Delay) / Duration;
        if (t >= 1) { progress = 1; Rendering(false); }
        else progress = Curve(Math.Max(t, 0));
        Place();
    }

    /// SwiftUI's `.timingCurve(0.2, 0.9, 0.25, 1)`: the cubic Bezier solved for x, then read at y.
    private static double Curve(double x)
    {
        const double x1 = 0.2, y1 = 0.9, x2 = 0.25, y2 = 1;
        double Bez(double a, double b, double s) => 3 * a * s * (1 - s) * (1 - s) + 3 * b * s * s * (1 - s) + s * s * s;
        double lo = 0, hi = 1, mid = x;
        for (var i = 0; i < 24; i++)
        {
            mid = (lo + hi) / 2;
            if (Bez(x1, x2, mid) < x) lo = mid; else hi = mid;
        }
        return Bez(y1, y2, mid);
    }
}

/// The radar's own colour tokens, which `Palette` has no place for.
internal static class RadarBandBrush
{
    private static Color Make(bool dark) => dark ? Palette.Rgba(255, 255, 255, 0.022) : Palette.Rgba(20, 24, 52, 0.022);

    public static SolidColorBrush Instance { get; } = Start();

    private static SolidColorBrush Start()
    {
        var brush = new SolidColorBrush(Make(Palette.IsDark));
        Palette.Changed += () => brush.Color = Make(Palette.IsDark);
        return brush;
    }
}

/// `Palette`'s extension in SkillRadar.swift: the radar's alternating bands and a score's colour. (A C# 14 extension block can't hold a
/// stored property, so the band's brush lives in `RadarBandBrush`.)
public static class SkillRadarExtensions
{
    extension(Palette)
    {
        /// The radar's alternating bands.
        public static SolidColorBrush RadarBand => RadarBandBrush.Instance;

        /// A score's colour: green when strong, red when weak, the neutral text colour between, as
        /// the signal bars do. Colour says something or stays out of the way. On 5: 4 and 5 are strong, 3 between; on 4: 4 is
        /// strong, 3 between; below is weak on either.
        public static SolidColorBrush Skill(int score, int of = 5)
        {
            var share = (double)score / Math.Max(of, 1);
            return share >= 0.8 ? Palette.Positive : share >= 0.6 ? Palette.Label2 : Palette.Negative;
        }
    }
}
#endif
