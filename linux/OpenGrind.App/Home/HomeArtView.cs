using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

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

    /// Whether the window is in front: the drawings stop while it isn't.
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

    /// Stopped for good rather than paused: with animations off, and in the tour, the drawing shows its finished frame.
    public static bool ShowsStill(bool reduceMotion) => reduceMotion || Still;
}

/// A Home card's geometric drawing rendered natively via Avalonia Skia `DrawingContext`.
/// Respects `HomeArtClock.Still`, `Motion.Enabled`, `HomeArtClock.WindowActive`, and live theme/palette switches.
public sealed class HomeArt : Control
{
    public HomeArtKind Kind { get; }
    private readonly HomeArtClock clock;
    private readonly HomeArtScene scene;
    private readonly List<PreparedNode> prepared;
    private readonly Dictionary<HomeArtToken, SolidColorBrush> brushes = [];
    private DispatcherTimer? timer;
    private bool attached;
    private double? frozenElapsed;

    private sealed class PreparedNode
    {
        public required HomeArtNode Node { get; init; }
        public required HomeArtStyle Style { get; init; }
        public StreamGeometry? Geometry { get; init; }
        public Rect Bounds { get; init; }
        public double Length { get; init; }
        public List<PreparedNode> Children { get; init; } = [];
    }

    public HomeArt(HomeArtKind kind, HomeArtClock clock)
    {
        Kind = kind;
        this.clock = clock;
        scene = HomeArtScene.Of(kind);
        prepared = [.. scene.Nodes.Select(Prepare)];
        IsHitTestVisible = false;
        Focusable = false;
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
        RebuildBrushes();

        AttachedToVisualTree += (_, _) =>
        {
            attached = true;
            Palette.Changed += OnPaletteChanged;
            HomeArtClock.RunningChanged += UpdateRunning;
            Motion.Changed += UpdateRunning;
            RebuildBrushes();
            UpdateRunning();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            attached = false;
            Palette.Changed -= OnPaletteChanged;
            HomeArtClock.RunningChanged -= UpdateRunning;
            Motion.Changed -= UpdateRunning;
            StopTimer(resetFrame: true);
        };
        PropertyChanged += (_, e) =>
        {
            if (e.Property == IsVisibleProperty) UpdateRunning();
        };
    }

    private static PreparedNode Prepare(HomeArtNode node)
    {
        StreamGeometry? geom = null;
        Rect bounds = default;
        double length = 0;
        if (node.Outline is { } outline)
        {
            geom = BuildGeometry(outline);
            bounds = outline.Bounds;
            length = outline.Length;
        }
        return new PreparedNode
        {
            Node = node,
            Style = node.Style,
            Geometry = geom,
            Bounds = bounds,
            Length = length,
            Children = [.. node.Children.Select(Prepare)],
        };
    }

    private static StreamGeometry BuildGeometry(HomeArtOutline outline)
    {
        var geometry = new StreamGeometry();
        using var ctx = geometry.Open();
        foreach (var figure in outline.Figures)
        {
            ctx.BeginFigure(figure.Start, isFilled: true);
            foreach (var segment in figure.Segments)
            {
                if (segment.Control1 is { } c1 && segment.Control2 is { } c2)
                    ctx.CubicBezierTo(c1, c2, segment.End);
                else
                    ctx.LineTo(segment.End);
            }
            ctx.EndFigure(figure.Closed);
        }
        return geometry;
    }

    private void OnPaletteChanged()
    {
        RebuildBrushes();
        InvalidateVisual();
    }

    private void RebuildBrushes()
    {
        var dark = Palette.IsDark;
        var theme = ColorTheme.Current;
        foreach (var token in Enum.GetValues<HomeArtToken>())
            brushes[token] = new SolidColorBrush(token.Color(dark, theme));
    }

