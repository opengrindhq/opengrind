using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;

namespace OpenGrind.App;

/// What a results panel shares its height with (`ResultsPanelLayout.Clamp`): the height the code's area and the whole panel have, what
/// that area keeps, and the elements whose size changes either.
public sealed record ResultsRoom(Func<double> Available, Func<double> Kept, IReadOnlyList<FrameworkElement> Watched);

/// Under the code in every coding room: the cases and a run's results (and, in the interview room, the debug drawer) in one panel, its header
/// the tabs. A handle row on top drags its height, kept in the defaults and shared by every room (`RoomDefaults.OutputHeightKey`); a
/// double-click on it puts the height back. The header's maximise button gives the panel all the height the code can spare and back; the
/// chevron folds the panel to its header and opens it again, as Ctrl+J does (`OutputCollapsedKey`). The code keeps its share whatever the
/// height (`ResultsPanelLayout.Clamp`).
public sealed partial class ResultsPanel : UserControl
{
    /// Ctrl+J, or another panel's chevron, folded or opened the panels.
    public static event Action? Changed;

    private readonly LocalDefaults defaults;
    private readonly ResultsRoom room;
    /// The chevron's row, under the handle: with the handle, the panel's chrome.
    private readonly Grid top = new() { Padding = new Thickness(16, 0, 8, 0), ColumnSpacing = 6 };
    private readonly ResultsPanelHandle handle = new();
    private readonly ContentPresenter header = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Center };
    /// The Accepted moment's soft green behind the header row.
    private readonly ContentPresenter glow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch, IsHitTestVisible = false };
    private readonly PlainButton maximise = new() { Width = 24, Height = 24, VerticalAlignment = VerticalAlignment.Center };
    private readonly PlainButton chevron = new() { Width = 24, Height = 24, VerticalAlignment = VerticalAlignment.Center };
    private readonly FrameworkElement rule = Hairline.Make();
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ScrollViewer scroller = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    private bool hasDetails;
    private bool scrolls = true;
    private FrameworkElement? details;
    private double? dragFrom;
    private double? live;
    /// The panel has all the height the code can spare, until the person drags it or presses the button again.
    private bool maximised;

    public ResultsPanel(LocalDefaults defaults, ResultsRoom room)
    {
        this.defaults = defaults;
        this.room = room;
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(handle);
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.Children.Add(header);
        Grid.SetColumn(maximise, 1);
        top.Children.Add(maximise);
        Grid.SetColumn(chevron, 2);
        top.Children.Add(chevron);
        Grid.SetRow(glow, 1);
        grid.Children.Add(glow);
        Grid.SetRow(top, 1);
        grid.Children.Add(top);
        Grid.SetRow(rule, 2);
        grid.Children.Add(rule);
        Grid.SetRow(body, 3);
        grid.Children.Add(body);
        Content = new Border { Background = Palette.Sunken, Child = grid };
        IsTabStop = false;
        chevron.Click += (_, _) => SetCollapsed(defaults, !Collapsed(defaults));
        maximise.Click += (_, _) =>
        {
            maximised = Collapsed(defaults) || !maximised;
            if (Collapsed(defaults)) SetCollapsed(defaults, false);
            else Lay();
        };
        handle.Changed += offset =>
        {
            if (dragFrom is null)
            {
                dragFrom = Collapsed(defaults) ? ResultsPanelLayout.Least : BodyHeight();
                maximised = false;
                if (Collapsed(defaults)) SetCollapsed(defaults, false);
            }
            live = Clamped(dragFrom.Value - offset);
            Lay();
        };
        handle.Ended += () =>
        {
            if (live is { } height) defaults.Set(RoomDefaults.OutputHeightKey, height.ToString(System.Globalization.CultureInfo.InvariantCulture));
            live = null;
            dragFrom = null;
            Lay();
        };
        handle.Reset += () =>
        {
            defaults.Set(RoomDefaults.OutputHeightKey, null);
            maximised = false;
            SetCollapsed(defaults, false);
        };
        void Resized(object sender, SizeChangedEventArgs e) => Lay();
        top.SizeChanged += Resized;
        Loaded += (_, _) =>
        {
            Changed -= Lay;
            Changed += Lay;
            foreach (var watched in room.Watched)
            {
                watched.SizeChanged -= Resized;
                watched.SizeChanged += Resized;
            }
            Lay();
        };
        Unloaded += (_, _) =>
        {
            Changed -= Lay;
            foreach (var watched in room.Watched) watched.SizeChanged -= Resized;
        };
    }

    public static bool Collapsed(LocalDefaults defaults) => defaults.Get(RoomDefaults.OutputCollapsedKey) == "true";

    public static void SetCollapsed(LocalDefaults defaults, bool collapsed)
    {
        defaults.Set(RoomDefaults.OutputCollapsedKey, collapsed ? "true" : "false");
        Changed?.Invoke();
    }

    /// Ctrl+J: folded to the one line, or open.
    public static void ToggleCollapsed(LocalDefaults defaults) => SetCollapsed(defaults, !Collapsed(defaults));

    /// The panel's header and what goes under it. `scrolls` false for a view that scrolls itself (the debug drawer). `glow`: the Accepted
    /// moment's soft green on the header, and whether its one glow plays.
    public void Show(FrameworkElement? header, FrameworkElement? details, bool hasDetails, bool scrolls = true, (bool Shown, bool Animates) glow = default)
    {
        this.header.Content = header;
        this.glow.Content = glow.Shown ? new SolveGlow(glow.Animates) : null;
        this.details = details;
        this.hasDetails = hasDetails;
        this.scrolls = scrolls;
        scroller.Content = null;
        body.Content = null;
        Lay();
    }

    private double BodyHeight()
    {
        var stored = double.TryParse(defaults.Get(RoomDefaults.OutputHeightKey), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out var h) ? h : ResultsPanelLayout.Standard;
        return Clamped(live ?? (maximised ? double.PositiveInfinity : stored));
    }

    private double Clamped(double height) =>
        ResultsPanelLayout.Clamp(height, room.Available(), handle.ActualHeight + top.ActualHeight, room.Kept());

    private void Lay()
    {
        var collapsed = Collapsed(defaults);
        handle.Enabled = hasDetails;
        chevron.Visibility = hasDetails ? Visibility.Visible : Visibility.Collapsed;
        maximise.Visibility = chevron.Visibility;
        var glyph = Ui.Image(collapsed ? "chevron.up" : "chevron.down", 11, Palette.Label3);
        chevron.Content = glyph;
        chevron.Help(collapsed ? "Show the panel (Ctrl+J)" : "Fold the panel to its tabs (Ctrl+J)");
        AutomationProperties.SetName(chevron, collapsed ? "Show the results" : "Hide the results");
        var big = maximised && !collapsed;
        maximise.Content = Ui.Image(big ? "arrow.down.right.and.arrow.up.left" : "arrow.up.left.and.arrow.down.right", 10.5, Palette.Label3);
        maximise.Help(big ? "Give the code its height back" : "Give the panel all the height the code can spare");
        AutomationProperties.SetName(maximise, big ? "Restore the panel" : "Maximise the panel");
        if (!hasDetails || collapsed || details is null)
        {
            body.Content = null;
            rule.Visibility = Visibility.Collapsed;
            return;
        }
        rule.Visibility = Visibility.Visible;
        if (scrolls)
        {
            if (!ReferenceEquals(scroller.Content, details))
            {
                scroller.Content = null;
                scroller.Content = details;
            }
            if (!ReferenceEquals(body.Content, scroller)) body.Content = scroller;
        }
        else if (!ReferenceEquals(body.Content, details))
        {
            body.Content = details;
        }
        body.Height = BodyHeight();
    }
}

