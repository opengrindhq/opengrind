using OpenGrind.Core;
using OpenGrind.Session;
using Xunit;

namespace OpenGrind.App.Tests;

[Collection("AvaloniaHeadless")]
public sealed class SharedTourM4Tests : IDisposable
{
    private readonly string tempDir;

    public SharedTourM4Tests(HeadlessFixture _)
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"og-m4-t6-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    public void Dispose()
    {
        DemoFailures.Scenario = DemoFailures.ScenarioType.None;
        try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { }
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "shared", "tour.json")))
            dir = dir.Parent;
        Assert.NotNull(dir);
        return dir!.FullName;
    }

    [Fact]
    public void SharedTour_ExposesAllNineMilestone4Stops()
    {
        var tourPath = Path.Combine(RepoRoot(), "shared", "tour.json");
        var file = SharedTour.Read(tourPath);
        var opens = file.Stops.Select(s => s.Open).ToHashSet(StringComparer.Ordinal);
        foreach (var expected in new[]
        {
            "interview:two-sum",
            "interview-voice:two-sum",
            "learn:two-sum",
            "learn-board:two-sum",
            "design:hld-url-shortener",
            "learn-walkthrough:hld-url-shortener",
            "learn-code-step:two-sum",
            "failure:two-sum",
            "codebase-interview:spreadsheet-formulas",
        })
        {
            Assert.Contains(expected, opens);
        }
    }

    [Fact]
    public void SharedTour_DemoServices_CreatesScriptedModelsForInterviewWalkthroughAndFailure()
    {
        HeadlessFixture.OnUi(() =>
        {
            var app = TestCatalog.CreateAppWithCatalog(tempDir, demo: true);
            var dossier = new ProblemDossier(
                id: "two-sum", title: "Two Sum", difficulty: Difficulty.Easy, topics: ["arrays/hash"],
                statement: "Find two numbers summing to target.", examples: [], constraints: [],
                signature: new Signature.Function(new FunctionSignature("two_sum", [], new OpenGrind.Core.ValueType.Int())),
                clarifications: [], solutionLadder: [], wrongApproaches: [], hints: [], tests: [],
                followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [],
                interviewerNotes: "", provenance: "test");

            var interviewSetup = new InterviewSetup(dossier, CodeLanguage.Python, 45, Strictness.Standard, IOMode.Text, false, "Sam", null, SessionKind.Interview);
            var interviewServices = SharedTour.DemoServices(app, interviewSetup);
            Assert.IsType<SessionServices.ModelsSource.Provided>(interviewServices.Models);
            Assert.Null(interviewServices.Speech);

            DemoFailures.Scenario = DemoFailures.ScenarioType.FailingInterview;
            var failureServices = SharedTour.DemoServices(app, interviewSetup);
            Assert.IsType<SessionServices.ModelsSource.Provided>(failureServices.Models);
            DemoFailures.Scenario = DemoFailures.ScenarioType.None;

            var walkSetup = new InterviewSetup(dossier, CodeLanguage.Python, 45, Strictness.Standard, IOMode.Text, false, "Sam", null, SessionKind.Learn)
            {
                Teaching = TeachingStyle.Walkthrough,
            };
            var walkServices = SharedTour.DemoServices(app, walkSetup);
            Assert.IsType<SessionServices.ModelsSource.Provided>(walkServices.Models);
        });
    }

    [Fact]
    public void VoiceAndAudioStack_InitializesCleanlyOnHeadlessLinux()
    {
        HeadlessFixture.OnUi(() =>
        {
            var watcher = new OutputRouteWatcher();
            watcher.Start();
            watcher.Stop();
            Assert.True(Enum.IsDefined(watcher.Route));

            var recorder = new VoiceRecorder(VoiceRecorder.Environment.Demo);
            Assert.Equal(VoiceRecorder.PhaseType.Idle, recorder.Phase);
            recorder.Stop();
        });
    }
}
