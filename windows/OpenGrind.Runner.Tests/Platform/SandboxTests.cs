using OpenGrind.Core;

namespace OpenGrind.Runner.Tests;

/// The Windows sandbox itself: the AppContainer and the Job Object, tried with plain Windows programs, so a failure
/// here is the sandbox's and not a runtime's. The language-level checks (network, writes, processes from each runtime) are in
/// `RunnerBehaviourTests.SandboxBlocksNetworkWritesAndProcesses`; the limits are in `LimitsTests`.
public class SandboxTests
{
    private static void RequireWindows()
    {
        if (!OperatingSystem.IsWindows()) Assert.Skip("the AppContainer and the Job Object exist on Windows only");
    }

    private static string Cmd => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "cmd.exe");

    private static async Task<(Termination Termination, string Output)> RunCmd(string script, bool sandboxed, Workspace workspace, bool allowProcessCreation = false,
        int cpuSeconds = 30, TimeSpan? wall = null)
    {
        var launcher = new Launcher(sandboxed, Launcher.AvailableStackKB());
        var child = launcher.Launch(new Command(Cmd, ["/d", "/c", script]), workspace, allowProcessCreation, cpuSeconds, stdout: "out.log", stderr: null);
        var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + (wall ?? TimeSpan.FromSeconds(60)) });
        return (termination, workspace.Read("out.log") ?? "");
    }

    [Fact]
    public async Task TheContainerIsMadeAndAProgramStartsInIt()
    {
        RequireWindows();
        Assert.NotEqual(0, Sandbox.ContainerSid);
        Assert.True(await Sandbox.IsAvailable(), "a sandboxed cmd.exe should start and write in its folder");
    }

    [Fact]
    public async Task WritesLandOnlyInTheRunFolder()
    {
        RequireWindows();
        var workspace = Workspace.Create(TestCaches.Runs);
        var outside = Path.Combine(Path.GetTempPath(), $"opengrind-outside-{Guid.NewGuid():N}.txt");
        try
        {
            var (termination, output) = await RunCmd($"(echo in> inside.txt) & (echo out> {outside}) & echo done", sandboxed: true, workspace);
            Assert.True(termination is Termination.Finished, $"{termination}: {output}");
            Assert.True(File.Exists(workspace.File("inside.txt")), output);
            Assert.False(File.Exists(outside), "the container wrote outside its folder");
            Assert.Contains("denied", output, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            try { File.Delete(outside); } catch { }
            workspace.Remove();
        }
    }

    [Fact]
    public async Task TheContainerHasNoNetwork()
    {
        RequireWindows();
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            // curl ships with Windows. Loopback is refused too, as are the names: no capability, no network.
            var curl = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "curl.exe");
            var launcher = new Launcher(true, Launcher.AvailableStackKB());
            var child = launcher.Launch(new Command(curl, ["-sS", "--max-time", "10", "http://1.1.1.1/"]), workspace, false, 30, stdout: "out.log", stderr: null);
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(60) });
            var output = workspace.Read("out.log") ?? "";
            Assert.True(termination is Termination.Finished { Exit: ChildProcess.Exit.Exited { Code: not 0 } }, $"{termination}: {output}");
            Assert.DoesNotContain("<html", output, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public async Task ARunMayStartNoProcessSoAForkBombIsContained()
    {
        RequireWindows();
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            // `cmd /c cmd /c ...` asks for a second process, which the job's limit of one refuses at once.
            var (termination, output) = await RunCmd("cmd /d /c echo child ran & echo parent ran", sandboxed: true, workspace);
            Assert.True(termination is Termination.Finished, $"{termination}: {output}");
            Assert.DoesNotContain("child ran", output);
            Assert.Contains("parent ran", output);
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public async Task KillingTheJobKillsEverythingInIt()
    {
        RequireWindows();
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var started = DateTime.UtcNow;
            // A grandchild that would wait a minute: the job's kill at the deadline takes it too. It runs as a copy of ping.exe under a
            // name only this test uses: other tests start ping.exe at the same time, and theirs must not count here.
            const string probe = "og-job-kill-probe";
            File.Copy(Path.Combine(Environment.SystemDirectory, "ping.exe"), Path.Combine(workspace.Path, probe + ".exe"));
            var (termination, _) = await RunCmd($"{probe}.exe -n 60 127.0.0.1 > nul", sandboxed: false, workspace, allowProcessCreation: true,
                wall: TimeSpan.FromSeconds(2));
            Assert.Equal(new Termination.Killed(new KillReason.Timeout()), termination);
            Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(20));
            // Ending a job is asynchronous: give its processes a moment to be gone.
            var left = System.Diagnostics.Process.GetProcessesByName(probe);
            foreach (var process in left) process.WaitForExit(5000);
            Assert.All(left, process => Assert.True(process.HasExited));
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public async Task TheJobsCpuLimitStopsAProgramThatSpins()
    {
        RequireWindows();
        await Fixtures.RequireInstalled(CodeLanguage.Python);
        var python = (await Fixtures.SharedRunner.Toolchains()).First(t => t.Language == CodeLanguage.Python);
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var launcher = new Launcher(true, Launcher.AvailableStackKB());
            var child = launcher.Launch(new Command(python.Executable, ["-c", "while True: pass"]), workspace, false, cpuSeconds: 1, stdout: "out.log", stderr: null);
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(60) });
            Assert.Equal(new Termination.Finished(new ChildProcess.Exit.Signaled(Signals.SIGXCPU)), termination);
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public void ArgumentsAreQuotedAsWindowsReadsThem()
    {
        Assert.Equal("a \"b c\" \"\" \"d\\\"e\" f\\ \"h \\\\\"", ChildProcess.CommandLine(["a", "b c", "", "d\"e", "f\\", "h \\"]));
    }

    [Fact]
    public void ACrashsCodeIsTheSignalAMacProcessWouldHaveDiedOf()
    {
        Assert.Equal(new ChildProcess.Exit.Signaled(Signals.SIGSEGV), ChildProcess.ExitOf(0xC0000005));
        Assert.Equal(new ChildProcess.Exit.Signaled(Signals.SIGFPE), ChildProcess.ExitOf(0xC0000094));
        Assert.Equal(new ChildProcess.Exit.Signaled(Signals.SIGABRT), ChildProcess.ExitOf(0xC0000409));
        Assert.Equal(new ChildProcess.Exit.Exited(3), ChildProcess.ExitOf(3));
    }
}
