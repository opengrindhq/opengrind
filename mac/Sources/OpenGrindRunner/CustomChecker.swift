import Foundation
import OpenGrindCore

/// Runs a dossier's Python checker (`CompareMode.custom`) over every case in one
/// sandboxed subprocess. The checker is dossier code, not the candidate's, but it runs
/// under the same sandbox and limits because a generated dossier is model output.
struct CustomChecker {
    struct Case: Encodable {
        var args: [JSONValue]
        var expected: JSONValue
        var actual: JSONValue
    }

    enum Verdict {
        case decided(passed: Bool)
        /// The checker raised on this case.
        case undecided(String)
    }

    enum Failure: Error, CustomStringConvertible {
        case noPython
        case failed(String)
        var description: String {
            switch self {
            case .noPython: "this problem's custom answer checker needs Python 3, which isn't installed"
            case .failed(let why): "the custom answer checker didn't run: \(why)"
            }
        }
    }

    private struct RawVerdict: Decodable {
        var passed: Bool?
        var error: String?
    }

    let python: Toolchain?
    let launcher: Launcher

    func check(source: String, cases: [Case], in workspace: Workspace) async -> Result<[Verdict], Failure> {
        guard let python else { return .failure(.noPython) }
        guard !cases.isEmpty else { return .success([]) }
        do {
            try workspace.write("check.py", source)
            try workspace.write("checker.py", HarnessFiles.text("checker.py"))
            try workspace.write("check_cases.json", String(decoding: JSONEncoder().encode(cases), as: UTF8.self))
        } catch {
            return .failure(.failed("\(error)"))
        }
        let command = Command(
            executable: python.executable,
            arguments: ["-B", workspace.file("checker.py"), workspace.file("check.py"), workspace.file("check_cases.json"),
                        workspace.file("check_verdicts.json")],
            environment: ["PYTHONDONTWRITEBYTECODE": "1", "PYTHONIOENCODING": "utf-8"])
        let outcome = await launcher.runToCompletion(
            command, in: workspace, allowProcessCreation: false, timeout: .seconds(20), memoryLimitMB: 1024, log: "check.log")
        guard outcome == .finished(.exited(0)) else {
            let log = workspace.tail("check.log", limit: 600).trimmingCharacters(in: .whitespacesAndNewlines)
            return .failure(.failed(log.isEmpty ? "\(outcome)" : log))
        }
        guard let data = FileManager.default.contents(atPath: workspace.file("check_verdicts.json")),
              let verdicts = try? JSONDecoder().decode([RawVerdict].self, from: data), verdicts.count == cases.count
        else { return .failure(.failed("it produced no verdicts")) }
        return .success(verdicts.map { raw in
            raw.passed.map { .decided(passed: $0) } ?? .undecided(raw.error ?? "no verdict")
        })
    }
}
