using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.App;

/// The practice room: the interview room's layout without anyone in it. The statement and the editor are the room's own views; the hints and
/// the solution are under the problem, and nothing sits on the right, except in a Codebase room: With AI's assistant, an
/// Interview's interviewer, help's teacher.
public sealed class PracticeScreen : UserControl
{
    private readonly PracticeModel model;
    private readonly AppModel app;
    private readonly ContentPresenter topRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter banner = new() { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top };
    private readonly ContentPresenter over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter toggle = new() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12, 12, 0, 0) };
    private readonly RoomColumns columns;
    private readonly PracticeEditorArea editorArea;
    private readonly Border editorPanel;
    private SheetDialog? handInDialog;
    private bool showStatement;
    private bool showAssistant;
    private CodebaseInterviewLink? watchedHelp;
    private CodebaseNextAction? lastNext;

    private bool HasAssistant => model.Codebase?.Format.WithAI == true;
    private CodebaseInterviewLink? Call => model.CodebaseHelp ?? model.CodebaseInterview;
    private bool SideShown => HasAssistant ? showAssistant : model.CodebaseInterview is not null || model.CodebaseHelp is not null;

    public PracticeScreen(PracticeModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        showStatement = app.Defaults.Get(RoomDefaults.ShowStatementKey) != "false";
        showAssistant = app.Defaults.Get(RoomDefaults.ShowAssistantKey) != "false";
        editorArea = new PracticeEditorArea(model, app, showAssistant, SetShowAssistant, () => { if (!showStatement) ToggleStatement(); });
        editorPanel = Panel(editorArea);
        var statementHost = new ContentPresenter { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        var statementPanel = Panel(statementHost);

        if (model.Codebase is { } codebase)
        {
            var withAI = codebase.Format.WithAI;
            columns = new RoomColumns(app, statementPanel, editorPanel, showStatement,
                statementWidthKey: withAI ? RoomDefaults.CodebaseStatementWidthKey : RoomDefaults.StatementWidthKey,
                statementDefault: withAI ? RoomColumnLayout.CodebaseStatementDefault : RoomColumnLayout.StatementDefault,
                side: isStrip => isStrip ? new CodebaseSideStrip(model, codebase, app, Relayout) : new CodebaseSidePanel(model, codebase, app, Relayout),
                showSide: SideShown,
                sideName: withAI ? "the assistant" : model.CodebaseHelp is not null ? "the teacher" : "the interviewer",
                sideWidthKey: withAI ? RoomDefaults.AssistantWidthKey : RoomDefaults.CodebasePanelWidthKey,
                sideCanBeStrip: withAI);
        }
        else
        {
            columns = new RoomColumns(app, statementPanel, editorPanel, showStatement);
        }
        columns.Margin = new Thickness(Metrics.Gutter, 0, Metrics.Gutter, Metrics.Gutter);

        var root = new Grid { Background = Palette.Base };
        root.RowDefinitions.Add(new RowDefinition(Metrics.ToolbarHeight, GridUnitType.Pixel));
        root.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        root.Children.Add(topRow);
        Grid.SetRow(columns, 1);
        root.Children.Add(columns);
        root.Children.Add(toggle);
        banner.Margin = new Thickness(0, Metrics.ToolbarHeight, 0, 0);
        banner.MaxWidth = 560;
        Grid.SetRowSpan(banner, 2);
        root.Children.Add(banner);
        Grid.SetRowSpan(over, 2);
        root.Children.Add(over);
        Content = root;
        Focusable = false;

        var flagging = root.RoomFlagging(app, () => model.FlagSubject, open => model.IsFlagSheetOpen = open);
        statementHost.Content = new StatementPane(model, app, columns.Layout, flagging);
        DrawTopRow();
        DrawToggle();
        Keys(root);

        if (model.Assessment is { } initialRun) ShowRunStage(initialRun);
        if (model.Codebase is { } initialCodebase) lastNext = initialCodebase.Session.Progress.NextAction;

        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            app.PropertyChanged -= AppChanged;
            app.PropertyChanged += AppChanged;
            if (model.Build is { } build) { build.PropertyChanged -= BuildChanged; build.PropertyChanged += BuildChanged; }
            if (model.Assessment is { } run)
            {
                run.PropertyChanged -= RunChanged;
                run.PropertyChanged += RunChanged;
                ShowRunStage(run);
            }
            WatchHelp();
            if (model.Codebase is { } watching)
            {
                lastNext = watching.Session.Progress.NextAction;
                watching.PropertyChanged -= CodebaseChanged;
                watching.PropertyChanged += CodebaseChanged;
                watching.PropertyChanged -= AssistantAsked;
                watching.PropertyChanged += AssistantAsked;
            }
            RemoveHandler(KeyDownEvent, OnKeyDown);
            AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Bubble);
            model.Editor.RoomKey -= PageKey;
            model.Editor.RoomKey += PageKey;
            DrawTopRow();
            DrawToggle();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            if (model.Codebase is { } watched)
            {
                watched.PropertyChanged -= CodebaseChanged;
                watched.PropertyChanged -= AssistantAsked;
            }
            model.PropertyChanged -= Changed;
            if (model.Assessment is { } r) r.PropertyChanged -= RunChanged;
            app.PropertyChanged -= AppChanged;
            if (model.Build is { } b) b.PropertyChanged -= BuildChanged;
            if (watchedHelp is not null) watchedHelp.PropertyChanged -= HelpChanged;
            watchedHelp = null;
            RemoveHandler(KeyDownEvent, OnKeyDown);
            model.Editor.RoomKey -= PageKey;
        };
    }

    private void Relayout() => columns.ShowSide = SideShown;

    private void AssistantAsked(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CodebaseRoom.WantsPromptFocus) || model.Codebase is not { WantsPromptFocus: true } || !HasAssistant) return;
        if (!showAssistant) SetShowAssistant(true);
        var width = double.TryParse(app.Defaults.Get(RoomDefaults.AssistantWidthKey), NumberStyles.Float, CultureInfo.InvariantCulture, out var stored)
            ? stored : RoomColumnLayout.InterviewerDefault;
        if (width >= RoomColumnLayout.InterviewerFullMin) return;
        var open = double.TryParse(app.Defaults.Get(RoomDefaults.OpenWidthKey(RoomDefaults.AssistantWidthKey)), NumberStyles.Float, CultureInfo.InvariantCulture, out var before)
            ? before : RoomColumnLayout.InterviewerDefault;
        app.Defaults.Set(RoomDefaults.AssistantWidthKey, Math.Max(open, RoomColumnLayout.InterviewerFullMin).ToString(CultureInfo.InvariantCulture));
        if (!app.Options.IsTour) app.Defaults.Save();
        Relayout();
    }

    private void SetShowAssistant(bool show)
    {
        if (show == showAssistant) return;
        showAssistant = show;
        app.Defaults.Set(RoomDefaults.ShowAssistantKey, show ? "true" : "false");
        if (!app.Options.IsTour) app.Defaults.Save();
        columns.ShowSide = SideShown;
        editorArea.ShowAssistant = show;
        DrawTopRow();
    }

    private void WatchHelp()
    {
        var link = model.CodebaseHelp;
        if (ReferenceEquals(link, watchedHelp)) return;
        if (watchedHelp is not null) watchedHelp.PropertyChanged -= HelpChanged;
        watchedHelp = link;
        if (watchedHelp is not null) watchedHelp.PropertyChanged += HelpChanged;
    }

    private void HelpChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CodebaseInterviewLink.Ended) && watchedHelp is { Ended: true }) _ = app.TurnOffCodebaseHelp(model);
    }

    private static Border Panel(Control content)
    {
        var panel = PanelLook.Panel(content);
        panel.Padding = new Thickness(1);
        return panel;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(PracticeModel.IsFinished):
            case nameof(PracticeModel.SavedSessionID):
            case nameof(PracticeModel.IsRunningCode):
            case nameof(PracticeModel.Solved):
                DrawTopRow();
                break;
            case nameof(PracticeModel.SaveProblem):
                banner.Content = model.SaveProblem is { } problem ? Banner(problem) : null;
                break;
            case nameof(PracticeModel.CodebaseHelp):
                WatchHelp();
                columns.ShowSide = SideShown;
                DrawTopRow();
                break;
            case nameof(PracticeModel.Runs):
                if (model.LastRunSolves) _ = app.PracticePassed(model);
                break;
            case nameof(PracticeModel.Drafts):
                if (model.Language != CodeLanguage.Sql && app.Settings.Interview.Language != model.Language)
                    app.UpdateSettings(s => s.Interview.Language = model.Language);
                break;
        }
    }

    private void CodebaseChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (model.Codebase is not { } room || room.Session.Progress.NextAction == lastNext) return;
        lastNext = room.Session.Progress.NextAction;
        DrawTopRow();
    }

    private void RunChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (model.Assessment is not { } run) return;
        switch (e.PropertyName)
        {
            case nameof(AssessmentRun.Stage):
            case nameof(AssessmentRun.IsHandingIn):
                if (run.IsHandingIn || run.Stage != AssessmentRun.StageType.Part1) handInDialog?.Hide();
                ShowRunStage(run);
                break;
            case nameof(AssessmentRun.IsConfirmingHandIn):
                if (run.IsConfirmingHandIn && handInDialog is null && app.SheetHost is { } host)
                    _ = AssessmentRunControls.AskToHandIn(run, host, d => handInDialog = d);
                if (!run.IsConfirmingHandIn) handInDialog?.Hide();
                break;
        }
    }

    private void ShowRunStage(AssessmentRun run)
    {
        DrawTopRow();
        if (run.Stage == AssessmentRun.StageType.Between)
            editorPanel.Child = new AssessmentBetweenCard(app.StartAssessmentPart2, run.Part2);
    }

    private void BuildChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(BuildRoom.ExpandedFigure))
        {
            over.Content = model.Build?.ExpandedFigure is { } figure
                ? new ExpandedFigureView(figure, () => { if (model.Build is { } b) b.ExpandedFigure = null; })
                : null;
        }
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.PracticeOpening) or nameof(AppModel.RoomLeave) or nameof(AppModel.PracticeStep)) DrawTopRow();
        if (e.PropertyName == nameof(AppModel.RoomLeave) && app.RoomLeave is { } words) _ = AskToLeave(words);
        if (e.PropertyName == nameof(AppModel.Settings)) model.Editor.Apply(app.Settings.Editor, Palette.IsDark);
    }

    private async Task AskToLeave(RoomLeaveWords words)
    {
        if (app.SheetHost is not { } host) return;
        var confirmed = await AccountSheets.ConfirmDialog(host, words.Title, words.Message, words.Leave, words.Stay, primaryIsDefault: false);
        if (confirmed) app.ConfirmRoomLeave(); else app.CancelRoomLeave();
    }

    private void DrawTopRow()
    {
        Control trailing = model.Assessment is { } run ? new AssessmentRunControls(run, model, app) : FinishButton();
        if (HasAssistant)
        {
            var assistantToggle = new IconButton("sidebar.right", showAssistant ? "Hide the assistant" : "Show the assistant", () => SetShowAssistant(!showAssistant),
                help: showAssistant ? "Hide the assistant and give the editor the width (Ctrl+Alt+I)" : "Show the assistant (Ctrl+Alt+I)", isOn: showAssistant);
            TopRow.Register(assistantToggle);
            trailing = Ui.Row(8, trailing, assistantToggle);
        }
        Control? centre = model.Codebase is { } room ? new CodebasePhaseSteps(model, room) : null;
        topRow.Content = new RoomTopRow(new RoomBackLink(app), centre, trailing);
    }

    private Control FinishButton()
    {
        var saved = model.IsFinished && model.SavedSessionID is not null;
        var filled = !saved && (model.Codebase?.Session.Progress.NextAction.FillsFinish ?? true) && app.SolveCard(model) is null;
        var glyph = Ui.Image(saved ? "checkmark" : "flag.checkered", 11.5, filled ? Palette.OnAccent : Palette.Label);
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var kind = filled ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var interview = model.CodebaseInterview is not null;
        var label = Ui.Row(7, glyph, OpenGrindButton.Words(saved ? "Saved to History" : interview ? "Finish interview" : "Finish practice", kind, OpenGrindButton.Size.Medium));
        if (!saved) label.Children.Add(new KeyHint(KeyHint.Windows("⌘."), filled ? KeyHint.StyleKind.OnAccent : KeyHint.StyleKind.Cap));
        var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Medium) { IsEnabled = !(model.IsFinished || model.IsFlagSheetOpen) };
        button.Click += async (_, _) =>
        {
            try { await app.FinishPractice(); }
            catch (Exception ex) { Log.Error($"Finish practice failed: {ex.Message}"); }
        };
        button.Help(saved ? "This attempt is saved to History"
            : interview ? "Finish the interview and save it to History (Ctrl+.)" : "Finish and save this attempt to History (Ctrl+.)");
        TopRow.Register(button);
        return button;
    }

    private void DrawToggle() => toggle.Content = new RoomProblemToggle(showStatement, ToggleStatement);

    private void ToggleStatement()
    {
        showStatement = !showStatement;
        app.Defaults.Set(RoomDefaults.ShowStatementKey, showStatement ? "true" : "false");
        if (!app.Options.IsTour) app.Defaults.Save();
        columns.ShowStatement = showStatement;
        DrawToggle();
    }

    private static Control Banner(string text)
    {
        var glyph = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Warning);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return new Border
        {
            Padding = new Thickness(14, 10, 14, 10),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Menu,
            BorderBrush = Palette.Faded(Palette.Warning, 0.4),
            BorderThickness = new Thickness(1),
            Child = row,
            Margin = new Thickness(0, 6, 0, 0),
        };
    }

    private readonly Dictionary<(Key, KeyModifiers), Action> pageKeys = [];

    private void Keys(Control root)
    {
        void Add(Key key, KeyModifiers modifiers, Action action) => pageKeys[(key, modifiers)] = action;

        Add(Key.Enter, KeyModifiers.Control, () => { if (!model.IsFlagSheetOpen) model.Run(); });
        Add(Key.D1, KeyModifiers.Control, () => model.ShowPane(PanelPane.Code));
        Add(Key.D2, KeyModifiers.Control, () => model.ShowPane(PanelPane.Board));
        Add(Key.OemOpenBrackets, KeyModifiers.Control, () => { if (app.CanGoBackFromRoom) app.BackFromRoom(); });
        Add(Key.OemPeriod, KeyModifiers.Control, () =>
        {
            if (model.Assessment is { } run && (run.IsHandingIn || model.IsRunningCode)) return;
            _ = app.FinishPractice();
        });
        Add(Key.S, KeyModifiers.Control | KeyModifiers.Shift, ToggleStatement);
        Add(Key.I, KeyModifiers.Control | KeyModifiers.Alt, () => { if (HasAssistant) SetShowAssistant(!showAssistant); });
        Add(Key.J, KeyModifiers.Control, () => ResultsPanel.ToggleCollapsed(app.Defaults));

        Add(Key.M, KeyModifiers.Control, () => { if (Call is { } call && !model.IsFinished) call.ToggleMute(); });
        Add(Key.C, KeyModifiers.Control | KeyModifiers.Shift, () => { if (Call is { } call && !call.ReadsReplies) call.ShowCaptions = !call.ShowCaptions; });
        Add(Key.T, KeyModifiers.Control, () =>
        {
            if (Call is not { } call) return;
            call.TranscriptKey();
            CodebaseInterviewerPane.Remember(app, call);
        });

        if (model.ProjectFiles is not null)
        {
            Add(Key.F, KeyModifiers.Control | KeyModifiers.Shift, () => { if (!model.IsFlagSheetOpen) model.ShowProjectSearch(); });
            Add(Key.P, KeyModifiers.Control, model.ShowQuickOpen);
            Add(Key.F12, KeyModifiers.None, () => { if (!model.IsFlagSheetOpen) model.Editor.GoToDefinition(); });
            Add(Key.F12, KeyModifiers.Shift, () => { if (!model.IsFlagSheetOpen) model.Editor.FindUsages(); });
            Add(Key.OemMinus, KeyModifiers.Control, model.GoBack);
            Add(Key.OemMinus, KeyModifiers.Control | KeyModifiers.Shift, model.GoForward);
        }
        if (model.Codebase is not null)
        {
            Add(Key.L, KeyModifiers.Control, model.CiteSelection);
            Add(Key.K, KeyModifiers.Control, model.AskAboutSelection);
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Handled || app.IsSheetUp) return;
        var mods = e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt | KeyModifiers.Meta);
        if (e.Key == Key.Right && mods == KeyModifiers.Control)
        {
            if (model.IsFinished && !model.IsFlagSheetOpen && app.PracticeStep?.Next is not null && app.PracticeOpening is null)
            {
                app.PracticeGoNext();
                e.Handled = true;
            }
            return;
        }
        if (e.Key is Key.M or Key.T && mods == KeyModifiers.Control && Call is null) return;
        if (e.Key == Key.C && mods == (KeyModifiers.Control | KeyModifiers.Shift) && Call is null) return;
        if (pageKeys.TryGetValue((e.Key, mods), out var action))
        {
            action();
            e.Handled = true;
        }
    }

    private void PageKey(Key key, KeyModifiers modifiers)
    {
        if (app.IsSheetUp) return;
        var mods = modifiers & (KeyModifiers.Control | KeyModifiers.Shift | KeyModifiers.Alt | KeyModifiers.Meta);
        if (pageKeys.TryGetValue((key, mods), out var action)) action();
    }
}

