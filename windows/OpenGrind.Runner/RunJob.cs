using System.Diagnostics;
using System.Globalization;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// One call to `LocalCodeRunner.Run`: write files, compile, run the harness (relaunching past crashes), compare, and assemble a
/// `RunResult`.
internal sealed record RunJob(LocalCodeRunner.ConfigurationType Configuration, Toolchain Toolchain, Toolchain? CheckerPython, Launcher Launcher)
{
    /// Extra time before the first test may start: JVM start-up on a busy machine.
    public static readonly TimeSpan StartupAllowance = TimeSpan.FromSeconds(5);

    /// One file, as every question but a Build one has. The project rules are not applied: what this path accepts stays what it
    /// has always accepted.
    public Task<RunResult> Run(string code, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken = default)
    {
        var entry = BuildProject.EntryFile(Toolchain.Language, dossier.Signature);
        var project = new BuildProject(Toolchain.Language, new() { [entry] = code }, entry);
        return Run(project, dossier, tests, checkRules: false, cancellationToken: cancellationToken);
    }

    public async Task<RunResult> Run(BuildProject project, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken = default)
    {
        // Tests of Codebase phases with different Java stacks run apart, each group on its own stack.
        List<int?> stacks = Toolchain.Language == CodeLanguage.Java ? tests.Select(t => t.StackMb).Distinct().ToList() : [null];
        if (stacks.Count <= 1)
            return await Run(project, dossier, tests, checkRules: true, stackMb: stacks.FirstOrDefault(), cancellationToken: cancellationToken);
        var parts = new List<RunResult>();
        foreach (var stack in stacks.OrderByDescending(s => s ?? int.MaxValue))
        {
            var group = tests.Where(t => t.StackMb == stack).ToList();
            var part = await Run(project, dossier, group, checkRules: true, stackMb: stack, cancellationToken: cancellationToken);
            parts.Add(part);
            // A project that doesn't compile or load says so once.
            if (!part.Status.RanTests) return part.Covering(tests);
        }
        return Merged(parts, Toolchain.Language).Covering(tests);
    }

    /// Runs of groups of one run's tests as one result: the worst status, the first message.
    public static RunResult Merged(List<RunResult> parts, CodeLanguage language)
    {
        RunResult.StatusType[] order =
        [
            RunResult.StatusType.InternalError, RunResult.StatusType.Unavailable, RunResult.StatusType.CompileError, RunResult.StatusType.Timeout,
            RunResult.StatusType.MemoryLimit, RunResult.StatusType.RuntimeError, RunResult.StatusType.Failed, RunResult.StatusType.Passed,
        ];
        var status = order.Cast<RunResult.StatusType?>().FirstOrDefault(worst => parts.Any(p => p.Status == worst)) ?? RunResult.StatusType.Passed;
        return new RunResult(
            status, language, parts.SelectMany(p => p.Cases).ToList(),
            wallTimeMs: parts.Sum(p => p.WallTimeMs),
            message: parts.FirstOrDefault(p => p.Status == status && p.Message is not null)?.Message ?? parts.Select(p => p.Message).FirstOrDefault(m => m is not null),
            rejected: parts.Select(p => p.Rejected).FirstOrDefault(r => r is not null));
    }

    /// The wall-clock limit of one test: its own limit when it has one in this language (with room for the harness's work around
    /// the calls, which its own time leaves out), else the configured one.
    public TimeSpan PerTestTimeout(TestCase test)
    {
        if (test.TimeMs?.Milliseconds(Toolchain.Language) is not { } ms) return Configuration.PerTestTimeout;
        var own = TimeSpan.FromMilliseconds(ms) + LargeTestAllowance;
        return own > Configuration.PerTestTimeout ? own : Configuration.PerTestTimeout;
    }

    /// Time a large test's harness spends outside the calls it is timed on: turning its long answer into JSON and writing it.
    public static readonly TimeSpan LargeTestAllowance = TimeSpan.FromSeconds(2);

