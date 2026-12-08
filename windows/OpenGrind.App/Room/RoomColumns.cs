#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
#endif

namespace OpenGrind.App;

public static class RoomDefaults
{
    public const string StatementWidthKey = "room.statementWidth";
    public const string DesignStatementWidthKey = "room.designStatementWidth";
    public const string InterviewerWidthKey = "room.interviewerWidth";
    /// A Codebase room's assistant panel, which can be the strip.
    public const string AssistantWidthKey = "room.assistantWidth";
    /// A With AI room's brief, narrower than other problems.
    public const string CodebaseStatementWidthKey = "room.codebaseStatementWidth";
    /// An On your own Codebase room's teacher or interviewer, never a strip.
    public const string CodebasePanelWidthKey = "room.codebasePanelWidth";
    /// Whether the room shows the problem panel.
    public const string ShowStatementKey = "room.showStatement";
    public const string ShowInterviewerKey = "room.showInterviewer";
    public const string ShowTranscriptKey = "room.showTranscript";
    /// A With AI Codebase room's right column, the assistant (and an Interview's interviewer above it).
    public const string ShowAssistantKey = "room.showAssistant";
    /// The results panel under the code: how tall the person dragged it, and whether it is folded to its header. One for every room.
    public const string OutputHeightKey = "room.outputHeight";
    public const string OutputCollapsedKey = "room.outputCollapsed";
    /// Learn's optional timer: off until the learner turns it on.
    public const string LearnTimerKey = "room.learnTimer";

    /// The width a side panel had before a drag made it the strip, to open it at again.
    public static string OpenWidthKey(string sideWidthKey) => sideWidthKey + ".open";
}

/// The room's column widths, as rules: what a drag may set, what the window leaves room for, and what Read borrows from the editor. Pure, so the
/// rules are tested without a window.
public static class RoomColumnLayout
{
    public const double StatementDefault = 420;
    /// System design: the board is the work, so the question starts narrower.
    public const double DesignStatementDefault = 320;
    /// A With AI Codebase room's brief: the assistant takes the right, so the brief gives a little.
    public const double CodebaseStatementDefault = 380;
    public const double StatementMin = 280;
    public const double StatementMax = 760;
    /// Read widens the statement to this share of the room, within these bounds, and never narrows it.
    public const double ReadingShare = 0.5;
    public const double ReadingMin = 560;
    public const double ReadingMax = 860;

    public const double InterviewerDefault = 316;
    public const double InterviewerMax = 440;
    /// The narrowest the full interviewer panel (clock, orb, transcript) is drawn at.
    public const double InterviewerFullMin = 240;
    /// The thin strip: the orb and the caption.
    public const double StripWidth = 112;
    /// Below this width the interviewer is drawn as the strip.
    public const double StripBelow = 200;

    /// The editor keeps at least this much: the control dock with its reply field at its narrowest (about 460) and some margin, and about 50
    /// columns of code at 15 pt.
    public const double EditorMin = 480;

    public sealed record Widths(double Statement, double Editor, double Interviewer);

    /// The widths for `available` points of columns (gutters already taken off), the statement and interviewer at their wanted widths (null when
    /// hidden).
    public static Widths Resolve(double available, double? statement, double? interviewer, bool reading, double interviewerLowest = StripWidth)
    {
        var s = statement is { } st ? Clamp(st, StatementMin, StatementMax) : 0;
        if (reading && statement is not null) s = Math.Max(s, Clamp(available * ReadingShare, ReadingMin, ReadingMax));
        var i = interviewer is { } iv ? Clamp(iv, interviewerLowest, InterviewerMax) : 0;
        var overflow = s + i + EditorMin - available;
        if (overflow > 0 && statement is not null)
        {
            var give = Math.Min(overflow, Math.Max(0, s - StatementMin));
            s -= give;
            overflow -= give;
        }
        if (overflow > 0 && interviewer is not null)
        {
            var give = Math.Min(overflow, Math.Max(0, i - interviewerLowest));
            i -= give;
        }
        return new Widths(s, Math.Max(0, available - s - i), i);
    }

    /// Where a dragged interviewer width settles when the drag ends: between the strip and the full panel's minimum there is no good layout, so
    /// it goes to whichever is nearer.
    public static double SettleInterviewer(double width)
    {
        var w = Clamp(width, StripWidth, InterviewerMax);
        if (w >= InterviewerFullMin) return w;
        return w < (StripWidth + InterviewerFullMin) / 2 ? StripWidth : InterviewerFullMin;
    }

    public static bool IsStrip(double width) => width < StripBelow;

    /// The narrowest a narrow window squeezes a side panel: a full panel stays full, so only a drag makes the strip, and a panel already
    /// dragged to the strip stays the strip.
    public static double SqueezeLowest(double wanted, bool canBeStrip) => canBeStrip && IsStrip(wanted) ? StripWidth : InterviewerFullMin;

