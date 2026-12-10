using OpenGrind.Core;

namespace OpenGrind.Runner;

/// Runs candidate code against dossier tests on this PC.
///
/// Each run gets a fresh directory with the candidate's code, a generic per-language harness and a spec of the test inputs. The
/// harness runs as a subprocess in a Job Object of its own and an AppContainer (no network, no writes outside the directory, no
/// child processes), with a CPU limit, a wall-clock limit per test and per run, and a memory watchdog. Results come back through a
/// file, never stdout, and are compared here. See docs/mac/modules/runner.md for the design and measured behaviour.
public sealed class LocalCodeRunner : ICodeRunner
{
    public sealed record ConfigurationType
    {
        /// Wall-clock limit for one test, from the moment the harness starts it.
        public TimeSpan PerTestTimeout { get; set; } = TimeSpan.FromSeconds(2);
        /// Wall-clock limit for running all tests, compile time excluded.
        public TimeSpan TotalTimeout { get; set; } = TimeSpan.FromSeconds(10);
        public TimeSpan CompileTimeout { get; set; } = TimeSpan.FromSeconds(30);
        /// Memory for the candidate's code. Each runtime gets a fixed allowance on top (JVM, V8), and the watchdog measures the job's
        /// committed memory.
        public int MemoryLimitMB { get; set; } = 512;
        /// Output captured per test (characters for Python and JavaScript, bytes otherwise).
        public int OutputLimitPerTest { get; set; } = 8192;
        /// The process is stopped when any of its output files grows past this.
        public long OutputLimitTotalBytes { get; set; } = 16 << 20;
        /// Use the AppContainer when it works on this PC. Without it the limits still apply.
        public bool Sandbox { get; set; } = true;
        /// Where run directories are created.
        public string WorkDirectory { get; set; } = Path.Combine(Path.GetTempPath(), "opengrind-runs");
        /// Leave run directories in place, for debugging a harness.
        public bool KeepWorkDirectories { get; set; }
        /// Where the precompiled C++ runtime is kept between runs and launches (~20 MB).
        public string CacheDirectory { get; set; } =
            Path.Combine(DataHome.Root, "cpp-runtime");
    }

    private sealed record EnvironmentState(ToolchainDetection Detection, bool? Sandbox)
    {
        /// Null when the sandbox check didn't answer in time: none of the candidate's code runs until it has.
        public List<Toolchain> Toolchains => Detection.Toolchains;
        /// Every answer came: kept for the life of the runner. Otherwise the next call looks again.
        public bool IsComplete => Detection.IsComplete && Sandbox is not null;
    }

    public ConfigurationType Configuration { get; }
    private readonly List<Toolchain>? fixedToolchains;
    private readonly Lock gate = new();
    private Task<EnvironmentState>? detection;
    private Action<ToolchainDetection>? detectionHeard;
    private readonly Func<Task<bool?>> sandboxProbe;
    private readonly Func<Task<ToolchainDetection>> locate;
    /// Where a missing runtime is downloaded from; null runs only what is found.
    private readonly RuntimeStore? runtimes;

    /// - Parameter toolchains: use exactly these instead of detecting what is installed.
    public LocalCodeRunner(ConfigurationType? configuration = null, List<Toolchain>? toolchains = null)
        : this(configuration ?? new ConfigurationType(), toolchains, () => ToolchainLocator.DetectAll(), () => Sandbox.IsAvailable(),
            toolchains is null ? RuntimeStore.Shared : null) { }

    /// For tests: `locate` and `sandboxProbe` stand in for asking this PC; null from the probe is a check that didn't answer.
    public LocalCodeRunner(ConfigurationType configuration, List<Toolchain>? toolchains, Func<Task<ToolchainDetection>> locate, Func<Task<bool?>> sandboxProbe,
        RuntimeStore? runtimes = null)
    {
        Configuration = configuration;
        fixedToolchains = toolchains;
        this.locate = locate;
        this.sandboxProbe = sandboxProbe;
        this.runtimes = runtimes;
    }