    /// The whole run's limit, raised by every test's own limit so the large ones fit.
    public TimeSpan TotalTimeout(List<TestCase> tests) =>
        tests.Aggregate(Configuration.TotalTimeout, (total, test) =>
            test.TimeMs?.Milliseconds(Toolchain.Language) is null ? total : total + PerTestTimeout(test));

    private async Task<RunResult> Run(BuildProject project, ProblemDossier dossier, List<TestCase> tests, bool checkRules, int? stackMb = null,
        CancellationToken cancellationToken = default)
    {
        var started = Stopwatch.GetTimestamp();
        var language = Toolchain.Language;
        // One result per test: a run that never reached the tests has every test not run.
        RunResult Finish(RunResult.StatusType status, List<CaseResult>? cases = null, string? message = null, RunResult.Rejection? rejected = null) =>
            new RunResult(status, language, cases ?? [], Stopwatch.GetElapsedTime(started).TotalMilliseconds, message, rejected).Covering(tests);

        if (dossier.Signature is Signature.Function f && f.Value.InPlaceArgument is { } index && (index < 0 || index >= f.Value.Params.Count))
            return Finish(RunResult.StatusType.InternalError, message: $"the problem's inPlaceArgument ({index}) is not a parameter index");
        // Before anything is written or compiled, so a bad project reads as the candidate's to fix.
        if (checkRules && project.Problem() is { } problem) return Finish(RunResult.StatusType.CompileError, message: problem, rejected: RunResult.Rejection.Project);
        var expectedEntry = BuildProject.EntryFile(language, dossier.Signature);
        if (project.Entry != expectedEntry)
            return Finish(RunResult.StatusType.InternalError, message: $"the project's entry file is {project.Entry}, but the harness loads {expectedEntry}");

        Workspace workspace;
        try
        {
            workspace = Workspace.Create(Configuration.WorkDirectory);
        }
        catch (Exception error)
        {
            return Finish(RunResult.StatusType.InternalError, message: error.Message);
        }
        try
        {
            var cppRuntime = language == CodeLanguage.Cpp
                ? await CppRuntimeCache.Shared.ArtifactsFor(Toolchain, Configuration.CacheDirectory, Launcher)
                : null;
            var adapter = LanguageAdapters.Make(Toolchain, project, cppRuntime);
            var others = project.Files.Keys.Where(k => k != project.Entry).Order(StringComparer.Ordinal).ToList();
            try
            {
                adapter.Prepare(dossier.Signature, workspace);
                var spec = new HarnessSpec(dossier.Signature, language, adapter.SourceFile, tests, Configuration.OutputLimitPerTest,
                    files: others.Count == 0 ? null : [project.Entry, .. others], stackMb: stackMb);
                workspace.Write("spec.json", RunnerJson.Encode(spec));
            }
            catch (Exception error)
            {
                return Finish(RunResult.StatusType.InternalError, message: error.Message);
            }

            var compiled = await Compile(adapter, workspace, cancellationToken);
            if (compiled is CompileOutcome.CacheFailed && cppRuntime is not null)
            {
                // A stale or damaged cache entry must never look like the candidate's mistake: drop it and compile the runtime from
                // source this time.
                CppRuntimeCache.Shared.Invalidate(cppRuntime);
                adapter = LanguageAdapters.Make(Toolchain, project, cppRuntime: null);
                try { adapter.Prepare(dossier.Signature, workspace); }
                catch (Exception error) { return Finish(RunResult.StatusType.InternalError, message: error.Message); }
                compiled = await Compile(adapter, workspace, cancellationToken);
            }
            switch (compiled)
            {
                case CompileOutcome.Ready: break;
                case CompileOutcome.CacheFailed: return Finish(RunResult.StatusType.InternalError, message: "the C++ runtime cache failed to compile");
                case CompileOutcome.Failed failed: return Finish(failed.Status, message: failed.Message);
            }

            var execution = await Execute(adapter, workspace, tests, cancellationToken);
            switch (execution)
            {
                case Execution.CompileError e:
                    return Finish(RunResult.StatusType.CompileError, message: e.Message);
                case Execution.InternalError e:
                    return Finish(RunResult.StatusType.InternalError, message: e.Message);
                case Execution.Cancelled:
                    return Finish(RunResult.StatusType.InternalError, message: "cancelled");
                case Execution.Outcomes o:
                    var (cases, checkerProblem) = await Judge(o.Values, tests, dossier.Compare, workspace, cancellationToken);
                    var status = Status(o.Values, cases, checkerProblem);
                    if (status == RunResult.StatusType.Passed && o.LoadError is not null) status = RunResult.StatusType.RuntimeError;
                    // An internal failure always says what it was; "Runner error:" alone explains nothing.
                    var internalProblem = status == RunResult.StatusType.InternalError
                        ? o.Values.OfType<CaseOutcome.Failed>().FirstOrDefault(c => c.Kind == CaseOutcome.KindType.Internal)?.Error
                        : null;
                    return Finish(status, cases, message: checkerProblem ?? o.LoadError ?? internalProblem);
                default:
                    return Finish(RunResult.StatusType.InternalError, message: "the run ended in an unknown way");
            }
        }
        finally
        {
            if (!Configuration.KeepWorkDirectories) workspace.Remove();
        }
    }

