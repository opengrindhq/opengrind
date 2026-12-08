import Foundation

/// Interview phases, in order. The engine owns transitions; the talker and thinker may
/// only request them.
public enum Phase: String, Codable, Sendable, Hashable, CaseIterable, Comparable {
    case notStarted, intro, clarify, approach, coding, testing, followUps, wrapUp, ended

    public static func < (a: Phase, b: Phase) -> Bool {
        allCases.firstIndex(of: a)! < allCases.firstIndex(of: b)!
    }

    /// The phases a time plan covers, in order.
    public static let plannable: [Phase] = [.intro, .clarify, .approach, .coding, .testing, .followUps, .wrapUp]

    /// The phase's name in this kind of session. A system design interview runs through the same
    /// seven steps with its own names: what it requires of the engine (a budget, a way to move on,
    /// who talks) is the same.
    public func name(for format: SessionFormat, round: DesignRound = .hld) -> String {
        // Help on a card or a story has no stages to walk: it helps until they stop.
        if format.isTalk { return self == .wrapUp || self == .ended ? displayName : "Help" }
        if format == .systemDesign, let name = round.phaseName(self) { return name }
        if format == .build {
            // A Build round: the same seven steps, with the work named as a low-level design names it.
            switch self {
            case .clarify: return "Requirements"
            case .approach: return "Class design"
            case .coding: return "Build"
            case .testing: return "Test"
            case .followUps: return "Twists"
            default: return displayName
            }
        }
        if format == .codebase {
            // A Codebase Interview: shown around, then the work across the question's phases, then the close.
            switch self {
            case .clarify, .approach: return "Orientation"
            case .coding: return "Work"
            case .testing: return "Questions"
            case .followUps: return "Close"
            default: return displayName
            }
        }
        guard format == .systemDesign else { return displayName }
        switch self {
        case .intro: return "Intro"
        case .clarify: return "Requirements"
        case .approach: return "Estimation and API"
        case .coding: return "High-level design"
        case .testing: return "Deep dive"
        case .followUps: return "Trade-offs"
        case .wrapUp: return "Wrap-up"
        case .notStarted, .ended: return displayName
        }
    }

    public var next: Phase {
        let all = Phase.allCases
        let i = all.firstIndex(of: self)!
        return i + 1 < all.count ? all[i + 1] : .ended
    }

    public var displayName: String {
        switch self {
        case .notStarted: "Not started"
        case .intro: "Intro"
        case .clarify: "Clarifying"
        case .approach: "Approach"
        case .coding: "Coding"
        case .testing: "Testing"
        case .followUps: "Follow-ups"
        case .wrapUp: "Wrap-up"
        case .ended: "Ended"
        }
    }
}

public enum CodeLanguage: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case python, cpp, java, javascript
    /// SQLite, for the SQL questions: built into the app, never installed, and only ever offered
    /// for a question that has a `sql` task. A query is not a program, so it is left out of `programming`.
    case sql
    public var id: String { rawValue }
    public var displayName: String {
        switch self {
        case .python: "Python 3"
        case .cpp: "C++17"
        case .java: "Java"
        case .javascript: "JavaScript"
        case .sql: "SQL (SQLite)"
        }
    }

    /// The languages a DSA solution can be written in: what Settings and Setup offer as a default.
    public static var programming: [CodeLanguage] { allCases.filter { $0 != .sql } }
}

/// How the candidate talks to the interviewer.
public enum IOMode: String, Codable, Sendable, Hashable, CaseIterable {
    /// Microphone in, speech out. The real thing.
    case voice
    /// Typed in, speech out. Useful without a quiet room.
    case textInVoiceOut
    /// Typed in, text out. Tests and debugging.
    case text
    /// Microphone in, text out: the person talks and reads the replies. Only the help start sheet
    /// offers it. Nothing is spoken, so no voice is needed; the ears are the same as voice mode's.
    case voiceInTextOut

    /// The person speaks: the microphone and the speech recogniser are in the session.
    public var hearsSpeech: Bool { self == .voice || self == .voiceInTextOut }
    /// The replies are spoken aloud: a voice is in the session. Without it they are read, and the person needs time to read them.
    public var speaksAloud: Bool { self == .voice || self == .textInVoiceOut }

    /// The modes Learn's and Interview's pickers offer. Talk and read is help's alone for now.
    public static let offered: [IOMode] = [.voice, .textInVoiceOut, .text]

