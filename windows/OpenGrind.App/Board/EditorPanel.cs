#if !OG_PURE
using Microsoft.UI.Input;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.System;
#endif

namespace OpenGrind.App;

/// The editor panel's state for one session: which pane is shown (tabs) or has focus (a split), and a tab being dragged to the other half. The
/// layout itself is a remembered setting (`EditorPanelDefaults`), read where it is drawn.
public sealed class EditorPanelState : Observable
{
    private PanelPane shown = PanelPane.Code;
    public PanelPane Shown { get => shown; set => Set(ref shown, value); }
    /// System design: there is no code pane to go to.
    public bool BoardOnly { get; set; }
    private PanelPane? dragging;
    /// While a tab is dragged in a split: the pane being dragged and whether it would land in the other half (the swap is made when it is let go
    /// there).
    public PanelPane? Dragging { get => dragging; set => Set(ref dragging, value); }
    private bool dropSwaps;
    public bool DropSwaps { get => dropSwaps; set => Set(ref dropSwaps, value); }
    private bool boardVisible;
    /// Whether the board is on screen: its tab is shown, or the panel is split. Set by the panel as it lays out, since side by side may be drawn
    /// stacked or the board hidden in tabs.
    public bool BoardVisible { get => boardVisible; set => Set(ref boardVisible, value); }
    private bool boardNews;
    /// The interviewer drew while the board wasn't on screen: the Board tab has a dot and the caption mentions it until the board
    /// is shown.
    public bool BoardNews { get => boardNews; set => Set(ref boardNews, value); }
    private bool boardNewsWaits;
    /// The news waits for the candidate to stop typing (`BoardSwitchPolicy`): the mention is drawn stronger until the board is shown.
    public bool BoardNewsWaits { get => boardNewsWaits; set => Set(ref boardNewsWaits, value); }
    private bool backToCode;
    /// The board was shown for the interviewer's drawing: "Back to code Ctrl+1" at its foot until the code is shown again (or
    /// `BoardSwitchPolicy.BackToCodeFor` passes).
    public bool BackToCode { get => backToCode; set => Set(ref backToCode, value); }

    /// The interviewer drew something: news if the board isn't on screen.
    public void InterviewerDrew()
    {
        if (!BoardVisible) BoardNews = true;
    }

    /// Shows the board for the interviewer's drawing, without giving it the keyboard (that's Ctrl+2's job): a candidate who starts typing again
    /// shouldn't be drawing on it.
    public void ShowBoardForDrawing()
    {
        Shown = PanelPane.Board;
        BoardNews = false;
        BoardNewsWaits = false;
        BackToCode = true;
    }

    public void SetBoardVisible(bool visible)
    {
        BoardVisible = visible;
        if (visible)
        {
            BoardNews = false;
            BoardNewsWaits = false;
        }
        else
        {
            BackToCode = false;
        }
    }
}

#if !OG_PURE
/// A room with an editor and a board in one panel: the interview room and practice.
public interface IEditorPanelHost
{
    EditorController Editor { get; }
    BoardController Board { get; }
    EditorPanelState Panel { get; }
}

public static class EditorPanelHostExtensions
{
    /// Ctrl+1, Ctrl+2 and the tabs: shows the pane (tabs) or moves focus to it (a split), and gives it the keyboard. Focus waits for the pane to
    /// be unhidden first: a hidden view can't take it.
    public static async void ShowPane(this IEditorPanelHost host, PanelPane pane)
    {
        if (host.Panel.BoardOnly) pane = PanelPane.Board;
        host.Panel.Shown = pane;
        await Task.Delay(30);
        if (pane == PanelPane.Code) host.Editor.Focus(); else host.Board.Focus();
    }

    /// Ctrl+Tab and Ctrl+Shift+].
    public static void ShowNextPane(this IEditorPanelHost host) => host.ShowPane(PanelArrangement.Next(host.Panel.Shown));

    /// Ctrl+Shift+Tab and Ctrl+Shift+[.
    public static void ShowPreviousPane(this IEditorPanelHost host) => host.ShowPane(PanelArrangement.Previous(host.Panel.Shown));

    /// The remembered layout, for menus and the tour.
    public static PanelLayout LayoutSetting => EditorPanelCommands.LayoutSetting;
}

