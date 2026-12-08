import Foundation
import OpenGrindCore
import Synchronization

/// An installed toolchain the runner uses for one language.
public struct Toolchain: Sendable, Hashable, Codable {
    public var language: CodeLanguage
    /// For display, e.g. "Python 3.14.7", "Apple clang 21.0.0", "Java 26.0.2.1", "Node 26.7.0".
    public var version: String
    /// The program that runs the harness (python3, node, java); for C++ the compiler (clang++).
    public var executable: String
    /// The compiler when it is separate from `executable` (javac).
    public var compiler: String?
    /// The macOS SDK passed to clang as `-isysroot`.
    public var sysroot: String?

    public init(language: CodeLanguage, version: String, executable: String, compiler: String? = nil, sysroot: String? = nil) {
        self.language = language; self.version = version; self.executable = executable
        self.compiler = compiler; self.sysroot = sysroot
    }
}

/// Finds toolchains without relying on `PATH`: an app started from the Dock gets
/// `/usr/bin:/bin:/usr/sbin:/sbin`, which has neither Homebrew's tools nor a real Java.
enum ToolchainLocator {
    /// What was found, and the languages whose look ended in a probe that didn't answer in time (a busy Mac): those are not known
    /// to be missing, and are looked for again.
    static func detectAll(environment: [String: String] = ProcessInfo.processInfo.environment) async -> ToolchainDetection {
        let developerTools = await ProbeWatch.watchingTools { await developerToolsInstalled() }
        async let python = ProbeWatch.watchingTools { await python(environment: environment, developerTools: developerTools.value) }
        async let cpp = ProbeWatch.watchingTools { developerTools.value ? await cpp() : nil }
        async let java = ProbeWatch.watchingTools { await java(environment: environment) }
        async let node = ProbeWatch.watchingTools { await node(environment: environment) }
        let (p, c, j, n) = await (python, cpp, java, node)
        let looks = [
            Look(language: .python, found: p.value, timedOut: p.tools.union(developerTools.tools)),
            Look(language: .cpp, found: c.value, timedOut: c.tools.union(developerTools.tools)),
            Look(language: .java, found: j.value, timedOut: j.tools),
            Look(language: .javascript, found: n.value, timedOut: n.tools),
        ]
        let before = hungBefore.withLock { hung in
            defer { hung = looks.reduce(into: Set<String>()) { $0.formUnion($1.timedOut) } }
            return hung
        }
        return judge(looks, hungBefore: before)
    }

    struct Look {
        var language: CodeLanguage
        var found: Toolchain?
        /// The programs whose probe didn't answer in time.
        var timedOut: Set<String>
    }

    /// The programs that didn't answer in the look before this one.
    private static let hungBefore = Mutex<Set<String>>([])

    /// Which languages are unchecked. One that nothing answered for is. One a later candidate answered for is too when an earlier
    /// candidate didn't answer: the one found may be an older one (the system's Python past a Homebrew one that timed out), so the
    /// look is made again. But a candidate that didn't answer in the look before either is taken as hung for good (a broken shim):
    /// the later candidate's answer is kept, and every Run doesn't pay for the look again.
    static func judge(_ looks: [Look], hungBefore before: Set<String>) -> ToolchainDetection {
        let unchecked = looks.filter { look in
            guard !look.timedOut.isEmpty else { return false }
            guard look.found != nil else { return true }
            return !look.timedOut.isSubset(of: before)
        }.map(\.language)
        return ToolchainDetection(toolchains: looks.compactMap(\.found), unchecked: Set(unchecked))
    }

    // MARK: Python

    static func python(environment: [String: String], developerTools: Bool) async -> Toolchain? {
        let script = "import sys; print(sys.version.split()[0]); sys.exit(0 if sys.version_info >= (3, 8) else 1)"
        for candidate in candidates(named: "python3", environment: environment, includeSystem: developerTools) {
            guard let probe = await ToolProbe.run(candidate, ["-c", script]), probe.exit == .exited(0) else { continue }
            return Toolchain(language: .python, version: "Python " + probe.firstLine, executable: candidate)
        }
        return nil
    }

    // MARK: C++

    static func cpp() async -> Toolchain? {
        guard let clang = await ToolProbe.run("/usr/bin/xcrun", ["--find", "clang++"]), clang.exit == .exited(0),
              FileManager.default.isExecutableFile(atPath: clang.firstLine),
              let version = await ToolProbe.run(clang.firstLine, ["--version"]), version.exit == .exited(0)
        else { return nil }
        let sdk = await ToolProbe.run("/usr/bin/xcrun", ["--show-sdk-path"])
        let name = version.firstLine.components(separatedBy: " (").first ?? version.firstLine
        return Toolchain(
            language: .cpp, version: name.replacingOccurrences(of: " version", with: ""), executable: clang.firstLine,
            sysroot: sdk?.exit == .exited(0) && !(sdk?.firstLine.isEmpty ?? true) ? sdk?.firstLine : nil)
    }

