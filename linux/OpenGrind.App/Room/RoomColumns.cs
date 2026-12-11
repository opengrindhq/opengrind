using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

public static class RoomDefaults
{
    public const string StatementWidthKey = "room.statementWidth";
    public const string DesignStatementWidthKey = "room.designStatementWidth";
    public const string InterviewerWidthKey = "room.interviewerWidth";
    public const string AssistantWidthKey = "room.assistantWidth";
    public const string CodebaseStatementWidthKey = "room.codebaseStatementWidth";
    public const string CodebasePanelWidthKey = "room.codebasePanelWidth";
    public const string ShowStatementKey = "room.showStatement";
    public const string ShowInterviewerKey = "room.showInterviewer";
    public const string ShowTranscriptKey = "room.showTranscript";
    public const string ShowAssistantKey = "room.showAssistant";
    public const string OutputHeightKey = "room.outputHeight";
    public const string OutputCollapsedKey = "room.outputCollapsed";
    public const string LearnTimerKey = "room.learnTimer";

    public static string OpenWidthKey(string sideWidthKey) => sideWidthKey + ".open";
}

/// The room's column widths, as pure layout rules.
public static class RoomColumnLayout
{
    public const double StatementDefault = 420;
    public const double DesignStatementDefault = 320;
    public const double CodebaseStatementDefault = 380;
    public const double StatementMin = 280;
    public const double StatementMax = 760;
    public const double ReadingShare = 0.5;
    public const double ReadingMin = 560;
    public const double ReadingMax = 860;

    public const double InterviewerDefault = 316;
    public const double InterviewerMax = 440;
    public const double InterviewerFullMin = 240;
    public const double StripWidth = 112;
    public const double StripBelow = 200;

    public const double EditorMin = 480;

    public sealed record Widths(double Statement, double Editor, double Interviewer);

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

    public static double SettleInterviewer(double width)
    {
        var w = Clamp(width, StripWidth, InterviewerMax);
        if (w >= InterviewerFullMin) return w;
        return w < (StripWidth + InterviewerFullMin) / 2 ? StripWidth : InterviewerFullMin;
    }

    public static bool IsStrip(double width) => width < StripBelow;

    public static double SqueezeLowest(double wanted, bool canBeStrip) => canBeStrip && IsStrip(wanted) ? StripWidth : InterviewerFullMin;

    public const double FileTreeWidth = 176;
    public const double AppFileTreeWidth = 216;
    public const double CodeBesideTreeMin = 560;
    public const double FileTreeMin = 140;
    public const double FileTreeMax = 420;

    public static double FileTreeDragLimit(double paneWidth) =>
        paneWidth > 0 ? Clamp(paneWidth - 1 - CodeBesideTreeMin, FileTreeMin, FileTreeMax) : FileTreeMax;

    public static double FileTreeWidthWanted(double? stored, bool isApp, double paneWidth) =>
        stored is > 0 ? Clamp(stored.Value, FileTreeMin, FileTreeDragLimit(paneWidth)) : isApp ? AppFileTreeWidth : FileTreeWidth;

    public static bool HidesFileTree(double paneWidth, double treeWidth = FileTreeWidth) => paneWidth > 0 && paneWidth - treeWidth - 1 < CodeBesideTreeMin;

    public static double SideDragLimit(double available, bool showsStatement, double sideLowest)
    {
        var limit = available - (showsStatement ? StatementMin : 0) - EditorMin;
        return Math.Min(InterviewerMax, Math.Max(sideLowest, limit));
    }

    public static double Clamp(double value, double low, double high) => Math.Min(Math.Max(value, low), high);
}

/// What the room's panels share about the layout: whether the statement is being read wide or alone.
public sealed class RoomLayoutState : Observable
{
    private bool reading;
    public bool Reading { get => reading; set => Set(ref reading, value); }
    private bool alone;
    public bool Alone { get => alone; set => Set(ref alone, value); }
    public static WeakReference<RoomLayoutState>? Shown { get; set; }
}

/// The room's resizable 2- or 3-column layout: problem statement, editor/board, and optional right side panel.
public sealed class RoomColumns : Grid
{
    private readonly AppModel app;
    private readonly Control statementPanel;
    private readonly Control editorPanel;
    private readonly ColumnHandle handle;
    private readonly ColumnDefinition statementColumn = new();
    private readonly ColumnDefinition handleColumn = new() { Width = new GridLength(Metrics.Gutter) };
    private readonly ColumnDefinition sideHandleColumn = new() { Width = new GridLength(0) };
    private readonly ColumnDefinition sideColumn = new() { Width = new GridLength(0) };
    private readonly string statementWidthKey;
    private readonly double statementReset;
    private readonly ColumnHandle? sideHandle;
    private readonly Border? sidePanel;
    private readonly ContentPresenter sideHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Func<bool, Control>? side;
    private readonly string sideWidthKey;
    private readonly bool sideCanBeStrip;
    private bool? drawnAsStrip;
    private double? liveStatement;
    private double? liveSide;
    private double? dragStart;
    private bool showStatement;
    private bool showSide;
    public RoomLayoutState Layout { get; } = new();

