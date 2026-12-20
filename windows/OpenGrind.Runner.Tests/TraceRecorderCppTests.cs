using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The C++ recorder: the learner's C++ recorded under lldb, on small code written for these tests. On Windows no lldb
/// with its Python module is found yet (llvm-mingw's has none), so the tests that record skip, saying so; the pure ones run. The
/// tests of a class run one at a time.
public class TraceRecorderCppTests
{
    private readonly TraceRecorder recorder = new(Fixtures.SharedRunner);
    private readonly ProblemDossier dossier = Fixtures.MakeDossier("total", Fixtures.Function("total", [("nums", "list<int>")], returns: "int"));
    private readonly List<JSONValue> nums = [new JSONValue.Array([1, 2, 3])];

    private static string Solution(string body) =>
        "class Solution {\npublic:\n    int total(vector<int>& nums) {\n" + body + "    }\n};\n";

    private static readonly string Correct = Solution("        int s = 0;\n        for (int x : nums) {\n            s += x;\n        }\n        return s;\n");
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    private static readonly string OffByOne = Solution(
        "        int s = 0;\n        for (int i = 0; i < (int)nums.size() - 1; i++) {\n            s += nums[i];\n        }\n        return s;\n");
    /// Reads one past the end: libc++'s hardening stops it at the last pass, on line 6.
    private static readonly string Crashes = Solution(
        "        int s = 0;\n        for (int i = 0; i <= (int)nums.size(); i++) {\n            s += nums[i];\n        }\n        return s;\n");
    /// The same slip through at(), which throws: the harness catches it, and the trace stands on line 6.
    private static readonly string Raises = Solution(
        "        int s = 0;\n        for (int i = 0; i <= (int)nums.size(); i++) {\n            s += nums.at(i);\n        }\n        return s;\n");

    private RunRecordRequest Request(string code, string solution = "yours", bool stops = false) =>
        new(code, solution, "example-2", nums, stops, CodeLanguage.Cpp);

    private static List<JSONValue> Frames(JSONValue trace) => TraceRecorderTests.Frames(trace);

