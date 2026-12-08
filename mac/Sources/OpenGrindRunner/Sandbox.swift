import Foundation

/// The macOS sandbox profile the candidate's code runs under (via `sandbox-exec`).
///
/// `sandbox-exec` is deprecated but still present and working on macOS 27; measured
/// behaviour is in docs/mac/modules/runner.md. The profile starts from `allow default` and
/// takes away only what matters: the network, writes outside the run directory, and (for
/// the test run, not the compiler) creating processes, which also rules out fork bombs.
enum Sandbox {
    static let executable = "/usr/bin/sandbox-exec"

    static func profile(writableDirectory: String, allowProcessCreation: Bool) -> String {
        var rules = [
            "(version 1)",
            "(allow default)",
            "(deny network*)",
            "(deny file-write*)",
            "(allow file-write* (subpath \(quoted(writableDirectory))) (literal \"/dev/null\") (literal \"/dev/dtracehelper\"))",
        ]
        if !allowProcessCreation { rules.append("(deny process-fork)") }
        return rules.joined(separator: "\n")
    }

    /// True if `sandbox-exec` exists and can apply a profile here. It cannot inside an
    /// App Sandbox container, for example. Nil when the probe didn't answer in time (a busy Mac): not known either way.
    static func isAvailable() async -> Bool? {
        guard FileManager.default.isExecutableFile(atPath: executable) else { return false }
        let (probe, timedOut) = await ProbeWatch.watching {
            await ToolProbe.run(executable, ["-p", "(version 1)\n(allow default)\n(deny network*)", "/usr/bin/true"])
        }
        if timedOut { return nil }
        return probe?.exit == .exited(0)
    }

    private static func quoted(_ path: String) -> String {
        "\"" + path.replacingOccurrences(of: "\\", with: "\\\\").replacingOccurrences(of: "\"", with: "\\\"") + "\""
    }
}
