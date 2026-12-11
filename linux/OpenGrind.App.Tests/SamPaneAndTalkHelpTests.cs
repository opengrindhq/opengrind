using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SamPaneAndTalkHelpTests : IDisposable
{
    private readonly string tempDir;

    public SamPaneAndTalkHelpTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m4-t4-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        DemoFailures.Scenario = DemoFailures.ScenarioType.None;
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static ProblemDossier SimpleDossier() => new(
        id: "two-sum",
        title: "Two Sum",
        difficulty: Difficulty.Easy,
        topics: ["arrays/hash"],
        statement: "Given an array of integers nums and an integer target, return indices of the two numbers that add up to target.",
        examples: [new Example("nums = [2, 7, 11, 15], target = 9", "[0, 1]")],
        constraints: ["2 <= nums.length <= 10^4"],
        signature: new Signature.Function(new FunctionSignature(
            "two_sum",
            [new Param("nums", new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int())), new Param("target", new OpenGrind.Core.ValueType.Int())],
            new OpenGrind.Core.ValueType.List(new OpenGrind.Core.ValueType.Int()))),
        clarifications: [],
        solutionLadder: [new SolutionStep("s1", "Hash map", "Store seen complements.", "O(n)", "O(n)", true, "One-pass lookup.", "def two_sum(nums, target):\n    return [0, 1]\n", [])],
        wrongApproaches: [],
        hints: [new Hint(1, "stuck", "Track seen numbers in a hash map.")],
        tests: [new TestCase("ex1", [new JSONValue.Array([new JSONValue.Int(2), new JSONValue.Int(7)]), new JSONValue.Int(9)], new JSONValue.Array([new JSONValue.Int(0), new JSONValue.Int(1)]), TestCase.CategoryType.Basic, visible: true)],
        followUps: [],
        timePlan: TimePlan.Standard45,
        rubric: [],
        neverReveal: [],
        vocabulary: [],
        interviewerNotes: "",
        provenance: "test");

    private async Task<(AppModel App, InterviewModel Model)> StartModelAsync(
        SessionKind kind = SessionKind.Interview, TeachingStyle teaching = TeachingStyle.Socratic)
    {
        var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
        var setup = new InterviewSetup(
            SimpleDossier(),
            language: CodeLanguage.Python,
            durationMinutes: 45,
            strictness: Strictness.Standard,
            mode: IOMode.Text,
            isRandom: false,
            interviewerName: "Sam",
            candidateName: null,
            kind: kind)
        {
            Teaching = teaching,
        };
        var services = app.LiveServices(setup);
        var session = new InterviewSession(setup, app.Settings, services);
        await session.Prepare();
        await session.Start();
        var model = new InterviewModel(session, session.State, app.Settings, isDemo: true, app.Store);
        return (app, model);
    }

    [Fact]
    public async Task SamPane_And_SamStrip_RenderInterviewClockTranscriptAndToggleCleanly()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (_, model) = await StartModelAsync(SessionKind.Interview);
                try
                {
                    var pane = new SamPane(model);
                    var strip = new SamStrip(model);
                    var host = Ui.Row(8, pane, strip);
                    var win = HeadlessFixture.Mount(host, width: 640, height: 760);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        host.UpdateLayout();

                        Assert.NotNull(pane.GetVisualDescendants().OfType<ClockView>().FirstOrDefault());
                        Assert.NotNull(pane.GetVisualDescendants().OfType<InterviewerTile>().FirstOrDefault());
                        Assert.NotNull(pane.GetVisualDescendants().OfType<TranscriptView>().FirstOrDefault());
                        Assert.NotNull(strip.GetVisualDescendants().OfType<SamOrb>().FirstOrDefault());

                        Assert.True(pane.IsTranscriptShown);
                        pane.ToggleTranscript();
                        Dispatcher.UIThread.RunJobs();
                        Assert.False(pane.IsTranscriptShown);
                        Assert.Equal("false", model.Defaults.Get(RoomDefaults.ShowTranscriptKey));
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task SamPane_LearnMode_RendersLearnProgressViewAndStepList()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (_, model) = await StartModelAsync(SessionKind.Learn, TeachingStyle.Socratic);
                try
                {
                    var pane = new SamPane(model);
                    var win = HeadlessFixture.Mount(pane, width: 340, height: 760);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        pane.UpdateLayout();

                        Assert.Null(pane.GetVisualDescendants().OfType<ClockView>().FirstOrDefault());
                        Assert.NotNull(pane.GetVisualDescendants().OfType<LearnProgressView>().FirstOrDefault());

                        // Direct check of LessonStepList UI control.
                        int? picked = null;
                        var steps = new LessonStepList(
                            new LessonProgress(["Understand the goal", "Trace hash map lookup", "Write the loop"], 1, waitingForGoOn: false),
                            enabled: true,
                            pick: i => picked = i);
                        var listWin = HeadlessFixture.Mount(steps, width: 280, height: 220);
                        try
                        {
                            Dispatcher.UIThread.RunJobs();
                            Assert.Contains(steps.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Trace hash map lookup");
                        }
                        finally { listWin.Close(); }
                        Assert.Null(picked);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task TalkHelpArea_RendersCardHelpRevealAndMarksAndStoryHelp()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, model) = await StartModelAsync(SessionKind.Learn);
                try
                {
                    var card = new OpenGrind.Session.Card("c-1", "Consistent Hash Ring", "What is a consistent hash ring?", "A hash ring maps keys and nodes onto a circle.", ["- Minimizes key movement on resize"], "test", Difficulty.Medium);
                    var cardHelp = new CardHelp(card, revealed: false, app);
                    var area = new TalkHelpArea(new TalkPlace.Card(cardHelp), model);
                    var win = HeadlessFixture.Mount(area, width: 820, height: 680);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        area.UpdateLayout();

                        Assert.NotNull(area.GetVisualDescendants().OfType<ControlDock>().FirstOrDefault());
                        Assert.Null(area.GetVisualDescendants().OfType<CardMarkRow>().FirstOrDefault());

                        cardHelp.Reveal();
                        Dispatcher.UIThread.RunJobs();
                        area.UpdateLayout();

                        Assert.NotNull(area.GetVisualDescendants().OfType<CardKeyPoints>().FirstOrDefault());
                        Assert.NotNull(area.GetVisualDescendants().OfType<CardMarkRow>().FirstOrDefault());
                    }
                    finally { win.Close(); }

                    var storyQuestion = new StoryQuestion("s-1", "Tell me about a time you resolved a production incident.", "Ownership", ["Context", "Action", "Outcome"], [], [], Difficulty.Medium);
                    var storyHelp = new StoryHelp(storyQuestion, app.Rooms, app);
                    var storyArea = new TalkHelpArea(new TalkPlace.Story(storyHelp), model);
                    var storyWin = HeadlessFixture.Mount(storyArea, width: 820, height: 680);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        storyArea.UpdateLayout();
                        Assert.NotNull(storyArea.GetVisualDescendants().OfType<StoryHelpView>().FirstOrDefault());
                    }
                    finally { storyWin.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }
}