    /// `/usr/bin/python3` and `/usr/bin/clang++` are stubs that pop up an installer dialog
    /// when the Command Line Tools are missing, so they are only touched when
    /// `xcode-select` reports a developer directory.
    static func developerToolsInstalled() async -> Bool {
        guard let probe = await ToolProbe.run("/usr/bin/xcode-select", ["-p"]), probe.exit == .exited(0) else { return false }
        return FileManager.default.fileExists(atPath: probe.firstLine)
    }

    // MARK: Java

    static func java(environment: [String: String]) async -> Toolchain? {
        var homes: [String] = []
        if let home = environment["JAVA_HOME"], !home.isEmpty { homes.append(home) }
        if let probe = await ToolProbe.run("/usr/libexec/java_home", []), probe.exit == .exited(0) { homes.append(probe.firstLine) }
        for prefix in ["/opt/homebrew/opt", "/usr/local/opt"] {
            homes.append("\(prefix)/openjdk/libexec/openjdk.jdk/Contents/Home")
            homes += versioned(in: prefix, prefix: "openjdk@").map { "\(prefix)/\($0)/libexec/openjdk.jdk/Contents/Home" }
        }
        let home = FileManager.default.homeDirectoryForCurrentUser.path
        for root in ["/Library/Java/JavaVirtualMachines", "\(home)/Library/Java/JavaVirtualMachines"] {
            homes += versioned(in: root, prefix: "").map { "\(root)/\($0)/Contents/Home" }
        }
        for javaHome in unique(homes) {
            let java = javaHome + "/bin/java", javac = javaHome + "/bin/javac"
            guard FileManager.default.isExecutableFile(atPath: java), FileManager.default.isExecutableFile(atPath: javac),
                  let probe = await ToolProbe.run(java, ["-version"]), probe.exit == .exited(0),
                  let version = javaVersion(probe.output), (javaMajor(version) ?? 0) >= 11
            else { continue }
            return Toolchain(language: .java, version: "Java " + version, executable: java, compiler: javac)
        }
        return nil
    }

    /// `openjdk version "26.0.2.1" 2026-08-18` → `26.0.2.1`.
    static func javaVersion(_ output: String) -> String? {
        guard let start = output.range(of: "version \"") else { return nil }
        let rest = output[start.upperBound...]
        guard let end = rest.firstIndex(of: "\"") else { return nil }
        return String(rest[..<end])
    }

    /// `1.8.0_402` → 8, `11.0.2` → 11, `26.0.2.1` → 26.
    static func javaMajor(_ version: String) -> Int? {
        let parts = version.split(whereSeparator: { !$0.isNumber }).compactMap { Int($0) }
        guard let first = parts.first else { return nil }
        return first == 1 && parts.count > 1 ? parts[1] : first
    }

    // MARK: Node

    static func node(environment: [String: String]) async -> Toolchain? {
        let home = FileManager.default.homeDirectoryForCurrentUser.path
        let nvm = "\(home)/.nvm/versions/node"
        let extra = versioned(in: nvm, prefix: "v").map { "\(nvm)/\($0)/bin/node" } + ["\(home)/.volta/bin/node"]
        for candidate in candidates(named: "node", environment: environment, includeSystem: true) + extra {
            guard FileManager.default.isExecutableFile(atPath: candidate),
                  let probe = await ToolProbe.run(candidate, ["--version"]), probe.exit == .exited(0),
                  probe.firstLine.hasPrefix("v"),
                  let major = Int(probe.firstLine.dropFirst().prefix(while: \.isNumber)), major >= 16
            else { continue }
            return Toolchain(language: .javascript, version: "Node " + probe.firstLine.dropFirst(), executable: candidate)
        }
        return nil
    }

    // MARK: Search helpers

    private static let systemDirectories = ["/usr/bin", "/bin", "/usr/sbin", "/sbin"]

    /// `PATH` entries first (respects the user's choice when the app was started from a
    /// terminal), then Homebrew and /usr/local, then the system directories last, so an
    /// old system interpreter never shadows a newer one.
    static func candidates(named name: String, environment: [String: String], includeSystem: Bool) -> [String] {
        let path = (environment["PATH"] ?? "").split(separator: ":").map(String.init)
        var directories = path.filter { !systemDirectories.contains($0) }
        directories += ["/opt/homebrew/bin", "/usr/local/bin"]
        if includeSystem { directories += systemDirectories }
        return unique(directories.map { "\($0)/\(name)" }).filter { FileManager.default.isExecutableFile(atPath: $0) }
    }

    /// Directory entries starting with `prefix`, highest version first.
    private static func versioned(in directory: String, prefix: String) -> [String] {
        let entries = (try? FileManager.default.contentsOfDirectory(atPath: directory)) ?? []
        return entries.filter { $0.hasPrefix(prefix) && !$0.hasPrefix(".") }.sorted { a, b in
            numbers(in: b).lexicographicallyPrecedes(numbers(in: a))
        }
    }

    private static func numbers(in name: String) -> [Int] {
        name.split(whereSeparator: { !$0.isNumber }).compactMap { Int($0) }
    }

