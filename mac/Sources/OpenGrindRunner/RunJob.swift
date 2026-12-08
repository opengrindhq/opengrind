import Foundation
import OpenGrindCore

/// One call to `LocalCodeRunner.run`: write files, compile, run the harness (relaunching
/// past crashes), compare, and assemble a `RunResult`.
struct RunJob: Sendable {
    let configuration: LocalCodeRunner.Configuration
    let toolchain: Toolchain
    /// For `CompareMode.custom`; may differ from `toolchain` (a Java run still checks in Python).
    let checkerPython: Toolchain?
    let launcher: Launcher

    /// Extra time before the first test may start: JVM start-up on a busy machine.
    static let startupAllowance: Duration = .seconds(3)

    /// One file, as every question but a Build one has. The project rules are not applied: what this path
    /// accepts stays what it has always accepted.
    func run(code: String, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        let entry = BuildProject.entryFile(for: toolchain.language, signature: dossier.signature)
        let project = BuildProject(language: toolchain.language, files: [entry: code], entry: entry)
        return await run(project: project, dossier: dossier, tests: tests, checkRules: false)
    }

    func run(project: BuildProject, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        // Tests of Codebase phases with different Java stacks run apart, each group on its own stack.
        let stacks = toolchain.language == .java ? Array(Set(tests.map(\.stackMb))) : [nil]
        guard stacks.count > 1 else {
            return await run(project: project, dossier: dossier, tests: tests, checkRules: true, stackMb: stacks.first ?? nil)
        }
        var parts: [RunResult] = []
        for stack in stacks.sorted(by: { ($0 ?? Int.max) > ($1 ?? Int.max) }) {
            let group = tests.filter { $0.stackMb == stack }
            let part = await run(project: project, dossier: dossier, tests: group, checkRules: true, stackMb: stack)
            parts.append(part)
            // A project that doesn't compile or load says so once.
            if !part.status.ranTests { return part.covering(tests) }
        }
        return Self.merged(parts, language: toolchain.language).covering(tests)
    }

    /// Runs of groups of one run's tests as one result: the worst status, the first message.
    static func merged(_ parts: [RunResult], language: CodeLanguage) -> RunResult {
        let order: [RunResult.Status] = [.internalError, .unavailable, .compileError, .timeout, .memoryLimit, .runtimeError, .failed, .passed]
        let status = order.first { worst in parts.contains { $0.status == worst } } ?? .passed
        return RunResult(
            status: status, language: language, cases: parts.flatMap(\.cases),
            message: parts.first { $0.status == status && $0.message != nil }?.message ?? parts.lazy.compactMap(\.message).first,
            wallTimeMs: parts.map(\.wallTimeMs).reduce(0, +), rejected: parts.lazy.compactMap(\.rejected).first)
    }

    /// The wall-clock limit of one test: its own limit when it has one in this language (with room for the harness's work
    /// around the calls, which its own time leaves out), else the configured one.
    func perTestTimeout(_ test: TestCase) -> Duration {
        guard let ms = test.timeMs?.milliseconds(for: toolchain.language) else { return configuration.perTestTimeout }
        return max(configuration.perTestTimeout, .milliseconds(ms) + Self.largeTestAllowance)
    }

    /// Time a large test's harness spends outside the calls it is timed on: turning its long answer into JSON and writing it.
    static let largeTestAllowance: Duration = .seconds(2)

    /// The whole run's limit, raised by every test's own limit so the large ones fit.
    func totalTimeout(_ tests: [TestCase]) -> Duration {
        tests.reduce(configuration.totalTimeout) { total, test in
            guard test.timeMs?.milliseconds(for: toolchain.language) != nil else { return total }
            return total + perTestTimeout(test)
        }
    }

