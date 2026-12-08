import Foundation

/// An app task's run read the way the room reads a project's: the files and test files a run sends to the framework, the
/// framework's report turned into one result per test of the question, and what the room's output lists.
public enum CodebaseAppRun {
    /// The ending of a language's test files: `jobs/verify/apps.py` passes the same files to a run.
    public static func testSuffix(_ language: CodeLanguage) -> String {
        switch language {
        case .java: ".java"
        case .python: ".py"
        default: ".js"
        }
    }

    /// A test's id from its name in any framework, so the three agree: createsANote, test_creates_a_note and 'creates a note' are all
    /// creates-a-note. The same rule as `jobs/verify/apps.py`'s `test_id`.
    public static func testID(_ name: String) -> String {
        var text = name.hasPrefix("test_") ? String(name.dropFirst(5)) : name
        text = replace(text, "([a-z])([A-Z])", "$1 $2")
        text = replace(text, "([A-Z])([A-Z][a-z])", "$1 $2")
        text = replace(text, "([A-Za-z])([0-9])|([0-9])([A-Za-z])", "$1$3 $2$4")
        return text.split(whereSeparator: { !($0.isASCII && ($0.isLetter || $0.isNumber)) }).map { $0.lowercased() }.joined(separator: "-")
    }

    /// The id of a test the report names: JUnit and Django name a test `Class.method`, the node runner by its title.
    public static func testID(reported name: String, language: CodeLanguage) -> String {
        guard language != .javascript, let dot = name.lastIndex(of: ".") else { return testID(name) }
        return testID(String(name[name.index(after: dot)...]))
    }

    private static func replace(_ text: String, _ pattern: String, _ template: String) -> String {
        let regex = try! NSRegularExpression(pattern: pattern)
        return regex.stringByReplacingMatches(in: text, range: NSRange(text.startIndex..., in: text), withTemplate: template)
    }

    /// What a run sends: the project as it is now with the visible test files as the task gave them (the candidate can't change
    /// them), the framework's hidden test files when `hidden`, and the test files to run among them.
    public static func files(
        project: BuildProject, start: BuildProject?, framework: CodebaseFramework, hidden: CodebaseHiddenFiles?
    ) -> (files: [String: String], tests: [String]) {
        var files = project.files
        for path in framework.readOnly { if let text = start?.files[path] { files[path] = text } }
        let suffix = testSuffix(framework.language)
        var tests = framework.readOnly.filter { $0.hasSuffix(suffix) && files[$0] != nil }
        for (path, text) in hidden?.files[framework.id] ?? [:] {
            files[path] = text
            if path.hasSuffix(suffix) { tests.append(path) }
        }
        return (files, tests.sorted())
    }

    /// One result per test of `tests`, in their order, from the framework's report. A test the report doesn't name didn't run, or
    /// was stopped with the run: timed out, out of memory or crashed.
    public static func result(_ report: AppReport, tests: [TestCase], language: CodeLanguage) -> RunResult {
        let reported = byID(report, language: language)
        let compileError = report.outcome == .finished && (!report.compiled || !report.compileErrors.isEmpty)
        let status: RunResult.Status
        switch report.outcome {
        case .unavailable: status = .unavailable
        case .timedOut: status = .timeout
        case .outOfMemory: status = .memoryLimit
        case .crashed: status = .runtimeError
        case .finished:
            let ran = tests.allSatisfy { reported[$0.id]?.passed == true }
            status = compileError ? .compileError : ran ? .passed : .failed
        }
        let stopped: CaseResult.Outcome = switch report.outcome {
        case .timedOut: .timeout
        case .outOfMemory: .memoryLimit
        case .crashed: .error
        default: .notRun
        }
        let cases = tests.map { test -> CaseResult in
            guard !compileError, let found = reported[test.id] else {
                return CaseResult(testID: test.id, passed: false, visible: test.visible, args: [], expected: .null, actual: nil,
                                  error: compileError ? nil : report.message, outcome: compileError ? .notRun : stopped)
            }
            return CaseResult(testID: test.id, passed: found.passed, visible: test.visible, args: [], expected: .null, actual: nil,
                              error: found.passed ? nil : found.message, timeMs: found.ms, outcome: found.passed ? .passed : .wrong)
        }
        return RunResult(status: status, language: language, cases: cases, message: message(report), wallTimeMs: report.compileMs + report.runMs)
    }