    /// The code a candidate starts from in `language`: the signature the tests call, with an empty body, and `ListNode`/`TreeNode`
    /// definitions as comments when used.
    public static string StarterCode(ProblemDossier dossier, CodeLanguage language)
    {
        // A SQL question is answered in SQL only, and no other question is.
        if (dossier.Sql is { } task) return language == CodeLanguage.Sql ? Runner.StarterCode.Sql(task) : "";
        if (language == CodeLanguage.Sql) return "";
        var code = Runner.StarterCode.Make(dossier.Signature, language);
        return dossier.IsBuild ? Runner.StarterCode.ProjectNote(language) + code : code;
    }

    /// `code` indented by `indentSize` spaces a step in place of four: a starter as the editor's indent setting has it.
    public static string Reindented(string code, int indentSize) => Runner.StarterCode.Reindent(code, indentSize);

    /// The named methods with empty bodies, ready to paste into the class: what a newly opened stage adds.
    public static string MethodStubs(ProblemDossier dossier, List<string> methods, CodeLanguage language)
    {
        if (dossier.Signature is not Signature.Design design) return "";
        var chosen = methods.Select(name => design.Value.Methods.FirstOrDefault(m => m.Name == name)).OfType<DesignSignature.Method>().ToList();
        return Runner.StarterCode.Stubs(chosen, language);
    }

    public async Task<List<CodeLanguage>> AvailableLanguages()
    {
        // A language whose look didn't answer isn't known to be missing: it is offered, and a run looks again. One the app can
        // download is offered too: a run fetches it.
        var environment = await GetEnvironment();
        var installed = environment.Toolchains.Select(t => t.Language).ToHashSet();
        installed.UnionWith(environment.Detection.Unchecked);
        if (runtimes is not null) installed.UnionWith(runtimes.Downloadable);
        // SQL is built into the app, so it is always there; only a SQL question offers it.
        return [.. CodeLanguage.Programming.Where(installed.Contains), CodeLanguage.Sql];
    }

    /// The toolchain used for each available language, for display in settings.
    public async Task<List<Toolchain>> Toolchains() => (await GetEnvironment()).Toolchains;

    /// What was found and what couldn't be checked. A look a busy PC left unanswered is tried again on the next call.
    public async Task<ToolchainDetection> Detection() => (await GetEnvironment()).Detection;

    /// Told every look's answer, whoever asked for it (a Run, a lesson's recorder, the app): a look that answers after the app's own
    /// gave up is how the app learns what this PC has.
    public void OnDetection(Action<ToolchainDetection> heard)
    {
        lock (gate) detectionHeard = heard;
    }

    /// Forgets what was found, so the next call looks again: Settings' Check again.
    public async Task Redetect()
    {
        lock (gate) detection = null;
        // What C++ debugging found can change with the PC's settings too.
        await CppRecorderSupport.Shared.Forget();
    }

    /// Whether runs are sandboxed: requested in the configuration and working on this PC. False also while the check hasn't
    /// answered, when nothing runs (`LauncherIfChecked`).
    public async Task<bool> IsSandboxed() => (await GetEnvironment()).Sandbox ?? false;

    /// The launcher for the candidate's code, or null while the sandbox check hasn't answered: then nothing runs, rather than run
    /// unsandboxed without a word.
    internal async Task<Launcher?> LauncherIfChecked()
    {
        var environment = await GetEnvironment();
        return environment.Sandbox is null ? null : LauncherFor(environment);
    }

