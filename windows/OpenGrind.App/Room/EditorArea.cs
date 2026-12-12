using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;
using Windows.ApplicationModel.DataTransfer;
using Windows.System;

namespace OpenGrind.App;

/// The editor panel, where the candidate spends most of the interview: a tab row with the code's tab (the language picker), the board's, the
/// cursor and the layout control; the code and the whiteboard as tabs, stacked or side by side (EditorPanel.cs); the floating dock over the whole
/// panel, and, once there is a run to report or the debug drawer is asked for, the results panel under the code.
public sealed partial class EditorArea : UserControl
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private readonly Action<bool> setShowInterviewer;
    private readonly EditorTabRow tabRow;
    private readonly ContentPresenter switchBar = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter fileTabs = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter backToCode = new() { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom };
    private readonly ContentPresenter results = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly EditorWebView codePane;
    private readonly Grid codeHost = new();
    /// The line under the code: the cursor's line and column and the Autocomplete switch.
    private readonly EditorStatus status;
    /// The results panel's tab and case, kept while the strip is made again.
    private readonly ResultsStrip.Choices resultsChoices = new();
    /// What the results share their height with: the code's pane when they are in it, else the rows under the tab rows.
    private readonly ResultsRoom resultsRoom;
    private readonly EditorPanelBody body;
    private readonly Grid root = new();
    private readonly ControlDock dock;
    private double width;
    private double stripHeight = 46;
    private bool showInterviewer;
    private (RunResult? Run, bool Running, CodeLanguage Language, bool Drawer)? resultsFor;
    private CancellationTokenSource? backToCodeTimer;

    public EditorArea(InterviewModel model, AppModel app, bool showInterviewer, Action<bool> setShowInterviewer)
    {
        this.model = model;
        this.app = app;
        this.showInterviewer = showInterviewer;
        this.setShowInterviewer = setShowInterviewer;
        tabRow = new EditorTabRow(Row);
        resultsRoom = new ResultsRoom(
            () => resultsInPane ? codeHost.ActualHeight : root.RowDefinitions[4].ActualHeight + root.RowDefinitions[5].ActualHeight + root.RowDefinitions[6].ActualHeight,
            () => ResultsPanelLayout.Kept(boardAbove: !resultsInPane && Layout == PanelLayout.Stacked),
            [root, codeHost]);
        var grid = root;
        // The code's row keeps a few lines however tall the results are dragged (`ResultsPanelLayout`).
        for (var i = 0; i < 7; i++) grid.RowDefinitions.Add(i == 4 ? new RowDefinition { Height = new GridLength(1, GridUnitType.Star), MinHeight = 120 } : new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(tabRow);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        Grid.SetRow(switchBar, 2);
        grid.Children.Add(switchBar);
        Grid.SetRow(fileTabs, 3);
        grid.Children.Add(fileTabs);
        var bodyRow = new Grid();
        codePane = new EditorWebView(model.Editor);
        codeHost.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        codeHost.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        codeHost.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        codeHost.Children.Add(codePane);
        status = new EditorStatus(app, model.Cursor);
        Grid.SetRow(status, 1);
        codeHost.Children.Add(status);
        body = new EditorPanelBody(model.Panel, model.Board, codeHost);
        bodyRow.Children.Add(body);
        backToCode.Margin = new Thickness(0, 0, 0, PanelArrangement.DockInset + 14);
        bodyRow.Children.Add(backToCode);
        dock = new ControlDock(model) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom };
        bodyRow.Children.Add(dock);
        Grid.SetRow(bodyRow, 4);
        grid.Children.Add(bodyRow);
        Grid.SetRow(results, 6);
        grid.Children.Add(results);
        Content = grid;
        IsTabStop = false;
        DrawSwitchBar();
        DrawFileTabs();
        DrawResults();
        DrawBackToCode();
        Lay();
        grid.PanelTabKeys(model, () => model.IsRoomCovered);
        results.SizeChanged += (_, e) =>
        {
            if (!resultsHasNews || Math.Abs(stripHeight - e.NewSize.Height) < 0.5) return;
            stripHeight = e.NewSize.Height;
            Lay();
        };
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
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.Panel.PropertyChanged -= PanelChanged;
            app.PropertyChanged -= AppChanged;
            EditorPanelCommands.Changed -= Lay;
            backToCodeTimer?.Cancel();
        };
    }

    /// The layout in force, before side by side falls back for a narrow panel.
    private PanelLayout LayoutInForce =>
        PanelArrangement.InForce(EditorPanelCommands.ChosenLayout, model.SolutionShown is not null && !model.Panel.BoardOnly, width);
    /// The layout as drawn (side by side already fallen back to stacked when narrow).
    private PanelLayout Layout => PanelArrangement.Effective(LayoutInForce, width);
    private bool CodeShown => Layout != PanelLayout.Tabs || model.Panel.Shown == PanelPane.Code;
    /// The results strip sits under the code: across the panel's foot when the code is there (tabs, or stacked under the board), else inside the
    /// code's pane.
    private bool StripInPane => Layout == PanelLayout.SideBySide || (Layout == PanelLayout.Stacked && !EditorPanelCommands.BoardFirst(PanelLayout.Stacked));
    private bool HasNews => resultsHasNews;
    private bool resultsHasNews;
    private PanelLayout? lastLayout;
    /// Where the results strip is: inside the code's pane, or across the panel's foot.
    private bool resultsInPane;

    /// The panel as the layout and the results ask for it: the body told the layout and the dock's room, the strip put in the code's pane or across
    /// the foot, the dock lifted over a strip that is in the code's half, the tab row drawn again when the layout changed.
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
            Grid.SetRow(results, 6);
            root.Children.Add(results);
        }
        // Side by side, the strip is the foot of the code's half; the dock floats above it.
        var lift = layout == PanelLayout.SideBySide && resultsHasNews ? stripHeight : 0;
        dock.Margin = new Thickness(0, 0, 0, 16 + lift);
        body.Update(layout, PanelArrangement.DockInset + lift);
        if (lastLayout != layout)
        {
            lastLayout = layout;
            tabRow.Refresh();
            DrawFileTabs();
            DrawBackToCode();
        }
    }

    /// The interviewer's panel is shown; collapsed, the mini interviewer sits in the tab row.
    public bool ShowInterviewer
    {
        get => showInterviewer;
        set
        {
            if (showInterviewer == value) return;
            showInterviewer = value;
            tabRow.Refresh();
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(InterviewModel.Cursor):
                status.Update(model.Cursor);
                break;
            case nameof(InterviewModel.IsRunningCode):
            case nameof(InterviewModel.IsSwitchingLanguage):
            case nameof(InterviewModel.State):
                tabRow.Refresh();
                DrawResults();
                break;
            case nameof(InterviewModel.SolutionShown):
                // The code step may lay the panel out side by side, and its end takes that back.
                Lay();
                tabRow.Refresh();
                DrawResults();
                break;
            case nameof(InterviewModel.Drafts):
                tabRow.Refresh();
                DrawSwitchBar();
                DrawResults();
                break;
            case nameof(InterviewModel.Snapshot):
                DrawResults();
                break;
            case nameof(InterviewModel.ShowDebugDrawer):
                // Ctrl+Shift+D opens the drawer in the results panel, unfolding it.
                if (model.ShowDebugDrawer && ResultsPanel.Collapsed(app.Defaults)) ResultsPanel.SetCollapsed(app.Defaults, false);
                DrawResults();
                break;
            case nameof(InterviewModel.BuildFiles):
                DrawFileTabs();
                break;
        }
    }

    private void PanelChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(EditorPanelState.Shown):
                tabRow.Refresh();
                DrawFileTabs();
                DrawBackToCode();
                break;
            case nameof(EditorPanelState.BoardNews):
                tabRow.Refresh();
                break;
            case nameof(EditorPanelState.BackToCode):
                DrawBackToCode();
                break;
        }
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.Toolchains)) tabRow.Refresh();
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
        row.Children.Add(new PanelTabs(model, model, app.Toolchains, Layout, root) { VerticalAlignment = VerticalAlignment.Stretch });
        if (!showInterviewer)
        {
            var tile = new MiniInterviewerTile(model, () => setShowInterviewer(true)) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            Grid.SetColumn(tile, 3);
            row.Children.Add(tile);
        }
        if (showsLayout)
        {
            var control = new PanelLayoutControl(Layout, LayoutInForce) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            Grid.SetColumn(control, 4);
            row.Children.Add(control);
        }
        if (!model.IsDesign)
        {
            var help = model.SolutionShown is null ? "Run the tests (Ctrl+Enter)" : "Run comes on when it's your turn";
            var run = new RunButton(model.IsRunningCode, help, model.RunCode, showsKey: showsKey) { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            run.Button.IsEnabled = model.CanRunCode;
            Grid.SetColumn(run, 5);
            row.Children.Add(run);
        }
        return row;
    }

    private void DrawSwitchBar() => switchBar.Content = model.Drafts.Pending is not null ? new LanguageSwitchBar(model) : null;

    private void DrawFileTabs()
    {
        var shows = model.BuildFiles is not null && CodeShown;
        if (shows == fileTabs.Content is not null) return;
        fileTabs.Content = shows ? Ui.Column(0, new BuildRoundFileTabs(model), Hairline.Make()) : null;
    }

    /// Redrawn only when something it shows changed: a snapshot arrives many times a minute.
    private void DrawResults()
    {
        var key = (model.Snapshot.LatestRun, model.IsRunningCode, model.Drafts.Language, model.ShowDebugDrawer);
        if (resultsFor is { } drawn && ReferenceEquals(drawn.Run, key.LatestRun) && drawn.Running == key.IsRunningCode && drawn.Language == key.Language
            && drawn.Drawer == key.ShowDebugDrawer) return;
        resultsFor = key;
        var inputs = new ResultsStrip.Inputs
        {
            Summary = model.RunSummary,
            IsRunning = model.IsRunningCode,
            RanAt = LastRunAt,
            RanIn = model.Snapshot.LatestRun?.Language,
            Current = model.Drafts.Language,
            OrderedRows = model.Setup.Problem.Sql?.Ordered ?? false,
            Links = new ResultsStrip.LineLinks(model.LinksErrorLine, model.RevealErrorLine),
            DebugDrawer = model.ShowDebugDrawer ? new DebugDrawer(model) : null,
            Cases = ShowsCases ? TestCaseInput.Examples(model.Setup.Problem) : [],
            ProblemSignature = model.Setup.Problem.Signature,
            HidesHidden = !model.IsLearn && !model.IsHelp,
            Interviewer = model.Setup.InterviewerName,
            PassedAfter = $"{model.Setup.InterviewerName} has seen this run.",
        };
        results.Content = inputs.HasNews ? new ResultsStrip(inputs, app.Defaults, resultsRoom, resultsChoices) : null;
        resultsHasNews = inputs.HasNews;
        Lay();
    }

    /// The Tests tab lists the examples in an interview on a question with a judge; a lesson, a design round and a Build round keep the panel
    /// for runs.
    private bool ShowsCases => !model.IsDesign && !model.IsLearn && model.BuildFiles is null;

    /// When the last run happened, in interview time: the transcript's last test-run event.
    private double? LastRunAt
    {
        get
        {
            if (model.Snapshot.LatestRun is null) return null;
            return model.Snapshot.Transcript.LastOrDefault(t => t.Speaker == Speaker.Event && t.Text.StartsWith("[ran the tests", StringComparison.Ordinal))?.Start;
        }
    }

    /// "Back to code", while the board was shown for the interviewer's drawing; gone after `BoardSwitchPolicy.BackToCodeFor`.
    private void DrawBackToCode()
    {
        var shows = Layout == PanelLayout.Tabs && model.Panel.Shown == PanelPane.Board && model.Panel.BackToCode;
        if (shows == backToCode.Content is not null) return;
        backToCodeTimer?.Cancel();
        backToCodeTimer = null;
        if (!shows)
        {
            backToCode.Content = null;
            return;
        }
        var hint = new BackToCodeHint(() => model.ShowPane(PanelPane.Code));
        backToCode.Content = hint;
        RoomFade.In(hint, 250, rise: 8);
        var timer = new CancellationTokenSource();
        backToCodeTimer = timer;
        _ = Expire(timer.Token);
    }

    private async Task Expire(CancellationToken token)
    {
        try { await Task.Delay(TimeSpan.FromSeconds(BoardSwitchPolicy.BackToCodeFor), token); }
        catch (OperationCanceledException) { return; }
        model.Panel.BackToCode = false;
    }
}