    private func run(project: BuildProject, dossier: ProblemDossier, tests: [TestCase], checkRules: Bool, stackMb: Int? = nil) async -> RunResult {
        let started = ContinuousClock.now
        let language = toolchain.language
        // One result per test: a run that never reached the tests has every test not run.
        func finish(_ status: RunResult.Status, _ cases: [CaseResult] = [], message: String? = nil,
                    rejected: RunResult.Rejection? = nil) -> RunResult {
            let elapsed = ContinuousClock.now - started
            let ms = Double(elapsed.components.seconds) * 1000 + Double(elapsed.components.attoseconds) / 1e15
            return RunResult(status: status, language: language, cases: cases, message: message, wallTimeMs: ms, rejected: rejected)
                .covering(tests)
        }

        if case .function(let f) = dossier.signature, let index = f.inPlaceArgument, !f.params.indices.contains(index) {
            return finish(.internalError, message: "the problem's inPlaceArgument (\(index)) is not a parameter index")
        }
        // Before anything is written or compiled, so a bad project reads as the candidate's to fix.
        if checkRules, let problem = project.problem() { return finish(.compileError, message: problem, rejected: .project) }
        let expectedEntry = BuildProject.entryFile(for: language, signature: dossier.signature)
        guard project.entry == expectedEntry else {
            return finish(.internalError, message: "the project's entry file is \(project.entry), but the harness loads \(expectedEntry)")
        }

        let workspace: Workspace
        do {
            workspace = try Workspace.create(in: configuration.workDirectory)
        } catch {
            return finish(.internalError, message: "\(error)")
        }
        defer { if !configuration.keepWorkDirectories { workspace.remove() } }

        let cppRuntime = language == .cpp
            ? await CppRuntimeCache.shared.artifacts(for: toolchain, under: configuration.cacheDirectory, launcher: launcher)
            : nil
        var adapter = LanguageAdapters.make(for: toolchain, project: project, cppRuntime: cppRuntime)
        let others = project.files.keys.filter { $0 != project.entry }.sorted()
        do {
            try adapter.prepare(signature: dossier.signature, in: workspace)
            let spec = HarnessSpec(signature: dossier.signature, language: language, sourceFile: adapter.sourceFile,
                                   tests: tests, outputLimit: configuration.outputLimitPerTest,
                                   files: others.isEmpty ? nil : [project.entry] + others, stackMb: stackMb)
            try workspace.write("spec.json", String(decoding: JSONEncoder().encode(spec), as: UTF8.self))
        } catch {
            return finish(.internalError, message: "\(error)")
        }

        var compiled = await compile(adapter, in: workspace)
        if compiled == .cacheFailed, let cppRuntime {
            // A stale or damaged cache entry must never look like the candidate's mistake:
            // drop it and compile the runtime from source this time.
            await CppRuntimeCache.shared.invalidate(cppRuntime)
            adapter = LanguageAdapters.make(for: toolchain, project: project, cppRuntime: nil)
            do { try adapter.prepare(signature: dossier.signature, in: workspace) } catch {
                return finish(.internalError, message: "\(error)")
            }
            compiled = await compile(adapter, in: workspace)
        }
        switch compiled {
        case .ready: break
        case .cacheFailed: return finish(.internalError, message: "the C++ runtime cache failed to compile")
        case .failed(let status, let message): return finish(status, message: message)
        }

        let execution = await execute(adapter: adapter, workspace: workspace, tests: tests)
        switch execution {
        case .compileError(let message):
            return finish(.compileError, message: message)
        case .internalError(let message):
            return finish(.internalError, message: message)
        case .cancelled:
            return finish(.internalError, message: "cancelled")
        case .outcomes(let outcomes, let loadError):
            let (cases, checkerProblem) = await judge(outcomes, tests: tests, compare: dossier.compare, workspace: workspace)
            var status = Self.status(of: outcomes, cases: cases, checkerProblem: checkerProblem)
            if status == .passed, loadError != nil { status = .runtimeError }
            // An internal failure always says what it was; "Runner error:" alone explains nothing.
            let internalProblem = status == .internalError ? outcomes.lazy.compactMap { outcome -> String? in
                if case .failed(.internal, let error, _, _) = outcome { return error }
                return nil
            }.first : nil
            return finish(status, cases, message: checkerProblem ?? loadError ?? internalProblem)
        }
    }

    // MARK: - Compilation

    enum CompileOutcome: Equatable {
        case ready
        /// Failed because of the C++ runtime cache, not the candidate's code.
        case cacheFailed
        case failed(RunResult.Status, String)
    }

    private func compile(_ adapter: any LanguageAdapter, in workspace: Workspace) async -> CompileOutcome {
        guard let command = adapter.compileCommand(in: workspace) else { return .ready }
        let outcome = await launcher.runToCompletion(
            command, in: workspace, allowProcessCreation: true, timeout: configuration.compileTimeout,
            memoryLimitMB: 4096, log: "compile.log")
        switch outcome {
        case .finished(.exited(0)):
            return .ready
        case .finished(.exited):
            let output = workspace.read("compile.log") ?? ""
            if let cpp = adapter as? CppAdapter, cpp.cacheFailed(output) { return .cacheFailed }
            return .failed(.compileError, adapter.cleanCompilerOutput(output))
        case .finished(let exit):
            return .failed(.internalError, "the compiler crashed (\(exit)): " + workspace.tail("compile.log", limit: 500))
        case .killed(.timeout):
            return .failed(.compileError, "Compilation took longer than \(Self.format(configuration.compileTimeout)) and was stopped.")
        case .killed(.memory):
            return .failed(.compileError, "The compiler ran out of memory.")
        case .killed(.output):
            return .failed(.compileError, "The compiler produced too much output.")
        case .killed(.cancelled):
            return .failed(.internalError, "cancelled")
        }
    }