    private void UpdateRunning()
    {
        if (!attached) { StopTimer(resetFrame: true); return; }
        var reduceMotion = !Motion.Enabled;
        var runs = HomeArtClock.Runs(IsVisible, HomeArtClock.WindowActive, reduceMotion);
        if (runs)
        {
            frozenElapsed = null;
            clock.StartIfNeeded();
            if (timer is null)
            {
                timer = new DispatcherTimer(TimeSpan.FromMilliseconds(33), DispatcherPriority.Render, (_, _) => InvalidateVisual());
                timer.Start();
            }
            InvalidateVisual();
        }
        else if (HomeArtClock.ShowsStill(reduceMotion))
        {
            StopTimer(resetFrame: true);
            InvalidateVisual();
        }
        else
        {
            frozenElapsed = (DateTimeOffset.Now - clock.StartIfNeeded()).TotalSeconds;
            StopTimer(resetFrame: false);
            InvalidateVisual();
        }
    }

    private void StopTimer(bool resetFrame)
    {
        if (timer is not null)
        {
            timer.Stop();
            timer = null;
        }
        if (resetFrame) frozenElapsed = null;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var w = Bounds.Width;
        var h = Bounds.Height;
        if (w <= 0 || h <= 0) return;

        var vw = scene.ViewBox.Width;
        var vh = scene.ViewBox.Height;
        if (vw <= 0 || vh <= 0) return;

        var scale = Math.Min(w / vw, h / vh);
        var ox = (w - vw * scale) / 2.0;
        var oy = (h - vh * scale) / 2.0;

        var reduceMotion = !Motion.Enabled;
        var useStill = HomeArtClock.ShowsStill(reduceMotion) || (timer is null && frozenElapsed is null);
        var elapsed = useStill
            ? 0.0
            : frozenElapsed ?? (DateTimeOffset.Now - clock.StartIfNeeded()).TotalSeconds;

        var viewTransform = Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(ox, oy);
        using (context.PushTransform(viewTransform))
        {
            foreach (var item in prepared)
                DrawNode(context, item, useStill, elapsed);
        }
    }

    private void DrawNode(DrawingContext context, PreparedNode item, bool useStill, double elapsed)
    {
        var style = item.Style;
        var frame = useStill ? HomeArtFrame.Still(style) : HomeArtFrame.At(elapsed, item.Node);
        if (frame.Opacity <= 0.001) return;

        var matrix = Matrix.Identity;
        if (style.FillBox == true && Math.Abs(frame.ScaleY - 1.0) > 1e-4)
        {
            var cx = item.Bounds.X + item.Bounds.Width / 2.0;
            var cy = item.Bounds.Y + item.Bounds.Height / 2.0;
            matrix = Matrix.CreateTranslation(-cx, -cy)
                * Matrix.CreateScale(1.0, frame.ScaleY)
                * Matrix.CreateTranslation(cx, cy);
        }
        if (Math.Abs(frame.Translate.X) > 1e-4 || Math.Abs(frame.Translate.Y) > 1e-4)
            matrix *= Matrix.CreateTranslation(frame.Translate.X, frame.Translate.Y);

        using var opacityScope = frame.Opacity < 0.999 ? context.PushOpacity(Math.Clamp(frame.Opacity, 0, 1)) : default;
        using var transformScope = matrix != Matrix.Identity ? context.PushTransform(matrix) : default;

        if (item.Geometry is { } geometry)
        {
            IBrush? fill = style.Fill is HomeArtStyle.Paint.Token f ? brushes[f.Value] : null;
            IPen? pen = null;
            if (style.Stroke is HomeArtStyle.Paint.Token s)
            {
                var strokeWidth = style.StrokeWidth ?? 1.0;
                DashStyle? dashStyle = null;
                if (style.Dash is { } dash && item.Length > 0 && strokeWidth > 0)
                {
                    // `pathLength="100"`: Avalonia/Skia DashStyle scales dash & offset by stroke thickness.
                    var unit = item.Length / 100.0 / strokeWidth;
                    dashStyle = new DashStyle([dash * unit, 1000.0], (frame.DashOffset ?? 0) * unit);
                }
                pen = new Pen(
                    brushes[s.Value],
                    strokeWidth,
                    dashStyle: dashStyle,
                    lineCap: style.RoundCap == true ? PenLineCap.Round : PenLineCap.Flat,
                    lineJoin: style.RoundJoin == true ? PenLineJoin.Round : PenLineJoin.Miter);
            }
            if (fill is not null || pen is not null)
                context.DrawGeometry(fill, pen, geometry);
        }
        else
        {
            foreach (var child in item.Children)
                DrawNode(context, child, useStill, elapsed);
        }
    }
}