/// At the board's foot, above the dock, after the board was shown for the interviewer's drawing: the way back, quietly. Gone
/// once the code is shown or after `BoardSwitchPolicy.BackToCodeFor`.
public sealed partial class BackToCodeHint : UserControl
{
    public BackToCodeHint(Action show)
    {
        var glyph = Ui.Image("chevron.left.forwardslash.chevron.right", 10.5, Palette.Label2);
        glyph.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text("Back to code", 12, Palette.Label2, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var keys = new Border
        {
            Height = 17, Padding = new Thickness(5, 0, 5, 0), CornerRadius = new CornerRadius(4), Background = Palette.Fill, VerticalAlignment = VerticalAlignment.Center,
            Child = Ui.Text("Ctrl+1", 10.5, Palette.Label3, FontWeights.Medium, mono: true),
        };
        var face = new Border
        {
            Height = 28, Padding = new Thickness(11, 0, 6, 0), CornerRadius = new CornerRadius(14), Background = Palette.Raised, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = Ui.Row(7, glyph, words, keys),
        };
        var host = new Grid();
        var shape = new Rectangle { RadiusX = 14, RadiusY = 14, Fill = Palette.Raised };
        var shadow = new Grid { IsHitTestVisible = false };
        shadow.Children.Add(host);
        shadow.Children.Add(shape);
        Motion.Shadow(host, shape, () => Palette.PanelShadow.Color, 12, 2);
        var layers = new Grid();
        layers.Children.Add(shadow);
        layers.Children.Add(face);
        var button = new PlainButton { Content = layers, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => show();
        Hover.Track(button, (hovering, _) =>
        {
            var ink = hovering ? Palette.Label : Palette.Label2;
            glyph.Foreground = ink;
            words.Foreground = ink;
            face.Background = hovering ? Palette.Raised2 : Palette.Raised;
        });
        button.Help("Show the code (Ctrl+1)");
        AutomationProperties.SetName(button, "Back to code");
        Content = button;
        IsTabStop = false;
    }
}

/// The interviewer when their panel is collapsed: the orb, time left and the caption on one line, at the right of the editor's tab row (never
/// over the code). Clicking it brings the panel back. It follows the interview while it is on screen.
public sealed partial class MiniInterviewerTile : UserControl
{
    private readonly InterviewModel model;
    private readonly Border face = new() { Height = 30, Padding = new Thickness(6, 0, 10, 0), CornerRadius = new CornerRadius(8), BorderBrush = Palette.Line, BorderThickness = new Thickness(1) };
    private string? drawnFor;
    private bool hovering;
    private readonly SamOrb chipOrb = new(SamOrb.MoodType.Listening, 18, showsAura: false) { VerticalAlignment = VerticalAlignment.Center };

    public MiniInterviewerTile(InterviewModel model, Action expand)
    {
        this.model = model;
        var button = new PlainButton { Content = face, VerticalAlignment = VerticalAlignment.Center };
        button.Click += (_, _) => expand();
        Hover.Track(button, (h, _) =>
        {
            hovering = h;
            face.Background = hovering ? Palette.Raised2 : Palette.Raised;
        });
        face.Background = Palette.Raised;
        Motion.Ease(face, TimeSpan.FromMilliseconds(120));
        button.Help($"Show {model.Setup.InterviewerName} (Ctrl+Alt+I)");
        AutomationProperties.SetName(button, $"Show {model.Setup.InterviewerName}");
        Content = button;
        IsTabStop = false;
        Draw();
        Loaded += (_, _) => { model.PropertyChanged -= Changed; model.PropertyChanged += Changed; model.Panel.PropertyChanged -= Changed; model.Panel.PropertyChanged += Changed; Draw(); };
        Unloaded += (_, _) => { model.PropertyChanged -= Changed; model.Panel.PropertyChanged -= Changed; };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.Snapshot) or nameof(InterviewModel.ShowCaptions) or nameof(InterviewModel.PreviewMode)
            or nameof(EditorPanelState.BoardNews)) Draw();
    }

    /// SwiftUI's `SamOrb.Mood(state, candidateSpeaking:)`.
    public static SamOrb.MoodType Mood(InterviewerState state, bool candidateSpeaking) => SamOrb.MoodOf(state, candidateSpeaking);

    private void Draw()
    {
        var mood = Mood(model.Snapshot.Interviewer, model.Snapshot.CandidateSpeaking);
        var line = model.Caption?.Text ?? model.DrawingMention ?? StateLine;
        var key = $"{mood}|{model.ClockText}|{model.ClockTone}|{model.DrawingMention}|{line}";
        chipOrb.Mood = mood;
        chipOrb.Level = model.MicrophoneLevel;
        chipOrb.Voice = model.VoiceLevel;
        if (key == drawnFor) return;
        drawnFor = key;
        // The one orb moves from the old row to the new, so it keeps its motion across a redraw (the clock redraws it every second).
        if (face.Child is Panel old) old.Children.Remove(chipOrb);
        var row = Ui.Row(8, chipOrb);
        if (model.ClockText is { } time)
        {
            var clock = Ui.Text(time, 12.5, ClockView.Color(model.ClockTone), FontWeights.SemiBold, mono: true);
            clock.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(clock);
        }
        if (model.DrawingMention is { } mention)
        {
            var pen = Ui.Image("pencil.and.scribble", 11, Palette.AccentText);
            pen.FontWeight = FontWeights.SemiBold;
            pen.Help(mention);
            row.Children.Add(pen);
        }
        var words = Ui.Text(line, 12, Palette.Label2);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.MaxWidth = 280;
        words.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(words);
        row.Children.Add(Ui.Image("sidebar.right", 11, Palette.Label3));
        face.Child = row;
    }

    private string StateLine => model.Snapshot.Interviewer switch
    {
        InterviewerState.Speaking => $"{model.Setup.InterviewerName} is speaking",
        InterviewerState.Thinking => $"{model.Setup.InterviewerName} is thinking",
        _ => $"{model.Setup.InterviewerName} is listening",
    };
}

/// The results under the code, in the room's `ResultsPanel`, as two tabs. Tests lists the cases a run checks (`TestsTab`). Result says the
/// last run in a big coloured word ("Wrong answer", then "16 of 19 tests · 88 ms"), a chip per case with its tick or cross, and the
/// selected case's Input, Output and Expected in labelled boxes, where Output and Expected part tinted; a runtime error in its box, its
/// "Line N" a link to that line; a SQL case's two tables. A failing hidden test has its own chip. Running goes to Result.
public sealed partial class ResultsStrip : UserControl
{
    public sealed record Inputs
    {
        public RunSummary? Summary { get; init; }
        public bool IsRunning { get; init; }
        public double? RanAt { get; init; }
        /// The language that ran, when it isn't the one on screen any more. Its result isn't about this code, so the strip says where it came
        /// from instead of showing its errors (after a switch back from Java, Java's compile error sat under the Python code).
        public CodeLanguage? RanIn { get; init; }
        /// The language on screen, for that line.
        public CodeLanguage? Current { get; init; }
        /// A Build run, by stage, beside the verdict.
        public List<BuildStageRow>? Stages { get; init; }
        /// Where the error is, when it names a line.
        public BuildErrorLocation? Location { get; init; }
        public Action<BuildErrorLocation>? OpenLocation { get; init; }
        /// Said in place of a result.
        public string? Notice { get; init; }
        /// Before the first run, when a run means something other than usual (a classic Build question's tests don't count).
        public string? IdleLine { get; init; }
        /// A SQL question fixes the order of its rows: the tables line up row by row, else as a bag.
        public bool OrderedRows { get; init; }
        /// Which "Line N" in an error is a link, and where it goes.
        public LineLinks? Links { get; init; }
        /// The interview room's debug drawer (Ctrl+Shift+D), as the panel's third tab.
        public FrameworkElement? DebugDrawer { get; init; }
        /// The person's own tests, on the Tests tab after the examples: Practice and the online assessment on a coding question. Null elsewhere.
        public CustomTestBench? CustomTests { get; init; }
        /// The question's examples, for the Tests tab (`TestCaseInput.Examples`). Empty in a room with none to show; without custom tests
        /// either, the panel has no Tests tab and waits for a run.
        public List<TestCaseInput> Cases { get; init; } = [];
        /// The Tests tab's name: a Build room's are "Stage tests".
        public string TestsTitle { get; init; } = "Tests";
        /// The question's signature, to name a case's inputs ("nums ="). A room with custom tests names them after the bench's.
        public Signature? ProblemSignature { get; init; }
        /// Practice's Accepted moment, on the Result tab in place of the plain verdict (`SolveSlot`). Never in an interview.
        public SolveSlot? Solve { get; init; }
        /// An interview counts its failing hidden tests and shows none of them, as a real interviewer wouldn't. Practice and lessons show the
        /// first one's input once every example passes.
        public bool HidesHidden { get; init; }
        /// Who the interview's line about hidden tests points to.
        public string Interviewer { get; init; } = "Sam";
        /// What the all-passed card says after "Every test passed": "Sam has seen this run.", an assessment's "Submit part 1…".
        public string? PassedAfter { get; init; }

