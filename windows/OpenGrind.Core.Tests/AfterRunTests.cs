namespace OpenGrind.Core.Tests;

/// Learn's answer to a code run: the teacher speaks at the first opening after a run, once;
/// a failed run whose run of theirs the page holds asks for it on the board; the learner writing a reply or back in their code
/// keeps the floor; an interview stays silent. The recorder and the page are fakes.
public class AfterRunTests
{
    private const string PassedWords = "Their run just passed every test";
    private const string FailedWords = "Their run just failed (the event line";
    private const string YoursWords = "put it up in this reply with run yours";

    /// Every test of the lesson's question passes.
    private static RunResult Passing => new(RunResult.StatusType.Passed, CodeLanguage.Python,
        LiveTry.Dossier.Tests.Select(t => new CaseResult(t.Id, passed: true, visible: t.Visible, args: t.Args, expected: t.Expected, actual: t.Expected)).ToList(),
        wallTimeMs: 40);

    /// A report with the learner's run on the board, as the page answers a cue that put it up.
    private static BoardReport YoursOnBoard => new(through: 1, focus: "yours", figures: [], text: "",
        run: new BoardReport.RunType("yours", "ex1", step: 0, last: 2, text: "Run yours on ex1"));

    private static FakeRunRecorder Recorder() =>
        new(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false));

    private static async Task<(CueHarness H, FakeBoardPage Page)> MakeHarness(RunResult? result = null, SessionPurpose purpose = SessionPurpose.Learn)
    {
        result ??= LiveTry.Failing;
        var recorder = Recorder();
        var page = new FakeBoardPage(op => op["run"] is not null ? LiveTry.Held : LiveTry.Ok);
        if (purpose == SessionPurpose.Learn) return (await LiveTry.Harness(recorder, page, result), page);
        var h = new CueHarness(LiveTry.LessonFacts(), purpose, mode: IOMode.Text, runner: new FakeCodeRunner(result), dossier: LiveTry.Dossier);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return False");
        return (h, page);
    }

    /// The directives of the talker's request `i`.
    private static string Directives(CueHarness h, int i)
    {
        var state = h.State(i);
        const string marker = "Directives (do these now):";
        var at = state.IndexOf(marker, StringComparison.Ordinal);
        return at < 0 ? "" : state[(at + marker.Length)..];
    }

    [Fact]
    public async Task AFailedRunIsAnsweredOnceWithTheirRunOnTheBoard()
    {
        var (h, _) = await MakeHarness();
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        var before = h.TalkerRequests.Count;
        h.Talker.Enqueue("It returned false on ex1. [BOARD run yours] What will the first pass do?");
        await h.Advance(3);
        await Fakes.Eventually("the teacher answered the run", async () =>
        {
            var run = await h.Read(e => e.Run);
            return h.TalkerRequests.Count == before + 1 && run is null;
        });
        var asked = Directives(h, before);
        Assert.True(!asked.Contains(FailedWords, StringComparison.Ordinal) && asked.Contains(YoursWords, StringComparison.Ordinal), asked);
        // Once: no second unprompted reply, and their next turn carries no run directive.
        await h.Advance(20);
        Assert.Equal(before + 1, h.TalkerRequests.Count);
        await h.Typed("Hmm, the first pass?", replies: "Yes, what happens there?");
        Assert.DoesNotContain("Their run just", Directives(h, before + 1), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AFullPassIsAcknowledgedAndTheLessonMovesOn()
    {
        var (h, page) = await MakeHarness(result: Passing);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        var before = h.TalkerRequests.Count;
        h.Talker.Enqueue("All passing. What does it cost?");
        await h.Advance(3);
        await Fakes.Eventually("the teacher answered the run", () => h.TalkerRequests.Count == before + 1);
        Assert.True(Directives(h, before).Contains(PassedWords, StringComparison.Ordinal), h.State(before));
        Assert.Equal(["forget"], page.Said);
    }

    [Fact]
    public async Task AFailedRunWithNoRunOfTheirsPointsAtTheFailure()
    {
        var (h, _) = await MakeHarness();
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        // Their run is already on the board: a pointer, not run yours again.
        await h.Engine.BoardReport(YoursOnBoard);
        var before = h.TalkerRequests.Count;
        h.Talker.Enqueue("Look at ex1: what came back?");
        await h.Advance(3);
        await Fakes.Eventually("the teacher answered the run", () => h.TalkerRequests.Count == before + 1);
        var asked = Directives(h, before);
        Assert.True(asked.Contains(FailedWords, StringComparison.Ordinal) && !asked.Contains(YoursWords, StringComparison.Ordinal), asked);
    }

    [Fact]
    public async Task AReplyBeingWrittenKeepsTheFloorAndItsTurnCarriesTheRun()
    {
        var (h, _) = await MakeHarness();
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        var before = h.TalkerRequests.Count;
        await h.Advance(1);
        await h.Engine.DraftActivity();
        await h.Advance(4);
        await h.Engine.DraftActivity();
        await h.Advance(4);
        Assert.True(h.TalkerRequests.Count == before, "nothing said while they write");
        await h.Typed("Why does mine fail?", replies: "[BOARD run yours] Let's watch it.");
        Assert.Contains(YoursWords, Directives(h, before), StringComparison.Ordinal);
        await h.Advance(20);
        Assert.True(h.TalkerRequests.Count == before + 1, "answered once");
    }

    [Fact]
    public async Task BackInTheirCodeTheyKeepTheFloorAndTheOldRunGoes()
    {
        var (h, page) = await MakeHarness();
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        await Fakes.Eventually("their run held", async () => await h.Read(e => e.YoursHeld) is not null);
        var before = h.TalkerRequests.Count;
        await h.Advance(1);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return True");
        await h.Advance(10);
        Assert.True(h.TalkerRequests.Count == before, "nothing said while they fix it");
        await Fakes.Eventually("the page let go of their run", () => page.Said.SequenceEqual(["forget", "trace yours ex1", "forget"]));
        Assert.Null(await h.Read(e => e.YoursHeld));
        Assert.Null(await h.Read(e => e.YoursLineNow));
        // Their turn still answers the run, now with no run of theirs to put up.
        await h.Typed("Is that better?", replies: "Run it and see.");
        var asked = Directives(h, before);
        Assert.True(asked.Contains(FailedWords, StringComparison.Ordinal) && !asked.Contains(YoursWords, StringComparison.Ordinal), asked);
    }

    /// The page takes their run off the board on forget and answers with its report, which the models' board line then follows.
    [Fact]
    public async Task AnEditTakesTheirRunOffTheBoard()
    {
        var recorder = Recorder();
        const string cleared = """{"v":1,"id":"t","ok":true,"report":{"through":1,"focus":null,"figures":[],"text":""}}""";
        var page = new FakeBoardPage(op => op["run"] is not null ? LiveTry.Held : op["forget"] is not null ? cleared : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        await h.Engine.BoardReport(YoursOnBoard);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return True");
        await Fakes.Eventually("the page's report has no run", async () => await h.Read(e => e.BoardReportLatest?.Run) is null);
        Assert.Equal(["forget", "trace yours ex1", "forget"], page.Said);
        // An edit with nothing of theirs held sends nothing more.
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return None");
        await h.Advance(1);
        Assert.Equal(3, page.Said.Count);
    }

    /// Run 2 starts before run 1's reaction is said: nothing is said about run 1, and the reply that comes answers run 2.
    [Fact]
    public async Task ANewRunSupersedesTheReactionToTheOneBefore()
    {
        var recorder = Recorder();
        var page = new FakeBoardPage(op => op["run"] is not null ? LiveTry.Held : LiveTry.Ok);
        var runner = new FakeCodeRunner(LiveTry.Failing);
        var h = new CueHarness(LiveTry.LessonFacts(), SessionPurpose.Learn, mode: IOMode.Text, recorder: recorder, runner: runner,
            dossier: LiveTry.Dossier);
        var client = LiveTry.ClientWithRunVerbs();
        await h.Engine.OnActor(e => e.UseBoardClient(client));
        await h.Engine.SetBoardPage(page.Call);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return False");
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        var before = h.TalkerRequests.Count;
        await h.Advance(1);
        // Run 2, held in the runner past the moment run 1's reaction was due.
        var gate = new Gate();
        runner.SetResult(Passing);
        runner.Hold([gate]);
        var second = Task.Run(() => h.Engine.RunTests());
        await Fakes.Eventually("run 2 started", async () => await h.Read(e => e.RunReaction) is null);
        await h.Advance(4);
        Assert.True(h.TalkerRequests.Count == before, "nothing said about run 1 while run 2 runs");
        gate.Open();
        await second;
        await h.Engine.OnActor(e => e.RunNewsTold());
        h.Talker.Enqueue("All passing now. What does it cost?");
        await h.Advance(3);
        await Fakes.Eventually("run 2 answered", () => h.TalkerRequests.Count == before + 1);
        var asked = Directives(h, before);
        Assert.True(asked.Contains(PassedWords, StringComparison.Ordinal) && !asked.Contains("Their run just failed", StringComparison.Ordinal), asked);
    }

    /// A heard reply clears only the reaction to the run it carried.
    [Fact]
    public async Task AReplyToAnOlderRunLeavesTheNewerReaction()
    {
        var (h, _) = await MakeHarness();
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        var current = await h.Read(e => e.RunReaction);
        Assert.NotNull(current);
        await h.Engine.OnActor(e => e.RunAnswered([new Directive.RanTests(false, false, current.Id - 1)]));
        Assert.Equal(current, await h.Read(e => e.RunReaction));
        await h.Engine.OnActor(e => e.RunAnswered([new Directive.RanTests(false, false, current.Id)]));
        Assert.Null(await h.Read(e => e.RunReaction));
    }

    [Fact]
    public async Task AWaitAnswersTheRun()
    {
        var (h, _) = await MakeHarness();
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        var before = h.TalkerRequests.Count;
        h.Talker.Enqueue("[WAIT]");
        await h.Advance(3);
        await Fakes.Eventually("asked", async () =>
        {
            var run = await h.Read(e => e.Run);
            return h.TalkerRequests.Count == before + 1 && run is null;
        });
        await h.Advance(20);
        Assert.Equal(before + 1, h.TalkerRequests.Count);
        Assert.Null(await h.Read(e => e.RunReaction));
    }

    [Fact]
    public async Task AnInterviewWatchesRunsInSilence()
    {
        var (h, _) = await MakeHarness(purpose: SessionPurpose.Interview);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        var before = h.TalkerRequests.Count;
        await h.Advance(10);
        Assert.Equal(before, h.TalkerRequests.Count);
        await h.Typed("Hmm.", replies: "Take your time.");
        Assert.DoesNotContain("Their run just", Directives(h, before), StringComparison.Ordinal);
    }
}
