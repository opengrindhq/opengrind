using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class InterviewScreenTests : IDisposable
{
    private readonly string tempDir;

    public InterviewScreenTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m4-t5-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        DemoFailures.Scenario = DemoFailures.ScenarioType.None;
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static ProblemDossier SimpleDossier(SessionFormat format = SessionFormat.Coding) => new(
        id: format == SessionFormat.SystemDesign ? "hld-url-shortener" : "two-sum",
        title: format == SessionFormat.SystemDesign ? "URL Shortener" : "Two Sum",
        difficulty: Difficulty.Easy,
        topics: [format == SessionFormat.SystemDesign ? "system-design/hld" : "arrays/hash"],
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
        tests: format == SessionFormat.SystemDesign ? [] : [new TestCase("ex1", [new JSONValue.Array([new JSONValue.Int(2), new JSONValue.Int(7)]), new JSONValue.Int(9)], new JSONValue.Array([new JSONValue.Int(0), new JSONValue.Int(1)]), TestCase.CategoryType.Basic, visible: true)],
        followUps: [],
        timePlan: TimePlan.Standard45,
        rubric: [],
        neverReveal: [],
        vocabulary: [],
        interviewerNotes: "",
        provenance: "test")
    {
        Design = format == SessionFormat.SystemDesign
            ? new DesignNotes("senior", "High-level design", "Key-value store + base62.", [], [], "hld")
            : null,
    };

    private async Task<(AppModel App, InterviewModel Model)> StartModelAsync(SessionFormat format = SessionFormat.Coding)
    {
        var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
        var setup = new InterviewSetup(
            SimpleDossier(format),
            language: CodeLanguage.Python,
            durationMinutes: 45,
            strictness: Strictness.Standard,
            mode: IOMode.Text,
            isRandom: false,
            interviewerName: "Sam",
            candidateName: null,
            kind: SessionKind.Interview);
        var services = app.LiveServices(setup);
        var session = new InterviewSession(setup, app.Settings, services);
        await session.Prepare();
        await session.Start();
        var model = new InterviewModel(session, session.State, app.Settings, isDemo: true, app.Store);
        return (app, model);
    }

    [Fact]
    public async Task InterviewScreen_MountsInRootView_HasZeroCaptionOverlapsAtStandardAndNarrowWidths()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, model) = await StartModelAsync();
                try
                {
                    var root = new RootView(app);
                    root.ShowCaptionButtons(true);
                    app.EnterRoom(model);
                    var win = HeadlessFixture.Mount(root, width: 1512, height: 945);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        root.UpdateLayout();

                        var screen = root.GetVisualDescendants().OfType<InterviewScreen>().FirstOrDefault();
                        Assert.NotNull(screen);
                        Assert.NotNull(root.GetVisualDescendants().OfType<PhaseCapsule>().FirstOrDefault());
                        Assert.NotNull(root.GetVisualDescendants().OfType<EditorArea>().FirstOrDefault());
                        Assert.NotNull(root.GetVisualDescendants().OfType<SamPane>().FirstOrDefault());
                        Assert.Empty(CaptionArea.Overlaps(root));

                        // Narrow desktop width (1100 x 760) must compact PhaseCapsule cleanly with zero caption overlap.
                        win.Width = 1100;
                        win.Height = 760;
                        Dispatcher.UIThread.RunJobs();
                        root.UpdateLayout();
                        Assert.Empty(CaptionArea.Overlaps(root));
                    }
                    finally
                    {
                        app.ClearInterview();
                        win.Close();
                    }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task InterviewRoomView_SupportsSidePanelToggleEndConfirmationAndRoomShortcuts()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, model) = await StartModelAsync();
                try
                {
                    var screen = new InterviewScreen(model, app);
                    var win = HeadlessFixture.Mount(screen, width: 1360, height: 840);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        screen.UpdateLayout();

                        var room = screen.GetVisualDescendants().OfType<InterviewRoomView>().FirstOrDefault();
                        Assert.NotNull(room);

                        room!.SetSidePanels(false);
                        Dispatcher.UIThread.RunJobs();
                        Assert.NotNull(room.GetVisualDescendants().OfType<MiniInterviewerTile>().FirstOrDefault());

                        model.IsConfirmingEnd = true;
                        Dispatcher.UIThread.RunJobs();
                        Assert.NotNull(room.GetVisualDescendants().OfType<EndConfirmation>().FirstOrDefault());
                        model.IsConfirmingEnd = false;

                        var wasCaptions = model.ShowCaptions;
                        room.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.C,
                            KeyModifiers = KeyModifiers.Control | KeyModifiers.Shift,
                            Source = room,
                        });
                        Assert.Equal(!wasCaptions, model.ShowCaptions);

                        Assert.False(model.ShowDebugDrawer);
                        room.RaiseEvent(new KeyEventArgs
                        {
                            RoutedEvent = InputElement.KeyDownEvent,
                            Key = Key.D,
                            KeyModifiers = KeyModifiers.Control | KeyModifiers.Shift,
                            Source = room,
                        });
                        Assert.True(model.ShowDebugDrawer);
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task InterviewScreen_SystemDesignMountsDesignBoardArea_AndEndingShowsFinishedView()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            WebPage.UseEmbeddedBrowser = false;
            try
            {
                var (app, model) = await StartModelAsync(SessionFormat.SystemDesign);
                try
                {
                    var screen = new InterviewScreen(model, app);
                    var win = HeadlessFixture.Mount(screen, width: 1400, height: 880);
                    try
                    {
                        Dispatcher.UIThread.RunJobs();
                        screen.UpdateLayout();

                        Assert.NotNull(screen.GetVisualDescendants().OfType<DesignBoardArea>().FirstOrDefault());
                        Assert.Null(screen.GetVisualDescendants().OfType<EditorArea>().FirstOrDefault());

                        model.End();
                        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(5);
                        while (model.Result is null && DateTime.UtcNow < deadline)
                        {
                            Dispatcher.UIThread.RunJobs();
                            await Task.Delay(25);
                        }
                        Dispatcher.UIThread.RunJobs();
                        screen.UpdateLayout();

                        Assert.NotNull(model.Result);
                        Assert.NotNull(screen.GetVisualDescendants().OfType<FinishedInterviewView>().FirstOrDefault());
                    }
                    finally { win.Close(); }
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }
}
