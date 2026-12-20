using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The JavaScript recorder, on small code written for these tests, under the runner's sandbox. The tests of a class
/// run one at a time.
public class TraceRecorderJavaScriptTests
{
    private readonly TraceRecorder recorder = new(Fixtures.SharedRunner);
    // Roomy time limits, so that under load only the frame limit can end a run that steps for ever.
    private readonly TraceRecorder roomy = new(Fixtures.SharedRunner, new TraceRecorder.LimitsType { Seconds = 20, Wall = TimeSpan.FromSeconds(40) });
    private readonly ProblemDossier dossier = Fixtures.MakeDossier("total", Fixtures.Function("total", [("nums", "list<int>")], returns: "int"));
    private readonly List<JSONValue> nums = [new JSONValue.Array([1, 2, 3])];

    private const string Correct = "function total(nums) {\n    let s = 0;\n    for (const x of nums) {\n        s += x;\n    }\n    return s;\n}\n";
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    private const string OffByOne = "function total(nums) {\n    let s = 0;\n    for (let i = 0; i < nums.length - 1; i++) {\n        s += nums[i];\n    }\n    return s;\n}\n";
    /// Reads one past the end, and undefined has no method, so it throws at the last pass.
    private const string Raises = "const total = (nums) => {\n    let s = 0;\n    for (let i = 0; i <= nums.length; i++) {\n        s += nums[i].valueOf();\n    }\n    return s;\n};\n";

    private RunRecordRequest Request(string code, string solution = "yours", bool stops = false) =>
        new(code, solution, "example-2", nums, stops, CodeLanguage.JavaScript);

    private static List<JSONValue> Frames(JSONValue trace) => TraceRecorderTests.Frames(trace);

    private Task RequireJavaScript() => TraceRecorderTests.RequireRecording(recorder, CodeLanguage.JavaScript);

    [Fact]
    public async Task CanRecordWhenThereIsANodeWithItsInspector()
    {
        await Fixtures.RequireInstalled(CodeLanguage.JavaScript);
        Assert.True(await recorder.CanRecord(CodeLanguage.JavaScript));
    }