/// The editor panel: the room's code and board tabs and layouts, Run in the tab row, and the results strip under the code.
public sealed class PracticeEditorArea : UserControl
{
    private readonly PracticeModel model;
    private readonly AppModel app;
    private readonly EditorTabRow tabRow;
    private readonly ContentPresenter switchBar = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter runtime = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter results = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter notice = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter kickoff = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid codeHost = new();
    private readonly EditorStatus status;
    private readonly ResultsStrip.Choices resultsChoices = new();
    private readonly ResultsRoom resultsRoom;
    private readonly EditorPanelBody body;
    private readonly Grid root = new();
    private double width;
    private PanelLayout? lastLayout;
    private bool resultsInPane;
    private readonly Action<bool>? setShowAssistant;
    private readonly CodebaseOutput? codebaseOutput;
    private (RunResult? Run, bool Running, CodeLanguage Language, string? Notice, string? Headline, int CustomTests)? resultsFor;
    private bool showAssistant;
    private bool solveDrawn;
    private readonly Action? readStage;

    public bool ShowAssistant
    {
        get => showAssistant;
        set
        {
            if (showAssistant == value) return;
            showAssistant = value;
            tabRow.Refresh();
        }
    }

    public PracticeEditorArea(PracticeModel model, AppModel app, bool showAssistant = true, Action<bool>? setShowAssistant = null, Action? readStage = null)
    {
        this.model = model;
        this.app = app;
        this.readStage = readStage;
        this.showAssistant = showAssistant;
        this.setShowAssistant = setShowAssistant;

        resultsRoom = new ResultsRoom(
            () => resultsInPane ? codeHost.Bounds.Height
                : root.RowDefinitions.Count > 5 ? root.RowDefinitions[4].ActualHeight + root.RowDefinitions[5].ActualHeight : 0,
            () => ResultsPanelLayout.Kept(boardAbove: !resultsInPane && Layout == PanelLayout.Stacked)
                + (model.Build is not null || model.Codebase is not null ? ResultsPanelLayout.FileTabsRow : 0),
            [root, codeHost]);
        if (model.Codebase is { } outputRoom)
            codebaseOutput = new CodebaseOutput(model, outputRoom, app.Defaults, resultsRoom);

        tabRow = new EditorTabRow(Row);
        var grid = root;
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star) { MinHeight = 120 });
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.Children.Add(tabRow);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        Grid.SetRow(switchBar, 2);
        grid.Children.Add(switchBar);
        if (model.Codebase is { } noticeRoom)
            notice.Content = new CodebaseStepNotice(model, noticeRoom);
        var above = Ui.Column(0, runtime, notice);
        Grid.SetRow(above, 3);
        grid.Children.Add(above);

        Control code = model.Codebase is { } codebase ? new BuildCodePane(model, null, app, codebase)
            : model.Build is { } build ? new BuildCodePane(model, build, app) : new EditorWebView(model.Editor);
        codeHost.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        codeHost.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        codeHost.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        codeHost.Children.Add(code);
        status = new EditorStatus(app, model.Cursor, SavedNow);
        Grid.SetRow(status, 1);
        codeHost.Children.Add(status);
        body = new EditorPanelBody(model.Panel, model.Board, codeHost);
        Grid.SetRow(body, 4);
        grid.Children.Add(body);
        Grid.SetRow(kickoff, 4);
        grid.Children.Add(kickoff);
        Grid.SetRow(results, 5);
        grid.Children.Add(results);
        Content = grid;
        Focusable = false;

        DrawSwitchBar();
        DrawRuntime();
        DrawResults();
        DrawKickoff();
        Lay();
        grid.PanelTabKeys(model);

        grid.SizeChanged += (_, e) =>
        {
            if (Math.Abs(width - e.NewSize.Width) < 0.5) return;
            width = e.NewSize.Width;
            EditorPanelSpace.Size = new PanelSize(e.NewSize.Width, e.NewSize.Height);
            Lay();
        };
        void Heard(CodeLanguage language, RuntimeState _) { if (language == model.Language) Dispatcher.UIThread.Post(DrawRuntime); }

        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            model.Panel.PropertyChanged -= PanelChanged;
            model.Panel.PropertyChanged += PanelChanged;
            app.PropertyChanged -= AppChanged;
            app.PropertyChanged += AppChanged;
            EditorPanelCommands.Changed -= Lay;
            EditorPanelCommands.Changed += Lay;
            if (model.Build is { } room) { room.PropertyChanged -= BuildChanged; room.PropertyChanged += BuildChanged; }
            if (model.CustomTests is { } bench) { bench.PropertyChanged -= CustomTestsChanged; bench.PropertyChanged += CustomTestsChanged; }
            if (model.Codebase is { } watched) { watched.PropertyChanged -= CodebaseChanged; watched.PropertyChanged += CodebaseChanged; }
            RuntimeStore.Shared.Changed -= Heard;
            RuntimeStore.Shared.Changed += Heard;
            DrawSwitchBar();
            DrawRuntime();
            DrawResults(force: true);
            DrawKickoff();
            Lay();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.Panel.PropertyChanged -= PanelChanged;
            app.PropertyChanged -= AppChanged;
            EditorPanelCommands.Changed -= Lay;
            if (model.Build is { } b) b.PropertyChanged -= BuildChanged;
            if (model.CustomTests is { } t) t.PropertyChanged -= CustomTestsChanged;
            if (model.Codebase is { } c) c.PropertyChanged -= CodebaseChanged;
            RuntimeStore.Shared.Changed -= Heard;
        };
    }

    private PanelLayout Layout => PanelArrangement.Effective(EditorPanelCommands.LayoutSetting, width);
    private bool StripInPane => Layout == PanelLayout.SideBySide || (Layout == PanelLayout.Stacked && !EditorPanelCommands.BoardFirst(PanelLayout.Stacked));

    private void Lay()
    {
        var layout = Layout;
        var inPane = StripInPane;
        if (inPane && !resultsInPane)
        {
            resultsInPane = true;
            root.Children.Remove(results);
            Grid.SetRow(results, 2);
            codeHost.Children.Add(results);
        }
        else if (!inPane && resultsInPane)
        {
            resultsInPane = false;
            codeHost.Children.Remove(results);
            Grid.SetRow(results, 5);
            root.Children.Add(results);
        }
        body.Update(layout, 0);
        if (lastLayout != layout)
        {
            lastLayout = layout;
            tabRow.Refresh();
        }
    }

    private void PanelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(EditorPanelState.Shown) or nameof(EditorPanelState.BoardNews)) tabRow.Refresh();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(PracticeModel.Cursor):
            case nameof(PracticeModel.SaveProblem):
                status.Update(model.Cursor, SavedNow);
                break;
            case nameof(PracticeModel.IsRunningCode):
            case nameof(PracticeModel.IsFinished):
            case nameof(PracticeModel.IsSwitchingLanguage):
            case nameof(PracticeModel.Drafts):
                tabRow.Refresh();
                DrawSwitchBar();
                DrawResults();
                DrawRuntime();
                break;
            case nameof(PracticeModel.LastResult):
            case nameof(PracticeModel.Solved):
                DrawResults();
                break;
        }
    }

    private void BuildChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(BuildRoom.Notice) or nameof(BuildRoom.Progress)) DrawResults();
    }

    private void CustomTestsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CustomTestBench.Version)) DrawResults();
    }

    private void CodebaseChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CodebaseRoom.Session) or nameof(CodebaseRoom.SubmitProblem)) DrawResults();
        if (e.PropertyName == nameof(CodebaseRoom.ShowsKickoff)) DrawKickoff();
    }

    private void DrawKickoff()
    {
        var shows = model.Codebase is { ShowsKickoff: true };
        body.IsVisible = !shows;
        if (!shows)
        {
            kickoff.Content = null;
            return;
        }
        if (kickoff.Content is not null || model.KickoffPlan(app.Settings) is not { } plan) return;
        kickoff.Content = new CodebaseKickoffView(plan, () =>
        {
            if (model.Codebase is { } room)
            {
                room.KickoffClosed = true;
                room.ShowsKickoff = false;
            }
            model.Editor.Focus();
        });
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.PracticeStep) or nameof(AppModel.PracticeOpening) or nameof(AppModel.History)) DrawResults(force: true);
        if (e.PropertyName == nameof(AppModel.Toolchains))
        {
            tabRow.Refresh();
            DrawRuntime();
        }
    }

    private Control Row(bool showsLayout)
    {
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(new PanelTabs(model, model, app.Toolchains, Layout, root) { VerticalAlignment = VerticalAlignment.Stretch });
        if (showsLayout)
        {
            var control = new PanelLayoutControl(Layout) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(control, 4);
            row.Children.Add(control);
        }
        if (model.Build is not null)
        {
            var over = new BuildStartOverButton(model) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(over, 5);
            row.Children.Add(over);
        }
        if (model.Codebase is { } codebase)
        {
            if (codebase.Format.WithAI && !showAssistant)
            {
                var tile = new MiniAssistantTile(model, codebase, () => setShowAssistant?.Invoke(true)) { VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(tile, 3);
                row.Children.Add(tile);
            }
            return new Border { Padding = new Thickness(12, 0, 8, 0), Child = row };
        }
        var run = new RunButton(model.IsRunningCode, RunHelp, model.Run) { VerticalAlignment = VerticalAlignment.Center };
        run.Button.IsEnabled = !(model.IsRunningCode || model.IsFinished);
        Grid.SetColumn(run, 6);
        row.Children.Add(run);
        return new Border { Padding = new Thickness(12, 0, 8, 0), Child = row };
    }

    private string RunHelp => model.Build?.Format switch
    {
        BuildFormat.Implementation => "Run this stage and the ones before it (Ctrl+Enter)",
        BuildFormat.MachineCoding => "Run every stage (Ctrl+Enter)",
        BuildFormat.Classic => "Try your code. It isn't part of the verdict (Ctrl+Enter)",
        _ => "Run every test, hidden ones included (Ctrl+Enter)",
    };

    private void DrawSwitchBar() => switchBar.Content = model.Drafts.Pending is not null ? new LanguageSwitchBar(model) : null;

    private void DrawRuntime()
    {
        if (!RuntimeLine.HasNews(app, model.Language))
        {
            runtime.Content = null;
            return;
        }
        var line = new RuntimeLine(app, model.Language);
        runtime.Content = Ui.Column(0, new Border { Padding = new Thickness(14, 9, 14, 9), Background = Palette.Faded(Palette.Raised, 0.9), Child = line }, Hairline.Make());
    }

    private void DrawResults() => DrawResults(force: false);

    private void DrawResults(bool force)
    {
        var solve = model.IsRunningCode ? null : SolveSlot;
        if (model.Codebase is { } codebase && codebaseOutput is not null)
        {
            codebaseOutput.Solve = solve;
            results.Content = CodebaseOutput.HasNews(model.IsRunningCode, codebase) || solve?.Card is not null ? codebaseOutput : null;
            return;
        }
        var summary = model.IsRunningCode ? null : model.RunSummary;
        var key = (model.LastResult?.Result, model.IsRunningCode, model.Drafts.Language, model.Build?.Notice, summary?.Headline, model.CustomTests?.Version ?? 0);
        if (!force && resultsFor is { } drawn && ReferenceEquals(drawn.Run, key.Result) && drawn.Running == key.IsRunningCode && drawn.Language == key.Language
            && drawn.Notice == key.Notice && drawn.Headline == key.Headline && drawn.CustomTests == key.Item6 && solveDrawn == (solve is not null)) return;
        resultsFor = key;
        solveDrawn = solve is not null;
        var inputs = new ResultsStrip.Inputs
        {
            Summary = summary,
            IsRunning = model.IsRunningCode,
            RanAt = model.LastResult?.At,
            RanIn = model.LastResult?.Result.Language,
            Current = model.Drafts.Language,
            Stages = StageRows,
            Location = model.BuildErrorLocation,
            OpenLocation = model.OpenLocation,
            Notice = model.Build?.Notice,
            IdleLine = model.Build?.Format == BuildFormat.Classic ? "Try your code if you like. It isn't part of the verdict." : null,
            OrderedRows = model.Problem.Sql?.Ordered ?? false,
            Links = new ResultsStrip.LineLinks(model.LinksErrorLine, model.RevealErrorLine),
            CustomTests = model.CustomTests,
            Cases = Cases,
            TestsTitle = model.Build is not null ? "Stage tests" : "Tests",
            ProblemSignature = (model.Build?.RunDossier ?? model.Problem).Signature,
            Solve = solve,
        };
        results.Content = inputs.HasNews ? new ResultsStrip(inputs, app.Defaults, resultsRoom, resultsChoices) : null;
    }

    private SolveSlot? SolveSlot
    {
        get
        {
            var card = app.SolveCard(model);
            var stage = card is null ? StageDone : null;
            if (card is null && stage is null) return null;
            return new SolveSlot(
                card, stage, Motion.Enabled && SolveMoment.Animates(card is not null, model.SolveCelebrated, model.CelebratedRun, model.Runs),
                app.PracticeOpening is not null,
                Drawn: () =>
                {
                    model.CelebratedRun = model.Runs;
                    if (card is not null) model.SolveCelebrated = true;
                },
                GoNext: app.PracticeGoNext,
                Compare: () => app.SolveCardCompare(model),
                Quiet: () => app.SolveCardQuiet(model),
                Read: () =>
                {
                    model.HideSolution();
                    readStage?.Invoke();
                });
        }
    }

    private StageDone? StageDone
    {
        get
        {
            if (model.Build is not { } build || model.Assessment is not null || build.LastChange is not OpenGrind.Session.BuildProgress.Change.Opened opened) return null;
            var index = build.Blueprint.Stages.FindIndex(s => s.Id == opened.Next);
            if (index <= 0) return null;
            return new StageDone(index, build.Blueprint.Stages.Count, $"Stage {index + 1} · {build.Blueprint.Stages[index].Title}", index + 1);
        }
    }

    private List<TestCaseInput> Cases
    {
        get
        {
            if (model.Build is { } build)
                return build.Format.TestsJudge && build.RunDossier is { } dossier ? TestCaseInput.Examples(dossier) : [];
            return TestCaseInput.Examples(model.Problem);
        }
    }

    private bool? SavedNow => model.Build is { Store: not null } ? model.SaveProblem is null : null;

    private List<BuildStageRow>? StageRows
    {
        get
        {
            if (model.Build is not { } build || model.LastResult?.Result is not { } result) return null;
            return build.Format.TestsJudge ? build.StageRows(result) : [];
        }
    }
}
