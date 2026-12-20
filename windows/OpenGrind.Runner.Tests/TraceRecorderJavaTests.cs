using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The Java recorder, on small code written for these tests. On Windows it runs in its job without the AppContainer. The tests of a class run one at a time.
public class TraceRecorderJavaTests
{
    // The wall is a hang catcher, not a budget: the recorder's own 3 s clock must end a run that never stops, and it only starts once
    // the JVMs are up, which on a busy PC (a CI runner, another suite's compilers and debuggers) can take longer than 8 s.
    private readonly TraceRecorder recorder = new(Fixtures.SharedRunner, new TraceRecorder.LimitsType { Seconds = 3, Wall = TimeSpan.FromSeconds(60) });
    // Roomy time limits, so that under load only the frame limit can end a run that steps for ever.
    private readonly TraceRecorder roomy = new(Fixtures.SharedRunner, new TraceRecorder.LimitsType { Seconds = 20, Wall = TimeSpan.FromSeconds(40) });
    private readonly ProblemDossier dossier = Fixtures.MakeDossier("total", Fixtures.Function("total", [("nums", "list<int>")], returns: "int"));
    private readonly List<JSONValue> nums = [new JSONValue.Array([1, 2, 3])];

    private const string Correct = """
        class Solution {
            public int total(int[] nums) {
                int s = 0;
                for (int x : nums) {
                    s += x;
                }
                return s;
            }
        }
        """;
    /// An off-by-one: the loop stops one short, so [1, 2, 3] gives 3, not 6.
    private const string OffByOne = """
        class Solution {
            public int total(int[] nums) {
                int s = 0;
                for (int i = 0; i < nums.length - 1; i++) {
                    s += nums[i];
                }
                return s;
            }
        }
        """;
    /// Reads one past the end, so it throws at the last pass.
    private const string Raises = """
        class Solution {
            public int total(int[] nums) {
                int s = 0;
                for (int i = 0; i <= nums.length; i++) {
                    s += nums[i];
                }
                return s;
            }
        }
        """;

    private RunRecordRequest Request(string code, string solution = "yours", bool stops = false) =>
        new(code, solution, "example-2", nums, stops, CodeLanguage.Java);

    private static List<JSONValue> Frames(JSONValue trace) => TraceRecorderTests.Frames(trace);

    private Task RequireJava() => TraceRecorderTests.RequireRecording(recorder, CodeLanguage.Java);

