// Learn's and design's stages (`LearnStage`, `DesignStage`) are in InterviewStages.cs, which the tests compile without the window. Windows has no
// toolbar, so `roomChrome` and `RoomChromeSpace` are the top row's own toggles here.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.System;
using Windows.UI;

namespace OpenGrind.App;

/// The room while the interview runs; the report once it has finished.
public sealed partial class InterviewScreen : UserControl
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private bool? showsReport;

    public InterviewScreen(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        IsTabStop = false;
        Draw();
        this.TalkKey(model);
        model.PropertyChanged += Changed;
        app.PropertyChanged += AppChanged;
        Palette.Changed += AppearanceChanged;
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
            Palette.Changed -= AppearanceChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.State) or nameof(InterviewModel.IsLeaving)) Draw();
    }

    private void Draw()
    {
        var report = model.Result is not null && !model.IsLeaving;
        if (report == showsReport) return;
        showsReport = report;
        if (report)
        {
            var finished = new FinishedInterviewView(model, app);
            Content = finished;
            RoomFade.In(finished, 300);
        }
        else
        {
            Content = new InterviewRoomView(model, app);
        }
    }

    /// The editor's page is told about every change that affects it: its own settings, and the app switching appearance (a theme that matches the
    /// app follows it).
    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.Settings)) model.Editor.Apply(app.Settings.Editor, Palette.IsDark);
    }

    private void AppearanceChanged()
    {
        model.Editor.Apply(app.Settings.Editor, Palette.IsDark);
        // The board follows the app, not the editor's own theme: it is the panel.
        model.Board.Apply(Palette.IsDark);
    }
}

