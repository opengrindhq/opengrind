import Foundation

/// One failing test as a quiet check or the fact sheet reports it: abbreviated, so a large hidden
/// input can't swell the thinker's state or the report's input.
public struct FailedCase: Codable, Sendable, Hashable {
    public var testID: String
    public var visible: Bool
    /// A Build question's stage for this test.
    public var stage: String?
    /// The arguments, abbreviated and joined.
    public var input: String
    public var expected: String
    /// What the code returned, else its error, else "nothing".
    public var got: String
    /// How big the input is, by its type (`ValueShape.measure`; a call sequence: the calls up to
    /// the first that differs): the smallest failing input is the easiest to reason about and to
    /// ask about aloud. A quiet check saved before 13 Nov holds the input's size in bytes instead;
    /// sizes are only ever compared within one file.
    public var size: Int

    public init(testID: String, visible: Bool, stage: String?, input: String, expected: String, got: String, size: Int) {
        self.testID = testID; self.visible = visible; self.stage = stage; self.input = input
        self.expected = expected; self.got = got; self.size = size
    }

    /// Rendered and sized by type (`CaseText`).
    init(_ c: CaseResult, stage: String?, text: CaseText) {
        let r = text.render(c)
        self.init(testID: c.testID, visible: c.visible, stage: stage, input: r.input, expected: r.expected, got: r.got, size: r.size)
    }
}

/// A run's result in brief: what passed, what failed and the smallest failing inputs. Built from
/// a quiet check or from one of the candidate's own runs, so the fact sheet reads both alike.
public struct RunBrief: Codable, Sendable, Hashable {
    public var status: RunResult.Status
    public var passed: Int
    public var total: Int
    public var passingIDs: [String]
    public var failingIDs: [String]
    /// Tests the runner skipped after a timeout or a kill: neither passing nor failing.
    public var notRunIDs: [String]
    /// At most `maxFailing`, smallest input first, ties in test order.
    public var failing: [FailedCase]
    /// The compiler's output or a top-level error, cut to `maxMessage` characters.
    public var message: String?
    /// A Build round's tally by stage ("Stage 1 3/3, Stage 2 0/4").
    public var stages: String?
    public var wallTimeMs: Double
    /// Why a run that never reached the tests was refused before the language saw it (`RunResult.rejected`).
    public var rejected: RunResult.Rejection?

    static let maxFailing = 10
    static let maxMessage = 1_500

    /// - Parameter tests: the tests the run was given; nil when its cases already cover them (a
    ///   run the engine recorded, or one from a file before every runner covered its tests).
    public init(_ result: RunResult, tests: [TestCase]? = nil, in dossier: ProblemDossier) {
        let result = tests.map { result.covering($0) } ?? result
        let stageOf = Dictionary(dossier.tests.map { ($0.id, $0.stage) }, uniquingKeysWith: { a, _ in a })
        let text = CaseText(dossier)
        status = result.status
        let ran = result.cases.filter { $0.status != .notRun }
        notRunIDs = result.cases.filter { $0.status == .notRun }.map(\.testID)
        passingIDs = ran.filter(\.passed).map(\.testID)
        failingIDs = ran.filter { !$0.passed }.map(\.testID)
        passed = passingIDs.count
        total = result.cases.count
        failing = ran.enumerated().filter { !$0.element.passed }
            .map { (index: $0.offset, failure: FailedCase($0.element, stage: stageOf[$0.element.testID] ?? nil, text: text)) }
            .sorted { ($0.failure.size, $0.index) < ($1.failure.size, $1.index) }
            .prefix(Self.maxFailing).map(\.failure)
        message = result.message.map(\.trimmed).flatMap { $0.isEmpty ? nil : String($0.prefix(Self.maxMessage)) }
        stages = dossier.isBuildRound ? BuildSpec.tallyLine(result, in: dossier) : nil
        wallTimeMs = result.wallTimeMs
        rejected = result.rejected
        loadError = Self.isLoadError(result) ? true : nil
    }

    /// The code threw while loading, so every test failed with the same error: like a compile
    /// error, it says nothing about any one test. Nil when it isn't one.
    public var loadError: Bool?

