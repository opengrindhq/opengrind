// Ported in part: the widths and their rules, and the split with its draggable edge for a leading or a trailing panel, at a panel's edge
// or on a hairline. Missing: the other panels' widths' users, the gap divider, the edge hidden while a page shows one thing, and the width
// fitted to the sidebar's rows.
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;

namespace OpenGrind.App;

/// A side panel's width: where it starts, and how far a drag may take it. Pure.
public sealed record SidePanelWidth(string Key, double Ideal, double Min, double Max, double OthersMin, double? MainStopsAt = null)
{
    /// The app's sidebar, on the window's base beside the panel.
    public static readonly SidePanelWidth Sidebar = new("layout.sidebarWidth", Metrics.SidebarWidth, 196, 340, 640);
    /// Settings' pane list in the library's panel.
    public static readonly SidePanelWidth SettingsList = new("layout.settingsListWidth", 220, 184, 320, 520);
    /// A question page's side panel (your status, its lists, variants, related). It has little to show, so it keeps its own width and the
    /// page beside it takes the window.
    public static readonly SidePanelWidth QuestionSide = new("layout.questionSideWidth", 280, 220, 460, 480);
    /// The same panel beside a page that is only reading text and has nothing else to put in the width. The main column stops at the
    /// reading width with its margins and the room the page has always kept beside the text.
    public static readonly SidePanelWidth QuestionSideOfReading = QuestionSide with { MainStopsAt = Metrics.ReadingWidth + 2 * Metrics.PageMargin + 124 };
    /// The interview feed's list of posts.
    public static readonly SidePanelWidth FeedList = new("layout.feedListWidth", 380, 300, 560, 440);
    /// The share form's column of what is ready and what is missing.
    public static readonly SidePanelWidth ShareSide = new("layout.shareSideWidth", 360, 300, 520, 520);
    /// A Fundamentals card beside the list it was opened from. The list's filter bar needs a little more room in Segoe than in SF (the Mac's 500 and
    /// 360), so the column it leaves is 24 points wider at the narrowest, taken from the card.
    public static readonly SidePanelWidth CardPanel = new("layout.cardPanelWidth", 440, 336, 720, 524);

    /// The same panel that may not go narrower than `content` (rounded up), so what it holds stays on one line.
    public SidePanelWidth Fitting(double content, double floor = 160)
    {
        var narrowest = Math.Min(Max, Math.Max(floor, Math.Ceiling(content)));
        return this with { Ideal = Math.Max(Ideal, narrowest), Min = narrowest };
    }

    /// The width to draw for `wanted` when both columns share `available`: within the panel's bounds, and never so wide the other column
    /// drops below its own minimum. A window too narrow for both keeps the panel's.
    public double Resolve(double wanted, double? available)
    {
        var upper = available is { } a ? Math.Max(Min, Math.Min(Max, a - OthersMin)) : Max;
        var clamped = Math.Min(Math.Max(wanted, Min), upper);
        if (MainStopsAt is not { } stops || available is not { } room) return clamped;
        return Math.Max(clamped, room - stops);
    }

    /// Whether what the main column stopped short of already takes the panel to its widest, so a drag would have nothing to change.
    public bool IsFilling(double? available)
    {
        if (MainStopsAt is not { } stops || available is not { } room) return false;
        return room - stops >= Math.Max(Min, Math.Min(Max, room - OthersMin));
    }

    /// The width a drag reaches: `start` moved by `translation` (right for a leading panel to grow).
    public double Dragged(double start, double translation, bool leading, double? available) =>
        Resolve(start + (leading ? translation : -translation), available);
}

/// A main column and a leading side panel the person can widen or narrow by dragging the edge between them. The edge is a thin strip with
/// the column-resize pointer; it lights up under the pointer and while held, and a double-click puts the panel back to its own width. The
/// width follows the pointer frame by frame and is stored when the drag ends.
public sealed partial class ResizableSplit : Grid
{
    private readonly SidePanelWidth width;
    private readonly ColumnDefinition sideColumn = new();
    private readonly SplitStrip strip;
    private readonly Func<double?> stored;
    private readonly Action<double> store;
    private readonly bool trailing;
    private readonly UIElement side;
    private readonly FrameworkElement? line;
    private double? live;
    private bool showsSide = true;

    /// What the strip covers, from the edge between them: mostly the empty base beside a panel's edge.
    private const double ReachSide = 8, ReachMain = 2;