    /// A Codebase room's file tree, and the least the code keeps beside it: under that the tree steps aside on its own.
    public const double FileTreeWidth = 176;
    /// An app task's tree: a framework's packages and class names are longer than a project's.
    public const double AppFileTreeWidth = 216;
    public const double CodeBesideTreeMin = 560;

    /// How narrow and how wide a drag may make the tree.
    public const double FileTreeMin = 140;
    public const double FileTreeMax = 420;

    /// How wide a drag may take the tree in a code pane this wide: the code keeps what it needs beside the tree (so the tree doesn't step aside
    /// because of the drag), and the tree its own range. A pane not measured yet allows the most.
    public static double FileTreeDragLimit(double paneWidth) =>
        paneWidth > 0 ? Clamp(paneWidth - 1 - CodeBesideTreeMin, FileTreeMin, FileTreeMax) : FileTreeMax;

    /// The tree's width: the one the person dragged it to (`stored`, null or 0 for never) within what the pane has room for, else the default for
    /// an app task or a project.
    public static double FileTreeWidthWanted(double? stored, bool isApp, double paneWidth) =>
        stored is > 0 ? Clamp(stored.Value, FileTreeMin, FileTreeDragLimit(paneWidth)) : isApp ? AppFileTreeWidth : FileTreeWidth;

    /// The tree hides in a code pane this wide: the tree, its rule and the least code don't fit.
    public static bool HidesFileTree(double paneWidth, double treeWidth = FileTreeWidth) => paneWidth > 0 && paneWidth - treeWidth - 1 < CodeBesideTreeMin;

    /// How wide a drag may take the side panel. The statement gives way down to its own minimum, so a wide statement, or one widened to read,
    /// never leaves the side panel stuck where it is.
    public static double SideDragLimit(double available, bool showsStatement, double sideLowest)
    {
        var limit = available - (showsStatement ? StatementMin : 0) - EditorMin;
        return Math.Min(InterviewerMax, Math.Max(sideLowest, limit));
    }

    public static double Clamp(double value, double low, double high) => Math.Min(Math.Max(value, low), high);
}

#if !OG_PURE
/// What the room's panels share about the layout: whether the statement is being read wide. The statement panel's Read button flips it.
public sealed class RoomLayoutState : Observable
{
    private bool reading;
    public bool Reading { get => reading; set => Set(ref reading, value); }
    /// The statement fills the room and the editor steps aside, as a system design room's board does while its solution is read.
    private bool alone;
    public bool Alone { get => alone; set => Set(ref alone, value); }
    /// The room on screen, for the snapshot tour's Read step.
    public static WeakReference<RoomLayoutState>? Shown { get; set; }
}

/// The panels with drag handles between them: the problem, the editor, and in an interview the interviewer. Practice has no side panel. Widths are remembered (the statement's in `room.statementWidth` for every room, the side panel's under its own key); a
/// double-click on a handle resets its column. While a handle is dragged the width changes with no animation, frame by frame. The
/// interviewer's panel can shrink to its strip.
public sealed partial class RoomColumns : Grid
{
    private readonly AppModel app;
    private readonly FrameworkElement statementPanel;
    private readonly FrameworkElement editorPanel;
    private readonly ColumnHandle handle;
    private readonly ColumnDefinition statementColumn = new();
    private readonly ColumnDefinition handleColumn = new() { Width = new GridLength(Metrics.Gutter) };
    private readonly ColumnDefinition sideHandleColumn = new() { Width = new GridLength(0) };
    private readonly ColumnDefinition sideColumn = new() { Width = new GridLength(0) };
    private readonly string statementWidthKey;
    private readonly double statementReset;
    /// The side panel, when the room has one: its handle, the panel holding it, and what draws it (`true` for the strip).
    private readonly ColumnHandle? sideHandle;
    private readonly Border? sidePanel;
    private readonly ContentPresenter sideHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Func<bool, FrameworkElement>? side;
    private readonly string sideWidthKey;
    private readonly bool sideCanBeStrip;
    private bool? drawnAsStrip;
    private double? liveStatement;
    private double? liveSide;
    private double? dragStart;
    private bool showStatement;
    private bool showSide;
    public RoomLayoutState Layout { get; } = new();

