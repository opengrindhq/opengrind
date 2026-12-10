using OpenGrind.Core;

namespace OpenGrind.Runner.Tests;

public class LinuxChildProcessTests
{
    private static void RequireLinux()
    {
        if (!OperatingSystem.IsLinux()) Assert.Skip("POSIX Linux runner tests run on Linux only");
    }

    [Fact]
    public async Task SpawnCapturesStdoutStderrAndCleanEnvironment()
    {
        RequireLinux();
        var workspace = Workspace.Create(TestCaches.Runs);
        const string sentinelKey = "OPENGRIND_TEST_PARENT_SECRET";
        Environment.SetEnvironmentVariable(sentinelKey, "do-not-leak");
        try
        {
            var child = ChildProcess.Spawn(new ChildProcess.Launch
            {
                Executable = "/bin/sh",
                Arguments = ["-c", "echo out_line; echo err_line >&2; env"],
                Environment = new Dictionary<string, string> { ["PATH"] = "/usr/bin:/bin", ["OG_ONLY"] = "yes" },
                Directory = workspace.Path,
                StdoutPath = workspace.File("out.txt"),
                StderrPath = workspace.File("err.txt"),
            });
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(10) });
            Assert.Equal(new Termination.Finished(new ChildProcess.Exit.Exited(0)), termination);
            var stdout = workspace.Read("out.txt") ?? "";
            var stderr = workspace.Read("err.txt") ?? "";
            Assert.Contains("out_line", stdout);
            Assert.Contains("OG_ONLY=yes", stdout);
            Assert.DoesNotContain(sentinelKey, stdout);
            Assert.DoesNotContain("do-not-leak", stdout);
            Assert.Contains("err_line", stderr);
        }
        finally
        {
            Environment.SetEnvironmentVariable(sentinelKey, null);
            workspace.Remove();
        }
    }

    [Fact]
    public void WorkspaceRealPathResolvesParentSymlinks()
    {
        RequireLinux();
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-symlink-{Guid.NewGuid():N}");
        var realDir = Path.Combine(root, "real");
        var subDir = Path.Combine(realDir, "sub");
        var linkDir = Path.Combine(root, "link");
        try
        {
            Directory.CreateDirectory(subDir);
            Directory.CreateSymbolicLink(linkDir, realDir);
            var resolved = Workspace.RealPath(Path.Combine(linkDir, "sub"));
            var expected = Workspace.RealPath(subDir);
            Assert.NotNull(resolved);
            Assert.NotNull(expected);
            Assert.Equal(expected, resolved);
            Assert.DoesNotContain("/link/", resolved);
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { }
        }
    }

    [Fact]
    public async Task KillGroupStopsGrandchildOnTimeout()
    {
        RequireLinux();
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var child = ChildProcess.Spawn(new ChildProcess.Launch
            {
                Executable = "/bin/sh",
                Arguments = ["-c", "sleep 60 & echo $! > child.pid; sleep 60"],
                Environment = new Dictionary<string, string> { ["PATH"] = "/usr/bin:/bin" },
                Directory = workspace.Path,
                StdoutPath = workspace.File("out.txt"),
            });
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromMilliseconds(800) });
            Assert.Equal(new Termination.Killed(new KillReason.Timeout()), termination);
            var pidText = (workspace.Read("child.pid") ?? "").Trim();
            Assert.True(int.TryParse(pidText, out var grandchildPid), $"expected grandchild pid, got '{pidText}'");
            var deadline = DateTime.UtcNow.AddSeconds(2);
            while (Directory.Exists($"/proc/{grandchildPid}") && DateTime.UtcNow < deadline)
                await Task.Delay(25);
            Assert.False(Directory.Exists($"/proc/{grandchildPid}"), $"grandchild {grandchildPid} survived KillGroup");
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public async Task GroupFootprintDetectsMemoryAllocation()
    {
        RequireLinux();
        var python = new[] { "/usr/bin/python3", "/bin/python3" }.FirstOrDefault(File.Exists);
        if (python is null) Assert.Skip("python3 not installed");
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var child = ChildProcess.Spawn(new ChildProcess.Launch
            {
                Executable = python,
                Arguments = ["-c", "import time; a = bytearray(48 * 1024 * 1024)\nfor i in range(0, len(a), 4096): a[i] = 1\ntime.sleep(5)"],
                Environment = new Dictionary<string, string> { ["PATH"] = "/usr/bin:/bin" },
                Directory = workspace.Path,
                StdoutPath = workspace.File("out.txt"),
            });
            var termination = await Supervision.Supervise(child, new Watch
            {
                Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(10),
                MemoryLimit = 16UL << 20,
            });
            Assert.IsType<Termination.Killed>(termination);
            Assert.IsType<KillReason.Memory>(((Termination.Killed)termination).Reason);
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public void LinuxSignalsNormalizeSigbusAndCompileFlagsIncludeLibcxx()
    {
        RequireLinux();
        Assert.Equal(Signals.SIGBUS, Signals.FromPosixSignal(7));
        Assert.NotEqual(Signals.SIGBUS, Signals.FromPosixSignal(10)); // Linux SIGUSR1 must not collide with canonical SIGBUS
        Assert.Equal(Signals.SIGSEGV, Signals.FromPosixSignal(11));
        Assert.Contains("-stdlib=libc++", Executables.CompileFlags);
    }

    [Fact]
    public void CloseReapsChildWithoutPollExit()
    {
        RequireLinux();
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var child = ChildProcess.Spawn(new ChildProcess.Launch
            {
                Executable = "/bin/sleep",
                Arguments = ["60"],
                Environment = new Dictionary<string, string> { ["PATH"] = "/usr/bin:/bin" },
                Directory = workspace.Path,
                StdoutPath = workspace.File("out.txt"),
            });
            var pid = child.Pid;
            Assert.True(Directory.Exists($"/proc/{pid}"));
            child.Close();
            // After Close(), the child must be killed AND reaped (not lingering as a zombie in /proc).
            Assert.False(Directory.Exists($"/proc/{pid}"), $"pid {pid} leaked as a zombie after Close()");
        }
        finally
        {
            workspace.Remove();
        }
    }
}
