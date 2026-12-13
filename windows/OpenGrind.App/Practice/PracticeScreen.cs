// Ported in part: the practice room (top row, the problem and the editor in the room's columns, the code and board tabs and layouts, Run, the
// results strip, Finish, the step on through a list, the save problem, a chapter figure, Back's question), Flag in the room and a Codebase room's
// columns, phases and side panel. Missing: Ask Sam in the room, which comes with the AI parts.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using Windows.System;

namespace OpenGrind.App;

/// The practice room: the interview room's layout without anyone in it. The statement and the editor are the room's own views; the hints and
/// the solution are under the problem, and nothing sits on the right, except in a Codebase room: With AI's assistant, an
/// Interview's interviewer, help's teacher. Nothing else on screen talks, listens or writes a report.
public sealed partial class PracticeScreen : UserControl
{
    private readonly PracticeModel model;
    private readonly AppModel app;
    private readonly ContentPresenter topRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter banner = new() { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top };
    private readonly ContentPresenter over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    /// The solution read across the whole window, over the room.
    private readonly ContentPresenter solutionLayer = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid room = new();
    private readonly ContentPresenter toggle = new() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(12, 12, 0, 0) };
    private readonly RoomColumns columns;
    private readonly PracticeEditorArea editorArea;
    /// The editor's panel: in an online assessment the between card takes its place once part 1 is handed in.
    private readonly Border editorPanel;
    /// Submit part 1's question while it is up, so a hand-in by the clock closes it.
    private ContentDialog? handInDialog;
    private bool showStatement;
    /// A With AI Codebase room's right column, the assistant: shown or hidden (a tile in the editor's tab row brings it back).
    private bool showAssistant;
    private CodebaseInterviewLink? watchedHelp;

    private bool HasAssistant => model.Codebase?.Format.WithAI == true;

    /// A Codebase room's call: an Interview's interviewer, or help's teacher while help is on.
    private CodebaseInterviewLink? Call => model.CodebaseHelp ?? model.CodebaseInterview;

    /// The right column is on screen: the assistant when shown, an Interview's interviewer, help's teacher.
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
            // With AI (the Codebase room's designs, 21 Nov): the brief on the left at its own width, the assistant on the right, which hides (a tile
            // in the editor's tab row brings it back) or narrows to a strip. An Interview puts the interviewer above the assistant in the same
            // column. On your own keeps its task on the left; an Interview's interviewer, or help's teacher while help is on, takes the right whole,
            // under a width key of its own that is never a strip.
            var withAI = codebase.Format.WithAI;
            columns = new RoomColumns(app, statementPanel, editorPanel, showStatement,
                statementWidthKey: withAI ? RoomDefaults.CodebaseStatementWidthKey : RoomDefaults.StatementWidthKey,
                statementDefault: withAI ? RoomColumnLayout.CodebaseStatementDefault : RoomColumnLayout.StatementDefault,
                side: isStrip => isStrip ? new CodebaseSideStrip(model, codebase, app, Relayout) : new CodebaseSidePanel(model, codebase, app, Relayout),
                showSide: SideShown, sideName: withAI ? "the assistant" : model.CodebaseHelp is not null ? "the teacher" : "the interviewer",
                sideWidthKey: withAI ? RoomDefaults.AssistantWidthKey : RoomDefaults.CodebasePanelWidthKey, sideCanBeStrip: withAI);
        }
        else
        {
            columns = new RoomColumns(app, statementPanel, editorPanel, showStatement);
        }
        columns.Margin = new Thickness(Metrics.Gutter, 0, Metrics.Gutter, Metrics.Gutter);
        var root = new Grid { Background = Palette.Base };
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(Metrics.ToolbarHeight) });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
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
        room.Children.Add(root);
        room.Children.Add(solutionLayer);
        Content = room;
        IsTabStop = false;
        ShowSolution();
        // Flag, in the problem's header: the question's own problem, and not a Build or Codebase brief.
        var flagging = root.RoomFlagging(app, () => model.FlagSubject, open => model.IsFlagSheetOpen = open);
        statementHost.Content = new StatementPane(model, app, columns.Layout, flagging);
        DrawTopRow();
        DrawToggle();
        Keys(root);
        model.PropertyChanged += Changed;
        app.PropertyChanged += AppChanged;
        if (model.Build is { } build) build.PropertyChanged += BuildChanged;
        if (model.Assessment is { } run)
        {
            run.PropertyChanged += RunChanged;
            ShowRunStage(run);
        }
        WatchHelp();
        if (model.Codebase is { } watching)
        {
            lastNext = watching.Session.Progress.NextAction;
            watching.PropertyChanged += CodebaseChanged;
        }
        if (model.Codebase is { } asking) asking.PropertyChanged += AssistantAsked;
        Unloaded += (_, _) =>
        {
            if (model.Codebase is { } watched) watched.PropertyChanged -= CodebaseChanged;
            model.PropertyChanged -= Changed;
            if (model.Codebase is { } asked) asked.PropertyChanged -= AssistantAsked;
            if (model.Assessment is { } r) r.PropertyChanged -= RunChanged;
            app.PropertyChanged -= AppChanged;
            if (model.Build is { } b) b.PropertyChanged -= BuildChanged;
            if (watchedHelp is not null) watchedHelp.PropertyChanged -= HelpChanged;
            watchedHelp = null;
        };
    }

    /// A solution is open, across the whole window: the room waits under it as it was, out of sight and out of reach, its keys off.
    private void ShowSolution()
    {
        var reads = model.Codebase is null && (model.Build?.SolutionOpen ?? model.SolutionOpen);
        if (reads == (solutionLayer.Content is not null)) return;
        var root = (FrameworkElement)room.Children[0];
        root.Visibility = reads ? Visibility.Collapsed : Visibility.Visible;
        if (reads)
        {
            var window = new PracticeSolutionWindow(model, app) { Opacity = 0 };
            solutionLayer.Content = window;
            Motion.Ease(window, TimeSpan.FromMilliseconds(150));
            window.Opacity = 1;
        }
        else
        {
            solutionLayer.Content = null;
        }
    }

    /// The column takes its width again (the strip's Ask, the header's narrowing): `ShowSide` lays the columns out once more.
    private void Relayout() => columns.ShowSide = SideShown;

    /// The room asked for the assistant's field (Ctrl+K, or Ask the assistant under the selected lines): the column shows, at a width with the
    /// field in it rather than the strip. The panel then puts the cursor there.
    private void AssistantAsked(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(CodebaseRoom.WantsPromptFocus) || model.Codebase is not { WantsPromptFocus: true } || !HasAssistant) return;
        if (!showAssistant) SetShowAssistant(true);
        var width = double.TryParse(app.Defaults.Get(RoomDefaults.AssistantWidthKey), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var stored)
            ? stored : RoomColumnLayout.InterviewerDefault;
        if (width >= RoomColumnLayout.InterviewerFullMin) return;
        var open = double.TryParse(app.Defaults.Get(RoomDefaults.OpenWidthKey(RoomDefaults.AssistantWidthKey)), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var before)
            ? before : RoomColumnLayout.InterviewerDefault;
        app.Defaults.Set(RoomDefaults.AssistantWidthKey, Math.Max(open, RoomColumnLayout.InterviewerFullMin).ToString(System.Globalization.CultureInfo.InvariantCulture));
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

    /// The teacher closed the help session itself ("it's yours again"): help leaves as Turn off help would.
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

    /// A panel of the room: the panel's surface with its hairline rim and radius.
    private static Border Panel(UIElement content)
    {
        var panel = PanelLook.Panel(content);
        // The web views inside are clipped to the panel's corners.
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
                DrawTopRow();
                break;
            case nameof(PracticeModel.SaveProblem):
                banner.Content = model.SaveProblem is { } problem ? Banner(problem) : null;
                break;
            case nameof(PracticeModel.CodebaseHelp):
                // Help's teacher joined or left: the column takes it, and the width key it keeps its own.
                WatchHelp();
                columns.ShowSide = SideShown;
                DrawTopRow();
                break;
            case nameof(PracticeModel.Runs):
                // A question of a list that passed every test steps on from here (`AppModel.PracticePassed`). A Codebase run of the round judges no
                // hidden test, so passing it isn't solving: Finish stays the person's.
                if (model.LastRunSolves) _ = app.PracticePassed(model);
                break;
            case nameof(PracticeModel.Solved):
                DrawTopRow();
                break;
            case nameof(PracticeModel.SolutionOpen):
                ShowSolution();
                break;
            case nameof(PracticeModel.Drafts):
                // The language the next Practice opens in, now that the menu is in the room.
                if (model.Language != CodeLanguage.Sql && app.Settings.Interview.Language != model.Language)
                    app.UpdateSettings(s => s.Interview.Language = model.Language);
                break;
        }
    }

    /// The one filled button follows the next thing to do (`CodebaseProgress.NextAction`): Finish is filled only once every step is done.
    private CodebaseNextAction? lastNext;

    private void CodebaseChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (model.Codebase is not { } room || room.Session.Progress.NextAction == lastNext) return;
        lastNext = room.Session.Progress.NextAction;
        DrawTopRow();
    }

    /// An online assessment: its stage redraws the top row, the between card takes the editor's place, and Submit part 1 asks once.
    private void RunChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (model.Assessment is not { } run) return;
        switch (e.PropertyName)
        {
            case nameof(AssessmentRun.Stage):
            case nameof(AssessmentRun.IsHandingIn):
                // The clock handed part 1 in while the question was up: it goes, with nothing left to answer.
                if (run.IsHandingIn || run.Stage != AssessmentRun.StageType.Part1) handInDialog?.Hide();
                ShowRunStage(run);
                break;
            case nameof(AssessmentRun.IsConfirmingHandIn):
                if (run.IsConfirmingHandIn && handInDialog is null && XamlRoot is { } root) _ = AssessmentRunControls.AskToHandIn(run, root, d => handInDialog = d);
                if (!run.IsConfirmingHandIn) handInDialog?.Hide();
                break;
        }
    }

    private void ShowRunStage(AssessmentRun run)
    {
        DrawTopRow();
        if (run.Stage == AssessmentRun.StageType.Between) editorPanel.Child = new AssessmentBetweenCard(app.StartAssessmentPart2, run.Part2);
    }

    private void BuildChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(BuildRoom.SolutionOpen)) ShowSolution();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.PracticeOpening) or nameof(AppModel.RoomLeave) or nameof(AppModel.PracticeStep)) DrawTopRow();
        if (e.PropertyName == nameof(AppModel.RoomLeave) && app.RoomLeave is { } words) _ = AskToLeave(words);
        // The editor's page follows its own settings.
        if (e.PropertyName == nameof(AppModel.Settings)) model.Editor.Apply(app.Settings.Editor, Palette.IsDark);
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

    /// The top row beside the caption buttons: Back, and Finish at the right, where nothing else is. A Codebase room's phases are in
    /// the middle with Run; a With AI room's assistant has its toggle at the right.
    private void DrawTopRow()
    {
        FrameworkElement trailing = model.Assessment is { } run ? new AssessmentRunControls(run, model, app) : FinishButton();
        var theme = new ThemeSwitchButton(app);
        TopRow.Register(theme);
        trailing = Ui.Row(8, theme, trailing);
        if (HasAssistant)
        {
            var toggle = new IconButton("sidebar.right", showAssistant ? "Hide the assistant" : "Show the assistant", () => SetShowAssistant(!showAssistant),
                help: showAssistant ? "Hide the assistant and give the editor the width (Ctrl+Alt+I)" : "Show the assistant (Ctrl+Alt+I)", isOn: showAssistant);
            TopRow.Register(toggle);
            trailing = Ui.Row(8, trailing, toggle);
        }
        topRow.Content = new RoomTopRow(new RoomBackLink(app), model.Codebase is { } room ? new CodebasePhaseSteps(model, room) : null, trailing);
    }

    /// Practice's Finish: saves the attempt to History and leaves. Once a passing run of a list's question has saved it, it says so.
    private FrameworkElement FinishButton()
    {
        var saved = model.IsFinished && model.SavedSessionID is not null;
        // One filled button, the next thing to do: in a Codebase room Finish is filled only once every step is open and done.
        // While the solve card shows, its own next step is the filled one, and Finish steps back.
        var filled = !saved && (model.Codebase?.Session.Progress.NextAction.FillsFinish ?? true) && app.SolveCard(model) is null;
        var glyph = Ui.Image(saved ? "checkmark" : "flag.checkered", 11.5, filled ? Palette.OnAccent : Palette.Label);
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var kind = filled ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
        var interview = model.CodebaseInterview is not null;
        var label = Ui.Row(7, glyph, OpenGrindButton.Words(saved ? "Saved to History" : interview ? "Finish interview" : "Finish practice", kind, OpenGrindButton.Size.Medium));
        if (!saved) label.Children.Add(new KeyHint(KeyHint.Windows("⌘."), filled ? KeyHint.StyleKind.OnAccent : KeyHint.StyleKind.Cap));
        var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Medium) { IsEnabled = !(model.IsFinished || model.IsFlagSheetOpen) };
        button.Click += async (_, _) => await app.FinishPractice();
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

    private static FrameworkElement Banner(string text)
    {
        var glyph = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Warning);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return new Border
        {
            Padding = new Thickness(14, 10, 14, 10), CornerRadius = new CornerRadius(10), Background = Palette.Menu, BorderBrush = Palette.Faded(Palette.Warning, 0.4),
            BorderThickness = new Thickness(1), Child = row, Margin = new Thickness(0, 6, 0, 0),
        };
    }

    /// Ctrl+Enter runs, Ctrl+1 and Ctrl+2 show the code and the board, Ctrl+. finishes, Ctrl+→ goes on to the next question once finished, Ctrl+Shift+S shows or hides the problem, Ctrl+J folds or
    /// opens the results; in a project,
    /// Ctrl+Shift+F searches the files, Ctrl+P goes to a file, F12 and Shift+F12 go to a definition and find usages, and Ctrl+- and
    /// Ctrl+Shift+- go back and forward.
    /// The same keys pressed while the editor's page has the keyboard: the page passes them on (`EditorController.RoomKey`).
    private readonly Dictionary<(VirtualKey, VirtualKeyModifiers), Action> pageKeys = [];

    private void Keys(UIElement root)
    {
        void Add(VirtualKey key, VirtualKeyModifiers modifiers, Action action)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = modifiers };
            accelerator.Invoked += (_, e) => { action(); e.Handled = true; };
            root.KeyboardAccelerators.Add(accelerator);
            pageKeys[(key, modifiers)] = action;
        }
        Add(VirtualKey.Enter, VirtualKeyModifiers.Control, () => { if (!model.IsFlagSheetOpen) model.Run(); });
        Add(VirtualKey.Number1, VirtualKeyModifiers.Control, () => model.ShowPane(PanelPane.Code));
        Add(VirtualKey.Number2, VirtualKeyModifiers.Control, () => model.ShowPane(PanelPane.Board));
        // In an online assessment it rests while a part is handed in or a run is going, as the Mac's menu item does.
        Add((VirtualKey)190, VirtualKeyModifiers.Control, () =>
        {
            if (model.Assessment is { } run && (run.IsHandingIn || model.IsRunningCode)) return;
            _ = app.FinishPractice();
        });
        Add(VirtualKey.S, VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift, ToggleStatement);
        Add(VirtualKey.I, VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu, () => { if (HasAssistant) SetShowAssistant(!showAssistant); });
        // The Mac's Go → Next question (⌘→), once the attempt is saved: the editor is read-only then. Until then the key is left to whatever has
        // the keyboard (a field's next word).
        var next = new KeyboardAccelerator { Key = VirtualKey.Right, Modifiers = VirtualKeyModifiers.Control };
        next.Invoked += (_, e) =>
        {
            if (!model.IsFinished || model.IsFlagSheetOpen || app.PracticeStep?.Next is null || app.PracticeOpening is not null) return;
            app.PracticeGoNext();
            e.Handled = true;
        };
        root.KeyboardAccelerators.Add(next);
        // The results panel under the code: folded to its one line, or open (the Mac's Interview menu, ⌘J).
        Add(VirtualKey.J, VirtualKeyModifiers.Control, () => ResultsPanel.ToggleCollapsed(app.Defaults));
        // A Codebase room's call (an Interview's interviewer, help's teacher while help is on): Ctrl+M mutes, Ctrl+Shift+C switches the captions,
        // Ctrl+T folds the transcript, or opens the call from its bar (the Mac's Interview menu). With no call the keys go on to the editor.
        void AddCall(VirtualKey key, VirtualKeyModifiers modifiers, Action<CodebaseInterviewLink> action)
        {
            var accelerator = new KeyboardAccelerator { Key = key, Modifiers = modifiers };
            accelerator.Invoked += (_, e) =>
            {
                if (Call is not { } call) return;
                action(call);
                e.Handled = true;
            };
            root.KeyboardAccelerators.Add(accelerator);
            pageKeys[(key, modifiers)] = () => { if (Call is { } call) action(call); };
        }
        AddCall(VirtualKey.M, VirtualKeyModifiers.Control, call => { if (!model.IsFinished) call.ToggleMute(); });
        AddCall(VirtualKey.C, VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift, call => { if (!call.ReadsReplies) call.ShowCaptions = !call.ShowCaptions; });
        AddCall(VirtualKey.T, VirtualKeyModifiers.Control, call =>
        {
            call.TranscriptKey();
            CodebaseInterviewerPane.Remember(app, call);
        });
        // A project room's Search view and Go to file (the Mac's Interview menu). Ctrl+F stays the editor's find.
        if (model.ProjectFiles is not null)
        {
            Add(VirtualKey.F, VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift, () => { if (!model.IsFlagSheetOpen) model.ShowProjectSearch(); });
            Add(VirtualKey.P, VirtualKeyModifiers.Control, model.ShowQuickOpen);
            // Moving by names (the Mac's Interview menu). The editor's page takes the same keys while it has the keyboard; these act at its
            // cursor from anywhere else in the room. 189 is the minus key.
            Add(VirtualKey.F12, VirtualKeyModifiers.None, () => { if (!model.IsFlagSheetOpen) model.Editor.GoToDefinition(); });
            Add(VirtualKey.F12, VirtualKeyModifiers.Shift, () => { if (!model.IsFlagSheetOpen) model.Editor.FindUsages(); });
            Add((VirtualKey)189, VirtualKeyModifiers.Control, model.GoBack);
            Add((VirtualKey)189, VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift, model.GoForward);
        }
        // A Codebase room's selected lines: cited in the open answer, or asked about (the Mac's Interview menu).
        if (model.Codebase is not null)
        {
            Add(VirtualKey.L, VirtualKeyModifiers.Control, model.CiteSelection);
            Add(VirtualKey.K, VirtualKeyModifiers.Control, model.AskAboutSelection);
        }
        // The theme, from the editor's page; the window's own key (`OpenGrindCommands`) takes it everywhere else.
        pageKeys[(VirtualKey.L, VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu)] = app.SwitchTheme;
        root.KeyboardAcceleratorPlacementMode = KeyboardAcceleratorPlacementMode.Hidden;
        model.Editor.RoomKey += PageKey;
        Unloaded += (_, _) => model.Editor.RoomKey -= PageKey;
    }

    private void PageKey(VirtualKey key, VirtualKeyModifiers modifiers)
    {
        if (pageKeys.TryGetValue((key, modifiers), out var action)) action();
    }
}