/// The row between the code and its results, as a handle: a hairline, a short grip that brightens under the pointer and while held, the
/// row-resize cursor, a double-click to reset. The twin of the room's `ColumnHandle`, turned on its side.
public sealed partial class ResultsPanelHandle : Grid
{
    public event Action<double>? Changed;
    public event Action? Ended;
    public event Action? Reset;
    private readonly Rectangle grip = new() { Width = 30, Height = 2, RadiusX = 1, RadiusY = 1, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    private double? start;
    private bool hovering;
    private bool enabled = true;

    /// Off while there is nothing under the header to size.
    public bool Enabled
    {
        get => enabled;
        set
        {
            if (enabled == value) return;
            enabled = value;
            Paint();
        }
    }

    public ResultsPanelHandle()
    {
        Height = 9;
        Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.SizeNorthSouth);
        var line = Hairline.Make();
        line.VerticalAlignment = VerticalAlignment.Top;
        Children.Add(line);
        Children.Add(grip);
        Paint();
        PointerEntered += (_, _) => { hovering = true; Paint(); };
        PointerExited += (_, _) => { hovering = false; Paint(); };
        PointerPressed += (_, e) =>
        {
            if (!enabled) return;
            start = e.GetCurrentPoint(null).Position.Y;
            CapturePointer(e.Pointer);
            Paint();
            e.Handled = true;
        };
        PointerMoved += (_, e) =>
        {
            if (start is { } y) Changed?.Invoke(e.GetCurrentPoint(null).Position.Y - y);
        };
        PointerReleased += (_, e) => Finish(e);
        PointerCaptureLost += (_, e) => Finish(e);
        DoubleTapped += (_, _) => { if (enabled) Reset?.Invoke(); };
        ToolTipService.SetToolTip(this, "Drag to resize the results. Double-click to reset.");
        AutomationProperties.SetName(this, "Results divider");
        AutomationProperties.SetHelpText(this, "Double-click to reset the height");
    }

    private void Paint()
    {
        var dragging = start is not null;
        grip.Visibility = enabled ? Visibility.Visible : Visibility.Collapsed;
        grip.Fill = dragging ? Palette.BrandGradient : hovering ? Palette.Label3 : Palette.Line2;
        grip.Height = dragging || hovering ? 3 : 2;
        grip.Width = dragging ? 44 : 30;
    }

    private void Finish(Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
    {
        if (start is null) return;
        start = null;
        ReleasePointerCapture(e.Pointer);
        Paint();
        Ended?.Invoke();
    }
}
