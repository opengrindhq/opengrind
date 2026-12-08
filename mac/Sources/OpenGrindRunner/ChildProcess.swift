import Darwin
import Foundation
import Synchronization

/// A process started with `posix_spawn` as the leader of a new process group.
///
/// Foundation's `Process` is not used because it cannot start the child in its own
/// process group (needed to kill everything the candidate's code started), cannot close
/// the descriptors the app has open (`POSIX_SPAWN_CLOEXEC_DEFAULT`; the app holds network
/// sockets to the Claude API), and resets nothing about signal dispositions.
final class ChildProcess: Sendable {
    struct Launch: Sendable {
        /// Absolute path; `posix_spawn` does not search `PATH`.
        var executable: String
        var arguments: [String]
        var environment: [String: String]
        var directory: String
        var stdoutPath: String
        /// Nil sends stderr to the stdout file.
        var stderrPath: String?
    }

    enum Exit: Sendable, Equatable {
        case exited(Int32)
        case signaled(Int32)
        /// Something else reaped the process (another `waitpid(-1)` in the app).
        case unknown
    }

    enum SpawnError: Error, CustomStringConvertible {
        case failed(errno: Int32, executable: String)
        var description: String {
            switch self {
            case .failed(let code, let executable): "could not start \(executable): \(String(cString: strerror(code)))"
            }
        }
    }

    let pid: pid_t
    private let state = Mutex<Exit?>(nil)

    private init(pid: pid_t) { self.pid = pid }

    static func spawn(_ launch: Launch) throws -> ChildProcess {
        var actions: posix_spawn_file_actions_t? = nil
        posix_spawn_file_actions_init(&actions)
        defer { posix_spawn_file_actions_destroy(&actions) }
        posix_spawn_file_actions_addopen(&actions, 0, "/dev/null", O_RDONLY, 0)
        posix_spawn_file_actions_addopen(&actions, 1, launch.stdoutPath, O_WRONLY | O_CREAT | O_TRUNC, 0o644)
        if let stderrPath = launch.stderrPath {
            posix_spawn_file_actions_addopen(&actions, 2, stderrPath, O_WRONLY | O_CREAT | O_TRUNC, 0o644)
        } else {
            posix_spawn_file_actions_adddup2(&actions, 1, 2)
        }
        if #available(macOS 26.0, *) {
            posix_spawn_file_actions_addchdir(&actions, launch.directory)
        } else {
            posix_spawn_file_actions_addchdir_np(&actions, launch.directory)
        }

        var attributes: posix_spawnattr_t? = nil
        posix_spawnattr_init(&attributes)
        defer { posix_spawnattr_destroy(&attributes) }
        let flags = POSIX_SPAWN_SETPGROUP | POSIX_SPAWN_CLOEXEC_DEFAULT | POSIX_SPAWN_SETSIGDEF | POSIX_SPAWN_SETSIGMASK
        posix_spawnattr_setflags(&attributes, Int16(flags))
        posix_spawnattr_setpgroup(&attributes, 0)
        // Ignored signals survive exec; the app may ignore SIGPIPE, which would change how
        // the candidate's code behaves.
        var defaults = sigset_t()
        sigfillset(&defaults)
        sigdelset(&defaults, SIGKILL)
        sigdelset(&defaults, SIGSTOP)
        posix_spawnattr_setsigdefault(&attributes, &defaults)
        var mask = sigset_t()
        sigemptyset(&mask)
        posix_spawnattr_setsigmask(&attributes, &mask)

