import Foundation
import OpenGrindCore

/// The learner's C++ code, recorded for the board by the harness's recorders/cpp/cpp_recorder.py: the
/// developer tools' own lldb runs the runner's C++ harness on the test, built as the runner builds it with -O0 -g, and stops at
/// every line of the learner's code. lldb's Python module loads only into the Python it was built for, the developer tools'
/// python3, so that one runs the recorder, whatever Python the runner found.
///
/// One process answers every C++ request of a call: requests with the same code share one build. The process starts
/// processes of its own (clang, and lldb's debugserver), so it runs under the runner's sandbox with process creation allowed;
/// only the workspace is writable. Measured on an M5 Pro: a call takes about 0.7 s before the first line runs (compiling
/// ~0.15 s, macOS's first look at a new program ~0.3 s, lldb ~0.25 s), then about 4 ms a line.
extension TraceRecorder {
    /// Whether this Mac can record C++: the runner's clang, the developer tools' lldb module loading into their Python, and
    /// debugging that can't ask for a password. Found once a process, without starting lldb: the engine asks this after every
    /// code run in a lesson, passed ones too, while only a failed run (or a try on it) records, and only a recording starts
    /// lldb. Nothing asks it at app start; the app's start-up check is `canRecord()`, Python's.
    func canRecordCpp() async -> Bool {
        await CppRecorderSupport.shared.usable(self)
    }

    /// Records every C++ request of a call, in order, as recorder.py's answers are read (`Answer`).
    func recordCpp(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome] {
        await recordCpp(requests, signature: dossier.signature)
    }

    func recordCpp(_ requests: [RunRecordRequest], signature: Signature) async -> [RunRecordOutcome] {
        guard !requests.isEmpty else { return [] }
        func all(_ outcome: RunRecordOutcome) -> [RunRecordOutcome] { Array(repeating: outcome, count: requests.count) }
        guard case .function = signature else { return all(.refused(code: "unsupported", why: "a class question")) }
        guard let toolchain = await runner.toolchains().first(where: { $0.language == .cpp }) else {
            return all(.refused(code: "error", why: "no C++ compiler on this Mac"))
        }
        guard await !CppRecorderSupport.shared.debuggingMayAsk() else {
            return all(.refused(code: "error", why: "debugging on this Mac could ask for an administrator's password"))
        }
        guard let debugger = await CppRecorderSupport.shared.debugger() else {
            return all(.refused(code: "error", why: "no lldb with its Python on this Mac"))
        }
        guard let script = Bundle.module.url(forResource: "cpp_recorder.py", withExtension: nil, subdirectory: "Harness/recorders/cpp") else {
            return all(.refused(code: "error", why: "the C++ recorder is missing from the app"))
        }
        let configuration = runner.configuration
        guard let launcher = await runner.launcherIfChecked() else { return all(.refused(code: "error", why: Self.sandboxUnchecked)) }
        let flags = Self.cppFlags(sysroot: toolchain.sysroot)
        let cached = await CppRuntimeCache.shared.artifacts(
            for: toolchain, under: Self.cppCacheDirectory(configuration), launcher: launcher, flags: flags)
        let workspace: Workspace
        do { workspace = try Workspace.create(in: configuration.workDirectory) } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }
        defer { if !configuration.keepWorkDirectories { workspace.remove() } }