    // MARK: - Execution

    enum CaseOutcome: Sendable, Equatable {
        enum Kind: String, Sendable { case exception, memory, timeout, crash, output, `internal`, notRun }
        case returned(actual: JSONValue, ms: Double, stdout: String)
        case failed(kind: Kind, error: String, partial: JSONValue?, stdout: String)
    }

    enum Execution {
        /// One outcome per test; `loadError` is set when the code failed before any test ran.
        case outcomes([CaseOutcome], loadError: String?)
        case compileError(String)
        case internalError(String)
        case cancelled
    }

    private func execute(adapter: any LanguageAdapter, workspace: Workspace, tests: [TestCase]) async -> Execution {
        let testCount = tests.count
        let totalTimeout = totalTimeout(tests)
        /// What a timed-out test's message names: its own limit, not the slack the kill waits on top of it.
        func ownLimit(_ index: Int?) -> Duration {
            guard let index, tests.indices.contains(index), let ms = tests[index].timeMs?.milliseconds(for: toolchain.language) else {
                return configuration.perTestTimeout
            }
            return max(configuration.perTestTimeout, .milliseconds(ms))
        }
        func limit(_ index: Int?) -> Duration {
            guard let index, tests.indices.contains(index) else { return configuration.perTestTimeout }
            return perTestTimeout(tests[index])
        }
        let resultsPath = workspace.file("results.jsonl")
        let log: ResultsLog
        do { log = try ResultsLog(path: resultsPath) } catch { return .internalError("\(error)") }

        var outcomes = [CaseOutcome?](repeating: nil, count: testCount)
        let totalDeadline = ContinuousClock.now + totalTimeout
        let memoryLimit = UInt64(configuration.memoryLimitMB + adapter.runtimeOverheadMB) << 20
        let limits = RuntimeLimits(memoryLimitMB: configuration.memoryLimitMB, stackKB: launcher.stackKB)
        var next = 0
        var launches = 0

        func stopRemaining(from index: Int, because reason: String) {
            for i in index..<testCount where outcomes[i] == nil {
                outcomes[i] = .failed(kind: .notRun, error: reason, partial: nil, stdout: "")
            }
        }

        while true {
            launches += 1
            let stdoutName = "stdout-\(launches).log", stderrName = "stderr-\(launches).log"
            var command = adapter.runCommand(in: workspace, limits: limits)
            command.arguments += [workspace.file("spec.json"), resultsPath, String(next)]
            let child: ChildProcess
            do {
                child = try launcher.launch(
                    command, in: workspace, allowProcessCreation: false,
                    cpuSeconds: Int(totalTimeout.components.seconds) * 2 + 5,
                    stdout: stdoutName, stderr: stderrName)
            } catch {
                return .internalError("\(error)")
            }

            // Per-test deadlines come from the harness's own "start" records.
            var current: Int?
            var phaseDeadline = ContinuousClock.now + limit(next) + Self.startupAllowance
            var fatal: HarnessRecord?
            var done = false
            func consume(_ records: [HarnessRecord]) {
                for record in records {
                    switch record.event {
                    case .start:
                        current = record.index
                        phaseDeadline = .now + limit(record.index)
                    case .case:
                        guard let index = record.index, outcomes.indices.contains(index) else { continue }
                        outcomes[index] = Self.outcome(of: record, limitMs: tests[index].timeMs?.milliseconds(for: toolchain.language))
                        current = nil
                        // The next test's start record sets its own limit; until then, the time to get there.
                        phaseDeadline = .now + limit(index + 1)
                    case .fatal:
                        fatal = record
                    case .done:
                        done = true
                    }
                }
            }

            var outputFiles = [workspace.file(stdoutName), workspace.file(stderrName)]
            if let capture = adapter.captureFile { outputFiles.append(workspace.file(capture)) }
            let watch = Watch(deadline: totalDeadline, memoryLimit: memoryLimit, outputFiles: outputFiles,
                              outputLimit: configuration.outputLimitTotalBytes)
            let termination = await supervise(child, watch) {
                consume(log.poll())
                return phaseDeadline
            }
            consume(log.poll())

            if let fatal {
                let message = fatal.message ?? "the test harness failed"
                switch fatal.kind {
                case "compile":
                    return .compileError(message)
                case "load":
                    // The code raised while loading (top-level code, static initialisers).
                    let failed = CaseOutcome.failed(kind: .exception, error: message, partial: nil, stdout: "")
                    return .outcomes(outcomes.map { $0 ?? failed }, loadError: message)
                default:
                    return .internalError(message)
                }
            }
            if termination == .killed(.cancelled) { return .cancelled }
            if done || !outcomes.contains(nil) { break }

            // The harness died, or was killed, before finishing. Blame the test it was in.
            let capture = adapter.captureFile.flatMap { workspace.read($0, limit: configuration.outputLimitPerTest) } ?? ""
            // Generous: Node prints ~7 KB of native stack after its "heap out of memory" line.
            let stderr = workspace.tail(stderrName, limit: 64 << 10)
            if case .finished(.exited(let code)) = termination, (125...127).contains(code), outcomes.allSatisfy({ $0 == nil }) {
                // The shell couldn't apply a limit or start the program.
                return .internalError("couldn't start \(command.executable): " + stderr.trimmingCharacters(in: .whitespacesAndNewlines))
            }
            let failure = describe(termination, adapter: adapter, captured: capture, stderr: stderr,
                                   sanitizerLog: adapter.crashLog(in: workspace), totalTimeUp: .now >= totalDeadline,
                                   testLimit: ownLimit(current), totalLimit: totalTimeout)
            guard let crashed = current ?? (outcomes.allSatisfy({ $0 == nil }) ? nil : outcomes.firstIndex(where: { $0 == nil })) else {
                // Died before the first test started: every test fails the same way.
                let failed = CaseOutcome.failed(kind: failure.kind, error: failure.message, partial: nil, stdout: capture)
                return .outcomes(outcomes.map { _ in failed }, loadError: failure.message)
            }
            outcomes[crashed] = .failed(kind: failure.kind, error: failure.message, partial: nil, stdout: capture)
            next = crashed + 1
            if next >= testCount { break }
            switch failure.kind {
            case .timeout, .memory, .output:
                // Usually systematic (an infinite loop hits every test); don't make the
                // candidate wait for each one.
                stopRemaining(from: next, because: "Not run: stopped after test \(crashed + 1) (\(failure.kind.rawValue))")
            default:
                if ContinuousClock.now >= totalDeadline {
                    stopRemaining(from: next, because: "Not run: the run's total time limit was reached")
                } else {
                    continue
                }
            }
            break
        }
        return .outcomes(outcomes.map { $0 ?? .failed(kind: .internal, error: "The test harness reported no result for this test", partial: nil, stdout: "") }, loadError: nil)
    }

