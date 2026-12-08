import Foundation
import OpenGrindCore

/// One run of an Apps question's tests in its framework: the project's files and the test files to run go into a fresh run folder,
/// the real framework compiles and runs them in the runner's sandbox (no network, writes only in the run folder, no new process
/// while the tests run), and the result comes back as one `AppReport`.
///
/// - Java: `javac` over the main and test sources with the stack's jars, the resources copied beside the classes, then JUnit's
///   console launcher on the given test classes; its XML report is read here.
/// - Python: `shared/harness/apps/django_runner.py` runs the given test modules in its own process with Django's test runner.
/// - JavaScript: `shared/harness/apps/node_runner.mjs` imports the given node:test files into its own process.
///
/// No build tool runs and nothing is fetched: the packages are already unpacked by `PackageStore`. The run's own files go in the
/// project's `.opengrind` folder.
///
/// What the code prints or logs comes back twice: with the test that printed it (JUnit's captured output, and our runners' own),
/// and as the run's whole output, as a terminal shows it, with the runtime's and the framework's own noise left out.
struct FrameworkRun: Sendable {
    let stack: Stack
    let toolchain: Toolchain
    /// The stack's unpacked packages (`PackageStore.provide`).
    let packages: URL
    let launcher: Launcher
    let configuration: LocalCodeRunner.Configuration

    /// What an app project may hold: about 150 files, 2 MB, 12 folders deep.
    static let maxFiles = 150
    static let maxBytes = 2 << 20
    static let maxDepth = 12
    /// Folders the run makes in the project, which the project may not have.
    static let reserved = [".opengrind", "node_modules"]
    /// The longest message kept for a test or a crash.
    static let messageLimit = 4000
    /// The most of one test's output kept, and of the whole run's.
    static let testOutputLines = 200, testOutputBytes = 16 << 10
    static let runOutputLines = 2000, runOutputBytes = 128 << 10

    /// Why the project can't run as it is, or nil.
    static func projectProblem(files: [String: String], tests: [String]) -> String? {
        if files.count > maxFiles { return "The project has \(files.count) files; an app may have \(maxFiles)." }
        let bytes = files.values.reduce(0) { $0 + $1.utf8.count }
        if bytes > maxBytes { return "The project is \(bytes >> 10) KB; an app may be \(maxBytes >> 20) MB." }
        for path in files.keys.sorted() {
            let parts = path.split(separator: "/", omittingEmptySubsequences: false)
            if parts.count - 1 > maxDepth { return "\(path) is more than \(maxDepth) folders deep." }
            if let first = parts.first, reserved.contains(String(first)) { return "\(path): the run makes its own \(first) folder." }
        }
        if tests.isEmpty { return "No test file was given to run." }
        for test in tests where files[test] == nil { return "The test file \(test) isn't in the project." }
        return nil
    }

    func run(files: [String: String], tests: [String]) async -> AppReport {
        if let problem = Self.projectProblem(files: files, tests: tests) { return .unavailable(problem) }
        guard stack.accepts(toolchain) else {
            return .unavailable("\(stack.name) needs \(stack.language.displayName) \(stack.runtime) or later; this Mac has \(toolchain.version).")
        }
        let workspace: Workspace
        do {
            workspace = try Workspace.create(in: configuration.workDirectory)
            for (path, text) in files { try workspace.write(path, text) }
            try FileManager.default.createDirectory(atPath: workspace.file(".opengrind"), withIntermediateDirectories: true)
        } catch {
            return .unavailable("\(error)")
        }
        defer { if !configuration.keepWorkDirectories { workspace.remove() } }
        switch stack.language {
        case .java: return await runJava(files: files, tests: tests, in: workspace)
        case .python: return await runPython(tests: tests, in: workspace)
        case .javascript: return await runNode(tests: tests, in: workspace)
        default: return .unavailable("\(stack.language.displayName) has no framework runs.")
        }
    }

    // MARK: - Java

