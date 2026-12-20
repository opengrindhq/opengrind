using static OpenGrind.Core.Tests.EngineGuardTests;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// A recorder for tests: answers each request with `answer`, after `gate` when one is set, and keeps what it was asked.
internal sealed class FakeRunRecorder : IRunRecorder
{
    private readonly Lock gate = new();
    private readonly List<List<RunRecordRequest>> asked = [];
    private readonly Func<RunRecordRequest, RunRecordOutcome> answer;
    private readonly bool accepting;
    public readonly Gate? Gate;

    public FakeRunRecorder(Func<RunRecordRequest, RunRecordOutcome> answer, Gate? gate = null, bool accepting = false)
    {
        Gate = gate; this.accepting = accepting; this.answer = answer;
    }

    public List<List<RunRecordRequest>> Requests { get { lock (gate) return [.. asked.Select(r => (List<RunRecordRequest>)[.. r])]; } }

    /// Swift's `canRecord()` leaves the engine's actor for the recorder's own executor, so what was queued on the actor meanwhile
    /// (a `codeChanged` made right after a run) goes first; a short real wait here lets the same come first on C#'s scheduler.
    public async Task<bool> CanRecord()
    {
        await Task.Delay(10);
        return true;
    }

    public async Task<List<RunRecordOutcome>> Record(List<RunRecordRequest> requests, ProblemDossier dossier)
    {
        lock (gate) asked.Add([.. requests]);
        if (Gate is { } held) await held.Wait();
        return requests.Select(answer).ToList();
    }

    public Task<bool> Accepts(JSONValue actual, JSONValue expected, List<JSONValue> args, ProblemDossier dossier) =>
        Task.FromResult(accepting || actual == expected);
}

/// The board page for tests: answers each call with `answer` and keeps the calls, in order, as JSON.
internal sealed class FakeBoardPage
{
    private readonly Lock gate = new();
    private readonly List<JSONValue> calls = [];
    private readonly Func<JSONValue, string?> answer;

    public FakeBoardPage(Func<JSONValue, string?> answer) { this.answer = answer; }

    public List<JSONValue> Ops { get { lock (gate) return [.. calls]; } }

    /// Each call as "op" or "trace forget" or "trace <solution> <test>".
    public List<string> Said =>
        Ops.Select(op =>
        {
            var name = op["op"]?.StringValue ?? "?";
            if (op["forget"] is not null) return "forget";
            if (op["run"] is { } run) return $"{name} {run["solution"]?.StringValue ?? ""} {run["test"]?.StringValue ?? ""}";
            if (op["cue"]?.StringValue is { } cue) return $"{name} {cue}";
            return name;
        }).ToList();

    public BoardPageCall Call => op =>
    {
        var data = JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("t", op), CoreJson.Default.BoardRequest);
        var json = JSONValue.Parse(data);
        lock (gate) calls.Add(json);
        if (answer(json) is not { } text) return Task.FromResult<BoardResponse?>(null);
        try { return Task.FromResult(JsonSerializer.Deserialize(text, CoreJson.Default.BoardResponse)); }
        catch (JsonException) { return Task.FromResult<BoardResponse?>(null); }
    };
}

internal static class LiveTry
{
    internal static JSONValue Arr(params JSONValue[] values) => new JSONValue.Array([.. values]);

    internal static JSONValue Obj(params (string Key, JSONValue Value)[] fields) =>
        new JSONValue.Object(fields.ToDictionary(f => f.Key, f => f.Value));

    /// A trace of `solution` on `test` that returns `result`, or stops with `error`.
    public static JSONValue Trace(string solution, string test, JSONValue? result = null, string? error = null)
    {
        var last = new Dictionary<string, JSONValue> { ["line"] = 3 };
        if (error is not null) last["error"] = error;
        var t = new Dictionary<string, JSONValue>
        {
            ["format"] = 1, ["solution"] = solution, ["test"] = test, ["language"] = "python", ["entry"] = "has_pair_with_gap",
            ["frames"] = Arr(Obj(("line", 2)), new JSONValue.Object(last)),
        };
        if (result is not null) t["result"] = result;
        return new JSONValue.Object(t);
    }

    public const string Held = """{"v":1,"id":"t","ok":true,"held":{"solution":"yours","test":"ex1","walk":{"steps":"loop","loop":0},"steps":2,"shows":["nums","variables"]}}""";
    public const string Ok = """{"v":1,"id":"t","ok":true}""";

    /// A failing run: ex1 (visible) wrong with false, and a longer visible one wrong too; the hidden one passes.
    public static RunResult Failing => new(RunResult.StatusType.Failed, CodeLanguage.Python,
    [
        new CaseResult("ex1", passed: false, visible: true, args: [Arr(1, 5, 3), 2], expected: true, actual: false, outcome: CaseResult.OutcomeType.Wrong),
        new CaseResult("ex2", passed: false, visible: true, args: [Arr(1, 5, 3, 9, 11), 2], expected: true, actual: false, outcome: CaseResult.OutcomeType.Wrong),
        new CaseResult("zero-k", passed: true, visible: false, args: [Arr(4, 4), 0], expected: true, actual: true),
    ], wallTimeMs: 40);