    // MARK: - Compilation

    internal abstract record CompileOutcome
    {
        internal sealed record Ready : CompileOutcome;
        /// Failed because of the C++ runtime cache, not the candidate's code.
        internal sealed record CacheFailed : CompileOutcome;
        internal sealed record Failed(RunResult.StatusType Status, string Message) : CompileOutcome;
    }

    private async Task<CompileOutcome> Compile(ILanguageAdapter adapter, Workspace workspace, CancellationToken cancellationToken)
    {
        if (adapter.CompileCommand(workspace) is not { } command) return new CompileOutcome.Ready();
        var outcome = await Launcher.RunToCompletion(command, workspace, allowProcessCreation: true, Configuration.CompileTimeout,
            memoryLimitMB: 4096, log: "compile.log", cancellationToken: cancellationToken);
        switch (outcome)
        {
            case Termination.Finished { Exit: ChildProcess.Exit.Exited { Code: 0 } }:
                return new CompileOutcome.Ready();
            case Termination.Finished { Exit: ChildProcess.Exit.Exited }:
                var output = workspace.Read("compile.log") ?? "";
                if (adapter is CppAdapter cpp && cpp.CacheFailed(output)) return new CompileOutcome.CacheFailed();
                return new CompileOutcome.Failed(RunResult.StatusType.CompileError, adapter.CleanCompilerOutput(output));
            case Termination.Finished finished:
                return new CompileOutcome.Failed(RunResult.StatusType.InternalError, $"the compiler crashed ({finished.Exit}): " + workspace.Tail("compile.log", limit: 500));
            case Termination.Killed { Reason: KillReason.Timeout }:
                return new CompileOutcome.Failed(RunResult.StatusType.CompileError, $"Compilation took longer than {Format(Configuration.CompileTimeout)} and was stopped.");
            case Termination.Killed { Reason: KillReason.Memory }:
                return new CompileOutcome.Failed(RunResult.StatusType.CompileError, "The compiler ran out of memory.");
            case Termination.Killed { Reason: KillReason.Output }:
                return new CompileOutcome.Failed(RunResult.StatusType.CompileError, "The compiler produced too much output.");
            default:
                return new CompileOutcome.Failed(RunResult.StatusType.InternalError, "cancelled");
        }
    }

    // MARK: - Execution

    internal abstract record CaseOutcome
    {
        [System.Text.Json.Serialization.JsonConverter(typeof(RawEnum<KindType>))]
        internal enum KindType { Exception, Memory, Timeout, Crash, Output, Internal, NotRun }