    private func runJava(files: [String: String], tests: [String], in workspace: Workspace) async -> AppReport {
        var report = AppReport()
        let jars = Self.jars(in: packages)
        let classes = workspace.file(".opengrind/classes")
        let sources = files.keys.filter { $0.hasSuffix(".java") && ($0.hasPrefix("src/main/java/") || $0.hasPrefix("src/test/java/")) }.sorted()
        do {
            let lines = ["-cp", Self.argfileLine(jars.joined(separator: ":"))] + sources.map(Self.argfileLine)
            try workspace.write(".opengrind/javac.args", lines.joined(separator: "\n") + "\n")
        } catch {
            return .unavailable("\(error)")
        }
        let compiler = toolchain.compiler ?? toolchain.executable
        let compile = Command(executable: compiler, arguments: [
            "-encoding", "UTF-8", "-parameters", "-proc:none", "-g", "-nowarn", "--release", stack.runtime, "-d", classes,
            "@.opengrind/javac.args",
        ])
        let compileStarted = ContinuousClock.now
        let compiled = await launcher.runToCompletion(
            compile, in: workspace, allowProcessCreation: true, timeout: .milliseconds(stack.limits.compileMs),
            memoryLimitMB: 2048, log: ".opengrind/compile.log")
        report.compileMs = Self.milliseconds(since: compileStarted)
        switch compiled {
        case .finished(.exited(0)):
            break
        case .finished(.exited):
            let log = workspace.read(".opengrind/compile.log") ?? ""
            report.compileErrors = Self.javacErrors(log)
            if report.compileErrors.isEmpty { report.compileErrors = [.init(file: "", line: 0, message: String(log.suffix(Self.messageLimit)))] }
            return report
        default:
            var stopped = Self.ending(compiled, log: workspace.tail(".opengrind/compile.log", limit: Self.messageLimit), limits: stack.limits,
                                      what: Self.compiling)
            stopped.compileMs = report.compileMs
            return stopped
        }
        do {
            for folder in ["src/main/resources", "src/test/resources"] { try Self.copyContents(of: workspace.file(folder), into: classes) }
        } catch {
            return .unavailable("couldn't copy the resources: \(error)")
        }
        report.compiled = true

        do {
            try workspace.write(".opengrind/java.args", "-cp\n" + Self.argfileLine(([classes] + jars).joined(separator: ":")) + "\n")
        } catch {
            return .unavailable("\(error)")
        }
        var arguments = Self.javaOptions(memoryMB: stack.limits.memoryMB, temporary: workspace.path)
        // The project's own logging at INFO, as a Spring Boot app logs by default; the framework's stays at WARN.
        arguments += Self.projectPackages(files: files).map { "-Dlogging.level.\($0)=INFO" }
        // Mockito's inline mocks need an agent; one named at start-up is used, where attaching one later would start a process.
        arguments += jars.filter { Self.isMockitoCore($0) }.map { "-javaagent:" + $0 }
        arguments += ["@.opengrind/java.args", "org.junit.platform.console.ConsoleLauncher", "execute", "--disable-banner",
                      "--disable-ansi-colors", "--details=none", "--reports-dir", workspace.file(".opengrind/reports"),
                      // Each test's output in its report, still printed as it comes.
                      "--config=junit.platform.output.capture.stdout=true", "--config=junit.platform.output.capture.stderr=true"]
        arguments += tests.flatMap { ["--select-class", Self.javaClass(testFile: $0)] }
        let (termination, ms) = await supervised(Command(executable: toolchain.executable, arguments: arguments), in: workspace)
        report.runMs = ms
        let reports = (try? FileManager.default.contentsOfDirectory(atPath: workspace.file(".opengrind/reports"))) ?? []
        for name in reports.sorted() where name.hasSuffix(".xml") {
            guard let data = FileManager.default.contents(atPath: workspace.file(".opengrind/reports/" + name)) else { continue }
            report.tests += Self.junitTests(xml: data, files: Set(files.keys))
        }
        return finish(report, termination, workspace: workspace, hasResults: !reports.isEmpty)
    }