    /// The fixture question with a second, longer example, so a code run can fail two tests the learner saw.
    public static ProblemDossier Dossier
    {
        get
        {
            var d = Fixtures.Dossier;
            d.Tests.Insert(1, new TestCase("ex2", [Arr(1, 5, 3, 9, 11), 2], true, visible: true));
            return d;
        }
    }

    public static JSONValue LessonFacts()
    {
        var (facts, _) = CueTimingTests.WorkedLines(BoardRoom.Lesson, needs: h => h.Tests, count: 1);
        return facts;
    }

    /// A copy of the bundled client with the verbs a recording lesson uses: the bundled one is shared, so it is never changed.
    public static ClientInfo ClientWithRunVerbs()
    {
        var client = ClientInfo.Current with { Verbs = [.. ClientInfo.Current.Verbs] };
        foreach (var verb in new[] { "run", "step", "try" }) if (!client.Verbs.Contains(verb)) client.Verbs.Add(verb);
        return client;
    }

    public static async Task<CueHarness> Harness(FakeRunRecorder? recorder, FakeBoardPage? page, RunResult? result = null)
    {
        var h = new CueHarness(LessonFacts(), SessionPurpose.Learn, mode: IOMode.Text, recorder: recorder,
            runner: new FakeCodeRunner(result ?? Failing), dossier: Dossier);
        var client = ClientWithRunVerbs();
        await h.Engine.OnActor(e => e.UseBoardClient(client));
        if (page is not null) await h.Engine.SetBoardPage(page.Call);
        await h.StartThroughIntro();
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return False");
        return h;
    }
}

/// Live try, the host's side: the learner's run after a failed code run, try's runs, the record flag in the rights
/// and the sheet, and the board calls they use. The recorder and the page are fakes.
public class LiveTryTests
{
    // MARK: - Which test is recorded