        let seconds = Self.cppSeconds(limits)
        do {
            var build = CppSpec.Build(clang: toolchain.executable, flags: flags, pch: cached?.pch, object: cached?.object, runtime: toolchain.version)
            if cached == nil {
                try workspace.write("opengrind_runtime.hpp", HarnessFiles.text("opengrind_runtime.hpp"))
                try workspace.write("opengrind_hardening.hpp", HarnessFiles.text("opengrind_hardening.hpp"))
                try workspace.write("opengrind_runtime.cpp", HarnessFiles.text("opengrind_runtime.cpp"))
                build.runtimeDir = workspace.path
            }
            var folders: [String: String] = [:]
            var records: [CppSpec.Record] = []
            for (index, request) in requests.enumerated() {
                let folder: String
                if let known = folders[request.code] {
                    folder = known
                } else {
                    folder = "b\(folders.count)"
                    folders[request.code] = folder
                    try workspace.write("\(folder)/solution.cpp", request.code)
                    try workspace.write("\(folder)/main.cpp", CppDispatch.mainSource(for: signature))
                    if !signature.kinds.isEmpty {
                        try workspace.write("\(folder)/opengrind_kinds.hpp", HarnessFiles.text("opengrind_kinds.hpp"))
                    }
                }
                let harness = "spec-\(index).json"
                let test = TestCase(id: request.test, args: request.args, expected: .null)
                let spec = HarnessSpec(signature: signature, language: .cpp, sourceFile: "solution.cpp", tests: [test],
                                       outputLimit: configuration.outputLimitPerTest)
                try workspace.write("\(folder)/\(harness)", String(decoding: JSONEncoder().encode(spec), as: UTF8.self))
                records.append(CppSpec.Record(
                    dir: workspace.file(folder), harness: harness,
                    spec: Spec(request: request, signature: signature, seconds: seconds, memoryMB: configuration.memoryLimitMB)))
            }
            try workspace.write("spec.json", String(decoding: JSONEncoder().encode(CppSpec(build: build, records: records)), as: UTF8.self))
        } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }

        let command = Command(
            executable: debugger.python,
            arguments: ["-B", script.path, workspace.file("spec.json"), workspace.file("out.json")],
            environment: ["PYTHONPATH": debugger.lldbPython, "PYTHONDONTWRITEBYTECODE": "1", "PYTHONIOENCODING": "utf-8", "PYTHONHASHSEED": "0"])
        let wall = limits.wall + .seconds(seconds + 1) * requests.count
        let child: ChildProcess
        do {
            child = try launcher.launch(
                command, in: workspace, allowProcessCreation: true,
                cpuSeconds: Int(wall.components.seconds) + 3, stdout: "stdout.log", stderr: "stderr.log")
        } catch {
            return all(.refused(code: "error", why: "\(error)"))
        }
        // lldb and the debugger's own process take a few hundred megabytes beside the program.
        let watch = Watch(
            deadline: .now + wall, memoryLimit: UInt64(configuration.memoryLimitMB + 768) << 20,
            outputFiles: [workspace.file("stdout.log"), workspace.file("stderr.log"), workspace.file("out.json")],
            outputLimit: configuration.outputLimitTotalBytes)
        let termination = await supervise(child, watch)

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

    /// The runner's C++ flags (`CppAdapter.flags`, the hardening and UBSan that make a bad index an error) with -O0 -g in
    /// place of -O2, so every variable has its place and every line its code.
    static func cppFlags(sysroot: String?) -> [String] {
        CppAdapter.flags(sysroot: sysroot).flatMap { $0 == "-O2" ? ["-O0", "-g"] : [$0] }
    }

    /// The recorder's runtime build sits beside the runner's, in a folder of its own: a cache folder keeps one entry.
    static func cppCacheDirectory(_ configuration: LocalCodeRunner.Configuration) -> URL {
        configuration.cacheDirectory.deletingLastPathComponent().appendingPathComponent("cpp-recorder-runtime", isDirectory: true)
    }

    /// lldb stops the program at every line, about 4 ms each where Python's tracer takes microseconds, so a C++ record gets
    /// several times the Python recorder's seconds.
    static func cppSeconds(_ limits: Limits) -> Double { max(4, limits.seconds * 6) }

    /// cpp_recorder.py's spec: how to build, and recorder.py's records with where each one's build is.
    struct CppSpec: Encodable {
        struct Build: Encodable {
            var clang: String
            var flags: [String]
            var pch: String?
            var object: String?
            var runtime: String
            var runtimeDir: String?
        }

        struct Record: Encodable {
            var dir: String
            var harness: String
            var spec: Spec

            enum CodingKeys: String, CodingKey { case dir, harness }

            func encode(to encoder: Encoder) throws {
                try spec.encode(to: encoder)
                var container = encoder.container(keyedBy: CodingKeys.self)
                try container.encode(dir, forKey: .dir)
                try container.encode(harness, forKey: .harness)
            }
        }

        var build: Build
        var records: [Record]
    }
}

