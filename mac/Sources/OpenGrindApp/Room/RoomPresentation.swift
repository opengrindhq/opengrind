import Foundation
import OpenGrindCore
import OpenGrindDossier

/// The interview clock's colour: amber at 10 minutes left, red at 5.
enum ClockTone: Equatable {
    case normal, warning, critical

    static let warningAt: TimeInterval = 10 * 60
    static let criticalAt: TimeInterval = 5 * 60

    init(remaining: TimeInterval) {
        if remaining <= Self.criticalAt {
            self = .critical
        } else if remaining <= Self.warningAt {
            self = .warning
        } else {
            self = .normal
        }
    }
}

/// The live caption under the interviewer's tile.
enum Captions {
    /// How long a finished line stays up, in interview seconds. Long enough to finish reading a
    /// two-sentence line, short enough that a stale caption doesn't sit there while the
    /// candidate talks.
    static let linger: TimeInterval = 6

    /// The transcript's lines with text. The line the interviewer's caption shows lives there while it is up, so it isn't said twice.
    static func transcript(_ transcript: [TranscriptEntry], caption: TranscriptEntry?) -> [TranscriptEntry] {
        let lines = transcript.filter { !$0.text.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty }
        // Not only the last line: a test run can land after it while the caption is still up.
        guard let caption, let index = lines.lastIndex(of: caption) else { return lines }
        var without = lines
        without.remove(at: index)
        return without
    }

    /// The interviewer line to caption now, or nil.
    ///
    /// The latest interviewer line, while it is being spoken (it grows as it streams), and for
    /// `linger` seconds after it ends. Once the candidate has said something after it, it is
    /// cleared: a caption of the previous question while they answer would be noise. `lingers` false (replies that are read, not
    /// heard) keeps it up until then, as nobody can say how long a person takes to read.
    static func current(
        transcript: [TranscriptEntry], interviewer: InterviewerState, elapsed: TimeInterval, lingers: Bool = true
    ) -> TranscriptEntry? {
        guard let index = transcript.lastIndex(where: { $0.speaker == .interviewer }) else { return nil }
        let line = transcript[index]
        guard !line.text.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty else { return nil }
        if transcript[(index + 1)...].contains(where: { $0.speaker == .candidate }) { return nil }
        if interviewer == .speaking { return line }
        guard lingers, let end = line.end else { return line }
        return elapsed - end <= linger ? line : nil
    }
}

/// A test run as the results strip shows it.
struct RunSummary: Equatable {
    enum Tone: Equatable { case success, failure, neutral }

    var headline: String
    /// The results panel's big word for the run: "Accepted", "Wrong answer", "Runtime error".
    var verdict: String
    /// A line under the verdict, when the room has one: a Build room's stage that just opened, classic's "Not part of the verdict."
    var note: String?
    var tone: Tone
    /// Tests that passed, of the ones that ran: the verdict's "16 of 19 tests".
    var passed: Int
    var total: Int
    /// Example tests the candidate can see, in run order.
    var visible: [CaseResult]
    var hiddenPassed: Int
    var hiddenTotal: Int
    /// Compiler output, a runtime error or the runner's message.
    var message: String?
    /// Pass or fail per hidden test, in run order: the strip's ticks. Never itemised further.
    var hiddenTicks: [Bool]
    /// The first failing visible test, else the first failing hidden one, for the
    /// input / expected / got line.
    var firstFailure: CaseResult?
    /// "prices = [10, 9, 6, 4, 1]": the failing case's arguments, named after the signature's
    /// parameters when they line up.
    var failureInput: String?
    /// Each visible test's arguments, one per line ("prices = [10, 9, 6]"), in the order of `visible`.
    var exampleInputs: [[String]]
    /// The first failure's arguments, one per line.
    var failureInputLines: [String]?
    var wallTimeMs: Double
    /// What the code printed: the examples and the first failure, never a hidden test that passed.
    var printed: [Printed]

    struct Printed: Equatable {
        /// "Example 2" or "Hidden test".
        var label: String
        var text: String
    }

    init(_ result: RunResult, signature: Signature? = nil) {
        // A run that never reached the tests (`Status.ranTests`) shows no rows and no ticks.
        let cases = result.testedCases
        visible = cases.filter(\.visible)
        let hidden = cases.filter { !$0.visible }
        hiddenPassed = hidden.filter(\.passed).count
        hiddenTotal = hidden.count
        hiddenTicks = hidden.map(\.passed)
        message = result.message.flatMap { $0.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty ? nil : $0 }
        wallTimeMs = result.wallTimeMs
        let shownExamples = visible
        printed = result.casesWithPrints.map { testCase in
            let number = shownExamples.firstIndex(of: testCase).map { $0 + 1 }
            return Printed(label: number.map { "Example \($0)" } ?? "Hidden test",
                           text: testCase.stdout.trimmingCharacters(in: .whitespacesAndNewlines))
        }
        firstFailure = result.shownFailure
        failureInput = firstFailure.map { Self.input(of: $0, signature: signature) }
        failureInputLines = firstFailure.map { Self.inputLines(of: $0, signature: signature) }
        exampleInputs = visible.map { Self.inputLines(of: $0, signature: signature) }
        let total = cases.count
        self.total = total
        passed = result.passedCount
        switch result.status {
        case .passed:
            headline = total == 1 ? "The test passed" : "All \(total) tests passed"
            verdict = "Accepted"
            tone = .success
        case .failed:
            headline = "\(result.passedCount) of \(Format.count(total, "test")) passed"
            verdict = Self.verdict(failing: cases.first(where: \.ranAndFailed))
            tone = .failure
        case .compileError:
            headline = RunWording(result).headline
            verdict = headline
            tone = .failure
        case .runtimeError:
            headline = total > 0 ? "Runtime error (\(result.passedCount) of \(total) passed)" : "Runtime error"
            verdict = "Runtime error"
            tone = .failure
        case .timeout:
            headline = "Timed out after \(Format.latency(result.wallTimeMs / 1000))"
            verdict = "Time limit exceeded"
            tone = .failure
        case .memoryLimit:
            headline = "Memory limit exceeded"
            verdict = headline
            tone = .failure
        case .unavailable:
            headline = "Can't run \(result.language.displayName) here"
            verdict = headline
            tone = .neutral
        case .internalError:
            headline = "The runner failed"
            verdict = headline
            tone = .neutral
        }
    }