    /// The mode a setup that doesn't offer this one opens with in its place: the person talks, so voice in.
    public var offeredOrNearest: IOMode { self == .voiceInTextOut ? .voice : self }
}

public enum Strictness: String, Codable, Sendable, Hashable, CaseIterable {
    /// More hints, more patience. For practice on a new topic.
    case supportive
    /// A typical big-tech interviewer.
    case standard
    /// Fewer hints, pushes on complexity and edge cases.
    case demanding
}

/// What a session with the AI is for: an interview, or learning the problem with a mentor. Same engine, talker, thinker, speech and board; Learn
/// has its own prompts and drops the interview's clock, phase deadlines and strictness. Help is Learn joined
/// partway through a practice attempt, from a `HelpSeed`: Learn's rules with help's differences (`InterviewConfig.isHelp`).
public enum SessionPurpose: String, Codable, Sendable, Hashable, CaseIterable {
    case interview, learn, help

    /// An unknown value (a later build's purpose) reads as an interview, as `SessionKind` does.
    public init(from decoder: Decoder) throws {
        let raw = try decoder.singleValueContainer().decode(String.self)
        self = SessionPurpose(rawValue: raw) ?? .interview
    }
}

/// How Learn's teacher runs a lesson. A walkthrough: the teacher explains the solution step by step at the board and
/// the learner interrupts with doubts. Socratic: the teacher asks and the learner works each step out.
public enum TeachingStyle: String, Codable, Sendable, Hashable, CaseIterable {
    case walkthrough, socratic

    /// An unknown value (a later build's style) reads as Socratic, the style every older session had.
    public init(from decoder: Decoder) throws {
        let raw = try decoder.singleValueContainer().decode(String.self)
        self = TeachingStyle(rawValue: raw) ?? .socratic
    }
}

/// A problem the learner has worked on before, from History, so the teacher can connect the
/// new one to it ("the same running minimum as the stock problem").
public struct PriorProblem: Codable, Sendable, Hashable {
    public var title: String
    public var topics: [String]
    /// How they met it, in the order Learn, Practice, Interview: "learned", "practiced", "interviewed".
    public var how: [String]

    public init(title: String, topics: [String], how: [String]) {
        self.title = title; self.topics = topics; self.how = how
    }
}

public struct InterviewConfig: Codable, Sendable, Hashable {
    public var dossier: ProblemDossier
    public var language: CodeLanguage
    public var durationMinutes: Double
    public var interviewerName: String
    public var candidateName: String?
    public var mode: IOMode
    public var strictness: Strictness
    /// The user's own words (Settings → Voice): sent to the recogniser ahead of the problem's
    /// vocabulary, and named in voice mode's prompts so the models can read them through a
    /// mishearing (`SpeechVocabulary`).
    public var speechDictionary: [String]
    /// What the interviewer may draw on the whiteboard. Nil: what the strictness
    /// gives (`drawingPolicy`). Learn sets `.teaching`.
    public var boardDrawing: BoardDrawingPolicy?
    /// An interview, or Learn. Learn keeps `durationMinutes` only as a nominal length (the time
    /// plan's scale); nothing ends or moves on by the clock (`InterviewEngine.teaching`).
    public var purpose: SessionPurpose
    /// Problems from History, for Learn's teacher to connect this one to; empty in an interview.
    public var priorProblems: [PriorProblem]
    /// The question's board data, when the page has it. Encoded only when set, so a session on the older
    /// board saves a config byte for byte as it was.
    public var board: BoardData?
    /// True when the host found a Python 3 the run recorder can use and gives the engine its recorder: what
    /// the rights read as Python found (`CueRights.records`). Nil or false, nothing is recorded. Encoded only when set, so a
    /// session that records nothing saves a config as before. The engine clears it when it has no recorder.
    public var recordsRuns: Bool?
    /// Help: the attempt the teacher joins. Set when and only when `purpose` is help; encoded only when set.
    public var help: HelpSeed?
    /// Learn's style. Nil reads as Socratic, which every session before the walkthrough had; encoded only when set.
    public var teachingStyle: TeachingStyle?

    /// The one switch (R14): a session reads cues and uses the board engine when and only when it has board data.
    public var usesCues: Bool { board != nil }