/// The panel's panes, placed for the layout: both web views always in the window, the hidden one hidden rather than removed, so switching tabs or
/// layouts never reloads either page. A split has a draggable divider; its position is remembered per layout.
public sealed partial class EditorPanelBody : Canvas
{
    private readonly EditorPanelState panel;
    private readonly BoardController board;
    private readonly BoardWebView boardView;
    private readonly FrameworkElement code;
    private readonly PaneDivider stackedDivider = new(vertical: true);
    private readonly PaneDivider sideDivider = new(vertical: false);
    private readonly Border dropTarget;
    private PanelLayout layout = PanelLayout.Tabs;
    private double dockInset;
    private double lastInset = double.NaN;
    /// The split while the divider is held; stored when it is let go.
    private double? liveSplit;
    private double? dragStart;

    /// `code`: the code pane, laid where the placement says and hidden when it isn't shown.
    public EditorPanelBody(EditorPanelState panel, BoardController board, FrameworkElement code)
    {
        this.panel = panel;
        this.board = board;
        this.code = code;
        boardView = new BoardWebView(board);
        dropTarget = new Border
        {
            Background = Palette.AccentTint, BorderBrush = Palette.AccentRing, BorderThickness = new Thickness(1.5), CornerRadius = new CornerRadius(8),
            IsHitTestVisible = false, Visibility = Visibility.Collapsed,
        };
        Children.Add(boardView);
        Children.Add(code);
        Children.Add(stackedDivider);
        Children.Add(sideDivider);
        Children.Add(dropTarget);
        foreach (var divider in new[] { stackedDivider, sideDivider })
        {
            divider.Visibility = Visibility.Collapsed;
            divider.Changed += translation => Drag(divider, translation);
            divider.Ended += () =>
            {
                if (liveSplit is { } live) EditorPanelCommands.SetSplit(layout, live);
                liveSplit = null;
                dragStart = null;
                Lay();
            };
            divider.Reset += () => EditorPanelCommands.SetSplit(layout, EditorPanelDefaults.SplitDefault);
        }
        SizeChanged += (_, _) => Lay();
        panel.PropertyChanged += Changed;
        EditorPanelCommands.Changed += Lay;
        Unloaded += (_, _) =>
        {
            panel.PropertyChanged -= Changed;
            EditorPanelCommands.Changed -= Lay;
        };
    }

    /// The layout as drawn (side by side already fallen back to stacked when narrow), and room for what floats over the panel's bottom edge when
    /// the board's pane reaches it: the interview's dock (`PanelArrangement.DockInset`, more when lifted over the results strip); 0 in practice,
    /// which has no dock.
    public void Update(PanelLayout effective, double dockInset)
    {
        if (layout == effective && this.dockInset == dockInset) return;
        layout = effective;
        this.dockInset = dockInset;
        Lay();
    }

