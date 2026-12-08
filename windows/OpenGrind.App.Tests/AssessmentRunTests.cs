using System.Runtime.CompilerServices;
using OpenGrind.Core;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// Online assessment: the two clocks on a fake clock, each part handed in once, and History's run row. The Mac's twin also builds the practice
/// room itself (its hand-in, its save and what it offers); here the room isn't compiled, and the rules it reads are tested: the hand-in's order
/// (`IAssessmentHandingIn`) over a room that runs and saves as `PracticeModel` does, and what the run draws from (`AssessmentRunPick`) on the
/// real catalog.
public class AssessmentRunTests
{
    /// A run whose hand-ins only count.
    private sealed class Counts
    {
        public int Part1;
        public int Part2;
    }

    private static AssessmentRun Run(ManualClock clock, Counts counts) => new(CodeLanguage.Python, clock)
    {
        HandInPart1 = () => { counts.Part1 += 1; return Task.FromResult(true); },
        EndPart2 = () => { counts.Part2 += 1; return Task.FromResult(true); },
    };

    [Fact]
    public async Task Part1AtZeroJudgesAndSavesOnce()
    {
        var clock = new ManualClock();
        var counts = new Counts();
        var run = Run(clock, counts);
        run.Begin();
        Assert.Equal(45 * 60, run.Remaining);
        clock.Advance(44 * 60);
        Assert.Equal(60, run.Remaining);
        var timer = run.Timer;
        clock.Advance(60);
        if (timer is not null) await timer;
        Assert.Equal(1, counts.Part1);
        Assert.Equal(AssessmentRun.StageType.Between, run.Stage);
        await run.SubmitPart1();
        Assert.Equal(1, counts.Part1); // handed in once
    }

    [Fact]
    public async Task EarlySubmitDoesTheSame()
    {
        var clock = new ManualClock();
        var counts = new Counts();
        var run = Run(clock, counts);
        run.Begin();
        clock.Advance(10 * 60);
        var timer = run.Timer;
        await run.SubmitPart1();
        Assert.Equal(1, counts.Part1);
        Assert.Equal(AssessmentRun.StageType.Between, run.Stage);
        clock.Advance(60 * 60);
        if (timer is not null) await timer;
        Assert.Equal(1, counts.Part1); // the clock's hand-in doesn't come too
    }

    [Fact]
    public async Task Part2sClockDoesntRunOnTheBetweenCard()
    {
        var clock = new ManualClock();
        var counts = new Counts();
        var run = Run(clock, counts);
        run.Begin();
        await run.SubmitPart1();
        clock.Advance(3 * 60 * 60);
        Assert.Equal(AssessmentRun.StageType.Between, run.Stage);
        Assert.Equal(60 * 60, run.Remaining);
        Assert.Null(run.Timer);
        run.StartPart2();
        Assert.Equal(60 * 60, run.Remaining); // unused part 1 time isn't carried over, and the gap isn't counted
        clock.Advance(30 * 60);
        Assert.Equal(30 * 60, run.Remaining);
    }

    [Fact]
    public async Task Part2AtZeroSubmitsAndSaves()
    {
        var clock = new ManualClock();
        var counts = new Counts();
        var run = Run(clock, counts);
        run.Begin();
        await run.SubmitPart1();
        run.StartPart2();
        var timer = run.Timer;
        clock.Advance(60 * 60);
        if (timer is not null) await timer;
        Assert.Equal(1, counts.Part2);
        Assert.Equal(AssessmentRun.StageType.Ended, run.Stage);
        await run.EndAssessment();
        Assert.Equal(1, counts.Part2); // ended once
    }

    /// A runner that records what each run was given, and passes or fails every test. With `gated`, its first run waits until it is let go, as a
    /// slow run does.
    private sealed class RecordingRunner(bool passes, bool gated = false) : ICodeRunner
    {
        private readonly TaskCompletionSource gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private bool first = gated;
        public List<(string Code, List<string> Tests)> Calls { get; } = [];

        public void Release() => gate.TrySetResult();
        public Task<List<CodeLanguage>> AvailableLanguages() => Task.FromResult<List<CodeLanguage>>([CodeLanguage.Python]);

