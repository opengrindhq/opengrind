using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class PracticeRoomTests : IDisposable
{
    private readonly string tempDir;

    public PracticeRoomTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m3-t4-{Guid.NewGuid():N}");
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

    private static ProblemDossier SampleDsa(string id = "two-sum") => new(
        id: id,
        title: "Two Sum",
        difficulty: Difficulty.Easy,
        topics: ["arrays/hash"],
        statement: "Given an array of integers `nums` and an integer `target`, return indices of the two numbers that add up to `target`.",
        examples: [new Example("nums = [2,7,11,15], target = 9", "[0,1]", "2 + 7 == 9")],
        constraints: ["2 <= nums.length <= 10^4"],
        signature: new Signature.Function(new FunctionSignature(
            "two_sum",
            [new Param("nums", new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())), new Param("target", new OpenGrind.Core.ValueType.Int())],
            new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
        clarifications: [],
        solutionLadder: [new SolutionStep("s1", "Hash map", "Track complements in one pass.", "O(n)", "O(n)", true, "Complement lookup.", "def two_sum(nums, target):\n    return [0, 1]\n", [])],
        wrongApproaches: [],
        hints: [new Hint(1, "stuck", "Store seen numbers in a hash map.")],
        tests: [new TestCase("t1", [new JSONValue.Array([new JSONValue.Int(2), new JSONValue.Int(7)]), new JSONValue.Int(9)], new JSONValue.Array([new JSONValue.Int(0), new JSONValue.Int(1)]), TestCase.CategoryType.Basic, visible: true)],
        followUps: [],
        timePlan: TimePlan.Standard45,
        rubric: [],
        neverReveal: [],
        vocabulary: [],
        interviewerNotes: "",
        provenance: "test");

    private static ProblemDossier SampleSql() => new(
        id: "second-highest-salary",
        title: "Second Highest Salary",
        difficulty: Difficulty.Medium,
        topics: ["sql"],
        statement: "Write a SQL query to report the second highest salary.",
        examples: [],
        constraints: [],
        signature: new Signature.Function(new FunctionSignature("query", [], new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
        clarifications: [],
        solutionLadder: [],
        wrongApproaches: [],
        hints: [],
        tests: [],
        followUps: [],
        timePlan: TimePlan.Standard45,
        rubric: [],
        neverReveal: [],
        vocabulary: [],
        interviewerNotes: "",
        provenance: "test")
    {
        Sql = new SQLTask("CREATE TABLE Employee (id INT, salary INT);", ["SecondHighestSalary"], ordered: false),
    };

    private static ProblemDossier SampleBuildDossier()
    {
        var s1 = new BuildStage("s1", "Core store", "Support basic key-value put and get.");
        var s2 = new BuildStage("s2", "TTL expiry", "Expire keys after a TTL.");
        var designSig = new DesignSignature(
            "Cache",
            [],
            [
                new DesignSignature.Method("put", [new Param("key", new OpenGrind.Core.ValueType.String()), new Param("value", new OpenGrind.Core.ValueType.String())], new OpenGrind.Core.ValueType.Void()),
                new DesignSignature.Method("get", [new Param("key", new OpenGrind.Core.ValueType.String())], new OpenGrind.Core.ValueType.String()),
                new DesignSignature.Method("put_ttl", [new Param("key", new OpenGrind.Core.ValueType.String()), new Param("value", new OpenGrind.Core.ValueType.String()), new Param("ttl", new OpenGrind.Core.ValueType.Int())], new OpenGrind.Core.ValueType.Void()),
            ]);
        var blueprint = new BuildBlueprint(
            formats: [BuildFormat.Implementation, BuildFormat.MachineCoding, BuildFormat.Classic],
            scenario: new BuildScenario("Design an in-memory cache with optional expiry.", "Build a thread-safe in-memory key-value cache."),
            requirements:
            [
                new BuildRequirement("r1", "s1", "Support key-value storage.", "", "", volunteer: true),
                new BuildRequirement("r2", "s2", "Expire keys after a TTL.", "How should expired entries be evicted?", "Lazy eviction on read is fine.", volunteer: false),
            ],
            stages: [s1, s2],
            twists: [new BuildTwist("tw1", "Now support atomic compare-and-swap.", ["Explain locking or versioning"])],
            design: new BuildDesign("Hash map storing value and expiry timestamp."),
            methodStages: new Dictionary<string, string> { ["put"] = "s1", ["get"] = "s1", ["put_ttl"] = "s2" },
            methodNotes: new Dictionary<string, string> { ["put"] = "Insert a value", ["get"] = "Fetch a value", ["put_ttl"] = "Insert with TTL" });

        return new ProblemDossier(
            id: "build-cache",
            title: "In-Memory Cache",
            difficulty: Difficulty.Medium,
            topics: ["lld"],
            statement: "Build an in-memory cache.",
            examples: [],
            constraints: [],
            signature: new Signature.Design(designSig),
            clarifications: [],
            solutionLadder: [],
            wrongApproaches: [],
            hints: [new Hint(1, "stuck", "Keep a dictionary mapping key to (value, expires_at).")],
            tests: [],
            followUps: [],
            timePlan: TimePlan.Standard45,
            rubric: [],
            neverReveal: [],
            vocabulary: [],
            interviewerNotes: "",
            provenance: "test")
        {
            Build = blueprint,
        };
    }

    private static IEnumerable<TextBlock> AllText(Control root) => root.GetVisualDescendants().OfType<TextBlock>();
    private static IEnumerable<Button> AllButtons(Control root) => root.GetVisualDescendants().OfType<Button>();

    [Fact]
    public void PracticeScreen_DsaRendersStatementEditorTopRowAndNoCaptionOverlap()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            var prevCaption = CaptionArea.ButtonsWidth;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                CaptionArea.Measured(138);
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var model = new PracticeModel(SampleDsa(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store);
                app.ShowPractice(model);

                var rootView = new RootView(app);
                var win = HeadlessFixture.Mount(rootView, width: 1512, height: 945);
                try
                {
                    ForceLayout(win, rootView, 1512, 945);

                    Assert.NotNull(rootView.GetVisualDescendants().OfType<PracticeScreen>().FirstOrDefault());
                    Assert.NotNull(rootView.GetVisualDescendants().OfType<StatementPane>().FirstOrDefault());
                    Assert.NotNull(rootView.GetVisualDescendants().OfType<PracticeEditorArea>().FirstOrDefault());
                    Assert.NotNull(rootView.GetVisualDescendants().OfType<RoomBackLink>().FirstOrDefault());
                    Assert.NotNull(rootView.GetVisualDescendants().OfType<RunButton>().FirstOrDefault());
                    Assert.Contains(AllText(rootView), t => t.Text == "Finish practice");
                    Assert.False(rootView.Screen.IsEffectivelyVisible);

                    Assert.Empty(CaptionArea.Overlaps(rootView));

                    ForceLayout(win, rootView, 1100, 700);
                    Assert.Empty(CaptionArea.Overlaps(rootView));

                    app.BackFromRoom();
                    ForceLayout(win, rootView, 1100, 700);
                    Assert.Null(app.Practice);
                    Assert.True(rootView.Screen.IsEffectivelyVisible);
                }
                finally { win.Close(); }
            }
            finally
            {
                WebPage.UseEmbeddedBrowser = prevBrowser;
                CaptionArea.Measured(prevCaption);
            }
        });
    }

    [Fact]
    public void PracticeScreen_SqlRendersCleanly()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var model = new PracticeModel(SampleSql(), CodeLanguage.Sql, false, app.Settings, app.Runner, app.Store);
                var screen = new PracticeScreen(model, app);
                var win = HeadlessFixture.Mount(screen, width: 1280, height: 800);
                try
                {
                    ForceLayout(win, screen, 1280, 800);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<StatementPane>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<RunButton>().FirstOrDefault());
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void BuildStatementPane_ImplementationStageRailAndClassicRevealsWork()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var implModel = new PracticeModel(SampleBuildDossier(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store,
                    buildFormat: BuildFormat.Implementation);
                var implPane = new StatementPane(implModel, app, new RoomLayoutState());
                var win = HeadlessFixture.Mount(implPane, width: 600, height: 800);
                try
                {
                    ForceLayout(win, implPane, 600, 800);
                    Assert.NotNull(implPane.GetVisualDescendants().OfType<BuildStatementPane>().FirstOrDefault());
                    Assert.Contains(AllText(implPane), t => t.Text == "Stage 1 of 2");
                    Assert.Contains(AllText(implPane), t => t.Text == "Skip this stage");
                }
                finally { win.Close(); }

                var classicModel = new PracticeModel(SampleBuildDossier(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store,
                    buildFormat: BuildFormat.Classic);
                var classicPane = new StatementPane(classicModel, app, new RoomLayoutState());
                var win2 = HeadlessFixture.Mount(classicPane, width: 600, height: 800);
                try
                {
                    ForceLayout(win2, classicPane, 600, 800);
                    Assert.Contains(AllText(classicPane), t => t.Text?.Contains("in-memory cache") == true);
                    var nextBtn = AllButtons(classicPane).First(b => AllText(b).Any(t => t.Text == "Next requirement"));
                    nextBtn.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    ForceLayout(win2, classicPane, 600, 800);
                    Assert.Equal(1, classicModel.Build!.Revealed);
                    Assert.Contains(AllText(classicPane), t => t.Text == "Next twist");
                }
                finally { win2.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void BuildCodePane_FileTreeTabsCreateAndRevertQuestionWork()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var model = new PracticeModel(SampleBuildDossier(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store,
                    buildFormat: BuildFormat.Implementation);
                var pane = new BuildCodePane(model, model.Build, app);
                var win = HeadlessFixture.Mount(pane, width: 900, height: 700);
                try
                {
                    ForceLayout(win, pane, 900, 700);
                    Assert.NotNull(pane.GetVisualDescendants().OfType<BuildFileTree>().FirstOrDefault());
                    Assert.Contains(AllText(pane), t => t.Text == model.ProjectFiles!.Entry);

                    var refused = model.CreateFile("helper.py", null);
                    Assert.Null(refused);
                    ForceLayout(win, pane, 900, 700);
                    Assert.Contains(AllText(pane), t => t.Text == "helper.py");

                    Assert.Equal("c.py", BuildFileTab.Name("a/b/c.py"));
                    var changed = new RevertQuestion("src/cache.py", ProjectChanges.File.StatusType.Changed);
                    Assert.Equal("Revert cache.py?", changed.Title);
                    Assert.Equal("Revert", changed.Action);
                    var added = new RevertQuestion("src/new.py", ProjectChanges.File.StatusType.Added);
                    Assert.Equal("Delete new.py?", added.Title);
                    var removed = new RevertQuestion("src/old.py", ProjectChanges.File.StatusType.Removed);
                    Assert.Equal("Bring back old.py?", removed.Title);
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void AssessmentRunViews_Part1CountdownBetweenCardAndPart2Transition()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var clock = new FakeClock();
                var run = new AssessmentRun(CodeLanguage.Python, clock);
                run.Begin();

                var model = new PracticeModel(SampleDsa(), CodeLanguage.Python, false, app.Settings, app.Runner, app.Store, assessment: run);
                var screen = new PracticeScreen(model, app);
                var win = HeadlessFixture.Mount(screen, width: 1280, height: 800);
                try
                {
                    ForceLayout(win, screen, 1280, 800);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<AssessmentRunControls>().FirstOrDefault());
                    Assert.NotNull(screen.GetVisualDescendants().OfType<AssessmentCountdown>().FirstOrDefault());
                    Assert.Contains(AllText(screen), t => t.Text == "Submit part 1");
                    Assert.Contains(AllText(screen), t => t.Text == "45:00 left");

                    run.SubmitPart1().GetAwaiter().GetResult();
                    ForceLayout(win, screen, 1280, 800);

                    Assert.Equal(AssessmentRun.StageType.Between, run.Stage);
                    Assert.NotNull(screen.GetVisualDescendants().OfType<AssessmentBetweenCard>().FirstOrDefault());
                    Assert.Contains(AllText(screen), t => t.Text == AssessmentBetweenCard.TitleText);

                    run.StartPart2();
                    ForceLayout(win, screen, 1280, 800);
                    Assert.Equal(AssessmentRun.StageType.Part2, run.Stage);
                    Assert.Contains(AllText(screen), t => t.Text == "End assessment");
                    Assert.Contains(AllText(screen), t => t.Text == "1:00:00 left");

                    run.Stop();
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void PracticeAttemptView_FactsTilesVerdictAndRender()
    {
        HeadlessFixture.OnUi(() =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var app = TestCatalog.CreateAppWithCatalog(tempDir);
                var now = DateTimeOffset.UtcNow;
                var record = new SessionRecord(
                    sessionID: Guid.NewGuid(),
                    startedAt: now.AddMinutes(-12),
                    problem: new SessionProblem("two-sum", "Two Sum", Difficulty.Easy),
                    isRandom: false,
                    language: CodeLanguage.Python,
                    durationMinutes: 30,
                    strictness: Strictness.Standard,
                    mode: IOMode.Text,
                    interviewerName: "Sam",
                    candidateName: null,
                    settings: app.Settings,
                    voiceUsed: null)
                {
                    Kind = SessionKind.Practice,
                };
                var runResult = new RunResult(
                    RunResult.StatusType.Passed,
                    CodeLanguage.Python,
                    [
                        new CaseResult("e1", true, true, [new JSONValue.Int(1)], new JSONValue.Int(1), new JSONValue.Int(1)),
                        new CaseResult("e2", true, true, [new JSONValue.Int(2)], new JSONValue.Int(2), new JSONValue.Int(2)),
                        new CaseResult("h1", true, false, [new JSONValue.Int(3)], new JSONValue.Int(3), new JSONValue.Int(3)),
                    ],
                    wallTimeMs: 42);
                var tally = new PracticeRunTally(runResult, 700);
                var outcome = new PracticeOutcome(
                    endedAt: now,
                    timeTaken: 720,
                    timerUsed: false,
                    targetMinutes: 30,
                    lastRun: tally,
                    lastSubmit: null,
                    runs: 2,
                    submits: 0,
                    finalCode: "def two_sum(nums, target):\n    return [0, 1]\n",
                    hintsRevealed: [new PracticeHint(1, "Use a hash map.", 180)],
                    solutionShown: false,
                    solutionShownAt: null,
                    continuedFrom: null);
                var dir = app.Store.SavePractice(record, outcome);
                app.ReloadHistory();
                var savedId = Path.GetFileName(dir.Url);

                var facts = PracticeAttemptView.Facts(record, outcome, "Python", reviewed: false);
                Assert.Contains("Python", facts);
                Assert.Equal("examples 2/2 · hidden 1/1", PracticeFacts.TestsDetail(outcome));
                Assert.Equal("Solved", PracticeTiles.Headline(outcome));

                var view = new PracticeAttemptView(app, savedId);
                var win = HeadlessFixture.Mount(view, width: 1100, height: 800);
                try
                {
                    ForceLayout(win, view, 1100, 800);
                    var deadline = DateTime.UtcNow.AddSeconds(3);
                    while (DateTime.UtcNow < deadline && !AllText(view).Any(t => t.Text == "Solved"))
                    {
                        Dispatcher.UIThread.RunJobs();
                        Thread.Sleep(15);
                    }
                    ForceLayout(win, view, 1100, 800);

                    Assert.Contains(AllText(view), t => t.Text == "Solved");
                    Assert.Contains(AllText(view), t => t.Text == "Two Sum");
                    Assert.Contains(AllText(view), t => t.Text?.Contains("examples 2/2") == true);

                    var unjudged = new CodebaseAttempt("cb-1", CodebaseFormat.OnYourOwn, CodeLanguage.Python,
                        new BuildProject(CodeLanguage.Python, new Dictionary<string, string> { ["main.py"] = "" }, "main.py"),
                        [], [], new Dictionary<string, string>(), [], [], null, null, null, null, 0);
                    Assert.Single(CodebaseVerdictSection.Lines(unjudged));
                }
                finally { win.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    private sealed class FakeClock : IInterviewClock
    {
        public double Now { get; set; }
        public Task Sleep(double until, CancellationToken cancel) => Task.Delay(Timeout.Infinite, cancel);
    }
}
