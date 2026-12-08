import Foundation
import OpenGrindCore
import Synchronization

/// The learner's JavaScript code, recorded for the board: `Harness/recorders/javascript/recorder.js`, with the
/// Node the runner found and its own inspector, so nothing more is installed.
///
/// Each request runs in a process of its own, prepared as a test run is (the learner's `solution.js`, the harness and its
/// spec with the one test), and the processes of a call run side by side. Inside, the harness runs on the main thread and a
/// worker thread debugs it through `node:inspector`; no process is made, so the sandbox's rule against process creation stays.
/// The recorder writes recorder.py's answer, read here as `Answer`.
extension TraceRecorder {
    /// Whether this Mac can record JavaScript: a Node the runner uses, built with its inspector.
    func canRecordJavaScript() async -> Bool {
        guard let node = await node() else { return false }
        return await Self.inspectorWorks(node.executable)
    }

    /// Records every JavaScript request of a call, in order.
    func recordJavaScript(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome] {
        guard !requests.isEmpty else { return [] }
        func all(_ outcome: RunRecordOutcome) -> [RunRecordOutcome] { Array(repeating: outcome, count: requests.count) }
        guard let toolchain = await node() else { return all(.refused(code: "error", why: "no Node on this Mac")) }
        guard let script = Bundle.module.url(forResource: "recorder.js", withExtension: nil, subdirectory: "Harness/recorders/javascript") else {
            return all(.refused(code: "error", why: "the recorder is missing from the app"))
        }
        guard let sandboxed = await runner.launcherIfChecked()?.sandboxed else { return all(.refused(code: "error", why: Self.sandboxUnchecked)) }
        return await withTaskGroup(of: (Int, RunRecordOutcome).self) { group in
            for (index, request) in requests.enumerated() {
                group.addTask {
                    (index, await recordJavaScript(request, dossier: dossier, node: toolchain, script: script, sandboxed: sandboxed))
                }
            }
            var outcomes = [RunRecordOutcome?](repeating: nil, count: requests.count)
            for await (index, outcome) in group { outcomes[index] = outcome }
            return outcomes.map { $0 ?? .refused(code: "ranOut", why: "the recorder gave no answer") }
        }
    }

    private func recordJavaScript(
        _ request: RunRecordRequest, dossier: ProblemDossier, node: Toolchain, script: URL, sandboxed: Bool
    ) async -> RunRecordOutcome {
        let configuration = runner.configuration
        let workspace: Workspace
        do { workspace = try Workspace.create(in: configuration.workDirectory) } catch {
            return .refused(code: "error", why: "\(error)")
        }
        defer { workspace.remove() }

        // The workspace of a test run: the learner's file, the harness, and its spec with the one test.
        let entry = BuildProject.entryFile(for: .javascript, signature: dossier.signature)
        let adapter = JavaScriptAdapter(toolchain: node, project: BuildProject(language: .javascript, files: [entry: request.code], entry: entry))
        do {
            try adapter.prepare(signature: dossier.signature, in: workspace)
            let test = TestCase(id: request.test, args: request.args, expected: .null)
            let spec = HarnessSpec(signature: dossier.signature, language: .javascript, sourceFile: adapter.sourceFile, tests: [test],
                                   outputLimit: configuration.outputLimitPerTest)
            try workspace.write("spec.json", String(decoding: JSONEncoder().encode(spec), as: UTF8.self))
            let record = Spec(request: request, signature: dossier.signature, seconds: limits.seconds, memoryMB: configuration.memoryLimitMB)
            try workspace.write("record.json", String(decoding: JSONEncoder().encode(record), as: UTF8.self))
        } catch {
            return .refused(code: "error", why: "\(error)")
        }

        // The harness's own command line (Node's stack and heap), with the recorder in the harness's place.
        let launcher = Launcher(sandboxed: sandboxed, stackKB: Launcher.availableStackKB())
        var command = adapter.runCommand(in: workspace, limits: RuntimeLimits(memoryLimitMB: configuration.memoryLimitMB, stackKB: launcher.stackKB))
        command.arguments.removeLast()
        command.arguments += [script.path, workspace.file("record.json"), workspace.file("out.json")]
        let child: ChildProcess
        do {
            child = try launcher.launch(
                command, in: workspace, allowProcessCreation: false,
                cpuSeconds: Int(limits.wall.components.seconds) + 3, stdout: "stdout.log", stderr: "stderr.log")
        } catch {
            return .refused(code: "error", why: "\(error)")
        }
        let watch = Watch(
            deadline: .now + limits.wall, memoryLimit: UInt64(configuration.memoryLimitMB + adapter.runtimeOverheadMB) << 20,
            outputFiles: [workspace.file("stdout.log"), workspace.file("stderr.log"), workspace.file("out.json")],
            outputLimit: configuration.outputLimitTotalBytes)
        let termination = await supervise(child, watch)

        guard case .finished(.exited(let status)) = termination else {
            return .refused(code: "ranOut", why: "the recorder was stopped: \(termination)")
        }
        guard status == 0 else {
            let code = (125...127).contains(status) ? "error" : "ranOut"
            let said = workspace.tail("stderr.log", limit: 400).trimmingCharacters(in: .whitespacesAndNewlines)
            return .refused(code: code, why: "the recorder ended with status \(status): \(said)")
        }
        guard let text = workspace.read("out.json", limit: 64 << 20),
              let answer = try? JSONDecoder().decode(Answer.self, from: Data(text.utf8))
        else { return .refused(code: "error", why: "the recorder's answer could not be read") }
        return answer.outcome
    }

    private func node() async -> Toolchain? {
        await runner.toolchains().first { $0.language == .javascript }
    }

    /// Whether a Node has its inspector (a Node can be built without one), asked once for each Node.
    private static func inspectorWorks(_ executable: String) async -> Bool {
        if let known = inspectorChecked.withLock({ $0[executable] }) { return known }
        let probe = await ToolProbe.run(executable, [
            "-e", "const i = require('node:inspector'); process.exit(typeof i.Session.prototype.connectToMainThread === 'function' ? 0 : 3)",
        ])
        let works = probe?.exit == .exited(0)
        inspectorChecked.withLock { $0[executable] = works }
        return works
    }

    private static let inspectorChecked = Mutex<[String: Bool]>([:])
}
