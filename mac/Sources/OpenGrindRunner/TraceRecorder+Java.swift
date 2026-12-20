import CryptoKit
import Darwin
import Foundation
import OpenGrindCore

/// The learner's Java code, recorded for the board by the harness folder's recorders/java program: a Java
/// program that compiles the learner's file with javac's API, runs the runner's own harness in a second JVM under the JDK's
/// debugger interface (JDI, module jdk.jdi, in every JDK), and writes recorder.py's trace and answers.
///
/// The recorder ships as source and is compiled at first use with the JDK the runner found, with the harness's classes, into
/// a cache entry kept by `JavaRecorderCache` beside the C++ runtime's; the same first use records a small run to make a class
/// data sharing archive of the recorder's classes, which takes about 90 ms off each later start.
///
/// The two JVMs talk over JDWP on one loopback port. The sandbox is the runner's own profile, with process creation allowed
/// (the recorder starts the harness's JVM) and the network allowed on that one port of the loopback address only.
extension TraceRecorder {
    /// Whether this Mac can record Java: a JDK with its debugger and compiler, and the recorder built from them.
    func canRecordJava() async -> Bool {
        guard let toolchain = await java(), let launcher = await javaLauncher() else { return false }
        return await JavaRecorderCache.shared.artifacts(for: toolchain, under: javaCacheRoot, launcher: launcher) != nil
    }

    /// Records every Java request of a call, in order, in one recorder process, as recorder.py's answers are read (`Answer`).
    func recordJava(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome] {
        guard !requests.isEmpty else { return [] }
        func all(_ outcome: RunRecordOutcome) -> [RunRecordOutcome] { Array(repeating: outcome, count: requests.count) }
        guard let toolchain = await java() else { return all(.refused(code: "error", why: "no Java on this Mac")) }
        guard let launcher = await javaLauncher() else { return all(.refused(code: "error", why: Self.sandboxUnchecked)) }
        guard let cache = await JavaRecorderCache.shared.artifacts(for: toolchain, under: javaCacheRoot, launcher: launcher) else {
            return all(.refused(code: "error", why: "the Java recorder could not be built"))
        }
        let configuration = runner.configuration
        let workspace: Workspace
        do { workspace = try Workspace.create(in: configuration.workDirectory) } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }
        defer { if !configuration.keepWorkDirectories { workspace.remove() } }

        // A function's run is the call the test makes; a class's, every call the test makes of the class.
        let entry: String
        switch dossier.signature {
        case .function(let function): entry = Naming.member(function.name, in: .java)
        case .design(let design): entry = design.className
        }
        var records: [JavaRecordSpec] = []
        do {
            for (index, request) in requests.enumerated() {
                let folder = try Self.subfolder("r\(index)", of: workspace)
                let file = BuildProject.entryFile(for: .java, signature: dossier.signature)
                let adapter = JavaAdapter(toolchain: toolchain, project: BuildProject(language: .java, files: [file: request.code], entry: file))
                try adapter.prepare(signature: dossier.signature, in: folder)
                let test = TestCase(id: request.test, args: request.args, expected: .null)
                let harness = HarnessSpec(signature: dossier.signature, language: .java, sourceFile: file, tests: [test],
                                          outputLimit: configuration.outputLimitPerTest)
                try folder.write("spec.json", String(decoding: JSONEncoder().encode(harness), as: UTF8.self))
                records.append(JavaRecordSpec(
                    dir: folder.path, entry: entry, signature: dossier.signature, args: request.args, solution: request.solution,
                    test: request.test, stops: request.stops, limits: .init(seconds: limits.seconds, memoryMB: configuration.memoryLimitMB),
                    compile: Self.sourcesToCompile(in: folder)))
            }
        } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }

        let wall = limits.wall + Self.javaStart + (limits.extra + Self.javaStart) * (requests.count - 1)
        let termination = await JavaRecorderCache.runRecorder(
            records, cache: cache, toolchain: toolchain, memoryMB: configuration.memoryLimitMB, in: workspace, launcher: launcher,
            wall: wall, outputLimit: configuration.outputLimitTotalBytes)
        guard case .finished(.exited(let status)) = termination else {
            return all(.refused(code: "ranOut", why: "the recorder was stopped: \(termination)"))
        }
        guard status == 0 else {
            let code = (125...127).contains(status) ? "error" : "ranOut"
            let said = workspace.tail("stderr.log", limit: 400).trimmingCharacters(in: .whitespacesAndNewlines)
            return all(.refused(code: code, why: "the recorder ended with status \(status): \(said)"))
        }
        guard let text = workspace.read("out.json", limit: 64 << 20),
              let answers = try? JSONDecoder().decode([Answer].self, from: Data(text.utf8)), answers.count == requests.count
        else { return all(.refused(code: "error", why: "the recorder's answer could not be read")) }
        return answers.map(\.outcome)
    }

    /// What a Java record takes beyond Python's: two JVM starts and a compile, measured at 0.2 to 0.5 s a record.
    static let javaStart: Duration = .seconds(3)

    /// The files javac compiles for a record: the learner's and the kinds' classes. The harness's own classes come compiled from
    /// the cache, unless the learner wrote their own ListNode or TreeNode, which the harness must then be compiled against.
    static func sourcesToCompile(in folder: Workspace) -> [String] {
        let files = ((try? FileManager.default.contentsOfDirectory(atPath: folder.path)) ?? []).filter { $0.hasSuffix(".java") }.sorted()
        let cached: Set<String> = ["OpenGrindHarness.java", "ListNode.java", "TreeNode.java"]
        guard files.contains("ListNode.java"), files.contains("TreeNode.java") else { return files }
        return files.filter { !cached.contains($0) }
    }

    static func subfolder(_ name: String, of workspace: Workspace) throws -> Workspace {
        let path = workspace.file(name)
        try FileManager.default.createDirectory(atPath: path, withIntermediateDirectories: true)
        return Workspace(path: path)
    }

    private func java() async -> Toolchain? {
        await runner.toolchains().first { $0.language == .java }
    }

    private func javaLauncher() async -> Launcher? {
        await runner.launcherIfChecked()
    }

    /// Beside the C++ runtime's cache: the runner's cache directory is that cache's own folder.
    private var javaCacheRoot: URL {
        runner.configuration.cacheDirectory.deletingLastPathComponent().appendingPathComponent("java-recorder", isDirectory: true)
    }
}