    [Fact]
    public void TheShortestFailingTestTheLearnerSawIsRecorded()
    {
        var c = Assert.IsType<InterviewEngine.YoursPlanType.Record>(InterviewEngine.YoursPlan(LiveTry.Failing, recordable: true));
        Assert.Equal(["ex1", "ex2"], c.Failed.Select(x => x.TestID));  // every failing test seen, up to three, shortest first
        Assert.Equal(new InterviewEngine.YoursPlanType.Forget(), InterviewEngine.YoursPlan(LiveTry.Failing, recordable: false));  // another language gets no run and no line
        Assert.Equal(new InterviewEngine.YoursPlanType.Forget(), InterviewEngine.YoursPlan(Fixtures.AllPassRun, recordable: true));
        // No example fails: the hidden test the room shows.
        var hidden = Assert.IsType<InterviewEngine.YoursPlanType.Record>(InterviewEngine.YoursPlan(Fixtures.PassingRun, recordable: true));
        Assert.Equal(["zero-k"], hidden.Failed.Select(x => x.TestID));
        // Every failing test seen ran out of time: none, ranOut, on the first of them.
        var slow = new RunResult(RunResult.StatusType.Timeout, CodeLanguage.Python,
        [
            new CaseResult("ex1", passed: false, visible: true, args: [LiveTry.Arr(1), 2], expected: true, actual: null, outcome: CaseResult.OutcomeType.Timeout),
        ], wallTimeMs: 40);
        Assert.Equal(new InterviewEngine.YoursPlanType.NoRun("ex1", "ranOut"), InterviewEngine.YoursPlan(slow, recordable: true));
        // A tie goes to the earlier in run order.
        var tie = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
        [
            new CaseResult("a", passed: false, visible: true, args: [LiveTry.Arr(1), 2], expected: true, actual: false, outcome: CaseResult.OutcomeType.Error),
            new CaseResult("b", passed: false, visible: true, args: [LiveTry.Arr(2), 1], expected: true, actual: false, outcome: CaseResult.OutcomeType.Wrong),
        ], wallTimeMs: 1);
        var first = Assert.IsType<InterviewEngine.YoursPlanType.Record>(InterviewEngine.YoursPlan(tie, recordable: true));
        Assert.Equal(["a", "b"], first.Failed.Select(x => x.TestID));
        // At most three, by length of arguments whatever the run order.
        var many = new RunResult(RunResult.StatusType.Failed, CodeLanguage.Python,
            new long[][] { [1, 2, 3, 4], [1], [1, 2, 3], [1, 2] }.Select((nums, i) =>
                new CaseResult($"t{i}", passed: false, visible: true, args: [new JSONValue.Array(nums.Select(n => (JSONValue)n).ToList()), 1], expected: true,
                    actual: false, outcome: CaseResult.OutcomeType.Wrong)).ToList(), wallTimeMs: 1);
        var three = Assert.IsType<InterviewEngine.YoursPlanType.Record>(InterviewEngine.YoursPlan(many, recordable: true));
        Assert.Equal(["t1", "t3", "t2"], three.Failed.Select(x => x.TestID));
    }

    // MARK: - The learner's run

    [Fact]
    public async Task AFailedCodeRunRecordsTheirRunAndTellsTheVoice()
    {
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false));
        var page = new FakeBoardPage(op => op["run"] is not null ? LiveTry.Held : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        Assert.Equal(["forget", "trace yours ex1"], page.Said);  // forget goes before the trace of every code run
        Assert.True(recorder.Requests.Count == 1 && recorder.Requests[0].Select(r => r.Test).SequenceEqual(["ex1", "ex2"]), "one call for every test it may send");
        var request = Assert.Single(recorder.Requests).First();
        Assert.True(request.Solution == "yours" && request.Test == "ex1" && request.Stops && request.Args.SequenceEqual([LiveTry.Arr(1, 5, 3), 2]));
        var run = page.Ops[^1]["run"]!;
        Assert.True(run["args"] == LiveTry.Obj(("nums", LiveTry.Arr(1, 5, 3)), ("k", 2)) && run["expected"] == (JSONValue)true && run["walk"] is null);
        await h.Typed("Why?", replies: "Let's look.");
        var line = "Their code's run, for run yours on ex1: 2 steps, a pass of a loop each (nums, variables). It returns false, and ex1 expects true.";
        Assert.True(h.State(h.TalkerRequests.Count - 1).Contains(line, StringComparison.Ordinal), h.State(h.TalkerRequests.Count - 1));
        // the thinker gets it once, with the run
        Assert.Equal([line], (await h.Engine.Read(e => e.YoursForThinker)).Select(x => x.Line));
    }

    [Fact]
    public void ARunThatStopsSaysTheError()
    {
        var held = new BoardHeld.HeldType("yours", "ex1", new BoardHeld.WalkType("call", fn: "go"), 4, ["nums"]);
        var line = YoursWords.Held(held, LiveTry.Trace("yours", "ex1", error: "IndexError: list index out of range"), expected: 10);
        Assert.Equal("Their code's run, for run yours on ex1: 4 steps, a call of go each (nums). It stops with IndexError: list index out of range, and ex1 expects 10.", line);
    }

    [Fact]
    public void AClassRunSaysACallTheTestMakesEach()
    {
        var held = new BoardHeld.HeldType("yours", "ex1", new BoardHeld.WalkType("call"), 4, ["calls"]);
        var line = YoursWords.Held(held, LiveTry.Trace("yours", "ex1", result: LiveTry.Arr(new JSONValue.Null(), 3)), expected: LiveTry.Arr(new JSONValue.Null(), 2));
        Assert.True(line?.Contains("4 steps, a call the test makes each (calls)", StringComparison.Ordinal) == true, line);
    }

    /// A class question: Tally's test, its calls and their inputs.
    private static ProblemDossier ClassDossier
    {
        get
        {
            var d = LiveTry.Dossier;
            d.Signature = new Signature.Design(new DesignSignature("Tally", [], []));
            d.Tests = [new TestCase("ex1", [LiveTry.Arr("Tally", "add", "total"), LiveTry.Arr(LiveTry.Arr(), LiveTry.Arr(2), LiveTry.Arr())],
                LiveTry.Arr(new JSONValue.Null(), new JSONValue.Null(), 2), visible: true)];
            return d;
        }
    }

    [Fact]
    public async Task AClassQuestionIsTriedOnItsTests()
    {
        var answer = LiveTry.Arr(new JSONValue.Null(), new JSONValue.Null(), 2);
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: answer), answer));
        var page = new FakeBoardPage(op => op["op"]?.StringValue switch
        {
            "args" => """{"v":1,"id":"t","ok":true,"args":{"cue":"try ex1","ok":true,"solution":"set","test":"ex1","held":false}}""",
            "trace" => """{"v":1,"id":"t","ok":true,"held":{"solution":"set","test":"ex1","walk":{"steps":"call"},"steps":3,"shows":["calls"]}}""",
            _ => LiveTry.Ok,
        });
        var tried = await InterviewEngine.TryRunOf("try ex1", page.Call, recorder, ClassDossier, yours: null);
        Assert.Equal<TryRun>(new TryRun.Ready(), tried);
        var stored = ClassDossier.Tests[0];
        Assert.True(recorder.Requests[0].Single().Args.SequenceEqual(stored.Args));
        var run = page.Ops[^1]["run"]!;
        Assert.Equal<JSONValue?>(new Dictionary<string, JSONValue> { ["calls"] = stored.Args[0], ["inputs"] = stored.Args[1] }, run["args"]);
        Assert.Equal<JSONValue?>(stored.Expected, run["expected"]);
    }

    [Fact]
    public async Task AClassQuestionIsNotTriedOnGivenValues()
    {
        var recorder = new FakeRunRecorder(_ => new RunRecordOutcome.Refused("error", ""));
        var page = new FakeBoardPage(op => op["op"]?.StringValue == "args"
            ? """{"v":1,"id":"t","ok":true,"args":{"cue":"try calls = 1","ok":true,"solution":"set","test":"given","held":false,"args":{"calls":1}}}"""
            : LiveTry.Ok);
        var tried = await InterviewEngine.TryRunOf("try calls = 1", page.Call, recorder, ClassDossier, yours: null);
        Assert.Equal<TryRun>(new TryRun.Failed("a class question is tried on its tests"), tried);
        Assert.Empty(recorder.Requests);
    }

    [Fact]
    public async Task APassingRunOrAnotherLanguageSendsForgetAlone()
    {
        var recorder = new FakeRunRecorder(_ => new RunRecordOutcome.Refused("error", ""));
        var page = new FakeBoardPage(_ => LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page, result: Fixtures.AllPassRun);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        await Fakes.Eventually("forget sent", () => page.Said.SequenceEqual(["forget"]));
        Assert.Empty(recorder.Requests);
        Assert.Null(await h.Engine.Read(e => e.YoursLineNow));
    }

    [Fact]
    public async Task ARefusalOrAnAcceptedAnswerSaysWhyNoRunCame()
    {
        var refusing = new FakeRunRecorder(_ => new RunRecordOutcome.Refused("too-long", "2,000 lines"));
        var page = new FakeBoardPage(_ => LiveTry.Ok);
        var h = await LiveTry.Harness(refusing, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        Assert.Equal("Their code has no run to step on ex1: it runs too many lines to step.", await h.Engine.Read(e => e.YoursLineNow));
        Assert.Equal(["forget"], page.Said);

        var accepting = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: true), true), accepting: true);
        var page2 = new FakeBoardPage(_ => LiveTry.Ok);
        var h2 = await LiveTry.Harness(accepting, page2);
        await h2.Engine.RunTests();
        await h2.Engine.OnActor(e => e.RunNewsTold());
        Assert.Equal("Their code has no run to step on ex1: it gave the expected answer when run again.", await h2.Engine.Read(e => e.YoursLineNow));
        Assert.Equal(["forget"], page2.Said);  // a run that passes is not sent
    }

    [Fact]
    public async Task ThePageRefusingTheRunSaysThereIsNothingToStep()
    {
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false));
        var page = new FakeBoardPage(op =>
            op["run"] is not null ? """{"v":1,"id":"t","ok":true,"held":{"ok":false,"code":"unbound-name","at":"data.run.steps","hint":"nothing to step"}}""" : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        Assert.Equal("Their code has no run to step on ex1: it runs no loop pass and no repeated call on that test.", await h.Engine.Read(e => e.YoursLineNow));
    }

    /// The shortest failing test has nothing to step (a slip that never enters the loop): the next one is sent, after one forget.
    [Fact]
    public async Task NothingToStepOnTheShortestTestSendsTheNextOne()
    {
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false));
        var held = """{"v":1,"id":"t","ok":true,"held":{"solution":"yours","test":"ex2","walk":{"steps":"loop","loop":0},"steps":4,"shows":["nums"]}}""";
        var page = new FakeBoardPage(op => op["run"]?["test"]?.StringValue switch
        {
            "ex1" => """{"v":1,"id":"t","ok":true,"held":{"ok":false,"code":"unbound-name","at":"data.run.steps","hint":"nothing to step"}}""",
            "ex2" => held,
            _ => LiveTry.Ok,
        });
        var h = await LiveTry.Harness(recorder, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        Assert.Equal(["forget", "trace yours ex1", "trace yours ex2"], page.Said);
        Assert.Single(recorder.Requests);
        Assert.Equal("Their code's run, for run yours on ex2: 4 steps, a pass of a loop each (nums). It returns false, and ex2 expects true.", await h.Engine.Read(e => e.YoursLineNow));
    }

    /// Another refusal is final: a run the page can't show on the shortest test sends no other.
    [Fact]
    public async Task AnotherRefusalSendsNoOtherTest()
    {
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false));
        var page = new FakeBoardPage(op =>
            op["run"] is not null ? """{"v":1,"id":"t","ok":true,"held":{"ok":false,"code":"too-many","at":"row.strips[].cells","hint":"too wide"}}""" : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        Assert.Equal(["forget", "trace yours ex1"], page.Said);
        Assert.True((await h.Engine.Read(e => e.YoursLineNow))?.StartsWith("Their code has no run to step on ex1", StringComparison.Ordinal) == true);
    }

    /// The screen has the run's result at once; what the models are told of it waits at most 1.5 seconds, and a recording that
    /// lands later is told when it lands.
    [Fact]
    public async Task TheNewsWaitsAtMostAMomentAndALateRunIsToldWhenItLands()
    {
        var gate = new Gate();
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false), gate: gate);
        var page = new FakeBoardPage(op => op["run"] is not null ? LiveTry.Held : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        var engine = h.Engine;
        var result = await engine.RunTests();
        var shown = (await engine.CurrentSnapshot()).LatestRun;
        Assert.True(result is not null && shown == result, "the screen has the result as Run returns");
        await Fakes.Eventually("recording asked", () => recorder.Requests.Count > 0);
        Assert.True(await engine.Read(e => e.TestRuns.Count == 0), "the run's news is held from the models");
        Assert.Null(await engine.Read(e => e.LatestRun));
        await h.Advance(1.5);
        await Fakes.Eventually("news told", async () => await engine.Read(e => e.TestRuns.Count) == 1);
        Assert.Equal(result, await engine.Read(e => e.LatestRun));
        Assert.Null(await engine.Read(e => e.YoursLineNow));
        gate.Open();
        await Fakes.Eventually("late run told", async () => await engine.Read(e => e.YoursLineNow) is not null);
    }

    /// Two code runs in a row while the first's news is held: the models are told of both, in run order.
    [Fact]
    public async Task HeldNewsIsToldInRunOrder()
    {
        var gate = new Gate();
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: false), false), gate: gate);
        var page = new FakeBoardPage(op => op["run"] is not null ? LiveTry.Held : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        var engine = h.Engine;
        await engine.RunTests();
        await engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return None");
        await engine.RunTests();
        Assert.True(await engine.Read(e => e.TestRuns.Count == 0));
        await Fakes.Eventually("first recording asked", () => recorder.Requests.Count == 1);
        await h.Advance(1.5);
        await Fakes.Eventually("first told", async () => await engine.Read(e => e.TestRuns.Count) == 1);
        // The second's hold starts once the first is told, but its recording waits for the first's to end, so the page's calls
        // keep their order; its news still goes when its own hold ends.
        Assert.Single(recorder.Requests);
        // The second's hold starts on its own after the first is told: time moves until it has ended, so an advance made before
        // its timer was set can't strand it (seen once in a loaded run, 28 Nov).
        await Fakes.Eventually("second told", async () =>
        {
            if (await engine.Read(e => e.TestRuns.Count) == 2) return true;
            await h.Advance(0.5);
            return false;
        });
        var codes = (await engine.Read(e => e.TestRuns)).Select(r => r.Code).ToList();
        Assert.True(codes.SequenceEqual(["def has_pair_with_gap(nums, k):\n    return False", "def has_pair_with_gap(nums, k):\n    return None"]), string.Join(" | ", codes));
        gate.Open();
        await Fakes.Eventually("second recording asked once the first ended", () => recorder.Requests.Count == 2);
        await Fakes.Eventually("the second's run sent", () => page.Said.LastOrDefault() == "trace yours ex1");
        // The first's recording ended after the second code run began: none of it reached the page.
        Assert.True(page.Said.SequenceEqual(["forget", "forget", "trace yours ex1"]), string.Join(" | ", page.Said));
        Assert.Equal("def has_pair_with_gap(nums, k):\n    return None", recorder.Requests[^1][0].Code);
        await engine.OnActor(e => e.RunNewsTold());
    }

    [Fact]
    public async Task WithNoRecorderNothingIsRecordedAndTryIsWithheld()
    {
        var page = new FakeBoardPage(_ => LiveTry.Ok);
        var h = await LiveTry.Harness(recorder: null, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        Assert.Empty(page.Said);
        await h.Typed("What if it's 3 and 3?", replies: "Let's try [BOARD try nums = 3 3] that.");
        Assert.Empty(await h.DrawnTags());
        Assert.True(h.GuardNotes().Any(n => n.Contains("no-right", StringComparison.Ordinal) && n.Contains("records no run", StringComparison.Ordinal)), string.Join(" | ", h.GuardNotes()));
    }

    // MARK: - try

    [Fact]
    public async Task TryOnSaidValuesRecordsTheSolutionAndThenGoes()
    {
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: true), true));
        var page = new FakeBoardPage(op => op["op"]?.StringValue switch
        {
            "args" => """{"v":1,"id":"t","ok":true,"args":{"cue":"try nums = 3 3, k = 0","ok":true,"solution":"set","test":"given","held":false,"args":{"nums":[3,3],"k":0}}}""",
            "trace" => """{"v":1,"id":"t","ok":true,"held":{"solution":"set","test":"given","walk":{"steps":"loop","loop":0},"steps":1,"shows":["set"]}}""",
            _ => LiveTry.Ok,
        });
        var h = await LiveTry.Harness(recorder, page);
        await h.Typed("What if it's 3 and 3, with k 0?", replies: "Let's see [BOARD try nums = 3 3, k = 0] what it does.");
        await Fakes.Eventually("try drawn", async () => (await h.DrawnTags()).SequenceEqual(["[BOARD try nums = 3 3, k = 0]"]));
        Assert.True(page.Said.SequenceEqual(["args try nums = 3 3, k = 0", "trace set given"]), "a try never sends forget");
        var request = recorder.Requests[0];
        Assert.True(request.Select(r => r.Solution).SequenceEqual(["set"]) && request[0].Test == "given" && request[0].Args.SequenceEqual([LiveTry.Arr(3, 3), 0]) && !request[0].Stops);
        Assert.True(page.Ops[^1]["run"]?["expected"] == (JSONValue)true, "an approach's own answer on given values");
    }

    [Fact]
    public async Task TryOnTheirCodeSaysTheFirstSolutionsAnswer()
    {
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(
            LiveTry.Trace(r.Solution, r.Test, result: r.Solution != "yours"), r.Solution != "yours"));
        var page = new FakeBoardPage(op => op["op"]?.StringValue switch
        {
            "args" => """{"v":1,"id":"t","ok":true,"args":{"cue":"try nums = 3 3","ok":true,"solution":"yours","test":"given","held":false,"args":{"nums":[3,3],"k":2}}}""",
            "trace" => LiveTry.Held,
            _ => LiveTry.Ok,
        });
        var h = await LiveTry.Harness(recorder, page);
        await h.Engine.RunTests();
        await h.Engine.OnActor(e => e.RunNewsTold());
        await h.Typed("What about 3 and 3?", replies: "Let's see [BOARD try nums = 3 3] yours.");
        await Fakes.Eventually("try drawn", async () => (await h.DrawnTags()).Contains("[BOARD try nums = 3 3]"));
        var request = recorder.Requests[^1];
        Assert.True(request.Select(r => r.Solution).SequenceEqual(["yours", "brute"]), "their code, and the first solution for the right answer");
        Assert.True(request[0].Code == "def has_pair_with_gap(nums, k):\n    return False" && request[0].Stops);
        Assert.True(page.Ops[^1]["run"]?["expected"] == (JSONValue)true);
        Assert.DoesNotContain("forget", page.Said.Skip(2));
    }

    [Fact]
    public async Task ATryWithNoRunIsDroppedAndTold()
    {
        var recorder = new FakeRunRecorder(_ => new RunRecordOutcome.Refused("too-long", ""));
        var page = new FakeBoardPage(op =>
            op["op"]?.StringValue == "args"
                ? """{"v":1,"id":"t","ok":true,"args":{"cue":"try zero-k","ok":true,"solution":"set","test":"zero-k","held":false}}""" : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        await h.Typed("And the other test?", replies: "Let's see [BOARD try zero-k] it.");
        await Fakes.Eventually("dropped", () => h.GuardNotes().Any(n => n.Contains("not-run", StringComparison.Ordinal)));
        Assert.Empty(await h.DrawnTags());
        await h.Typed("Okay.", replies: "Go on.");
        Assert.Contains("not-run: the run is too long, too big or too deep to step", h.State(h.TalkerRequests.Count - 1), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ATryThePageRefusesIsToldAsItsRefusal()
    {
        var recorder = new FakeRunRecorder(_ => new RunRecordOutcome.Refused("error", ""));
        var page = new FakeBoardPage(op =>
            op["op"]?.StringValue == "args"
                ? """{"v":1,"id":"t","ok":true,"args":{"cue":"try m = 1","ok":false,"code":"bad-target","hint":"m is no parameter"}}""" : LiveTry.Ok);
        var h = await LiveTry.Harness(recorder, page);
        await h.Typed("Say m is 1?", replies: "Let's see [BOARD try m = 1] it.");
        // The args call answers on its own time: the next turn is asked once the refusal is in.
        await Fakes.Eventually("refused", async () => await h.Engine.Read(e => e.Tries.TryGetValue("try m = 1", out var t) && t is not TryRun.Asking));
        await h.Typed("Okay.", replies: "Go on.");
        Assert.Empty(await h.DrawnTags());
        Assert.Contains("bad-target: m is no parameter", h.State(h.TalkerRequests.Count - 1), StringComparison.Ordinal);
        Assert.Empty(recorder.Requests);
    }

    [Fact]
    public async Task ATryStillRecordingAtItsWordWaitsAMomentThenDrops()
    {
        var gate = new Gate();
        var recorder = new FakeRunRecorder(r => new RunRecordOutcome.Recorded(LiveTry.Trace(r.Solution, r.Test, result: true), true), gate: gate);
        var page = new FakeBoardPage(op =>
            op["op"]?.StringValue == "args"
                ? """{"v":1,"id":"t","ok":true,"args":{"cue":"try zero-k","ok":true,"solution":"set","test":"zero-k","held":false}}""" : LiveTry.Held);
        var h = await LiveTry.Harness(recorder, page);
        await h.Typed("And the other test?", replies: "Let's see [BOARD try zero-k] it. [BOARD note \"k\"] Done.");
        await Fakes.Eventually("recording asked", () => recorder.Requests.Count > 0);
        Assert.True((await h.DrawnTags()).Count == 0, "the try and the cue after it wait");
        await h.Advance(1.5);
        await Fakes.Eventually("dropped", () => h.GuardNotes().Any(n => n.Contains("not-run", StringComparison.Ordinal) && n.Contains("not ready in time", StringComparison.Ordinal)));
        await Fakes.Eventually("the note goes", async () => (await h.DrawnTags()).SequenceEqual(["[BOARD note \"k\"]"]));
        gate.Open();
    }

    [Fact]
    public void ASavedSessionKeepsNoWrongIdeasCode()
    {
        var dossier = Fixtures.Dossier;
        dossier.WrongApproaches =
        [
            new WrongApproach("one-side", "Look up x + k only.", "It misses x - k.", "nums 5 3, k 2", "Which side?", referencePython: "def f():\n    pass\n"),
        ];
        var saved = dossier.SavedForHistory;
        Assert.Equal<string?>([null], saved.WrongApproaches.Select(w => w.ReferencePython));
        Assert.Equal(dossier.WrongApproaches.Select(w => w.Idea), saved.WrongApproaches.Select(w => w.Idea));
        Assert.Equal(dossier.SolutionLadder, saved.SolutionLadder);  // the approaches keep their code
    }

    // MARK: - Rights, sheet and prompts

    [Fact]
    public void TryAndRunsComeOnlyWithTheRecordFlag()
    {
        var client = ClientInfo.Current with { Verbs = [.. ClientInfo.Current.Verbs, "try"] };
        var has = new BoardHas(tests: true, estimates: false, figures: false, stages: false);
        Assert.Contains("try", CueRights.Verbs(BoardRoom.Lesson, has, BoardDrawingPolicy.Teaching, client, records: true));
        Assert.DoesNotContain("try", CueRights.Verbs(BoardRoom.Lesson, has, BoardDrawingPolicy.Teaching, client));
        Assert.DoesNotContain("try", CueRights.Verbs(BoardRoom.Interview, has, BoardDrawingPolicy.InputsWhenHelpful, client, records: true));

        var config = new InterviewConfig(Fixtures.Dossier, purpose: SessionPurpose.Learn, board: new BoardData(LiveTry.LessonFacts()));
        Assert.False(CueRights.Records(config));
        config.RecordsRuns = true;
        Assert.True(CueRights.Records(config));
        config.Purpose = SessionPurpose.Interview;
        Assert.False(CueRights.Records(config), "a lesson's only");
        config.Purpose = SessionPurpose.Learn;
        var tally = Fixtures.Dossier;
        tally.Signature = new Signature.Design(new DesignSignature("Tally", [], []));
        config.Dossier = tally;
        Assert.True(CueRights.Records(config), "a class question's run is its test");
        config.Dossier = Fixtures.DesignDossier;
        Assert.False(CueRights.Records(config), "a system design question has no run");
    }

    [Fact]
    public void TheSheetListsRunAndStepWithNoStoredRunsWhenItRecords()
    {
        var facts = LiveTry.LessonFacts();
        if (facts is not JSONValue.Object obj) return;
        var withNoRuns = new Dictionary<string, JSONValue>(obj.Value) { ["runs"] = new JSONValue.Array([]) };
        var plain = new SessionSheet(new SheetFacts(new JSONValue.Object(withNoRuns)), BoardRoom.Lesson, ClientInfo.UnrecordedVerbs);
        Assert.DoesNotContain("run", plain.ListedVerbs);
        var recording = new SessionSheet(new SheetFacts(new JSONValue.Object(withNoRuns)), BoardRoom.Lesson, ClientInfo.Current.Verbs, records: true);
        Assert.True(recording.ListedVerbs.Contains("run") && recording.ListedVerbs.Contains("step"));
        var yours = PromptLibrary.Part("board-runs-yours");
        Assert.Contains(yours, TalkerPrompt.CuesPart(recording), StringComparison.Ordinal);
        Assert.DoesNotContain(yours, TalkerPrompt.CuesPart(plain), StringComparison.Ordinal);
    }

    [Fact]
    public void ARecordingLessonsPromptsCarryTheRulesForTheirRun()
    {
        var config = new InterviewConfig(Fixtures.Dossier, purpose: SessionPurpose.Learn, board: new BoardData(LiveTry.LessonFacts()));
        var line = PromptLibrary.Part("board-runs-yours-thinker");
        var yours = PromptLibrary.Part("board-runs-yours");
        Assert.DoesNotContain(yours, new TalkerPrompt(config).SystemPrompt, StringComparison.Ordinal);
        Assert.DoesNotContain(line, new ThinkerSession(config).SystemPrompt, StringComparison.Ordinal);
        config.RecordsRuns = true;
        Assert.Contains(yours, new TalkerPrompt(config).SystemPrompt, StringComparison.Ordinal);
        Assert.Contains(line, new ThinkerSession(config).SystemPrompt, StringComparison.Ordinal);
    }

    [Fact]
    public void TheThinkerLogsTheirRunAfterTheTestRuns()
    {
        var update = new ThinkerUpdate([ThinkerUpdate.Reason.TestRun], elapsed: 70, totalDuration: 2700, phase: Phase.Coding, phaseElapsed: 10, phaseBudget: 0,
            hintLevelGiven: 0, newTranscript: [], code: null, language: CodeLanguage.Python,
            testRuns: [new TestRunRecord(65, "x", LiveTry.Failing)]);
        update.Yours = [(65, "Their code's run, for run yours on ex1: 2 steps.")];
        var lines = update.LogLines();
        Assert.True(lines[^1] == "[1:05] Their code's run, for run yours on ex1: 2 steps.", string.Join(" | ", lines));
    }

    // MARK: - The board calls

    [Fact]
    public void TheTraceForgetAndArgsCallsAreWrittenAsTheSchemaSays()
    {
        static JSONValue Json(BoardRequest.OpType op) =>
            JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("7", op), CoreJson.Default.BoardRequest));
        var run = BoardRequest.RecordedRun("yours", "ex1", new() { ["nums"] = LiveTry.Arr(1) }, 2, LiveTry.Obj(("format", 1)));
        Assert.Equal(
            LiveTry.Obj(("v", 1), ("id", "7"), ("op", "trace"), ("run", LiveTry.Obj(("solution", "yours"), ("test", "ex1"), ("args", LiveTry.Obj(("nums", LiveTry.Arr(1)))), ("expected", 2), ("trace", LiveTry.Obj(("format", 1)))))),
            Json(new BoardRequest.OpType.Trace(run)));
        Assert.Equal(LiveTry.Obj(("v", 1), ("id", "7"), ("op", "trace"), ("forget", "yours")), Json(new BoardRequest.OpType.Forget()));
        Assert.Equal(LiveTry.Obj(("v", 1), ("id", "7"), ("op", "args"), ("cue", "try nums = 4 4")), Json(new BoardRequest.OpType.Args("try nums = 4 4")));
    }

    [Fact]
    public void TheHeldAndArgsAnswersAreRead()
    {
        static BoardResponse Decode(string text) => JsonSerializer.Deserialize(text, CoreJson.Default.BoardResponse)!;
        var held = Decode(LiveTry.Held);
        Assert.Equivalent(
            new BoardHeld.Holds(new BoardHeld.HeldType("yours", "ex1", new BoardHeld.WalkType("loop", loop: 0), 2, ["nums", "variables"])), held.Held, strict: true);
        var refused = Decode("""{"v":1,"id":"7","ok":true,"held":{"ok":false,"code":"unbound-name","at":"data.run.steps","hint":"nothing"}}""");
        Assert.Equal(new BoardHeld.Refused("unbound-name", "data.run.steps", "nothing"), refused.Held);
        var will = Decode("""{"v":1,"id":"7","ok":true,"args":{"cue":"try nums = 4 4","ok":true,"solution":"yours","test":"given","held":false,"args":{"nums":[4,4]}}}""");
        Assert.Equivalent(new BoardArgs.Will("try nums = 4 4", "yours", "given", false, new() { ["nums"] = LiveTry.Arr(4, 4) }), will.Args, strict: true);
        var stored = Decode("""{"v":1,"id":"7","ok":true,"args":{"cue":"try example-3","ok":true,"solution":"walk","test":"example-3","held":true}}""");
        Assert.Equal(new BoardArgs.Will("try example-3", "walk", "example-3", true, null), stored.Args);
        var no = Decode("""{"v":1,"id":"7","ok":true,"args":{"cue":"try m = 1","ok":false,"code":"bad-target","hint":"no m"}}""");
        Assert.Equivalent(new BoardArgs.Refused(new BoardResult("try m = 1", false, code: "bad-target", hint: "no m")), no.Args, strict: true);
        var report = JsonSerializer.Deserialize(
            """{"through":3,"focus":null,"figures":[],"text":"","run":{"solution":"yours","test":"ex1","step":1,"last":2,"text":"Run yours"}}""",
            CoreJson.Default.BoardReport)!;
        Assert.Equal("yours", report.Run?.Solution);
        // forget answers with the report: a run of theirs it took off is gone from it.
        var forgot = Decode("""{"v":1,"id":"7","ok":true,"report":{"through":3,"focus":null,"figures":[],"text":""}}""");
        Assert.True(forgot.Report is not null && forgot.Report.Run is null);
    }
}