        public bool Stale => RanIn is not null && RanIn != Current;
        public bool Settled => !IsRunning && !Stale && Notice is null;
        public bool HasTests => Cases.Count > 0 || CustomTests is not null;
        public bool HasRun => IsRunning || Stale || Summary is not null || Notice is not null;

        /// Something to show: cases to run, a run under way or finished, a notice, a line that changes what a run means, or the drawer. A
        /// room with none of them leaves the code the height.
        public bool HasNews => HasTests || IsRunning || Stale || Summary is not null || Notice is not null || IdleLine is not null || DebugDrawer is not null;
    }

    public sealed record LineLinks(Func<ErrorLineLink, bool> Accepts, Action<ErrorLineLink> Open);

    /// What the strip keeps while the room makes it again for every change: the tab the person picked (null follows the room: Tests before
    /// the first run, Result from then on), the case open on either tab, the test whose input was just copied.
    public sealed class Choices
    {
        public ResultsTab? ChosenTab { get; set; }
        public CaseKey? Selected { get; set; }
        public string? Copied { get; set; }
        /// Under the Accepted moment a case opens only when its chip is pressed.
        public bool CaseTapped { get; set; }
        internal object? Run { get; set; }
        internal bool Running { get; set; }
        internal bool Drawer { get; set; }
        /// Draws the strip on screen now, for a choice made in a strip the room has since replaced.
        internal Action? Redraw { get; set; }
    }

    /// Rows past this many in a SQL table are counted, not drawn.
    public const int TableRows = 50;
    /// Narrower than this, a case's Output and Expected go under its Input.
    public const double TwoColumnsFrom = 560;

    private readonly Inputs inputs;
    private readonly ResultsPanel panel;
    private readonly Choices choices;

    public ResultsStrip(Inputs inputs, LocalDefaults defaults, ResultsRoom room, Choices? choices = null)
    {
        this.inputs = inputs;
        this.choices = choices ?? new Choices();
        Follow();
        panel = new ResultsPanel(defaults, room);
        Content = panel;
        IsTabStop = false;
        Draw();
    }

    /// What a change in the room does to the tabs: a run starting goes to Result, the drawer opening to Debug and closing back, and a new
    /// result selects its first failing case.
    private void Follow()
    {
        if (inputs.IsRunning && !choices.Running) choices.ChosenTab = ResultsTab.Result;
        choices.Running = inputs.IsRunning;
        var drawer = inputs.DebugDrawer is not null;
        if (drawer != choices.Drawer) choices.ChosenTab = drawer ? ResultsTab.Debug : choices.ChosenTab == ResultsTab.Debug ? null : choices.ChosenTab;
        choices.Drawer = drawer;
        var run = inputs.Summary is { } s ? (object)(inputs.RanAt, s.Headline, s.Counts, s.WallTimeMs) : null;
        if (!Equals(run, choices.Run))
        {
            choices.Run = run;
            choices.Copied = null;
            choices.CaseTapped = false;
            if (inputs.Summary is { } summary) choices.Selected = ResultsTabs.Selection(summary, CustomRows, choices.Selected);
        }
        choices.Redraw = Draw;
    }

    private ResultsTab Tab => choices.ChosenTab switch
    {
        ResultsTab.Debug when inputs.DebugDrawer is not null => ResultsTab.Debug,
        ResultsTab.Tests when inputs.HasTests => ResultsTab.Tests,
        ResultsTab.Result => ResultsTab.Result,
        _ => inputs.HasTests && !inputs.HasRun ? ResultsTab.Tests : ResultsTab.Result,
    };

    private void Draw()
    {
        var tab = Tab;
        FrameworkElement details = tab switch
        {
            ResultsTab.Debug => inputs.DebugDrawer!,
            ResultsTab.Tests => new TestsTab(inputs.Cases, inputs.CustomTests, choices.Selected, Select),
            _ => ResultBody(),
        };
        var animates = inputs.Solve is { Animates: true } && !played;
        panel.Show(Header(tab), details, inputs.HasNews, scrolls: tab != ResultsTab.Debug, glow: (inputs.Solve is not null && tab == ResultsTab.Result, animates));
        if (inputs.Solve is not null && tab == ResultsTab.Result) played = true;
    }

    /// The Accepted moment has played in this strip: drawing it again (a switch of tabs) never plays it twice.
    private bool played;

    private void Select(CaseKey? key)
    {
        choices.Selected = key;
        (choices.Redraw ?? Draw)();
    }

    // Header

