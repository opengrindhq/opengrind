using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// Limits and failure modes.
public class LimitsTests
{
    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    private static readonly Signature HogSignature = Fixtures.Function("hog", [("n", "int")], returns: "int");

    [Theory, MemberData(nameof(Languages))]
    public async Task MemoryHogHitsTheMemoryLimit(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(
            perTestTimeout: TimeSpan.FromSeconds(10), totalTimeout: TimeSpan.FromSeconds(20), memoryLimitMB: 256));
        var code = language switch
        {
            CodeLanguage.Python => "def hog(n):\n    data = []\n    while True:\n        data.append(b'x' * 10_000_000)\n",
            CodeLanguage.Cpp => "class Solution {\npublic:\n    int hog(int n) {\n        vector<string> data;\n        while (true) data.emplace_back(10000000, 'x');\n    }\n};\n",
            CodeLanguage.Java => "class Solution {\n    public int hog(int n) {\n        List<int[]> data = new ArrayList<>();\n        while (true) data.add(new int[2_500_000]);\n    }\n}\n",
            CodeLanguage.JavaScript => "function hog(n) {\n    const data = [];\n    while (true) data.push(new Array(1000000).fill(n));\n}\n",
            _ => "",
        };
        var result = await runner.Run(code, language, Fixtures.MakeDossier("hog", HogSignature),
            [Fixtures.Test("hog", [1], 0), Fixtures.Test("next", [2], 0)]);
        Assert.True(result.Status == RunResult.StatusType.MemoryLimit, result.DebugText);
        Assert.True(result.Cases.First().Error?.StartsWith("Memory limit exceeded", StringComparison.Ordinal) == true, result.DebugText);
    }

    [Fact]
    public async Task OutputFloodIsStopped()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(
            perTestTimeout: TimeSpan.FromSeconds(600), totalTimeout: TimeSpan.FromSeconds(600), outputLimitTotalBytes: 1 << 20));
        var code = "class Solution {\npublic:\n    int hog(int n) {\n        while (true) cout << \"spam spam spam\\n\";\n    }\n};\n";
        var result = await runner.Run(code, CodeLanguage.Cpp, Fixtures.MakeDossier("hog", HogSignature), [Fixtures.Test("flood", [1], 0)]);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        Assert.True(result.Cases.First().Error?.StartsWith("Output limit exceeded", StringComparison.Ordinal) == true);
        Assert.True(result.Cases.First().Stdout.StartsWith("spam spam spam", StringComparison.Ordinal));
        Assert.True(result.WallTimeMs < 60_000, "stopped by the output limit, not by its 600 s time limit");
    }

    [Fact]
    public async Task OnlyTheSlowTestTimesOut()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(1)));
        var code = "def hog(n):\n    while n == 2:\n        pass\n    return n\n";
        var result = await runner.Run(code, CodeLanguage.Python, Fixtures.MakeDossier("hog", HogSignature),
            [Fixtures.Test("a", [1], 1), Fixtures.Test("slow", [2], 2), Fixtures.Test("c", [3], 3)]);
        Assert.True(result.Status == RunResult.StatusType.Timeout, result.DebugText);
        Assert.True(result.Cases[0].Passed);
        Assert.Equal("Timed out: took longer than 1 s", result.Cases[1].Error);
        Assert.Equal("Not run: stopped after test 2 (timeout)", result.Cases[2].Error);
        // What a reader goes by: one outcome per test, never the words above.
        Assert.Equal([CaseResult.OutcomeType.Passed, CaseResult.OutcomeType.Timeout, CaseResult.OutcomeType.NotRun], result.Cases.Select(c => c.Status).ToList());
        Assert.Equal(["c"], new RunBrief(result, Fixtures.MakeDossier("hog", HogSignature)).NotRunIDs);
    }

    [Fact]
    public async Task TheRunAsAWholeHasATimeLimitToo()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(
            perTestTimeout: TimeSpan.FromSeconds(5), totalTimeout: TimeSpan.FromSeconds(6)));
        // Each test takes 2 s: fine alone, too slow together, however long the Python start-up takes here.
        var code = "import time\ndef hog(n):\n    time.sleep(2)\n    return n\n";
        var tests = Enumerable.Range(1, 5).Select(i => Fixtures.Test($"t{i}", [i], i)).ToList();
        var result = await runner.Run(code, CodeLanguage.Python, Fixtures.MakeDossier("hog", HogSignature), tests);
        Assert.True(result.Status == RunResult.StatusType.Timeout, result.DebugText);
        Assert.True(result.Cases[0].Passed, result.DebugText);
        // Which test runs out of time depends on start-up time; the one that does says why, and the rest don't run.
        var stopped = result.Cases.FindIndex(c => !c.Passed);
        Assert.True(stopped >= 0, result.DebugText);
        Assert.True(result.Cases[stopped].Error == "Timed out: all the tests together took longer than 6 s", result.DebugText);
        Assert.True(result.Cases.Skip(stopped + 1).All(c => c.Error?.StartsWith("Not run", StringComparison.Ordinal) == true));
        Assert.True(result.Cases[stopped].Status == CaseResult.OutcomeType.Timeout && result.Cases.Skip(stopped + 1).All(c => c.Status == CaseResult.OutcomeType.NotRun));
    }

    [Fact]
    public void DurationsReadNaturally()
    {
        Assert.Equal("2 s", RunJob.Format(TimeSpan.FromSeconds(2)));
        Assert.Equal("1.5 s", RunJob.Format(TimeSpan.FromMilliseconds(1500)));
        Assert.Equal("750 ms", RunJob.Format(TimeSpan.FromMilliseconds(750)));
    }

    /// On the Mac, `sandbox: false` lets the code start a process, and the timeout kills the whole process group. Here the Job Object
    /// holds the code to its one process whatever the sandbox setting (`Launcher.Launch`), so the code starts nothing: the same
    /// intent is that the timed-out process itself is gone, killed with its job.
    [Fact]
    public async Task TimeoutKillsEveryProcessTheCodeStarted()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(1), sandbox: false));
        var pidFile = Path.Combine(Path.GetTempPath(), $"opengrind-pid-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        try
        {
            var code = "import os\ndef spawn(path):\n    with open(path, 'w') as f:\n        f.write(str(os.getpid()))\n    while True:\n        pass\n";
            var dossier = Fixtures.MakeDossier("spawn", Fixtures.Function("spawn", [("path", "string")], returns: "int"));
            var result = await runner.Run(code, CodeLanguage.Python, dossier, [Fixtures.Test("spawn", [pidFile], 0)]);
            Assert.True(result.Status == RunResult.StatusType.Timeout, result.DebugText);
            Assert.True(int.TryParse(File.Exists(pidFile) ? File.ReadAllText(pidFile) : "", out var pid), "the code wrote its process id");
            await Fixtures.Eventually(() => Task.FromResult(!IsRunning(pid)), $"the process of the candidate's code (pid {pid}) is gone");
        }
        finally
        {
            try { File.Delete(pidFile); } catch { }
        }
    }

    private static bool IsRunning(int pid)
    {
        try
        {
            using var process = Process.GetProcessById(pid);
            return !process.HasExited;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    [Fact]
    public async Task CancellingTheTaskStopsTheRun()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(600), totalTimeout: TimeSpan.FromSeconds(600)));
        var started = Stopwatch.GetTimestamp();
        using var cancel = new CancellationTokenSource();
        var task = Task.Run(() => runner.Run(TwoSumCode.InfiniteLoop(CodeLanguage.Python), CodeLanguage.Python, Fixtures.TwoSum, Fixtures.TwoSumTests, cancel.Token));
        await Task.Delay(800);  // waits: lets the run start before the cancel; a cancel before it starts ends the same way
        cancel.Cancel();
        var result = await task;
        Assert.True(Stopwatch.GetElapsedTime(started) < TimeSpan.FromSeconds(60), "stopped by the cancel, not by its 600 s limit");
        Assert.True(result.Status == RunResult.StatusType.InternalError && result.Message == "cancelled", result.DebugText);
    }

    [Fact]
    public async Task CodeThatFailsToLoadFailsEveryTest()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = "raise RuntimeError('bad setup')\n\ndef two_sum(nums, target):\n    return [0, 1]\n";
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        Assert.Equal("RuntimeError: bad setup (line 1)", result.Message);
        Assert.True(result.Cases.Count == 3 && result.Cases.All(c => c.Error == "RuntimeError: bad setup (line 1)"));
    }

    [Fact]
    public async Task MainGuardDoesNotRunAndTopLevelOutputIsKept()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var code = TwoSumCode.Correct(CodeLanguage.Python) + "\nprint('loaded')\nif __name__ == '__main__':\n    raise SystemExit('local test code')\n";
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Python, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.Equal("loaded\n", result.Cases.First().Stdout);
        Assert.Equal("", result.Cases[1].Stdout);
    }

    /// The Mac's message says `brew install openjdk`; this PC's says whether OpenGrind can download the runtime.
    [Fact]
    public async Task MissingToolchainIsUnavailable()
    {
        var runner = new LocalCodeRunner(toolchains: []);
        // SQL needs no toolchain, so it is the one language a PC with nothing installed can still run.
        Assert.Equal([CodeLanguage.Sql], await runner.AvailableLanguages());
        var result = await runner.Run("", CodeLanguage.Java, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.Equal(RunResult.StatusType.Unavailable, result.Status);
        Assert.True(result.Message?.Contains("Java isn't installed on this PC", StringComparison.Ordinal) == true, result.Message ?? "");
    }

    [Theory, MemberData(nameof(Languages))]
    public async Task NoTestsStillChecksTheCode(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var good = await Fixtures.SharedRunner.Run(TwoSumCode.Correct(language), language, Fixtures.TwoSum, []);
        Assert.True(good.Status == RunResult.StatusType.Passed && good.Cases.Count == 0, good.DebugText);
        var bad = await Fixtures.SharedRunner.Run(TwoSumCode.Broken(language), language, Fixtures.TwoSum, []);
        Assert.True(bad.Status == RunResult.StatusType.CompileError, bad.DebugText);
    }

    [Fact]
    public async Task ConcurrentRunsDoNotInterfere()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runs = Enumerable.Range(0, 8).Select(i =>
        {
            var code = i % 2 == 0 ? TwoSumCode.Correct(CodeLanguage.Python) : TwoSumCode.Wrong(CodeLanguage.Python);
            return Task.Run(() => Fixtures.SharedRunner.Run(code, CodeLanguage.Python, Fixtures.TwoSum, Fixtures.TwoSumTests));
        }).ToList();
        var results = await Task.WhenAll(runs);
        Assert.Equal(4, results.Count(r => r.Status == RunResult.StatusType.Passed));
        Assert.Equal(4, results.Count(r => r.Status == RunResult.StatusType.Failed));
    }

    [Fact]
    public async Task WorkDirectoriesAreRemoved()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-cleanup-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        try
        {
            var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(workDirectory: root));
            _ = await runner.Run(TwoSumCode.Correct(CodeLanguage.Python), CodeLanguage.Python, Fixtures.TwoSum, Fixtures.TwoSumTests);
            Assert.Empty(Directory.GetFileSystemEntries(root));
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { }
        }
    }
}