    private void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorPanelState.Shown) or nameof(EditorPanelState.Dragging) or nameof(EditorPanelState.DropSwaps)) Lay();
    }

    private void Drag(PaneDivider divider, double translation)
    {
        var length = layout == PanelLayout.Stacked ? ActualHeight : ActualWidth;
        var boardFirst = EditorPanelCommands.BoardFirst(layout);
        if (dragStart is null)
        {
            var at = EditorPanelCommands.PlaceOf(layout, panel.Shown, ActualWidth, ActualHeight).Divider;
            dragStart = at is { } rect ? (layout == PanelLayout.Stacked ? rect.MinY : rect.MinX) : 0;
        }
        var (firstMin, secondMin) = PanelArrangement.Minimums(layout, boardFirst);
        liveSplit = PanelArrangement.Split(dragStart.Value + translation, length, firstMin, secondMin);
        Lay();
    }

    private static void Put(FrameworkElement element, PanelRect rect, bool visible, int z)
    {
        Canvas.SetLeft(element, rect.X);
        Canvas.SetTop(element, rect.Y);
        element.Width = Math.Max(0, rect.Width);
        element.Height = Math.Max(0, rect.Height);
        element.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        Canvas.SetZIndex(element, visible ? z : 0);
    }

    private void Lay()
    {
        if (ActualWidth < 1 || ActualHeight < 1) return;
        var size = new PanelSize(ActualWidth, ActualHeight);
        var boardFirst = EditorPanelCommands.BoardFirst(layout);
        var placement = PanelArrangement.Place(layout, panel.Shown, boardFirst, liveSplit ?? EditorPanelCommands.SplitOf(layout), size);
        Put(boardView, placement.Board, placement.BoardVisible, 1);
        // The board's page starts the first time it is shown.
        if (placement.BoardVisible) board.EnsureStarted();
        Put(code, placement.Code, placement.CodeVisible, 1);
        stackedDivider.Visibility = sideDivider.Visibility = Visibility.Collapsed;
        if (placement.Divider is { } divider) Put(layout == PanelLayout.Stacked ? stackedDivider : sideDivider, divider, true, 2);
        if (panel.Dragging is { } dragging && panel.DropSwaps)
        {
            // Where the dragged tab's pane will go: the other half.
            var target = dragging == PanelPane.Code ? placement.Board : placement.Code;
            Canvas.SetLeft(dropTarget, target.X + 6);
            Canvas.SetTop(dropTarget, target.Y + 6);
            dropTarget.Width = Math.Max(0, target.Width - 12);
            dropTarget.Height = Math.Max(0, target.Height - 12);
            dropTarget.Visibility = Visibility.Visible;
            Canvas.SetZIndex(dropTarget, 3);
        }
        else dropTarget.Visibility = Visibility.Collapsed;
        var inset = placement.BoardAtBottom ? dockInset : 0;
        if (inset != lastInset)
        {
            lastInset = inset;
            board.SetBottomInset(inset);
        }
        if (panel.BoardVisible != placement.BoardVisible) panel.SetBoardVisible(placement.BoardVisible);
    }
}

/// The band between the panes as a handle: a hairline, a grip that brightens under the pointer and while held, the resize pointer, a double-click
/// to reset to half and half. The room's column handles, turned for either direction.
public sealed partial class PaneDivider : Grid
{
    public event Action<double>? Changed;
    public event Action? Ended;
    public event Action? Reset;
    private readonly bool vertical;
    private readonly Rectangle line = new();
    private readonly Rectangle grip = new() { RadiusX = 1.5, RadiusY = 1.5, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    private double? start;
    private bool hovering;

    /// `vertical`: panes above and below, dragged up and down.
    public PaneDivider(bool vertical)
    {
        this.vertical = vertical;
        Background = Palette.Panel;
        ProtectedCursor = InputSystemCursor.Create(vertical ? InputSystemCursorShape.SizeNorthSouth : InputSystemCursorShape.SizeWestEast);
        line.Fill = Palette.Line;
        if (vertical) { line.Height = 1; line.VerticalAlignment = VerticalAlignment.Center; line.HorizontalAlignment = HorizontalAlignment.Stretch; }
        else { line.Width = 1; line.HorizontalAlignment = HorizontalAlignment.Center; line.VerticalAlignment = VerticalAlignment.Stretch; }
        Children.Add(line);
        Children.Add(grip);
        Paint();
        PointerEntered += (_, _) => { hovering = true; Paint(); };
        PointerExited += (_, _) => { hovering = false; Paint(); };
        PointerPressed += (_, e) =>
        {
            start = Along(e);
            CapturePointer(e.Pointer);
            Paint();
            e.Handled = true;
        };
        PointerMoved += (_, e) =>
        {
            if (start is { } from) Changed?.Invoke(Along(e) - from);
        };
        PointerReleased += (_, e) => Finish(e);
        PointerCaptureLost += (_, e) => Finish(e);
        DoubleTapped += (_, _) => Reset?.Invoke();
        ToolTipService.SetToolTip(this, "Drag to resize the code and the board · double-click to share it evenly");
        AutomationProperties.SetName(this, "Divider between the code and the board");
        AutomationProperties.SetHelpText(this, "Double-click to share the panel evenly");
    }

    private double Along(PointerRoutedEventArgs e)
    {
        var at = e.GetCurrentPoint(null).Position;
        return vertical ? at.Y : at.X;
    }

    private void Paint()
    {
        var dragging = start is not null;
        grip.Fill = dragging ? Palette.BrandGradient : hovering ? Palette.Label3 : Palette.Line2;
        var thin = dragging || hovering ? 3 : 2;
        if (vertical) { grip.Width = dragging ? 44 : 30; grip.Height = thin; }
        else { grip.Width = thin; grip.Height = dragging ? 44 : 30; }
    }

    private void Finish(PointerRoutedEventArgs e)
    {
        if (start is null) return;
        start = null;
        ReleasePointerCapture(e.Pointer);
        Paint();
        Ended?.Invoke();
    }
}

// MARK: - The tab row

/// The row above the editor, with as much as its width holds: the layout buttons go first, so a narrow pane never cuts off the tabs or Run.
/// The cursor's line and column and the Autocomplete switch are in the line under the code (`EditorStatus`). `row(showsLayout)` makes the
/// row's content.
public sealed partial class EditorTabRow : UserControl
{
    private readonly Func<bool, bool, FrameworkElement> row;
    private (bool Layout, bool Key)? shows;