    /// The JVM's options: a heap below the run's memory (the JVM itself needs the rest), the quick start-up compiler, one time zone
    /// and locale everywhere, temporary files in the run folder (macOS's Java ignores TMPDIR), Byte Buddy (Mockito) on a JDK newer
    /// than it knows, and Spring's start-up noise off.
    static func javaOptions(memoryMB: Int, temporary: String) -> [String] {
        ["-Xmx\(max(256, memoryMB - 512))m", "-XX:+UseSerialGC", "-XX:TieredStopAtLevel=1", "-XX:-UsePerfData", "-Xshare:auto",
         "-XX:+ExitOnOutOfMemoryError", "-Djava.awt.headless=true", "-Dfile.encoding=UTF-8", "-Dstdout.encoding=UTF-8",
         "-Dstderr.encoding=UTF-8", "-Duser.timezone=UTC", "-Duser.language=en",
         "-Duser.country=US", "-Djava.io.tmpdir=" + temporary, "-Dnet.bytebuddy.experimental=true", "-Dspring.main.banner-mode=off",
         "-Dspring.main.log-startup-info=false", "-Dlogging.level.root=WARN"]
    }

    /// The project's packages, at most two names deep, from its main sources: `src/main/java/com/clinic/web/A.java` → `com.clinic`.
    static func projectPackages(files: [String: String]) -> [String] {
        let root = "src/main/java/"
        let packages = files.keys.compactMap { path -> String? in
            guard path.hasPrefix(root), path.hasSuffix(".java") else { return nil }
            let folders = path.dropFirst(root.count).split(separator: "/").dropLast()
            return folders.isEmpty ? nil : folders.prefix(2).joined(separator: ".")
        }
        return Set(packages).sorted()
    }

    static func jars(in packages: URL) -> [String] {
        let folder = packages.appending(path: "jars", directoryHint: .isDirectory)
        let names = (try? FileManager.default.contentsOfDirectory(atPath: folder.path)) ?? []
        return names.filter { $0.hasSuffix(".jar") }.sorted().map { folder.appending(path: $0).path }
    }

    static func isMockitoCore(_ jar: String) -> Bool {
        let name = URL(fileURLWithPath: jar).lastPathComponent
        return name.hasPrefix("mockito-core-") && name.hasSuffix(".jar")
    }

    /// `src/test/java/com/clinic/BookingTest.java` → `com.clinic.BookingTest`.
    static func javaClass(testFile: String) -> String {
        var name = testFile.hasSuffix(".java") ? String(testFile.dropLast(5)) : testFile
        for root in ["src/test/java/", "src/main/java/"] where name.hasPrefix(root) { name = String(name.dropFirst(root.count)) }
        return name.replacingOccurrences(of: "/", with: ".")
    }

    /// One token of a javac or java @argfile: quoted, with its backslashes and quotes escaped.
    static func argfileLine(_ token: String) -> String {
        "\"" + token.replacingOccurrences(of: "\\", with: "\\\\").replacingOccurrences(of: "\"", with: "\\\"") + "\""
    }

    /// `src/main/java/a/B.java:12: error: cannot find symbol` lines.
    static func javacErrors(_ log: String) -> [AppReport.CompileError] {
        log.split(separator: "\n", omittingEmptySubsequences: true).compactMap { line in
            let text = line.trimmingCharacters(in: .whitespaces)
            guard let range = text.range(of: ": error: ") else { return nil }
            let place = text[..<range.lowerBound]
            guard let colon = place.lastIndex(of: ":"), let number = Int(place[place.index(after: colon)...]) else { return nil }
            let file = String(place[..<colon]).replacingOccurrences(of: "\\", with: "/")
            guard file.hasSuffix(".java") else { return nil }
            return .init(file: file, line: number, message: String(text[range.upperBound...]))
        }
    }

