import Foundation
import OpenGrindCore

/// Runs candidate code against dossier tests on this Mac.
///
/// Each run gets a fresh directory with the candidate's code, a generic per-language
/// harness and a spec of the test inputs. The harness runs as a subprocess in its own
/// process group under `sandbox-exec` (no network, no writes outside the directory, no
/// child processes), with a CPU limit, a larger stack, a wall-clock limit per test and
/// per run, and a memory watchdog. Results come back through a file, never stdout, and
/// are compared here. See docs/mac/modules/runner.md for the design and measured behaviour.
public actor LocalCodeRunner: CodeRunner {
    public struct Configuration: Sendable {
        /// Wall-clock limit for one test, from the moment the harness starts it.
        public var perTestTimeout: Duration
        /// Wall-clock limit for running all tests, compile time excluded.
        public var totalTimeout: Duration
        public var compileTimeout: Duration
        /// Memory for the candidate's code. Each runtime gets a fixed allowance on top
        /// (JVM, V8), and the watchdog measures the process group's physical footprint.
        public var memoryLimitMB: Int
        /// Output captured per test (characters for Python and JavaScript, bytes otherwise).
        public var outputLimitPerTest: Int
        /// The process is stopped when any of its output files grows past this.
        public var outputLimitTotalBytes: Int64
        /// Use `sandbox-exec` when it works on this Mac. Without it the limits still apply.
        public var sandbox: Bool
        /// Where run directories are created.
        public var workDirectory: URL
        /// Leave run directories in place, for debugging a harness.
        public var keepWorkDirectories: Bool
        /// Where the precompiled C++ runtime is kept between runs and launches (~20 MB).
        public var cacheDirectory: URL

        public init(
            perTestTimeout: Duration = .seconds(2), totalTimeout: Duration = .seconds(10),
            compileTimeout: Duration = .seconds(30), memoryLimitMB: Int = 512, outputLimitPerTest: Int = 8192,
            outputLimitTotalBytes: Int64 = 16 << 20, sandbox: Bool = true,
            workDirectory: URL = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-runs", isDirectory: true),
            keepWorkDirectories: Bool = false,
            cacheDirectory: URL = FileManager.default.urls(for: .cachesDirectory, in: .userDomainMask)[0]
                .appendingPathComponent("OpenGrind/cpp-runtime", isDirectory: true)
        ) {
            self.perTestTimeout = perTestTimeout; self.totalTimeout = totalTimeout; self.compileTimeout = compileTimeout
            self.memoryLimitMB = memoryLimitMB; self.outputLimitPerTest = outputLimitPerTest
            self.outputLimitTotalBytes = outputLimitTotalBytes; self.sandbox = sandbox
            self.workDirectory = workDirectory; self.keepWorkDirectories = keepWorkDirectories
            self.cacheDirectory = cacheDirectory
        }
    }

    private struct Environment: Sendable {
        var detection: ToolchainDetection
        /// Nil when the sandbox check didn't answer in time: none of the candidate's code runs until it has.
        var sandbox: Bool?
        var toolchains: [Toolchain] { detection.toolchains }
        /// Every answer came: kept for the life of the runner. Otherwise the next call looks again.
        var isComplete: Bool { detection.isComplete && sandbox != nil }
    }

    public nonisolated let configuration: Configuration
    private let fixedToolchains: [Toolchain]?
    private var detection: Task<Environment, Never>?
    private var detectionHeard: (@Sendable (ToolchainDetection) -> Void)?
    private let sandboxProbe: @Sendable () async -> Bool?
    private let locate: @Sendable () async -> ToolchainDetection

    /// - Parameter toolchains: use exactly these instead of detecting what is installed.
    public init(configuration: Configuration = Configuration(), toolchains: [Toolchain]? = nil) {
        self.init(configuration: configuration, toolchains: toolchains, locate: { await ToolchainLocator.detectAll() },
                  sandboxProbe: { await Sandbox.isAvailable() })
    }

    /// For tests: `locate` and `sandboxProbe` stand in for asking this Mac; nil from the probe is a check that didn't answer.
    public init(configuration: Configuration, toolchains: [Toolchain]? = nil, locate: @escaping @Sendable () async -> ToolchainDetection,
         sandboxProbe: @escaping @Sendable () async -> Bool?) {
        self.configuration = configuration
        self.fixedToolchains = toolchains
        self.locate = locate
        self.sandboxProbe = sandboxProbe
    }

    /// The code a candidate starts from in `language`: the signature the tests call, with
    /// an empty body, and `ListNode`/`TreeNode` definitions as comments when used.
    public static func starterCode(for dossier: ProblemDossier, language: CodeLanguage) -> String {
        // A SQL question is answered in SQL only, and no other question is.
        if let task = dossier.sql { return language == .sql ? StarterCode.sql(task) : "" }
        if language == .sql { return "" }
        let code = StarterCode.make(for: dossier.signature, language: language)
        return dossier.isBuild ? StarterCode.projectNote(language) + code : code
    }

    /// `code` indented by `indentSize` spaces a step in place of four: a starter as the editor's indent setting has it.
    public static func reindented(_ code: String, indentSize: Int) -> String {
        StarterCode.reindent(code, indentSize: indentSize)
    }

    /// The named methods with empty bodies, ready to paste into the class: what a newly opened stage adds.
    public static func methodStubs(for dossier: ProblemDossier, methods: [String], language: CodeLanguage) -> String {
        guard case .design(let design) = dossier.signature else { return "" }
        let chosen = methods.compactMap { name in design.methods.first { $0.name == name } }
        return StarterCode.stubs(chosen, language: language)
    }

    public func availableLanguages() async -> [CodeLanguage] {
        // A language whose look didn't answer isn't known to be missing: it is offered, and a run looks again.
        let environment = await environment()
        let installed = Set(environment.toolchains.map(\.language)).union(environment.detection.unchecked)
        // SQL is built into the app, so it is always there; only a SQL question offers it.
        return CodeLanguage.programming.filter(installed.contains) + [.sql]
    }

    /// The toolchain used for each available language, for display in settings.
    public func toolchains() async -> [Toolchain] {
        await environment().toolchains
    }

    /// What was found and what couldn't be checked. A look a busy Mac left unanswered is tried again on the next call.
    public func detection() async -> ToolchainDetection {
        await environment().detection
    }

    /// Told every look's answer, whoever asked for it (a Run, a lesson's recorder, the app): a look that answers after the app's own
    /// gave up is how the app learns what this Mac has.
    public func onDetection(_ heard: @escaping @Sendable (ToolchainDetection) -> Void) {
        detectionHeard = heard
    }

    /// Forgets what was found, so the next call looks again: Settings' Check again.
    public func redetect() async {
        detection = nil
        // What C++ debugging found (the debugger, whether it may ask for a password) can change with the Mac's settings too.
        await CppRecorderSupport.shared.forget()
    }

    /// Whether runs are sandboxed: requested in the configuration and working on this Mac. False also while the check hasn't
    /// answered, when nothing runs (`launcherIfChecked`).
    public func isSandboxed() async -> Bool {
        await environment().sandbox ?? false
    }

    /// The launcher for the candidate's code, or nil while the sandbox check hasn't answered: then nothing runs, rather than run
    /// unsandboxed without a word.
    func launcherIfChecked() async -> Launcher? {
        let environment = await environment()
        guard environment.sandbox != nil else { return nil }
        return launcher(for: environment)
    }

    /// One result per test, whatever happened (`RunResult.covering`).
    public func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        await runEach(code: code, language: language, dossier: dossier, tests: tests).covering(tests)
    }

    private func runEach(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        // A SQL question is judged by SQLite itself, in this process: no toolchain, no child process.
        if language == .sql || dossier.sql != nil {
            guard language == .sql, let task = dossier.sql else {
                return RunResult(status: .unavailable, language: language, cases: [],
                                 message: language == .sql ? "This is not a SQL question." : "A SQL question is answered in SQL.", wallTimeMs: 0)
            }
            // Cancellable like a child process: an interview's quiet check is cancelled when the
            // candidate runs their own code, and must stop rather than run on beside it.
            let stop = SQLiteJudge.Stop()
            let judge = SQLiteJudge(perTestTimeout: configuration.perTestTimeout, stop: stop)
            return await withTaskCancellationHandler {
                await Task.detached { judge.run(code: code, task: task, tests: tests) }.value
            } onCancel: {
                stop.set()
            }
        }
        switch await job(for: language) {
        case .ready(let job): return await job.run(code: code, dossier: dossier, tests: tests)
        case .refused(let result): return result
        }
    }

    /// Whether `compare` accepts `actual` for `expected` on `args`, judged as a run judges one test: the comparator's modes and
    /// float tolerance, a fingerprinted answer, or the question's custom checker in the sandbox. A checker that can't run, or
    /// raises, accepts nothing, as it fails the test in a run. While the sandbox check hasn't answered (a busy Mac) the checker can't
    /// run; the check is asked once more, and if it still hasn't answered an answer equal to the expected one is accepted. A different
    /// answer the checker alone would accept is then still judged "no": open (open since 28 Nov).
    public func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], compare: CompareMode) async -> Bool {
        guard case .custom(let source) = compare else {
            return Comparator.matches(expected: expected, actual: actual, mode: compare)
        }
        var environment = await environment()
        // Asked once more, not more: each look can take a minute, and the board's try waits on this.
        if environment.sandbox == nil { environment = await self.environment() }
        guard environment.sandbox != nil else { return actual == expected }
        let checker = CustomChecker(python: environment.toolchains.first { $0.language == .python }, launcher: launcher(for: environment))
        guard let workspace = try? Workspace.create(in: configuration.workDirectory) else { return false }
        defer { if !configuration.keepWorkDirectories { workspace.remove() } }
        let verdicts = await checker.check(source: source, cases: [.init(args: args, expected: expected, actual: actual)], in: workspace)
        guard case .success(let all) = verdicts, case .decided(let passed)? = all.first else { return false }
        return passed
    }

    /// Runs a project of several files: the same harness, limits and sandbox as one file.
    public func run(project: BuildProject, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        await runEach(project: project, dossier: dossier, tests: tests).covering(tests)
    }

    private func runEach(project: BuildProject, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        if project.language == .sql || dossier.sql != nil {
            return RunResult(status: .unavailable, language: project.language, cases: [],
                             message: "A SQL question is answered in one query.", wallTimeMs: 0)
        }
        switch await job(for: project.language) {
        case .ready(let job): return await job.run(project: project, dossier: dossier, tests: tests)
        case .refused(let result): return result
        }
    }

    /// Runs an Apps question's tests in its framework: `files` is the whole project (path to text), `tests` the test files to run.
    /// The stack's packages are fetched first if they aren't here (`progress` hears how far), the runtime must be at or past the
    /// stack's minimum, and the run has the stack's own limits. Never throws: what stopped it is in the report.
    public func run(app files: [String: String], stack: Stack, tests: [String], packages: PackageStore = .shared,
                    progress: (@Sendable (PackageState) -> Void)? = nil) async -> AppReport {
        let environment = await environment()
        guard let toolchain = environment.toolchains.first(where: { $0.language == stack.language }) else {
            let refusal = environment.detection.unchecked.contains(stack.language) ? Self.unchecked(stack.language) : Self.notInstalled(stack.language)
            return .unavailable(refusal.message ?? "")
        }
        guard environment.sandbox != nil else { return .unavailable(Self.sandboxUnchecked(stack.language).message ?? "") }
        guard stack.accepts(toolchain) else {
            return .unavailable("\(stack.name) needs \(stack.language.displayName) \(stack.runtime) or later; this Mac has \(toolchain.version). "
                + Self.installHint(for: stack.language))
        }
        let folder: URL
        do {
            folder = try await packages.provide(stack, progress: progress)
        } catch {
            return .unavailable("Couldn't download \(stack.name)'s packages: \(PackageStore.plain(error))")
        }
        let run = FrameworkRun(stack: stack, toolchain: toolchain, packages: folder, launcher: launcher(for: environment), configuration: configuration)
        return await run.run(files: files, tests: tests)
    }

    /// An app task's run in the framework `formats/stacks.json` names `framework`, its packages from the shared store.
    public func run(app files: [String: String], framework: String, tests: [String]) async -> AppReport {
        guard let stack = Stacks.named(framework) else { return .unavailable("This app doesn't know the framework \(framework).") }
        return await run(app: files, stack: stack, tests: tests)
    }

    /// Why this Mac can't run `stack`, in words that say what is needed: no runtime, or one older than the stack's minimum. Nil when
    /// it can, and when the look didn't answer (a run says so then).
    public func runtimeProblem(for stack: Stack) async -> String? {
        let environment = await environment()
        let wanted = "\(stack.language.displayName) \(stack.runtime) or later"
        guard let toolchain = environment.toolchains.first(where: { $0.language == stack.language }) else {
            if environment.detection.unchecked.contains(stack.language) { return nil }
            return "\(stack.name) needs \(wanted), which isn't on this Mac. " + Self.installHint(for: stack.language)
        }
        guard stack.accepts(toolchain) else {
            return "\(stack.name) needs \(wanted); this Mac has \(toolchain.version). " + Self.installHint(for: stack.language)
        }
        return nil
    }

    private enum JobOrRefusal { case ready(RunJob), refused(RunResult) }

    /// The run's job, or why there is none. A look that didn't answer is never reported as missing.
    private func job(for language: CodeLanguage) async -> JobOrRefusal {
        let environment = await environment()
        guard let toolchain = environment.toolchains.first(where: { $0.language == language }) else {
            return .refused(environment.detection.unchecked.contains(language) ? Self.unchecked(language) : Self.notInstalled(language))
        }
        guard environment.sandbox != nil else { return .refused(Self.sandboxUnchecked(language)) }
        return .ready(RunJob(
            configuration: configuration, toolchain: toolchain,
            checkerPython: environment.toolchains.first { $0.language == .python },
            launcher: launcher(for: environment)))
    }

    static func unchecked(_ language: CodeLanguage) -> RunResult {
        RunResult(status: .unavailable, language: language, cases: [],
                  message: "Couldn't check for \(language.displayName) just now: this Mac was too busy to answer. Run again in a moment.",
                  wallTimeMs: 0)
    }

    static func sandboxUnchecked(_ language: CodeLanguage) -> RunResult {
        RunResult(status: .unavailable, language: language, cases: [],
                  message: "Couldn't check the sandbox your code runs in just now: this Mac was too busy to answer. Run again in a moment.",
                  wallTimeMs: 0)
    }

    private static func notInstalled(_ language: CodeLanguage) -> RunResult {
        RunResult(status: .unavailable, language: language, cases: [],
                  message: "\(language.displayName) isn't installed on this Mac. \(installHint(for: language))",
                  wallTimeMs: 0)
    }

    /// Does the one-time work a language needs before its first run, so that run is fast:
    /// for C++, building the precompiled runtime (~0.6 s, once per toolchain). Call it when
    /// the candidate picks a language. Returns false if the language isn't available.
    @discardableResult
    public func warmUp(_ language: CodeLanguage) async -> Bool {
        // SQL is the library in this process: there is nothing to prepare.
        if language == .sql { return true }
        let environment = await environment()
        guard let toolchain = environment.toolchains.first(where: { $0.language == language }), environment.sandbox != nil else { return false }
        if language == .cpp {
            return await CppRuntimeCache.shared.artifacts(
                for: toolchain, under: configuration.cacheDirectory, launcher: launcher(for: environment)) != nil
        }
        return true
    }

    private func launcher(for environment: Environment) -> Launcher {
        Launcher(sandboxed: environment.sandbox ?? false, stackKB: Launcher.availableStackKB())
    }

    /// Detection runs once per runner; concurrent first callers share it. One a busy Mac left with unanswered probes is not kept:
    /// the next caller (a Run, the app's retry) looks again, so a timeout never stands for the launch as "missing".
    private func environment() async -> Environment {
        if let detection { return await detection.value }
        let fixed = fixedToolchains
        let wantSandbox = configuration.sandbox
        let probe = sandboxProbe, locate = locate
        let task = Task {
            async let sandbox: Bool? = wantSandbox ? probe() : false
            let found = if let fixed { ToolchainDetection(toolchains: fixed) } else { await locate() }
            return Environment(detection: found, sandbox: await sandbox)
        }
        detection = task
        let environment = await task.value
        if !environment.isComplete, detection == task { detection = nil }
        detectionHeard?(environment.detection)
        return environment
    }

    private static func installHint(for language: CodeLanguage) -> String {
        switch language {
        case .python: "Install it with `brew install python`."
        case .cpp: "Install the Xcode Command Line Tools with `xcode-select --install`."
        case .java: "Install a JDK with `brew install openjdk`, or set JAVA_HOME."
        case .javascript: "Install Node.js with `brew install node`."
        case .sql: "SQL is built into OpenGrind."
        }
    }
}