/// The interview room: a top bar with the phases, then three panels on the window's base, the statement, the editor (the widest, where the
/// candidate spends the interview) and the interviewer. The side panels collapse and the editor takes the width, and the dividers between them
/// drag; the choices are remembered.
public sealed partial class InterviewRoomView : UserControl
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private readonly ContentPresenter topRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter toggle = new() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12, 12, 0, 0) };
    private readonly ContentPresenter finishing = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly RoomEndConfirmationLayer confirmation;
    private readonly RoomColumns columns;
    private readonly EditorArea? editorArea;
    private readonly DesignBoardArea? designArea;
    private RoomTopBar? topBar;
    private bool showInterviewer;
    /// The interviewer's pane last made, for Ctrl+T.
    private SamPane? samPane;
    private bool showStatement;
    private bool? finishingShown;

    public InterviewRoomView(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Shown = new WeakReference<InterviewRoomView>(this);
        showStatement = app.Defaults.Get(RoomDefaults.ShowStatementKey) != "false";
        showInterviewer = app.Defaults.Get(RoomDefaults.ShowInterviewerKey) != "false";
        var middle = new Grid();
        if (model.Talk is { } talk) middle.Children.Add(new TalkHelpArea(talk, model));
        else if (model.IsDesign) middle.Children.Add(designArea = new DesignBoardArea(model, showInterviewer, SetShowInterviewer));
        else middle.Children.Add(editorArea = new EditorArea(model, app, showInterviewer, SetShowInterviewer));
        middle.Children.Add(new AnalysisFailureLayer(model, app));
        var statementHost = new ContentPresenter { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        // Resizable columns, a Read mode and the interviewer's strip: RoomColumns.cs. Help keeps the practice's problem panel, its hints and its
        // Show solution as they were. A card is its own problem, so help on one has no problem panel.
        columns = new RoomColumns(app, Panel(statementHost), Panel(middle), StatementShown,
            statementWidthKey: model.IsDesign ? RoomDefaults.DesignStatementWidthKey : RoomDefaults.StatementWidthKey,
            statementDefault: model.IsDesign ? RoomColumnLayout.DesignStatementDefault : RoomColumnLayout.StatementDefault,
            side: isStrip => isStrip ? new SamStrip(model) : samPane = new SamPane(model), showSide: showInterviewer, sideName: model.Setup.InterviewerName,
            sideWidthKey: RoomDefaults.InterviewerWidthKey, sideCanBeStrip: true)
        {
            Margin = new Thickness(Metrics.Gutter, 0, Metrics.Gutter, Metrics.Gutter),
        };
        var root = new Grid { Background = Palette.Base };
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(Metrics.ToolbarHeight) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.Children.Add(topRow);
        Grid.SetRow(columns, 1);
        root.Children.Add(columns);
        root.Children.Add(toggle);
        var failure = new RoomFailureLayer(model, app);
        Grid.SetRowSpan(failure, 2);
        root.Children.Add(failure);
        Grid.SetRowSpan(finishing, 2);
        root.Children.Add(finishing);
        confirmation = new RoomEndConfirmationLayer(model);
        Grid.SetRowSpan(confirmation, 2);
        root.Children.Add(confirmation);
        Content = root;
        IsTabStop = false;
        var flagging = root.RoomFlagging(app, () => model.FlagSubject, open => model.RoomCoverChanged(RoomCover.Flag, open));
        // A room with no code editor reads its question larger; a coding room keeps the page's own size.
        if (model.IsDesign || model.Setup.Problem.IsTalk || model.Talk is not null) StatementView.SetReading(statementHost, true);
        statementHost.Content = new StatementPane(model.HelpHandover?.Statement ?? model, app, columns.Layout, flagging);
        DrawTopRow();
        DrawToggle();
        DrawFinishing();
        Keys(root);
        model.PropertyChanged += Changed;
        app.PropertyChanged += AppChanged;
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
        };
    }

    /// A panel of the room: the panel's surface with its hairline rim and radius; the web views inside are clipped to its corners.
    private static Border Panel(UIElement content)
    {
        var panel = PanelLook.Panel(content);
        panel.Padding = new Thickness(1);
        return panel;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.State) or nameof(InterviewModel.IsLeaving)) DrawFinishing();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AppModel.RoomLeave):
                DrawTopRow();
                if (app.RoomLeave is { } words) _ = AskToLeave(words);
                break;
            case nameof(AppModel.PracticeOpening):
            case nameof(AppModel.HelpStart):
                DrawTopRow();
                break;
        }
    }

    /// Back's question, when something was done here.
    private async Task AskToLeave(RoomLeaveWords words)
    {
        if (XamlRoot is null) return;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot, Title = words.Title, Content = words.Message, PrimaryButtonText = words.Leave, CloseButtonText = words.Stay,
            DefaultButton = ContentDialogButton.Close, RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        ContentDialogResult answer;
        try { answer = await dialog.ShowAsync(); } catch { answer = ContentDialogResult.None; }
        if (answer == ContentDialogResult.Primary) app.ConfirmRoomLeave(); else app.CancelRoomLeave();
    }

    private void DrawTopRow()
    {
        topBar = new RoomTopBar(model, app, SideToggle());
        topRow.Content = topBar;
    }

    /// The side panel's toggle, at the row's right beside End, over the panel it shows and hides.
    private IconButton SideToggle()
    {
        var name = model.Setup.InterviewerName;
        var button = new IconButton("sidebar.right", showInterviewer ? $"Hide {name}" : $"Show {name}", () => SetShowInterviewer(!showInterviewer),
            help: showInterviewer ? $"Hide {name} and give the editor the width (Ctrl+Alt+I)" : $"Show {name} (Ctrl+Alt+I)");
        TopRow.Register(button);
        return button;
    }

    /// The problem panel is on screen: shown, in a room that has one.
    private bool StatementShown => showStatement && !model.IsCardHelp;

    /// No toggle where the room has no problem panel (help on a card).
    private void DrawToggle() => toggle.Content = model.IsCardHelp ? null : new RoomProblemToggle(showStatement, ToggleStatement);

    /// The room on screen, for the snapshot tour, which shows and hides the side panels as the Mac's does through the defaults the views follow.
    public static WeakReference<InterviewRoomView>? Shown { get; set; }

    /// Both side panels, the problem and the interviewer, shown or hidden.
    public void SetSidePanels(bool shown)
    {
        if (shown != showStatement) ToggleStatement();
        SetShowInterviewer(shown);
    }

    private void ToggleStatement()
    {
        showStatement = !showStatement;
        Remember(RoomDefaults.ShowStatementKey, showStatement);
        columns.ShowStatement = StatementShown;
        DrawToggle();
    }

    private void SetShowInterviewer(bool show)
    {
        if (show == showInterviewer) return;
        showInterviewer = show;
        Remember(RoomDefaults.ShowInterviewerKey, show);
        columns.ShowSide = show;
        if (editorArea is not null) editorArea.ShowInterviewer = show;
        if (designArea is not null) designArea.ShowInterviewer = show;
        topBar?.SetSideToggle(SideToggle());
    }

    private void Remember(string key, bool value)
    {
        app.Defaults.Set(key, value ? "true" : "false");
        if (!app.Options.IsTour) app.Defaults.Save();
    }

    /// Shown while the session saves and the report model writes the report.
    private void DrawFinishing()
    {
        var shows = model.IsFinishing && !model.IsLeaving;
        if (shows == finishingShown) return;
        finishingShown = shows;
        if (!shows)
        {
            finishing.Content = null;
            return;
        }
        var overlay = new FinishingOverlay(model.Setup.InterviewerName, model.WritesReportAtEnd, model.ReportEstimate, model.IsLearn);
        finishing.Content = overlay;
        RoomFade.In(overlay, 300);
    }

    /// The Interview menu's keys: Ctrl+Enter runs, Ctrl+M mutes, Ctrl+Shift+C captions, Ctrl+Shift+D the debug drawer, Ctrl+J the results, Ctrl+1 and Ctrl+2 the
    /// panes, Ctrl+. ends, Ctrl+Shift+S the problem, Ctrl+Alt+I the interviewer and Ctrl+Alt+. and Ctrl+Alt+, a lesson's speed. With a sheet up the room waits, and its keys wait with it.
    /// The same keys pressed while the editor's page has the keyboard: the page passes them on (`EditorController.RoomKey`).
    private readonly Dictionary<(VirtualKey, VirtualKeyModifiers), Action> pageKeys = [];

    private void Keys(UIElement root)
    {
        void Add(VirtualKey key, VirtualKeyModifiers modifiers, Action action)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = modifiers };
            accelerator.Invoked += (_, e) =>
            {
                if (model.IsRoomCovered) return;
                action();
                e.Handled = true;
            };
            root.KeyboardAccelerators.Add(accelerator);
            pageKeys[(key, modifiers)] = () => { if (!model.IsRoomCovered) action(); };
        }
        var control = VirtualKeyModifiers.Control;
        Add(VirtualKey.Enter, control, () => { if (!model.IsDesign && model.Talk is null && model.SolutionShown is null) model.RunCode(); });
        Add(VirtualKey.M, control, model.ToggleMute);
        Add(VirtualKey.C, control | VirtualKeyModifiers.Shift, () => model.ShowCaptions = !model.ShowCaptions);
        Add(VirtualKey.D, control | VirtualKeyModifiers.Shift, () => model.ShowDebugDrawer = !model.ShowDebugDrawer);
        Add(VirtualKey.J, control, () => { if (!model.IsDesign) ResultsPanel.ToggleCollapsed(app.Defaults); });
        Add(VirtualKey.Number1, control, () => model.ShowPane(PanelPane.Code));
        Add(VirtualKey.Number2, control, () => model.ShowPane(PanelPane.Board));
        Add((VirtualKey)190, control, () =>
        {
            // In help it is the room's Finish: help off, then the practice finished.
            if (model.HelpActions is { } help) help.Finish();
            else if (model.IsLive) model.IsConfirmingEnd = true;
        });
        Add(VirtualKey.S, control | VirtualKeyModifiers.Shift, ToggleStatement);
        // Interview → Collapse transcript (⌘T on the Mac). The pane made last is the one on screen, or the one the strip stands in for: either
        // way the choice is kept and the next pane reads it.
        Add(VirtualKey.T, control, () => samPane?.ToggleTranscript());
        Add(VirtualKey.I, control | VirtualKeyModifiers.Menu, () => SetShowInterviewer(!showInterviewer));
        // A lesson's speed (the room's control). With Ctrl, so typing never changes it; Ctrl+Shift+. and , are the board's font size.
        Add((VirtualKey)190, control | VirtualKeyModifiers.Menu, model.SpeedUp);
        Add((VirtualKey)188, control | VirtualKeyModifiers.Menu, model.SlowDown);
        // The theme, from the editor's page; the window's own key (`OpenGrindCommands`) takes it everywhere else.
        pageKeys[(VirtualKey.L, control | VirtualKeyModifiers.Menu)] = app.SwitchTheme;
        root.KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
        model.Editor.RoomKey += PageKey;
        Unloaded += (_, _) => model.Editor.RoomKey -= PageKey;
    }

    private void PageKey(VirtualKey key, VirtualKeyModifiers modifiers)
    {
        if (pageKeys.TryGetValue((key, modifiers), out var action)) action();
    }
}