    public EditorTabRow(Func<bool, bool, FrameworkElement> row)
    {
        this.row = row;
        Height = 44;
        SizeChanged += (_, e) => Lay(e.NewSize.Width);
        Content = row(true, true);
        IsTabStop = false;
    }

    /// Draws the row again, as wide as it was.
    public void Refresh()
    {
        shows = null;
        Lay(ActualWidth);
    }

    private void Lay(double width)
    {
        // The roomiest version that fits (SwiftUI's `ViewThatFits`): the layout control goes first, then Run's key hint.
        FrameworkElement? chosen = null;
        (bool Layout, bool Key) choice = default;
        foreach (var (layout, key) in new[] { (true, true), (false, true), (false, false) })
        {
            chosen = row(layout, key);
            choice = (layout, key);
            chosen.Measure(new Windows.Foundation.Size(double.PositiveInfinity, 44));
            if (width <= 0 || chosen.DesiredSize.Width <= width) break;
        }
        if (shows == choice && Content is not null) return;
        shows = choice;
        Content = chosen;
    }
}

/// Run, at the end of the tab row in every room that runs code. The tab row never gives it up, and nothing floats over the code.
public sealed partial class RunButton : UserControl
{
    /// `filled`: the room's one filled button, the next thing to do. A Codebase room's Run is secondary while the explain step is the one to
    /// work on, and once every step is done and Finish is the next thing.
    public RunButton(bool isRunning, string help, Action action, bool filled = true, bool showsKey = true)
    {
        var kind = filled ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var label = Ui.Row(7);
        if (isRunning) label.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 12, Height = 12, IsActive = true, Foreground = filled ? Palette.OnAccent : Palette.Label2 });
        else
        {
            var play = Ui.Image("play.fill", 9.5, filled ? Palette.OnAccent : Palette.Label);
            play.VerticalAlignment = VerticalAlignment.Center;
            if (!filled) play.ClearValue(TextBlock.ForegroundProperty);
            label.Children.Add(play);
        }
        label.Children.Add(OpenGrindButton.Words("Run", kind));
        if (showsKey) label.Children.Add(new KeyHint(KeyHint.Windows("⌘↩"), filled ? KeyHint.StyleKind.OnAccent : KeyHint.StyleKind.Cap));
        var button = new OpenGrindButton(label, kind);
        button.Click += (_, _) => action();
        button.Help(help);
        AutomationProperties.SetName(button, "Run");
        Content = button;
        IsTabStop = false;
        Button = button;
    }

    public OpenGrindButton Button { get; }
}