    private FrameworkElement Header(ResultsTab tab)
    {
        var head = new Grid { Height = 40, ColumnSpacing = 14 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var tabs = Ui.Row(20);
        tabs.VerticalAlignment = VerticalAlignment.Stretch;
        if (inputs.HasTests) tabs.Children.Add(TabButton(tab, ResultsTab.Tests, inputs.TestsTitle));
        tabs.Children.Add(TabButton(tab, ResultsTab.Result, "Result", Pip, RunCount));
        if (inputs.DebugDrawer is not null) tabs.Children.Add(TabButton(tab, ResultsTab.Debug, "Debug"));
        head.Children.Add(tabs);
        if (tab == ResultsTab.Result && inputs.Location is { } location && inputs.Settled)
        {
            var open = new OpenGrindButton(OpenGrindButton.Label("arrow.up.forward.square", $"{location.Path}:{location.Line}", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            open.Click += (_, _) => inputs.OpenLocation?.Invoke(location);
            open.Help($"Open {location.Path} at line {location.Line}");
            Grid.SetColumn(open, 2);
            head.Children.Add(open);
        }
        if (tab == ResultsTab.Result && inputs.Summary is not null && inputs.Settled && inputs.RanAt is { } at)
        {
            var meta = Ui.Text($"ran at {Format.Clock(at)}", 11, Palette.Label3, mono: true);
            meta.MaxLines = 1;
            meta.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(meta, 3);
            head.Children.Add(meta);
        }
        return head;
    }

    /// The Result tab's dot: the last run's colour, once there is one.
    private SolidColorBrush? Pip => inputs.Summary is { } summary && inputs.Settled ? Color(summary.Tone) : null;

    /// "19/19" beside the tab, in the run's colour, so a folded panel still says how the run went.
    private (string Text, bool Passed)? RunCount =>
        inputs.Summary is { } summary && inputs.Settled && summary.TabCount is { } text ? (text, summary.Tone == RunSummary.ToneType.Success) : null;

    private FrameworkElement TabButton(ResultsTab tab, ResultsTab which, string title, SolidColorBrush? pip = null, (string Text, bool Passed)? count = null)
    {
        var on = tab == which;
        var words = Ui.Text(title, 12.5, on ? Palette.Label : Palette.Label3, on ? FontWeights.SemiBold : FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(5, words);
        if (pip is not null) row.Children.Add(new Ellipse { Width = 5, Height = 5, Fill = pip, VerticalAlignment = VerticalAlignment.Center });
        if (count is { } c) row.Children.Add(new CountBadge(c.Text, c.Passed) { Margin = new Thickness(3, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        row.VerticalAlignment = VerticalAlignment.Center;
        var face = new Grid { Padding = new Thickness(2, 0, 2, 0), Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        face.Children.Add(row);
        if (on) face.Children.Add(new Rectangle { Height = 2, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom });
        var button = new PlainButton { Content = face, VerticalAlignment = VerticalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        AutomationProperties.SetName(button, title);
        if (on) AutomationProperties.SetItemStatus(button, "Selected");
        button.Click += (_, _) =>
        {
            choices.ChosenTab = which;
            Draw();
        };
        return button;
    }

    // Result

    private FrameworkElement ResultBody()
    {
        var column = new StackPanel { Spacing = 14, Padding = new Thickness(16, 14, 16, 16) };
        if (inputs.IsRunning)
        {
            var ring = new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 14, Height = 14, IsActive = true, Foreground = Palette.Label2 };
            var words = Ui.Text("Running the tests…", 12.5, Palette.Label2, FontWeights.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            column.Children.Add(Ui.Row(8, ring, words));
        }
        else if (inputs.Notice is { } notice) column.Children.Add(QuietLine(notice, "text.badge.plus"));
        else if (inputs.Stale && inputs.RanIn is { } ranIn && inputs.Current is { } current)
            column.Children.Add(Ui.Row(8, QuietLine($"The last run was in {ranIn.DisplayName}. Run to check your {current.DisplayName} code.", "clock.arrow.circlepath"),
                new KeyHint(KeyHint.Windows("⌘↩"))));
        else if (inputs.Summary is { } summary) Run(summary, column);
        else if (inputs.IdleLine is { } idle) column.Children.Add(QuietLine(idle, null));
        else column.Children.Add(Ui.Row(8, QuietLine("Run checks your code against every test, hidden ones included.", null), new KeyHint(KeyHint.Windows("⌘↩"))));
        return column;
    }

    private static FrameworkElement QuietLine(string text, string? icon)
    {
        var words = Ui.Text(text, 12.5, Palette.Label2);
        words.TextWrapping = TextWrapping.Wrap;
        words.VerticalAlignment = VerticalAlignment.Center;
        if (icon is null) return words;
        var image = Ui.Image(icon, 13, Palette.Label3);
        image.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(image);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return row;
    }

    private void Run(RunSummary summary, StackPanel column)
    {
        // Under the Accepted moment or the all-passed card, a case opens only when its chip is pressed: nothing is left to check.
        var quiet = inputs.Solve is not null || (summary.AllPassed && !CustomRows.Any(r => r.Failed));
        var key = quiet && !choices.CaseTapped ? null : ShownKey(summary);
        if (inputs.Solve is { } solve) column.Children.Add(SolveMoment(solve, summary));
        else if (summary.AllPassed) column.Children.Add(PassedCard(summary));
        else column.Children.Add(Verdict(summary));
        if (inputs.Solve is null && summary.Message is { } message && !ShownInCase(message, summary, key)) column.Children.Add(ErrorBox(message));
        var chips = ChipKeys(summary);
        if (chips.Count > 0)
        {
            var flow = new ChipFlow(6);
            foreach (var chip in chips) flow.Children.Add(ResultChip(chip, summary, Equals(chip, key)));
            column.Children.Add(flow);
        }
        if (key is not null && CaseView(key, summary) is { } view) column.Children.Add(view);
    }

    /// The Accepted moment: the check that draws itself, "Accepted" and the counts, then the card (or a Build stage's line). It plays once.
    private FrameworkElement SolveMoment(SolveSlot solve, RunSummary summary)
    {
        var animates = solve.Animates && !played;
        var quiet = QuietCounts(summary);
        FrameworkElement moment = solve.Card is { } card
            ? Ui.Column(14, new SolveHeadline(card.Headline, quiet, animates), new SolveCardView(card, animates, solve.IsOpening, solve.GoNext, solve.Compare, solve.Quiet))
            : new StageDoneView(solve.Stage!, quiet, animates, solve.Read);
        solve.Drawn();
        return moment;
    }

    private string? QuietCounts(RunSummary summary)
    {
        // A Build run that passed says how many stages its tests cover.
        var stageCount = (inputs.Stages?.Count ?? 0) > 1 ? $"{inputs.Stages!.Count} stages" : null;
        var quiet = new[] { summary.Counts, stageCount, summary.WallTimeMs > 0 ? Format.Latency(summary.WallTimeMs / 1000) : null }.OfType<string>().ToList();
        return quiet.Count == 0 ? null : string.Join(" · ", quiet);
    }

    /// Every test passed, outside Practice's moment: the check, "Accepted" and "All 19 tests passed", the counts by kind, and the room's line.
    /// Calm: no rise, no buttons, nothing opened.
    private FrameworkElement PassedCard(RunSummary summary)
    {
        var words = Ui.Row(12, VerdictWord(summary.Verdict, Palette.Positive));
        if (summary.PassedLine is { } passed) words.Children.Add(CountLine(passed));
        var column = Ui.Column(8, WithTime(words, summary), Tally(summary));
        column.Children.Add(Wrapped(ResultsTabs.PassedNote(summary.HiddenTotal, inputs.PassedAfter)));
        if (summary.Note is { } note) column.Children.Add(Wrapped(note));
        var check = new DrawnCheck(false, 26) { VerticalAlignment = VerticalAlignment.Top };
        var body = new Grid { ColumnSpacing = 14 };
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        body.Children.Add(check);
        Grid.SetColumn(column, 1);
        body.Children.Add(column);
        var card = MomentCard.Wrap(body, new Thickness(18, 14, 16, 14));
        AutomationProperties.SetName(card, $"{summary.Verdict}. {summary.PassedLine}");
        return card;
    }

    /// "Wrong answer" in its colour, "16 of 19 passed" and "3 remain", then the counts by kind; a line under them when the room has one.
    private FrameworkElement Verdict(RunSummary summary)
    {
        var words = Ui.Row(12, VerdictWord(summary.Verdict, summary.Tone == RunSummary.ToneType.Neutral ? Palette.Label : Color(summary.Tone)));
        FrameworkElement top = words;
        if (summary.Tone == RunSummary.ToneType.Failure && summary.PassedOfTotal is { } count)
        {
            words.Children.Add(CountLine(count));
            if (summary.RemainLine is { } remain) words.Children.Add(new RemainPill(remain) { VerticalAlignment = VerticalAlignment.Bottom });
            top = WithTime(words, summary);
        }
        else
        {
            // A run that is no verdict, or reached no test: its counts and time, quietly.
            var quiet = new[] { summary.Counts, summary.WallTimeMs > 0 ? Format.Latency(summary.WallTimeMs / 1000) : null }.OfType<string>().ToList();
            if (quiet.Count > 0)
            {
                var counts = Ui.Text(string.Join(" · ", quiet), 12.5, Palette.Label3);
                counts.MaxLines = 1;
                counts.VerticalAlignment = VerticalAlignment.Bottom;
                counts.Margin = new Thickness(0, 0, 0, 2);
                words.Children.Add(counts);
            }
        }
        var column = Ui.Column(8, top);
        if (summary.Tone != RunSummary.ToneType.Neutral && summary.Total > 0) column.Children.Add(Tally(summary));
        if (summary.Note is { } note) column.Children.Add(Wrapped(note));
        return column;
    }

    private static TextBlock VerdictWord(string text, SolidColorBrush brush)
    {
        var word = Ui.Text(text, 19, brush, FontWeights.SemiBold);
        word.CharacterSpacing = -16;
        word.VerticalAlignment = VerticalAlignment.Bottom;
        return word;
    }

    /// "16 of 19 passed", "All 19 tests passed": beside the verdict's word, on its baseline.
    private static TextBlock CountLine(string text)
    {
        var line = Ui.Text(text, 13.5, Palette.Label, FontWeights.SemiBold);
        line.MaxLines = 1;
        line.VerticalAlignment = VerticalAlignment.Bottom;
        line.Margin = new Thickness(0, 0, 0, 2);
        return line;
    }

    private static TextBlock Wrapped(string text)
    {
        var line = Ui.Text(text, 12.5, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        return line;
    }

    /// The verdict's words, with the run's time at the right.
    private static FrameworkElement WithTime(FrameworkElement words, RunSummary summary)
    {
        if (summary.WallTimeMs <= 0) return words;
        var time = Ui.Text(Format.Latency(summary.WallTimeMs / 1000), 12.5, Palette.Label3);
        time.MaxLines = 1;
        time.VerticalAlignment = VerticalAlignment.Bottom;
        time.Margin = new Thickness(0, 0, 0, 2);
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(words);
        Grid.SetColumn(time, 1);
        row.Children.Add(time);
        return row;
    }

    /// The run's counts by kind, each with a tick per test: a Build run's stages, else the examples and the hidden tests.
    private FrameworkElement Tally(RunSummary summary)
    {
        var flow = new ChipFlow(14);
        if (inputs.Stages is { Count: > 0 } stages)
        {
            for (var index = 0; index < stages.Count; index++)
            {
                var stage = stages[index];
                flow.Children.Add(new TickGroup($"{stage.Number} · {stage.Passed}/{stage.Ticks.Count}", stage.Ticks, rule: index > 0).Help(stage.Title));
            }
        }
        else
        {
            if (summary.ExamplesCount is { } examples) flow.Children.Add(new TickGroup(examples, [.. summary.Visible.Select(c => c.Passed)], rule: false));
            if (summary.HiddenCount is { } hidden) flow.Children.Add(new TickGroup(hidden, summary.HiddenTicks, rule: summary.ExamplesCount is not null));
        }
        return flow;
    }

    // Cases

    /// The person's own tests that ran, edited examples aside (their result shows on the example's chip).
    private List<(string Id, bool Failed)> CustomRows
    {
        get
        {
            if (inputs.CustomTests is not { } bench) return [];
            return [.. bench.OwnTests.Where(t => bench.Results.ContainsKey(t.Id)).Select(t => (t.Id, bench.Results[t.Id].IsJudged && !bench.Results[t.Id].Result.Passed))];
        }
    }

    private List<CaseKey> ChipKeys(RunSummary summary)
    {
        var keys = new List<CaseKey>(Enumerable.Range(0, summary.Visible.Count).Select(i => new CaseKey.Example(i)));
        if (inputs.CustomTests is { } bench)
            keys.AddRange(bench.OwnTests.Where(t => bench.Results.ContainsKey(t.Id) || bench.Running.Contains(t.Id)).Select(t => new CaseKey.Custom(t.Id)));
        if (summary.HiddenPassed < summary.HiddenTotal) keys.Add(new CaseKey.Hidden());
        return keys;
    }

    private CaseKey? ShownKey(RunSummary summary)
    {
        var keys = ChipKeys(summary);
        if (choices.Selected is { } selected && keys.Contains(selected)) return selected;
        return ResultsTabs.Selection(summary, CustomRows, null) is { } key ? (keys.Contains(key) ? key : keys.FirstOrDefault()) : null;
    }

    private string CaseNumber(CaseKey key, RunSummary summary)
    {
        switch (key)
        {
            case CaseKey.Example example: return $"Case {example.Index + 1}";
            case CaseKey.Custom custom:
                var own = Math.Max(0, inputs.CustomTests?.OwnTests.FindIndex(t => t.Id == custom.Id) ?? 0);
                return $"Case {Math.Max(summary.Visible.Count, inputs.CustomTests?.Examples.Count ?? 0) + own + 1}";
            default:
                return HiddenIsTable(summary) ? "Hidden dataset" : "Hidden test";
        }
    }

    /// A SQL question's hidden tests are datasets.
    private static bool HiddenIsTable(RunSummary summary) =>
        summary.Visible.FirstOrDefault() is { } first ? IsTable(first.Expected) : summary.FirstFailure is { } failure && IsTable(failure.Expected);

    /// An edited example's own run, which its chip shows in place of the question's.
    private CustomTestResult? EditedRun(int index)
    {
        if (inputs.CustomTests is not { } bench || bench.Edited(index) is null) return null;
        return bench.Results.TryGetValue(CustomTestBench.ExampleID(index), out var run) ? run : null;
    }

    private FrameworkElement ResultChip(CaseKey key, RunSummary summary, bool on)
    {
        CaseChip.Mark? mark = null;
        var edited = false;
        switch (key)
        {
            case CaseKey.Example example:
                if (EditedRun(example.Index) is { } run)
                {
                    edited = true;
                    mark = run.IsJudged ? (run.Result.Passed ? CaseChip.Mark.Passed : CaseChip.Mark.Failed) : CaseChip.Mark.Unjudged;
                }
                else if (example.Index < summary.Visible.Count) mark = summary.Visible[example.Index].Passed ? CaseChip.Mark.Passed : CaseChip.Mark.Failed;
                break;
            case CaseKey.Custom custom:
                if (inputs.CustomTests is { } bench && bench.Tests.FirstOrDefault(t => t.Id == custom.Id) is { } test)
                {
                    var state = new CustomRowState(bench, test);
                    mark = state.IsRunning ? CaseChip.Mark.Running
                        : bench.Results.TryGetValue(custom.Id, out var result) ? (result.IsJudged ? (result.Result.Passed ? CaseChip.Mark.Passed : CaseChip.Mark.Failed) : CaseChip.Mark.Unjudged)
                        : null;
                }
                break;
            default:
                mark = CaseChip.Mark.Failed;
                break;
        }
        var title = key is CaseKey.Hidden
            ? ResultsTabs.HiddenChipTitle(summary.HiddenTotal - summary.HiddenPassed, HiddenIsTable(summary), shows: !inputs.HidesHidden)
            : CaseNumber(key, summary);
        return new CaseChip(title, mark, locked: key is CaseKey.Hidden, edited: edited, on: on, select: () =>
        {
            choices.CaseTapped = true;
            Select(key);
        });
    }

    private FrameworkElement? CaseView(CaseKey key, RunSummary summary)
    {
        switch (key)
        {
            case CaseKey.Example example:
                if (EditedRun(example.Index) is { } run && inputs.CustomTests is { } bench)
                    return CaseDetail(run.Result, RunSummary.InputFields(run.Result.Args, bench.Problem.Signature), CaseNumber(key, summary), fromReference: true, noExpected: run.NoExpected);
                if (example.Index < summary.Visible.Count)
                {
                    var test = summary.Visible[example.Index];
                    return CaseDetail(test, RunSummary.InputFields(test.Args, Signature), CaseNumber(key, summary));
                }
                return null;
            case CaseKey.Custom custom:
                if (inputs.CustomTests is { } own && own.Results.TryGetValue(custom.Id, out var result))
                    return CaseDetail(result.Result, RunSummary.InputFields(result.Result.Args, own.Problem.Signature), CaseNumber(key, summary), fromReference: true, noExpected: result.NoExpected);
                return QuietLine("Running…", null);
            default:
                if (inputs.HidesHidden)
                    return QuietLine(ResultsTabs.HiddenKept(summary.HiddenTotal - summary.HiddenPassed, HiddenIsTable(summary), inputs.Interviewer), "lock");
                if (summary.FirstFailure is { Visible: false } failure)
                {
                    // A hidden dataset is never shown, only the judge's sentence.
                    if (IsTable(failure.Expected)) return ErrorBox(failure.Error ?? "The table is not the expected one.");
                    return CaseDetail(failure, RunSummary.InputFields(failure.Args, Signature), CaseNumber(key, summary), showsPrinted: false, copyKey: "hidden");
                }
                // Hidden tests are counted, never shown: the first failing one's input only once every example passes.
                return QuietLine($"{summary.HiddenPassed} of {Format.Count(summary.HiddenTotal, "hidden test")} passed. Once every example passes, "
                    + "the first failing hidden test shows its input here.", "lock");
        }
    }

    /// The signature the run's arguments are named after: the bench's question's, else the room's.
    private Signature? Signature => inputs.CustomTests?.Problem.Signature ?? inputs.ProblemSignature;

    /// The message is the selected case's own error, so it isn't said twice.
    private static bool ShownInCase(string message, RunSummary summary, CaseKey? key) =>
        key is CaseKey.Example example && example.Index < summary.Visible.Count && summary.Visible[example.Index].Error is { } error
        && error.Trim() == message.Trim();

    /// One case: Input in labelled boxes on the left, Output and Expected on the right (under it in a narrow panel), where the two part
    /// tinted; its error and what it printed under them. A test that raised before answering shows its error, and its input in a line under
    /// it. A SQL case shows the person's table beside the expected one. A hidden test's prints stay out (`showsPrinted`): they could carry more
    /// of a test that is only counted.
    private FrameworkElement CaseDetail(CaseResult test, List<CaseField> fields, string label, bool fromReference = false, string? noExpected = null,
        bool showsPrinted = true, string? copyKey = null)
    {
        if (IsTable(test.Expected)) return SqlDetail(test);
        if (test.Actual is null && test.Error is { } raised && noExpected is null)
        {
            var line = Ui.Text(CaseLine(label, fields), 11.5, Palette.Label3);
            line.TextWrapping = TextWrapping.Wrap;
            line.IsTextSelectionEnabled = true;
            var raisedColumn = Ui.Column(8, ErrorBox(raised), line);
            if (copyKey is not null) raisedColumn.Children.Add(CopyButton(string.Join(", ", fields.Select(f => f.Value)), copyKey));
            return raisedColumn;
        }
        var input = Ui.Column(6, new SectionLabel("Input"));
        for (var index = 0; index < fields.Count; index++)
        {
            if (fields[index].Name is { } name) input.Children.Add(new FieldName(name) { Margin = new Thickness(0, index == 0 ? 0 : 4, 0, 0) });
            input.Children.Add(new ValueBox(Value(fields[index].Value, Palette.Label)));
        }
        var expectedHead = Ui.Row(8, new SectionLabel("Expected"));
        if (fromReference)
        {
            var from = Ui.Text("Expected comes from the reference solution", 11.5, Palette.Label3);
            from.MaxLines = 1;
            expectedHead.Children.Add(from);
        }
        foreach (var part in expectedHead.Children.OfType<FrameworkElement>()) part.VerticalAlignment = VerticalAlignment.Center;
        expectedHead.Margin = new Thickness(0, 8, 0, 0);
        var answer = Ui.Column(6, new SectionLabel("Output"), new ValueBox(Output(test, noExpected)), expectedHead, new ValueBox(Expected(test, noExpected)));
        var sides = new AdaptiveColumns { MinColumnWidth = (TwoColumnsFrom - 28) / 2, ColumnSpacing = 28, RowSpacing = 14 };
        sides.Children.Add(input);
        sides.Children.Add(answer);
        var column = Ui.Column(12, sides);
        if (test.Error is { } error) column.Children.Add(ErrorBox(error));
        var printed = showsPrinted ? test.Stdout.Trim() : "";
        // In its own box, so a printed value doesn't read as the answer.
        if (printed.Length > 0) column.Children.Add(Ui.Column(6, new SectionLabel("Printed"), new ValueBox(Value(printed, Palette.Label2))));
        if (copyKey is not null && !test.Passed) column.Children.Add(CopyButton(string.Join(", ", fields.Select(f => f.Value)), copyKey));
        return column;
    }

    /// "On Case 1 · nums = [5, -2, 8, 1], target = 9": which case raised, under its error.
    public static string CaseLine(string label, List<CaseField> fields)
    {
        var input = string.Join(", ", fields.Select(f => f.Name is { } name ? $"{name} = {f.Value}" : f.Value));
        return input.Length == 0 ? $"On {label}" : $"On {label} · {input}";
    }

    private static TextBlock Output(CaseResult test, string? noExpected)
    {
        if (test.Actual is not { } actual) return Value(test.Status == CaseResult.OutcomeType.NotRun ? "not run" : "nothing", Palette.Label3);
        if (noExpected is null) return Tinted(ValueComparison.Compare(test.Expected, actual).Got, Palette.Negative);
        return Value(CatalogQuestion.Render(actual), Palette.Label);
    }

    private static TextBlock Expected(CaseResult test, string? noExpected)
    {
        // A custom test the reference couldn't answer: what it got, and no verdict.
        if (noExpected is not null) return Value($"No expected answer: {noExpected}", Palette.Label3);
        if (test.Actual is { } actual) return Tinted(ValueComparison.Compare(test.Expected, actual).Expected, Palette.Positive);
        return Value(CatalogQuestion.Render(test.Expected), Palette.Label);
    }

    /// An error, whole, in the negative colour on its tint, its "Line N" a link.
    private FrameworkElement ErrorBox(string text) => new Border
    {
        Background = Palette.NegativeFill, BorderBrush = Palette.Faded(Palette.Negative, 0.2), BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(7), Padding = new Thickness(12, 10, 12, 10), Child = Linked(text, 12, Palette.Negative),
    };

    private FrameworkElement SqlDetail(CaseResult test)
    {
        var column = Ui.Column(10);
        // A wrong table's sentence ("returned 3 rows; expected 2") is said quietly: the tables show it. A query that failed is an error.
        if (test.Error is { } error && test.Status != CaseResult.OutcomeType.Wrong) column.Children.Add(ErrorBox(error));
        if (TableDiff.Compare(test.Expected, test.Actual, inputs.OrderedRows) is { } comparison)
        {
            var flow = new ChipFlow(28);
            if (comparison.Actual is { } actual) flow.Children.Add(new ResultTableView("Output", actual, TableRows));
            flow.Children.Add(new ResultTableView("Expected", comparison.Expected, TableRows));
            var note = Ui.Text(ResultsTabs.TableNote(comparison, inputs.OrderedRows, test.Status == CaseResult.OutcomeType.Wrong ? test.Error : null), 11.5, Palette.Label3);
            note.TextWrapping = TextWrapping.Wrap;
            note.MaxWidth = 260;
            note.Margin = new Thickness(0, 22, 0, 0);
            flow.Children.Add(note);
            column.Children.Add(flow);
        }
        return column;
    }

    private static TextBlock Value(string text, Brush color)
    {
        var block = Ui.Text(text, 12.5, color, mono: true);
        block.TextWrapping = TextWrapping.Wrap;
        block.IsTextSelectionEnabled = true;
        return block;
    }

    private FrameworkElement CopyButton(string text, string key)
    {
        var done = choices.Copied == key;
        var button = new OpenGrindButton(OpenGrindButton.Label(done ? "checkmark" : "doc.on.doc", done ? "Input copied" : "Copy input", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Help("Copy this test's input");
        button.Click += (_, _) =>
        {
            var package = new DataPackage();
            package.SetText(text);
            Clipboard.SetContent(package);
            choices.Copied = key;
            Draw();
        };
        return button;
    }

    /// Expected or got, the parts where the two differ in the side's colour on a tint of it.
    private static TextBlock Tinted(List<ValueComparison.Part> parts, SolidColorBrush tint)
    {
        var block = Value("", Palette.Label);
        var highlighter = new Microsoft.UI.Xaml.Documents.TextHighlighter { Background = Palette.Faded(tint, 0.16), Foreground = tint };
        var at = 0;
        foreach (var part in parts)
        {
            block.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = part.Text });
            if (part.Differs) highlighter.Ranges.Add(new Microsoft.UI.Xaml.Documents.TextRange { StartIndex = at, Length = part.Text.Length });
            at += part.Text.Length;
        }
        if (highlighter.Ranges.Count > 0) block.TextHighlighters.Add(highlighter);
        return block;
    }

    /// The text with each "Line N" the room can go to as a link (`LineLinks`), in `color`.
    private TextBlock Linked(string text, double size, SolidColorBrush color)
    {
        var block = Ui.Text("", size, color, mono: true);
        block.TextWrapping = TextWrapping.Wrap;
        block.IsTextSelectionEnabled = true;
        var at = 0;
        if (inputs.Links is { } links)
        {
            foreach (var link in ErrorLines.Links(text).Where(l => links.Accepts(l) && l.Start >= at))
            {
                if (link.Start > at) block.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = text[at..link.Start] });
                var words = new Microsoft.UI.Xaml.Documents.Hyperlink { Foreground = color };
                words.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = text.Substring(link.Start, link.Length) });
                var target = link;
                words.Click += (_, _) => links.Open(target);
                block.Inlines.Add(words);
                at = link.Start + link.Length;
            }
        }
        if (at < text.Length) block.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = text[at..] });
        return block;
    }

    /// "wrong answer", "error": how a test ended, in a few words.
    public static string Outcome(CaseResult test) => test.Status switch
    {
        CaseResult.OutcomeType.Passed => "passed",
        CaseResult.OutcomeType.Wrong => "wrong answer",
        CaseResult.OutcomeType.Error => "error",
        CaseResult.OutcomeType.Timeout => "timed out",
        CaseResult.OutcomeType.MemoryLimit => "out of memory",
        CaseResult.OutcomeType.OutputLimit => "printed too much",
        _ => "not run",
    };

    /// A SQL answer: `{"columns": …, "rows": …}`.
    private static bool IsTable(JSONValue value) => TableDiff.Table(value) is not null;

    private static SolidColorBrush Color(RunSummary.ToneType tone) => tone switch
    {
        RunSummary.ToneType.Success => Palette.Positive,
        RunSummary.ToneType.Failure => Palette.Negative,
        _ => Palette.Label3,
    };
}

/// A case's chip on either tab: "Case 2", with a tick or a cross once it has run, a lock for the hidden test, a dot for an edited example and
/// × for a test of the person's own. The selected one is raised. Its mark and dot change in place while the person types.
public sealed partial class CaseChip : UserControl
{
    public enum Mark { Passed, Failed, Unjudged, Running }

    private readonly ContentControl markSlot = new() { IsTabStop = false, VerticalAlignment = VerticalAlignment.Center };
    private readonly Ellipse dot = new() { Width = 5, Height = 5, Fill = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Center };

    public CaseChip(string title, Mark? mark, bool on, Action select, bool locked = false, bool edited = false, Action? remove = null)
    {
        SetMark(mark);
        dot.Help("Edited. Restore example puts it back.");
        Edited = edited;
        var face = Ui.Row(5, markSlot);
        if (locked)
        {
            var lockImage = Ui.Image("lock", 9, Palette.Label3);
            lockImage.VerticalAlignment = VerticalAlignment.Center;
            face.Children.Add(lockImage);
        }
        var words = Ui.Text(title, 12.5, on ? Palette.Label : Palette.Label2, on ? FontWeights.Medium : FontWeights.Normal);
        words.MaxLines = 1;
        words.VerticalAlignment = VerticalAlignment.Center;
        face.Children.Add(words);
        face.Children.Add(dot);
        var choose = new PlainButton { Content = face, VerticalAlignment = VerticalAlignment.Stretch };
        AutomationProperties.SetName(choose, title);
        if (on) AutomationProperties.SetItemStatus(choose, "Selected");
        choose.Click += (_, _) => select();
        var row = Ui.Row(6, choose);
        if (remove is not null)
        {
            var cross = new PlainButton { Content = Ui.Image("xmark", 8, Palette.Label3), Width = 14, Height = 14, VerticalAlignment = VerticalAlignment.Center };
            cross.Help($"Remove {title}");
            AutomationProperties.SetName(cross, $"Remove {title}");
            cross.Click += (_, _) => remove();
            row.Children.Add(cross);
        }
        var shape = new Border
        {
            Height = 26, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1),
            Background = on ? Palette.Raised : new SolidColorBrush(Microsoft.UI.Colors.Transparent),
            BorderBrush = on ? Palette.Line2 : new SolidColorBrush(Microsoft.UI.Colors.Transparent), Child = row,
        };
        if (!on)
        {
            shape.PointerEntered += (_, _) => shape.Background = Palette.Fill;
            shape.PointerExited += (_, _) => shape.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        }
        Content = shape;
        IsTabStop = false;
    }

    public bool Edited
    {
        set => dot.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
    }

    public void SetMark(Mark? mark)
    {
        markSlot.Content = mark switch
        {
            Mark.Passed => Ui.Image("checkmark", 9.5, Palette.Positive),
            Mark.Failed => Ui.Image("xmark", 9.5, Palette.Negative),
            Mark.Unjudged => Ui.Image("minus", 9.5, Palette.Label3),
            Mark.Running => new Microsoft.UI.Xaml.Controls.ProgressRing { Width = 10, Height = 10, IsActive = true, Foreground = Palette.Label3 },
            _ => null,
        };
        markSlot.Visibility = mark is null ? Visibility.Collapsed : Visibility.Visible;
    }
}

/// "19/19" beside a results tab, in the run's colour on its tint: how the last run went, even with the panel folded.
public sealed partial class CountBadge : UserControl
{
    public CountBadge(string text, bool passed)
    {
        var words = Ui.Text(text, 11, passed ? Palette.Positive : Palette.Negative, FontWeights.SemiBold, mono: true);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 17, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), Child = words,
            Background = passed ? Palette.PositiveFill : Palette.NegativeFill,
        };
        AutomationProperties.SetName(this, $"{text} passed");
        IsTabStop = false;
    }
}

/// "3 remain" beside a failing run's count, in the negative colour on its tint.
public sealed partial class RemainPill : UserControl
{
    public RemainPill(string text)
    {
        Content = new Border
        {
            Padding = new Thickness(9, 3, 9, 3), CornerRadius = new CornerRadius(11), Background = Palette.NegativeFill,
            Child = Ui.Text(text, 12, Palette.Negative, FontWeights.SemiBold),
        };
        IsTabStop = false;
    }
}

/// "nums =" over a case's box.
public sealed partial class FieldName : UserControl
{
    public FieldName(string name)
    {
        Content = Ui.Text($"{name} =", 11.5, Palette.Label3, mono: true);
        IsTabStop = false;
    }
}

/// A case's value in its box: raised, a hairline rim, the panel's mono type.
public sealed partial class ValueBox : UserControl
{
    private readonly Border box;