    private func describe(_ termination: Termination, adapter: any LanguageAdapter, captured: String, stderr: String,
                          sanitizerLog: String, totalTimeUp: Bool, testLimit: Duration, totalLimit: Duration)
        -> (kind: CaseOutcome.Kind, message: String)
    {
        switch termination {
        case .killed(.timeout):
            if totalTimeUp { return (.timeout, "Timed out: all the tests together took longer than \(Self.format(totalLimit))") }
            return (.timeout, "Timed out: took longer than \(Self.format(testLimit))")
        case .killed(.memory(let bytes)):
            return (.memory, "Memory limit exceeded: used \(bytes >> 20) MB (limit \(configuration.memoryLimitMB) MB)")
        case .killed(.output):
            return (.output, "Output limit exceeded: printed more than \(configuration.outputLimitTotalBytes >> 20) MB")
        case .killed(.cancelled):
            return (.internal, "cancelled")
        case .finished(let exit):
            let explained = CrashDiagnostics.explain(exit, language: toolchain.language, captured: captured, stderr: stderr,
                                                     sanitizerLog: sanitizerLog, sourceFile: adapter.sourceFile,
                                                     projectFiles: Set(adapter.project.files.keys))
            switch explained.kind {
            case .crash: return (.crash, explained.message)
            case .timeout: return (.timeout, explained.message)
            case .memory: return (.memory, explained.message)
            }
        }
    }

    /// "2 s", "1.5 s" or "750 ms": what a candidate reads, not Swift's "2.0 seconds".
    static func format(_ duration: Duration) -> String {
        let ms = Double(duration.components.seconds) * 1000 + Double(duration.components.attoseconds) / 1e15
        if ms < 1000 { return "\(Int(ms.rounded())) ms" }
        let seconds = ms / 1000
        return seconds == seconds.rounded() ? "\(Int(seconds)) s" : String(format: "%.1f s", seconds)
    }