/// The tab row's left side: the code's tab (the language picker) and the board's. In tabs the shown one has the accent underline and a click on
/// the other switches; in a split both are visible, and a tab dragged into the other half swaps the panes.
public sealed partial class PanelTabs : UserControl
{
    /// `space`: the element the panel's own coordinates are taken in, for judging which half a dragged tab is over.
    public PanelTabs(ILanguageSwitching model, IEditorPanelHost host, ToolchainReport? toolchains, PanelLayout layout, UIElement space)
    {
        var isTabs = layout == PanelLayout.Tabs;
        var shown = host.Panel.Shown;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Stretch };
        row.Children.Add(Tab(host, PanelPane.Code, new LanguagePicker(model, toolchains), isTabs && shown == PanelPane.Code, layout, space));
        row.Children.Add(Tab(host, PanelPane.Board, new BoardTabFace(isTabs && shown == PanelPane.Board, host.Panel.BoardNews), isTabs && shown == PanelPane.Board, layout, space));
        Content = row;
        IsTabStop = false;
    }

    private static FrameworkElement Tab(IEditorPanelHost host, PanelPane pane, FrameworkElement face, bool selected, PanelLayout layout, UIElement space)
    {
        var isTabs = layout == PanelLayout.Tabs;
        var tab = new Grid { VerticalAlignment = VerticalAlignment.Stretch };
        face.VerticalAlignment = VerticalAlignment.Center;
        face.Opacity = isTabs && !selected ? 0.72 : 1;
        tab.Children.Add(face);
        var dragged = false;
        // An unselected code tab is a tab first: the first click shows the code, the next opens the language list.
        if ((isTabs && !selected) || pane == PanelPane.Board)
        {
            var cover = new PlainButton { Content = new Border { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) } };
            cover.Click += (_, _) =>
            {
                if (!dragged) host.ShowPane(pane);
                dragged = false;
            };
            cover.Help($"{pane.Title} ({pane.Shortcut})");
            AutomationProperties.SetName(cover, pane.Title);
            tab.Children.Add(cover);
        }
        if (selected)
        {
            tab.Children.Add(new Rectangle
            {
                Height = 2, RadiusX = 1, RadiusY = 1, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(6, 0, 6, 0),
                IsHitTestVisible = false,
            });
        }
        if (!isTabs) SwapDrag(tab, host, pane, layout, space, () => dragged = true);
        return tab;
    }

    /// In a split, dragging a tab into the other half swaps the panes. The halves are judged in the panel's own coordinates. The drag starts
    /// after 12 points, so a click and a language list still work; handled presses are listened to as well.
    private static void SwapDrag(UIElement tab, IEditorPanelHost host, PanelPane pane, PanelLayout layout, UIElement space, Action started)
    {
        (double X, double Y)? from = null;
        var active = false;
        tab.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler((_, e) =>
        {
            var at = e.GetCurrentPoint(space).Position;
            from = (at.X, at.Y);
            active = false;
        }), true);
        tab.AddHandler(UIElement.PointerMovedEvent, new PointerEventHandler((_, e) =>
        {
            if (from is not { } begin) return;
            var at = e.GetCurrentPoint(space).Position;
            if (!active)
            {
                if (Math.Sqrt(Math.Pow(at.X - begin.X, 2) + Math.Pow(at.Y - begin.Y, 2)) < 12) return;
                active = true;
                started();
                tab.CapturePointer(e.Pointer);
            }
            host.Panel.Dragging = pane;
            host.Panel.DropSwaps = EditorPanelSpace.CrossesToOtherHalf(pane, (at.X, at.Y), layout, EditorPanelCommands.BoardFirst(layout),
                new PanelSize(space is FrameworkElement f ? f.ActualWidth : 0, space is FrameworkElement g ? g.ActualHeight : 0));
        }), true);
        void Finish(PointerRoutedEventArgs e)
        {
            if (from is null) return;
            from = null;
            if (active) tab.ReleasePointerCapture(e.Pointer);
            var swaps = active && host.Panel.DropSwaps;
            active = false;
            host.Panel.Dragging = null;
            host.Panel.DropSwaps = false;
            if (swaps) EditorPanelCommands.SetBoardFirst(layout, !EditorPanelCommands.BoardFirst(layout));
        }
        tab.AddHandler(UIElement.PointerReleasedEvent, new PointerEventHandler((_, e) => Finish(e)), true);
        tab.AddHandler(UIElement.PointerCaptureLostEvent, new PointerEventHandler((_, e) => Finish(e)), true);
    }
}