/// C++ runtime diagnostics.
public class CppDiagnosticsTests
{
    [Fact]
    public async Task SignedOverflowIsNamedWithItsLine()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var code = "class Solution {\npublic:\n    int twice(int x) {\n        return x * 2;\n    }\n};\n";
        var dossier = Fixtures.MakeDossier("twice", Fixtures.Function("twice", [("x", "int")], returns: "int"));
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Cpp, dossier,
            [Fixtures.Test("big", [2_000_000_000], 4_000_000_000), Fixtures.Test("small", [2], 4)]);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([false, true]), result.DebugText);
        Assert.Equal("Runtime error: signed integer overflow: 2000000000 * 2 cannot be represented in type 'int' (line 4)", result.Cases[0].Error);
    }

    [Fact]
    public async Task NullListNodeAccessIsNamed()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var code = "class Solution {\npublic:\n    int head(ListNode* node) {\n        return node->val;\n    }\n};\n";
        var dossier = Fixtures.MakeDossier("head", Fixtures.Function("head", [("node", "ListNode")], returns: "int"));
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Cpp, dossier,
            [Fixtures.Test("empty", [new List<JSONValue>()], 0), Fixtures.Test("one", [new List<JSONValue> { 5 }], 5)]);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([false, true]), result.DebugText);
        Assert.Equal("Runtime error: member access within null pointer of type 'ListNode' (line 4)", result.Cases[0].Error);
    }

    /// opengrind_hardening.hpp turns EXTENSIVE mode's bare trap into libc++'s message. It leans on two libc++ internal names: if they
    /// change, these errors become "a library check failed" and this test says so.
    [Fact]
    public async Task AFailedLibraryCheckPrintsItsMessage()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var code = """
            class Solution {
            public:
                int at(vector<int>& nums, int i) {
                    if (i < 0) return vector<int>().front();
                    return nums[i];
                }
            };

            """;
        var dossier = Fixtures.MakeDossier("at", Fixtures.Function("at", [("nums", "list<int>"), ("i", "int")], returns: "int"));
        List<TestCase> tests =
        [
            Fixtures.Test("past", [new List<JSONValue> { 1, 2, 3 }, 5], 0),
            Fixtures.Test("empty", [new List<JSONValue> { 1 }, -1], 0),
            Fixtures.Test("fine", [new List<JSONValue> { 1, 2, 3 }, 1], 2),
        ];
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Cpp, dossier, tests);
        Assert.True(result.Cases.Select(c => c.Passed).SequenceEqual([false, false, true]), result.DebugText);
        Assert.True(result.Cases[0].Error == "Runtime error: vector[] index out of bounds", result.DebugText);
        Assert.True(result.Cases[1].Error == "Runtime error: front() called on an empty vector", result.DebugText);
    }

    /// DEBUG hardening checks the whole tree on every erase: these 100,000 erases took 10.6 s in it, 3 ms without.
    [Fact]
    public async Task ErasingFromABigSetIsFast()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var code = """
            class Solution {
            public:
                int drain(int n) {
                    set<int> s;
                    for (int i = 0; i < n; i++) s.insert(i);
                    for (int i = 0; i < n; i++) s.erase(i);
                    return (int) s.size();
                }
            };

            """;
        var dossier = Fixtures.MakeDossier("drain", Fixtures.Function("drain", [("n", "int")], returns: "int"));
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(2), totalTimeout: TimeSpan.FromSeconds(30)));
        var result = await runner.Run(code, CodeLanguage.Cpp, dossier, [Fixtures.Test("big", [100_000], 0)]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
        Assert.True((result.Cases.FirstOrDefault()?.TimeMs ?? double.PositiveInfinity) < 500, result.DebugText);
    }

    [Fact]
    public async Task UnsupportedTypeExplainsWhatIsSupported()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var code = "class Solution {\npublic:\n    int count(map<int, int> m) { return m.size(); }\n};\n";
        var dossier = Fixtures.MakeDossier("count", Fixtures.Function("count", [("m", "list<int>")], returns: "int"));
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Cpp, dossier, [Fixtures.Test("t", [new List<JSONValue> { 1 }], 1)]);
        Assert.Equal(RunResult.StatusType.CompileError, result.Status);
        Assert.True(result.Message?.Contains("can't pass or return a value of type", StringComparison.Ordinal) == true, result.Message ?? "");
        Assert.True(result.Message?.Contains("map", StringComparison.Ordinal) == true);
    }

    [Fact]
    public async Task RedefiningListNodeGetsAHint()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var code = "struct ListNode { int val; ListNode* next; };\nclass Solution {\npublic:\n    int head(ListNode* node) { return node ? node->val : 0; }\n};\n";
        var dossier = Fixtures.MakeDossier("head", Fixtures.Function("head", [("node", "ListNode")], returns: "int"));
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Cpp, dossier, [Fixtures.Test("t", [new List<JSONValue> { 1 }], 1)]);
        Assert.Equal(RunResult.StatusType.CompileError, result.Status);
        Assert.True(result.Message?.Contains("already defined for you", StringComparison.Ordinal) == true, result.Message ?? "");
    }
}