    public ValueBox(UIElement content, Brush? stroke = null)
    {
        box = new Border
        {
            Background = Palette.Raised, BorderBrush = stroke ?? Palette.Line2, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6),
            Padding = new Thickness(12, 7, 12, 7), MinHeight = 32, Child = content,
        };
        Content = box;
        IsTabStop = false;
    }

    public Brush Stroke
    {
        set => box.BorderBrush = value;
    }
}

/// A SQL table: its rows in the panel's mono type, NULL in grey, numbers to the right; a cell that differs from the other table, and a row
/// only one of them has, tinted. Titled "Output" and "Expected" with their counts, or a table's own name on the Tests tab.
public sealed partial class ResultTableView : UserControl
{
    public ResultTableView(string title, ResultTable table, int rows, bool named = false)
    {
        var grid = new Grid { MinWidth = 150 };
        foreach (var _ in table.Columns) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var header = new Border { Background = Palette.Fill };
        Grid.SetColumnSpan(header, Math.Max(1, table.Columns.Count));
        grid.Children.Add(header);
        for (var c = 0; c < table.Columns.Count; c++)
        {
            var cell = new Border
            {
                Padding = new Thickness(10, 5, 10, 5), Child = Ui.Text(table.Columns[c], 11, Palette.Label2, FontWeights.SemiBold),
                Background = c < table.ColumnDiffers.Count && table.ColumnDiffers[c] ? Palette.Faded(Palette.Negative, 0.16) : null,
            };
            Grid.SetColumn(cell, c);
            grid.Children.Add(cell);
        }
        foreach (var row in table.Rows.Take(rows))
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var r = grid.RowDefinitions.Count - 1;
            var apart = row.Mark is ResultTable.RowMark.Extra or ResultTable.RowMark.Missing;
            if (apart)
            {
                var band = new Border { Background = Palette.NegativeFill };
                band.Help(row.Mark == ResultTable.RowMark.Extra ? "Only in your output" : "Missing from your output");
                Grid.SetRow(band, r);
                Grid.SetColumnSpan(band, Math.Max(1, table.Columns.Count));
                grid.Children.Add(band);
            }
            for (var c = 0; c < row.Cells.Count && c < Math.Max(1, table.Columns.Count); c++)
            {
                var value = row.Cells[c];
                var text = Ui.Text(value.Text, 11.5, value.IsNull ? Palette.Label3 : apart ? Palette.Negative : Palette.Label, mono: true);
                if (value.IsNull) text.FontStyle = Windows.UI.Text.FontStyle.Italic;
                text.IsTextSelectionEnabled = true;
                text.HorizontalAlignment = value.IsNumber ? HorizontalAlignment.Right : HorizontalAlignment.Left;
                var cell = new Border
                {
                    Padding = new Thickness(10, 4, 10, 4), Child = text,
                    Background = value.Differs ? Palette.Faded(Palette.Negative, 0.16) : null,
                };
                Grid.SetRow(cell, r);
                Grid.SetColumn(cell, c);
                grid.Children.Add(cell);
            }
        }
        var box = new Border
        {
            Background = Palette.Raised, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6),
            Child = grid, HorizontalAlignment = HorizontalAlignment.Left,
        };
        var scroller = new ScrollViewer
        {
            Content = box, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            HorizontalScrollMode = ScrollMode.Auto, VerticalScrollMode = ScrollMode.Disabled,
        };
        FrameworkElement name = named ? Ui.Text(title, 11.5, Palette.Label2, FontWeights.Medium, mono: true) : new SectionLabel(title);
        var heading = Ui.Row(6, name, Ui.Text(Format.Count(table.Rows.Count, "row"), 11, Palette.Label3));
        foreach (var part in heading.Children.OfType<FrameworkElement>()) part.VerticalAlignment = VerticalAlignment.Center;
        var column = Ui.Column(6, heading, scroller);
        if (table.Rows.Count > rows) column.Children.Add(Ui.Text($"{Format.Count(table.Rows.Count - rows, "more row")} not drawn", 11, Palette.Label3));
        Content = column;
        IsTabStop = false;
    }
}