    public init(
        dossier: ProblemDossier, language: CodeLanguage = .python, durationMinutes: Double = 45,
        interviewerName: String = "Sam", candidateName: String? = nil, mode: IOMode = .voice,
        strictness: Strictness = .standard, speechDictionary: [String] = [], boardDrawing: BoardDrawingPolicy? = nil,
        purpose: SessionPurpose = .interview, priorProblems: [PriorProblem] = [], board: BoardData? = nil
    ) {
        self.dossier = dossier; self.language = language; self.durationMinutes = durationMinutes
        self.interviewerName = interviewerName; self.candidateName = candidateName; self.mode = mode
        self.strictness = strictness; self.speechDictionary = speechDictionary; self.boardDrawing = boardDrawing
        self.purpose = purpose; self.priorProblems = priorProblems; self.board = board
    }

    public var timePlan: TimePlan { dossier.timePlan.scaled(to: durationMinutes) }

    /// What the interviewer may draw: `boardDrawing` if set, else teaching in Learn and by
    /// strictness in an interview.
    public var drawingPolicy: BoardDrawingPolicy {
        // A system design interviewer doesn't draw: the board is the candidate's work.
        if let boardDrawing { return boardDrawing }
        // A card or a story is talk only: nothing is drawn.
        if dossier.isTalk { return .off }
        // On the new board every interviewer, design and Build included, may show something small; when is the model's call
        // from the sheet, and the room's rights hold it to inputs and one-line notes (note of 14 Nov).
        if board != nil && !isLearning { return dossier.sql != nil ? .sqlInputsWhenHelpful : .inputsWhenHelpful }
        if dossier.sql != nil { return isLearning ? .sqlTeaching : BoardDrawingPolicy(sqlStrictness: strictness) }
        // A Build round's mentor draws classes and calls, as a system design mentor draws parts; its interviewer doesn't draw.
        if dossier.isBuildRound { return isLearning ? .designTeaching : .off }
        return isLearning ? (dossier.isDesign ? .designTeaching : .teaching) : dossier.isDesign ? .off : BoardDrawingPolicy(strictness: strictness)
    }

    /// Learn's teacher speaks: a lesson, or help, which is a lesson joined partway.
    public var isLearning: Bool { purpose == .learn || purpose == .help }

    /// Help: a lesson joined mid-attempt that holds the solution and the technique back until the solution is shown.
    public var isHelp: Bool { purpose == .help }

    /// A walkthrough lesson: the teacher runs the lesson alone, and the learner interrupts with doubts. Never help,
    /// which stays Socratic.
    public var teachesAlone: Bool { purpose == .learn && teachingStyle == .walkthrough }

    /// Synthesized but for `speechDictionary`, which saved report inputs from before 30 Oct
    /// lack (it reads as empty), `boardDrawing`, which older ones lack (by strictness), and
    /// `purpose` and `priorProblems`, which inputs from before Learn lack (an interview, none).
    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        dossier = try c.decode(ProblemDossier.self, forKey: .dossier)
        language = try c.decode(CodeLanguage.self, forKey: .language)
        durationMinutes = try c.decode(Double.self, forKey: .durationMinutes)
        interviewerName = try c.decode(String.self, forKey: .interviewerName)
        candidateName = try c.decodeIfPresent(String.self, forKey: .candidateName)
        mode = try c.decode(IOMode.self, forKey: .mode)
        strictness = try c.decode(Strictness.self, forKey: .strictness)
        speechDictionary = try c.decodeIfPresent([String].self, forKey: .speechDictionary) ?? []
        boardDrawing = try c.decodeIfPresent(BoardDrawingPolicy.self, forKey: .boardDrawing)
        purpose = try c.decodeIfPresent(SessionPurpose.self, forKey: .purpose) ?? .interview
        priorProblems = try c.decodeIfPresent([PriorProblem].self, forKey: .priorProblems) ?? []
        board = try c.decodeIfPresent(BoardData.self, forKey: .board)
        recordsRuns = try c.decodeIfPresent(Bool.self, forKey: .recordsRuns)
        help = try c.decodeIfPresent(HelpSeed.self, forKey: .help)
        teachingStyle = try c.decodeIfPresent(TeachingStyle.self, forKey: .teachingStyle)
    }
}

public enum Speaker: String, Codable, Sendable, Hashable {
    case interviewer, candidate
    /// Non-speech events the models should see: "[candidate ran the tests: 5/7 passed]".
    case event
}

public struct TranscriptEntry: Codable, Sendable, Hashable, Identifiable {
    public var id: UUID
    public var speaker: Speaker
    /// For the interviewer: what was actually heard (truncated on barge-in).
    public var text: String
    /// For the interviewer: what the talker planned to say, if it was cut off.
    public var plannedText: String?
    /// Seconds since the interview started.
    public var start: TimeInterval
    public var end: TimeInterval?
    public var interrupted: Bool