    private static func unique(_ items: [String]) -> [String] {
        var seen = Set<String>()
        return items.filter { seen.insert($0).inserted }
    }
}

/// What a look for the toolchains found. A language in `unchecked` was not found because a probe gave up waiting, not because it
/// is missing: it is never reported as "not installed".
public struct ToolchainDetection: Sendable, Equatable {
    public var toolchains: [Toolchain]
    public var unchecked: Set<CodeLanguage>

    public init(toolchains: [Toolchain], unchecked: Set<CodeLanguage> = []) {
        self.toolchains = toolchains; self.unchecked = unchecked
    }

    public var isComplete: Bool { unchecked.isEmpty }
}

/// Notes whether any probe run inside `watching` gave up waiting. A probe that times out returns nil like a missing tool; this is
/// how a caller tells the two apart without every probe site changing.
final class ProbeWatch: Sendable {
    @TaskLocal static var current: ProbeWatch?
    /// The programs whose probe didn't answer; "" for a timeout noted without one.
    private let timedOut = Mutex<Set<String>>([])

    func noteTimeout(_ tool: String = "") { timedOut.withLock { _ = $0.insert(tool) } }
    var sawTimeout: Bool { timedOut.withLock { !$0.isEmpty } }
    var tools: Set<String> { timedOut.withLock { $0 } }

    static func watching<T: Sendable>(_ body: @Sendable () async -> T) async -> (value: T, timedOut: Bool) {
        let (value, tools) = await watchingTools(body)
        return (value, !tools.isEmpty)
    }

    static func watchingTools<T: Sendable>(_ body: @Sendable () async -> T) async -> (value: T, tools: Set<String>) {
        let watch = ProbeWatch()
        let value = await $current.withValue(watch) { await body() }
        // A probe inside an outer watch counts there too.
        for tool in watch.tools { current?.noteTimeout(tool) }
        return (value, watch.tools)
    }
}

/// An answer found once and kept, unless a probe in it didn't answer in time (`ProbeWatch`): then it stands for that call only, and
/// the next call works it out again. So a busy Mac's timeout is never remembered as the answer.
actor ProbeMemo<Value: Sendable> {
    private var task: Task<(value: Value, timedOut: Bool), Never>?

    func reset() {
        task = nil
    }

    func value(_ body: @escaping @Sendable () async -> Value) async -> Value {
        if let task { return await task.value.value }
        let started = Task { await ProbeWatch.watching(body) }
        task = started
        let answer = await started.value
        if answer.timedOut, task == started { task = nil }
        return answer.value
    }
}

/// Runs a trusted tool (a compiler's `--version`, `xcrun`) outside the sandbox and
/// returns its combined output. Used only for detection.
enum ToolProbe {
    struct Result: Sendable {
        var exit: ChildProcess.Exit
        var output: String
        var firstLine: String {
            output.split(separator: "\n", omittingEmptySubsequences: true).first.map {
                $0.trimmingCharacters(in: .whitespaces)
            } ?? ""
        }
    }

    /// The deadlines of the tries: a probe that doesn't answer is tried again with longer, so a busy Mac is waited for (60 s in all)
    /// before the look is given up and noted with `ProbeWatch`.
    static let deadlines: [Duration] = [.seconds(15), .seconds(45)]

    static func run(_ executable: String, _ arguments: [String], deadlines: [Duration] = ToolProbe.deadlines) async -> Result? {
        guard FileManager.default.isExecutableFile(atPath: executable) else { return nil }
        for deadline in deadlines {
            switch await attempt(executable, arguments, timeout: deadline) {
            case .answered(let result): return result
            case .failed: return nil
            case .timedOut: continue
            }
        }
        ProbeWatch.current?.noteTimeout(executable)
        return nil
    }

    private enum Attempt { case answered(Result), failed, timedOut }

    private static func attempt(_ executable: String, _ arguments: [String], timeout: Duration) async -> Attempt {
        let outputPath = NSTemporaryDirectory() + "opengrind-probe-\(UUID().uuidString).txt"
        defer { try? FileManager.default.removeItem(atPath: outputPath) }
        var environment = ["PATH": "/usr/bin:/bin:/usr/sbin:/sbin", "HOME": NSHomeDirectory(), "LANG": "en_US.UTF-8"]
        // Respect the user's choice of Xcode for xcrun and xcode-select.
        environment["DEVELOPER_DIR"] = ProcessInfo.processInfo.environment["DEVELOPER_DIR"]
        let launch = ChildProcess.Launch(
            executable: executable, arguments: arguments, environment: environment,
            directory: NSTemporaryDirectory(), stdoutPath: outputPath, stderrPath: nil)
        guard let child = try? ChildProcess.spawn(launch) else { return .failed }
        let termination = await supervise(child, Watch(deadline: .now + timeout))
        guard case .finished(let exit) = termination else { return termination == .killed(.timeout) ? .timedOut : .failed }
        let output = (try? String(contentsOfFile: outputPath, encoding: .utf8)) ?? ""
        return .answered(Result(exit: exit, output: output))
    }
}