/// The room's top row, on the base beside the caption buttons: Back, the phases in the middle, and End.
public sealed partial class RoomTopBar : UserControl
{
    private readonly InterviewModel model;
    private readonly PhaseCapsule? capsule;
    private readonly StackPanel trailing;

    public RoomTopBar(InterviewModel model, AppModel app, UIElement sideToggle)
    {
        this.model = model;
        // Help on a card or a story has no stages to show: the row says what help is on.
        UIElement? centre = model.Talk is { } talk ? new TalkHelpCapsule(talk) : null;
        if (model.Talk is null)
        {
            centre = capsule = new PhaseCapsule(model.Snapshot.Phase, model.PhaseProgress, model.IsLearn, model.Format, model.DesignRound, model.Lesson)
            {
                // Words only: a press on it goes to the title bar behind.
                IsHitTestVisible = false,
            };
        }
        var theme = new ThemeSwitchButton(app);
        TopRow.Register(theme);
        trailing = Ui.Row(8, theme, new RoomEndButton(model), sideToggle);
        Content = new RoomTopRow(new RoomBackLink(app), centre, trailing, leadingToggle: !model.IsCardHelp);
        IsTabStop = false;
        if (capsule is null) return;
        model.PropertyChanged += Changed;
        Unloaded += (_, _) => model.PropertyChanged -= Changed;
    }

    public void SetSideToggle(UIElement toggle)
    {
        trailing.Children.RemoveAt(1);
        trailing.Children.Add(toggle);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InterviewModel.Snapshot)) capsule?.Update(model.Snapshot.Phase, model.PhaseProgress, model.Lesson);
    }
}

/// A room's top row: Back alone on the left, where a page's Back is, something in the middle, and the room's Finish on the right. Back leaves early; Finish completes. On Windows the caption buttons sit at the right end of the row, so Finish keeps clear
/// of them; the problem's toggle is at the left edge, before Back.
///
/// The middle is centred on the window while both sides can be equally wide. The right side is wide here (Finish and the caption buttons), so in
/// a narrow window it keeps its own width and the middle moves left, rather than running over Finish.
public sealed partial class RoomTopRow : Grid
{
    /// The caption buttons' width at the right of the tall title bar, and a gap.
    public static double CaptionReserve => CaptionArea.ButtonsWidth + CaptionArea.Gap;
    /// From the window's left edge to Back, past the problem's toggle (12 + 28 + 12).
    public const double LeadingPastToggle = 52;
    /// From the window's left edge to Back in a room with no problem toggle (system design practice).
    public const double Leading = 24;
    /// Each side keeps room for Back to name a page of ordinary length; the centre goes compact before Back shortens to nothing.
    private const double SideMinimum = LeadingPastToggle + 14 + 140;