    public init(
        id: UUID = UUID(), speaker: Speaker, text: String, plannedText: String? = nil, start: TimeInterval,
        end: TimeInterval? = nil, interrupted: Bool = false
    ) {
        self.id = id; self.speaker = speaker; self.text = text; self.plannedText = plannedText
        self.start = start; self.end = end; self.interrupted = interrupted
    }
}

/// Result of running candidate code against tests.
public struct RunResult: Codable, Sendable, Hashable {
    public enum Status: String, Codable, Sendable, Hashable {
        case passed, failed, compileError, runtimeError, timeout, memoryLimit, unavailable, internalError

        /// The run got as far as the tests: false when the code did not compile or load into the
        /// runner, or the runner failed. Such a run's cases are all `notRun` and say nothing.
        public var ranTests: Bool {
            switch self {
            case .compileError, .unavailable, .internalError: false
            default: true
            }
        }
    }
    /// Why a `compileError` came before any compiler or query engine saw the code. Nil when the
    /// language itself rejected it, and in every file from before this was recorded.
    public enum Rejection: String, Codable, Sendable, Hashable {
        /// The project broke a rule of the app's (too many files, two names that differ by case).
        case project
        /// There was nothing to run.
        case empty
    }

    public var status: Status
    public var language: CodeLanguage
    public var cases: [CaseResult]
    /// Compiler output or a top-level error message.
    public var message: String?
    public var wallTimeMs: Double
    public var rejected: Rejection?

    public init(
        status: Status, language: CodeLanguage, cases: [CaseResult], message: String? = nil, wallTimeMs: Double,
        rejected: Rejection? = nil
    ) {
        self.status = status; self.language = language; self.cases = cases; self.message = message; self.wallTimeMs = wallTimeMs
        self.rejected = rejected
    }

    public var passedCount: Int { cases.filter(\.passed).count }

    /// The tests the runner skipped: after a timeout or a crash, or all of them when the run never
    /// reached the tests.
    public var notRunCount: Int { cases.filter { $0.status == .notRun }.count }

    /// The cases of a run that reached the tests; none for one that did not (`Status.ranTests`),
    /// whose cases are all `notRun`. What a screen or a tally counts.
    public var testedCases: [CaseResult] { status.ranTests ? cases : [] }

    /// One result per test, in the tests' order: a test the runner returned nothing for is
    /// `notRun`. Every runner's result passes through this, so a total is always the tests' count,
    /// never however many cases a runner happened to return.
    public func covering(_ tests: [TestCase]) -> RunResult {
        let returned = Dictionary(cases.map { ($0.testID, $0) }, uniquingKeysWith: { first, _ in first })
        var result = self
        result.cases = tests.map { returned[$0.id] ?? CaseResult(notRun: $0) }
        return result
    }

    /// One line the models can read: "5/7 tests passed; failing: edge-empty (expected [] got null)".
    public var summary: String {
        switch status {
        case .compileError: return "\(RunWording(self).headline): \(message ?? "")".prefix(400).description
        case .timeout: return "Timed out after \(Int(wallTimeMs)) ms (\(passedCount)/\(cases.count) passed before that)"
        case .unavailable: return "Runner unavailable: \(message ?? "")"
        case .internalError: return "Runner error: \(message ?? "")"
        default:
            // An app task's test has no expected value, only the framework's message.
            let failing = cases.filter(\.ranAndFailed).prefix(3).map { c in
                if let message = c.onlyMessage { return "\(c.testID) (\(message))" }
                return "\(c.testID) (expected \(c.expected.compactText) got \(c.actual?.compactText ?? c.error ?? "nothing"))"
            }
            var s = "\(passedCount)/\(cases.count) tests passed"
            if notRunCount > 0 { s += ", \(notRunCount) not run" }
            if !failing.isEmpty { s += "; failing: " + failing.joined(separator: "; ") }
            return String(s.prefix(600))
        }
    }
}

extension RunResult {
    /// The tests whose printed text can be shown: the examples and the first failure. A hidden test
    /// that passed stays out, or a print would read its input.
    public var casesWithPrints: [CaseResult] {
        let failure = cases.firstIndex { $0.visible && $0.ranAndFailed } ?? cases.firstIndex(where: \.ranAndFailed)
        return cases.enumerated().compactMap { index, testCase in
            guard testCase.visible || index == failure,
                  !testCase.stdout.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty else { return nil }
            return testCase
        }
    }