/// The editor panel: the room's code and board tabs and layouts, Run in the tab row (nothing floats over the code), and, once there is a run to
/// report, the room's results strip under the code.
public sealed partial class PracticeEditorArea : UserControl
{
    private readonly PracticeModel model;
    private readonly AppModel app;
    private readonly EditorTabRow tabRow;
    private readonly ContentPresenter switchBar = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter runtime = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter results = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    /// The row above the code that says a step just opened (a Codebase room only).
    private readonly ContentPresenter notice = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    /// The kickoff card, in the editor's place while the room's plan is up (a Codebase room only).
    private readonly ContentPresenter kickoff = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly Grid codeHost = new();
    /// The line under the code: "Saved" where the room keeps a draft, the cursor's line and column and the Autocomplete switch.
    private readonly EditorStatus status;
    /// The results panel's tab and case, kept while the strip is made again.
    private readonly ResultsStrip.Choices resultsChoices = new();
    /// What the results share their height with: the code's pane when they are in it, else the rows under the tab rows. A project's
    /// file tabs are over the code inside that area, so they come off it too.
    private readonly ResultsRoom resultsRoom;
    private readonly EditorPanelBody body;
    private readonly Grid root = new();
    private double width;
    private PanelLayout? lastLayout;
    /// Where the results strip is: inside the code's pane, or across the panel's foot.
    private bool resultsInPane;
    private readonly Action<bool>? setShowAssistant;
    /// The Codebase output, made once: an element has one parent, so it can't be put in a new column each time the strip is drawn.
    private readonly CodebaseOutput? codebaseOutput;
    /// What the results strip was last drawn for: a cursor move doesn't make it again, and an example opened stays open.
    private (RunResult? Run, bool Running, CodeLanguage Language, string? Notice, string? Headline, int CustomTests)? resultsFor;
    private bool showAssistant;