    private readonly FrameworkElement trailing;
    private readonly PhaseCapsule? capsule;

    /// What the two sides leave the middle, as last measured.
    public double CentreRoom { get; private set; } = double.PositiveInfinity;

    /// `leadingToggle`: the problem's toggle is at the leading edge, before Back, so Back starts a gap past it.
    public RoomTopRow(UIElement back, UIElement? centre, FrameworkElement trailing, bool leadingToggle = true)
    {
        this.trailing = trailing;
        capsule = centre as PhaseCapsule;
        Height = Metrics.ToolbarHeight;
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = SideMinimum });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = SideMinimum });
        var left = new Grid { Padding = new Thickness(leadingToggle ? LeadingPastToggle : Leading, 0, 14, 0), VerticalAlignment = VerticalAlignment.Center };
        left.Children.Add(back);
        if (back is FrameworkElement b) b.HorizontalAlignment = HorizontalAlignment.Left;
        Children.Add(left);
        if (centre is FrameworkElement c)
        {
            c.VerticalAlignment = VerticalAlignment.Center;
            SetColumn(c, 1);
            Children.Add(c);
        }
        var right = new Grid { Padding = new Thickness(14, 0, CaptionReserve, 0), VerticalAlignment = VerticalAlignment.Center };
        trailing.HorizontalAlignment = HorizontalAlignment.Right;
        right.Children.Add(trailing);
        SetColumn(right, 2);
        Children.Add(right);
    }

    protected override Windows.Foundation.Size MeasureOverride(Windows.Foundation.Size availableSize)
    {
        // The right side's whole width, asked for with no limit: measured inside its column it would report no more than the column.
        trailing.Measure(new Windows.Foundation.Size(double.PositiveInfinity, availableSize.Height));
        var side = Math.Max(SideMinimum, 14 + CaptionReserve + Math.Ceiling(trailing.DesiredSize.Width));
        if (Math.Abs(ColumnDefinitions[2].MinWidth - side) > 0.5) ColumnDefinitions[2].MinWidth = side;
        if (!double.IsInfinity(availableSize.Width))
        {
            CentreRoom = Math.Max(0, availableSize.Width - SideMinimum - side);
            // The phases go compact when that isn't enough (`PhaseCapsule.Room`).
            if (capsule is not null) capsule.Room = CentreRoom;
        }
        return base.MeasureOverride(availableSize);
    }
}

/// The problem panel's toggle, at the window's left before Back, over the panel it shows and hides, where the library keeps its sidebar's toggle.
public sealed partial class RoomProblemToggle : UserControl
{
    public RoomProblemToggle(bool showStatement, Action toggle)
    {
        var button = new IconButton("sidebar.left", showStatement ? "Hide the problem" : "Show the problem", toggle,
            help: showStatement ? "Hide the problem (Ctrl+Shift+S)" : "Show the problem (Ctrl+Shift+S)", isOn: showStatement);
        TopRow.Register(button);
        Content = button;
        IsTabStop = false;
    }
}

/// Back in a room: "‹ Two Sum", the page the room was opened from, as every page names its way back. Ctrl+[ does the same.
public sealed partial class RoomBackLink : UserControl
{
    private readonly AppModel app;
    private readonly BackLink link;
    private INotifyPropertyChanged? room;

    /// Back follows whether it can leave as that changes, not as it was when the row was drawn: a room drawn under its start sheet, say,
    /// would otherwise keep Back off until something else drew the row again.
    public RoomBackLink(AppModel app)
    {
        this.app = app;
        link = new BackLink(app.RoomBackTitle, "Ctrl+[", app.BackFromRoom, compresses: true) { IsEnabled = app.CanGoBackFromRoom };
        Content = link;
        IsTabStop = false;
        Loaded += (_, _) =>
        {
            Watch(false);
            Watch(true);
            Refresh();
        };
        Unloaded += (_, _) => Watch(false);
    }

    private void Watch(bool on)
    {
        if (on)
        {
            app.PropertyChanged += Changed;
            room = app.LeavableRoom as INotifyPropertyChanged;
            if (room is not null) room.PropertyChanged += Changed;
        }
        else
        {
            app.PropertyChanged -= Changed;
            if (room is not null) room.PropertyChanged -= Changed;
            room = null;
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Refresh();

    private void Refresh()
    {
        var enabled = app.CanGoBackFromRoom;
        if (link.IsEnabled != enabled) link.IsEnabled = enabled;
    }
}

/// An interview's Finish: End interview (End session in Learn), behind the confirmation it always had. In the last five minutes it drops its red,
/// so only the clock is red. In help it is the practice's own Finish, as the practice room has it.
public sealed partial class RoomEndButton : UserControl
{
    private readonly InterviewModel model;
    private string? drawnFor;

    public RoomEndButton(InterviewModel model)
    {
        this.model = model;
        IsTabStop = false;
        Draw();
        model.PropertyChanged += Changed;
        Unloaded += (_, _) => model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.State) or nameof(InterviewModel.Snapshot)) Draw();
    }