        internal sealed record Returned(JSONValue Actual, double Ms, string Stdout) : CaseOutcome;
        internal sealed record Failed(KindType Kind, string Error, JSONValue? Partial, string Stdout) : CaseOutcome;
    }

    internal abstract record Execution
    {
        /// One outcome per test; `LoadError` is set when the code failed before any test ran.
        internal sealed record Outcomes(List<CaseOutcome> Values, string? LoadError) : Execution;
        internal sealed record CompileError(string Message) : Execution;
        internal sealed record InternalError(string Message) : Execution;
        internal sealed record Cancelled : Execution;
    }

    private async Task<Execution> Execute(ILanguageAdapter adapter, Workspace workspace, List<TestCase> tests, CancellationToken cancellationToken)
    {
        var testCount = tests.Count;
        var totalTimeout = TotalTimeout(tests);
        // What a timed-out test's message names: its own limit, not the slack the kill waits on top of it.
        TimeSpan OwnLimit(int? index)
        {
            if (index is not { } i || i < 0 || i >= tests.Count || tests[i].TimeMs?.Milliseconds(Toolchain.Language) is not { } ms)
                return Configuration.PerTestTimeout;
            var own = TimeSpan.FromMilliseconds(ms);
            return own > Configuration.PerTestTimeout ? own : Configuration.PerTestTimeout;
        }
        TimeSpan Limit(int? index) =>
            index is { } i && i >= 0 && i < tests.Count ? PerTestTimeout(tests[i]) : Configuration.PerTestTimeout;
        var resultsPath = workspace.File("results.jsonl");
        ResultsLog log;
        try { log = new ResultsLog(resultsPath); } catch (Exception error) { return new Execution.InternalError(error.Message); }
        using var _ = log;

        var outcomes = new CaseOutcome?[testCount];
        var totalDeadline = MonotonicClock.Now + totalTimeout;
        var memoryLimit = (ulong)(Configuration.MemoryLimitMB + adapter.RuntimeOverheadMB) << 20;
        var limits = new RuntimeLimits(Configuration.MemoryLimitMB, Launcher.StackKB);
        var next = 0;
        var launches = 0;

        void StopRemaining(int from, string reason)
        {
            for (var i = from; i < testCount; i++) outcomes[i] ??= new CaseOutcome.Failed(CaseOutcome.KindType.NotRun, reason, null, "");
        }

        while (true)
        {
            launches += 1;
            string stdoutName = $"stdout-{launches}.log", stderrName = $"stderr-{launches}.log";
            var command = adapter.RunCommand(workspace, limits);
            command.Arguments = [.. command.Arguments, workspace.File("spec.json"), resultsPath, next.ToString(CultureInfo.InvariantCulture)];
            ChildProcess child;
            try
            {
                child = Launcher.Launch(command, workspace, allowProcessCreation: false, cpuSeconds: (int)totalTimeout.TotalSeconds * 2 + 5,
                    stdout: stdoutName, stderr: stderrName);
            }
            catch (Exception error)
            {
                return new Execution.InternalError(error.Message);
            }

            // Per-test deadlines come from the harness's own "start" records.
            int? current = null;
            var phaseDeadline = MonotonicClock.Now + Limit(next) + StartupAllowance;
            HarnessRecord? fatal = null;
            var done = false;
            void Consume(List<HarnessRecord> records)
            {
                foreach (var record in records)
                {
                    switch (record.Event)
                    {
                        case HarnessRecord.EventType.Start:
                            current = record.Index;
                            phaseDeadline = MonotonicClock.Now + Limit(record.Index);
                            break;
                        case HarnessRecord.EventType.Case:
                            if (record.Index is not { } index || index < 0 || index >= testCount) continue;
                            outcomes[index] = Outcome(record, limitMs: tests[index].TimeMs?.Milliseconds(Toolchain.Language));
                            current = null;
                            // The next test's start record sets its own limit; until then, the time to get there.
                            phaseDeadline = MonotonicClock.Now + Limit(index + 1);
                            break;
                        case HarnessRecord.EventType.Fatal:
                            fatal = record;
                            break;
                        case HarnessRecord.EventType.Done:
                            done = true;
                            break;
                    }
                }
            }

            List<string> outputFiles = [workspace.File(stdoutName), workspace.File(stderrName)];
            if (adapter.CaptureFile is { } capture) outputFiles.Add(workspace.File(capture));
            var watch = new Watch { Deadline = totalDeadline, MemoryLimit = memoryLimit, OutputFiles = outputFiles, OutputLimit = Configuration.OutputLimitTotalBytes };
            var termination = await Supervision.Supervise(child, watch, () =>
            {
                Consume(log.Poll());
                return phaseDeadline;
            }, cancellationToken);
            Consume(log.Poll());

            if (fatal is not null)
            {
                var message = fatal.Message ?? "the test harness failed";
                switch (fatal.Kind)
                {
                    case "compile":
                        return new Execution.CompileError(message);
                    case "load":
                        // The code raised while loading (top-level code, static initialisers).
                        var failed = new CaseOutcome.Failed(CaseOutcome.KindType.Exception, message, null, "");
                        return new Execution.Outcomes(outcomes.Select(o => o ?? failed).ToList(), LoadError: message);
                    default:
                        return new Execution.InternalError(message);
                }
            }
            if (termination is Termination.Killed { Reason: KillReason.Cancelled }) return new Execution.Cancelled();
            if (done || !outcomes.Contains(null)) break;

            // The harness died, or was killed, before finishing. Blame the test it was in.
            var captured = adapter.CaptureFile is { } file ? workspace.Read(file, limit: Configuration.OutputLimitPerTest) ?? "" : "";
            // Generous: Node prints ~7 KB of native stack after its "heap out of memory" line.
            var stderr = workspace.Tail(stderrName, limit: 64 << 10);
            var failure = Describe(termination, adapter, captured, stderr, adapter.CrashLog(workspace), totalTimeUp: MonotonicClock.Now >= totalDeadline,
                testLimit: OwnLimit(current), totalLimit: totalTimeout);
            var crashed = current ?? (outcomes.All(o => o is null) ? null : Array.IndexOf(outcomes, null));
            if (crashed is not { } crashedIndex)
            {
                // Died before the first test started: every test fails the same way.
                var failed = new CaseOutcome.Failed(failure.Kind, failure.Message, null, captured);
                return new Execution.Outcomes(outcomes.Select(_ => (CaseOutcome)failed).ToList(), LoadError: failure.Message);
            }
            outcomes[crashedIndex] = new CaseOutcome.Failed(failure.Kind, failure.Message, null, captured);
            next = crashedIndex + 1;
            if (next >= testCount) break;
            if (failure.Kind is CaseOutcome.KindType.Timeout or CaseOutcome.KindType.Memory or CaseOutcome.KindType.Output)
            {
                // Usually systematic (an infinite loop hits every test); don't make the candidate wait for each one.
                StopRemaining(next, $"Not run: stopped after test {crashedIndex + 1} ({RawEnum.Of(failure.Kind)})");
            }
            else if (MonotonicClock.Now >= totalDeadline)
            {
                StopRemaining(next, "Not run: the run's total time limit was reached");
            }
            else
            {
                continue;
            }
            break;
        }
        return new Execution.Outcomes(
            outcomes.Select(o => o ?? new CaseOutcome.Failed(CaseOutcome.KindType.Internal, "The test harness reported no result for this test", null, "")).ToList(),
            LoadError: null);
    }