    public RoomColumns(
        AppModel app,
        Control statement,
        Control editor,
        bool showStatement,
        string statementWidthKey = RoomDefaults.StatementWidthKey,
        double statementDefault = RoomColumnLayout.StatementDefault,
        Func<bool, Control>? side = null,
        bool showSide = false,
        string sideName = "",
        string sideWidthKey = RoomDefaults.InterviewerWidthKey,
        bool sideCanBeStrip = false)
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
        SetColumn(statement, 0);
        statement.ZIndex = 1;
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

        Layout.PropertyChanged += LayoutChanged;
        SizeChanged += (_, _) => Lay();
        AttachedToVisualTree += (_, _) =>
        {
            RoomLayoutState.Shown = new WeakReference<RoomLayoutState>(Layout);
            Lay();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            if (RoomLayoutState.Shown is { } weak && weak.TryGetTarget(out var target) && ReferenceEquals(target, Layout))
                RoomLayoutState.Shown = null;
        };
        RoomLayoutState.Shown = new WeakReference<RoomLayoutState>(Layout);
        Lay();
    }

    private void LayoutChanged(object? sender, PropertyChangedEventArgs e) => Lay();

    public bool ShowStatement
    {
        get => showStatement;
        set { showStatement = value; Lay(); }
    }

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
    private double Available => Math.Max(0, Bounds.Width - Metrics.Gutter * ((showStatement ? 1 : 0) + (showSide ? 1 : 0)));

    private RoomColumnLayout.Widths Current()
    {
        var wantedSide = liveSide ?? StoredSide;
        return RoomColumnLayout.Resolve(Available, showStatement ? liveStatement ?? StoredStatement : null, showSide ? wantedSide : null,
            Layout.Reading && liveStatement is null,
            liveSide is null && sideCanBeStrip ? RoomColumnLayout.SqueezeLowest(wantedSide, true) : SideLowest);
    }

    private void Lay()
    {
        if (Bounds.Width <= 0) return;
        var widths = Current();
        var alone = Layout.Alone && showStatement;
        statementPanel.IsVisible = showStatement;
        handle.IsVisible = showStatement && !alone;
        handleColumn.Width = new GridLength(showStatement ? Metrics.Gutter : 0);
        statementColumn.Width = new GridLength(showStatement ? widths.Statement : 0);
        SetColumnSpan(statementPanel, alone ? ColumnDefinitions.Count : 1);
        editorPanel.Opacity = alone ? 0 : 1;
        editorPanel.IsHitTestVisible = !alone;
        if (sidePanel is null || sideHandle is null || side is null) return;
        sideHandleColumn.Width = new GridLength(showSide ? Metrics.Gutter : 0);
        sideColumn.Width = new GridLength(showSide ? widths.Interviewer : 0);
        sidePanel.IsVisible = showSide;
        sideHandle.IsVisible = showSide && !alone;
        sidePanel.Opacity = alone ? 0 : 1;
        sidePanel.IsHitTestVisible = !alone;
        if (!showSide) return;
        var strip = sideCanBeStrip && RoomColumnLayout.IsStrip(widths.Interviewer);
        if (drawnAsStrip == strip) return;
        drawnAsStrip = strip;
        sideHost.Content = side(strip);
    }
}

/// The gutter between two panels, as a drag handle with double-click reset.
public sealed class ColumnHandle : Grid
{
    public event Action<double>? Changed;
    public event Action? Ended;
    public event Action? Reset;
    private readonly Rectangle grip = new() { Width = 2, Height = 30, RadiusX = 1, RadiusY = 1, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    private double? start;
    private bool hovering;
    private readonly bool thin;
    private const double ThinWidth = 6;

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
        Background = Brushes.Transparent;
        Cursor = new Cursor(StandardCursorType.SizeWestEast);
        Children.Add(grip);
        Paint();
        PointerEntered += (_, _) => { hovering = true; Paint(); };
        PointerExited += (_, _) => { hovering = false; Paint(); };
        PointerPressed += (_, e) =>
        {
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            start = e.GetPosition(TopLevel.GetTopLevel(this)).X;
            e.Pointer.Capture(this);
            Paint();
            e.Handled = true;
        };
        PointerMoved += (_, e) =>
        {
            if (start is { } x) Changed?.Invoke(e.GetPosition(TopLevel.GetTopLevel(this)).X - x);
        };
        PointerReleased += (_, e) => Finish(e.Pointer);
        PointerCaptureLost += (_, e) => Finish(e.Pointer);
        DoubleTapped += (_, _) => Reset?.Invoke();
        this.Help(help);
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

    private void Finish(IPointer pointer)
    {
        if (start is null) return;
        start = null;
        if (Equals(pointer.Captured, this)) pointer.Capture(null);
        Paint();
        Ended?.Invoke();
    }
}
