using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class RoomChromeTests : IDisposable
{
    private readonly string tempDir;

    public RoomChromeTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-t2-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static void ForceLayout(Window window, Control root, double width, double height)
    {
        window.Width = width;
        window.Height = height;
        Dispatcher.UIThread.RunJobs();
        root.UpdateLayout();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static ProblemDossier SampleProblem() => new(
        id: "two-sum",
        title: "Two Sum",
        difficulty: Difficulty.Easy,
        topics: ["arrays/hash"],
        statement: "Find two numbers that add up to `target`.",
        examples: [new Example("nums = [2, 7, 11, 15], target = 9", "[0, 1]")],
        constraints: ["2 <= nums.length <= 10^4"],
        signature: new Signature.Function(new FunctionSignature(
            "two_sum",
            [
                new OpenGrind.Core.Param("nums", new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())),
                new OpenGrind.Core.Param("target", new OpenGrind.Core.ValueType.Int()),
            ],
            new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
        clarifications: [],
        solutionLadder: [],
        wrongApproaches: [],
        hints: [new Hint(1, "stuck", "Store seen numbers in a hash map.")],
        tests:
        [
            new TestCase(
                "ex1",
                [new JSONValue.Array([new JSONValue.Int(2), new JSONValue.Int(7)]), new JSONValue.Int(9)],
                new JSONValue.Array([new JSONValue.Int(0), new JSONValue.Int(1)]),
                TestCase.CategoryType.Basic,
                true),
        ],
        followUps: [],
        timePlan: TimePlan.Standard45,
        rubric: [],
        neverReveal: [],
        vocabulary: [],
        interviewerNotes: "",
        provenance: "test fixture");

    [Fact]
    public void EditorPanelBody_KeepsBoardAndCodeMountedAcrossTabsAndSplits()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var panelState = new EditorPanelState();
            var board = new BoardController(new BoardConfiguration { AppIsDark = false, ColorTheme = ColorTheme.Default });
            var code = new Border { Child = Ui.Text("code", 13, Palette.Label) };
            var body = new EditorPanelBody(panelState, board, code);
            var window = HeadlessFixture.Mount(body, width: 1000, height: 600);
            try
            {
                body.Update(PanelLayout.Tabs, 0);
                ForceLayout(window, body, 1000, 600);
                Assert.True(code.IsVisible);
                Assert.False(panelState.BoardVisible);
                var boardView = body.Children.OfType<BoardWebView>().Single();
                Assert.False(boardView.IsVisible);

                panelState.Shown = PanelPane.Board;
                ForceLayout(window, body, 1000, 600);
                Assert.True(panelState.BoardVisible);
                Assert.True(boardView.IsVisible);
                Assert.False(code.IsVisible);
                Assert.Contains(code, body.Children);
                Assert.Contains(boardView, body.Children);

                body.Update(PanelLayout.SideBySide, 0);
                ForceLayout(window, body, 1000, 600);
                Assert.True(code.IsVisible);
                Assert.True(boardView.IsVisible);
                Assert.True(panelState.BoardVisible);
                Assert.True(code.Width > 100 && boardView.Width > 100);
            }
            finally
            {
                board.TearDown();
                window.Close();
            }
        });
    }

    [Fact]
    public void RoomColumns_SupportsReadingToggleAloneModeAndSideStrip()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var statement = new Border { Child = Ui.Text("statement", 13, Palette.Label) };
            var editor = new Border { Child = Ui.Text("editor", 13, Palette.Label) };
            var stripFlags = new List<bool>();
            var cols = new RoomColumns(
                app,
                statement,
                editor,
                showStatement: true,
                side: strip => { stripFlags.Add(strip); return Ui.Text(strip ? "strip" : "full", 12, Palette.Label); },
                showSide: true,
                sideName: "Sam",
                sideCanBeStrip: true);
            var window = HeadlessFixture.Mount(cols, width: 1400, height: 800);
            try
            {
                ForceLayout(window, cols, 1400, 800);
                var baseWidth = cols.ColumnDefinitions[0].Width.Value;
                Assert.True(baseWidth >= RoomColumnLayout.StatementMin);
                Assert.Contains(false, stripFlags);

                cols.Layout.Reading = true;
                ForceLayout(window, cols, 1400, 800);
                Assert.True(cols.ColumnDefinitions[0].Width.Value > baseWidth);

                cols.Layout.Alone = true;
                ForceLayout(window, cols, 1400, 800);
                Assert.Equal(0, editor.Opacity);
                Assert.False(editor.IsHitTestVisible);
                Assert.Equal(cols.ColumnDefinitions.Count, Grid.GetColumnSpan(statement));

                cols.Layout.Alone = false;
                cols.ShowStatement = false;
                ForceLayout(window, cols, 1400, 800);
                Assert.False(statement.IsVisible);
                Assert.Equal(1, editor.Opacity);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void AutocompleteSwitch_And_EditorStatus_UpdateCursorSavedAndSetting()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            Assert.False(app.Settings.Editor.Autocomplete);
            var status = new EditorStatus(app, (12, 4), saved: true);
            var window = HeadlessFixture.Mount(status, width: 600, height: 40);
            try
            {
                ForceLayout(window, status, 600, 40);
                var texts = status.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Ln 12, Col 4", texts);
                Assert.Contains("Saved", texts);

                status.Update((19, 8), saved: false);
                ForceLayout(window, status, 600, 40);
                Assert.Contains(status.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Ln 19, Col 8");

                var toggleButton = status.GetVisualDescendants().OfType<AutocompleteSwitch>().Single()
                    .GetVisualDescendants().OfType<PlainButton>().Single();
                toggleButton.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                Assert.True(app.Settings.Editor.Autocomplete);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void ResultsStrip_RendersTestsVerdictErrorLinksAndSolveCard_AndTogglesCollapse()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            var problem = SampleProblem();
            var host = new Grid { Width = 800, Height = 600 };
            var room = new ResultsRoom(() => 600, () => 200, [host]);

            var clickedLines = new List<int>();
            var runResult = new RunResult(
                RunResult.StatusType.Failed,
                CodeLanguage.Python,
                [
                    new CaseResult(
                        "ex1",
                        passed: false,
                        visible: true,
                        args: [new JSONValue.Array([new JSONValue.Int(2), new JSONValue.Int(7)]), new JSONValue.Int(9)],
                        expected: new JSONValue.Array([new JSONValue.Int(0), new JSONValue.Int(1)]),
                        actual: new JSONValue.Array([new JSONValue.Int(1), new JSONValue.Int(0)]),
                        stdout: "",
                        error: "Line 4: mismatch",
                        timeMs: 12,
                        outcome: CaseResult.OutcomeType.Wrong),
                ],
                message: "Line 4: mismatch",
                wallTimeMs: 42);
            var failed = new RunSummary(runResult, problem.Signature);

            var choices = new ResultsStrip.Choices();
            var strip = new ResultsStrip(
                new ResultsStrip.Inputs
                {
                    Summary = failed,
                    Cases = TestCaseInput.Examples(problem),
                    ProblemSignature = problem.Signature,
                    Links = new ResultsStrip.LineLinks(_ => true, l => clickedLines.Add(l.Line)),
                },
                app.Defaults,
                room,
                choices);
            host.Children.Add(strip);
            var window = HeadlessFixture.Mount(host, width: 800, height: 600);
            try
            {
                ForceLayout(window, host, 800, 600);
                var texts = strip.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Wrong answer", texts);
                Assert.Contains("Case 1", texts);

                ResultsPanel.SetCollapsed(app.Defaults, true);
                Assert.True(ResultsPanel.Collapsed(app.Defaults));
                ResultsPanel.ToggleCollapsed(app.Defaults);
                Assert.False(ResultsPanel.Collapsed(app.Defaults));

                var card = new SolveCard(
                    "Accepted",
                    SolveMoment.Facts(1, 180, 0, false, false, []),
                    new SolveListProgress("Blind 75", 1, 75, "solved"),
                    "Hash Maps",
                    "Next: LRU Cache",
                    true,
                    "Finish",
                    false);
                var solveView = new SolveCardView(card, animates: false, isOpening: false, () => { }, () => { }, () => { });
                host.Children.Add(solveView);
                ForceLayout(window, host, 800, 600);
                var cardTexts = solveView.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains(cardTexts, t => t.Contains("Solved on your 1st run", StringComparison.Ordinal));
                Assert.Contains("Blind 75", cardTexts);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void RoomTopRow_And_RoomBackLink_KeepClearOfCaptionArea()
    {
        HeadlessFixture.OnUi(() =>
        {
            var saved = CaptionArea.ButtonsWidth;
            CaptionArea.Measured(138);
            try
            {
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                app.EnterPractice(SampleProblem(), CodeLanguage.Python, isRandom: false);
                var back = new RoomBackLink(app);
                var trailing = new OpenGrindButton(OpenGrindButton.Words("Finish", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
                TopRow.Register(trailing);
                var topRow = new RoomTopRow(back, new RoomTitle(CodeLanguage.Python), trailing);
                var window = HeadlessFixture.Mount(topRow, width: 1200, height: 52);
                try
                {
                    ForceLayout(window, topRow, 1200, 52);
                    var overlaps = CaptionArea.Overlaps(topRow);
                    Assert.Empty(overlaps);
                }
                finally
                {
                    app.LeavePractice();
                    window.Close();
                }
            }
            finally { CaptionArea.Measured(saved); }
        });
    }

    [Fact]
    public void StatementPane_ShowsDifficultyReadToggleAndProgressiveHints()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            app.EnterPractice(SampleProblem(), CodeLanguage.Python, isRandom: false);
            var layout = new RoomLayoutState();
            var pane = new StatementPane(app.Practice!, app, layout);
            var window = HeadlessFixture.Mount(pane, width: 460, height: 700);
            try
            {
                ForceLayout(window, pane, 460, 700);
                var read = pane.GetVisualDescendants().OfType<ReadToggle>().Single();
                var readBtn = read.GetVisualDescendants().OfType<PlainButton>().Single();
                Assert.False(layout.Reading);
                readBtn.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
                Assert.True(layout.Reading);

                Assert.Empty(app.Practice!.HintsShown);
                app.Practice.RevealNextHint();
                ForceLayout(window, pane, 460, 700);
                Assert.Single(app.Practice.HintsShown);
                var texts = pane.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains(texts, t => t.Contains("Every hint shown", StringComparison.Ordinal));
            }
            finally
            {
                app.LeavePractice();
                window.Close();
            }
        });
    }

    [Fact]
    public void PanelTabs_PanelLayoutControl_And_LanguageSwitchBar_RenderAndCycleLayout()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir);
            app.EnterPractice(SampleProblem(), CodeLanguage.Python, isRandom: false);
            var practice = app.Practice!;
            var space = new Grid { Width = 1000, Height = 600 };
            var tabs = new PanelTabs(practice, practice, app.Toolchains, PanelLayout.Tabs, space);
            var layoutControl = new PanelLayoutControl(PanelLayout.Stacked);
            practice.Drafts.AskToStartOver(CodeLanguage.Java);
            var switchBar = new LanguageSwitchBar(practice);
            space.Children.Add(Ui.Column(8, tabs, layoutControl, switchBar));
            var window = HeadlessFixture.Mount(space, width: 1000, height: 600);
            try
            {
                ForceLayout(window, space, 1000, 600);
                var texts = space.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
                Assert.Contains("Board", texts);

                var initial = EditorPanelCommands.LayoutSetting;
                EditorPanelCommands.CycleLayout();
                Assert.NotEqual(initial, EditorPanelCommands.LayoutSetting);
                EditorPanelCommands.SetLayout(PanelLayout.Tabs);
            }
            finally
            {
                app.LeavePractice();
                window.Close();
            }
        });
    }
}