    /// A failed run's word, from how its first failing test ended: one that raised is a runtime error, one that ran too long a time
    /// limit, and so on; else a wrong answer.
    static func verdict(failing test: CaseResult?) -> String {
        switch test?.status {
        case .error?: "Runtime error"
        case .timeout?: "Time limit exceeded"
        case .memoryLimit?: "Memory limit exceeded"
        case .outputLimit?: "Output limit exceeded"
        default: "Wrong answer"
        }
    }

    /// "16 of 19 tests", nil for a run that never reached its tests.
    var counts: String? { total == 0 ? nil : "\(passed) of \(Format.count(total, "test"))" }

    var hiddenSummary: String? {
        hiddenTotal == 0 ? nil : "Hidden tests: \(hiddenPassed) of \(hiddenTotal) passed"
    }

    var visiblePassed: Int { visible.filter(\.passed).count }

    /// "Examples 2/2", nil without visible tests.
    var examplesCount: String? { visible.isEmpty ? nil : "Examples \(visiblePassed)/\(visible.count)" }

    /// "Hidden 22/22", nil without hidden tests.
    var hiddenCount: String? { hiddenTotal == 0 ? nil : "Hidden \(hiddenPassed)/\(hiddenTotal)" }

    /// Every test that ran passed: the panel says so plainly, with nothing left open to check.
    var allPassed: Bool { tone == .success && total > 0 && passed == total }

    /// Tests that ran and didn't pass.
    var remaining: Int { max(0, total - passed) }

    /// "All 19 tests passed", "The test passed"; nil unless every test passed.
    var passedLine: String? { allPassed ? (total == 1 ? "The test passed" : "All \(total) tests passed") : nil }

    /// "16 of 19 passed", nil for a run that never reached its tests.
    var passedOfTotal: String? { total == 0 ? nil : "\(passed) of \(total) passed" }

    /// "3 remain", "1 remains"; nil when none does.
    var remainLine: String? { Self.remainWords(remaining) }

    /// "3 remain", "1 remains", nil for none: every room's words for the tests still failing.
    static func remainWords(_ remaining: Int) -> String? {
        remaining <= 0 ? nil : remaining == 1 ? "1 remains" : "\(remaining.formatted()) remain"
    }

    /// "19/19" on the Result tab, so a folded panel still says it; nil without tests, or for a run that is no verdict (a classic Build
    /// question's).
    var tabCount: String? { total == 0 || tone == .neutral ? nil : "\(passed)/\(total)" }

    /// The arguments of one case as the candidate would write them; a node given by position shows bare,
    /// `p = root[3]`, as the statement shows it.
    static func input(of result: CaseResult, signature: Signature?) -> String {
        inputLines(of: result, signature: signature).joined(separator: ", ")
    }

    /// The same arguments, one to a line, as the results panel lists them.
    static func inputLines(of result: CaseResult, signature: Signature?) -> [String] {
        let values = result.args.map { DossierInvariants.isNodeReference($0) ? $0.stringValue ?? "" : $0.compactText }
        if case .function(let function)? = signature, function.params.count == values.count {
            return zip(function.params, values).map { "\($0.name) = \($1)" }
        }
        return values
    }

    /// The same arguments as named fields, as the results panel's boxes show them: "nums" over its value. A field has no name when
    /// the signature doesn't line up (a class question's two lists are named for what they hold).
    static func inputFields(of args: [JSONValue], signature: Signature?) -> [CaseField] {
        let values = args.map { DossierInvariants.isNodeReference($0) ? $0.stringValue ?? "" : $0.compactText }
        switch signature {
        case .function(let function)? where function.params.count == values.count:
            return zip(function.params, values).map { CaseField(name: $0.name, value: $1) }
        case .design? where values.count == 2:
            return [CaseField(name: CustomTests.operationsField, value: values[0]), CaseField(name: CustomTests.argumentsField, value: values[1])]
        default:
            return values.map { CaseField(name: nil, value: $0) }
        }
    }
}

/// One bar of the debug drawer's latency waterfall.
struct LatencyBar: Equatable, Identifiable {
    var name: String
    /// Seconds from the first recorded point (the candidate going quiet, usually).
    var start: TimeInterval
    var duration: TimeInterval
    var id: String { name }

    /// `TurnLatency.stages` are durations between consecutive recorded points; laid end to end
    /// they make the waterfall.
    static func bars(for turn: TurnLatency) -> [LatencyBar] {
        var offset: TimeInterval = 0
        return turn.stages.map { stage in
            defer { offset += max(0, stage.seconds) }
            return LatencyBar(name: stage.name, start: offset, duration: max(0, stage.seconds))
        }
    }
}
