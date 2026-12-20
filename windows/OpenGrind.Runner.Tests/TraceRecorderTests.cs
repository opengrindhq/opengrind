using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The app's recorder of runs, on small code written for these tests, under the runner's sandbox.
public class TraceRecorderTests
{
    private readonly TraceRecorder recorder = new(Fixtures.SharedRunner);
    private readonly ProblemDossier dossier = Fixtures.MakeDossier("total", Fixtures.Function("total", [("nums", "list<int>")], returns: "int"));
    private readonly List<JSONValue> nums = [new JSONValue.Array([1, 2, 3])];

    internal const string Correct = "def total(nums):\n    s = 0\n    for x in nums:\n        s += x\n    return s\n";
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    internal const string OffByOne = "def total(nums):\n    s = 0\n    for i in range(len(nums) - 1):\n        s += nums[i]\n    return s\n";
    /// Reads one past the end, so it raises at the last pass.
    internal const string Raises = "def total(nums):\n    s = 0\n    for i in range(len(nums) + 1):\n        s += nums[i]\n    return s\n";

    private RunRecordRequest Request(string code, string solution = "yours", bool stops = false) =>
        new(code, solution, "example-2", nums, stops);

    internal static List<JSONValue> Frames(JSONValue trace) => trace["frames"]?.ArrayValue ?? [];

    // MARK: - What these tests share with the other recorders' tests

    /// The recording at `index`, or a failure that shows what the call gave instead.
    internal static RunRecordOutcome.Recorded Recorded(List<RunRecordOutcome> outcomes, int index = 0)
    {
        if (outcomes.ElementAtOrDefault(index) is RunRecordOutcome.Recorded recorded) return recorded;
        Assert.Fail($"expected a recording at {index}, got: {string.Join("; ", outcomes)}");
        throw new InvalidOperationException();
    }

    /// The refusal at `index`, or a failure that shows what the call gave instead.
    internal static RunRecordOutcome.Refused Refused(List<RunRecordOutcome> outcomes, int index = 0)
    {
        if (outcomes.ElementAtOrDefault(index) is RunRecordOutcome.Refused refused) return refused;
        Assert.Fail($"expected a refusal at {index}, got: {string.Join("; ", outcomes)}");
        throw new InvalidOperationException();
    }

    /// Skips the test when this PC can't record `language`, after a skip for a toolchain that isn't installed. Under
    /// `OPENGRIND_NO_SKIPS=1` a toolchain that is here but can't be recorded fails the test instead.
    internal static async Task RequireRecording(TraceRecorder recorder, CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var can = await recorder.CanRecord(language);
        if (TestInputs.NoSkips) Assert.True(can, $"{language.DisplayName} can't be recorded on this PC");
        else if (!can) Assert.Skip($"{language.DisplayName} can't be recorded on this PC");
    }

    internal static JSONValue Ints(params long[] values) => new JSONValue.Array(values.Select(v => (JSONValue)v).ToList());

    // MARK: - Python