    /// - Parameter limitMs: the test's own limit in this language; a call that returned but took longer failed it.
    static func outcome(of record: HarnessRecord, limitMs: Int? = nil) -> CaseOutcome {
        let stdout = (record.stdout ?? "") + (record.truncated == true ? "\n[output truncated]" : "")
        if record.ok == true {
            let ms = record.ms ?? 0
            if let limitMs, ms > Double(limitMs) {
                return .failed(kind: .timeout, error: "Timed out: took \(Int(ms.rounded())) ms, over its limit of \(Self.format(.milliseconds(limitMs)))",
                               partial: nil, stdout: stdout)
            }
            return .returned(actual: record.actual ?? .null, ms: ms, stdout: stdout)
        }
        let kind: CaseOutcome.Kind = switch record.kind {
        case "memory": .memory
        case "internal": .internal
        default: .exception
        }
        var error = record.error ?? "failed"
        // Same wording whether the watchdog or the language runtime noticed.
        if kind == .memory, !error.hasPrefix("Memory limit exceeded") { error = "Memory limit exceeded: " + error }
        return .failed(kind: kind, error: error, partial: record.actual, stdout: stdout)
    }

    // MARK: - Judging

    private func judge(_ outcomes: [CaseOutcome], tests: [TestCase], compare: CompareMode, workspace: Workspace) async
        -> (cases: [CaseResult], checkerProblem: String?)
    {
        var verdicts = [Bool?](repeating: nil, count: tests.count)
        var checkerErrors = [String?](repeating: nil, count: tests.count)
        var checkerProblem: String?

        if case .custom(let source) = compare {
            let returned = outcomes.indices.compactMap { i -> (Int, CustomChecker.Case)? in
                guard case .returned(let actual, _, _) = outcomes[i] else { return nil }
                return (i, CustomChecker.Case(args: tests[i].args, expected: tests[i].expected, actual: actual))
            }
            let checker = CustomChecker(python: checkerPython, launcher: launcher)
            switch await checker.check(source: source, cases: returned.map(\.1), in: workspace) {
            case .success(let results):
                for ((index, _), verdict) in zip(returned, results) {
                    switch verdict {
                    case .decided(let passed): verdicts[index] = passed
                    case .undecided(let why): verdicts[index] = false; checkerErrors[index] = why
                    }
                }
            case .failure(let failure):
                checkerProblem = failure.description
            }
        } else {
            for (i, outcome) in outcomes.enumerated() {
                if case .returned(let actual, _, _) = outcome {
                    verdicts[i] = Comparator.matches(expected: tests[i].expected, actual: actual, mode: compare)
                }
            }
        }

        let cases = zip(tests, outcomes).enumerated().map { i, pair -> CaseResult in
            let (test, outcome) = pair
            switch outcome {
            case .returned(let actual, let ms, let stdout):
                let passed = verdicts[i] ?? false
                return CaseResult(testID: test.id, passed: passed, visible: test.visible, args: test.args,
                                  expected: test.expected, actual: actual, stdout: stdout, error: checkerErrors[i], timeMs: ms,
                                  outcome: passed ? .passed : .wrong)
            case .failed(let kind, let error, let partial, let stdout):
                return CaseResult(testID: test.id, passed: false, visible: test.visible, args: test.args,
                                  expected: test.expected, actual: partial, stdout: stdout, error: error, outcome: Self.outcome(of: kind))
            }
        }
        return (cases, checkerProblem)
    }

    /// A failed test's outcome. A harness that reported nothing for a test gave no verdict on it.
    static func outcome(of kind: CaseOutcome.Kind) -> CaseResult.Outcome {
        switch kind {
        case .exception, .crash: .error
        case .timeout: .timeout
        case .memory: .memoryLimit
        case .output: .outputLimit
        case .notRun, .internal: .notRun
        }
    }

    /// The worst thing that happened decides the status: a harness problem, then a time
    /// or memory limit, then an exception or crash, then a wrong answer.
    static func status(of outcomes: [CaseOutcome], cases: [CaseResult], checkerProblem: String?) -> RunResult.Status {
        let kinds = outcomes.compactMap { outcome -> CaseOutcome.Kind? in
            if case .failed(let kind, _, _, _) = outcome { return kind }
            return nil
        }
        if checkerProblem != nil || kinds.contains(.internal) { return .internalError }
        if kinds.contains(.timeout) { return .timeout }
        if kinds.contains(.memory) { return .memoryLimit }
        if kinds.contains(where: { $0 == .exception || $0 == .crash || $0 == .output }) { return .runtimeError }
        return cases.allSatisfy(\.passed) ? .passed : .failed
    }
}