    /// The tests of one JUnit XML report.
    static func junitTests(xml: Data, files: Set<String>) -> [AppReport.TestResult] {
        let reader = JUnitReader()
        let parser = XMLParser(data: xml)
        parser.delegate = reader
        parser.parse()
        return reader.cases.map { item in
            let className = item.className.split(separator: ".").last.map(String.init) ?? item.className
            var name = item.name
            if let paren = name.firstIndex(of: "("), name.hasSuffix(")") { name = String(name[..<paren]) }
            var result = AppReport.TestResult(id: "\(className).\(name)", passed: item.problem == nil, ms: (item.seconds * 1000 * 1000).rounded() / 1000)
            if let problem = item.problem {
                result.message = javaFailureMessage(type: problem.type, message: problem.message, trace: problem.trace)
                if let place = javaPlace(trace: problem.trace, files: files) { (result.file, result.line) = (place.file, place.line) }
            } else if let skipped = item.skipped {
                result.message = skipped.isEmpty ? "Skipped" : "Skipped: \(skipped)"
            }
            let blocks = item.output.filter { !isJUnitHeader($0) }.map { $0.trimmingCharacters(in: .newlines) }.filter { !$0.isEmpty }
            result.output = testOutput(blocks.joined(separator: "\n"), language: .java)
            return result
        }
    }

    /// The block JUnit's XML report writes into every test's output first: `unique-id: [engine:…]` and `display-name: …`.
    static func isJUnitHeader(_ block: String) -> Bool {
        let lines = block.split(whereSeparator: \.isNewline)
        return !lines.isEmpty && lines.allSatisfy { $0.hasPrefix("unique-id: ") || $0.hasPrefix("display-name: ") }
    }

    /// The exception's own message, cut to its first line, and the root cause's when there is one: a Spring context that didn't load
    /// says why only at the end of its chain.
    static func javaFailureMessage(type: String, message: String, trace: String) -> String {
        let first = message.split(separator: "\n", maxSplits: 1, omittingEmptySubsequences: false).first.map(String.init) ?? ""
        let kind = type.split(separator: ".").last.map(String.init) ?? ""
        var text = kind.isEmpty ? first : "\(kind): \(first)"
        if text.count > 500 { text = String(text.prefix(500)) + "…" }
        let causes = trace.split(separator: "\n").compactMap { line -> Substring? in
            let trimmed = line.drop(while: { $0 == " " || $0 == "\t" })
            guard trimmed.hasPrefix("Caused by: "), !trimmed.hasPrefix("Caused by: [CIRCULAR REFERENCE") else { return nil }
            return trimmed.dropFirst("Caused by: ".count)
        }
        if let root = causes.last { text += "\nCaused by: " + root.prefix(1000) }
        return text
    }

    /// The first frame of a Java stack trace in a project file: `at com.clinic.Booking.book(Booking.java:42)`.
    static func javaPlace(trace: String, files: Set<String>) -> (file: String, line: Int)? {
        for line in trace.split(separator: "\n") {
            let text = line.trimmingCharacters(in: .whitespaces)
            guard text.hasPrefix("at "), let open = text.lastIndex(of: "("), text.hasSuffix(")") else { continue }
            let place = text[text.index(after: open)..<text.index(before: text.endIndex)]
            guard let colon = place.lastIndex(of: ":"), let number = Int(place[place.index(after: colon)...]) else { continue }
            let fileName = String(place[..<colon])
            guard fileName.hasSuffix(".java") else { continue }
            // The frame's class names its package: the file is <package path>/<file name> under a source root.
            var method = text.dropFirst(3)[..<open]
            if let slash = method.lastIndex(of: "/") { method = method[method.index(after: slash)...] }
            let className = method.split(separator: ".").dropLast().joined(separator: ".")
            let package = className.split(separator: ".").dropLast().joined(separator: "/")
            let tail = package.isEmpty ? fileName : package + "/" + fileName
            if let file = files.sorted().first(where: { $0 == tail || $0.hasSuffix("/" + tail) }) { return (file, number) }
        }
        return nil
    }

