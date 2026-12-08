import Foundation
import OpenGrindCore

/// The app's `RunRecorder`: runs the harness folder's recorder.py, the one file the catalog build also
/// loads, with the Python 3 the runner found, under the runner's sandbox, hash seed and memory limit.
///
/// One process answers every request of a call, so a try's two runs (the learner's code and the question's own solution) cost
/// one start. A call is short by design: the recorder's own limits are tighter than the build's, and a wall backstop kills a
/// process that outlasts them. A killed or crashed process gives `ranOut` for each request, the recorder's own refusals give
/// the codes it writes, and nothing here throws.
public struct TraceRecorder: RunRecorder {
    /// What one record may use. The recorder ends a run by `seconds` itself; the wall is only the backstop for a process that
    /// can't (a long call into the standard library). Measured records take 44 to 94 ms, so these are far above need.
    public struct Limits: Sendable, Hashable {
        /// The recorder's own limit for one request, in seconds.
        public var seconds: Double
        /// The backstop for the whole call: this much, plus `extra` for each request after the first.
        public var wall: Duration
        public var extra: Duration
        public init(seconds: Double = 0.8, wall: Duration = .seconds(2), extra: Duration = .milliseconds(500)) {
            self.seconds = seconds; self.wall = wall; self.extra = extra
        }
    }

    let runner: LocalCodeRunner
    let limits: Limits

    /// - Parameter runner: the code runner of the app. Its toolchains, sandbox, memory limit and work directory are used.
    public init(runner: LocalCodeRunner, limits: Limits = Limits()) {
        self.runner = runner
        self.limits = limits
    }

    /// The recorder runs on the Python 3 the runner found, from 3.9 up (the developer tools' Python is 3.9; older ones are not
    /// tried).
    public func canRecord() async -> Bool {
        await python() != nil
    }

    public func canRecord(_ language: CodeLanguage) async -> Bool {
        switch language {
        case .python: await canRecord()
        case .cpp: await canRecordCpp()
        case .java: await canRecordJava()
        case .javascript: await canRecordJavaScript()
        case .sql: false
        }
    }

    /// The requests of each language go to that language's recorder, one process each, and the answers come back in the
    /// requests' order. A try's call can hold two languages: the learner's code and the question's own Python solution.
    public func record(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome] {
        var outcomes = [RunRecordOutcome?](repeating: nil, count: requests.count)
        var languages: [CodeLanguage] = []
        for request in requests where !languages.contains(request.language) { languages.append(request.language) }
        for language in languages {
            let indices = requests.indices.filter { requests[$0].language == language }
            let group = indices.map { requests[$0] }
            let answers: [RunRecordOutcome]
            switch language {
            case .python: answers = await recordPython(group, dossier: dossier)
            case .cpp: answers = await recordCpp(group, dossier: dossier)
            case .java: answers = await recordJava(group, dossier: dossier)
            case .javascript: answers = await recordJavaScript(group, dossier: dossier)
            case .sql: answers = group.map { _ in .refused(code: "unsupported", why: "SQL has no steps to record") }
            }
            for (index, answer) in zip(indices, answers) { outcomes[index] = answer }
        }
        return outcomes.map { $0 ?? .refused(code: "ranOut", why: "the recorder gave no answer") }
    }

    /// recorder.py, with the Python 3 the runner found.
    func recordPython(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome] {
        guard !requests.isEmpty else { return [] }
        func all(_ outcome: RunRecordOutcome) -> [RunRecordOutcome] { Array(repeating: outcome, count: requests.count) }
        guard let toolchain = await python() else { return all(.refused(code: "error", why: "no Python 3 on this Mac")) }
        guard let script = Bundle.module.url(forResource: "recorder.py", withExtension: nil, subdirectory: "Harness") else {
            return all(.refused(code: "error", why: "the recorder is missing from the app"))
        }
        let configuration = runner.configuration
        let workspace: Workspace
        do { workspace = try Workspace.create(in: configuration.workDirectory) } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }
        defer { workspace.remove() }