    static func isLoadError(_ r: RunResult) -> Bool {
        let ran = r.cases.filter { $0.status != .notRun }
        guard r.status == .runtimeError, r.message != nil, !ran.isEmpty, !ran.contains(where: \.passed) else { return false }
        return Set(ran.map(\.error)).count == 1
    }

    public var smallestFailure: FailedCase? { failing.first }

    /// The failing tests the candidate can't see in the room. `failing` holds only the smallest
    /// few, so the rest are judged by the dossier's examples: a test it doesn't list as an example
    /// counts as hidden.
    public func hiddenFailingIDs(examples: Set<String>) -> Set<String> {
        let listed = Dictionary(failing.map { ($0.testID, $0.visible) }, uniquingKeysWith: { a, _ in a })
        return Set(failingIDs.filter { !(listed[$0] ?? examples.contains($0)) })
    }
    public var passedEveryTest: Bool { status == .passed && total > 0 && passed == total }

    /// The run tells something about individual tests: it compiled, loaded and the runner worked.
    public var saysWhichTestsPass: Bool {
        switch status {
        case .compileError, .unavailable, .internalError: false
        default: loadError != true && total > 0
        }
    }

    /// A timeout or a memory kill: on a quiet check it may come from a busy Mac, not the code.
    public var mayBeLoad: Bool { status == .timeout || status == .memoryLimit }

    /// Same status, the same tests failing and the same tests passing.
    public func sameOutcome(as other: RunBrief) -> Bool {
        status == other.status && Set(failingIDs) == Set(other.failingIDs) && Set(passingIDs) == Set(other.passingIDs)
    }

    /// The outcome at the grain that is worth waking the thinker for.
    public enum Coarse: Sendable, Hashable { case doesNotRun, someFailing, allPassing, unknown }

    public var coarse: Coarse {
        if mayBeLoad { return .unknown }
        if status == .compileError || loadError == true { return .doesNotRun }
        if status == .unavailable || status == .internalError { return .unknown }
        return passedEveryTest ? .allPassing : .someFailing
    }

    /// "7 of 9 passed", "it did not compile", "every test passed (9 of 9)". What a run that never
    /// reached the tests is called follows the language (`RunWording`).
    public func tally(in language: CodeLanguage) -> String {
        switch status {
        case .compileError: return RunWording(language: language, rejected: rejected).notStarted
        case .unavailable, .internalError: return "the runner failed"
        default:
            if loadError == true { return "it failed while loading, every test with the same error" }
            if passedEveryTest { return "every test passed (\(passed) of \(total), hidden ones too)" }
            let skipped = notRunIDs.isEmpty ? "" : ", \(notRunIDs.count) not run"
            let how = mayBeLoad ? (status == .timeout ? " (it timed out" : " (it ran out of memory") + ", possibly because the Mac was busy)" : ""
            return "\(passed) of \(total) passed\(skipped)\(how)"
        }
    }
}

/// A quiet check: the app ran the candidate's code on every test without showing
/// anything, after their code had settled, or once at the end.
public struct QuietCheck: Codable, Sendable, Hashable {
    /// Interview seconds when the code it ran was taken.
    public var at: TimeInterval
    /// The check of the code as it stood at the end; nil for one made during the interview.
    public var final: Bool?
    /// The final check is the candidate's own last run, which ran that same code: nothing ran again.
    public var fromTheirRun: Bool?
    public var language: CodeLanguage
    /// The Build stage it ran through; nil outside staged Build rounds.
    public var stage: String?
    public var brief: RunBrief

    public init(at: TimeInterval, final: Bool? = nil, fromTheirRun: Bool? = nil, language: CodeLanguage, stage: String?, brief: RunBrief) {
        self.at = at; self.final = final; self.fromTheirRun = fromTheirRun; self.language = language; self.stage = stage
        self.brief = brief
    }

    public var isFinal: Bool { final == true }
}

extension RunResult {
    /// The runner, not the code, failed: such a run says nothing about the code.
    public var isRunnerFailure: Bool { status == .unavailable || status == .internalError }

    /// The failing test whose input, expected and actual output the room shows after a run: the
    /// first failing example, else the first failing hidden test. Every other hidden test is
    /// shown only as a pass or fail tick.
    public var shownFailure: CaseResult? {
        cases.first { $0.visible && $0.ranAndFailed } ?? cases.first { !$0.visible && $0.ranAndFailed }
    }
}