    static func copyContents(of folder: String, into target: String) throws {
        let fm = FileManager.default
        var isFolder: ObjCBool = false
        guard fm.fileExists(atPath: folder, isDirectory: &isFolder), isFolder.boolValue else { return }
        guard let walker = fm.enumerator(atPath: folder) else { return }
        for case let relative as String in walker {
            let source = folder + "/" + relative, destination = target + "/" + relative
            fm.fileExists(atPath: source, isDirectory: &isFolder)
            if isFolder.boolValue {
                try fm.createDirectory(atPath: destination, withIntermediateDirectories: true)
            } else {
                try? fm.removeItem(atPath: destination)
                try fm.copyItem(atPath: source, toPath: destination)
            }
        }
    }

    // MARK: - Python and JavaScript

    private func runPython(tests: [String], in workspace: Workspace) async -> AppReport {
        do {
            try workspace.write(".opengrind/django_runner.py", HarnessFiles.text("apps/django_runner.py"))
        } catch {
            return .unavailable("\(error)")
        }
        let site = packages.appending(path: "site", directoryHint: .isDirectory).path
        let command = Command(
            executable: toolchain.executable,
            arguments: ["-I", "-B", "-X", "utf8", workspace.file(".opengrind/django_runner.py"), workspace.file(".opengrind/report.json"), site]
                + tests.map(Self.pythonLabel),
            environment: ["PYTHONDONTWRITEBYTECODE": "1", "PYTHONIOENCODING": "utf-8", "TZ": "UTC"])
        return await runHarness(command, in: workspace)
    }

    private func runNode(tests: [String], in workspace: Workspace) async -> AppReport {
        do {
            try workspace.write(".opengrind/node_runner.mjs", HarnessFiles.text("apps/node_runner.mjs"))
            try workspace.write(".opengrind/node_reporter.mjs", HarnessFiles.text("apps/node_reporter.mjs"))
            try FileManager.default.createSymbolicLink(
                atPath: workspace.file("node_modules"), withDestinationPath: packages.appending(path: "node_modules").path)
        } catch {
            return .unavailable("\(error)")
        }
        let reporter = URL(fileURLWithPath: workspace.file(".opengrind/node_reporter.mjs")).absoluteString
        let command = Command(
            executable: toolchain.executable,
            arguments: ["--max-old-space-size=\(max(128, stack.limits.memoryMB - 256))", "--test-reporter=" + reporter,
                        "--test-reporter-destination=stdout", workspace.file(".opengrind/node_runner.mjs"),
                        workspace.file(".opengrind/report.json")] + tests,
            environment: ["TZ": "UTC"])
        return await runHarness(command, in: workspace)
    }

    /// `books/tests/test_api.py` → `books.tests.test_api`.
    static func pythonLabel(_ testFile: String) -> String {
        let name = testFile.hasSuffix(".py") ? String(testFile.dropLast(3)) : testFile
        return name.replacingOccurrences(of: "/", with: ".")
    }

    /// Runs one of our runners, which writes `.opengrind/report.json`, and reads it.
    private func runHarness(_ command: Command, in workspace: Workspace) async -> AppReport {
        let (termination, ms) = await supervised(command, in: workspace)
        var report = AppReport(runMs: ms)
        if let text = workspace.read(".opengrind/report.json", limit: 64 << 20),
           let written = try? JSONDecoder().decode(AppHarnessReport.self, from: Data(text.utf8)) {
            report.compiled = written.compiled
            report.compileErrors = written.compileErrors
            report.tests = written.tests.map { test in
                var test = test
                test.output = test.output.flatMap { Self.testOutput($0, language: stack.language) }
                return test
            }
            return finish(report, termination, workspace: workspace, hasResults: true)
        }
        return finish(report, termination, workspace: workspace, hasResults: false)
    }

    // MARK: - Running

