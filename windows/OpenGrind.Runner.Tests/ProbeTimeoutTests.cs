using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// A probe that gives up waiting on a busy PC is "not checked yet", never "not installed" and never "no sandbox" (28 Nov): the
/// answer isn't kept, a run looks again, and nothing of the learner's runs unsandboxed because the check didn't answer.
public class ProbeTimeoutTests
{
    /// Counts the looks; the first `unanswered` of them come back with Python not checked.
    private sealed class Looks(int unanswered)
    {
        private int count;
        public int Made => Volatile.Read(ref count);

        public ToolchainDetection Look()
        {
            var n = Interlocked.Increment(ref count);
            return n <= unanswered
                ? new ToolchainDetection([], [CodeLanguage.Python])
                : new ToolchainDetection([new Toolchain(CodeLanguage.Python, "Python 3.14.0", "/usr/bin/false")]);
        }
    }

    private sealed class Counter
    {
        private int count;
        public int Value => Volatile.Read(ref count);
        public void Add() => Interlocked.Increment(ref count);
    }

    private static readonly ProblemDossier Dossier = Fixtures.MakeDossier("add", Fixtures.Function("add_up", [("a", "int")], returns: "int"));

    [Fact]
    public async Task AnUnansweredLookIsNotKeptAndARunSaysSoInsteadOfNotInstalled()
    {
        var looks = new Looks(unanswered: 2);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(sandbox: false), toolchains: null,
            locate: () => Task.FromResult(looks.Look()), sandboxProbe: () => Task.FromResult<bool?>(false));
        var first = await runner.Detection();
        Assert.Equal(new HashSet<CodeLanguage> { CodeLanguage.Python }, first.Unchecked);
        Assert.Empty(first.Toolchains);
        // Not known to be missing: still offered.
        Assert.Contains(CodeLanguage.Python, await runner.AvailableLanguages());
        // The next call looks again, and this time Python answers.
        var second = await runner.Detection();
        Assert.Equal([CodeLanguage.Python], second.Toolchains.Select(t => t.Language).ToList());
        Assert.Equal(3, looks.Made);
        // Kept now: no further looks.
        _ = await runner.Detection();
        Assert.Equal(3, looks.Made);
    }

    [Fact]
    public async Task ARunOnALanguageThatWasNotCheckedSaysTheMacDidNotAnswer()
    {
        var looks = new Looks(unanswered: 100);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(sandbox: false), toolchains: null,
            locate: () => Task.FromResult(looks.Look()), sandboxProbe: () => Task.FromResult<bool?>(false));
        var result = await runner.Run("", CodeLanguage.Python, Dossier, [Fixtures.Test("t", [1], 1)]);
        Assert.Equal(RunResult.StatusType.Unavailable, result.Status);
        Assert.False(result.Message?.Contains("isn't installed", StringComparison.Ordinal) == true, result.Message ?? "");
        Assert.True(result.Message?.Contains("Couldn't check for Python", StringComparison.Ordinal) == true, result.Message ?? "");
    }

    [Fact]
    public async Task ARunWhileTheSandboxCheckHasNotAnsweredDoesNotRunUnsandboxed()
    {
        var probes = new Counter();
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(sandbox: true),
            toolchains: [new Toolchain(CodeLanguage.Python, "Python 3.14.0", "/usr/bin/false")],
            locate: () => Task.FromResult(new ToolchainDetection([])),
            sandboxProbe: () => { probes.Add(); return Task.FromResult<bool?>(null); });
        var result = await runner.Run("", CodeLanguage.Python, Dossier, [Fixtures.Test("t", [1], 1)]);
        Assert.Equal(RunResult.StatusType.Unavailable, result.Status);
        Assert.True(result.Message?.Contains("sandbox", StringComparison.Ordinal) == true, result.Message ?? "");
        Assert.Null(await runner.LauncherIfChecked());
        // Asked again each time, not remembered as "no sandbox".
        Assert.True(probes.Value >= 2);
    }

    /// A recorded try's answer, judged by a question's own checker: while the sandbox check hasn't answered, the same answer is not
    /// turned down. The check is asked again first, as a Run asks.
    [Fact]
    public async Task AnUnansweredSandboxCheckNeverTurnsAnAnswerDown()
    {
        var probes = new Counter();
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(sandbox: true),
            toolchains: [new Toolchain(CodeLanguage.Python, "Python 3.14.0", "/usr/bin/false")],
            locate: () => Task.FromResult(new ToolchainDetection([])),
            sandboxProbe: () => { probes.Add(); return Task.FromResult<bool?>(null); });
        var checker = new CompareMode.Custom("def check(args, expected, actual):\n    return actual == expected\n");
        Assert.True(await runner.Accepts(3, 3, [], checker));
        Assert.False(await runner.Accepts(4, 3, [], checker));
        Assert.True(probes.Value >= 3, "asked again before judging");
    }

    /// A downloaded or installed Python that doesn't answer: the one found after it is not kept the first time (it may be the older
    /// one). When the same program doesn't answer on the next look too, it is taken as hung for good and the answer is kept, so every
    /// Run doesn't pay for the look again.
    [Fact]
    public void ACandidateThatHangsTwiceInARowStopsHoldingTheLookOpen()
    {
        const string hung = "/opt/homebrew/bin/python3";
        var system = new Toolchain(CodeLanguage.Python, "Python 3.9.6", "/usr/bin/python3");
        List<ToolchainLocator.Look> look = [new(CodeLanguage.Python, system, [hung])];
        Assert.True(ToolchainLocator.Judge(look, []).Unchecked.SetEquals([CodeLanguage.Python]), "the first time, looked for again");
        Assert.True(ToolchainLocator.Judge(look, [hung]).IsComplete, "hung on the look before too: the system's Python is kept");
        Assert.True(ToolchainLocator.Judge(look, ["/other"]).Unchecked.SetEquals([CodeLanguage.Python]), "another program hung before: looked for again");
        List<ToolchainLocator.Look> missing = [new(CodeLanguage.Python, null, [hung])];
        Assert.True(ToolchainLocator.Judge(missing, [hung]).Unchecked.SetEquals([CodeLanguage.Python]), "with nothing found it is never kept as missing");
    }

    [Fact]
    public async Task CheckAgainForgetsWhatWasFound()
    {
        var looks = new Looks(unanswered: 0);
        var runner = new LocalCodeRunner(LocalCodeRunner.ConfigurationType.ForTests(sandbox: false), toolchains: null,
            locate: () => Task.FromResult(looks.Look()), sandboxProbe: () => Task.FromResult<bool?>(false));
        _ = await runner.Detection();
        _ = await runner.Detection();
        Assert.Equal(1, looks.Made);
        await runner.Redetect();
        _ = await runner.Detection();
        Assert.Equal(2, looks.Made);
    }

    [Fact]
    public async Task ARememberedAnswerIsDroppedWhenAProbeInItTimedOut()
    {
        var memo = new ProbeMemo<bool>();
        var calls = 0;
        async Task<bool> Body()
        {
            var n = Interlocked.Increment(ref calls);
            await Task.Yield();
            if (n == 1)
            {
                ProbeWatch.Current?.NoteTimeout();
                return false;
            }
            return true;
        }
        Assert.False(await memo.Value(Body));
        Assert.True(await memo.Value(Body));
        Assert.True(await memo.Value(Body));
        Assert.Equal(2, Volatile.Read(ref calls));
    }

    /// The probe itself: a tool that outlasts every deadline is noted as a timeout, not as missing; one that exits is an answer.
    /// The Mac's tools are `/bin/sleep` and `/usr/bin/false`; here they are `ping.exe` (30 pings) and `cmd.exe /c exit 1`. Programs
    /// start on Windows only.
    [Fact(Timeout = 600_000)]
    public async Task AProbeThatOutlastsItsDeadlinesIsNotedAsATimeout()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "starts Windows programs");
        var system = Environment.GetFolderPath(Environment.SpecialFolder.System);
        var ping = Path.Combine(system, "ping.exe");
        var slow = await ProbeWatch.WatchingTools(() => ToolProbe.Run(ping, ["-n", "30", "127.0.0.1"], deadlines: [TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(50)]));
        Assert.Null(slow.Value);
        Assert.True(slow.Tools.SetEquals([ping]), "the program that didn't answer is named");
        var quick = await ProbeWatch.Watching(() => ToolProbe.Run(Path.Combine(system, "cmd.exe"), ["/d", "/c", "exit 1"], deadlines: [TimeSpan.FromSeconds(120)]));
        Assert.Equal(new ChildProcess.Exit.Exited(1), quick.Value?.Exit);
        Assert.False(quick.TimedOut);
        var absent = await ProbeWatch.Watching(() => ToolProbe.Run(Path.Combine(system, "nonexistent", "tool.exe"), []));
        Assert.Null(absent.Value);
        Assert.False(absent.TimedOut);
    }
}