    private (CaseOutcome.KindType Kind, string Message) Describe(Termination termination, ILanguageAdapter adapter, string captured, string stderr,
        string sanitizerLog, bool totalTimeUp, TimeSpan testLimit, TimeSpan totalLimit)
    {
        switch (termination)
        {
            case Termination.Killed { Reason: KillReason.Timeout }:
                if (totalTimeUp) return (CaseOutcome.KindType.Timeout, $"Timed out: all the tests together took longer than {Format(totalLimit)}");
                return (CaseOutcome.KindType.Timeout, $"Timed out: took longer than {Format(testLimit)}");
            case Termination.Killed { Reason: KillReason.Memory memory }:
                return (CaseOutcome.KindType.Memory, $"Memory limit exceeded: used {memory.Bytes >> 20} MB (limit {Configuration.MemoryLimitMB} MB)");
            case Termination.Killed { Reason: KillReason.Output }:
                return (CaseOutcome.KindType.Output, $"Output limit exceeded: printed more than {Configuration.OutputLimitTotalBytes >> 20} MB");
            case Termination.Killed:
                return (CaseOutcome.KindType.Internal, "cancelled");
            case Termination.Finished finished:
                var explained = CrashDiagnostics.Explain(finished.Exit, Toolchain.Language, captured: captured, stderr: stderr,
                    sanitizerLog: sanitizerLog, sourceFile: adapter.SourceFile, projectFiles: adapter.Project.Files.Keys.ToHashSet());
                return explained.Kind switch
                {
                    CrashDiagnostics.Kind.Crash => (CaseOutcome.KindType.Crash, explained.Message),
                    CrashDiagnostics.Kind.Timeout => (CaseOutcome.KindType.Timeout, explained.Message),
                    _ => (CaseOutcome.KindType.Memory, explained.Message),
                };
            default:
                return (CaseOutcome.KindType.Internal, "the run ended in an unknown way");
        }
    }