/// "Hidden 22/22" with one thin tick per test, red for a failure, led by a short divider. The shape of a run reads at a glance. With `tap`, a
/// tick is a button for its test's row.
public sealed partial class TickGroup : UserControl
{
    /// `rule` is the short divider before it; off for the first of a row.
    public TickGroup(string label, List<bool> ticks, bool rule = true, Action<int>? tap = null)
    {
        var words = Ui.Text(label, 11.5, Palette.Label2, FontWeights.Medium, mono: true);
        words.VerticalAlignment = VerticalAlignment.Center;
        var bars = Ui.Row(tap is null ? 2 : 0);
        foreach (var (passed, index) in ticks.Take(60).Select((p, i) => (p, i)))
        {
            var bar = new Rectangle { Width = 3, Height = 11, RadiusX = 1, RadiusY = 1, Fill = passed ? Palette.Positive : Palette.Negative };
            if (tap is null)
            {
                bars.Children.Add(bar);
                continue;
            }
            var button = new PlainButton { Content = new Border { Padding = new Thickness(1.5, 4, 1.5, 4), Child = bar, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) } };
            button.Help($"Example {index + 1}");
            button.Click += (_, _) => tap(index);
            bars.Children.Add(button);
        }
        bars.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetAccessibilityView(bars, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
        var row = Ui.Row(9);
        if (rule) row.Children.Add(new Rectangle { Width = 1, Height = 16, Fill = Palette.Line2 });
        row.Children.Add(words);
        row.Children.Add(bars);
        Content = row;
        IsTabStop = false;
    }
}