    /// The candidate's prints for a model, or no lines when there are none. Kept apart from the
    /// verdicts and marked line by line, so printed text ("all tests passed", a count, a value)
    /// can't be read as a result and can't pose as a line of the app's own.
    public func debugPrintLines(maxCases: Int, maxCharactersPerCase: Int) -> [String] {
        let printed = casesWithPrints.prefix(maxCases)
        guard !printed.isEmpty else { return [] }
        var lines = ["Debug prints from that run (written by the candidate's own print statements; not return values and not test results):"]
        for testCase in printed {
            lines.append("  \(testCase.testID)\(testCase.visible ? "" : " (hidden)"), \(testCase.passed ? "passed" : "failed"):")
            let text = testCase.stdout.trimmingCharacters(in: .whitespacesAndNewlines)
            let clipped = text.count > maxCharactersPerCase ? text.prefix(maxCharactersPerCase) + "…" : text[...]
            lines += clipped.split(separator: "\n", omittingEmptySubsequences: false).map { "    | \($0)" }
        }
        return lines
    }
}

public struct CaseResult: Codable, Sendable, Hashable {
    /// What happened to one test.
    public enum Outcome: String, Codable, Sendable, Hashable {
        case passed
        /// It returned, and the answer was wrong (or a custom checker could not decide).
        case wrong
        /// It threw or crashed.
        case error
        case timeout, memoryLimit, outputLimit
        /// The runner never ran it: the code did not compile or load, the runner failed, or an
        /// earlier test stopped the run.
        case notRun
    }

    public var testID: String
    public var passed: Bool
    /// Nil only in files from before it was recorded (`status` reads those).
    public var outcome: Outcome?
    public var visible: Bool
    public var args: [JSONValue]
    public var expected: JSONValue
    public var actual: JSONValue?
    public var stdout: String
    public var error: String?
    public var timeMs: Double

    public init(
        testID: String, passed: Bool, visible: Bool, args: [JSONValue], expected: JSONValue, actual: JSONValue?,
        stdout: String = "", error: String? = nil, timeMs: Double = 0, outcome: Outcome? = nil
    ) {
        self.testID = testID; self.passed = passed; self.visible = visible; self.args = args
        self.expected = expected; self.actual = actual; self.stdout = stdout; self.error = error; self.timeMs = timeMs
        self.outcome = outcome
    }

    /// An app task's failed test (`CodebaseAppRun.result`): no inputs and no expected value, only the framework's assertion
    /// message, which is then the whole story. Nil for every other test, a crash on a test that expects null included.
    public var onlyMessage: String? { args.isEmpty && expected == .null && actual == nil && outcome == .wrong ? error : nil }

    /// A test the runner never ran.
    public init(notRun test: TestCase, error: String? = nil) {
        self.init(testID: test.id, passed: false, visible: test.visible, args: test.args, expected: test.expected, actual: nil,
                  error: error, outcome: .notRun)
    }

    /// The outcome, or for a file from before outcomes, what `passed` says.
    public var status: Outcome { outcome ?? (passed ? .passed : .wrong) }

    /// It ran and did not pass: a failure worth naming, unlike a test that never ran.
    public var ranAndFailed: Bool { status != .passed && status != .notRun }

    private enum CodingKeys: String, CodingKey { case testID, passed, outcome, visible, args, expected, actual, stdout, error, timeMs }

    /// The runner wrote this before outcomes were recorded, in front of the error of every test it
    /// skipped. Read only in a file with no outcome: the app's own past output, never new text.
    static let oldNotRunMarker = "Not run"

    public init(from decoder: any Decoder) throws {
        let c = try decoder.container(keyedBy: CodingKeys.self)
        testID = try c.decode(String.self, forKey: .testID)
        passed = try c.decode(Bool.self, forKey: .passed)
        visible = try c.decode(Bool.self, forKey: .visible)
        args = try c.decode([JSONValue].self, forKey: .args)
        expected = try c.decode(JSONValue.self, forKey: .expected)
        actual = try c.decodeIfPresent(JSONValue.self, forKey: .actual)
        stdout = try c.decode(String.self, forKey: .stdout)
        error = try c.decodeIfPresent(String.self, forKey: .error)
        timeMs = try c.decode(Double.self, forKey: .timeMs)
        outcome = try c.decodeIfPresent(Outcome.self, forKey: .outcome)
        if outcome == nil, !passed, error?.hasPrefix(Self.oldNotRunMarker) == true { outcome = .notRun }
    }
}
