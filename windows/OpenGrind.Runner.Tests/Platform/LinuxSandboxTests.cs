using OpenGrind.Core;

namespace OpenGrind.Runner.Tests;

public class LinuxSandboxTests
{
    private static void RequireLinux()
    {
        if (!OperatingSystem.IsLinux()) Assert.Skip("Linux sandbox and Launcher tests run on Linux only");
    }

    [Fact]
    public void LauncherUsesCleanPosixEnvironmentOnLinux()
    {
        RequireLinux();
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var launcher = new Launcher(Sandboxed: false, StackKB: Launcher.AvailableStackKB());
            var env = launcher.Environment(new Command("/bin/true", [], new() { ["CUSTOM_KEY"] = "val" }), workspace);
            Assert.Equal("/usr/local/bin:/usr/bin:/bin", env["PATH"]);
            Assert.Equal(workspace.Path, env["HOME"]);
            Assert.Equal(workspace.Path, env["TMPDIR"]);
            Assert.Equal("en_US.UTF-8", env["LANG"]);
            Assert.Equal("val", env["CUSTOM_KEY"]);
            Assert.False(env.ContainsKey("SystemRoot"));
            Assert.False(env.ContainsKey("USERPROFILE"));
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public void BuildLinuxBwrapArgsContainsIsolationFlags()
    {
        RequireLinux();
        var args = Sandbox.BuildLinuxBwrapArgs("/tmp/og-ws", new Command("/usr/bin/python3", ["-c", "print(1)"]), seccompFd: 3);
        Assert.Contains("--unshare-net", args);
        Assert.Contains("--unshare-pid", args);
        Assert.Contains("--die-with-parent", args);
        Assert.Contains("--new-session", args);
        Assert.Contains("--ro-bind", args);
        Assert.Contains("--dev", args);
        Assert.Contains("--proc", args);
        Assert.Contains("--bind", args);
        Assert.Contains("/tmp/og-ws", args);
        Assert.Contains("--seccomp", args);
        Assert.Contains("3", args);
        var sep = args.IndexOf("--");
        Assert.True(sep > 0);
        Assert.Equal("/usr/bin/python3", args[sep + 1]);
        Assert.Equal("-c", args[sep + 2]);
        Assert.Equal("print(1)", args[sep + 3]);
    }

    [Fact]
    public async Task CpuLimitKillsSpinningProcessWithSigxcpu()
    {
        RequireLinux();
        var python = new[] { "/usr/bin/python3", "/bin/python3" }.FirstOrDefault(File.Exists);
        if (python is null) Assert.Skip("python3 not installed");
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var launcher = new Launcher(Sandboxed: false, StackKB: Launcher.AvailableStackKB());
            var child = launcher.Launch(new Command(python, ["-c", "while True: pass"]), workspace, allowProcessCreation: false,
                cpuSeconds: 1, stdout: "out.log", stderr: null);
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(30) });
            Assert.Equal(new Termination.Finished(new ChildProcess.Exit.Signaled(Signals.SIGXCPU)), termination);
        }
        finally
        {
            workspace.Remove();
        }
    }

    [Fact]
    public async Task SandboxProbeReturnsCleanBoolWithoutThrowing()
    {
        RequireLinux();
        var available = await Sandbox.IsAvailable();
        Assert.NotNull(available);
    }

    [Fact]
    public async Task WhenBwrapAvailableSandboxBlocksOutsideWritesNetworkAndForksWhileAllowingThreads()
    {
        RequireLinux();
        if (await Sandbox.IsAvailable() != true) Assert.Skip("bwrap user namespaces are unavailable in this environment");
        var python = new[] { "/usr/bin/python3", "/bin/python3" }.FirstOrDefault(File.Exists);
        if (python is null) Assert.Skip("python3 not installed");
        var workspace = Workspace.Create(TestCaches.Runs);
        var outside = Path.Combine(Path.GetTempPath(), $"opengrind-outside-{Guid.NewGuid():N}.txt");
        try
        {
            const string script = """
import os, socket, sys, threading
outside = sys.argv[1]
with open("inside.txt", "w") as f:
    f.write("ok")
try:
    with open(outside, "w") as f:
        f.write("nope")
    w = "allowed"
except OSError:
    w = "denied"
try:
    s = socket.create_connection(("1.1.1.1", 80), timeout=1)
    s.close()
    n = "allowed"
except OSError:
    n = "denied"
try:
    pid = os.fork()
    if pid == 0:
        os._exit(0)
    os.waitpid(pid, 0)
    p = "allowed"
except OSError:
    p = "denied"
ran = []
t = threading.Thread(target=lambda: ran.append(1))
t.start()
t.join()
th = "allowed" if ran == [1] else "denied"
print(f"write:{w},net:{n},fork:{p},thread:{th}")
""";
            var launcher = new Launcher(Sandboxed: true, StackKB: Launcher.AvailableStackKB());
            var child = launcher.Launch(new Command(python, ["-c", script, outside]), workspace, allowProcessCreation: false,
                cpuSeconds: 15, stdout: "out.log", stderr: null);
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(15) });
            var output = (workspace.Read("out.log") ?? "").Trim();
            Assert.Equal(new Termination.Finished(new ChildProcess.Exit.Exited(0)), termination);
            Assert.True(File.Exists(workspace.File("inside.txt")));
            Assert.False(File.Exists(outside));
            Assert.Equal("write:denied,net:denied,fork:denied,thread:allowed", output);
        }
        finally
        {
            try { File.Delete(outside); } catch { }
            workspace.Remove();
        }
    }

    [Fact]
    public async Task SandboxedSignalExitIsUnwrappedToSignaled()
    {
        RequireLinux();
        if (await Sandbox.IsAvailable() != true) Assert.Skip("bwrap user namespaces are unavailable in this environment");
        var workspace = Workspace.Create(TestCaches.Runs);
        try
        {
            var launcher = new Launcher(Sandboxed: true, StackKB: Launcher.AvailableStackKB());
            var child = launcher.Launch(new Command("/bin/sh", ["-c", "kill -SEGV $$"]), workspace, allowProcessCreation: true,
                cpuSeconds: 15, stdout: "out.log", stderr: null);
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + TimeSpan.FromSeconds(15) });
            Assert.Equal(new Termination.Finished(new ChildProcess.Exit.Signaled(Signals.SIGSEGV)), termination);
        }
        finally
        {
            workspace.Remove();
        }
    }
}
