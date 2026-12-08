using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// A test's own time limit and a phase's Java stack. A test that sets neither runs as every test always has.
public class TestLimitTests
{
    private static readonly Signature Nap = Fixtures.Function("nap", [("ms", "int")], returns: "int");
    private const string Code = "import time\ndef nap(ms):\n    time.sleep(ms / 1000)\n    return ms\n";

    private static TestCase Limited(string id, int ms, TestTimeLimit? limit) =>
        new(id, [(JSONValue)ms], ms, timeMs: limit);

    private static TestTimeLimit.PerLanguage PerLanguage(params (string Language, int Ms)[] limits) =>
        new(limits.ToDictionary(l => l.Language, l => l.Ms));

    [Fact]
    public async Task ATestsOwnLimitReplacesTheRunnersPerTestLimit()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(1), totalTimeout: TimeSpan.FromSeconds(2)));
        List<TestCase> tests = [Limited("long", 1500, new TestTimeLimit.All(3000)), Limited("plain", 10, null)];
        var result = await runner.Run(Code, CodeLanguage.Python, Fixtures.MakeDossier("nap", Nap), tests);
        Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
    }

    [Fact]
    public async Task ACallThatReturnsOverItsLimitFailsItAsTimedOut()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(5)));
        List<TestCase> tests = [Limited("slow", 400, PerLanguage(("python", 100), ("java", 5000))), Limited("after", 1, null)];
        var result = await runner.Run(Code, CodeLanguage.Python, Fixtures.MakeDossier("nap", Nap), tests);
        Assert.True(result.Status == RunResult.StatusType.Timeout, result.DebugText);
        Assert.Equal(CaseResult.OutcomeType.Timeout, result.Cases[0].Status);
        Assert.True(result.Cases[0].Error?.StartsWith("Timed out: took", StringComparison.Ordinal) == true
            && result.Cases[0].Error?.EndsWith("over its limit of 100 ms", StringComparison.Ordinal) == true);
        Assert.True(result.Cases[1].Passed, "the tests after it still run");
    }

    [Fact]
    public async Task AKilledTestNamesItsOwnLimitNotTheSlack()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromMilliseconds(200)));
        var result = await runner.Run(Code, CodeLanguage.Python, Fixtures.MakeDossier("nap", Nap), [Limited("stuck", 4000, new TestTimeLimit.All(300))]);
        Assert.True(result.Cases[0].Error == "Timed out: took longer than 300 ms", result.DebugText);
    }

    [Fact]
    public async Task WithoutALimitATestKeepsTheRunnersOwn()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(1)));
        var result = await runner.Run(Code, CodeLanguage.Python, Fixtures.MakeDossier("nap", Nap), [Limited("slow", 1500, PerLanguage(("java", 5000)))]);
        Assert.True(result.Cases[0].Error == "Timed out: took longer than 1 s", result.DebugText);
    }

    [Fact]
    public void TheRunsLimitGrowsByEachLargeTestsLimit()
    {
        var job = new RunJob(LocalCodeRunner.ConfigurationType.ForTests(perTestTimeout: TimeSpan.FromSeconds(2), totalTimeout: TimeSpan.FromSeconds(10)),
            new Toolchain(CodeLanguage.Java, "test", "/usr/bin/true"), null, new Launcher(Sandboxed: false, StackKB: 8192));
        var large = new TestCase("big", [], JSONValue.NullValue, timeMs: PerLanguage(("java", 3000), ("python", 9000)));
        var plain = new TestCase("small", [], JSONValue.NullValue);
        Assert.Equal(TimeSpan.FromSeconds(2), job.PerTestTimeout(plain));
        Assert.True(job.PerTestTimeout(large) == TimeSpan.FromSeconds(5), "its limit in Java, and room for writing a long answer");
        Assert.Equal(TimeSpan.FromSeconds(20), job.TotalTimeout([plain, large, large]));
        Assert.Equal(TimeSpan.FromSeconds(10), job.TotalTimeout([plain]));
    }

    [Fact]
    public void AStackIsSentOnlyWhenAPhaseSetsOne()
    {
        List<TestCase> tests = [new TestCase("a", [], JSONValue.NullValue)];
        var plain = JSONValue.Parse(RunnerJson.Encode(new HarnessSpec(Nap, CodeLanguage.Java, "Solution.java", tests, outputLimit: 10)));
        Assert.Null(plain["stackMb"]);
        var small = JSONValue.Parse(RunnerJson.Encode(new HarnessSpec(Nap, CodeLanguage.Java, "Solution.java", tests, outputLimit: 10, stackMb: 8)));
        Assert.Equal(8, small["stackMb"]?.IntValue);
    }

    [Fact]
    public void RunsOfGroupsMergeIntoOne()
    {
        var a = new RunResult(RunResult.StatusType.Passed, CodeLanguage.Java, [], wallTimeMs: 5, message: null);
        var b = new RunResult(RunResult.StatusType.RuntimeError, CodeLanguage.Java, [], wallTimeMs: 7, message: "StackOverflowError");
        var merged = RunJob.Merged([a, b], CodeLanguage.Java);
        Assert.True(merged.Status == RunResult.StatusType.RuntimeError && merged.Message == "StackOverflowError" && merged.WallTimeMs == 12);
    }
}
