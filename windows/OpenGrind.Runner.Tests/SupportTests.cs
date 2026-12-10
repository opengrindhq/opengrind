using System.Diagnostics;
using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// Naming, spec, toolchains, sandbox.
public class SupportTests
{
    private static JSONValue L(params JSONValue[] items) => new List<JSONValue>(items);

    [Fact]
    public void CamelCase()
    {
        Assert.Equal("twoSum", Naming.CamelCase("two_sum"));
        Assert.Equal("get", Naming.CamelCase("get"));
        Assert.Equal("addNum2", Naming.CamelCase("add_num_2"));
        Assert.Equal("twoSum", Naming.CamelCase("twoSum"));
        Assert.Equal("privateName", Naming.CamelCase("_private_name"));
        Assert.Equal("two_sum", Naming.Member("two_sum", CodeLanguage.Python));
        Assert.Equal("twoSum", Naming.Member("two_sum", CodeLanguage.Java));
    }

    [Fact]
    public void SpecUsesEachLanguagesNames()
    {
        var design = new Signature.Design(new DesignSignature(
            "MedianFinder", [],
            [
                new DesignSignature.Method("add_num", [new Param("num", new OpenGrind.Core.ValueType.Int())], new OpenGrind.Core.ValueType.Void()),
                new DesignSignature.Method("find_median", [], new OpenGrind.Core.ValueType.Double()),
            ]));
        var python = new HarnessSpec(design, CodeLanguage.Python, "solution.py", [], outputLimit: 10);
        Assert.Equal("MedianFinder", python.Entry);
        Assert.Equal(new Dictionary<string, string> { ["add_num"] = "add_num", ["find_median"] = "find_median" }, python.MethodNames);
        var java = new HarnessSpec(design, CodeLanguage.Java, "MedianFinder.java", [], outputLimit: 10);
        Assert.Equal(new Dictionary<string, string> { ["add_num"] = "addNum", ["find_median"] = "findMedian" }, java.MethodNames);
        var function = new HarnessSpec(Fixtures.TwoSum.Signature, CodeLanguage.JavaScript, "solution.js", Fixtures.TwoSumTests, outputLimit: 10);
        Assert.Equal("twoSum", function.Entry);
        Assert.Equal(3, function.Tests.Count);
    }

    [Fact]
    public void DesignOperationsAreNormalisedToTheSignaturesNames()
    {
        var design = new Signature.Design(new DesignSignature(
            "MedianFinder", [],
            [new DesignSignature.Method("add_num", [new Param("num", new OpenGrind.Core.ValueType.Int())], new OpenGrind.Core.ValueType.Void())]));
        List<JSONValue> args = [L("MedianFinder", "addNum", "add_num", "mystery"), L(L(), L(1), L(2), L())];
        var normalized = HarnessSpec.NormalizedArguments(args, design);
        Assert.Equal(new List<JSONValue> { L("MedianFinder", "add_num", "add_num", "mystery"), L(L(), L(1), L(2), L()) }, normalized);
        // Function problems are left alone.
        Assert.Equal(new List<JSONValue> { L(1, 2), 3 }, HarnessSpec.NormalizedArguments([L(1, 2), 3], Fixtures.TwoSum.Signature));
    }

    [Fact]
    public void JavaOwnListNodeDetectionIgnoresComments()
    {
        Assert.False(JavaAdapter.DeclaresClass("ListNode", "/**\n * class ListNode {\n */\nclass Solution {}"));
        Assert.False(JavaAdapter.DeclaresClass("ListNode", "// class ListNode\nclass Solution {}"));
        Assert.False(JavaAdapter.DeclaresClass("ListNode", "class ListNodeHelper {}"));
        Assert.True(JavaAdapter.DeclaresClass("ListNode", "class Solution {}\nclass ListNode { int val; }"));
    }

    [Fact]
    public void JavaOnlyATopLevelListNodeReplacesTheHarnesss()
    {
        Assert.False(JavaAdapter.DeclaresClass("ListNode", "class LRUCache {\n    class ListNode { int key; }\n}"));
        Assert.False(JavaAdapter.DeclaresClass("TreeNode", "class Solution {\n    private static class TreeNode { int val; }\n}"));
        // Braces and "class" inside literals and comments don't count.
        Assert.False(JavaAdapter.DeclaresClass("ListNode", "class Solution {\n    String s = \"}\"; char c = '}'; /* } */\n    class ListNode {}\n}"));
        Assert.False(JavaAdapter.DeclaresClass("ListNode", "class Solution {\n    String s = \"\"\"\n        }\n        \"\"\";\n    class ListNode {}\n}"));
        Assert.False(JavaAdapter.DeclaresClass("ListNode", "class Solution { String s = \"class ListNode\"; }"));
        Assert.True(JavaAdapter.DeclaresClass("ListNode", "class Solution {\n    String s = \"{\";\n}\nclass ListNode { int val; }"));
        Assert.True(JavaAdapter.DeclaresClass("TreeNode", "public class Solution { int x; }\n\nclass TreeNode {\n    int val; TreeNode left, right;\n}"));
    }

