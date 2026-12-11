using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class InterviewModelTests : IDisposable
{
    private readonly string tempDir;

    public InterviewModelTests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m4-t1-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        DemoFailures.Scenario = DemoFailures.ScenarioType.None;
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static ProblemDossier SimpleDossier(string id = "two-sum") => new(
        id: id,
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

    private static async Task<bool> WaitUntil(Func<bool> predicate, TimeSpan? timeout = null)
    {
        var deadline = DateTime.UtcNow + (timeout ?? TimeSpan.FromSeconds(5));
        while (DateTime.UtcNow < deadline)
        {
            if (predicate()) return true;
            await Task.Delay(25);
        }
        return predicate();
    }

    private async Task<(AppModel App, InterviewModel Model)> StartDemoSession(
        SessionKind kind = SessionKind.Interview,
        TeachingStyle teaching = TeachingStyle.Socratic,
        bool failing = false)
    {
        DemoFailures.Scenario = failing ? DemoFailures.ScenarioType.FailingInterview : DemoFailures.ScenarioType.None;
        var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
        var dossier = SimpleDossier();
        var setup = new InterviewSetup(
            dossier,
            language: CodeLanguage.Python,
            durationMinutes: 30,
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
    public async Task InterviewModel_DemoInterview_ReceivesGreetingSendsReplyAndFinishesWithReport()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var (_, model) = await StartDemoSession();
                try
                {
                    Assert.True(model.IsLive);
                    Assert.True(await WaitUntil(() => model.Snapshot.Transcript.Any(t => t.Speaker == Speaker.Interviewer)));
                    Assert.False(await model.HasCandidateWork());

                    model.Draft = "I will use a hash map to track complements in O(n) time.";
                    Assert.True(model.HasUnsentReply);
                    Assert.True(await model.HasCandidateWork());

                    model.Send();
                    Assert.Equal("", model.Draft);
                    Assert.True(await WaitUntil(() => model.Snapshot.Transcript.Count(t => t.Speaker == Speaker.Interviewer) >= 2));

                    model.End();
                    Assert.True(await WaitUntil(() => model.Result is not null && model.SavedDocument is not null, TimeSpan.FromSeconds(8)));
                    Assert.NotNull(model.ReportDocument);
                    Assert.False(model.IsLive);
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task InterviewModel_RoomCoverAndLessonSpeed_BehaveIndependently()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var (_, model) = await StartDemoSession(SessionKind.Learn, TeachingStyle.Walkthrough);
                try
                {
                    Assert.True(model.IsLearn);
                    Assert.True(model.HasLessonSpeed);
                    Assert.Equal(PanelPane.Board, model.Panel.Shown);

                    double? remembered = null;
                    model.RememberLessonSpeed = s => remembered = s;
                    model.SpeedUp();
                    Assert.True(model.LessonSpeed > 1.0);
                    Assert.Equal(model.LessonSpeed, remembered);
                    model.SlowDown();
                    Assert.Equal(1.0, model.LessonSpeed);

                    model.RoomCoverChanged(RoomCover.Pause, open: true);
                    Assert.True(model.IsPausedByLearner);
                    Assert.False(model.IsRoomCovered);

                    model.RoomCoverChanged(RoomCover.Flag, open: true);
                    Assert.True(model.IsRoomCovered);
                    model.RoomCoverChanged(RoomCover.Flag, open: false);
                    Assert.False(model.IsRoomCovered);
                    Assert.True(model.IsPausedByLearner);
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public async Task InterviewModel_DemoFailures_SurfacesTalkerAndThinkerFailures()
    {
        await HeadlessFixture.OnUiAsync(async () =>
        {
            var prevBrowser = WebPage.UseEmbeddedBrowser;
            try
            {
                WebPage.UseEmbeddedBrowser = false;
                var (_, model) = await StartDemoSession(failing: true);
                try
                {
                    Assert.True(await WaitUntil(() => model.Snapshot.Transcript.Any(t => t.Speaker == Speaker.Interviewer)));
                    model.Draft = "Let me clarify the constraints.";
                    model.Send();
                    Assert.True(await WaitUntil(() => model.Snapshot.Transcript.Count(t => t.Speaker == Speaker.Interviewer) >= 2));

                    model.Draft = "Next I will describe the hash map approach.";
                    model.Send();
                    Assert.True(await WaitUntil(() => model.TalkerFailure is not null, TimeSpan.FromSeconds(6)));
                    Assert.NotNull(model.TalkerFailure);
                }
                finally { model.Close(); }
            }
            finally { WebPage.UseEmbeddedBrowser = prevBrowser; }
        });
    }

    [Fact]
    public void AppModel_StartRandomInterview_OpensRandomSetupSheetWithoutOpeningQuestionPage()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
            var entries = app.ExploreScreenModel().ListedEntries();
            Assert.NotEmpty(entries);

            app.StartRandom(SessionKind.Interview, entries);
            Assert.NotNull(app.Setup);
            Assert.True(app.Setup!.IsRandom);
            Assert.Equal(SessionKind.Interview, app.Setup.Kind);
            Assert.Empty(app.Path);
            app.CloseStartSheet();
        });
    }
}
