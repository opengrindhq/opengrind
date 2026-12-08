import Foundation

// MARK: - Run recorder

/// One run to record: code on one input, written down as a trace (formats/trace.schema.json).
public struct RunRecordRequest: Sendable, Hashable {
    /// The code that ran: the learner's last code run for `yours`, else an approach's or a wrong idea's Python.
    public var code: String
    /// The language `code` is written in. A question's own solutions are recorded in Python; the learner's code in theirs.
    public var language: CodeLanguage
    /// `yours`, or the id of an approach or a wrong idea.
    public var solution: String
    /// A test's id, or `given` for values the learner said.
    public var test: String
    /// One value for each parameter, as the tests store them.
    public var args: [JSONValue]
    /// Keep a trace that ends at an error instead of refusing it (the learner's run, formats/figure.json steps.stops).
    public var stops: Bool

    public init(code: String, language: CodeLanguage = .python, solution: String, test: String, args: [JSONValue], stops: Bool) {
        self.code = code
        self.language = language
        self.solution = solution
        self.test = test
        self.args = args
        self.stops = stops
    }
}

/// What one request gave.
public enum RunRecordOutcome: Sendable, Hashable {
    /// The trace, and the answer as the harness encoded it; no answer when the run stopped at an error.
    case recorded(trace: JSONValue, actual: JSONValue?)
    /// No trace. `code` is a key of formats/sheet.json `yours.reasons` (the recorder's own codes, or `ranOut` when the
    /// process ended before it answered); `why` is the recorder's words, for logs only.
    case refused(code: String, why: String)
}

/// Records runs for the board, beside the code runner. The app's recorder runs the harness's recorder.py with the Python 3
/// the runner found, under the runner's sandbox.
public protocol RunRecorder: Sendable {
    /// Whether this Mac has a Python 3 the recorder can run: the question's own solutions are recorded in Python, so a session
    /// records only when this is true.
    func canRecord() async -> Bool
    /// Whether this Mac can record code in `language`, the learner's own code in it among them.
    func canRecord(_ language: CodeLanguage) async -> Bool
    /// Records every request, in order, with the dossier's signature: one process for the requests of each language. Never
    /// throws: a failure is a refusal, one outcome for each request.
    func record(_ requests: [RunRecordRequest], dossier: ProblemDossier) async -> [RunRecordOutcome]
    /// Whether the question's compare mode accepts `actual` for `expected` on these arguments, as the runner judges a test
    /// (`formats/cues.json` reading.record; the given answer of `formats/figure.json` engine.try). The default compares the two
    /// as JSON values alone; the app's recorder uses the runner's comparator, custom checkers included.
    func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], dossier: ProblemDossier) async -> Bool
}

extension RunRecorder {
    public func canRecord(_ language: CodeLanguage) async -> Bool {
        language == .python ? await canRecord() : false
    }

    public func accepts(_ actual: JSONValue, expected: JSONValue, args: [JSONValue], dossier: ProblemDossier) async -> Bool {
        actual == expected
    }
}