        let argv = [launch.executable] + launch.arguments
        let envp = launch.environment.map { "\($0.key)=\($0.value)" }
        var pid = pid_t()
        let code = withCStrings(argv) { cArgv in
            withCStrings(envp) { cEnvp in
                posix_spawn(&pid, launch.executable, &actions, &attributes, cArgv, cEnvp)
            }
        }
        guard code == 0 else { throw SpawnError.failed(errno: code, executable: launch.executable) }
        return ChildProcess(pid: pid)
    }

    /// Reaps the process if it has exited, without blocking. Returns nil while it runs.
    func pollExit() -> Exit? {
        state.withLock { state in
            if let state { return state }
            var info = siginfo_t()
            // WNOWAIT keeps the zombie, so the process group id cannot be reused while the
            // rest of the group is killed below.
            if waitid(P_PID, id_t(pid), &info, WEXITED | WNOHANG | WNOWAIT) != 0 {
                if errno == ECHILD { state = .unknown }
                return state
            }
            guard info.si_pid == pid else { return nil }
            killpg(pid, SIGKILL)
            var status: Int32 = 0
            waitpid(pid, &status, 0)
            let exit: Exit = (status & 0x7f) == 0 ? .exited((status >> 8) & 0xff) : .signaled(status & 0x7f)
            state = exit
            return exit
        }
    }

    /// SIGKILL to the whole process group. A no-op once the process has been reaped.
    func killGroup() {
        state.withLock { state in
            if state == nil { killpg(pid, SIGKILL) }
        }
    }

    /// Physical footprint of every process in the group, in bytes. This is the number
    /// Activity Monitor shows as "Memory": resident plus compressed, minus shared pages.
    func groupFootprint() -> UInt64 {
        var pids = [pid_t](repeating: 0, count: 64)
        let count = pids.withUnsafeMutableBytes { proc_listpgrppids(pid, $0.baseAddress, Int32($0.count)) }
        let members = count > 0 ? Array(pids.prefix(Int(count))) : [pid]
        return members.reduce(0) { total, member in
            var usage = rusage_info_v4()
            let ok = withUnsafeMutablePointer(to: &usage) { pointer in
                pointer.withMemoryRebound(to: rusage_info_t?.self, capacity: 1) {
                    proc_pid_rusage(member, RUSAGE_INFO_V4, $0)
                }
            }
            return ok == 0 ? total + usage.ri_phys_footprint : total
        }
    }
}

private func withCStrings<R>(_ strings: [String], _ body: (UnsafePointer<UnsafeMutablePointer<CChar>?>) -> R) -> R {
    var pointers: [UnsafeMutablePointer<CChar>?] = strings.map { strdup($0) }
    pointers.append(nil)
    defer { pointers.forEach { free($0) } }
    return pointers.withUnsafeBufferPointer { body($0.baseAddress!) }
}

/// Why the supervisor stopped a process.
enum KillReason: Sendable, Equatable {
    case timeout
    case memory(bytes: UInt64)
    case output
    case cancelled
}

enum Termination: Sendable, Equatable {
    case finished(ChildProcess.Exit)
    case killed(KillReason)
}

/// Limits enforced while a child runs.
struct Watch {
    var deadline: ContinuousClock.Instant
    var memoryLimit: UInt64?
    /// Files the child writes; the child is killed when any grows past `outputLimit` bytes.
    var outputFiles: [String] = []
    var outputLimit: Int64 = .max
    var pollInterval: Duration = .milliseconds(5)
}

/// Polls a child until it exits, killing its process group when it overruns the watch.
/// `progress` runs on every poll (the runner reads harness records there) and may return
/// an earlier deadline, which is how per-test timeouts work without per-language timers.
func supervise(
    _ child: ChildProcess, _ watch: Watch,
    progress: () -> ContinuousClock.Instant? = { nil }
) async -> Termination {
    var reason: KillReason?
    while true {
        if let exit = child.pollExit() {
            return reason.map(Termination.killed) ?? .finished(exit)
        }
        if reason == nil {
            let deadline = min(watch.deadline, progress() ?? watch.deadline)
            reason = violation(of: watch, by: child, deadline: deadline)
            if reason != nil { child.killGroup() }
        }
        if Task.isCancelled {
            // Task.sleep returns at once when cancelled; the kill above lands within a millisecond.
            usleep(1_000)
        } else {
            try? await Task.sleep(for: watch.pollInterval)
        }
    }
}

private func violation(of watch: Watch, by child: ChildProcess, deadline: ContinuousClock.Instant) -> KillReason? {
    if Task.isCancelled { return .cancelled }
    if ContinuousClock.now >= deadline { return .timeout }
    if let limit = watch.memoryLimit {
        let used = child.groupFootprint()
        if used > limit { return .memory(bytes: used) }
    }
    if watch.outputFiles.contains(where: { fileSize($0) > watch.outputLimit }) { return .output }
    return nil
}

func fileSize(_ path: String) -> Int64 {
    var info = stat()
    return stat(path, &info) == 0 ? Int64(info.st_size) : 0
}
