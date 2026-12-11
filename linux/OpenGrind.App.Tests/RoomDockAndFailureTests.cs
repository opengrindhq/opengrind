using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class RoomDockAndFailureTests : IDisposable
{
    private readonly string tempDir;

    public RoomDockAndFailureTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m4-t3-{Guid.NewGuid():N}");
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
        IOMode mode, SessionKind kind = SessionKind.Interview, TeachingStyle teaching = TeachingStyle.Socratic)
    {
        var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
        var setup = new InterviewSetup(
            SimpleDossier(),
            language: CodeLanguage.Python,
            durationMinutes: 45,
            strictness: Strictness.Standard,
            mode: mode,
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
    public async Task EditorArea_ControlDock_And_DebugDrawer_MountAndToggleCleanly()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, model) = await StartModelAsync(IOMode.Text);
                try
                {
                    var area = new EditorArea(model, app, showInterviewer: false, _ => { });
                    var win = HeadlessFixture.Mount(area, width: 960, height: 680);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        area.UpdateLayout();

                        // Collapsed interviewer panel surfaces MiniInterviewerTile in the editor tab row.
                        Assert.NotNull(area.GetVisualDescendants().OfType<MiniInterviewerTile>().FirstOrDefault());

                        // Typed input mode renders PromptedField inside ControlDock.
                        var dock = area.GetVisualDescendants().OfType<ControlDock>().FirstOrDefault();
                        Assert.NotNull(dock);
                        Assert.NotNull(dock!.GetVisualDescendants().OfType<PromptedField>().FirstOrDefault());

                        // Opening the debug drawer mounts DebugDrawer inside ResultsStrip.
                        model.ShowDebugDrawer = true;
                        Dispatcher.UIThread.RunJobs();
                        area.UpdateLayout();
                        var drawer = area.GetVisualDescendants().OfType<DebugDrawer>().FirstOrDefault();
                        Assert.NotNull(drawer);

                        foreach (var tab in Enum.GetValues<DebugDrawer.Tab>())
                        {
                            drawer!.SelectedTab = tab;
                            Dispatcher.UIThread.RunJobs();
                        }
                        Assert.NotNull(drawer!.GetVisualDescendants().OfType<UsageView>().FirstOrDefault());
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task ControlDock_VoiceAndWalkthroughControlsMountCleanly()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (_, model) = await StartModelAsync(IOMode.Text, SessionKind.Learn, TeachingStyle.Walkthrough);
                try
                {
                    var dock = new ControlDock(model);
                    var win = HeadlessFixture.Mount(dock, width: 720, height: 140);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        dock.UpdateLayout();
                        // Initially typed mode renders PromptedField.
                        Assert.NotNull(dock.GetVisualDescendants().OfType<PromptedField>().FirstOrDefault());

                        // Switching PreviewMode to Voice swaps PromptedField for microphone controls + keeps LessonSpeedControl ("1×").
                        model.PreviewMode = IOMode.Voice;
                        Dispatcher.UIThread.RunJobs();
                        dock.UpdateLayout();
                        Assert.Null(dock.GetVisualDescendants().OfType<PromptedField>().FirstOrDefault());
                        var labels = dock.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
                        Assert.Contains("1×", labels);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task FailureLayers_ModelFailureCard_And_HearingView_RenderCleanly()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, model) = await StartModelAsync(IOMode.Text);
                try
                {
                    var roomLayer = new RoomFailureLayer(model, app);
                    var analysisLayer = new AnalysisFailureLayer(model, app);
                    var host = new Grid { Children = { analysisLayer, roomLayer } };
                    var win = HeadlessFixture.Mount(host, width: 1024, height: 760);
                    try
                    {
                        var failure = new ModelFailure(ChatRequest.PurposeType.Talker, ModelFailureKind.Temporary, "Anthropic", "claude-sonnet", "HTTP 529 overloaded");
                        var card = new ModelFailureCard(
                            failure, app.Settings, "Step 1 of 2", isRetrying: false, retry: () => { }, switcher: null, problem: null, plan: null);
                        host.Children.Add(card);

                        var banner = new ModelFailureBanner(
                            failure, app.Settings, isRetrying: false, retry: () => { }, switcher: null, keys: null, options: null, plan: null, dismiss: () => { });
                        host.Children.Add(banner);

                        var hearing = new HearingView(
                            new RoomMeasurement(RoomMeasurement.OutcomeType.Measured, 2.0, -56f, -42f, 0.08f, 12f, -30f),
                            [new DroppedFragment(14.5, "uh", "Short low-energy utterance", new SpeechEvidence(0.18, 0.04, 0.2f, 0.1f, 6f, 0.25f, true))],
                            usesMicrophone: true);
                        host.Children.Add(hearing);

                        Dispatcher.UIThread.RunJobs();
                        host.UpdateLayout();

                        Assert.NotNull(host.GetVisualDescendants().OfType<ModelFailureGlyph>().FirstOrDefault());
                        Assert.Contains(host.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Details");
                        Assert.Contains(hearing.GetVisualDescendants().OfType<TextBlock>(), t => t.Text?.Contains("Measured") == true);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }
}