/// The board's tab: a chip like the code's file chip, a pen mark and "Board", and a dot in the accent when the interviewer drew on a board that
/// wasn't on screen.
public sealed partial class BoardTabFace : UserControl
{
    public BoardTabFace(bool selected, bool news = false)
    {
        var pen = Ui.Image("pencil.and.scribble", 11, selected ? Palette.AccentText : Palette.Label2);
        pen.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text("Board", 12.5, Palette.Label, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var chip = new Border
        {
            Height = 28, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(7), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = Ui.Row(7, pen, words),
        };
        var layers = new Grid { Padding = new Thickness(2) };
        layers.Children.Add(chip);
        if (news)
        {
            layers.Children.Add(new Ellipse
            {
                Width = 9, Height = 9, Fill = Palette.AccentColor, Stroke = Palette.Panel, StrokeThickness = 2,
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, -1, -1, 0),
            });
        }
        Hover.Track(this, (hovering, _) => chip.Background = hovering ? Palette.Raised2 : Palette.Raised);
        Content = layers;
        IsTabStop = false;
        AutomationProperties.SetName(this, news ? "Board, the interviewer drew on it" : "Board");
    }
}

/// The layout control at the right of the tab row: tabs, stacked, side by side in a small track, and in a split a swap button. Side by side stays
/// chosen when the panel is too narrow for it; the panel is drawn stacked until there is room.
public sealed partial class PanelLayoutControl : UserControl
{
    /// `effective`: the layout as drawn, which differs from the setting when side by side has fallen back. `inForce`: the layout in force when
    /// it isn't the setting (a lesson's code step, `PanelArrangement.InForce`); null for the setting.
    public PanelLayoutControl(PanelLayout effective, PanelLayout? inForce = null)
    {
        var chosen = inForce ?? EditorPanelCommands.LayoutSetting;
        var row = Ui.Row(4);
        if (effective != PanelLayout.Tabs)
        {
            // Fluent has no up-down pair like the Mac's: the left-right one, turned a quarter, for panes one above the other.
            var swap = new IconButton("arrow.left.arrow.right", "Swap the code and the board", () => EditorPanelCommands.SwapSides(effective), size: 26, iconSize: 11.5);
            if (effective == PanelLayout.Stacked)
            {
                swap.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
                swap.RenderTransform = new RotateTransform { Angle = 90 };
            }
            row.Children.Add(swap);
        }
        var track = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
        foreach (var option in Enum.GetValues<PanelLayout>()) track.Children.Add(Segment(option, option == chosen, effective));
        row.Children.Add(new Border
        {
            Padding = new Thickness(2), CornerRadius = new CornerRadius(8), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = track,
        });
        Content = row;
        IsTabStop = false;
    }

    private static FrameworkElement Segment(PanelLayout option, bool selected, PanelLayout effective)
    {
        var fallen = option == PanelLayout.SideBySide && selected && effective != PanelLayout.SideBySide;
        var color = selected ? (fallen ? Palette.Label3 : Palette.Label) : Palette.Label3;
        var face = new Grid { Width = 28, Height = 22, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        if (selected) face.Children.Add(ThumbShape.Make(6));
        var glyph = LayoutGlyph(option, color);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        face.Children.Add(glyph);
        var button = new PlainButton { Content = face, Width = 28, Height = 22 };
        button.Click += (_, _) => EditorPanelCommands.SetLayout(option);
        button.Help(fallen
            ? $"Side by side needs a wider panel ({(int)PanelArrangement.SideBySideMinWidth} pt); stacked until there's room (Ctrl+\\)"
            : $"{option.Title} (Ctrl+\\ cycles)");
        AutomationProperties.SetName(button, option.Title);
        return button;
    }

    /// The Mac's SF Symbols for the three layouts, drawn: a window with its top third filled, split in two rows, split in two columns.
    private static FrameworkElement LayoutGlyph(PanelLayout option, Brush color)
    {
        const double w = 15, h = 12;
        var grid = new Grid { Width = w, Height = h };
        grid.Children.Add(new Border { BorderBrush = color, BorderThickness = new Thickness(1.2), CornerRadius = new CornerRadius(2.5) });
        switch (option)
        {
            case PanelLayout.Tabs:
                grid.Children.Add(new Border { Background = color, Height = 4, VerticalAlignment = VerticalAlignment.Top, CornerRadius = new CornerRadius(2, 2, 0, 0) });
                break;
            case PanelLayout.Stacked:
                grid.Children.Add(new Rectangle { Fill = color, Height = 1.2, VerticalAlignment = VerticalAlignment.Center });
                break;
            default:
                grid.Children.Add(new Rectangle { Fill = color, Width = 1.2, HorizontalAlignment = HorizontalAlignment.Center });
                break;
        }
        return grid;
    }
}

/// The layout commands, shared by the keys and the control.
public static class EditorPanelCommands
{
    /// A layout choice changed: the panel lays out again and the tab row draws its control again.
    public static event Action? Changed;

