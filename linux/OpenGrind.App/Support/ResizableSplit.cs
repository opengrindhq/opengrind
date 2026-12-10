using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

public sealed record SidePanelWidth(string Key, double Ideal, double Min, double Max, double OthersMin, double? MainStopsAt = null)
{
    public static readonly SidePanelWidth Sidebar = new("layout.sidebarWidth", Metrics.SidebarWidth, 196, 340, 640);
    public static readonly SidePanelWidth SettingsList = new("layout.settingsListWidth", 220, 184, 320, 520);
    public static readonly SidePanelWidth QuestionSide = new("layout.questionSideWidth", 280, 220, 460, 480);
    public static readonly SidePanelWidth QuestionSideOfReading = QuestionSide with { MainStopsAt = Metrics.ReadingWidth + 2 * Metrics.PageMargin + 124 };
    public static readonly SidePanelWidth FeedList = new("layout.feedListWidth", 380, 300, 560, 440);
    public static readonly SidePanelWidth ShareSide = new("layout.shareSideWidth", 360, 300, 520, 520);
    public static readonly SidePanelWidth CardPanel = new("layout.cardPanelWidth", 440, 336, 720, 524);

    public SidePanelWidth Fitting(double content, double floor = 160)
    {
        var narrowest = Math.Min(Max, Math.Max(floor, Math.Ceiling(content)));
        return this with { Ideal = Math.Max(Ideal, narrowest), Min = narrowest };
    }

    public double Resolve(double wanted, double? available)
    {
        var upper = available is { } a ? Math.Max(Min, Math.Min(Max, a - OthersMin)) : Max;
        var clamped = Math.Min(Math.Max(wanted, Min), upper);
        if (MainStopsAt is not { } stops || available is not { } room) return clamped;
        return Math.Max(clamped, room - stops);
    }

    public bool IsFilling(double? available)
    {
        if (MainStopsAt is not { } stops || available is not { } room) return false;
        return room - stops >= Math.Max(Min, Math.Min(Max, room - OthersMin));
    }

    public double Dragged(double start, double translation, bool leading, double? available) =>
        Resolve(start + (leading ? translation : -translation), available);
}

public sealed class ResizableSplit : Grid
{
    private readonly SidePanelWidth width;
    private readonly ColumnDefinition sideColumn = new();
    private readonly SplitStrip strip;
    private readonly Func<double?> stored;
    private readonly Action<double> store;
    private readonly bool trailing;
    private readonly Control side;
    private readonly Control? line;
    private double? live;
    private bool showsSide = true;

    private const double ReachSide = 8, ReachMain = 2;

    public ResizableSplit(SidePanelWidth width, Control main, Control side, Func<double?> stored, Action<double> store, double stripTop = 0, string name = "the sidebar",
        bool trailing = false, bool hairline = false)
    {
        this.width = width;
        this.stored = stored;
        this.store = store;
        this.trailing = trailing;
        this.side = side;

        var (reachSide, reachMain) = hairline ? (3.0, 4.0) : (ReachSide, ReachMain);
        var mainColumn = new ColumnDefinition(1, GridUnitType.Star);
        if (trailing) { ColumnDefinitions.Add(mainColumn); ColumnDefinitions.Add(sideColumn); }
        else { ColumnDefinitions.Add(sideColumn); ColumnDefinitions.Add(mainColumn); }

        var sideIndex = trailing ? 1 : 0;
        SetColumn(side, sideIndex);
        SetColumn(main, 1 - sideIndex);
        Children.Add(side);
        Children.Add(main);

        if (hairline)
        {
            line = Hairline.Make(vertical: true);
            line.HorizontalAlignment = trailing ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            side.Margin = trailing ? new Thickness(1, 0, 0, 0) : new Thickness(0, 0, 1, 0);
            SetColumn(line, sideIndex);
            Children.Add(line);
        }

        strip = new SplitStrip
        {
            Width = reachSide + reachMain,
            Margin = trailing ? new Thickness(-reachMain, stripTop, 0, 0) : new Thickness(-reachSide, stripTop, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        strip.Help($"Drag to resize {name}. Double-click to reset.");
        SetColumn(strip, 1);
        Children.Add(strip);

        strip.Dragged += translation =>
        {
            live = width.Dragged(StartWidth, translation, leading: !trailing, Bounds.Width > 0 ? Bounds.Width : null);
            Relayout();
        };
        strip.Ended += () =>
        {
            if (live is { } w) store(w);
            live = null;
        };
        strip.Reset += () => { store(width.Ideal); Relayout(); };
        SizeChanged += (_, _) => Relayout();
        Relayout();
    }

    private double StartWidth { get; set; }

    public bool ShowsSide
    {
        get => showsSide;
        set { showsSide = value; Relayout(); }
    }

    public double Shown => width.Resolve(live ?? stored() ?? width.Ideal, Bounds.Width > 0 ? Bounds.Width : null);

    private void Relayout()
    {
        var shown = Shown;
        if (live is null) StartWidth = shown;
        sideColumn.Width = new GridLength(showsSide ? shown + (line is null ? 0 : 1) : 0);
        side.IsVisible = showsSide;
        if (line is not null) line.IsVisible = showsSide;
        strip.IsVisible = showsSide && !width.IsFilling(Bounds.Width > 0 ? Bounds.Width : null);
    }

    private sealed class SplitStrip : Grid
    {
        public event Action<double>? Dragged;
        public event Action? Ended;
        public event Action? Reset;
        private readonly Rectangle grip = new()
        {
            Width = 3,
            Height = 28,
            RadiusX = 1.5,
            RadiusY = 1.5,
            Opacity = 0,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
        };
        private double? start;

        public SplitStrip()
        {
            Background = Brushes.Transparent;
            Cursor = new Cursor(StandardCursorType.SizeWestEast);
            grip.Fill = Palette.Line2;
            Children.Add(grip);

            PointerEntered += (_, _) => { if (start is null) grip.Opacity = 1; };
            PointerExited += (_, _) => { if (start is null) grip.Opacity = 0; };
            PointerPressed += (_, e) =>
            {
                if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
                start = e.GetPosition(TopLevel.GetTopLevel(this)).X;
                e.Pointer.Capture(this);
                grip.Fill = Palette.BrandGradient;
                e.Handled = true;
            };
            PointerMoved += (_, e) =>
            {
                if (start is { } x) Dragged?.Invoke(e.GetPosition(TopLevel.GetTopLevel(this)).X - x);
            };
            PointerReleased += (_, e) => Finish(e.Pointer);
            PointerCaptureLost += (_, e) => Finish(e.Pointer);
            DoubleTapped += (_, _) => Reset?.Invoke();
        }

        private void Finish(IPointer pointer)
        {
            if (start is null) return;
            start = null;
            pointer.Capture(null);
            grip.Fill = Palette.Line2;
            grip.Opacity = 0;
            Ended?.Invoke();
        }
    }
}