    /// `side` draws the side panel (`true` when it is the strip); null for a room with nothing on the right. `sideName` is who or what it
    /// is, for the handle's help ("Sam").
    public RoomColumns(AppModel app, FrameworkElement statement, FrameworkElement editor, bool showStatement, string statementWidthKey = RoomDefaults.StatementWidthKey,
        double statementDefault = RoomColumnLayout.StatementDefault, Func<bool, FrameworkElement>? side = null, bool showSide = false, string sideName = "",
        string sideWidthKey = RoomDefaults.InterviewerWidthKey, bool sideCanBeStrip = false)
    {
        this.app = app;
        this.statementWidthKey = statementWidthKey;
        this.showStatement = showStatement;
        this.side = side;
        this.showSide = side is not null && showSide;
        this.sideWidthKey = sideWidthKey;
        this.sideCanBeStrip = sideCanBeStrip;
        statementReset = statementDefault;
        statementPanel = statement;
        editorPanel = editor;
        ColumnDefinitions.Add(statementColumn);
        ColumnDefinitions.Add(handleColumn);
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(sideHandleColumn);
        ColumnDefinitions.Add(sideColumn);
        SetColumn(editor, 2);
        Children.Add(editor);
        handle = new ColumnHandle("Drag to resize the problem · double-click to reset");
        SetColumn(handle, 1);
        Children.Add(handle);
        // The statement is drawn over the row, so it can fill the room without the editor laying out again.
        SetColumn(statement, 0);
        Canvas.SetZIndex(statement, 1);
        Children.Add(statement);
        handle.Changed += translation =>
        {
            var widths = Current();
            var start = dragStart ?? widths.Statement;
            dragStart = start;
            if (Layout.Reading) Layout.Reading = false;
            var limit = Available - (this.showSide ? widths.Interviewer : 0) - RoomColumnLayout.EditorMin;
            liveStatement = RoomColumnLayout.Clamp(start + translation, RoomColumnLayout.StatementMin,
                Math.Min(RoomColumnLayout.StatementMax, Math.Max(RoomColumnLayout.StatementMin, limit)));
            Lay();
        };
        handle.Ended += () =>
        {
            if (liveStatement is { } live) Store(statementWidthKey, live);
            liveStatement = null;
            dragStart = null;
            Lay();
        };
        handle.Reset += () =>
        {
            Layout.Reading = false;
            Store(statementWidthKey, statementReset);
            Lay();
        };
        if (side is not null)
        {
            sideHandle = new ColumnHandle($"Drag to resize {sideName} · double-click to reset");
            SetColumn(sideHandle, 3);
            Children.Add(sideHandle);
            sidePanel = PanelLook.Panel(sideHost);
            SetColumn(sidePanel, 4);
            Children.Add(sidePanel);
            sideHandle.Changed += translation =>
            {
                var widths = Current();
                var start = dragStart ?? widths.Interviewer;
                dragStart = start;
                var limit = RoomColumnLayout.SideDragLimit(Available, this.showStatement, SideLowest);
                liveSide = RoomColumnLayout.Clamp(start - translation, SideLowest, limit);
                Lay();
            };
            sideHandle.Ended += () =>
            {
                if (liveSide is { } live)
                {
                    var settled = this.sideCanBeStrip ? RoomColumnLayout.SettleInterviewer(live) : live;
                    // Dragged from a full panel to the strip: a click on the strip opens it to this width again.
                    if (this.sideCanBeStrip && RoomColumnLayout.IsStrip(settled) && dragStart is { } begun && !RoomColumnLayout.IsStrip(begun))
                        Store(RoomDefaults.OpenWidthKey(this.sideWidthKey), begun);
                    Store(this.sideWidthKey, settled);
                    liveSide = null;
                }
                dragStart = null;
                Lay();
            };
            sideHandle.Reset += () =>
            {
                Store(this.sideWidthKey, RoomColumnLayout.InterviewerDefault);
                Lay();
            };
        }
        Layout.PropertyChanged += (_, _) => Lay();
        SizeChanged += (_, _) => Lay();
        RoomLayoutState.Shown = new WeakReference<RoomLayoutState>(Layout);
        Lay();
    }

    public bool ShowStatement
    {
        get => showStatement;
        set { showStatement = value; Lay(); }
    }

    /// The side panel is shown; it can only be shown in a room that has one.
    public bool ShowSide
    {
        get => showSide;
        set { showSide = side is not null && value; Lay(); }
    }