        do {
            let spec = requests.map { Spec(request: $0, signature: dossier.signature, seconds: limits.seconds, memoryMB: configuration.memoryLimitMB) }
            try workspace.write("spec.json", String(decoding: JSONEncoder().encode(spec), as: UTF8.self))
        } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }

        guard let launcher = await runner.launcherIfChecked() else { return all(.refused(code: "error", why: Self.sandboxUnchecked)) }
        let command = Command(
            executable: toolchain.executable,
            arguments: ["-B", script.path, workspace.file("spec.json"), workspace.file("out.json")],
            environment: ["PYTHONDONTWRITEBYTECODE": "1", "PYTHONIOENCODING": "utf-8", "PYTHONHASHSEED": "0"])
        let wall = limits.wall + limits.extra * (requests.count - 1)
        let child: ChildProcess
        do {
            child = try launcher.launch(
                command, in: workspace, allowProcessCreation: false,
                cpuSeconds: Int(wall.components.seconds) + 3, stdout: "stdout.log", stderr: "stderr.log")
        } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }
        let watch = Watch(
            deadline: .now + wall, memoryLimit: UInt64(configuration.memoryLimitMB + 64) << 20,
            outputFiles: [workspace.file("stdout.log"), workspace.file("stderr.log"), workspace.file("out.json")],
            outputLimit: configuration.outputLimitTotalBytes)
        let termination = await supervise(child, watch)

        guard case .finished(.exited(let status)) = termination else {
            return all(.refused(code: "ranOut", why: "the recorder was stopped: \(termination)"))
        }
        guard status == 0 else {
            // 125 to 127: the shell could not apply a limit or start Python. Anything else: the recorder, or Python, died.
            let code = (125...127).contains(status) ? "error" : "ranOut"
            let said = workspace.tail("stderr.log", limit: 400).trimmingCharacters(in: .whitespacesAndNewlines)
            return all(.refused(code: code, why: "the recorder ended with status \(status): \(said)"))
        }
        guard let text = workspace.read("out.json", limit: 64 << 20),
              let answers = try? JSONDecoder().decode([Answer].self, from: Data(text.utf8)), answers.count == requests.count
        else { return all(.refused(code: "error", why: "the recorder's answer could not be read")) }
        return answers.map(\.outcome)
    }

    /// The runner's own judgement of a test: the question's compare mode, float tolerance and custom checker.
    public func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], dossier: ProblemDossier) async -> Bool {
        await runner.accepts(actual, expected: expected, args: args, compare: dossier.compare)
    }

    // MARK: - What it needs

    private func python() async -> Toolchain? {
        await runner.toolchains().first { $0.language == .python && Self.atLeast39($0.version) }
    }

    /// Why nothing was recorded while the sandbox check hasn't answered (a busy Mac): the code never runs unsandboxed instead.
    static let sandboxUnchecked = "this Mac didn't answer the sandbox check in time"

    /// "Python 3.14.7" and the like.
    static func atLeast39(_ version: String) -> Bool {
        let numbers = version.split(whereSeparator: { !$0.isNumber && $0 != "." }).first(where: { $0.contains(".") })?
            .split(separator: ".").compactMap { Int($0) } ?? []
        guard numbers.count >= 2 else { return false }
        return numbers[0] > 3 || (numbers[0] == 3 && numbers[1] >= 9)
    }

    // MARK: - The recorder's words

    /// One record of recorder.py's spec. The recorder's limits for a live record are its own defaults, but for the seconds
    /// and the memory, which come from the app.
    struct Spec: Encodable {
        var source: String
        var signature: Signature
        var args: [JSONValue]
        var solution: String
        var test: String
        var stops: Bool
        var limits: RecorderLimits

        struct RecorderLimits: Encodable {
            var seconds: Double
            var memoryMB: Int
            enum CodingKeys: String, CodingKey { case seconds, memoryMB = "memory_mb" }
        }

        init(request: RunRecordRequest, signature: Signature, seconds: Double, memoryMB: Int) {
            source = request.code
            self.signature = signature
            args = request.args
            solution = request.solution
            test = request.test
            stops = request.stops
            limits = RecorderLimits(seconds: seconds, memoryMB: memoryMB)
        }
    }

    /// One answer of recorder.py: a trace, or a refusal.
    struct Answer: Decodable {
        var trace: JSONValue?
        var refused: Refusal?

        struct Refusal: Decodable { var code: String; var why: String? }

        /// The recorder's codes are keys of formats/sheet.json `yours.reasons`; a code that isn't one reads as `error`.
        static let codes: Set<String> = ["too-long", "too-big", "too-deep", "too-slow", "unsupported", "error"]

        var outcome: RunRecordOutcome {
            if let trace {
                // The answer the harness encoded is the trace's result, which a run that stopped at an error doesn't have.
                return .recorded(trace: trace, actual: trace["result"])
            }
            let code = refused?.code ?? "error"
            return .refused(code: Self.codes.contains(code) ? code : "error", why: refused?.why ?? "no answer")
        }
    }
}