    /// Runs the tests' command in the sandbox, with no new process allowed, under the stack's time and memory limits.
    private func supervised(_ command: Command, in workspace: Workspace) async -> (Termination, Double) {
        let started = ContinuousClock.now
        let child: ChildProcess
        do {
            child = try launcher.launch(command, in: workspace, allowProcessCreation: false, cpuSeconds: stack.limits.runMs / 1000 * 2 + 5,
                                        stdout: ".opengrind/run.log", stderr: nil)
        } catch {
            try? workspace.write(".opengrind/run.log", "\(error)")
            return (.finished(.exited(127)), 0)
        }
        let watch = Watch(deadline: .now + .milliseconds(stack.limits.runMs), memoryLimit: UInt64(stack.limits.memoryMB) << 20,
                          outputFiles: [workspace.file(".opengrind/run.log")], outputLimit: configuration.outputLimitTotalBytes,
                          pollInterval: .milliseconds(20))
        let termination = await supervise(child, watch)
        return (termination, Self.milliseconds(since: started))
    }

    /// The report with how the run ended. A run that wrote its results finished, whatever its exit code (a failing test is exit 1).
    private func finish(_ report: AppReport, _ termination: Termination, workspace: Workspace, hasResults: Bool) -> AppReport {
        var report = report
        report.output = Self.runOutput(workspace.read(".opengrind/run.log", limit: 4 << 20) ?? "", language: stack.language)
        if case .finished = termination, hasResults { return report }
        let log = workspace.tail(".opengrind/run.log", limit: Self.messageLimit)
        var ended = Self.ending(termination, log: log, limits: stack.limits, what: Self.testing)
        ended.compiled = report.compiled
        ended.compileErrors = report.compileErrors
        ended.tests = report.tests
        ended.compileMs = report.compileMs
        ended.runMs = report.runMs
        ended.output = report.output
        return ended
    }

    // MARK: - Output

    /// One test's output as the room shows it: without the runtime's noise, cut at `testOutputLines` lines or `testOutputBytes`.
    static func testOutput(_ text: String, language: CodeLanguage) -> String? {
        cut(withoutNoise(text, language: language), lines: testOutputLines, bytes: testOutputBytes)
    }

    /// The run's whole output as the room's console shows it, cut at `runOutputLines` lines or `runOutputBytes`.
    static func runOutput(_ log: String, language: CodeLanguage) -> String? {
        cut(withoutNoise(log, language: language), lines: runOutputLines, bytes: runOutputBytes)
    }

    /// `text` without the lines the runtime and the framework print on their own, which aren't the code's: the JVM's warnings
    /// about how the libraries use it, Spring's test set-up before its logging is configured, JUnit's closing summary (the room
    /// lists the results), Django's note that its checks found nothing, and Node's notes on experimental features. MockMvc's dump of a
    /// failed request becomes one line.
    static func withoutNoise(_ text: String, language: CodeLanguage) -> String {
        var lines = text.replacingOccurrences(of: "\r\n", with: "\n").split(separator: "\n", omittingEmptySubsequences: false)
        switch language {
        case .java:
            if let end = lines.lastIndex(where: { $0.hasPrefix("Test run finished after ") }) {
                let failures = lines[..<end].lastIndex { $0.hasPrefix("Failures (") && $0.hasSuffix("):") }
                lines = Array(lines[..<(failures ?? end)])
            }
            lines.removeAll { line in
                (line.hasPrefix("OpenJDK ") || line.hasPrefix("Java HotSpot(TM) ")) && line.contains(" VM warning: ")
                    || line.hasPrefix("WARNING: ") && javaWarnings.contains { line.contains($0) }
                    || isSpringSetUp(line)
            }
            lines = collapsingMockMvc(lines)
        case .python:
            lines.removeAll { $0.hasPrefix("System check identified no issues (") }
        case .javascript:
            var afterWarning = false
            lines.removeAll { line in
                let warning = line.hasPrefix("(node:") && line.contains(") ExperimentalWarning: ")
                defer { afterWarning = warning }
                return warning || afterWarning && line.hasPrefix("(Use `node --trace-warnings")
            }
        default:
            break
        }
        return lines.joined(separator: "\n")
    }