    private void Store(string key, double width)
    {
        app.Defaults.Set(key, width.ToString(System.Globalization.CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    private double Stored(string key, double fallback) =>
        double.TryParse(app.Defaults.Get(key), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var w) ? w : fallback;

    private double StoredStatement => Stored(statementWidthKey, statementReset);

    private double StoredSide => Stored(sideWidthKey, RoomColumnLayout.InterviewerDefault);

    private double SideLowest => sideCanBeStrip ? RoomColumnLayout.StripWidth : RoomColumnLayout.InterviewerFullMin;

    private double Available => Math.Max(0, ActualWidth - Metrics.Gutter * ((showStatement ? 1 : 0) + (showSide ? 1 : 0)));

    private RoomColumnLayout.Widths Current()
    {
        var wantedSide = liveSide ?? StoredSide;
        return RoomColumnLayout.Resolve(Available, showStatement ? liveStatement ?? StoredStatement : null, showSide ? wantedSide : null,
            Layout.Reading && liveStatement is null,
            // While the handle is held the panel follows it down to the strip; otherwise the window never makes the strip.
            liveSide is null && sideCanBeStrip ? RoomColumnLayout.SqueezeLowest(wantedSide, true) : SideLowest);
    }

    private void Lay()
    {
        if (ActualWidth <= 0) return;
        var widths = Current();
        var alone = Layout.Alone && showStatement;
        statementPanel.Visibility = showStatement ? Visibility.Visible : Visibility.Collapsed;
        handle.Visibility = showStatement && !alone ? Visibility.Visible : Visibility.Collapsed;
        handleColumn.Width = new GridLength(showStatement ? Metrics.Gutter : 0);
        statementColumn.Width = new GridLength(showStatement ? widths.Statement : 0);
        // Alone, the statement fills the room and the editor and the side panel stay loaded under it, unseen.
        SetColumnSpan(statementPanel, alone ? ColumnDefinitions.Count : 1);
        editorPanel.Opacity = alone ? 0 : 1;
        editorPanel.IsHitTestVisible = !alone;
        if (sidePanel is null || sideHandle is null || side is null) return;
        sideHandleColumn.Width = new GridLength(showSide ? Metrics.Gutter : 0);
        sideColumn.Width = new GridLength(showSide ? widths.Interviewer : 0);
        sidePanel.Visibility = showSide ? Visibility.Visible : Visibility.Collapsed;
        sideHandle.Visibility = showSide && !alone ? Visibility.Visible : Visibility.Collapsed;
        sidePanel.Opacity = alone ? 0 : 1;
        sidePanel.IsHitTestVisible = !alone;
        if (!showSide) return;
        var strip = sideCanBeStrip && RoomColumnLayout.IsStrip(widths.Interviewer);
        if (drawnAsStrip == strip) return;
        drawnAsStrip = strip;
        sideHost.Content = side(strip);
    }
}

/// The gutter between two panels, as a handle: a short grip that brightens under the pointer and while held, the column-resize pointer, a
/// double-click to reset.
public sealed partial class ColumnHandle : Grid
{
    public event Action<double>? Changed;
    public event Action? Ended;
    public event Action? Reset;
    private readonly Rectangle grip = new() { Width = 2, Height = 30, RadiusX = 1, RadiusY = 1, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    private double? start;
    private bool hovering;
    private readonly bool thin;
    private const double ThinWidth = 6;

    /// `thin`: a thin handle laid over the edge of a panel, drawn only while it is under the pointer or held: for a rule inside a panel, where
    /// the gutter's grip would take room.
    public ColumnHandle(string help, bool thin = false)
    {
        this.thin = thin;
        if (thin)
        {
            Width = ThinWidth;
            grip.Width = 2;
            grip.Height = double.NaN;
            grip.RadiusX = grip.RadiusY = 0;
            grip.HorizontalAlignment = HorizontalAlignment.Right;
            grip.VerticalAlignment = VerticalAlignment.Stretch;
        }
        Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Transparent);
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.SizeWestEast);
        Children.Add(grip);
        Paint();
        PointerEntered += (_, _) => { hovering = true; Paint(); };
        PointerExited += (_, _) => { hovering = false; Paint(); };
        PointerPressed += (_, e) =>
        {
            start = e.GetCurrentPoint(null).Position.X;
            CapturePointer(e.Pointer);
            Paint();
            e.Handled = true;
        };
        PointerMoved += (_, e) =>
        {
            if (start is { } x) Changed?.Invoke(e.GetCurrentPoint(null).Position.X - x);
        };
        PointerReleased += (_, e) => Finish(e);
        PointerCaptureLost += (_, e) => Finish(e);
        DoubleTapped += (_, _) => Reset?.Invoke();
        ToolTipService.SetToolTip(this, help);
        AutomationProperties.SetName(this, "Column divider");
        AutomationProperties.SetHelpText(this, "Double-click to reset the width");
    }

    private void Paint()
    {
        var dragging = start is not null;
        if (thin)
        {
            if (dragging) grip.Fill = Palette.BrandGradient;
            else if (hovering) grip.Fill = Palette.Label3;
            else grip.Fill = null;
            return;
        }
        grip.Fill = dragging ? Palette.BrandGradient : hovering ? Palette.Label3 : Palette.Line2;
        grip.Width = dragging || hovering ? 3 : 2;
        grip.Height = dragging ? 44 : 30;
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
#endif