    private static LocalDefaults? Defaults => AppModel.Current?.Defaults;

    private static void Store(string key, string value)
    {
        Defaults?.Set(key, value);
        Changed?.Invoke();
    }

    /// The remembered layout.
    public static PanelLayout LayoutSetting => ChosenLayout ?? PanelLayout.Tabs;

    /// The layout the person chose; null until they choose one.
    public static PanelLayout? ChosenLayout => PanelLayoutExtensions.FromRawValue(Defaults?.Get(EditorPanelDefaults.LayoutKey));

    public static void SetLayout(PanelLayout layout) => Store(EditorPanelDefaults.LayoutKey, layout.RawValue);

    /// Ctrl+\: tabs → stacked → side by side → tabs.
    public static void CycleLayout() => SetLayout(LayoutSetting.Next);

    /// Whether the board is the first pane (above, or on the left) in `layout` (the layout as drawn).
    public static bool BoardFirst(PanelLayout layout)
    {
        var fallback = layout == PanelLayout.Stacked ? EditorPanelDefaults.StackedBoardFirstDefault : EditorPanelDefaults.SideBoardFirstDefault;
        return Defaults?.Get(EditorPanelDefaults.BoardFirstKey(layout)) is { } text ? text == "true" : fallback;
    }

    public static void SetBoardFirst(PanelLayout layout, bool first) => Store(EditorPanelDefaults.BoardFirstKey(layout), first ? "true" : "false");

    /// Flips which side the board is on in `layout` (the layout as drawn).
    public static void SwapSides(PanelLayout layout)
    {
        if (layout == PanelLayout.Tabs) return;
        SetBoardFirst(layout, !BoardFirst(layout));
    }

    /// The first pane's share of the panel in `layout`.
    public static double SplitOf(PanelLayout layout) =>
        double.TryParse(Defaults?.Get(EditorPanelDefaults.SplitKey(layout)), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var share)
            ? share : EditorPanelDefaults.SplitDefault;

    public static void SetSplit(PanelLayout layout, double share) =>
        Store(EditorPanelDefaults.SplitKey(layout), share.ToString(System.Globalization.CultureInfo.InvariantCulture));

    /// Where the panes sit now, for a divider drag to start from.
    public static PanelArrangement.Placement PlaceOf(PanelLayout layout, PanelPane shown, double width, double height) =>
        PanelArrangement.Place(layout, shown, BoardFirst(layout), SplitOf(layout), new PanelSize(width, height));
}

// MARK: - Ctrl+Tab

public static class PanelTabKeysExtensions
{
    /// Ctrl+Tab and Ctrl+Shift+Tab, browser style, while a room with a board is on screen, and the layout keys: Ctrl+\ for the next layout and
    /// Ctrl+Shift+] and Ctrl+Shift+[ for the next and previous pane. `covered` says a sheet is up and the keys wait.
    public static void PanelTabKeys(this UIElement root, IEditorPanelHost host, Func<bool>? covered = null)
    {
        void Add(VirtualKey key, VirtualKeyModifiers modifiers, Action action)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = modifiers };
            accelerator.Invoked += (_, e) =>
            {
                if (covered?.Invoke() == true) return;
                action();
                e.Handled = true;
            };
            root.KeyboardAccelerators.Add(accelerator);
        }
        var control = VirtualKeyModifiers.Control;
        Add(VirtualKey.Tab, control, host.ShowNextPane);
        Add(VirtualKey.Tab, control | VirtualKeyModifiers.Shift, host.ShowPreviousPane);
        Add((VirtualKey)220, control, EditorPanelCommands.CycleLayout);
        Add((VirtualKey)221, control | VirtualKeyModifiers.Shift, host.ShowNextPane);
        Add((VirtualKey)219, control | VirtualKeyModifiers.Shift, host.ShowPreviousPane);
        root.KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
    }
}
#endif