    /// Skips when there is no C++ compiler here, and when this PC can't record C++ (on Windows: no lldb with its Python), saying so.
    private async Task RequireCpp()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        if (!await recorder.CanRecord(CodeLanguage.Cpp)) Assert.Skip("C++ can't be recorded on this PC: no lldb with its Python module (not on Windows yet)");
    }

    [Fact]
    public async Task CanRecordWithTheDeveloperToolsDebugger()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        if (!await recorder.CanRecord(CodeLanguage.Cpp)) Assert.Skip("C++ can't be recorded on this PC: no lldb with its Python module (not on Windows yet)");
        Assert.True(await recorder.CanRecord(CodeLanguage.Cpp));
    }

    [Fact]
    public async Task ACorrectSolutionIsRecordedWithItsAnswer()
    {
        await RequireCpp();
        var outcomes = await recorder.Record([Request(Correct)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(6, actual);
        Assert.Equal<JSONValue?>(6, trace["result"]);
        Assert.Equal<JSONValue?>("yours", trace["solution"]);
        Assert.Equal<JSONValue?>("example-2", trace["test"]);
        Assert.Equal<JSONValue?>("total", trace["entry"]);
        Assert.Equal<JSONValue?>("cpp", trace["language"]);
        var all = Frames(trace);
        Assert.Equal<JSONValue?>("total([1, 2, 3])", all.First()["enter"]?["text"]);
        Assert.Equal<JSONValue>([0, 1, 2], all.Select(f => f["loop"]).OfType<JSONValue>().ToList());
        Assert.Equal<JSONValue?>(6, all.Last()["exit"]);
        Assert.All(all, f => Assert.Null(f["error"]));
    }

    [Fact]
    public async Task AnOffByOneIsRecordedWithTheWrongAnswerItGave()
    {
        await RequireCpp();
        var outcomes = await recorder.Record([Request(OffByOne)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(3, actual);
        Assert.Equal<JSONValue?>(3, trace["result"]);
        Assert.Equal(2, Frames(trace).Count(f => f["loop"] is not null));   // two passes, not three
        // The vector the test passed is one list, written once.
        Assert.Equal<JSONValue?>(TraceRecorderTests.Ints(1, 2, 3), Frames(trace).First()["new"]?["o1"]?["items"]);
    }

    [Fact]
    public async Task ACrashKeepsItsTraceUpToTheLineThatCrashedWhenAsked()
    {
        await RequireCpp();
        var outcomes = await recorder.Record([Request(Crashes, stops: true)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Null(actual);
        Assert.Null(trace["result"]);
        var last = Frames(trace).LastOrDefault();
        Assert.NotNull(last);
        Assert.Equal<JSONValue?>("Runtime error: vector[] index out of bounds", last["error"]);
        Assert.Equal<JSONValue?>(6, last["line"]);
        Assert.All(Frames(trace).SkipLast(1), f => Assert.Null(f["error"]));
    }

    [Fact]
    public async Task AThrownExceptionStandsOnTheLineThatThrew()
    {
        await RequireCpp();
        var outcomes = await recorder.Record([Request(Raises, stops: true)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Null(actual);
        var last = Frames(trace).LastOrDefault();
        Assert.NotNull(last);
        Assert.Equal<JSONValue?>(6, last["line"]);
        Assert.True(last["error"]?.StringValue?.StartsWith("std::out_of_range: ", StringComparison.Ordinal) == true, $"{last}");
    }

    [Fact]
    public async Task MapsSetsPairsAndTextsAreWrittenAsPythonWritesThem()
    {
        await RequireCpp();
        var code = Solution("""
                    unordered_map<int, int> seen;
                    set<int> kept;
                    vector<pair<int, int>> pairs;
                    string word = "ab";
                    for (int x : nums) {
                        seen[x] = x * 2;
                        kept.insert(x);
                        pairs.push_back({x, -x});
                    }
                    return (int)(seen.size() + kept.size() + pairs.size() + word.size());

            """);
        var outcomes = await recorder.Record([Request(code)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(11, actual);
        var all = Frames(trace);
        var made = all.Select(f => f["new"]?.ObjectValue).OfType<Dictionary<string, JSONValue>>().SelectMany(o => o.Values).ToList();
        Assert.Equal(new HashSet<string> { "list", "map", "set" }, made.Select(m => m["kind"]?.StringValue).OfType<string>().ToHashSet());
        Assert.Contains(all, f => f["set"]?["word"] is JSONValue.String { Value: "ab" });
        // A map's key holds its value, a set's member is true, and a pair is a list of its two values.
        var writes = all.Select(f => f["set"]?.ObjectValue).OfType<Dictionary<string, JSONValue>>().SelectMany(o => o).ToList();
        Assert.Contains(writes, w => w.Key.EndsWith("[3]", StringComparison.Ordinal) && w.Value is JSONValue.Int { Value: 6 });
        Assert.Contains(writes, w => w.Key.EndsWith("[3]", StringComparison.Ordinal) && w.Value is JSONValue.Bool { Value: true });
        Assert.Contains(made, m => m["items"] is { } items && items.Equals(TraceRecorderTests.Ints(3, -3)));
    }

    [Fact]
    public async Task ACrashWithoutStopsIsRefused()
    {
        await RequireCpp();
        var outcomes = await recorder.Record([Request(Crashes)], dossier);
        Assert.Equal("error", TraceRecorderTests.Refused(outcomes).Code);
    }

    [Fact]
    public async Task EveryRequestOfACallIsAnsweredInOrderInOneProcess()
    {
        await RequireCpp();
        var started = Stopwatch.StartNew();
        var outcomes = await recorder.Record([Request(OffByOne), Request(Crashes), Request(Correct, solution: "running-sum")], dossier);
        var elapsed = started.Elapsed;
        Assert.Equal(3, outcomes.Count);
        var first = TraceRecorderTests.Recorded(outcomes, 0);
        Assert.Equal("error", TraceRecorderTests.Refused(outcomes, 1).Code);
        var third = TraceRecorderTests.Recorded(outcomes, 2);
        Assert.Equal<JSONValue?>(3, first.Actual);
        Assert.Equal<JSONValue?>(6, third.Actual);
        Assert.Equal<JSONValue?>("running-sum", third.Trace["solution"]);
        Budgets.WithinBudget(elapsed < TimeSpan.FromSeconds(6), $"{elapsed}");
    }

    [Fact]
    public async Task ALoopThatNeverEndsIsRefusedAsTooLongOrTooSlow()
    {
        await RequireCpp();
        var code = Solution("        int i = 0;\n        while (i < 5) {\n            i *= 1;\n        }\n        return i;\n");
        var outcomes = await recorder.Record([Request(code, stops: true)], dossier);
        var code2 = TraceRecorderTests.Refused(outcomes).Code;
        Assert.True(code2 is "too-long" or "too-slow", code2);
    }

    [Fact]
    public async Task CodeThatDoesNotCompileIsRefused()
    {
        await RequireCpp();
        var outcomes = await recorder.Record([Request(Solution("        return missing;\n"))], dossier);
        var refused = TraceRecorderTests.Refused(outcomes);
        Assert.Equal("error", refused.Code);
        Assert.True(refused.Why.Contains("does not compile"), refused.Why);
    }

    [Fact]
    public async Task AClassThatRunsNoLineOfItsOwnIsRefused()
    {
        await RequireCpp();
        var design = Fixtures.MakeDossier("counter", new Signature.Design(new DesignSignature("Counter", [], [])));
        var request = new RunRecordRequest("class Counter {};\n", "yours", "example-1",
            [new List<JSONValue> { "Counter" }, new List<JSONValue> { new List<JSONValue>() }], stops: false, language: CodeLanguage.Cpp);
        var refused = TraceRecorderTests.Refused(await recorder.Record([request], design));
        Assert.Equal("error", refused.Code);
        Assert.Equal("Counter ran no line of its own", refused.Why);
    }

    /// The Mac's test of this feeds `CppRecorderSupport` the outputs of its developer-mode commands. Windows lets a user debug their
    /// own processes without asking, so there is nothing to feed: it never asks.
    [Fact]
    public async Task LldbIsNotStartedWhereDebuggingCouldAskForAPassword()
    {
        Assert.False(await CppRecorderSupport.Shared.DebuggingMayAsk());
    }

    [Fact]
    public void TheDebugBuildKeepsTheRunnersChecks()
    {
        var flags = TraceRecorder.CppFlags("/sdk");
        Assert.True(flags.Contains("-O0") && flags.Contains("-g") && !flags.Contains("-O2"));
        Assert.True(flags.Contains("-D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE") && flags.Contains("-fsanitize=undefined"));
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total. Its destructor, run as the test ends, is no call of the test's.
    private const string TallyCode = "class Tally {\n    vector<int> seen;\n    int count;\n\npublic:\n    Tally() {\n        count = 0;\n    }\n\n    ~Tally() {\n        seen.clear();\n    }\n\n    void add(int x) {\n        seen.push_back(x);\n        count += 1;\n    }\n\n    int total() {\n        int s = 0;\n        for (int x : seen) {\n            s += x;\n        }\n        return s;\n    }\n};\n";

    [Fact]
    public async Task AClassRunIsRecordedCallByCall()
    {
        await RequireCpp();
        var (trace, actual) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Cpp)], Tally.Dossier));
        Assert.Equal<JSONValue?>(Tally.Answer, actual);
        Assert.Equal<JSONValue?>(Tally.Answer, trace["result"]);
        Assert.Equal<JSONValue?>("Tally", trace["entry"]);
        Assert.Equal(Tally.Texts, Fixtures.BottomCalls(trace).Select(b => b.Enter["text"]!).ToList());
        Assert.Equal<JSONValue?>(7, Fixtures.BottomCalls(trace).Last().Exit);
    }

    [Fact]
    public async Task TheObjectComesFirstAndKeepsItsId()
    {
        await RequireCpp();
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Cpp)], Tally.Dossier));
        var firsts = Fixtures.BottomCalls(trace).Select(b => b.Enter["args"]?.ArrayValue?.FirstOrDefault()?.ArrayValue).OfType<List<JSONValue>>().ToList();
        Assert.Equal(Tally.Texts.Count, firsts.Count);
        Assert.Equal(["this"], firsts.Select(a => a[0].StringValue).Distinct().ToList());
        Assert.Single(firsts.Select(a => a[^1]).Distinct());
    }

    [Fact]
    public async Task NothingAfterTheLastCallIsRecorded()
    {
        await RequireCpp();
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Cpp)], Tally.Dossier));
        var called = Frames(trace).Select(f => f["enter"]?["fn"]?.StringValue).OfType<string>().ToHashSet();
        Assert.True(called.SetEquals(["Tally", "add", "total"]), string.Join(", ", called));   // the constructor by the language's own name
        Assert.Equal<JSONValue?>(7, Frames(trace).Last()["exit"]);
    }

    [Fact]
    public async Task AConstructorOnOneLineIsOneCall()
    {
        await RequireCpp();
        var code = TallyCode.Replace("    Tally() {\n        count = 0;\n    }\n", "    Tally() { count = 0; }\n");
        Assert.NotEqual(TallyCode, code);
        var (trace, actual) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(code, CodeLanguage.Cpp)], Tally.Dossier));
        Assert.Equal<JSONValue?>(Tally.Answer, actual);
        Assert.Equal(Tally.Texts, Fixtures.BottomCalls(trace).Select(b => b.Enter["text"]!).ToList());
    }

    [Fact]
    public async Task AnEmptyConstructorHasNoFrameAndWhatItMadeIsNewAtTheFirstCall()
    {
        await RequireCpp();
        var code = TallyCode.Replace("    Tally() {\n        count = 0;\n    }\n", "    Tally() {}\n");
        Assert.NotEqual(TallyCode, code);
        var (trace, actual) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(code, CodeLanguage.Cpp)], Tally.Dossier));
        Assert.Equal<JSONValue?>(Tally.Answer, actual);
        Assert.Equal(Tally.Texts.Skip(1).ToList(), Fixtures.BottomCalls(trace).Select(b => b.Enter["text"]!).ToList());
        var first = Frames(trace).First();
        var self = first["enter"]!["args"]!.ArrayValue![0].ArrayValue![1]["$"]!.StringValue!;
        Assert.NotNull(first["new"]?[self]);
    }

    [Fact]
    public async Task CatalogMedianIsRecorded()
    {
        await RequireCpp();
        var example = Median.Example("cpp");
        var request = new RunRecordRequest(example.Code, "two-heaps", "example-1", example.Args, stops: false, language: CodeLanguage.Cpp);
        Median.Check(await recorder.Record([request], Median.Dossier), "cpp", example.Calls, example.Expected);
    }
}
