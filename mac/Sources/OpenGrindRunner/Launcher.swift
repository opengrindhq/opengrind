import Darwin
import Foundation

/// Starts commands inside a workspace with the runner's limits and sandbox:
///
///     /bin/sh -c 'ulimit -t CPU; ulimit -s STACK; exec nice -n 10 "$@"' … sandbox-exec -p PROFILE <command>
///
/// `posix_spawn` cannot set resource limits on the child, and Swift cannot `fork`, so a
/// tiny shell sets them and then `exec`s: the pid, and so the process group, stays the
/// same through sh → nice → sandbox-exec → the command.
struct Launcher: Sendable {
    var sandboxed: Bool
    /// Main-thread stack for the child, in KB. macOS honours RLIMIT_STACK for the main
    /// thread at exec, up to the hard limit (64 MB here). Deep recursion is common in
    /// interview solutions and the default 8 MB runs out around 100k frames.
    var stackKB: Int

    /// `nice -n 10` keeps the run, and everything it starts, below the app's own threads, so a
    /// compile can't starve the voice; it execs the command, so the pid stays the same.
    /// Not utility QoS: on a busy Mac it starved runs into false timeouts.
    static let limitScript = #"ulimit -t "$1" || exit 125; [ "$2" = 0 ] || ulimit -s "$2" 2>/dev/null; shift 2; exec /usr/bin/nice -n 10 "$@""#

    /// The largest main-thread stack this process may give its children, capped at 64 MB.
    static func availableStackKB() -> Int {
        var limit = rlimit()
        guard getrlimit(RLIMIT_STACK, &limit) == 0 else { return 0 }
        // RLIM_INFINITY is a huge value, so `min` covers it too.
        return Int(min(UInt64(limit.rlim_max), 64 << 20) / 1024)
    }

    func environment(for command: Command, in workspace: Workspace) -> [String: String] {
        // A clean environment: nothing from the app (API keys, NODE_OPTIONS,
        // JAVA_TOOL_OPTIONS) reaches the candidate's process. HOME and TMPDIR point into
        // the workspace, the one place the sandbox lets it write.
        var environment = [
            "PATH": "/usr/bin:/bin:/usr/sbin:/sbin",
            "HOME": workspace.path,
            "TMPDIR": workspace.path + "/",
            "LANG": "en_US.UTF-8",
            "LC_ALL": "en_US.UTF-8",
        ]
        environment.merge(command.environment) { _, new in new }
        return environment
    }

    func launch(
        _ command: Command, in workspace: Workspace, allowProcessCreation: Bool, cpuSeconds: Int,
        stdout: String, stderr: String?
    ) throws -> ChildProcess {
        var arguments = ["-c", Self.limitScript, "opengrind", String(max(1, cpuSeconds)), String(stackKB)]
        if sandboxed {
            arguments += [Sandbox.executable, "-p", Sandbox.profile(writableDirectory: workspace.path, allowProcessCreation: allowProcessCreation)]
        }
        arguments += [command.executable] + command.arguments
        return try ChildProcess.spawn(ChildProcess.Launch(
            executable: "/bin/sh", arguments: arguments, environment: environment(for: command, in: workspace),
            directory: workspace.path, stdoutPath: workspace.file(stdout), stderrPath: stderr.map(workspace.file)))
    }

    /// Runs a command to completion with combined output in `log`.
    func runToCompletion(
        _ command: Command, in workspace: Workspace, allowProcessCreation: Bool, timeout: Duration, memoryLimitMB: Int,
        log: String
    ) async -> Termination {
        let child: ChildProcess
        do {
            child = try launch(command, in: workspace, allowProcessCreation: allowProcessCreation,
                               cpuSeconds: Int(timeout.components.seconds) * 2 + 5, stdout: log, stderr: nil)
        } catch {
            try? workspace.write(log, "\(error)")
            return .finished(.exited(127))
        }
        let watch = Watch(
            deadline: .now + timeout, memoryLimit: UInt64(memoryLimitMB) << 20,
            outputFiles: [workspace.file(log)], outputLimit: 16 << 20)
        return await supervise(child, watch)
    }
}