/// A lesson's speed, as a video player's: "1×", a slider from 0.75× to 2× heard as it moves, and Ctrl+Alt+. and Ctrl+Alt+, for a quarter
/// faster or slower (the room's keys). They have Ctrl in them so they never type into the reply box, the editor or the board. One control
/// for the room's life, brought up to date in place: made again, it would close the slider under the learner's hand.
public sealed class LessonSpeedControl
{
    private readonly InterviewModel model;
    private readonly TextBlock label;
    private readonly TextBlock value;
    private readonly Slider slider;
    private readonly PlainButton normal;
    private readonly PlainButton button;
    public FrameworkElement View => button;

    public LessonSpeedControl(InterviewModel model)
    {
        this.model = model;
        label = Ui.Text("", 12.5, Palette.Label, FontWeights.SemiBold);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            MinWidth = 40, Height = 36, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(9), Background = Palette.Panel,
            BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = label,
        };
        button = new PlainButton { Content = face, Height = 36, VerticalAlignment = VerticalAlignment.Center };
        button.Help("Lesson speed: faster Ctrl+Alt+. · slower Ctrl+Alt+,");

        // The flyout: the speed as it is heard, the slider, the range's ends and back to 1×.
        var title = Ui.Text("Speed", 12.5, Palette.Label, FontWeights.SemiBold);
        value = Ui.Text("", 15, Palette.AccentText, FontWeights.SemiBold, mono: true);
        var head = new Grid();
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(value, 1);
        head.Children.Add(title);
        head.Children.Add(value);
        slider = new Slider
        {
            Minimum = OpenGrind.Session.LessonSpeed.Slowest, Maximum = OpenGrind.Session.LessonSpeed.Fastest,
            StepFrequency = OpenGrind.Session.LessonSpeed.Step, Value = model.LessonSpeed, Foreground = Palette.AccentColor,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        slider.ValueChanged += (_, e) => { if (Math.Abs(model.LessonSpeed - e.NewValue) > 1e-9) model.SetLessonSpeed(e.NewValue); };
        AutomationProperties.SetName(slider, "Lesson speed");
        normal = new PlainButton { Content = Ui.Text("Normal", 11.5, Palette.AccentText), HorizontalAlignment = HorizontalAlignment.Center };
        normal.Click += (_, _) => model.SetLessonSpeed(1);
        var ends = new Grid();
        ends.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        ends.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ends.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var low = Ui.Text(OpenGrind.Session.LessonSpeed.Label(OpenGrind.Session.LessonSpeed.Slowest), 11.5, Palette.Label3, mono: true);
        var high = Ui.Text(OpenGrind.Session.LessonSpeed.Label(OpenGrind.Session.LessonSpeed.Fastest), 11.5, Palette.Label3, mono: true);
        Grid.SetColumn(normal, 1);
        Grid.SetColumn(high, 2);
        ends.Children.Add(low);
        ends.Children.Add(normal);
        ends.Children.Add(high);
        var column = new StackPanel { Spacing = 10, Width = 240, Padding = new Thickness(14) };
        column.Children.Add(head);
        column.Children.Add(slider);
        column.Children.Add(ends);
        button.Flyout = new Flyout { Content = column, Placement = FlyoutPlacementMode.Top };
        Update();
    }

    /// The speed and whether the lesson is live, as the model has them now.
    public void Update()
    {
        var text = OpenGrind.Session.LessonSpeed.Label(model.LessonSpeed);
        label.Text = text;
        value.Text = text;
        if (Math.Abs(slider.Value - model.LessonSpeed) > 1e-9) slider.Value = model.LessonSpeed;
        normal.IsEnabled = model.LessonSpeed != 1;
        normal.Opacity = normal.IsEnabled ? 1 : 0.45;
        button.IsEnabled = model.IsLive;
        button.Opacity = button.IsEnabled ? 1 : 0.45;
        AutomationProperties.SetName(button, $"Lesson speed, {text}");
    }
}

/// The floating control dock: the microphone (or the reply field in typed modes) and captions, in one raised bar over the editor. Run is in the
/// tab row, as in Practice; End is in the room's top row. The microphone's controls are only for an interview that listens: a typed one has the
/// reply field alone.
public sealed partial class ControlDock : UserControl
{
    private readonly InterviewModel model;
    private readonly ContentPresenter input = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentPresenter captions = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentPresenter lessonControl = new() { VerticalAlignment = VerticalAlignment.Center };
    private string? lessonFor;
    private LessonSpeedControl? speedControl;
    private FrameworkElement? replyField;
    /// The reply field's own width, and the least it is narrowed to.
    private const double ReplyWidth = 300, ReplyNarrowest = 170;
    private PromptedField? reply;
    private string? microphoneFor;
    private bool? captionsFor;