    /// With AI's assistant is shown in its column; hidden, its tile is in the tab row.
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
            // A kept Codebase practice draws its output while this is still being built, before the grid has its rows.
            () => resultsInPane ? codeHost.ActualHeight
                : root.RowDefinitions.Count > 5 ? root.RowDefinitions[4].ActualHeight + root.RowDefinitions[5].ActualHeight : 0,
            () => ResultsPanelLayout.Kept(boardAbove: !resultsInPane && Layout == PanelLayout.Stacked)
                + (model.Build is not null || model.Codebase is not null ? ResultsPanelLayout.FileTabsRow : 0),
            [root, codeHost]);
        if (model.Codebase is { } outputRoom) codebaseOutput = new CodebaseOutput(model, outputRoom, app.Defaults, resultsRoom);
        tabRow = new EditorTabRow(Row);
        var grid = root;
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        // The code's row keeps a few lines however tall the results are dragged (`ResultsPanelLayout`).
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star), MinHeight = 120 });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(tabRow);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        Grid.SetRow(switchBar, 2);
        grid.Children.Add(switchBar);
        // A step just opened (Submit or a Run): a row above the code, never over it.
        if (model.Codebase is { } noticeRoom) notice.Content = new CodebaseStepNotice(model, noticeRoom);
        var above = Ui.Column(0, runtime, notice);
        Grid.SetRow(above, 3);
        grid.Children.Add(above);
        FrameworkElement code = model.Codebase is { } codebase ? new BuildCodePane(model, null, app, codebase)
            : model.Build is { } build ? new BuildCodePane(model, build, app) : new EditorWebView(model.Editor);
        codeHost.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        codeHost.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        codeHost.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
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
        IsTabStop = false;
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
        model.PropertyChanged += Changed;
        model.Panel.PropertyChanged += PanelChanged;
        app.PropertyChanged += AppChanged;
        EditorPanelCommands.Changed += Lay;
        if (model.Build is { } room) room.PropertyChanged += BuildChanged;
        if (model.CustomTests is { } bench) bench.PropertyChanged += CustomTestsChanged;
        if (model.Codebase is { } watched) watched.PropertyChanged += CodebaseChanged;
        var ui = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();
        void Heard(CodeLanguage language, OpenGrind.Runner.RuntimeState _) { if (language == model.Language) ui?.TryEnqueue(DrawRuntime); }
        OpenGrind.Runner.RuntimeStore.Shared.Changed += Heard;
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.Panel.PropertyChanged -= PanelChanged;
            app.PropertyChanged -= AppChanged;
            EditorPanelCommands.Changed -= Lay;
            if (model.Build is { } b) b.PropertyChanged -= BuildChanged;
            if (model.CustomTests is { } t) t.PropertyChanged -= CustomTestsChanged;
            if (model.Codebase is { } c) c.PropertyChanged -= CodebaseChanged;
            OpenGrind.Runner.RuntimeStore.Shared.Changed -= Heard;
        };
    }

    /// The layout as drawn (side by side already fallen back to stacked when narrow).
    private PanelLayout Layout => PanelArrangement.Effective(EditorPanelCommands.LayoutSetting, width);
    private bool CodeShown => Layout != PanelLayout.Tabs || model.Panel.Shown == PanelPane.Code;
    /// The results strip sits under the code: across the panel's foot when the code is there (tabs, or stacked under the board), else inside the
    /// code's pane.
    private bool StripInPane => Layout == PanelLayout.SideBySide || (Layout == PanelLayout.Stacked && !EditorPanelCommands.BoardFirst(PanelLayout.Stacked));

    /// The body told the layout, the strip put in the code's pane or across the foot, the tab row drawn again when the layout changed.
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

    /// A custom test added, removed, opened, closed or run: never a keystroke in its field, which would lose the field being typed in.
    private void CustomTestsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CustomTestBench.Version)) DrawResults();
    }

    private void CodebaseChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CodebaseRoom.Session) or nameof(CodebaseRoom.SubmitProblem)) DrawResults();
        if (e.PropertyName == nameof(CodebaseRoom.ShowsKickoff)) DrawKickoff();
    }

    /// The kickoff card takes the editor's place; the editor stays loaded under it, as under the tests view.
    private void DrawKickoff()
    {
        var shows = model.Codebase is { ShowsKickoff: true };
        body.Visibility = shows ? Visibility.Collapsed : Visibility.Visible;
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
        // The solve card's Next and its way back follow the step on through a list, and History's earlier solves.
        if (e.PropertyName is nameof(AppModel.PracticeStep) or nameof(AppModel.PracticeOpening) or nameof(AppModel.History)) DrawResults(force: true);
        if (e.PropertyName == nameof(AppModel.Toolchains))
        {
            tabRow.Refresh();
            DrawRuntime();
        }
    }

    private FrameworkElement Row(bool showsLayout, bool showsKey)
    {
        // The gaps are margins on what is there: column spacing would also be kept between the columns that hold nothing.
        var row = new Grid { Padding = new Thickness(12, 0, 8, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(new PanelTabs(model, model, app.Toolchains, Layout, root) { VerticalAlignment = VerticalAlignment.Stretch });
        if (showsLayout)
        {
            var control = new PanelLayoutControl(Layout) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            Grid.SetColumn(control, 4);
            row.Children.Add(control);
        }
        if (model.Build is not null)
        {
            var over = new BuildStartOverButton(model) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            Grid.SetColumn(over, 5);
            row.Children.Add(over);
        }
        // With AI's assistant hidden: its tile, where the Interview room keeps its interviewer's (nothing floats over the code).
        if (model.Codebase is { } codebase)
        {
            if (codebase.Format.WithAI && !showAssistant)
            {
                var tile = new MiniAssistantTile(model, codebase, () => setShowAssistant?.Invoke(true)) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
                Grid.SetColumn(tile, 3);
                row.Children.Add(tile);
            }
            // A Codebase room's Run is in the top row, beside its phases.
            return row;
        }
        var run = new RunButton(model.IsRunningCode, RunHelp, model.Run, showsKey: showsKey) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        run.Button.IsEnabled = !(model.IsRunningCode || model.IsFinished);
        Grid.SetColumn(run, 6);
        row.Children.Add(run);
        return row;
    }

    private string RunHelp => model.Build?.Format switch
    {
        BuildFormat.Implementation => "Run this stage and the ones before it (Ctrl+Enter)",
        BuildFormat.MachineCoding => "Run every stage (Ctrl+Enter)",
        BuildFormat.Classic => "Try your code. It isn't part of the verdict (Ctrl+Enter)",
        _ => "Run every test, hidden ones included (Ctrl+Enter)",
    };

    private void DrawSwitchBar() => switchBar.Content = model.Drafts.Pending is not null ? new LanguageSwitchBar(model) : null;

    /// The language's runtime when it isn't here yet: its size before the first run, the download while it comes, the reason when it couldn't
    ///. Under the tab row, where a switch's question also goes.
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
            PassedAfter = PassedAfter,
        };
        results.Content = inputs.HasNews ? new ResultsStrip(inputs, app.Defaults, resultsRoom, resultsChoices) : null;
    }

    /// What the all-passed card adds: an assessment's next step, or that the hidden tests weren't there to run.
    private string? PassedAfter =>
        model.TestsMissing ? "The hidden tests aren't downloaded yet, so this run checked the examples only."
        : model.Assessment is not null ? "Submit part 1 when you're ready." : null;

    /// Whether the results strip was last drawn with the Accepted moment.
    private bool solveDrawn;

    /// The Accepted moment, while the last run solved the question, or a Build stage's small one while a passing run opened the next.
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

    /// A Build stage passed and the next one opened (implementation): "Stage 1 of 3 done".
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

    /// The screen's way to put the problem back on screen, for a Build stage's Read.
    private readonly Action? readStage;

    /// The Tests tab's examples: a Build room's for the stages Run checks, else the question's.
    private List<TestCaseInput> Cases
    {
        get
        {
            if (model.Build is { } build)
                return build.Format.TestsJudge && build.RunDossier is { } dossier ? TestCaseInput.Examples(dossier) : [];
            return TestCaseInput.Examples(model.Problem);
        }
    }

    /// "Saved" under the code where the room keeps a draft as it is typed (a Build room's, a few seconds after each change), while its saves
    /// work.
    private bool? SavedNow => model.Build is { Store: not null } ? model.SaveProblem is null : null;

    /// A coding format's results by stage. Classic's are for information, so no test is ticked off at all.
    private List<BuildStageRow>? StageRows
    {
        get
        {
            if (model.Build is not { } build || model.LastResult?.Result is not { } result) return null;
            return build.Format.TestsJudge ? build.StageRows(result) : [];
        }
    }
}