    /// What the JVM's own warnings are about: a library reaching into the JDK, an agent, native access.
    static let javaWarnings = ["sun.misc.Unsafe", "final field", "Final field", "final-field", "Java agent", "-javaagent",
                               "EnableDynamicAgentLoading", "serviceability tool", "native access", "--enable-native-access",
                               "Restricted methods", "restricted method", "Please consider reporting this to the maintainers"]

    /// Spring's test set-up logging before Spring Boot configures logging: `12:00:01.234 [main] INFO org.springframework…`, any
    /// thread name (`[Test worker]`).
    static func isSpringSetUp(_ line: Substring) -> Bool {
        let text = String(line)
        return springSetUp.firstMatch(in: text, range: NSRange(text.startIndex..., in: text)) != nil
    }

    static let springSetUp = try! NSRegularExpression(pattern: #"^\d\d:\d\d:\d\d\.\d{3} \[[^\]]*\] (TRACE|DEBUG|INFO) org\.springframework\."#)

    /// MockMvc's dump of a failed request (Spring prints it on a failure when the test class has `@AutoConfigureMockMvc`), from
    /// `MockHttpServletRequest:` to the response's `Cookies = […]`, as one line with the response's status and body: the rest is
    /// pages of the framework's fields.
    static func collapsingMockMvc(_ lines: [Substring]) -> [Substring] {
        var out: [Substring] = []
        var inDump = false, inResponse = false
        var status = "", body = ""
        for line in lines {
            let text = line.trimmingCharacters(in: .whitespaces)
            if text == "MockHttpServletRequest:" {
                if inDump { out.append(Substring(mockMvcLine(status: status, body: body))) }
                (inDump, inResponse, status, body) = (true, false, "", "")
                continue
            }
            guard inDump else { out.append(line); continue }
            if text == "MockHttpServletResponse:" { inResponse = true; continue }
            guard inResponse else { continue }
            if text.hasPrefix("Status = ") {
                status = String(text.dropFirst("Status = ".count))
            } else if text.hasPrefix("Body = ") {
                body = String(text.dropFirst("Body = ".count))
            } else if text.hasPrefix("Cookies = ") {
                out.append(Substring(mockMvcLine(status: status, body: body)))
                (inDump, inResponse) = (false, false)
            }
        }
        if inDump { out.append(Substring(mockMvcLine(status: status, body: body))) }
        return out
    }

    /// `MockMvc response: status 400, body {"error":"…"}`, the body cut at 300 characters.
    static func mockMvcLine(status: String, body: String) -> String {
        var line = "MockMvc response: status " + (status.isEmpty ? "?" : status)
        if !body.isEmpty { line += ", body " + (body.count > 300 ? String(body.prefix(300)) + "…" : body) }
        return line
    }

    /// `text` without blank lines at either end, kept to `lines` lines and `bytes` UTF-8 bytes, with a last line saying how many
    /// lines were cut; nil when nothing is left.
    static func cut(_ text: String, lines maxLines: Int, bytes maxBytes: Int) -> String? {
        var all = text.split(separator: "\n", omittingEmptySubsequences: false).map { $0.hasSuffix("\r") ? String($0.dropLast()) : String($0) }
        while let first = all.first, first.allSatisfy(\.isWhitespace) { all.removeFirst() }
        while let last = all.last, last.allSatisfy(\.isWhitespace) { all.removeLast() }
        guard !all.isEmpty else { return nil }
        var kept: [String] = []
        var bytes = 0
        var partial = false
        for line in all {
            guard kept.count < maxLines else { break }
            let size = line.utf8.count + 1
            if bytes + size > maxBytes {
                // The start of a long line, to a character's edge.
                var part = ""
                for character in line {
                    if bytes + part.utf8.count + character.utf8.count + 1 > maxBytes { break }
                    part.append(character)
                }
                if !part.isEmpty { kept.append(part + "…"); partial = true }
                break
            }
            kept.append(line)
            bytes += size
        }
        let left = all.count - kept.count + (partial ? 1 : 0)
        let out = kept.joined(separator: "\n")
        return left == 0 ? out : out + "\n[… \(left) more \(left == 1 ? "line" : "lines") not shown]"
    }

    /// A run that didn't write its results: why, from how it was stopped and the end of what it printed.
    static let compiling = "The compile", testing = "The tests"

    static func ending(_ termination: Termination, log: String, limits: Stack.Limits, what: String) -> AppReport {
        let output = log.trimmingCharacters(in: .whitespacesAndNewlines)
        let outOfMemory = output.contains("java.lang.OutOfMemoryError") || output.contains("heap out of memory") || output.contains("MemoryError")
        switch termination {
        case .killed(.timeout):
            let limit = RunJob.format(.milliseconds(what == Self.compiling ? limits.compileMs : limits.runMs))
            return AppReport(outcome: .timedOut, message: "Stopped: \(what.lowercased()) took longer than \(limit).")
        case .killed(.memory(let bytes)):
            return AppReport(outcome: .outOfMemory, message: "Stopped: \(what.lowercased()) used \(bytes >> 20) MB, over the limit of \(limits.memoryMB) MB.")
        case .killed(.output):
            return AppReport(outcome: .crashed, message: "Stopped: \(what.lowercased()) printed more than the output limit.")
        case .killed(.cancelled):
            return AppReport(outcome: .crashed, message: "cancelled")
        case .finished where outOfMemory:
            return AppReport(outcome: .outOfMemory, message: "Ran out of memory (limit \(limits.memoryMB) MB).\n" + output)
        case .finished(let exit):
            return AppReport(outcome: .crashed, message: "\(what) stopped before reporting (\(exit)).\n" + output)
        }
    }

    static func milliseconds(since start: ContinuousClock.Instant) -> Double {
        let elapsed = ContinuousClock.now - start
        return (Double(elapsed.components.seconds) * 1000 + Double(elapsed.components.attoseconds) / 1e15).rounded()
    }
}

/// Reads JUnit's XML report: each `testcase`, with its `failure` or `error`, `skipped`, and the `system-out` and `system-err` blocks
/// that hold what it printed.
private final class JUnitReader: NSObject, XMLParserDelegate {
    struct Problem { var type: String; var message: String; var trace: String }
    struct Case {
        var className: String; var name: String; var seconds: Double; var problem: Problem?; var skipped: String?
        var output: [String] = []
    }