    /// A run that held hidden tests, as the room may show it: what stopped it says only its first line, since the rest is the end
    /// of the run's output, which can hold a hidden test's request, response or data.
    public static func withHiddenTests(_ report: AppReport) -> AppReport {
        var report = report
        report.message = report.message.map { String($0.split(separator: "\n", maxSplits: 1, omittingEmptySubsequences: false).first ?? "") }
        return report
    }

    /// The report's tests by their ids; the first of two with one id counts.
    static func byID(_ report: AppReport, language: CodeLanguage) -> [String: AppReport.TestResult] {
        var tests: [String: AppReport.TestResult] = [:]
        for test in report.tests {
            let id = testID(reported: test.id, language: language)
            if tests[id] == nil { tests[id] = test }
        }
        return tests
    }

    /// The run's own message: the compile errors as `file:line: message`, or what stopped it.
    static func message(_ report: AppReport) -> String? {
        if !report.compileErrors.isEmpty { return report.compileErrors.map(place).joined(separator: "\n") }
        return report.message
    }

    static func place(_ error: AppReport.CompileError) -> String {
        error.file.isEmpty ? error.message : "\(error.file):\(error.line): \(error.message)"
    }

    /// The first line of a run's output: "2 of 3 tests failed", "Didn't compile", "Timed out".
    public static func headline(_ status: RunResult.Status, passed: Int, of total: Int) -> String {
        switch status {
        case .passed: return total == 1 ? "The test passed" : "All \(total) tests passed"
        case .compileError: return "Didn't compile"
        case .timeout: return "Timed out"
        case .memoryLimit: return "Ran out of memory"
        case .runtimeError: return "Stopped before the tests finished"
        case .unavailable, .internalError: return "Couldn't run"
        case .failed: return "\(total - passed) of \(total) tests failed"
        }
    }

    /// One line of the room's output after a run.
    public struct Line: Sendable, Hashable {
        public enum Kind: String, Sendable, Hashable { case compile, stopped, failed, passed }
        public var kind: Kind
        /// The test's id, the compile error's `file:line: message`, or what stopped the run.
        public var title: String
        /// Why the test failed.
        public var message: String?
        /// `file:line` the failure points at.
        public var place: String?
        /// What the code printed or logged while the test ran.
        public var output: String?

        /// Public, as the C# record's own constructor is, so a failing test's Ask can be tested from outside the module.
        public init(kind: Kind, title: String, message: String? = nil, place: String? = nil, output: String? = nil) {
            self.kind = kind; self.title = title; self.message = message; self.place = place; self.output = output
        }
    }

    /// What the room lists after a run of `tests`: the compile errors, then what stopped the run, then the failing tests, each
    /// with its message and place, then the passing ones. Only the tests given are named, so a hidden test never is.
    public static func output(_ report: AppReport, tests: [TestCase], language: CodeLanguage) -> [Line] {
        var lines = report.compileErrors.map { Line(kind: .compile, title: place($0)) }
        if report.outcome != .finished || (lines.isEmpty && !report.compiled), let message = report.message, !message.isEmpty {
            lines.append(Line(kind: .stopped, title: message))
        }
        let found = byID(report, language: language)
        var failed: [Line] = [], passed: [Line] = []
        for test in tests {
            guard let result = found[test.id] else { continue }
            if result.passed {
                passed.append(Line(kind: .passed, title: test.id, output: result.output))
            } else {
                let place = result.file.map { file in result.line.map { "\(file):\($0)" } ?? file }
                failed.append(Line(kind: .failed, title: test.id, message: result.message, place: place, output: result.output))
            }
        }
        return lines + failed + passed
    }

    /// The run's whole output, as a terminal shows it, for the room's Console. Nil when the run printed nothing, and for a run
    /// that held hidden tests: what one of them printed could carry its input, and its output can't be told from the rest.
    public static func console(_ report: AppReport, tests: [TestCase]) -> String? {
        guard tests.allSatisfy(\.visible), let output = report.output, !output.isEmpty else { return nil }
        return output
    }
}