    [Fact]
    public async Task ACorrectSolutionIsRecordedWithItsAnswer()
    {
        await RequireJavaScript();
        var outcomes = await recorder.Record([Request(Correct)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(6, actual);
        Assert.Equal<JSONValue?>(6, trace["result"]);
        Assert.Equal<JSONValue?>("yours", trace["solution"]);
        Assert.Equal<JSONValue?>("example-2", trace["test"]);
        Assert.Equal<JSONValue?>("total", trace["entry"]);
        Assert.Equal<JSONValue?>("javascript", trace["language"]);
        var all = Frames(trace);
        Assert.Equal<JSONValue?>("total([1, 2, 3])", all.First()["enter"]?["text"]);
        Assert.Equal<JSONValue>([0, 1, 2], all.Where(f => f["loop"] is not null).Select(f => f["loop"]).OfType<JSONValue>().ToList());
        Assert.Equal<JSONValue?>(6, all.Last()["exit"]);
        Assert.Equal<JSONValue?>(6, all.Last()["line"]);
        Assert.All(all, f => Assert.Null(f["error"]));
    }

    [Fact]
    public async Task AnOffByOneIsRecordedWithTheWrongAnswerItGave()
    {
        await RequireJavaScript();
        var outcomes = await recorder.Record([Request(OffByOne)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(3, actual);
        Assert.Equal<JSONValue?>(3, trace["result"]);
        Assert.Equal(2, Frames(trace).Count(f => f["loop"] is not null));   // two passes, not three
        Assert.Equal<JSONValue?>(new JSONValue.Array(["nums"]), trace["roles"]?["total"]?["index"]?["i"]);
    }

    [Fact]
    public async Task ARunThatThrowsKeepsItsTraceUpToTheErrorWhenAsked()
    {
        await RequireJavaScript();
        var outcomes = await recorder.Record([Request(Raises, stops: true)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Null(actual);
        Assert.Null(trace["result"]);
        var last = Frames(trace).LastOrDefault();
        Assert.NotNull(last);
        Assert.Equal<JSONValue?>("TypeError: Cannot read properties of undefined (reading 'valueOf')", last["error"]);
        Assert.Equal<JSONValue?>(4, last["line"]);
        Assert.All(Frames(trace).SkipLast(1), f => Assert.Null(f["error"]));
        Assert.All(Frames(trace), f => Assert.Null(f["exit"]));
    }

    [Fact]
    public async Task ARunThatThrowsWithoutStopsIsRefused()
    {
        await RequireJavaScript();
        var outcomes = await recorder.Record([Request(Raises)], dossier);
        var refused = TraceRecorderTests.Refused(outcomes);
        Assert.Equal("error", refused.Code);
        Assert.Contains("TypeError", refused.Why);
    }

    [Fact]
    public async Task EveryRequestOfACallIsAnsweredInOrder()
    {
        await RequireJavaScript();
        var started = Stopwatch.StartNew();
        var outcomes = await recorder.Record([Request(OffByOne), Request(Raises), Request(Correct, solution: "running-sum")], dossier);
        var elapsed = started.Elapsed;
        Assert.Equal(3, outcomes.Count);
        var first = TraceRecorderTests.Recorded(outcomes, 0);
        Assert.Equal("error", TraceRecorderTests.Refused(outcomes, 1).Code);
        var third = TraceRecorderTests.Recorded(outcomes, 2);
        Assert.Equal<JSONValue?>(3, first.Actual);
        Assert.Equal<JSONValue?>(6, third.Actual);
        Assert.Equal<JSONValue?>("running-sum", third.Trace["solution"]);
        Budgets.WithinBudget(elapsed < TimeSpan.FromSeconds(2), $"{elapsed}");
    }

    [Fact]
    public async Task ACallWithPythonAndJavaScriptAnswersEachInItsPlace()
    {
        await RequireJavaScript();
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var python = new RunRecordRequest(TraceRecorderTests.Correct, "running-sum", "example-2", nums, stops: false);
        var outcomes = await recorder.Record([Request(OffByOne), python], dossier);
        var (mine, wrong) = TraceRecorderTests.Recorded(outcomes, 0);
        var (theirs, right) = TraceRecorderTests.Recorded(outcomes, 1);
        Assert.Equal<JSONValue?>("javascript", mine["language"]);
        Assert.Equal<JSONValue?>(3, wrong);
        Assert.Equal<JSONValue?>("python", theirs["language"]);
        Assert.Equal<JSONValue?>(6, right);
    }

    [Fact]
    public async Task ARunTooLongToStepIsRefusedWithTheRecordersCode()
    {
        await RequireJavaScript();
        var code = "function total(nums) {\n    let i = 0;\n    while (i < 5000) {\n        i++;\n    }\n    return i;\n}\n";
        var outcomes = await roomy.Record([Request(code)], dossier);
        Assert.Equal("too-long", TraceRecorderTests.Refused(outcomes).Code);
    }

    [Fact]
    public async Task ALoopThatNeverEndsIsRefusedAndNotLeftRunning()
    {
        await RequireJavaScript();
        var code = "function total(nums) {\n    let s = 0;\n    while (true) s++;\n}\n";
        var started = Stopwatch.StartNew();
        var outcomes = await roomy.Record([Request(code, stops: true)], dossier);
        Assert.Equal("too-long", TraceRecorderTests.Refused(outcomes).Code);
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(60), "ended, not left running");
    }

    [Fact]
    public async Task AProcessThatOutlastsTheBackstopGivesRanOut()
    {
        await RequireJavaScript();
        // A callback is not stepped, so a loop inside one is never seen: only the backstop can end it.
        var slow = new TraceRecorder(Fixtures.SharedRunner, new TraceRecorder.LimitsType { Seconds = 60, Wall = TimeSpan.FromMilliseconds(600) });
        var code = "function total(nums) {\n    return nums.map((x) => { while (true) {} })[0];\n}\n";
        var started = Stopwatch.StartNew();
        var outcomes = await slow.Record([Request(code, stops: true)], dossier);
        Assert.Equal("ranOut", TraceRecorderTests.Refused(outcomes).Code);
        Assert.True(started.Elapsed < TimeSpan.FromSeconds(60), "ended by the backstop, not left to run");
    }

    [Fact]
    public async Task AReturnFromInsideAForOfLoopLeavesWithItsValue()
    {
        await RequireJavaScript();
        // V8 has no place to stop at such a return: the recorder reads its value before it runs.
        var code = "function total(nums) {\n    for (const x of nums) {\n        if (x > 1) return x * 10;\n    }\n    return -1;\n}\n";
        var outcomes = await recorder.Record([Request(code)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(20, actual);
        Assert.Equal<JSONValue?>(20, Frames(trace).Last()["exit"]);
        Assert.Equal<JSONValue?>(3, Frames(trace).Last()["line"]);
        // One whose value would mean calling something again is refused rather than guessed.
        var calls = "function twice(x) {\n    return x * 2;\n}\nfunction total(nums) {\n    for (const x of nums) {\n        if (x > 1) return twice(x);\n    }\n    return -1;\n}\n";
        Assert.Equal("unsupported", TraceRecorderTests.Refused(await recorder.Record([Request(calls)], dossier)).Code);
    }

    [Fact]
    public async Task ATreeIsTheHarnesssNodesAndARecursionEntersEachCall()
    {
        await RequireJavaScript();
        var depth = Fixtures.MakeDossier("depth", Fixtures.Function("max_depth", [("root", "TreeNode")], returns: "int"));
        var code = "function maxDepth(root) {\n    if (root === null) return 0;\n    return 1 + Math.max(maxDepth(root.left), maxDepth(root.right));\n}\n";
        List<JSONValue> args = [new JSONValue.Array([3, 9, 20])];
        var outcomes = await recorder.Record(
            [new RunRecordRequest(code, "yours", "example-1", args, stops: false, CodeLanguage.JavaScript)], depth);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(2, actual);
        var all = Frames(trace);
        Assert.Equal<JSONValue?>("maxDepth(3)", all.Select(f => f["enter"]?["text"]).OfType<JSONValue>().First());
        Assert.Equal(7, all.Count(f => f["enter"] is not null));   // the root, its two children, and their four empty sides
        var made = all.First()["new"]?.ObjectValue?.Values.FirstOrDefault(v => v["kind"] is JSONValue.String { Value: "object" });
        Assert.Equal<JSONValue?>("TreeNode", made?["type"]);
        Assert.Equal<JSONValue?>(2, all.Last()["exit"]);
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total.
    private const string TallyCode = "class Tally {\n    constructor() {\n        this.seen = [];\n        this.count = 0;\n    }\n\n    add(x) {\n        this.seen.push(x);\n        this.count += 1;\n    }\n\n    total() {\n        let s = 0;\n        for (const x of this.seen) {\n            s += x;\n        }\n        return s;\n    }\n}\n";

    [Fact]
    public async Task AClassRunIsRecordedCallByCall()
    {
        await RequireJavaScript();
        var (trace, actual) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.JavaScript)], Tally.Dossier));
        Assert.Equal<JSONValue?>(Tally.Answer, actual);
        Assert.Equal<JSONValue?>(Tally.Answer, trace["result"]);
        Assert.Equal<JSONValue?>("Tally", trace["entry"]);
        Assert.Equal(Tally.Texts, Fixtures.BottomCalls(trace).Select(b => b.Enter["text"]!).ToList());
        Assert.Equal<JSONValue?>(7, Fixtures.BottomCalls(trace).Last().Exit);
    }

    [Fact]
    public async Task TheObjectComesFirstAndKeepsItsId()
    {
        await RequireJavaScript();
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.JavaScript)], Tally.Dossier));
        var firsts = Fixtures.BottomCalls(trace).Select(b => b.Enter["args"]?.ArrayValue?.FirstOrDefault()?.ArrayValue).OfType<List<JSONValue>>().ToList();
        Assert.Equal(Tally.Texts.Count, firsts.Count);
        Assert.Equal(["this"], firsts.Select(a => a[0].StringValue).Distinct().ToList());
        Assert.Single(firsts.Select(a => a[^1]).Distinct());
    }

    [Fact]
    public async Task NothingAfterTheLastCallIsRecorded()
    {
        await RequireJavaScript();
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.JavaScript)], Tally.Dossier));
        var called = Frames(trace).Select(f => f["enter"]?["fn"]?.StringValue).OfType<string>().ToHashSet();
        Assert.True(called.SetEquals(["constructor", "add", "total"]), string.Join(", ", called));   // the constructor by the language's own name
        Assert.Equal<JSONValue?>(7, Frames(trace).Last()["exit"]);
    }

    [Fact]
    public async Task CatalogMedianIsRecorded()
    {
        await RequireJavaScript();
        var example = Median.Example("js");
        var request = new RunRecordRequest(example.Code, "two-heaps", "example-1", example.Args, stops: false, language: CodeLanguage.JavaScript);
        Median.Check(await recorder.Record([request], Median.Dossier), "javascript", example.Calls, example.Expected);
    }
}