    public ResizableSplit(SidePanelWidth width, UIElement main, UIElement side, Func<double?> stored, Action<double> store, double stripTop = 0, string name = "the sidebar",
        bool trailing = false, bool hairline = false)
    {
        this.width = width;
        this.stored = stored;
        this.store = store;
        this.trailing = trailing;
        this.side = side;
        // A hairline inside a panel: the strip is centred on the line and thin, so a scroll bar beside it keeps its lane. At a panel's
        // edge it lies mostly over the empty base.
        var (reachSide, reachMain) = hairline ? (3.0, 4.0) : (ReachSide, ReachMain);
        var mainColumn = new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) };
        if (trailing) { ColumnDefinitions.Add(mainColumn); ColumnDefinitions.Add(sideColumn); }
        else { ColumnDefinitions.Add(sideColumn); ColumnDefinitions.Add(mainColumn); }
        var sideIndex = trailing ? 1 : 0;
        SetColumn((FrameworkElement)side, sideIndex);
        SetColumn((FrameworkElement)main, 1 - sideIndex);
        Children.Add(side);
        Children.Add(main);
        if (hairline)
        {
            line = Hairline.Make(vertical: true);
            line.HorizontalAlignment = trailing ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            // The line takes its own point beside the panel, as the Mac's does.
            ((FrameworkElement)side).Margin = trailing ? new Thickness(1, 0, 0, 0) : new Thickness(0, 0, 1, 0);
            SetColumn(line, sideIndex);
            Children.Add(line);
        }
        strip = new SplitStrip
        {
            Width = reachSide + reachMain,
            Margin = trailing ? new Thickness(-reachMain, stripTop, 0, 0) : new Thickness(-reachSide, stripTop, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        ToolTipService.SetToolTip(strip, $"Drag to resize {name}. Double-click to reset.");
        SetColumn(strip, 1);
        Children.Add(strip);
        strip.Dragged += translation =>
        {
            live = width.Dragged(StartWidth, translation, leading: !trailing, ActualWidth);
            Layout();
        };
        strip.Ended += () =>
        {
            if (live is { } w) store(w);
            live = null;
        };
        strip.Reset += () => { store(width.Ideal); Layout(); };
        SizeChanged += (_, _) => Layout();
        Layout();
    }

    private double StartWidth { get; set; }

    public bool ShowsSide
    {
        get => showsSide;
        set { showsSide = value; Layout(); }
    }

    /// The side panel's width on screen.
    public double Shown => width.Resolve(live ?? stored() ?? width.Ideal, ActualWidth > 0 ? ActualWidth : null);

    private void Layout()
    {
        var shown = Shown;
        if (live is null) StartWidth = shown;
        sideColumn.Width = new GridLength(showsSide ? shown + (line is null ? 0 : 1) : 0);
        side.Visibility = showsSide ? Visibility.Visible : Visibility.Collapsed;
        if (line is not null) line.Visibility = side.Visibility;
        // Past where the main column stops there is nothing to drag, and the line stays between them.
        strip.Visibility = showsSide && !width.IsFilling(ActualWidth > 0 ? ActualWidth : null) ? Visibility.Visible : Visibility.Collapsed;
    }

    /// The edge: the column-resize pointer, a short grip that brightens under the pointer and turns into the brand gradient while held.
    private sealed partial class SplitStrip : Grid
    {
        public event Action<double>? Dragged;
        public event Action? Ended;
        public event Action? Reset;
        private readonly Rectangle grip = new() { Width = 3, Height = 28, RadiusX = 1.5, RadiusY = 1.5, Opacity = 0, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        private double? start;

        public SplitStrip()
        {
            Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
            ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.SizeWestEast);
            grip.Fill = Palette.Line2;
            Children.Add(grip);
            PointerEntered += (_, _) => { if (start is null) grip.Opacity = 1; };
            PointerExited += (_, _) => { if (start is null) grip.Opacity = 0; };
            PointerPressed += (_, e) =>
            {
                start = e.GetCurrentPoint(null).Position.X;
                CapturePointer(e.Pointer);
                grip.Fill = Palette.BrandGradient;
                e.Handled = true;
            };
            PointerMoved += (_, e) =>
            {
                if (start is { } x) Dragged?.Invoke(e.GetCurrentPoint(null).Position.X - x);
            };
            PointerReleased += (_, e) => Finish(e);
            PointerCaptureLost += (_, e) => Finish(e);
            DoubleTapped += (_, _) => Reset?.Invoke();
        }

        private void Finish(PointerRoutedEventArgs e)
        {
            if (start is null) return;
            start = null;
            ReleasePointerCapture(e.Pointer);
            grip.Fill = Palette.Line2;
            grip.Opacity = 0;
            Ended?.Invoke();
        }
    }
}