    /// "2 s", "1.5 s" or "750 ms": what a candidate reads, not "00:00:02".
    public static string Format(TimeSpan duration)
    {
        var ms = duration.TotalMilliseconds;
        if (ms < 1000) return $"{(int)Math.Round(ms, MidpointRounding.AwayFromZero)} ms";
        var seconds = ms / 1000;
        return seconds == Math.Round(seconds) ? $"{(int)seconds} s" : seconds.ToString("0.0", CultureInfo.InvariantCulture) + " s";
    }

    /// - Parameter limitMs: the test's own limit in this language; a call that returned but took longer failed it.
    public static CaseOutcome Outcome(HarnessRecord record, int? limitMs = null)
    {
        var stdout = (record.Stdout ?? "") + (record.Truncated == true ? "\n[output truncated]" : "");
        if (record.Ok == true)
        {
            var ms = record.Ms ?? 0;
            if (limitMs is { } limit && ms > limit)
                return new CaseOutcome.Failed(CaseOutcome.KindType.Timeout,
                    $"Timed out: took {(int)Math.Round(ms, MidpointRounding.AwayFromZero)} ms, over its limit of {Format(TimeSpan.FromMilliseconds(limit))}", null, stdout);
            return new CaseOutcome.Returned(record.Actual ?? JSONValue.NullValue, ms, stdout);
        }
        var kind = record.Kind switch
        {
            "memory" => CaseOutcome.KindType.Memory,
            "internal" => CaseOutcome.KindType.Internal,
            _ => CaseOutcome.KindType.Exception,
        };
        var error = record.Error ?? "failed";
        // Same wording whether the watchdog or the language runtime noticed.
        if (kind == CaseOutcome.KindType.Memory && !error.StartsWith("Memory limit exceeded", StringComparison.Ordinal)) error = "Memory limit exceeded: " + error;
        return new CaseOutcome.Failed(kind, error, record.Actual, stdout);
    }

    // MARK: - Judging