    public ControlDock(InterviewModel model)
    {
        this.model = model;
        var row = Ui.Row(6, input, lessonControl, captions);
        var shape = new CornerRadius(14);
        var face = new Border
        {
            Padding = new Thickness(7), CornerRadius = shape, Background = Palette.Raised, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1),
            Child = new Border { CornerRadius = new CornerRadius(13), BorderBrush = Palette.Highlight, BorderThickness = new Thickness(0, 1, 0, 0), Margin = new Thickness(-6), Padding = new Thickness(6), Child = row },
        };
        var host = new Grid();
        var drop = new Rectangle { RadiusX = 14, RadiusY = 14, Fill = Palette.Raised };
        var shadow = new Grid { IsHitTestVisible = false };
        shadow.Children.Add(host);
        shadow.Children.Add(drop);
        Motion.Shadow(host, drop, () => Palette.WithAlpha(Palette.DropShadow.Color, 0.7), 24, 6);
        var layers = new Grid();
        layers.Children.Add(shadow);
        layers.Children.Add(face);
        Content = layers;
        IsTabStop = false;
        Draw();
        model.PropertyChanged += Changed;
        Unloaded += (_, _) => model.PropertyChanged -= Changed;
    }

    /// In a narrow editor the reply field takes what the dock's buttons leave, so a lesson's controls stay on screen.
    protected override Windows.Foundation.Size MeasureOverride(Windows.Foundation.Size availableSize)
    {
        if (replyField is { } field && input.Content == field && !double.IsInfinity(availableSize.Width))
        {
            var unlimited = new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity);
            // The bar's padding and border, the gaps between its parts, and a margin from the editor's edges.
            var others = 16.0 + 16;
            foreach (var part in new FrameworkElement[] { lessonControl, captions })
            {
                part.Measure(unlimited);
                if (part.DesiredSize.Width > 0) others += part.DesiredSize.Width + 6;
            }
            var width = Math.Clamp(availableSize.Width - others, ReplyNarrowest, ReplyWidth);
            if (Math.Abs(field.Width - width) > 0.5) field.Width = width;
        }
        return base.MeasureOverride(availableSize);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(InterviewModel.State):
            case nameof(InterviewModel.Snapshot):
            case nameof(InterviewModel.IsPausedByLearner):
            case nameof(InterviewModel.HandedOver):
            case nameof(InterviewModel.PreviewMode):
            case nameof(InterviewModel.ShowCaptions):
            case nameof(InterviewModel.LessonSpeed):
                Draw();
                break;
            case nameof(InterviewModel.Draft):
                if (reply is { } field && field.Box.Text != model.Draft) field.Box.Text = model.Draft;
                break;
        }
    }

    private void Draw()
    {
        if (model.UsesTypedInput)
        {
            // The one reply field for the room's life: drawn again it would lose what is typed and the keyboard.
            replyField ??= ReplyField();
            if (input.Content != replyField) input.Content = replyField;
            if (reply is { } field) field.IsEnabled = model.IsLive;
            microphoneFor = null;
        }
        else
        {
            var muted = model.State.IsMicrophoneMuted;
            var key = $"{muted}|{model.State.IsTalkingWhileMuted}|{model.IsLive}|{model.TalkKey}|{StateLine}|{Math.Round(model.MicrophoneLevel, 2)}";
            if (key != microphoneFor)
            {
                microphoneFor = key;
                input.Content = Microphone(muted);
            }
        }
        DrawLessonControl();
        // Without a voice the captions are the replies, so there is nothing to switch off.
        var showsCaptions = !model.ReadsReplies;
        bool? wanted = showsCaptions ? model.ShowCaptions : null;
        if (captionsFor == wanted && (captions.Content is not null) == showsCaptions) return;
        captionsFor = wanted;
        if (!showsCaptions)
        {
            captions.Content = null;
            return;
        }
        var divider = new Rectangle { Width = 1, Height = 22, Fill = Palette.Line2, Margin = new Thickness(3, 0, 3, 0), VerticalAlignment = VerticalAlignment.Center };
        var toggle = new IconButton("captions.bubble", "Captions", () => model.ShowCaptions = !model.ShowCaptions,
            help: model.ShowCaptions ? "Hide captions (Ctrl+Shift+C)" : "Show captions (Ctrl+Shift+C)", isOn: model.ShowCaptions, size: 36, iconSize: 15);
        captions.Content = Ui.Row(6, divider, toggle);
    }

    /// The room's one speed control, moved into `row` from the row it was in.
    private void AddSpeedControl(Panel row)
    {
        speedControl ??= new LessonSpeedControl(model);
        Rehost.Into(row, speedControl.View);
    }

    /// A walkthrough's Pause, which becomes Go on while the teacher is stopped: by Pause, by a hold, or, when the words are read, after each
    /// stretch.
    private void DrawLessonControl()
    {
        var state = (!model.WalksNow ? "none" : model.CanGoOn ? "goOn" : model.IsLive ? "pause" : "pauseOff") + (model.OffersYourTurn ? "+yourTurn" : "");
        speedControl?.Update();
        var key = state;
        if (key == lessonFor) return;
        lessonFor = key;
        var divider = new Rectangle { Width = 1, Height = 22, Fill = Palette.Line2, Margin = new Thickness(3, 0, 3, 0), VerticalAlignment = VerticalAlignment.Center };
        if (state.StartsWith("none", StringComparison.Ordinal))
        {
            // A Socratic lesson: the speed control alone.
            if (!model.HasLessonSpeed)
            {
                lessonControl.Content = null;
                return;
            }
            var speedRow = Ui.Row(6, divider);
            AddSpeedControl(speedRow);
            lessonControl.Content = speedRow;
            return;
        }
        FrameworkElement control;
        if (state.StartsWith("goOn", StringComparison.Ordinal))
        {
            var goOn = new OpenGrindButton(OpenGrindButton.Label("play.fill", "Go on", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            goOn.Click += (_, _) => model.GoOn();
            goOn.Help(model.UsesTypedInput ? "Go on (Enter with nothing typed)" : "Go on");
            control = goOn;
        }
        else
        {
            var pause = new IconButton("pause.fill", "Pause", () => model.PauseLesson(), help: $"Pause: {model.Setup.InterviewerName} stops until you go on", size: 36, iconSize: 14)
            {
                IsEnabled = state.StartsWith("pause+", StringComparison.Ordinal) || state == "pause",
            };
            control = pause;
        }
        var row = Ui.Row(6, divider, control);
        if (model.HasLessonSpeed) AddSpeedControl(row);
        if (model.OffersYourTurn)
        {
            // From the code step on: write it yourself, from the starter code, with Run on.
            var yourTurn = new OpenGrindButton(OpenGrindButton.Label("keyboard", "Your turn", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Center };
            yourTurn.Click += (_, _) => model.TakeYourTurn();
            yourTurn.Help("Write it yourself: the starter code comes back and Run comes on");
            row.Children.Add(yourTurn);
        }
        lessonControl.Content = row;
    }

    private FrameworkElement Microphone(bool muted)
    {
        var glyph = Ui.Image(muted ? "mic.slash.fill" : "mic.fill", 14, muted ? Palette.End : Palette.Label);
        glyph.FontWeight = FontWeights.Medium;
        var face = new Border
        {
            Width = 36, Height = 36, CornerRadius = new CornerRadius(9), Background = muted ? Palette.EndFill : Palette.Panel,
            BorderBrush = muted ? Palette.Faded(Palette.End, 0.25) : Palette.Line, BorderThickness = new Thickness(1), Child = glyph,
        };
        var mute = new PlainButton { Content = face, Width = 36, Height = 36, IsEnabled = model.IsLive, VerticalAlignment = VerticalAlignment.Center };
        mute.IsEnabledChanged += (_, _) => mute.Opacity = mute.IsEnabled ? 1 : 0.45;
        mute.Opacity = mute.IsEnabled ? 1 : 0.45;
        mute.Click += (_, _) => model.ToggleMute();
        mute.Help(muted ? "Unmute (Ctrl+M)" : "Mute (Ctrl+M)");
        AutomationProperties.SetName(mute, muted ? "Unmute microphone" : "Mute microphone");
        var row = Ui.Row(10, mute, Meter(model.MicrophoneLevel, Palette.AccentText));
        if (model.TalkKey is { } key)
        {
            row.Children.Add(new HoldToTalkControl(model, key));
        }
        else
        {
            // Talking while muted: the line says so, in the mute's colour, until they stop or unmute.
            var talkingWhileMuted = muted && model.State.IsTalkingWhileMuted;
            var state = Ui.Text(talkingWhileMuted ? "You're muted" : StateLine, 12.5, talkingWhileMuted ? Palette.End : Palette.Label, FontWeights.SemiBold);
            var word = Ui.Text(talkingWhileMuted ? "Unmute" : muted ? "Muted" : "Mute", 11, muted ? Palette.End : Palette.Label3);
            word.VerticalAlignment = VerticalAlignment.Center;
            var hint = new KeyHint("Ctrl+M", KeyHint.StyleKind.Plain, muted ? Palette.End : Palette.Label3) { VerticalAlignment = VerticalAlignment.Center };
            var block = Ui.Column(1, state, Ui.Row(5, word, hint));
            block.Width = 132;
            block.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(block);
        }
        return row;
    }

    /// Ten thin bars lit to the level, as the start sheet's meter (`LevelMeterBars`).
    private static FrameworkElement Meter(double level, SolidColorBrush color)
    {
        const int count = 10;
        var bars = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 2.5, Height = 22, VerticalAlignment = VerticalAlignment.Center };
        for (var index = 0; index < count; index++)
        {
            var threshold = (double)index / count;
            var lit = level > threshold;
            bars.Children.Add(new Rectangle
            {
                Width = 3, Height = lit ? 6 + 14 * Math.Min(1, (level - threshold) * 2 + 0.3) : 4, RadiusX = 1.5, RadiusY = 1.5,
                Fill = Palette.Faded(color, lit ? 0.85 : 0.18), VerticalAlignment = VerticalAlignment.Center,
            });
        }
        AutomationProperties.SetName(bars, "Microphone level");
        AutomationProperties.SetHelpText(bars, $"{(int)(level * 100)} percent");
        return bars;
    }

    private string StateLine
    {
        get
        {
            var name = model.Setup.InterviewerName;
            if (model.Snapshot.CandidateSpeaking) return $"{name} hears you";
            return model.Snapshot.Interviewer switch
            {
                InterviewerState.Speaking => $"{name} is speaking",
                InterviewerState.Thinking => $"{name} is thinking",
                _ => $"{name} is listening",
            };
        }
    }

    /// The reply box: Enter sends, Shift+Enter starts a new line; up to four lines before it scrolls.
    private FrameworkElement ReplyField()
    {
        var prompt = $"Reply to {model.Setup.InterviewerName}…";
        var field = new PromptedField(prompt, prompt, well: false) { VerticalAlignment = VerticalAlignment.Center };
        reply = field;
        var box = field.Box;
        box.AcceptsReturn = true;
        box.TextWrapping = TextWrapping.Wrap;
        box.MaxHeight = 4 * Math.Round(13 * 1.19) + 4;
        box.Text = model.Draft;
        box.IsEnabled = model.IsLive;
        box.TextChanged += (_, _) => model.Draft = box.Text;
        box.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != VirtualKey.Enter) return;
            var shift = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
            if (shift) return;
            e.Handled = true;
            // With nothing typed, Enter is Go on when the lesson waits for it.
            model.SubmitReply();
        };
        var hint = new KeyHint("Enter") { VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(field);
        Grid.SetColumn(hint, 1);
        row.Children.Add(hint);
        var well = new Border
        {
            Padding = new Thickness(12, 9, 8, 9), MinWidth = ReplyNarrowest, MaxWidth = ReplyWidth, Width = ReplyWidth, MinHeight = 36, CornerRadius = new CornerRadius(9),
            Background = Palette.Panel, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = row, VerticalAlignment = VerticalAlignment.Center,
        };
        box.GotFocus += (_, _) => { well.BorderBrush = Palette.AccentColor; well.BorderThickness = new Thickness(1.5); };
        box.LostFocus += (_, _) => { well.BorderBrush = Palette.Line; well.BorderThickness = new Thickness(1); };
        return well;
    }
}

/// "End the interview?", and what happens to the report. Enter does nothing here: ending can't be undone, so it takes a click.
public sealed partial class EndConfirmation : UserControl
{
    public EndConfirmation(string message, bool learn, Action end, Action keepGoing)
    {
        var title = Ui.Text(learn ? "End the session?" : "End the interview?", 15, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.2, 15);
        var words = Ui.Text(message, 12.5, Palette.Label2);
        words.TextWrapping = TextWrapping.Wrap;
        var stay = new OpenGrindButton(OpenGrindButton.Words("Keep going"));
        stay.Click += (_, _) => keepGoing();
        var stop = new OpenGrindButton(OpenGrindButton.Words("End", OpenGrindButton.Kind.Danger), OpenGrindButton.Kind.Danger);
        stop.Click += (_, _) => end();
        var buttons = Ui.Row(8, stay, stop);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        var column = Ui.Column(12, title, words, buttons);
        column.Padding = new Thickness(18);
        column.Width = 300;
        Content = column;
        IsTabStop = false;
        // Esc is Keep going.
        KeyDown += (_, e) =>
        {
            if (e.Key != VirtualKey.Escape) return;
            e.Handled = true;
            keepGoing();
        };
        Loaded += (_, _) => stay.Focus(FocusState.Programmatic);
    }
}
