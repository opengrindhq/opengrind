using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The precompiled C++ runtime, kept between runs.
public class CppRuntimeCacheTests
{
    private static string TemporaryDirectory(string name) =>
        Path.Combine(Path.GetTempPath(), $"opengrind-{name}-{Guid.NewGuid().ToString().ToUpperInvariant()}");

    private static List<string> Entries(string directory) =>
        Directory.Exists(directory) ? Directory.GetFileSystemEntries(directory).ToList() : [];

    private static void Remove(params string[] directories)
    {
        foreach (var directory in directories)
        {
            try { Directory.Delete(directory, recursive: true); } catch { }
            try { File.Delete(directory); } catch { }
        }
    }

    [Fact]
    public async Task WarmUpBuildsTheCacheAndRunsUseIt()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        string cache = TemporaryDirectory("cache"), runs = TemporaryDirectory("runs");
        try
        {
            var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(workDirectory: runs, keepWorkDirectories: true, cacheDirectory: cache));

            Assert.True(await runner.WarmUp(CodeLanguage.Cpp));
            var entry = Assert.Single(Entries(cache));
            Assert.True(File.Exists(Path.Combine(entry, "opengrind_runtime.pch")));
            Assert.True(File.Exists(Path.Combine(entry, "opengrind_runtime.o")));

            var result = await runner.Run(TwoSumCode.Correct(CodeLanguage.Cpp), CodeLanguage.Cpp, Fixtures.TwoSum, Fixtures.TwoSumTests);
            Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
            // With the cache, the runtime's source isn't copied into the run directory.
            var run = Assert.Single(Entries(runs));
            Assert.False(File.Exists(Path.Combine(run, "opengrind_runtime.cpp")));
            Assert.True(await runner.WarmUp(CodeLanguage.Python));
        }
        finally
        {
            Remove(cache, runs);
        }
    }

    [Fact]
    public async Task ADamagedCacheEntryFallsBackAndIsRebuilt()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var cache = TemporaryDirectory("cache");
        try
        {
            var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(cacheDirectory: cache));
            Assert.True(await runner.WarmUp(CodeLanguage.Cpp));
            var entry = Assert.Single(Entries(cache));
            File.WriteAllText(Path.Combine(entry, "opengrind_runtime.pch"), "not a precompiled header");

            var result = await runner.Run(TwoSumCode.Correct(CodeLanguage.Cpp), CodeLanguage.Cpp, Fixtures.TwoSum, Fixtures.TwoSumTests);
            Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
            // The broken entry was dropped; the next warm-up builds a good one.
            Assert.False(Directory.Exists(entry));
            Assert.True(await runner.WarmUp(CodeLanguage.Cpp));
            var rebuilt = await runner.Run(TwoSumCode.Correct(CodeLanguage.Cpp), CodeLanguage.Cpp, Fixtures.TwoSum, Fixtures.TwoSumTests);
            Assert.Equal(RunResult.StatusType.Passed, rebuilt.Status);
        }
        finally
        {
            Remove(cache);
        }
    }

    [Fact]
    public async Task RunsWorkWithoutACache()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        // A file where the cache directory should be: the cache can't be created.
        var blocker = TemporaryDirectory("blocker");
        File.WriteAllBytes(blocker, []);
        try
        {
            var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(cacheDirectory: Path.Combine(blocker, "cache")));
            Assert.False(await runner.WarmUp(CodeLanguage.Cpp));
            var result = await runner.Run(TwoSumCode.Correct(CodeLanguage.Cpp), CodeLanguage.Cpp, Fixtures.TwoSum, Fixtures.TwoSumTests);
            Assert.True(result.Status == RunResult.StatusType.Passed, result.DebugText);
            var broken = await runner.Run(TwoSumCode.Broken(CodeLanguage.Cpp), CodeLanguage.Cpp, Fixtures.TwoSum, Fixtures.TwoSumTests);
            Assert.True(broken.Message?.StartsWith("Line 3: error: use of undeclared identifier", StringComparison.Ordinal) == true, broken.DebugText);
        }
        finally
        {
            Remove(blocker);
        }
    }

    [Fact]
    public async Task CompileErrorsLookTheSameWithTheCache()
    {
        await Fixtures.RequireInstalled(CodeLanguage.Cpp);
        var result = await Fixtures.SharedRunner.Run(TwoSumCode.Broken(CodeLanguage.Cpp), CodeLanguage.Cpp, Fixtures.TwoSum, Fixtures.TwoSumTests);
        Assert.True(result.Message?.StartsWith("Line 3: error: use of undeclared identifier 'undefinedThing'", StringComparison.Ordinal) == true, result.DebugText);
        Assert.False(result.Message?.Contains("cpp-runtime", StringComparison.Ordinal) == true);
    }
}