/// Java specifics.
public class JavaSpecificsTests
{
    [Fact]
    public async Task PublicClassesAndOwnListNodeCompile()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Java);
        var code = """
            public class Solution {
                public List<Integer> values(ListNode head) {
                    List<Integer> out = new ArrayList<>();
                    for (; head != null; head = head.next) out.add(head.val);
                    return out;
                }
            }
            class ListNode {
                int val;
                ListNode next;
                ListNode(int val) { this.val = val; }
            }
            """;
        var dossier = Fixtures.MakeDossier("values", Fixtures.Function("values", [("head", "ListNode")], returns: "list<int>"));
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Java, dossier,
            [Fixtures.Test("t", [new List<JSONValue> { 1, 2 }], new List<JSONValue> { 1, 2 })]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task StaticMethodsWork()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Java);
        var code = "class Solution {\n    public static int twice(int x) { return 2 * x; }\n}\n";
        var dossier = Fixtures.MakeDossier("twice", Fixtures.Function("twice", [("x", "int")], returns: "int"));
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Java, dossier, [Fixtures.Test("t", [21], 42)]);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task ArgumentThatDoesNotFitTheDeclaredTypeIsExplained()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Java);
        var code = "class Solution {\n    public int twice(int x) { return 2 * x; }\n}\n";
        var dossier = Fixtures.MakeDossier("twice", Fixtures.Function("twice", [("x", "long")], returns: "long"));
        var result = await Fixtures.SharedRunner.Run(code, CodeLanguage.Java, dossier, [Fixtures.Test("t", [5_000_000_000], 10_000_000_000)]);
        Assert.True(result.Status == RunResult.StatusType.RuntimeError, result.DebugText);
        Assert.True(result.Cases.First().Error?.Contains("does not fit in an int", StringComparison.Ordinal) == true);
    }
}