    [Fact]
    public void JavaVersionParsing()
    {
        Assert.Equal("26.0.2.1", ToolchainLocator.JavaVersion("openjdk version \"26.0.2.1\" 2026-08-18\nOpenJDK Runtime Environment"));
        Assert.Equal("1.8.0_402", ToolchainLocator.JavaVersion("java version \"1.8.0_402\""));
        Assert.Null(ToolchainLocator.JavaVersion("Unable to locate a Java Runtime."));
        Assert.Equal(8, ToolchainLocator.JavaMajor("1.8.0_402"));
        Assert.Equal(11, ToolchainLocator.JavaMajor("11.0.2"));
        Assert.Equal(26, ToolchainLocator.JavaMajor("26.0.2.1"));
    }

    /// The Mac's version puts Homebrew before the system directories. On Windows the order is the `PATH`'s own, and the Store's
    /// app-execution aliases (a `WindowsApps` folder, whose `python.exe` opens the Store instead of running) are never candidates.
    [Fact]
    public void PathEntriesComeBeforeHomebrewAndSystemDirectoriesLast()
    {
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-path-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        var first = Path.Combine(root, "first");
        var second = Path.Combine(root, "second");
        var store = root + "\\WindowsApps";
        try
        {
            foreach (var directory in new[] { first, second, store })
            {
                Directory.CreateDirectory(directory);
                File.WriteAllText(Path.Combine(directory, "opengrind-fake-tool.exe"), "MZ");
            }
            var found = ToolchainLocator.Candidates("opengrind-fake-tool.exe", new Dictionary<string, string> { ["PATH"] = $"{store};{first};{second};{Path.Combine(root, "missing")}" }).ToList();
            Assert.Equal([Path.Combine(first, "opengrind-fake-tool.exe"), Path.Combine(second, "opengrind-fake-tool.exe")], found);
        }
        finally
        {
            foreach (var directory in new[] { first, second, store, root })
                try { Directory.Delete(directory, recursive: true); } catch { }
        }
    }

    [Fact]
    public async Task DetectedToolchainsAreUsable()
    {
        foreach (var toolchain in await Fixtures.SharedRunner.Toolchains())
        {
            Assert.True(File.Exists(toolchain.Executable), $"{toolchain}");
            Assert.False(string.IsNullOrEmpty(toolchain.Version));
            if (toolchain.Language == CodeLanguage.Java) Assert.NotNull(toolchain.Compiler);
            // The Mac's C++ toolchain also names its SDK; the Windows one has none (`Toolchain.Sysroot` stays null).
        }
    }

    /// The Mac checks the sandbox-exec profile text. Here the sandbox is the AppContainer: it exists and can be given a folder.
    [Fact]
    public void SandboxProfile()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "the AppContainer exists on Windows only");
        Assert.NotEqual(0, Sandbox.ContainerSid);
        var folder = Path.Combine(Path.GetTempPath(), $"opengrind-sandbox-profile-{Guid.NewGuid().ToString().ToUpperInvariant()}");
        try
        {
            Directory.CreateDirectory(folder);
            Assert.True(Sandbox.GrantWrite(folder), "the container may write in the run folder");
        }
        finally
        {
            try { Directory.Delete(folder, recursive: true); } catch { }
        }
    }

    [Fact]
    public void WorkspaceUsesTheRealPath()
    {
        var workspace = Workspace.Create(Path.GetTempPath());
        try
        {
            // Every link on the way is resolved: asking again for the real path changes nothing.
            Assert.Equal(workspace.Path, Workspace.RealPath(workspace.Path));
            Assert.True(Directory.Exists(workspace.Path));
            workspace.Write("a.txt", new string('x', 10_000) + "END");
            Assert.Equal("END", workspace.Tail("a.txt", limit: 3));
            Assert.Equal("xxxxx", workspace.Read("a.txt", limit: 5));
            Assert.Null(workspace.Read("missing.txt"));
        }
        finally
        {
            workspace.Remove();
        }
    }

    /// The Mac starts `/bin/sleep`; here it is `ping.exe`, which runs as long as it is asked to. A killed job's process ends with
    /// exit code 1 (`TerminateJobObject`), not a signal.
    [Fact]
    public async Task ChildProcessFootprintAndGroupKill()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "starts a Windows process");
        var directory = Path.GetTempPath();
        var output = Path.Combine(directory, $"opengrind-child-{Guid.NewGuid().ToString().ToUpperInvariant()}.txt");
        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        try
        {
            var child = ChildProcess.Spawn(new ChildProcess.Launch
            {
                Executable = Path.Combine(system, "ping.exe"),
                Arguments = ["-n", "600", "127.0.0.1"],
                Environment = new Dictionary<string, string> { ["SystemRoot"] = Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows" },
                Directory = directory,
                StdoutPath = output,
            });
            try
            {
                Assert.Null(child.PollExit());
                await Fixtures.Eventually(() => Task.FromResult(child.GroupFootprint() > 0), "the job to count the process's memory");
                using (var process = Process.GetProcessById(child.Pid))
                    Assert.Equal(ProcessPriorityClass.BelowNormal, process.PriorityClass);
                var started = Stopwatch.GetTimestamp();
                var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromMilliseconds(200) });
                Assert.Equal(new Termination.Killed(new KillReason.Timeout()), termination);
                Assert.True(Stopwatch.GetElapsedTime(started) < TimeSpan.FromSeconds(60), "killed at its deadline, not left to run its 600 pings");
                Assert.Equal(new ChildProcess.Exit.Exited(1), child.PollExit());
            }
            finally
            {
                child.Close();
            }
        }
        finally
        {
            try { File.Delete(output); } catch { }
        }
    }
}
