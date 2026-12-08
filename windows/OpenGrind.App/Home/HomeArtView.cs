using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace OpenGrind.App;

/// One start for every drawing on a Home, so they move in step as the design's do. Home makes a new one each time it appears.
public sealed class HomeArtClock
{
    private DateTimeOffset? start;

    public DateTimeOffset StartIfNeeded()
    {
        start ??= DateTimeOffset.Now;
        return start.Value;
    }

    /// Whether the window is in front: the drawings stop while it isn't, as the Mac's stop in an app you aren't using.
    public static bool WindowActive { get; private set; } = true;
    /// The shared tour draws the finished frame: nothing moves while it runs.
    public static bool Still { get; set; }
    public static event Action? RunningChanged;

    public static void SetWindowActive(bool active)
    {
        if (WindowActive == active) return;
        WindowActive = active;
        RunningChanged?.Invoke();
    }

    /// The drawings move only on a window in front, on a page that is showing, with animations on. Anything else stops them.
    public static bool Runs(bool visible, bool active, bool reduceMotion) => visible && active && !reduceMotion && !Still;
}

/// A Home card's drawing: one XAML shape for each element of the design's SVG, a group's children in a canvas of its own so a group's
/// opacity composites as SVG's does. Each shape's own values are the drawing's finished frame, which is what shows with animations off,
/// before the motion starts and in the tour's pictures. The motion is a storyboard of the design's keyframes on top, paused, not taken
/// away, whenever it must stop. Opacity and transforms run on the compositor; only the two dashes (the comet and the wires) are drawn
/// each frame.
public sealed partial class HomeArt : UserControl
{
    public HomeArtKind Kind { get; }
    private readonly HomeArtClock clock;
    private readonly Canvas canvas = new();
    private readonly List<(Path Shape, HomeArtStyle Style)> shapes = [];
    private readonly Storyboard motion = new() { RepeatBehavior = RepeatBehavior.Forever, Duration = TimeSpan.FromSeconds(HomeArtMotion.Duration) };
    private bool started;

    public HomeArt(HomeArtKind kind, HomeArtClock clock)
    {
        Kind = kind;
        this.clock = clock;
        var scene = HomeArtScene.Of(kind);
        canvas.Width = scene.ViewBox.Width;
        canvas.Height = scene.ViewBox.Height;
        foreach (var node in scene.Nodes) canvas.Children.Add(Element(node));
        Content = new Viewbox { Stretch = Stretch.Uniform, Child = canvas };
        IsHitTestVisible = false;
        IsTabStop = false;
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        Paint();
        Loaded += (_, _) =>
        {
            Palette.Changed += Paint;
            HomeArtClock.RunningChanged += UpdateRunning;
            Paint();
            UpdateRunning();
        };
        Unloaded += (_, _) =>
        {
            Palette.Changed -= Paint;
            HomeArtClock.RunningChanged -= UpdateRunning;
            motion.Stop();
            started = false;
        };
    }

    private UIElement Element(HomeArtNode node)
    {
        var style = node.Style;
        var still = HomeArtFrame.Still(style);
        FrameworkElement made;
        var transform = new CompositeTransform { TranslateX = still.Translate.X, TranslateY = still.Translate.Y };
        if (node.Outline is { } outline)
        {
            var path = new Path { Data = Geometry(outline), StrokeThickness = style.StrokeWidth ?? 1 };
            path.StrokeStartLineCap = path.StrokeEndLineCap = style.RoundCap == true ? PenLineCap.Round : PenLineCap.Flat;
            path.StrokeLineJoin = style.RoundJoin == true ? PenLineJoin.Round : PenLineJoin.Miter;
            if (style.FillBox == true)
            {
                // A scale is about the element's own middle.
                var box = outline.Bounds;
                transform.CenterX = box.X + box.Width / 2;
                transform.CenterY = box.Y + box.Height / 2;
            }
            if (style.Dash is { } dash)
            {
                // `pathLength="100"`: the dash and its offset are hundredths of the path, and XAML counts both in stroke widths.
                var unit = outline.Length / 100 / path.StrokeThickness;
                path.StrokeDashArray = [dash * unit, 1000];
                path.StrokeDashOffset = (style.DashOffset ?? 0) * unit;
                path.Tag = unit;
            }
            shapes.Add((path, style));
            made = path;
        }
        else
        {
            var group = new Canvas();
            foreach (var child in node.Children) group.Children.Add(Element(child));
            made = group;
        }
        made.Opacity = still.Opacity;
        made.RenderTransform = transform;
        AddMotion(made, transform, node, style);
        return made;
    }

    private static PathGeometry Geometry(HomeArtOutline outline)
    {
        var geometry = new PathGeometry();
        foreach (var f in outline.Figures)
        {
            var figure = new PathFigure { StartPoint = f.Start, IsClosed = f.Closed, IsFilled = true };
            foreach (var s in f.Segments)
            {
                figure.Segments.Add(s.Control1 is { } c1 && s.Control2 is { } c2
                    ? new BezierSegment { Point1 = c1, Point2 = c2, Point3 = s.End }
                    : new LineSegment { Point = s.End });
            }
            geometry.Figures.Add(figure);
        }
        return geometry;
    }

    /// The design's colours for this appearance and colour theme. Colour never moves.
    private void Paint()
    {
        var dark = Palette.IsDark;
        foreach (var (shape, style) in shapes)
        {
            shape.Fill = style.Fill is HomeArtStyle.Paint.Token f ? new SolidColorBrush(f.Value.Color(dark, ColorTheme.Current)) : null;
            shape.Stroke = style.Stroke is HomeArtStyle.Paint.Token s ? new SolidColorBrush(s.Value.Color(dark, ColorTheme.Current)) : null;
        }
    }