    [Fact]
    public async Task CanRecordWhenThereIsAPython3()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        Assert.True(await recorder.CanRecord());
    }

    [Fact]
    public async Task ACorrectSolutionIsRecordedWithItsAnswer()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var outcomes = await recorder.Record([Request(Correct)], dossier);
        var (trace, actual) = Recorded(outcomes);
        Assert.Equal<JSONValue?>(6, actual);
        Assert.Equal<JSONValue?>(6, trace["result"]);
        Assert.Equal<JSONValue?>("yours", trace["solution"]);
        Assert.Equal<JSONValue?>("example-2", trace["test"]);
        Assert.Equal<JSONValue?>("total", trace["entry"]);
        Assert.Equal<JSONValue?>("python", trace["language"]);
        // 3 passes of the loop, then the last look at its header and the return: every frame is a line of the code.
        Assert.True(Frames(trace).Count >= 5);
        Assert.All(Frames(trace), f => Assert.Null(f["error"]));
    }

    [Fact]
    public async Task AnOffByOneIsRecordedWithTheWrongAnswerItGave()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var outcomes = await recorder.Record([Request(OffByOne)], dossier);
        var (trace, actual) = Recorded(outcomes);
        Assert.Equal<JSONValue?>(3, actual);
        Assert.Equal<JSONValue?>(3, trace["result"]);
        Assert.Equal(2, Frames(trace).Count(f => f["loop"] is not null));   // two passes, not three
    }

    [Fact]
    public async Task ARunThatRaisesKeepsItsTraceUpToTheErrorWhenAsked()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var outcomes = await recorder.Record([Request(Raises, stops: true)], dossier);
        var (trace, actual) = Recorded(outcomes);
        Assert.Null(actual);
        Assert.Null(trace["result"]);
        var last = Frames(trace).LastOrDefault();
        Assert.NotNull(last);
        Assert.Equal<JSONValue?>("IndexError: list index out of range", last["error"]);
        Assert.Equal<JSONValue?>(4, last["line"]);
        Assert.All(Frames(trace).SkipLast(1), f => Assert.Null(f["error"]));
    }

    [Fact]
    public async Task ARunThatRaisesWithoutStopsIsRefused()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var outcomes = await recorder.Record([Request(Raises)], dossier);
        Assert.Equal("error", Refused(outcomes).Code);
    }

    [Fact]
    public async Task EveryRequestOfACallIsAnsweredInOrderInOneProcess()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var started = Stopwatch.StartNew();
        var outcomes = await recorder.Record([Request(OffByOne), Request(Raises), Request(Correct, solution: "running-sum")], dossier);
        var elapsed = started.Elapsed;
        Assert.Equal(3, outcomes.Count);
        var first = Recorded(outcomes, 0);
        Assert.Equal("error", Refused(outcomes, 1).Code);
        var third = Recorded(outcomes, 2);
        Assert.Equal<JSONValue?>(3, first.Actual);
        Assert.Equal<JSONValue?>(6, third.Actual);
        Assert.Equal<JSONValue?>("running-sum", third.Trace["solution"]);
        Budgets.WithinBudget(elapsed < TimeSpan.FromSeconds(2), $"{elapsed}");
    }

    [Fact]
    public async Task ARunTooLongToStepIsRefusedWithTheRecordersCode()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = "def total(nums):\n    i = 0\n    while i < 5000:\n        i += 1\n    return i\n";
        var outcomes = await recorder.Record([Request(code)], dossier);
        Assert.Equal("too-long", Refused(outcomes).Code);
    }

    [Fact]
    public async Task AProcessThatOutlastsTheBackstopGivesRanOut()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        // One call into the library that never looks at the clock or the signal: only the backstop can end it.
        var slow = new TraceRecorder(Fixtures.SharedRunner, new TraceRecorder.LimitsType { Seconds = 60, Wall = TimeSpan.FromMilliseconds(400) });
        var code = "def total(nums):\n    return sum(range(10 ** 12))\n";
        var started = Stopwatch.StartNew();
        var outcomes = await slow.Record([new RunRecordRequest(code, "yours", "given", nums, stops: true)], dossier);
        Assert.Equal("ranOut", Refused(outcomes).Code);
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(60), "ended by the backstop, not left to run");
    }

    // MARK: - Accepts: the runner's judgement of a test

    [Fact]
    public async Task AcceptsJudgesByTheQuestionsCompareMode()
    {
        var exact = Fixtures.MakeDossier("total", dossier.Signature);
        Assert.True(await recorder.Accepts(6, 6, nums, exact));
        Assert.True(await recorder.Accepts(6.0, 6, nums, exact));
        Assert.False(await recorder.Accepts(3, 6, nums, exact));
        var unordered = Fixtures.MakeDossier("pairs", dossier.Signature, new CompareMode.UnorderedList());
        Assert.True(await recorder.Accepts(Ints(2, 1, 3), Ints(1, 2, 3), nums, unordered));
        Assert.False(await recorder.Accepts(Ints(2, 1, 3), Ints(1, 2, 3), nums, exact));
        var nested = Fixtures.MakeDossier("groups", dossier.Signature, new CompareMode.UnorderedNested());
        Assert.True(await recorder.Accepts(
            new List<JSONValue> { Ints(2, 1), Ints(3) }, new List<JSONValue> { Ints(3), Ints(1, 2) }, nums, nested));
    }

    [Fact]
    public async Task AcceptsKeepsTheFloatTolerance()
    {
        var @float = Fixtures.MakeDossier("mean", dossier.Signature, new CompareMode.Float(1e-5));
        Assert.True(await recorder.Accepts(2.000001, 2.0, nums, @float));
        Assert.False(await recorder.Accepts(2.001, 2.0, nums, @float));
    }

    [Fact]
    public async Task AcceptsReadsAFingerprintedAnswer()
    {
        var print = Fingerprint.Of(Ints(1, 2, 3), new CompareMode.Exact());
        Assert.NotNull(print);
        JSONValue expected = new Dictionary<string, JSONValue> { ["sha256"] = print.Sha256, ["bytes"] = print.Bytes };
        Assert.True(await recorder.Accepts(Ints(1, 2, 3), expected, nums, dossier));
        Assert.False(await recorder.Accepts(Ints(1, 2), expected, nums, dossier));
    }

    [Fact]
    public async Task AcceptsRunsTheCustomChecker()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        // Any answer that is the sum of the arguments' list, as text or a number.
        var checker = "def check(args, expected, actual):\n    return int(actual) == sum(args[0])\n";
        var custom = Fixtures.MakeDossier("total", dossier.Signature, new CompareMode.Custom(checker));
        Assert.True(await recorder.Accepts("6", 0, nums, custom));
        Assert.False(await recorder.Accepts(5, 6, nums, custom));
        // A checker that raises accepts nothing, as it fails the test in a run.
        Assert.False(await recorder.Accepts("six", 6, nums, custom));
        var broken = Fixtures.MakeDossier("total", dossier.Signature, new CompareMode.Custom("def check(args, expected, actual:\n"));
        Assert.False(await recorder.Accepts(6, 6, nums, broken));
    }

    [Fact]
    public async Task AMissingRequestListAnswersNothing()
    {
        Assert.Empty(await recorder.Record([], dossier));
    }

    [Fact]
    public void VersionsFromThreeNineAreEnough()
    {
        Assert.True(TraceRecorder.AtLeast39("Python 3.9.6") && TraceRecorder.AtLeast39("Python 3.14.7") && TraceRecorder.AtLeast39("Python 3.10.0"));
        Assert.True(!TraceRecorder.AtLeast39("Python 3.8.18") && !TraceRecorder.AtLeast39("Python 2.7.18") && !TraceRecorder.AtLeast39("Python"));
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total.
    private const string TallyCode = "class Tally:\n    def __init__(self):\n        self.seen = []\n        self.count = 0\n\n    def add(self, x):\n        self.seen.append(x)\n        self.count += 1\n\n    def total(self):\n        s = 0\n        for x in self.seen:\n            s += x\n        return s\n";

    [Fact]
    public async Task AClassRunIsRecordedCallByCall()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var (trace, actual) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Python)], Tally.Dossier));
        Assert.Equal<JSONValue?>(Tally.Answer, actual);
        Assert.Equal<JSONValue?>(Tally.Answer, trace["result"]);
        Assert.Equal<JSONValue?>("Tally", trace["entry"]);
        Assert.Equal(Tally.Texts, Fixtures.BottomCalls(trace).Select(b => b.Enter["text"]!).ToList());
        Assert.Equal<JSONValue?>(7, Fixtures.BottomCalls(trace).Last().Exit);
    }

    [Fact]
    public async Task TheObjectComesFirstAndKeepsItsId()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Python)], Tally.Dossier));
        var firsts = Fixtures.BottomCalls(trace).Select(b => b.Enter["args"]?.ArrayValue?.FirstOrDefault()?.ArrayValue).OfType<List<JSONValue>>().ToList();
        Assert.Equal(Tally.Texts.Count, firsts.Count);
        Assert.Equal(["self"], firsts.Select(a => a[0].StringValue).Distinct().ToList());
        Assert.Single(firsts.Select(a => a[^1]).Distinct());
    }

    [Fact]
    public async Task NothingAfterTheLastCallIsRecorded()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Python)], Tally.Dossier));
        var called = Frames(trace).Select(f => f["enter"]?["fn"]?.StringValue).OfType<string>().ToHashSet();
        Assert.True(called.SetEquals(["__init__", "add", "total"]), string.Join(", ", called));   // the constructor by the language's own name
        Assert.Equal<JSONValue?>(7, Frames(trace).Last()["exit"]);
    }

    [Fact]
    public async Task CatalogMedianIsRecorded()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var example = Median.Example("py");
        var request = new RunRecordRequest(example.Code, "two-heaps", "example-1", example.Args, stops: false, language: CodeLanguage.Python);
        Median.Check(await recorder.Record([request], Median.Dossier), "python", example.Calls, example.Expected);
    }
}