/// One record of the Java recorder's spec: a folder filled as a test run's is, and recorder.py's words for the rest.
struct JavaRecordSpec: Encodable {
    var dir: String
    var entry: String
    var signature: Signature
    var args: [JSONValue]
    var solution: String
    var test: String
    var stops: Bool
    var limits: Limits
    var compile: [String]

    struct Limits: Encodable {
        var seconds: Double
        var memoryMB: Int
        enum CodingKeys: String, CodingKey { case seconds, memoryMB = "memory_mb" }
    }
}

/// The compiled Java recorder and harness, built once per JDK and recorder source, and reused across runs and launches.
actor JavaRecorderCache {
    struct Artifacts: Sendable, Equatable {
        var directory: String
        var jar: String { directory + "/recorder.jar" }
        var classes: String { directory + "/recorder" }
        var harness: String { directory + "/harness" }
        var archive: String { directory + "/recorder.jsa" }
        var ready: String { directory + "/ready" }
    }

    static let shared = JavaRecorderCache()
    static let sources = ["OpenGrindRecorder.java", "RecorderCode.java", "RecorderJson.java"]

    private var inFlight: [String: Task<Artifacts?, Never>] = [:]

    func artifacts(for toolchain: Toolchain, under root: URL, launcher: Launcher) async -> Artifacts? {
        var texts: [String] = []
        for name in Self.sources {
            guard let url = Bundle.module.url(forResource: name, withExtension: nil, subdirectory: "Harness/recorders/java"),
                  let text = try? String(contentsOf: url, encoding: .utf8) else { return nil }
            texts.append(text)
        }
        guard let harness = try? HarnessFiles.text("OpenGrindHarness.java"), let list = try? HarnessFiles.text("ListNode.java"),
              let tree = try? HarnessFiles.text("TreeNode.java") else { return nil }
        let key = Self.key([toolchain.executable, toolchain.version, harness, list, tree] + texts)
        let directory = root.appendingPathComponent(key, isDirectory: true)
        if let ready = Self.existing(at: directory) { return ready }
        if let task = inFlight[directory.path] { return await task.value }
        let task = Task {
            await Self.build(in: directory, sources: Array(zip(Self.sources, texts)),
                             harness: [("OpenGrindHarness.java", harness), ("ListNode.java", list), ("TreeNode.java", tree)],
                             toolchain: toolchain, launcher: launcher)
        }
        inFlight[directory.path] = task
        let artifacts = await task.value
        inFlight[directory.path] = nil
        return artifacts
    }

    private static func existing(at directory: URL) -> Artifacts? {
        guard let real = realpath(directory.path, nil) else { return nil }
        defer { free(real) }
        let artifacts = Artifacts(directory: String(cString: real))
        return FileManager.default.fileExists(atPath: artifacts.ready) ? artifacts : nil
    }

    /// Compiles the recorder and the harness, packs the recorder in a jar (class data sharing reads only jars), and records one
    /// small run with `-XX:ArchiveClassesAtExit` to make the archive. The archive is optional: a JVM that can't use it starts
    /// without it.
    private static func build(in directory: URL, sources: [(String, String)], harness: [(String, String)], toolchain: Toolchain,
                              launcher: Launcher) async -> Artifacts? {
        try? FileManager.default.removeItem(at: directory)
        do { try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true) } catch { return nil }
        guard let real = realpath(directory.path, nil) else { return nil }
        let workspace = Workspace(path: String(cString: real))
        free(real)
        let artifacts = Artifacts(directory: workspace.path)
        let javac = toolchain.compiler ?? toolchain.executable
        let bin = URL(fileURLWithPath: toolchain.executable).deletingLastPathComponent().path
        let home = URL(fileURLWithPath: bin).deletingLastPathComponent().path
        do {
            for (name, text) in sources { try workspace.write("src/recorder/\(name)", text) }
            for (name, text) in harness { try workspace.write("src/harness/\(name)", text) }
        } catch {
            return nil
        }
        let flags = ["-J-XX:TieredStopAtLevel=1", "-J-XX:+UseSerialGC", "-J-Xshare:auto", "-encoding", "UTF-8", "-nowarn", "-Xlint:none",
                     "-proc:none"]
        async let recorder = launcher.runToCompletion(
            Command(executable: javac, arguments: flags + ["-d", "recorder"] + sources.map { "src/recorder/\($0.0)" },
                    environment: ["JAVA_HOME": home]),
            in: workspace, allowProcessCreation: true, timeout: .seconds(60), memoryLimitMB: 4096, log: "recorder.log")
        async let compiled = launcher.runToCompletion(
            Command(executable: javac, arguments: flags + ["-g", "-implicit:none", "-d", "harness"] + harness.map { "src/harness/\($0.0)" },
                    environment: ["JAVA_HOME": home]),
            in: workspace, allowProcessCreation: true, timeout: .seconds(60), memoryLimitMB: 4096, log: "harness.log")
        guard await recorder == .finished(.exited(0)), await compiled == .finished(.exited(0)) else { return nil }
        if FileManager.default.isExecutableFile(atPath: bin + "/jar") {
            let packed = await launcher.runToCompletion(
                Command(executable: bin + "/jar", arguments: ["cf", "recorder.jar", "-C", "recorder", "."], environment: ["JAVA_HOME": home]),
                in: workspace, allowProcessCreation: true, timeout: .seconds(60), memoryLimitMB: 4096, log: "jar.log")
            if packed == .finished(.exited(0)) { await warmUp(artifacts, toolchain: toolchain, in: workspace, launcher: launcher) }
        }
        guard FileManager.default.createFile(atPath: artifacts.ready, contents: Data()) else { return nil }
        removeSiblings(of: directory)
        return artifacts
    }

    /// One record of a small sum, which loads every class a record uses, archived as the JVM ends.
    private static func warmUp(_ artifacts: Artifacts, toolchain: Toolchain, in workspace: Workspace, launcher: Launcher) async {
        let code = "class Solution {\n    public int total(int[] nums) {\n        int s = 0;\n        for (int x : nums) s += x;\n"
            + "        return s;\n    }\n}\n"
        let signature = Signature.function(FunctionSignature(
            name: "total", params: [Param(name: "nums", type: .list(.int))], returns: .int, inPlaceArgument: nil))
        guard let warm = try? TraceRecorder.subfolder("warm", of: workspace), let folder = try? TraceRecorder.subfolder("r0", of: warm)
        else { return }
        defer { warm.remove() }
        do {
            let adapter = JavaAdapter(toolchain: toolchain, project: BuildProject(language: .java, files: ["Solution.java": code], entry: "Solution.java"))
            try adapter.prepare(signature: signature, in: folder)
            let args: [JSONValue] = [.array([.int(1), .int(2), .int(3)])]
            let harness = HarnessSpec(signature: signature, language: .java, sourceFile: "Solution.java",
                                      tests: [TestCase(id: "given", args: args, expected: .null)], outputLimit: 8192)
            try folder.write("spec.json", String(decoding: JSONEncoder().encode(harness), as: UTF8.self))
            let record = JavaRecordSpec(dir: folder.path, entry: "total", signature: signature, args: args, solution: "yours", test: "given",
                                        stops: false, limits: .init(seconds: 5, memoryMB: 256), compile: ["Solution.java"])
            _ = await runRecorder([record], cache: artifacts, toolchain: toolchain, memoryMB: 256, in: warm, launcher: launcher,
                                  wall: .seconds(30), outputLimit: 16 << 20, archiveAtExit: true)
        } catch {
            return
        }
    }

    /// Runs the recorder on these records in this workspace: spec.json in, out.json back, stdout.log and stderr.log beside.
    static func runRecorder(_ records: [JavaRecordSpec], cache: Artifacts, toolchain: Toolchain, memoryMB: Int, in workspace: Workspace,
                            launcher: Launcher, wall: Duration, outputLimit: Int64, archiveAtExit: Bool = false) async -> Termination {
        guard let port = freeLoopbackPort() else { return .finished(.exited(126)) }
        struct Spec: Encodable {
            var javaHome: String
            var port: Int
            var memoryMB: Int
            var harness: String
            var records: [JavaRecordSpec]
        }
        let home = URL(fileURLWithPath: toolchain.executable).deletingLastPathComponent().deletingLastPathComponent().path
        do {
            let spec = Spec(javaHome: home, port: port, memoryMB: memoryMB, harness: cache.harness, records: records)
            try workspace.write("spec.json", String(decoding: JSONEncoder().encode(spec), as: UTF8.self))
        } catch {
            return .finished(.exited(126))
        }
        let fm = FileManager.default
        var arguments = ["-XX:+UseSerialGC", "-XX:TieredStopAtLevel=1", "-XX:-UsePerfData", "-Xshare:auto", "-Xmx256m", "-Xss4m"]
        if fm.fileExists(atPath: cache.jar) {
            if archiveAtExit { arguments.append("-XX:ArchiveClassesAtExit=\(cache.archive)") }
            else if fm.fileExists(atPath: cache.archive) { arguments.append("-XX:SharedArchiveFile=\(cache.archive)") }
            arguments += ["-cp", cache.jar]
        } else {
            arguments += ["-cp", cache.classes]
        }
        arguments += ["OpenGrindRecorder", workspace.file("spec.json"), workspace.file("out.json")]
        var command = Command(executable: toolchain.executable, arguments: arguments, environment: ["JAVA_HOME": home])
        // The runner's profile, with process creation (the harness's JVM) and the one loopback port JDWP talks on. The
        // archive, written at exit, lives in the cache entry, which is then the writable folder.
        var plain = launcher
        if launcher.sandboxed {
            let writable = archiveAtExit ? URL(fileURLWithPath: cache.directory).path : workspace.path
            let profile = Sandbox.profile(writableDirectory: writable, allowProcessCreation: true) + "\n" + loopbackRules(port: port)
            command = Command(executable: Sandbox.executable, arguments: ["-p", profile, command.executable] + command.arguments,
                              environment: command.environment)
            plain.sandboxed = false
        }
        let child: ChildProcess
        do {
            child = try plain.launch(command, in: workspace, allowProcessCreation: true, cpuSeconds: Int(wall.components.seconds) + 5,
                                     stdout: "stdout.log", stderr: "stderr.log")
        } catch {
            return .finished(.exited(127))
        }
        // Two JVMs: the recorder (javac's heap) and the harness's, as a test run's.
        let watch = Watch(
            deadline: .now + wall, memoryLimit: UInt64(memoryMB + 512 + 512) << 20,
            outputFiles: [workspace.file("stdout.log"), workspace.file("stderr.log"), workspace.file("out.json")],
            outputLimit: outputLimit)
        return await supervise(child, watch)
    }

    /// The network on one port of the loopback address, in and out, and nothing else.
    static func loopbackRules(port: Int) -> String {
        """
        (allow network* (local ip "localhost:\(port)"))
        (allow network* (remote ip "localhost:\(port)"))
        """
    }

    /// A port no one listens on now, from the system (bind to port 0).
    static func freeLoopbackPort() -> Int? {
        let fd = socket(AF_INET, SOCK_STREAM, 0)
        guard fd >= 0 else { return nil }
        defer { close(fd) }
        var address = sockaddr_in()
        address.sin_family = sa_family_t(AF_INET)
        address.sin_addr.s_addr = inet_addr("127.0.0.1")
        address.sin_port = 0
        var length = socklen_t(MemoryLayout<sockaddr_in>.size)
        let bound = withUnsafeMutablePointer(to: &address) {
            $0.withMemoryRebound(to: sockaddr.self, capacity: 1) { bind(fd, $0, length) == 0 && getsockname(fd, $0, &length) == 0 }
        }
        guard bound else { return nil }
        return Int(UInt16(bigEndian: address.sin_port))
    }

    private static func removeSiblings(of directory: URL) {
        let parent = directory.deletingLastPathComponent()
        let entries = (try? FileManager.default.contentsOfDirectory(atPath: parent.path)) ?? []
        for entry in entries where entry != directory.lastPathComponent {
            try? FileManager.default.removeItem(at: parent.appendingPathComponent(entry))
        }
    }

    private static func key(_ parts: [String]) -> String {
        let digest = SHA256.hash(data: Data(parts.joined(separator: "\u{0}").utf8))
        return digest.prefix(10).map { String(format: "%02x", $0) }.joined()
    }
}