    [Fact]
    public async Task CanRecordWhenThereIsAJDK()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Java);
        Assert.True(await recorder.CanRecord(CodeLanguage.Java));
    }

    [Fact]
    public async Task ACorrectSolutionIsRecordedWithItsAnswer()
    {
        await RequireJava();
        var started = Stopwatch.StartNew();
        var outcomes = await recorder.Record([Request(Correct)], dossier);
        var elapsed = started.Elapsed;
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(6, actual);
        Assert.Equal<JSONValue?>(6, trace["result"]);
        Assert.Equal<JSONValue?>("yours", trace["solution"]);
        Assert.Equal<JSONValue?>("example-2", trace["test"]);
        Assert.Equal<JSONValue?>("total", trace["entry"]);
        Assert.Equal<JSONValue?>("java", trace["language"]);
        var all = Frames(trace);
        Assert.Equal<JSONValue?>("total([1, 2, 3])", all.First()["enter"]?["text"]);
        Assert.Equal<JSONValue>([0, 1, 2], all.Select(f => f["loop"]).OfType<JSONValue>().ToList());
        Assert.Equal<JSONValue?>(6, all.Last()["exit"]);
        Assert.Equal<JSONValue?>(7, all.Last()["line"]);
        Assert.All(all, f => Assert.Null(f["error"]));
        // The cache is built by an earlier test or here; a warm record is well under the board's 1.5 s.
        Console.WriteLine($"Java record took {elapsed}");
    }

    [Fact]
    public async Task AnOffByOneIsRecordedWithTheWrongAnswerItGave()
    {
        await RequireJava();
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
        await RequireJava();
        var outcomes = await recorder.Record([Request(Raises, stops: true)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Null(actual);
        Assert.Null(trace["result"]);
        var last = Frames(trace).LastOrDefault();
        Assert.NotNull(last);
        Assert.Equal<JSONValue?>("ArrayIndexOutOfBoundsException: Index 3 out of bounds for length 3", last["error"]);
        Assert.Equal<JSONValue?>(5, last["line"]);
        Assert.All(Frames(trace).SkipLast(1), f => Assert.Null(f["error"]));
    }

    [Fact]
    public async Task ARunThatThrowsWithoutStopsIsRefused()
    {
        await RequireJava();
        var outcomes = await recorder.Record([Request(Raises)], dossier);
        Assert.Equal("error", TraceRecorderTests.Refused(outcomes).Code);
    }

    [Fact]
    public async Task CodeThatDoesNotCompileIsRefused()
    {
        await RequireJava();
        var outcomes = await recorder.Record([Request("class Solution { public int total(int[] nums) { return x; } }")], dossier);
        var refused = TraceRecorderTests.Refused(outcomes);
        Assert.True(refused.Code == "error" && refused.Why.Contains("does not compile"), refused.ToString());
    }

    [Fact]
    public async Task ARecordAfterOneThatDoesNotCompileIsRecorded()
    {
        await RequireJava();
        var broken = Request("class Solution { public int total(int[] nums) { return x; } }");
        var outcomes = await recorder.Record([broken, Request(Correct), broken, Request(OffByOne)], dossier);
        Assert.Equal("error", TraceRecorderTests.Refused(outcomes, 0).Code);
        Assert.Equal<JSONValue?>(6, TraceRecorderTests.Recorded(outcomes, 1).Actual);
        Assert.Equal("error", TraceRecorderTests.Refused(outcomes, 2).Code);
        Assert.Equal<JSONValue?>(3, TraceRecorderTests.Recorded(outcomes, 3).Actual);
    }

    [Fact]
    public async Task EveryRequestOfACallIsAnsweredInOrderInOneProcess()
    {
        await RequireJava();
        _ = await recorder.CanRecord(CodeLanguage.Java);   // the cache, built once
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
        Budgets.WithinBudget(elapsed < TimeSpan.FromSeconds(4), $"{elapsed}");
    }

    [Fact]
    public async Task ACallWithPythonAndJavaGoesToEachRecorder()
    {
        await RequireJava();
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var python = new RunRecordRequest(TraceRecorderTests.Correct, "running-sum", "example-2", nums, stops: false);
        var outcomes = await recorder.Record([Request(OffByOne), python], dossier);
        var java = TraceRecorderTests.Recorded(outcomes, 0).Trace;
        var py = TraceRecorderTests.Recorded(outcomes, 1).Trace;
        Assert.Equal<JSONValue?>("java", java["language"]);
        Assert.Equal<JSONValue?>("python", py["language"]);
    }

    [Fact]
    public async Task ARunTooLongToStepIsRefusedWithTheRecordersCode()
    {
        await RequireJava();
        var code = """
            class Solution {
                public int total(int[] nums) {
                    int i = 0;
                    while (i < 5000) {
                        i++;
                    }
                    return i;
                }
            }
            """;
        var outcomes = await roomy.Record([Request(code)], dossier);
        Assert.Equal("too-long", TraceRecorderTests.Refused(outcomes).Code);
    }

    [Fact]
    public async Task ARunThatNeverStopsIsTooSlow()
    {
        await RequireJava();
        // One call into the library that never comes back to a line of the code: the recorder's own clock ends it.
        var code = """
            class Solution {
                public int total(int[] nums) {
                    java.util.stream.IntStream.iterate(0, x -> x + 1).filter(x -> x < 0).findFirst();
                    return 0;
                }
            }
            """;
        var outcomes = await recorder.Record([Request(code)], dossier);
        Assert.Equal("too-slow", TraceRecorderTests.Refused(outcomes).Code);
    }

    [Fact]
    public async Task TreesAreObjectsAndCallsEnterWithTheirValues()
    {
        await RequireJava();
        var depth = Fixtures.MakeDossier("max_depth", Fixtures.Function("max_depth", [("root", "TreeNode")], returns: "int"));
        var code = """
            class Solution {
                public int maxDepth(TreeNode root) {
                    if (root == null) return 0;
                    return 1 + Math.max(maxDepth(root.left), maxDepth(root.right));
                }
            }
            """;
        var request = new RunRecordRequest(code, "yours", "example-1",
            [new JSONValue.Array([3, 9, 20, JSONValue.NullValue, JSONValue.NullValue, 15, 7])], stops: false, CodeLanguage.Java);
        var outcomes = await recorder.Record([request], depth);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(3, actual);
        var enters = Frames(trace).Select(f => f["enter"]?["text"]?.StringValue).OfType<string>().ToList();
        Assert.Equal(["maxDepth(3)", "maxDepth(9)", "maxDepth(null)"], enters.Take(3));
        var root = Frames(trace).First()["new"]?["o2"];
        Assert.Equal<JSONValue?>("TreeNode", root?["type"]);
        Assert.Equal<JSONValue?>(3, root?["fields"]?["val"]);
    }

    [Fact]
    public async Task ANullPointerStopsWithItsOwnWordsAndACaughtErrorGoesOn()
    {
        await RequireJava();
        var code = """
            class Solution {
                public static int total(int[] nums) {
                    int s = 0;
                    try {
                        Integer.parseInt("x");
                    } catch (NumberFormatException e) {
                        s = -1;
                    }
                    int[] none = null;
                    return s + first(none);
                }

                static int first(int[] a) {
                    return a[0];
                }
            }
            """;
        var outcomes = await recorder.Record([Request(code, stops: true)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Null(actual);
        var all = Frames(trace);
        Assert.Contains(all, f => f["line"] is JSONValue.Int { Value: 7 } && f["set"]?["s"] is JSONValue.Int { Value: -1 });
        Assert.Equal<JSONValue?>(14, all.Last()["line"]);
        Assert.Equal<JSONValue?>("NullPointerException: Cannot load from int array because \"a\" is null", all.Last()["error"]);
    }

    [Fact]
    public async Task ALoopOnOneLineStillHasItsPasses()
    {
        await RequireJava();
        var code = """
            class Solution {
                public int total(int[] nums) {
                    int s = 0;
                    for (int i = 0; i < nums.length; i++) s += nums[i];
                    return s;
                }
            }
            """;
        var outcomes = await recorder.Record([Request(code)], dossier);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(6, actual);
        Assert.Equal<JSONValue>([0, 1, 2], Frames(trace).Select(f => f["loop"]).OfType<JSONValue>().ToList());
    }

    [Fact]
    public async Task TheLearnersOwnTreeNodeIsTheOneUsed()
    {
        await RequireJava();
        var depth = Fixtures.MakeDossier("max_depth", Fixtures.Function("max_depth", [("root", "TreeNode")], returns: "int"));
        var code = """
            class TreeNode {
                int val;
                TreeNode left, right;
                TreeNode(int val) { this.val = val; }
            }

            class Solution {
                public int maxDepth(TreeNode root) {
                    if (root == null) return 0;
                    return 1 + Math.max(maxDepth(root.left), maxDepth(root.right));
                }
            }
            """;
        var request = new RunRecordRequest(code, "yours", "example-1", [new JSONValue.Array([1, JSONValue.NullValue, 2])], stops: false, CodeLanguage.Java);
        var outcomes = await recorder.Record([request], depth);
        var (trace, actual) = TraceRecorderTests.Recorded(outcomes);
        Assert.Equal<JSONValue?>(2, actual);
        // The harness built the tree with the learner's class: no frame of its constructor, which ran before the call.
        Assert.Equal<JSONValue?>("maxDepth", Frames(trace).First()["enter"]?["fn"]);
    }

    [Fact]
    public async Task AClassThatRunsNoLineOfItsOwnIsRefused()
    {
        await RequireJava();
        var design = Fixtures.MakeDossier("counter", new Signature.Design(new DesignSignature("Counter", [], [])));
        var request = new RunRecordRequest("class Counter {}\n", "yours", "example-1",
            [new List<JSONValue> { "Counter" }, new List<JSONValue> { new List<JSONValue>() }], stops: false, language: CodeLanguage.Java);
        var refused = TraceRecorderTests.Refused(await recorder.Record([request], design));
        Assert.Equal("error", refused.Code);
        Assert.Equal("Counter ran no line of its own", refused.Why);
    }

    [Fact]
    public async Task AWarmRecordReachesTheBoardInTime()
    {
        await RequireJava();
        _ = await recorder.CanRecord(CodeLanguage.Java);   // the cache, built once
        for (var i = 0; i < 3; i++)
        {
            var started = Stopwatch.StartNew();
            var outcomes = await recorder.Record([Request(Correct)], dossier);
            var elapsed = started.Elapsed;
            TraceRecorderTests.Recorded(outcomes);
            Console.WriteLine($"A warm Java record took {elapsed}");
            Budgets.WithinBudget(elapsed < TimeSpan.FromMilliseconds(1500), $"{elapsed}");
        }
    }

    [Fact]
    public void AFreePortIsALoopbackPort()
    {
        var port = JavaRecorderCache.FreeLoopbackPort();
        Assert.True(port is > 0);
    }

    // MARK: - A class question

    /// Tally, written for these tests: the test makes it, adds 2 and 5, and asks the total.
    private const string TallyCode = "import java.util.*;\n\nclass Tally {\n    private List<Integer> seen;\n    private int count;\n\n    public Tally() {\n        seen = new ArrayList<>();\n        count = 0;\n    }\n\n    public void add(int x) {\n        seen.add(x);\n        count += 1;\n    }\n\n    public int total() {\n        int s = 0;\n        for (int x : seen) {\n            s += x;\n        }\n        return s;\n    }\n}\n";

    [Fact]
    public async Task AClassRunIsRecordedCallByCall()
    {
        await RequireJava();
        var (trace, actual) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Java)], Tally.Dossier));
        Assert.Equal<JSONValue?>(Tally.Answer, actual);
        Assert.Equal<JSONValue?>(Tally.Answer, trace["result"]);
        Assert.Equal<JSONValue?>("Tally", trace["entry"]);
        Assert.Equal(Tally.Texts, Fixtures.BottomCalls(trace).Select(b => b.Enter["text"]!).ToList());
        Assert.Equal<JSONValue?>(7, Fixtures.BottomCalls(trace).Last().Exit);
    }

    [Fact]
    public async Task TheObjectComesFirstAndKeepsItsId()
    {
        await RequireJava();
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Java)], Tally.Dossier));
        var firsts = Fixtures.BottomCalls(trace).Select(b => b.Enter["args"]?.ArrayValue?.FirstOrDefault()?.ArrayValue).OfType<List<JSONValue>>().ToList();
        Assert.Equal(Tally.Texts.Count, firsts.Count);
        Assert.Equal(["this"], firsts.Select(a => a[0].StringValue).Distinct().ToList());
        Assert.Single(firsts.Select(a => a[^1]).Distinct());
    }

    [Fact]
    public async Task NothingAfterTheLastCallIsRecorded()
    {
        await RequireJava();
        var (trace, _) = TraceRecorderTests.Recorded(await recorder.Record([Tally.Request(TallyCode, CodeLanguage.Java)], Tally.Dossier));
        var called = Frames(trace).Select(f => f["enter"]?["fn"]?.StringValue).OfType<string>().ToHashSet();
        Assert.True(called.SetEquals(["Tally", "add", "total"]), string.Join(", ", called));   // the constructor by the language's own name
        Assert.Equal<JSONValue?>(7, Frames(trace).Last()["exit"]);
    }

    [Fact]
    public async Task CatalogMedianIsRecorded()
    {
        await RequireJava();
        var example = Median.Example("java");
        var request = new RunRecordRequest(example.Code, "two-heaps", "example-1", example.Args, stops: false, language: CodeLanguage.Java);
        Median.Check(await recorder.Record([request], Median.Dossier), "java", example.Calls, example.Expected);
    }
}