    private void Draw()
    {
        var critical = model.ClockTone == ClockTone.Critical;
        var key = $"{model.IsHelp}|{critical}|{model.IsLive}|{model.HelpFinishLabel}";
        if (key == drawnFor) return;
        drawnFor = key;
        var button = model.IsHelp ? HelpFinish() : End(critical);
        TopRow.Register(button);
        Content = button;
    }

    private OpenGrindButton HelpFinish()
    {
        var flag = Ui.Image("flag.checkered", 11.5, Palette.OnAccent);
        var label = Ui.Row(7, flag, OpenGrindButton.Words(model.HelpFinishLabel, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium),
            new KeyHint("Ctrl+.", KeyHint.StyleKind.OnAccent));
        var button = new OpenGrindButton(label, OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => model.End();
        button.Help(model.HelpFinishTip);
        return button;
    }

    private OpenGrindButton End(bool critical)
    {
        var kind = critical ? OpenGrindButton.Kind.Secondary : OpenGrindButton.Kind.Danger;
        var glyph = Ui.Image("phone.down.fill", 11, Palette.End);
        // The button's own colour: the end red, or the label's once only the clock is red.
        glyph.ClearValue(TextBlock.ForegroundProperty);
        var label = Ui.Row(7, glyph, OpenGrindButton.Words(model.IsLearn ? "End session" : "End interview", kind, OpenGrindButton.Size.Medium),
            new KeyHint("Ctrl+.", KeyHint.StyleKind.Plain, critical ? Palette.Label3 : Palette.Faded(Palette.End, 0.75)));
        var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Medium) { IsEnabled = model.IsLive };
        button.Click += (_, _) => model.IsConfirmingEnd = true;
        button.Help(model.IsLearn ? "End the session (Ctrl+.)" : "End the interview (Ctrl+.)");
        return button;
    }
}

/// The End confirmation, drawn in the window under the End button with its right edge on the button's: a popover hung from the button could run
/// past the window's edge in a window as wide as the screen; drawn in the window, it can't. A click anywhere else is Keep going.
public sealed partial class RoomEndConfirmationLayer : Grid
{
    private readonly InterviewModel model;

    public RoomEndConfirmationLayer(InterviewModel model)
    {
        this.model = model;
        Draw();
        model.PropertyChanged += Changed;
        Unloaded += (_, _) => model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InterviewModel.IsConfirmingEnd)) Draw();
    }

    private void Draw()
    {
        Children.Clear();
        if (!model.IsConfirmingEnd) return;
        var outside = new Rectangle { Fill = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        outside.Tapped += (_, _) => model.IsConfirmingEnd = false;
        Children.Add(outside);
        var card = new EndConfirmation(InterviewModel.EndWarning(model.ReportPolicy, model.Setup.InterviewerName, model.IsLearn), model.IsLearn, model.End,
            () => model.IsConfirmingEnd = false);
        var panel = PanelLook.Panel(card, 14);
        var host = new Grid();
        var shape = new Rectangle { RadiusX = 14, RadiusY = 14, Fill = Palette.Panel };
        var shadow = new Grid { IsHitTestVisible = false };
        shadow.Children.Add(host);
        shadow.Children.Add(shape);
        Motion.Shadow(host, shape, () => Palette.DropShadow.Color, 28, 8);
        var floating = new Grid
        {
            HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top,
            // Under End: past the caption buttons and the side panel's toggle beside it.
            Margin = new Thickness(0, Metrics.ToolbarHeight + 2, RoomTopRow.CaptionReserve + 36, 0),
        };
        floating.Children.Add(shadow);
        floating.Children.Add(panel);
        Children.Add(floating);
        RoomFade.In(floating, 150, rise: -4);
    }
}

/// The file chip over the editor: the language's colour, then the file name. Practice's editor shows the same tab.
public sealed partial class RoomTitle : UserControl
{
    public RoomTitle(CodeLanguage language, string? file = null)
    {
        var color = Color(language);
        var dot = new Rectangle
        {
            Width = 8, Height = 8, RadiusX = 2, RadiusY = 2, VerticalAlignment = VerticalAlignment.Center,
            Fill = new LinearGradientBrush
            {
                StartPoint = new Windows.Foundation.Point(0, 0), EndPoint = new Windows.Foundation.Point(1, 1),
                GradientStops = { new GradientStop { Color = color, Offset = 0 }, new GradientStop { Color = Windows.UI.Color.FromArgb(153, color.R, color.G, color.B), Offset = 1 } },
            },
        };
        var name = Ui.Text(file ?? FileName(language), 12, Palette.Label, FontWeights.Medium, mono: true);
        name.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 28, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(7), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = Ui.Row(7, dot, name),
        };
        IsTabStop = false;
    }

    public static string FileName(CodeLanguage language) => "solution." + SessionDirectory.FileExtension(language);

    /// The language's own colour, as editor tabs mark files.
    public static Color Color(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => Rgb(0.23, 0.48, 0.84),
        CodeLanguage.Cpp => Rgb(0.0, 0.35, 0.61),
        CodeLanguage.Java => Rgb(0.89, 0.45, 0.13),
        CodeLanguage.JavaScript => Rgb(0.94, 0.79, 0.2),
        _ => Rgb(0.2, 0.55, 0.62),
    };

    private static Color Rgb(double r, double g, double b) => Windows.UI.Color.FromArgb(255, (byte)Math.Round(r * 255), (byte)Math.Round(g * 255), (byte)Math.Round(b * 255));
}