    // Motion

    /// The element's keyframes, as the storyboard's: the same key times and timings, started where the shared clock says.
    private void AddMotion(FrameworkElement element, CompositeTransform transform, HomeArtNode node, HomeArtStyle style)
    {
        if (style.Animation is not { } name || !HomeArtMotion.All.TryGetValue(name, out var m)) return;
        var timing = style.Timing ?? HomeArtTiming.EaseInOut;
        var still = HomeArtFrame.Still(style);
        void Add(DependencyObject target, string property, List<(double Time, double Value)> keys, Func<double, double>? map = null, bool dependent = false)
        {
            if (keys.Count < 2) return;
            var animation = new DoubleAnimationUsingKeyFrames { EnableDependentAnimation = dependent };
            foreach (var frame in Rotated(keys, timing, node.Delay)) animation.KeyFrames.Add(frame.Make(map ?? (v => v)));
            Storyboard.SetTarget(animation, target);
            Storyboard.SetTargetProperty(animation, property);
            motion.Children.Add(animation);
        }
        Add(element, "Opacity", m.Keys(HomeArtProperty.Opacity, still.Opacity));
        var xs = m.Keys(HomeArtProperty.TranslateX, still.Translate.X);
        var ys = m.Keys(HomeArtProperty.TranslateY, still.Translate.Y);
        var sys = m.Keys(HomeArtProperty.ScaleY, 1);
        if (xs.Any(k => k.Value != 0) || still.Translate.X != 0) Add(transform, "TranslateX", xs);
        if (ys.Any(k => k.Value != 0) || still.Translate.Y != 0) Add(transform, "TranslateY", ys);
        if (sys.Any(k => k.Value != 1)) Add(transform, "ScaleY", sys);
        if (style.Dash is not null && element is Path path && path.Tag is double unit)
        {
            Add(path, "StrokeDashOffset", m.Keys(HomeArtProperty.DashOffset, style.DashOffset ?? 0), v => v * unit, dependent: true);
        }
    }

    /// One key of the storyboard: its time in the loop, its value, and how the motion reaches it.
    private sealed record Key(double Time, double Value, HomeArtTiming? Arrival)
    {
        public DoubleKeyFrame Make(Func<double, double> map)
        {
            var time = KeyTime.FromTimeSpan(TimeSpan.FromSeconds(Time * HomeArtMotion.Duration));
            var value = map(Value);
            return Arrival switch
            {
                HomeArtTiming.Linear => new LinearDoubleKeyFrame { KeyTime = time, Value = value },
                HomeArtTiming.EaseInOut => new SplineDoubleKeyFrame
                {
                    KeyTime = time, Value = value,
                    KeySpline = new KeySpline { ControlPoint1 = new Point(0.42, 0), ControlPoint2 = new Point(0.58, 1) },
                },
                _ => new DiscreteDoubleKeyFrame { KeyTime = time, Value = value },
            };
        }
    }

    /// The keys as a loop that starts `delay` seconds into the design's: a storyboard has no negative delay, and every drawing starts
    /// together. The segment the loop's start falls in is split there; a moving one is sampled in straight steps so its shape holds.
    private static List<Key> Rotated(List<(double Time, double Value)> keys, HomeArtTiming timing, double delay)
    {
        var shift = (-delay / HomeArtMotion.Duration % 1 + 1) % 1;
        double At(double phase) => HomeArtMotion.Value(keys, timing, phase * HomeArtMotion.Duration, 0);
        // One pass over the design's loop from `shift` round to `shift` again, as (phase, value, arrival) in the design's own time.
        var points = new List<Key> { new(0, At(shift), null) };
        var offset = -shift;
        void Add(Key key) => points.Add(key with { Time = key.Time + offset });
        void Segment(int i, double from, double to)
        {
            var (a, b) = (keys[i - 1], keys[i]);
            from = Math.Max(from, a.Time);
            to = Math.Min(to, b.Time);
            if (to <= from) return;
            if (timing == HomeArtTiming.Hold)
            {
                if (to == b.Time) Add(new Key(to, b.Value, HomeArtTiming.Hold));
                return;
            }
            var whole = from == a.Time && to == b.Time;
            if (whole || a.Value == b.Value) { Add(new Key(to, to == b.Time ? b.Value : At(to), whole ? timing : HomeArtTiming.Linear)); return; }
            for (var step = 1; step <= 12; step++)
            {
                var t = from + (to - from) * step / 12;
                Add(new Key(t, step == 12 && to == b.Time ? b.Value : At(t), HomeArtTiming.Linear));
            }
        }
        for (var i = 1; i < keys.Count; i++) Segment(i, shift, 1);
        // The loop wraps: 100% back to 0%, at once.
        if (shift > 0)
        {
            offset = 1 - shift;
            Add(new Key(0, keys[0].Value, null));
            for (var i = 1; i < keys.Count; i++) Segment(i, 0, shift);
        }
        return points;
    }

    private void UpdateRunning()
    {
        var runs = HomeArtClock.Runs(Visibility == Visibility.Visible, HomeArtClock.WindowActive, !Motion.Enabled);
        if (runs)
        {
            if (!started)
            {
                started = true;
                motion.Begin();
                var elapsed = (DateTimeOffset.Now - clock.StartIfNeeded()).TotalSeconds % HomeArtMotion.Duration;
                motion.Seek(TimeSpan.FromSeconds(elapsed));
            }
            else motion.Resume();
        }
        else if (started) motion.Pause();
    }
}