    var cases: [Case] = []
    private var current: Case?
    private var problem: Problem?
    private var printed: String?

    func parser(_ parser: XMLParser, didStartElement name: String, namespaceURI: String?, qualifiedName: String?,
                attributes: [String: String] = [:]) {
        switch name {
        case "testcase":
            current = Case(className: attributes["classname"] ?? "", name: attributes["name"] ?? "", seconds: Double(attributes["time"] ?? "") ?? 0)
        case "failure", "error":
            if current != nil, current?.problem == nil { problem = Problem(type: attributes["type"] ?? "", message: attributes["message"] ?? "", trace: "") }
        case "skipped":
            current?.skipped = attributes["message"] ?? ""
        case "system-out", "system-err":
            if current != nil { printed = "" }
        default:
            break
        }
    }

    func parser(_ parser: XMLParser, foundCharacters string: String) {
        problem?.trace += string
        printed? += string
    }

    func parser(_ parser: XMLParser, foundCDATA CDATABlock: Data) {
        let text = String(decoding: CDATABlock, as: UTF8.self)
        problem?.trace += text
        printed? += text
    }

    func parser(_ parser: XMLParser, didEndElement name: String, namespaceURI: String?, qualifiedName: String?) {
        switch name {
        case "failure", "error":
            if let problem { current?.problem = problem }
            problem = nil
        case "system-out", "system-err":
            if let printed { current?.output.append(printed) }
            printed = nil
        case "testcase":
            if let current { cases.append(current) }
            current = nil
        default:
            break
        }
    }
}