/// Intro → Wrap-up in a sunken track: done phases with a green dot, the current one on the accent gradient with its minutes, upcoming ones quiet.
/// The accent pill slides between phases.
///
/// In Learn the same track names Learn's stages (`LearnStage`) and has no minutes: nothing in Learn runs to a clock, so the track says where you
/// are on the path, not how long is left.
public sealed partial class PhaseCapsule : UserControl
{
    public static readonly List<Phase> Phases = [Phase.Intro, Phase.Clarify, Phase.Approach, Phase.Coding, Phase.Testing, Phase.FollowUps, Phase.WrapUp];

    private readonly bool learn;
    private readonly SessionFormat format;
    private readonly DesignRound round;
    /// A walkthrough: the track gives way to the step being taught, its number on the accent pill and its question beside it.
    private LessonProgress? lesson;
    private readonly Grid track = new();
    private readonly Grid pill = new() { Height = 24, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
    private StackPanel? labels;
    private Phase current;
    private (int Spent, int Planned)? progress;
    private double room = double.PositiveInfinity;
    private (double X, double Width)? pillAt;

    public PhaseCapsule(Phase current, (int Spent, int Planned)? progress, bool learn = false, SessionFormat format = SessionFormat.Coding, DesignRound round = DesignRound.Hld,
        LessonProgress? lesson = null)
    {
        this.lesson = lesson;
        this.current = current;
        this.progress = progress;
        this.learn = learn;
        this.format = format;
        this.round = round;
        var host = new Grid();
        var fill = new Rectangle { RadiusX = 6, RadiusY = 6, Fill = Palette.AccentGradient };
        var shine = new Border
        {
            CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Margin = new Thickness(0.5),
            BorderBrush = new LinearGradientBrush
            {
                StartPoint = new Windows.Foundation.Point(0.5, 0), EndPoint = new Windows.Foundation.Point(0.5, 0.5),
                GradientStops = { new GradientStop { Color = Palette.Rgba(255, 255, 255, 0.25), Offset = 0 }, new GradientStop { Color = Palette.Rgba(255, 255, 255, 0), Offset = 1 } },
            },
        };
        pill.Children.Add(host);
        pill.Children.Add(fill);
        pill.Children.Add(shine);
        Motion.Shadow(host, fill, () => Palette.AccentRing.Color, 12, 2);
        track.Children.Add(pill);
        Content = new Border
        {
            Padding = new Thickness(3), CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = track, HorizontalAlignment = HorizontalAlignment.Center,
        };
        IsTabStop = false;
        Draw();
        track.LayoutUpdated += (_, _) => PlacePill();
    }

    /// The width the row leaves the track: narrower steps first, then the current step without its minutes; every step keeps its name at every
    /// width.
    public double Room
    {
        get => room;
        set
        {
            if (Math.Abs(room - value) < 0.5) return;
            room = value;
            Draw();
        }
    }

    public void Update(Phase current, (int Spent, int Planned)? progress, LessonProgress? lesson = null)
    {
        if (current == this.current && progress == this.progress && SameStep(lesson, this.lesson)) return;
        this.current = current;
        this.progress = progress;
        this.lesson = lesson;
        Draw();
    }

    private static bool SameStep(LessonProgress? a, LessonProgress? b) =>
        a is null || b is null ? a is null && b is null : a.Current == b.Current && a.Titles.Count == b.Titles.Count;

    /// "Step 4 of 12" on the accent, then the step's question, cut to fit.
    private StackPanel LessonLabels(LessonProgress lesson)
    {
        var title = lesson.Current is { } at && at < lesson.Titles.Count ? lesson.Titles[at] : null;
        var heading = Ui.Text(LessonStepList.Heading(lesson), 12, Palette.OnAccent, FontWeights.SemiBold);
        heading.VerticalAlignment = VerticalAlignment.Center;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        row.Children.Add(new Border
        {
            Height = 24, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(6), Background = Palette.AccentGradient, Child = heading,
        });
        if (title is not null)
        {
            var question = Ui.Text(title, 12, Palette.Label2, FontWeights.Medium);
            question.MaxLines = 1;
            question.TextTrimming = TextTrimming.CharacterEllipsis;
            // What the row leaves it beside the step's number, up to 340.
            var taken = new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity);
            row.Children[0].Measure(taken);
            question.MaxWidth = Math.Clamp(room - row.Children[0].DesiredSize.Width - 30, 60, 340);
            question.VerticalAlignment = VerticalAlignment.Center;
            question.Margin = new Thickness(0, 0, 7, 0);
            row.Children.Add(question);
        }
        return row;
    }