        public async Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests)
        {
            if (first)
            {
                first = false;
                await gate.Task;
            }
            lock (Calls) Calls.Add((code, [.. tests.Select(t => t.Id)]));
            var cases = tests.Select(t => new CaseResult(t.Id, passes, t.Visible, t.Args, t.Expected, passes ? t.Expected : new JSONValue.Null())).ToList();
            return new RunResult(passes ? RunResult.StatusType.Passed : RunResult.StatusType.Failed, language, cases, wallTimeMs: 3);
        }
    }

    /// A coding room's part 1 as `PracticeModel` keeps it: one run at a time of every test, each kept, and Finish saving the attempt with the
    /// run's mark, once.
    private sealed class Part1Room(ProblemDossier problem, ICodeRunner runner, SessionStore store, AssessmentRun run) : IAssessmentHandingIn
    {
        public bool IsFinished { get; private set; }
        public string? SavedSessionID { get; private set; }
        public bool IsRunningCode { get; private set; }
        public bool JudgesOnHandIn => true;
        public Task? CodeTask { get; private set; }
        public int Runs { get; private set; }
        public PracticeRunTally? LastRun { get; private set; }
        private const string Code = "def f(): pass";

        public void RunCode()
        {
            if (IsRunningCode || IsFinished) return;
            IsRunningCode = true;
            CodeTask = Perform();
        }

        public async Task WaitForRun()
        {
            while (IsRunningCode && CodeTask is { } task)
            {
                await task;
                if (ReferenceEquals(CodeTask, task)) break;
            }
        }

        public async Task JudgeEveryTest()
        {
            IsRunningCode = true;
            await Perform();
        }

        private async Task Perform()
        {
            var result = await runner.Run(Code, CodeLanguage.Python, problem, problem.Tests);
            Runs += 1;
            LastRun = new PracticeRunTally(result, 0);
            IsRunningCode = false;
        }

        public async Task<string?> Finish()
        {
            if (IsFinished) return SavedSessionID;
            await WaitForRun();
            IsFinished = true;
            var minutes = AssessmentRun.Minutes(1);
            var record = SessionRecord.Practice(DateTimeOffset.UtcNow, problem, true, CodeLanguage.Python, minutes, null, new OpenGrindSettings());
            record.Run = run.Mark(1);
            var outcome = new PracticeOutcome(DateTimeOffset.UtcNow, timeTaken: 60, timerUsed: false, targetMinutes: minutes, lastRun: LastRun, lastSubmit: null,
                runs: Runs, submits: 0, finalCode: Code, hintsRevealed: [], solutionShown: false, solutionShownAt: null, continuedFrom: null);
            SavedSessionID = store.SavePractice(record, outcome).Id;
            return SavedSessionID;
        }
    }

    /// The fixture with a hidden test.
    private static ProblemDossier HiddenTestDossier() => Dossier() with
    {
        Tests =
        [
            new TestCase("example1", [new JSONValue.Int(1)], new JSONValue.Bool(true), visible: true),
            new TestCase("hidden1", [new JSONValue.Int(5)], new JSONValue.Bool(false)),
        ],
    };

    [Fact]
    public async Task HandingInPart1JudgesEveryTestAndSavesItsRun()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var runner = new RecordingRunner(passes: false);
        var run = new AssessmentRun(CodeLanguage.Python, new ManualClock());
        var room = new Part1Room(HiddenTestDossier(), runner, store, run);
        var id = Assert.IsType<string>(await room.HandInAssessmentPart());
        Assert.Single(runner.Calls);
        Assert.Contains("hidden1", runner.Calls[0].Tests); // every test, hidden ones included
        var saved = store.Load(id);
        Assert.Equal(run.Mark(1), saved.Entry.Record.Run);
        Assert.Equal(45, saved.Entry.Record.Run!.Minutes);
        Assert.Equal(45, saved.Entry.Practice?.TargetMinutes);
        Assert.Equal(id, await room.HandInAssessmentPart()); // once
        Assert.Single(runner.Calls);
    }

    [Fact]
    public async Task HandingInWaitsForARunGoingThenJudges()
    {
        using var temp = new TemporaryFolder();
        var store = new SessionStore(temp.Path);
        var runner = new RecordingRunner(passes: true, gated: true);
        var room = new Part1Room(HiddenTestDossier(), runner, store, new AssessmentRun(CodeLanguage.Python, new ManualClock()));
        room.RunCode();
        Assert.True(room.IsRunningCode);
        var handIn = room.HandInAssessmentPart();
        await Wait.Eventually(() => room.CodeTask is not null, "the hand-in is waiting on the run");
        Assert.False(handIn.IsCompleted);
        runner.Release();
        var id = Assert.IsType<string>(await handIn);
        Assert.Equal(2, runner.Calls.Count); // the run in flight, then the hand-in's own judging
        var saved = store.Load(id);
        Assert.Equal(2, saved.Entry.Practice?.Runs); // the late result isn't lost
        Assert.True(saved.Entry.Practice?.LastRun?.PassedEveryTest);
    }

    [Fact]
    public async Task AFailedPart1SaveKeepsTheRoom()
    {
        var clock = new ManualClock();
        var saves = 0;
        var run = new AssessmentRun(CodeLanguage.Python, clock) { HandInPart1 = () => Task.FromResult(++saves > 1) };
        run.Begin();
        var timer = run.Timer;
        clock.Advance(45 * 60);
        if (timer is not null) await timer;
        Assert.Equal(AssessmentRun.StageType.Part1, run.Stage); // the save failed: no between card
        Assert.Null(run.Timer); // the clock doesn't hand in again
        await run.SubmitPart1();
        Assert.Equal(AssessmentRun.StageType.Between, run.Stage);
        Assert.Equal(2, saves);
    }

    [Fact]
    public async Task ARunLeftEndedStaysEnded()
    {
        AssessmentRun? run = null;
        run = new AssessmentRun(CodeLanguage.Python, new ManualClock()) { HandInPart1 = () => { run!.Stop(); return Task.FromResult(true); } };
        run.Begin();
        await run.SubmitPart1();
        Assert.Equal(AssessmentRun.StageType.Ended, run.Stage);
    }

    private static ProblemDossier Dossier() => new(
        id: "pair-gap", title: "Pair With Gap", difficulty: Difficulty.Medium, topics: [], statement: "S", examples: [], constraints: [],
        signature: new Signature.Function(new FunctionSignature("has_pair_with_gap", [], new OpenGrind.Core.ValueType.Bool())), clarifications: [], solutionLadder: [],
        wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: TimePlan.Standard45, rubric: [], neverReveal: [], vocabulary: [],
        interviewerNotes: "", provenance: "test fixture");

    private static SessionHistoryEntry Entry(string name, AssessmentRunMark? run, long seconds)
    {
        var record = SessionRecord.Practice(DateTimeOffset.FromUnixTimeSeconds(seconds), Dossier(), true, CodeLanguage.Python, 45, null, new OpenGrindSettings());
        record.Run = run;
        var practice = new PracticeOutcome(DateTimeOffset.UtcNow, timeTaken: 38 * 60, timerUsed: false, targetMinutes: 45, lastRun: null, lastSubmit: null,
            runs: 0, submits: 0, finalCode: "", hintsRevealed: [], solutionShown: false, solutionShownAt: null, continuedFrom: null);
        return new SessionHistoryEntry(name, "/tmp/" + name, record, null, practice);
    }

    [Fact]
    public void LeavingInPart1SavesPart1Only()
    {
        var run = new AssessmentRun(CodeLanguage.Python, new ManualClock());
        run.Begin();
        Assert.NotNull(run.Timer);
        run.Stop();
        Assert.Null(run.Timer); // no clock acts on a run that was left
        Assert.Equal(AssessmentRun.StageType.Ended, run.Stage);
        var rows = AssessmentRunRows.Rows([Entry("p1", run.Mark(1), 100)]);
        var only = Assert.IsType<AssessmentRunRows.Row.Run>(Assert.Single(rows));
        Assert.NotNull(only.Part1);
        Assert.Null(only.Part2);
        Assert.Equal("Not started", AssessmentRunRows.Line(only.Part2));
        Assert.Equal(45, only.Part1!.Record.Run!.Minutes);
    }

    [Fact]
    public void HintsSolutionAndAskSamArentOffered()
    {
        Assert.False(AssessmentRunRoom.OffersHints);
        Assert.False(AssessmentRunRoom.OffersSolution);
        Assert.False(AssessmentRunRoom.OffersAskSam);
        Assert.Equal(45, AssessmentRun.Minutes(1));
        Assert.Equal(60, AssessmentRun.Minutes(2));
    }

    [Fact]
    public void TwoPartsMakeOneRow()
    {
        var id = Guid.NewGuid();
        // Newest first, as History reads them: part 2, another session, part 1.
        var rows = AssessmentRunRows.Rows([
            Entry("p2", new AssessmentRunMark(id, 2, 60), 300), Entry("other", null, 200), Entry("p1", new AssessmentRunMark(id, 1, 45), 100)]);
        Assert.Equal(2, rows.Count);
        var run = Assert.IsType<AssessmentRunRows.Row.Run>(rows[0]);
        Assert.Equal(id, run.RunId);
        Assert.Equal("p1", run.Part1?.Id);
        Assert.Equal("p2", run.Part2?.Id);
        Assert.Equal("other", rows[1].Id);
        Assert.Equal("Pair With Gap · Not run · 38 of 45 min", AssessmentRunRows.Line(run.Part1));
        Assert.EndsWith("38 of 60 min", AssessmentRunRows.Line(run.Part2)); // the part's own minutes
        // The row's title opens the run's page, which reads both parts: neither ran its tests, so neither is counted.
        Assert.Equal(id, HistoryPage.FromToken(rows[0].Id)?.Run);
        var page = AssessmentRunData.Make(run.Part1, run.Part2, null, false);
        Assert.Equal("No tests judged", page.Headline);
        Assert.Equal("Part 1 wasn't submitted, so nothing in it was judged. Part 2 wasn't submitted, so nothing in it was judged.", page.Line);
        Assert.Equal(new int?[] { 38, 38 }, page.Parts.Select(p => p.MinutesUsed));
        Assert.Equal(105, page.AllowedMinutes);
    }

    private static string Here([CallerFilePath] string path = "") => path;

    [Fact]
    public void DrawsFromEveryQuestionWhateverExploreShows()
    {
        // The real catalog, from the Windows bundle (windows/tools/bundle-shards.sh) or the Mac's (mac/scripts/bundle-shards.sh).
        var root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(Here())!, "..", ".."));
        var shards = new[] { Path.Combine(root, "windows", "OpenGrind.App", "Resources", "Shards"), Path.Combine(root, "mac", "Sources", "OpenGrindData", "Resources", "Shards") }
            .FirstOrDefault(folder => File.Exists(Path.Combine(folder, "latest.json")));
        Assert.SkipWhen(shards is null, "no bundle: run windows/tools/bundle-shards.sh");
        var server = ServerConfig.Decode(File.ReadAllBytes(Path.Combine(root, "formats", "server.json"))) ?? throw new InvalidOperationException("no server file");
        using var temp = new TemporaryFolder();
        var file = new CatalogFile(new CatalogConfig(temp.Path, server, CatalogSchema.Bundled(), ShardRules.Bundled(), new BundledShards(shards!)));
        file.EnsureUsable();
        var repo = new CatalogRepository(file, null);
        // Explore on DSA alone: the app tasks are off its list, and still part 2's pool.
        var dsa = repo.Explore(new CatalogRepository.ExploreQuery { Category = "dsa" }).Select(r => repo.Entry(r.Id)).OfType<CatalogEntry>();
        Assert.DoesNotContain(dsa, AssessmentRunPick.IsApp);
        var all = AssessmentRunPick.Entries(repo);
        Assert.Contains(all, AssessmentRunPick.IsCoding);
        Assert.Contains(all, AssessmentRunPick.IsApp);
        var pick = AssessmentRunPick.Pick(all, [], DateTimeOffset.UtcNow, _ => QuestionStatus.None);
        Assert.NotNull(pick);
        Assert.True(AssessmentRunPick.IsCoding(pick.Value.Part1) && AssessmentRunPick.IsApp(pick.Value.Part2));
    }
}
