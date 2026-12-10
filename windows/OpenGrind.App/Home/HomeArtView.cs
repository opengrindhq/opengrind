using System.Numerics;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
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

    /// Stopped for good rather than paused: with animations off, and in the tour, the drawing shows its finished frame (the Mac takes its
    /// motion away with Reduce Motion).
    public static bool ShowsStill(bool reduceMotion) => reduceMotion || Still;
}

/// A Home card's drawing: one XAML shape for each element of the design's SVG, a group's children in a canvas of its own so a group's
/// opacity composites as SVG's does. Each shape's own values are the drawing's finished frame, which is what shows with animations off,
/// before the motion starts and in the tour's pictures. The motion is a storyboard of the design's keyframes on top, paused, not taken
/// away, whenever it must stop. All of it runs on the compositor, so the UI thread does nothing per frame: opacity and transforms as the
/// storyboard's independent animations, and the two dashes (the comet and the wires) as composition shapes of their own (`DashMotion`),
/// since XAML can only step a dash's offset on the UI thread, redrawing the path every frame.
public sealed partial class HomeArt : UserControl
{
    public HomeArtKind Kind { get; }
    private readonly HomeArtClock clock;
    private readonly Canvas canvas = new();
    private readonly List<(Path Shape, HomeArtStyle Style)> shapes = [];
    private readonly Storyboard motion = new() { RepeatBehavior = RepeatBehavior.Forever, Duration = TimeSpan.FromSeconds(HomeArtMotion.Duration) };
    private readonly List<DashMotion> dashes = [];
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
            Motion.Changed += UpdateRunning;
            Paint();
            UpdateRunning();
        };
        Unloaded += (_, _) =>
        {
            Palette.Changed -= Paint;
            HomeArtClock.RunningChanged -= UpdateRunning;
            Motion.Changed -= UpdateRunning;
            Stop();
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
            }
            shapes.Add((path, style));
            made = path;
            if (DashMotion.Keys(node) is { } keys)
            {
                // The path shows the finished frame (a XAML picture can't see a composition visual); the moving dash is drawn over it, in
                // the same space, while the motion runs. Opacity and transforms go on the pair.
                var host = new Canvas { Width = canvas.Width, Height = canvas.Height, IsHitTestVisible = false };
                var pair = new Canvas();
                pair.Children.Add(path);
                pair.Children.Add(host);
                dashes.Add(new DashMotion(path, host, outline, node, keys));
                made = pair;
            }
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
        foreach (var dash in dashes) dash.Paint(dark);
    }

    // Motion

    /// The element's keyframes, as the storyboard's: the same key times and timings, started where the shared clock says. A dash's offset is
    /// `DashMotion`'s.
    private void AddMotion(FrameworkElement element, CompositeTransform transform, HomeArtNode node, HomeArtStyle style)
    {
        if (style.Animation is not { } name || !HomeArtMotion.All.TryGetValue(name, out var m)) return;
        var timing = style.Timing ?? HomeArtTiming.EaseInOut;
        var still = HomeArtFrame.Still(style);
        void Add(DependencyObject target, string property, List<(double Time, double Value)> keys)
        {
            if (keys.Count < 2) return;
            var animation = new DoubleAnimationUsingKeyFrames();
            foreach (var frame in Rotated(keys, timing, node.Delay)) animation.KeyFrames.Add(frame.Make(v => v));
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
        var reduceMotion = !Motion.Enabled;
        var runs = HomeArtClock.Runs(Visibility == Visibility.Visible, HomeArtClock.WindowActive, reduceMotion);
        if (runs)
        {
            if (!started)
            {
                started = true;
                motion.Begin();
                var elapsed = (DateTimeOffset.Now - clock.StartIfNeeded()).TotalSeconds % HomeArtMotion.Duration;
                motion.Seek(TimeSpan.FromSeconds(elapsed));
                foreach (var dash in dashes) dash.Start(elapsed);
            }
            else
            {
                motion.Resume();
                foreach (var dash in dashes) dash.Resume();
            }
        }
        else if (started && HomeArtClock.ShowsStill(reduceMotion)) Stop();
        else if (started)
        {
            motion.Pause();
            foreach (var dash in dashes) dash.Pause();
        }
    }

    /// Back to the finished frame, with nothing left running.
    private void Stop()
    {
        motion.Stop();
        foreach (var dash in dashes) dash.Stop();
        started = false;
    }

    /// A dashed line's moving dash on the compositor. Composition has no curve without Direct2D, so the outline is drawn as its straight
    /// pieces (each curve in 16), one line shape each, and each piece's dash offset is the line's own plus how far along the line the piece
    /// starts: so the one dash crosses from piece to piece as it would along the whole line. The offset itself is one keyframe animation
    /// on a property set, the line's keys as the storyboard's are; every piece follows it by an expression. Round caps at the pieces'
    /// ends make the corners round, as the design's round joins are. Built the first time the motion starts, so a still Home makes none.
    private sealed class DashMotion(Path path, Canvas host, HomeArtOutline outline, HomeArtNode node, List<(double Time, double Value)> keys)
    {
        private const int CurveSteps = 16;
        private ShapeVisual? visual;
        private CompositionColorBrush? brush;
        private CompositionPropertySet? line;
        private AnimationController? controller;
        private Windows.UI.Color color;

        /// The keys of a dashed element whose dash moves; null for anything else.
        public static List<(double Time, double Value)>? Keys(HomeArtNode node)
        {
            var style = node.Style;
            if (style.Dash is null || style.Animation is not { } name || !HomeArtMotion.All.TryGetValue(name, out var m)) return null;
            var keys = m.Keys(HomeArtProperty.DashOffset, style.DashOffset ?? 0);
            return keys.Count < 2 ? null : keys;
        }

        public void Paint(bool dark)
        {
            if (node.Style.Stroke is HomeArtStyle.Paint.Token s) color = s.Value.Color(dark, ColorTheme.Current);
            brush?.Color = color;
        }

        /// Starts the dash `elapsed` seconds into the drawings' loop, as the storyboard is sought there.
        public void Start(double elapsed)
        {
            var set = line ?? Build();
            var compositor = set.Compositor;
            var animation = compositor.CreateScalarKeyFrameAnimation();
            animation.Duration = TimeSpan.FromSeconds(HomeArtMotion.Duration);
            animation.IterationBehavior = AnimationIterationBehavior.Forever;
            var timing = node.Style.Timing ?? HomeArtTiming.EaseInOut;
            var last = -1.0;
            foreach (var key in Rotated(keys, timing, node.Delay - elapsed))
            {
                // A jump is two keys at one time; composition keeps one key per time, so the second comes a moment later.
                var time = Math.Min(1, Math.Max(key.Time, last + 1e-4));
                last = time;
                animation.InsertKeyFrame((float)time, (float)key.Value, Easing(compositor, key.Arrival));
            }
            set.StartAnimation("Offset", animation);
            controller = set.TryGetAnimationController("Offset");
            path.Visibility = Visibility.Collapsed;
            visual!.IsVisible = true;
        }

        public void Pause() => controller?.Pause();
        public void Resume() => controller?.Resume();

        public void Stop()
        {
            if (line is null) return;
            line.StopAnimation("Offset");
            controller = null;
            visual!.IsVisible = false;
            path.Visibility = Visibility.Visible;
        }

        private static CompositionEasingFunction Easing(Compositor compositor, HomeArtTiming? arrival) => arrival switch
        {
            HomeArtTiming.Linear => compositor.CreateLinearEasingFunction(),
            HomeArtTiming.EaseInOut => compositor.CreateCubicBezierEasingFunction(new Vector2(0.42f, 0), new Vector2(0.58f, 1)),
            _ => compositor.CreateStepEasingFunction(),
        };

        private CompositionPropertySet Build()
        {
            var style = node.Style;
            var compositor = ElementCompositionPreview.GetElementVisual(host).Compositor;
            var pieces = Pieces(outline);
            var length = pieces.Sum(p => Vector2.Distance(p.From, p.To));
            var thickness = (float)(style.StrokeWidth ?? 1);
            // Hundredths of the line (`pathLength="100"`) in pixels: composition counts a shape's dashes and their offset in pixels, where
            // XAML counts them in stroke widths. In stroke widths each piece's dash came out short and several pieces showed one at once.
            var unit = (float)(length / 100);
            line = compositor.CreatePropertySet();
            line.InsertScalar("Offset", (float)(style.DashOffset ?? 0));
            brush = compositor.CreateColorBrush(color);
            visual = compositor.CreateShapeVisual();
            visual.Size = new Vector2((float)host.Width, (float)host.Height);
            var cap = style.RoundCap == true ? CompositionStrokeCap.Round : CompositionStrokeCap.Flat;
            var along = 0f;
            foreach (var (from, to) in pieces)
            {
                var geometry = compositor.CreateLineGeometry();
                geometry.Start = from;
                geometry.End = to;
                var shape = compositor.CreateSpriteShape(geometry);
                shape.StrokeBrush = brush;
                shape.StrokeThickness = thickness;
                shape.StrokeStartCap = shape.StrokeEndCap = shape.StrokeDashCap = cap;
                shape.StrokeDashArray.Add((float)style.Dash!.Value * unit);
                shape.StrokeDashArray.Add(1000);
                var follow = compositor.CreateExpressionAnimation("(line.Offset + start) * unit");
                follow.SetReferenceParameter("line", line);
                follow.SetScalarParameter("start", along / length * 100);
                follow.SetScalarParameter("unit", unit);
                shape.StartAnimation("StrokeDashOffset", follow);
                visual.Shapes.Add(shape);
                along += Vector2.Distance(from, to);
            }
            visual.IsVisible = false;
            ElementCompositionPreview.SetElementChildVisual(host, visual);
            return line;
        }

        /// The outline as straight pieces, in order along it.
        private static List<(Vector2 From, Vector2 To)> Pieces(HomeArtOutline outline)
        {
            static Vector2 V(Point p) => new((float)p.X, (float)p.Y);
            var pieces = new List<(Vector2, Vector2)>();
            foreach (var figure in outline.Figures)
            {
                var at = figure.Start;
                foreach (var s in figure.Segments)
                {
                    if (s.Control1 is { } c1 && s.Control2 is { } c2)
                    {
                        var previous = at;
                        for (var i = 1; i <= CurveSteps; i++)
                        {
                            double t = (double)i / CurveSteps, u = 1 - t;
                            var p = new Point(u * u * u * at.X + 3 * u * u * t * c1.X + 3 * u * t * t * c2.X + t * t * t * s.End.X,
                                              u * u * u * at.Y + 3 * u * u * t * c1.Y + 3 * u * t * t * c2.Y + t * t * t * s.End.Y);
                            pieces.Add((V(previous), V(p)));
                            previous = p;
                        }
                    }
                    else pieces.Add((V(at), V(s.End)));
                    at = s.End;
                }
                if (figure.Closed) pieces.Add((V(at), V(figure.Start)));
            }
            return pieces;
        }
    }
}