    private async Task<(List<CaseResult> Cases, string? CheckerProblem)> Judge(List<CaseOutcome> outcomes, List<TestCase> tests, CompareMode compare,
        Workspace workspace, CancellationToken cancellationToken)
    {
        var verdicts = new bool?[tests.Count];
        var checkerErrors = new string?[tests.Count];
        string? checkerProblem = null;

        if (compare is CompareMode.Custom custom)
        {
            var returned = outcomes.Select((o, i) => (o, i)).Where(p => p.o is CaseOutcome.Returned)
                .Select(p => (Index: p.i, Case: new CustomChecker.Case(tests[p.i].Args, tests[p.i].Expected, ((CaseOutcome.Returned)p.o).Actual)))
                .ToList();
            var checker = new CustomChecker(CheckerPython, Launcher);
            switch (await checker.Check(custom.PythonChecker, returned.Select(r => r.Case).ToList(), workspace, cancellationToken))
            {
                case CustomChecker.Result.Success success:
                    foreach (var ((index, _), verdict) in returned.Zip(success.Verdicts))
                    {
                        switch (verdict)
                        {
                            case CustomChecker.Verdict.Decided d: verdicts[index] = d.Passed; break;
                            case CustomChecker.Verdict.Undecided u: verdicts[index] = false; checkerErrors[index] = u.Why; break;
                        }
                    }
                    break;
                case CustomChecker.Result.Failure failure:
                    checkerProblem = failure.Reason.Description;
                    break;
            }
        }
        else
        {
            for (var i = 0; i < outcomes.Count; i++)
                if (outcomes[i] is CaseOutcome.Returned r) verdicts[i] = Comparator.Matches(tests[i].Expected, r.Actual, compare);
        }

        var cases = tests.Zip(outcomes).Select((pair, i) =>
        {
            var (test, outcome) = pair;
            switch (outcome)
            {
                case CaseOutcome.Returned r:
                    var passed = verdicts[i] ?? false;
                    return new CaseResult(test.Id, passed, test.Visible, test.Args, test.Expected, r.Actual, r.Stdout, checkerErrors[i], r.Ms,
                        passed ? CaseResult.OutcomeType.Passed : CaseResult.OutcomeType.Wrong);
                case CaseOutcome.Failed f:
                    return new CaseResult(test.Id, false, test.Visible, test.Args, test.Expected, f.Partial, f.Stdout, f.Error, outcome: Outcome(f.Kind));
                default:
                    throw new InvalidOperationException("unknown outcome");
            }
        }).ToList();
        return (cases, checkerProblem);
    }

    /// A failed test's outcome. A harness that reported nothing for a test gave no verdict on it.
    public static CaseResult.OutcomeType Outcome(CaseOutcome.KindType kind) => kind switch
    {
        CaseOutcome.KindType.Exception or CaseOutcome.KindType.Crash => CaseResult.OutcomeType.Error,
        CaseOutcome.KindType.Timeout => CaseResult.OutcomeType.Timeout,
        CaseOutcome.KindType.Memory => CaseResult.OutcomeType.MemoryLimit,
        CaseOutcome.KindType.Output => CaseResult.OutcomeType.OutputLimit,
        _ => CaseResult.OutcomeType.NotRun,
    };

    /// The worst thing that happened decides the status: a harness problem, then a time or memory limit, then an exception or
    /// crash, then a wrong answer.
    public static RunResult.StatusType Status(List<CaseOutcome> outcomes, List<CaseResult> cases, string? checkerProblem)
    {
        var kinds = outcomes.OfType<CaseOutcome.Failed>().Select(f => f.Kind).ToList();
        if (checkerProblem is not null || kinds.Contains(CaseOutcome.KindType.Internal)) return RunResult.StatusType.InternalError;
        if (kinds.Contains(CaseOutcome.KindType.Timeout)) return RunResult.StatusType.Timeout;
        if (kinds.Contains(CaseOutcome.KindType.Memory)) return RunResult.StatusType.MemoryLimit;
        if (kinds.Any(k => k is CaseOutcome.KindType.Exception or CaseOutcome.KindType.Crash or CaseOutcome.KindType.Output)) return RunResult.StatusType.RuntimeError;
        return cases.All(c => c.Passed) ? RunResult.StatusType.Passed : RunResult.StatusType.Failed;
    }
}