    /// The track's steps, in order. System design has one track for Learn and Interview: its stages are the same either way.
    private List<string> Steps
    {
        get
        {
            if (format == SessionFormat.SystemDesign) return [.. Enum.GetValues<DesignStage>().Select(s => s.Title(round))];
            // A Build round names its steps as a low-level design does, in Learn and Interview alike.
            if (format == SessionFormat.Build) return [.. Phases.Select(p => p.Name(SessionFormat.Build))];
            return learn ? [.. Enum.GetValues<LearnStage>().Select(s => s.Title)] : [.. Phases.Select(Name)];
        }
    }

    private int CurrentIndex
    {
        get
        {
            if (format == SessionFormat.SystemDesign) return (int)DesignStage.Of(current);
            var index = Phases.IndexOf(current);
            var plain = index >= 0 ? index : current < Phase.Intro ? -1 : Phases.Count;
            if (format == SessionFormat.Build) return plain;
            return learn ? LearnStage.Of(current).Index : plain;
        }
    }

    private void Draw()
    {
        // The roomiest version that fits: SwiftUI's `ViewThatFits`.
        StackPanel? chosen = null;
        if (lesson is { } walk)
        {
            if (labels is not null) track.Children.Remove(labels);
            labels = LessonLabels(walk);
            track.Children.Add(labels);
            pill.Visibility = Visibility.Collapsed;
            pillAt = null;
            var step = walk.Current is { } at && at < walk.Titles.Count ? $": {walk.Titles[at]}" : "";
            AutomationProperties.SetName(this, LessonStepList.Heading(walk) + step);
            return;
        }
        foreach (var (inset, minutes) in new[] { (10.0, true), (6.0, true), (6.0, false) })
        {
            chosen = Labels(inset, minutes);
            chosen.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
            if (chosen.DesiredSize.Width + 8 <= room) break;
        }
        if (labels is not null) track.Children.Remove(labels);
        labels = chosen;
        if (labels is not null) track.Children.Add(labels);
        AutomationProperties.SetName(this, learn ? $"Stage: {LearnStage.Of(current).Title}" : $"Phase: {current.DisplayName}");
    }

    private StackPanel Labels(double inset, bool minutes)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 1 };
        var index = CurrentIndex;
        var steps = Steps;
        for (var i = 0; i < steps.Count; i++) row.Children.Add(Label(steps[i], i, index, inset, minutes));
        return row;
    }

    private FrameworkElement Label(string name, int index, int currentIndex, double inset, bool minutes)
    {
        StackPanel content;
        if (index == currentIndex)
        {
            content = Ui.Row(6, Ui.Text(name, 12, Palette.OnAccent, FontWeights.SemiBold));
            if (progress is { } p && !learn && minutes)
            {
                var time = Ui.Text($"{p.Spent} of {p.Planned} min", 10.5, Palette.OnAccent, FontWeights.Medium, mono: true);
                time.Opacity = 0.85;
                content.Children.Add(time);
            }
        }
        else if (index < currentIndex)
        {
            content = Ui.Row(inset == 10 ? 6 : 4, new Ellipse { Width = 5, Height = 5, Fill = Palette.Positive, VerticalAlignment = VerticalAlignment.Center },
                Ui.Text(name, 12, Palette.Label2, FontWeights.Medium));
        }
        else
        {
            content = Ui.Row(0, Ui.Text(name, 12, Palette.Label3, FontWeights.Medium));
        }
        foreach (var child in content.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        return new Border { Height = 24, Padding = new Thickness(inset, 0, inset, 0), Child = content };
    }

    /// The accent pill under the current step, sliding to it with a spring when the step moves on.
    private void PlacePill()
    {
        if (labels is null || lesson is not null) return;
        var index = CurrentIndex;
        if (index < 0 || index >= labels.Children.Count)
        {
            pill.Visibility = Visibility.Collapsed;
            pillAt = null;
            return;
        }
        if (labels.Children[index] is not FrameworkElement label || label.ActualWidth <= 0) return;
        var x = label.TransformToVisual(labels).TransformPoint(new Windows.Foundation.Point(0, 0)).X;
        if (pillAt is { } at && Math.Abs(at.X - x) < 0.5 && Math.Abs(at.Width - label.ActualWidth) < 0.5) return;
        var slides = pillAt is not null && pill.Visibility == Visibility.Visible;
        pillAt = (x, label.ActualWidth);
        pill.Visibility = Visibility.Visible;
        pill.Width = label.ActualWidth;
        var offset = new System.Numerics.Vector3((float)x, 0, 0);
        if (slides) Motion.SpringTranslate(pill, offset, 0.4, 0.15); else Motion.Place(pill, offset);
    }

    /// "Clarify", not the engine's "Clarifying": the capsule names the phases as a plan.
    private static string Name(Phase phase) => phase == Phase.Clarify ? "Clarify" : phase.DisplayName;
}