    /// One result per test, whatever happened (`RunResult.Covering`).
    public Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests) =>
        Run(code, language, dossier, tests, CancellationToken.None);

    public async Task<RunResult> Run(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken) =>
        (await RunEach(code, language, dossier, tests, cancellationToken)).Covering(tests);

    private async Task<RunResult> RunEach(string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken)
    {
        // A SQL question is judged by SQLite itself, in this process: no toolchain, no child process.
        if (language == CodeLanguage.Sql || dossier.Sql is not null)
        {
            if (language != CodeLanguage.Sql || dossier.Sql is not { } task)
                return new RunResult(RunResult.StatusType.Unavailable, language, [], wallTimeMs: 0,
                    message: language == CodeLanguage.Sql ? "This is not a SQL question." : "A SQL question is answered in SQL.");
            // Cancellable like a child process: an interview's quiet check is cancelled when the candidate runs their own code, and
            // must stop rather than run on beside it.
            var stop = new SQLiteJudge.StopType();
            var judge = new SQLiteJudge { PerTestTimeout = Configuration.PerTestTimeout, Stop = stop };
            using var registration = cancellationToken.Register(stop.Set);
            return await Task.Run(() => judge.Run(code, task, tests));
        }
        return await Job(language, cancellationToken) switch
        {
            JobOrRefusal.Ready ready => await ready.Job.Run(code, dossier, tests, cancellationToken),
            JobOrRefusal.Refused refused => refused.Result,
            _ => throw new InvalidOperationException(),
        };
    }

    /// Whether `compare` accepts `actual` for `expected` on `args`, judged as a run judges one test: the comparator's modes and
    /// float tolerance, a fingerprinted answer, or the question's custom checker in the sandbox. A checker that can't run, or
    /// raises, accepts nothing, as it fails the test in a run. While the sandbox check hasn't answered (a busy PC) the checker can't
    /// run; the check is asked once more, and if it still hasn't answered an answer equal to the expected one is accepted. A different
    /// answer the checker alone would accept is then still judged "no": open.
    public async Task<bool> Accepts(JSONValue actual, JSONValue expected, List<JSONValue> args, CompareMode compare)
    {
        if (compare is not CompareMode.Custom custom) return Comparator.Matches(expected, actual, compare);
        var environment = await GetEnvironment();
        // Asked once more, not more: each look can take a minute, and the board's try waits on this.
        if (environment.Sandbox is null) environment = await GetEnvironment();
        if (environment.Sandbox is null) return actual == expected;
        var checker = new CustomChecker(environment.Toolchains.FirstOrDefault(t => t.Language == CodeLanguage.Python), LauncherFor(environment));
        Workspace workspace;
        try { workspace = Workspace.Create(Configuration.WorkDirectory); } catch (Exception) { return false; }
        try
        {
            var verdicts = await checker.Check(custom.PythonChecker, [new CustomChecker.Case(args, expected, actual)], workspace);
            return verdicts is CustomChecker.Result.Success { Verdicts: [CustomChecker.Verdict.Decided { Passed: var passed }, ..] } && passed;
        }
        finally
        {
            if (!Configuration.KeepWorkDirectories) workspace.Remove();
        }
    }

    /// Runs a project of several files: the same harness, limits and sandbox as one file.
    public Task<RunResult> Run(BuildProject project, ProblemDossier dossier, List<TestCase> tests) => Run(project, dossier, tests, CancellationToken.None);

    public async Task<RunResult> Run(BuildProject project, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken) =>
        (await RunEach(project, dossier, tests, cancellationToken)).Covering(tests);

    private async Task<RunResult> RunEach(BuildProject project, ProblemDossier dossier, List<TestCase> tests, CancellationToken cancellationToken)
    {
        if (project.Language == CodeLanguage.Sql || dossier.Sql is not null)
            return new RunResult(RunResult.StatusType.Unavailable, project.Language, [], wallTimeMs: 0, message: "A SQL question is answered in one query.");
        return await Job(project.Language, cancellationToken) switch
        {
            JobOrRefusal.Ready ready => await ready.Job.Run(project, dossier, tests, cancellationToken),
            JobOrRefusal.Refused refused => refused.Result,
            _ => throw new InvalidOperationException(),
        };
    }

    /// An app task's run in the framework `formats/stacks.json` names `framework`, its packages from the shared store.
    public Task<AppReport> Run(Dictionary<string, string> files, string framework, List<string> tests) =>
        Stacks.Named(framework) is { } stack ? Run(files, stack, tests)
            : Task.FromResult(AppReport.Unavailable($"This app doesn't know the framework {framework}."));

    /// Runs an Apps question's tests in its framework: `files` is the whole project (path to text), `tests` the test files to run.
    /// The stack's packages are fetched first if they aren't here (`progress` hears how far), the runtime must be at or past the
    /// stack's minimum (Windows downloads its pinned one when what is installed is older), and the run has the stack's own limits.
    /// Never throws: what stopped it is in the report.
    public async Task<AppReport> Run(Dictionary<string, string> files, Stack stack, List<string> tests, PackageStore? packages = null,
        Action<PackageState>? progress = null, CancellationToken cancellationToken = default)
    {
        packages ??= PackageStore.Shared;
        var environment = await GetEnvironment();
        var toolchain = environment.Toolchains.FirstOrDefault(t => t.Language == stack.Language);
        if (toolchain is null && environment.Detection.Unchecked.Contains(stack.Language)) return AppReport.Unavailable(Unchecked(stack.Language).Message ?? "");
        if (toolchain is null || !stack.Accepts(toolchain))
        {
            // Windows: the pinned runtime is new enough for every stack; it is downloaded now, once.
            switch (await Provided(stack.Language, cancellationToken))
            {
                case RuntimeState.Ready ready:
                    toolchain = ready.Toolchain;
                    environment = await GetEnvironment();
                    break;
                case RuntimeState.Failed failed when toolchain is null:
                    return AppReport.Unavailable(NotInstalled(stack.Language, failed.Reason).Message ?? "");
                default:
                    if (toolchain is null) return AppReport.Unavailable(NotInstalled(stack.Language, null).Message ?? "");
                    break;
            }
        }
        if (environment.Sandbox is null) return AppReport.Unavailable(SandboxUnchecked(stack.Language).Message ?? "");
        if (!stack.Accepts(toolchain))
            return AppReport.Unavailable($"{stack.Name} needs {stack.Language.DisplayName} {stack.Runtime} or later; this PC has {toolchain.Version}.");
        string folder;
        try
        {
            folder = await packages.Provide(stack, progress, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return AppReport.Unavailable("cancelled");
        }
        catch (Exception error)
        {
            return AppReport.Unavailable($"Couldn't download {stack.Name}'s packages: {PackageStore.Plain(error)}");
        }
        var run = new FrameworkRun(stack, toolchain, folder, LauncherFor(environment), Configuration);
        return await run.Run(files, tests, cancellationToken);
    }

    /// Why this PC can't run `stack`, in words that say what is needed: no runtime, or one older than the stack's minimum, with no
    /// pinned runtime to download (a run downloads the pinned one, which is new enough for every stack). Null when it can, and when the
    /// look didn't answer (a run says so then).
    public async Task<string?> RuntimeProblem(Stack stack)
    {
        var environment = await GetEnvironment();
        var toolchain = environment.Toolchains.FirstOrDefault(t => t.Language == stack.Language);
        if (toolchain is null && environment.Detection.Unchecked.Contains(stack.Language)) return null;
        if ((toolchain is null || !stack.Accepts(toolchain)) && RuntimePins.For(stack.Language) is not null) return null;
        var wanted = $"{stack.Language.DisplayName} {stack.Runtime} or later";
        if (toolchain is null) return $"{stack.Name} needs {wanted}, which isn't on this PC. {InstallHint(stack.Language, null)}";
        return stack.Accepts(toolchain) ? null : $"{stack.Name} needs {wanted}; this PC has {toolchain.Version}. {InstallHint(stack.Language, null)}";
    }

    private abstract record JobOrRefusal
    {
        internal sealed record Ready(RunJob Job) : JobOrRefusal;
        internal sealed record Refused(RunResult Result) : JobOrRefusal;
    }

    /// The run's job, or why there is none. A look that didn't answer is never reported as missing.
    private async Task<JobOrRefusal> Job(CodeLanguage language, CancellationToken cancellationToken)
    {
        var environment = await GetEnvironment();
        var toolchain = environment.Toolchains.FirstOrDefault(t => t.Language == language);
        if (toolchain is null)
        {
            if (environment.Detection.Unchecked.Contains(language)) return new JobOrRefusal.Refused(Unchecked(language));
            // Windows: what isn't installed is downloaded now, once.
            switch (await Provided(language, cancellationToken))
            {
                case RuntimeState.Ready ready:
                    toolchain = ready.Toolchain;
                    environment = await GetEnvironment();
                    break;
                case RuntimeState.Failed failed:
                    return new JobOrRefusal.Refused(NotInstalled(language, failed.Reason));
                default:
                    return new JobOrRefusal.Refused(NotInstalled(language, null));
            }
        }
        if (environment.Sandbox is null) return new JobOrRefusal.Refused(SandboxUnchecked(language));
        return new JobOrRefusal.Ready(new RunJob(Configuration, toolchain, environment.Toolchains.FirstOrDefault(t => t.Language == CodeLanguage.Python),
            LauncherFor(environment)));
    }

    /// The downloaded runtime for a language nothing installed covers: fetched, checked and unpacked, then found by the next look.
    private async Task<RuntimeState> Provided(CodeLanguage language, CancellationToken cancellationToken)
    {
        if (runtimes is null) return new RuntimeState.Unavailable();
        RuntimeState state;
        try { state = await runtimes.Provide(language, cancellationToken); }
        catch (OperationCanceledException) { return new RuntimeState.Failed("cancelled"); }
        if (state is RuntimeState.Ready) lock (gate) detection = null;
        return state;
    }

    internal static RunResult Unchecked(CodeLanguage language) =>
        new(RunResult.StatusType.Unavailable, language, [], wallTimeMs: 0,
            message: $"Couldn't check for {language.DisplayName} just now: this PC was too busy to answer. Run again in a moment.");

    internal static RunResult SandboxUnchecked(CodeLanguage language) =>
        new(RunResult.StatusType.Unavailable, language, [], wallTimeMs: 0,
            message: "Couldn't check the sandbox your code runs in just now: this PC was too busy to answer. Run again in a moment.");

    private static RunResult NotInstalled(CodeLanguage language, string? reason) =>
        new(RunResult.StatusType.Unavailable, language, [], wallTimeMs: 0,
            message: $"{language.DisplayName} isn't installed on this PC. {InstallHint(language, reason)}");

    /// Does the one-time work a language needs before its first run, so that run is fast: on Windows the runtime's download, and for
    /// C++ building the precompiled runtime (~0.6 s, once per toolchain). Call it when the candidate picks a language. Returns false
    /// if the language isn't available.
    public async Task<bool> WarmUp(CodeLanguage language, CancellationToken cancellationToken = default)
    {
        // SQL is the library in this process: there is nothing to prepare.
        if (language == CodeLanguage.Sql) return true;
        var environment = await GetEnvironment();
        var toolchain = environment.Toolchains.FirstOrDefault(t => t.Language == language);
        if (toolchain is null && await Provided(language, cancellationToken) is RuntimeState.Ready ready)
        {
            toolchain = ready.Toolchain;
            environment = await GetEnvironment();
        }
        if (toolchain is null || environment.Sandbox is null) return false;
        if (language == CodeLanguage.Cpp)
            return await CppRuntimeCache.Shared.ArtifactsFor(toolchain, Configuration.CacheDirectory, LauncherFor(environment)) is not null;
        return true;
    }

    private static Launcher LauncherFor(EnvironmentState environment) => new(environment.Sandbox ?? false, Launcher.AvailableStackKB());

    /// Detection runs once per runner; concurrent first callers share it. One a busy PC left with unanswered probes is not kept: the
    /// next caller (a Run, the app's retry) looks again, so a timeout never stands for the launch as "missing".
    private async Task<EnvironmentState> GetEnvironment()
    {
        Task<EnvironmentState> task;
        lock (gate)
        {
            if (detection is null)
            {
                var fixedChains = fixedToolchains;
                var wantSandbox = Configuration.Sandbox;
                var probe = sandboxProbe;
                var look = locate;
                detection = Task.Run(async () =>
                {
                    var sandbox = wantSandbox ? probe() : Task.FromResult<bool?>(false);
                    var found = fixedChains is not null ? new ToolchainDetection(fixedChains) : await look();
                    return new EnvironmentState(found, await sandbox);
                });
            }
            task = detection;
        }
        var environment = await task;
        Action<ToolchainDetection>? heard;
        lock (gate)
        {
            if (!environment.IsComplete && detection == task) detection = null;
            heard = detectionHeard;
        }
        heard?.Invoke(environment.Detection);
        return environment;
    }

    private static string InstallHint(CodeLanguage language, string? reason) => language switch
    {
        CodeLanguage.Sql => "SQL is built into OpenGrind.",
        _ when reason is not null => $"OpenGrind couldn't download it: {reason}",
        CodeLanguage.Cpp when OperatingSystem.IsLinux() => "Install clang and libc++ (for example: sudo apt install clang libc++-dev libc++abi-dev libclang-rt-dev).",
        _ => "OpenGrind has no download of it for this PC's processor.",
    };
}