/// What the C++ recorder needs from the developer tools, found once a process.
actor CppRecorderSupport {
    struct Debugger: Sendable {
        /// The developer tools' python3, which lldb's Python module is built for.
        var python: String
        /// `lldb -P`: the folder holding the lldb module.
        var lldbPython: String
    }

    static let shared = CppRecorderSupport()

    private let found = ProbeMemo<Debugger?>()
    private let proof = ProbeMemo<Bool>()
    private let asking = ProbeMemo<Bool>()

    /// Check again: every answer is worked out afresh.
    func forget() async {
        await found.reset()
        await proof.reset()
        await asking.reset()
    }

    /// Each answer is found once a process, unless a probe in it didn't answer in time (a busy Mac): that answer (no debugger, may
    /// ask, can't record: the safe side) stands for that call only, and the next call asks again.
    func debugger() async -> Debugger? {
        await found.value { await Self.locate() }
    }

    /// Whether C++ can be recorded here, found once a process: see `TraceRecorder.canRecordCpp`.
    func usable(_ recorder: TraceRecorder) async -> Bool {
        await proof.value { await Self.check(recorder, mayAsk: await self.debuggingMayAsk(), debugger: await self.debugger()) }
    }

    /// Whether starting lldb could make macOS show a password dialog, found once a process.
    func debuggingMayAsk() async -> Bool {
        await asking.value {
            async let status = ToolProbe.run("/usr/sbin/DevToolsSecurity", ["-status"])
            async let member = ToolProbe.run("/usr/sbin/dseditgroup", ["-o", "checkmember", "-m", NSUserName(), "_developer"])
            let (devTools, group) = await (status, member)
            return Self.debuggingMayAsk(
                devToolsStatus: devTools?.exit == .exited(0) ? devTools?.output : nil,
                memberCheck: group.map { ($0.exit == .exited(0), $0.output) })
        }
    }

    /// debugserver controls another process through its task port. macOS gives that port without asking when developer mode
    /// is on (`DevToolsSecurity -status` says enabled) or the user is in the _developer group; otherwise taskgated asks for an
    /// administrator's password in a dialog, which must never appear in a lesson. Both commands only read and never prompt.
    /// Anything unreadable counts as "may ask". (The builds are also signed with get-task-allow, as Xcode's debug builds
    /// are; that alone is not relied on.)
    static func debuggingMayAsk(devToolsStatus: String?, memberCheck: (succeeded: Bool, output: String)?) -> Bool {
        let enabled = devToolsStatus?.lowercased().contains("enabled") == true && devToolsStatus?.lowercased().contains("disabled") != true
        let member = memberCheck.map { $0.succeeded && $0.output.trimmingCharacters(in: .whitespacesAndNewlines).hasPrefix("yes") } ?? false
        return !enabled && !member
    }

    private static func locate() async -> Debugger? {
        guard await ToolchainLocator.developerToolsInstalled(),
              let python = await ToolProbe.run("/usr/bin/xcrun", ["--find", "python3"]), python.exit == .exited(0),
              let lldb = await ToolProbe.run("/usr/bin/xcrun", ["lldb", "-P"]), lldb.exit == .exited(0),
              FileManager.default.isExecutableFile(atPath: python.firstLine),
              FileManager.default.fileExists(atPath: lldb.firstLine + "/lldb/__init__.py")
        else { return nil }
        return Debugger(python: python.firstLine, lldbPython: lldb.firstLine)
    }

    /// The runner's clang, and the lldb module importing into the developer tools' Python (which starts no debugger).
    private static func check(_ recorder: TraceRecorder, mayAsk: Bool, debugger: Debugger?) async -> Bool {
        // A look that hasn't answered for every language counts as a timeout here, so this "no" isn't kept for the process.
        let detection = await recorder.runner.detection()
        if !detection.isComplete { ProbeWatch.current?.noteTimeout() }
        guard !mayAsk, let debugger, detection.toolchains.contains(where: { $0.language == .cpp }) else { return false }
        let script = "import sys; sys.path.insert(0, sys.argv[1]); import lldb"
        guard let probe = await ToolProbe.run(debugger.python, ["-B", "-c", script, debugger.lldbPython]) else { return false }
        return probe.exit == .exited(0)
    }
}
