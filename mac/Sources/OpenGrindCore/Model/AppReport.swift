import Foundation

/// What one run of an Apps question's tests found: whether the project compiled (and where it didn't), each test's outcome, and how
/// the run ended. Java, Python and JavaScript runs all come back in this one shape; the Django and Node runners in
/// `shared/harness/apps` write its first three fields, each test with what it printed.
public struct AppReport: Codable, Sendable, Hashable {
    public enum Outcome: String, Codable, Sendable {
        /// The tests ran to the end (passing or not).
        case finished
        case timedOut
        case outOfMemory
        /// The runtime stopped before writing its results: a crash, an exit from the code, too much output.
        case crashed
        /// Nothing ran: the runtime is missing or too old, the packages couldn't be fetched, the project broke a rule.
        case unavailable
    }

    public struct CompileError: Codable, Sendable, Hashable {
        /// The project file, relative to the project ("" when no file is named).
        public var file: String
        public var line: Int
        public var message: String

        public init(file: String, line: Int, message: String) {
            self.file = file; self.line = line; self.message = message
        }
    }

    public struct TestResult: Codable, Sendable, Hashable {
        /// `Class.method` for JUnit and Django, `suite > test` for node:test.
        public var id: String
        public var passed: Bool
        /// Why it failed (the assertion's or the exception's message), or why it was skipped.
        public var message: String?
        /// The innermost place in the project the failure points at.
        public var file: String?
        public var line: Int?
        public var ms: Double
        /// What the code printed or logged while this test ran (stdout and stderr), cut to a few hundred lines; nil when nothing.
        public var output: String?

        public init(id: String, passed: Bool, message: String? = nil, file: String? = nil, line: Int? = nil, ms: Double = 0,
                    output: String? = nil) {
            self.id = id; self.passed = passed; self.message = message; self.file = file; self.line = line; self.ms = ms
            self.output = output
        }
    }

    public var compiled: Bool
    public var compileErrors: [CompileError]
    public var tests: [TestResult]
    public var outcome: Outcome
    /// What went wrong with the run itself, in plain words (with the end of the runtime's output for a crash).
    public var message: String?
    public var compileMs: Double
    public var runMs: Double
    /// The whole run's output as a terminal shows it, every test's included, with the runtime's and the framework's own start-up
    /// noise left out and cut when long; nil when the tests printed nothing. A report from before it was kept has none.
    public var output: String?

    public init(compiled: Bool = false, compileErrors: [CompileError] = [], tests: [TestResult] = [], outcome: Outcome = .finished,
                message: String? = nil, compileMs: Double = 0, runMs: Double = 0, output: String? = nil) {
        self.compiled = compiled; self.compileErrors = compileErrors; self.tests = tests; self.outcome = outcome
        self.message = message; self.compileMs = compileMs; self.runMs = runMs; self.output = output
    }

    /// Every test ran and passed.
    public var passed: Bool { outcome == .finished && compiled && !tests.isEmpty && tests.allSatisfy(\.passed) }

    public static func unavailable(_ message: String) -> AppReport {
        AppReport(outcome: .unavailable, message: message)
    }
}