/// The room's middle panel in a system design session: the board and the dock, and nothing about code. The editor stays loaded out of sight,
/// because the session reads "the code on screen" when it ends, and here that is correctly nothing.
public sealed partial class DesignBoardArea : UserControl
{
    private readonly InterviewModel model;
    private readonly Action<bool> setShowInterviewer;
    private readonly ContentPresenter accessory = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentPresenter problem = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentPresenter drawer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private bool showInterviewer;

    private void DrawProblem()
    {
        if (model.Board.LoadProblem is not { } text)
        {
            problem.Content = null;
            return;
        }
        var words = Ui.Text(text, 12, Palette.Negative);
        words.VerticalAlignment = VerticalAlignment.Center;
        problem.Content = Ui.Row(6, Ui.Image("exclamationmark.triangle.fill", 12, Palette.Negative), words);
    }

    public DesignBoardArea(InterviewModel model, bool showInterviewer, Action<bool> setShowInterviewer)
    {
        this.model = model;
        this.showInterviewer = showInterviewer;
        this.setShowInterviewer = setShowInterviewer;
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var body = new Grid();
        body.Children.Add(new EditorWebView(model.Editor) { Width = 1, Height = 1, Opacity = 0, IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top });
        body.Children.Add(new BoardWebView(model.Board, showsProblem: false));
        // The board is all there is here, so its page starts with the room.
        model.Board.EnsureStarted();
        // The board's load problem and, with the interviewer's panel collapsed, the button that brings it back, top right as the Mac has them.
        var corner = Ui.Row(8, problem, accessory);
        corner.HorizontalAlignment = HorizontalAlignment.Right;
        corner.VerticalAlignment = VerticalAlignment.Top;
        corner.Margin = new Thickness(12);
        body.Children.Add(corner);
        DrawProblem();
        model.Board.ReadyChanged += DrawProblem;
        Unloaded += (_, _) => model.Board.ReadyChanged -= DrawProblem;
        body.Children.Add(new ControlDock(model) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 16) });
        grid.Children.Add(body);
        Grid.SetRow(drawer, 1);
        grid.Children.Add(drawer);
        Content = grid;
        IsTabStop = false;
        // The board is all there is: it is on screen, so the interviewer's drawings are never news.
        model.Panel.SetBoardVisible(true);
        DrawAccessory();
        DrawDrawer();
        model.PropertyChanged += Changed;
        Unloaded += (_, _) => model.PropertyChanged -= Changed;
    }

    public bool ShowInterviewer
    {
        get => showInterviewer;
        set
        {
            showInterviewer = value;
            DrawAccessory();
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(InterviewModel.ShowDebugDrawer)) DrawDrawer();
    }

    private void DrawAccessory()
    {
        if (showInterviewer)
        {
            accessory.Content = null;
            return;
        }
        var show = new OpenGrindButton(OpenGrindButton.Label("sidebar.right", model.Setup.InterviewerName, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        show.Click += (_, _) => setShowInterviewer(true);
        show.Help($"Show {model.Setup.InterviewerName} (Ctrl+Alt+I)");
        accessory.Content = show;
    }

    private void DrawDrawer()
    {
        var shows = model.ShowDebugDrawer;
        if (shows == drawer.Content is not null) return;
        drawer.Content = shows ? Ui.Column(0, Hairline.Make(), new DebugDrawer(model) { Height = 250 }) : null;
    }
}

/// Shown while the session saves and the report model writes the report (up to a minute).
public sealed partial class FinishingOverlay : Grid
{
    /// `writesReport`: Settings → Interview says Always, so the report is being written (and paid for) now. `learn`: the session is over and its
    /// summary is being written.
    public FinishingOverlay(string interviewer, bool writesReport = true, ReportCostEstimate? estimate = null, bool learn = false)
    {
        // The room's controls are blocked; the window can still be moved and maximized from its row, which is Windows' caption region.
        Children.Add(new Rectangle { Fill = Palette.Faded(Palette.Base, 0.82) });
        var orb = new SamOrb(SamOrb.MoodType.Thinking, 72) { HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 14) };
        var title = new TextBlock { Text = learn ? "Session over" : "Interview over", Foreground = Palette.Label, HorizontalAlignment = HorizontalAlignment.Center };
        Font.Display(title, 26, FontWeights.Bold);
        var line = Ui.Text(!writesReport ? (learn ? "Saving the session…" : "Saving the interview…")
            : learn ? $"{interviewer} is writing your summary. This can take a minute."
            : $"{interviewer} is writing your report. This can take a minute.", 14, Palette.Label2);
        line.HorizontalAlignment = HorizontalAlignment.Center;
        line.TextAlignment = TextAlignment.Center;
        line.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(14, orb, title, line);
        if (writesReport && estimate is { } cost)
        {
            var price = Ui.Text($"{cost.ModelName} · {cost.Short}", 11, Palette.Label3, mono: true);
            price.HorizontalAlignment = HorizontalAlignment.Center;
            price.Help(cost.Detail);
            column.Children.Add(price);
        }
        column.Padding = new Thickness(48, 40, 48, 40);
        var panel = PanelLook.Panel(column, 20);
        panel.HorizontalAlignment = HorizontalAlignment.Center;
        panel.VerticalAlignment = VerticalAlignment.Center;
        panel.MaxWidth = 560;
        Children.Add(panel);
    }
}
