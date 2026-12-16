import Foundation
import OpenGrindCore

/// What a saved session was: learning the problem with a mentor, practice with no AI at all
/// (the statement, the editor and the tests), or an interview with the AI interviewer. Saved in
/// `config.json`; a file from before practice existed reads as an interview.
///
/// The order the app shows them in is `allCases`, not the order they are declared in.
public enum SessionKind: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case learn, practice, interview
    /// The teacher joined a practice attempt when asked. Not a room anyone chooses, so not in `allCases`.
    case help

    /// The rooms a question can be opened in, in the order every list of them shows: Practice, Learn, Interview, as the question
    /// page's tiles have them. Help is joined from a practice.
    public static var allCases: [SessionKind] { [.practice, .learn, .interview] }

    public var id: String { rawValue }

    /// An unknown value (a later build's kind) reads as an interview instead of making the
    /// whole file unreadable: the settings file carries the last choice, and one value this
    /// build doesn't know would otherwise set every setting aside.
    public init(from decoder: Decoder) throws {
        let raw = try decoder.singleValueContainer().decode(String.self)
        self = SessionKind(rawValue: raw) ?? .interview
    }

    /// The kinds that run the AI (`InterviewSession`); practice runs none.
    public var purpose: SessionPurpose? {
        switch self {
        case .learn: .learn
        case .interview: .interview
        case .help: .help
        case .practice: nil
        }
    }

    /// Learn's teacher speaks: a lesson, or help, which is a lesson joined partway. The one test for which model
    /// a session's readiness is checked against, which plan estimate it shows and how it counts.
    public var speaksWithTeacher: Bool { self == .learn || self == .help }
}

/// One test run in a practice attempt, as counts: examples (the statement's visible tests)
/// and hidden tests apart, the way the room's results strip shows them. Not the `RunResult`:
/// a hidden test can carry 20,000 integers, and the attempt only needs to say how it went.
public struct PracticeRunTally: Codable, Sendable, Hashable {
    public var status: RunResult.Status
    public var examplesPassed: Int
    public var examplesTotal: Int
    public var hiddenPassed: Int
    public var hiddenTotal: Int
    /// Seconds into the attempt.
    public var at: TimeInterval

    public init(_ result: RunResult, at: TimeInterval) {
        status = result.status
        let examples = result.testedCases.filter(\.visible)
        let hidden = result.testedCases.filter { !$0.visible }
        examplesPassed = examples.filter(\.passed).count
        examplesTotal = examples.count
        hiddenPassed = hidden.filter(\.passed).count
        hiddenTotal = hidden.count
        self.at = at
    }

    public var passed: Int { examplesPassed + hiddenPassed }
    public var total: Int { examplesTotal + hiddenTotal }
    public var passedEveryTest: Bool { status == .passed && total > 0 && passed == total }
}

/// A hint the candidate asked to see, and when.
public struct PracticeHint: Codable, Sendable, Hashable {
    /// The dossier's level (1 = gentlest).
    public var level: Int
    public var text: String
    /// Seconds into the attempt.
    public var at: TimeInterval

    public init(level: Int, text: String, at: TimeInterval) {
        self.level = level; self.text = text; self.at = at
    }
}

/// `practice.json`: how a practice attempt went. Written with the attempt's directory when it
/// is finished (Finish, leaving the room, or quitting), so there is no "interrupted" practice:
/// an attempt the app couldn't save (a crash) leaves nothing.
public struct PracticeOutcome: Codable, Sendable, Hashable {
    public var endedAt: Date
    /// The timer's reading when it was used, else how long the room was open. Seconds.
    public var timeTaken: TimeInterval
    /// Whether the timer was ever started; `timeTaken` is then the timer's reading.
    public var timerUsed: Bool
    /// The target the timer showed, in minutes (`PracticeTarget`).
    public var targetMinutes: Double
    /// The last Run. Every test since 31 Oct 2026 (`runEveryTest`); the examples only before.
    public var lastRun: PracticeRunTally?
    /// The last Submit (every test), in attempts from before Run and Submit were merged; nil
    /// since.
    public var lastSubmit: PracticeRunTally?
    public var runs: Int
    /// Always 0 since Run and Submit were merged; kept so older attempts read as they were.
    public var submits: Int
    /// True when Run ran every test (attempts since 31 Oct 2026); nil in older files, whose Run
    /// checked the examples only.
    public var runEveryTest: Bool?
    /// The code on screen at the end.
    public var finalCode: String
    /// In the order they were shown.
    public var hintsRevealed: [PracticeHint]
    /// "Show solution" was confirmed.
    public var solutionShown: Bool
    /// Seconds into the attempt.
    public var solutionShownAt: TimeInterval?
    /// The help sessions joined during the attempt, their directory ids, oldest first; nil when there were none.
    public var helpSessions: [String]?
    /// The interview this attempt continued without its interviewer (its directory id), if it
    /// began as one.
    public var continuedFrom: String?
    /// The editor's language at the end, when it was switched during the attempt
    /// (`SessionRecord.language` is the one it started in); nil when it never changed.
    public var finalLanguage: CodeLanguage?
    /// Each switch of the editor's language, seconds into the attempt; nil when there were none.
    public var languageSwitches: [LanguageSwitch]?
    /// A Build attempt's format, the stages it passed and skipped, and whether its live change opened. Nil otherwise.
    public var buildFormat: BuildFormat?
    public var stagesPassed: [String]?
    public var skippedStages: [String]?
    public var liveChangeOpened: Bool?
    /// A Codebase attempt's format and the phases it passed; its work log is `worklog.jsonl` beside. Nil otherwise.
    public var codebaseFormat: CodebaseFormat?
    public var phasesPassed: [String]?
    /// A Codebase Interview: kept as a Codebase attempt, with the interviewer's lines in its work log and its report
    /// in `codebase-report.json`. Nil for a practice.
    public var codebaseInterview: Bool?
    /// Every run of the attempt as counts, oldest first, for the attempt page's timeline. Nil in attempts saved
    /// before it was kept, and in a Codebase attempt, whose work log has its runs.
    public var runLog: [PracticeRunTally]?

    public init(
        endedAt: Date, timeTaken: TimeInterval, timerUsed: Bool, targetMinutes: Double, lastRun: PracticeRunTally?,
        lastSubmit: PracticeRunTally?, runs: Int, submits: Int, finalCode: String, hintsRevealed: [PracticeHint],
        solutionShown: Bool, solutionShownAt: TimeInterval?, continuedFrom: String?
    ) {
        self.endedAt = endedAt; self.timeTaken = timeTaken; self.timerUsed = timerUsed; self.targetMinutes = targetMinutes
        self.lastRun = lastRun; self.lastSubmit = lastSubmit; self.runs = runs; self.submits = submits
        self.finalCode = finalCode; self.hintsRevealed = hintsRevealed; self.solutionShown = solutionShown
        self.solutionShownAt = solutionShownAt; self.continuedFrom = continuedFrom
        runEveryTest = true
    }

    /// The run that says whether the attempt solved it, hidden tests included: an older
    /// attempt's last Submit, else a last Run that ran every test. Nil when only the examples
    /// were ever run, or nothing was.
    public var finalTally: PracticeRunTally? {
        lastSubmit ?? (runEveryTest == true ? lastRun : nil)
    }

    /// Help joined the attempt at least once.
    public var hadHelp: Bool { !(helpSessions ?? []).isEmpty }

    /// An older attempt's last Run when it is all there is: the examples only.
    public var examplesOnlyTally: PracticeRunTally? {
        finalTally == nil && runEveryTest != true ? lastRun : nil
    }
}

extension PracticeOutcome: Backfilled {
    /// The fields with a natural "didn't happen" value. The time, the target and the code are
    /// what the attempt is; a file without them is damaged, not old.
    static let backfill: JSONValue = [
        "timerUsed": false,
        "runs": 0,
        "submits": 0,
        "hintsRevealed": [],
        "solutionShown": false,
    ]
}

/// The practice timer's target for a problem.
public enum PracticeTarget {
    /// The solving phases of the dossier's time plan (approach, coding, testing), which is
    /// written for a 45-minute interview: practice has no intro, clarifying talk, follow-ups or
    /// wrap-up, but still has to find the approach, write it and test it. Rounded to a whole
    /// minute and kept within 10–60. A plan with no time in it falls back to the difficulty.
    public static func minutes(for dossier: ProblemDossier) -> Double {
        let plan = dossier.timePlan
        let solving = plan.approach + plan.coding + plan.testing
        guard plan.total > 0, solving > 0 else { return byDifficulty(dossier.difficulty) }
        let scaled = solving * 45 / plan.total
        return min(60, max(10, scaled.rounded()))
    }

    public static func byDifficulty(_ difficulty: Difficulty) -> Double {
        switch difficulty {
        case .easy: 20
        case .medium: 30
        case .hard: 40
        }
    }
}

extension SessionDirectory {
    /// `practice.json`, in a practice session's directory.
    public var practiceURL: URL { url.appending(path: "practice.json", directoryHint: .notDirectory) }

    public func writePractice(_ outcome: PracticeOutcome) throws { try SessionJSON.write(outcome, to: practiceURL) }

    /// `project/`, in a Build attempt's directory: every file as it was at Finish.
    public var projectDirectory: URL { url.appending(path: "project", directoryHint: .isDirectory) }
    /// `start/`, beside it: every file as the room opened with it, which "What you changed" compares with.
    /// Absent in attempts saved before it was kept.
    public var startDirectory: URL { url.appending(path: "start", directoryHint: .isDirectory) }

    /// Writes the project under `project/`. The path rules are applied again: a project may have come from a file on disk.
    public func writeProject(_ project: BuildProject) throws {
        try write(project, under: projectDirectory)
    }

    /// Writes the project the room opened with under `start/`.
    public func writeStart(_ project: BuildProject) throws {
        try write(project, under: startDirectory)
    }

    private func write(_ project: BuildProject, under directory: URL) throws {
        if let problem = project.problem() { throw BuildDraftError.badProject(problem) }
        for (path, text) in project.files {
            let file = directory.appending(path: path, directoryHint: .notDirectory)
            try FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
            try Data(text.utf8).write(to: file, options: .atomic)
        }
    }

    /// The files under `project/`, by their paths in it; nil when there is no such folder.
    public func readProjectFiles() -> [String: String]? { Self.files(under: projectDirectory) }

    /// The files under `start/`; nil in an attempt saved before the start was kept.
    public func readStartFiles() -> [String: String]? { Self.files(under: startDirectory) }

    static func files(under directory: URL) -> [String: String]? {
        let manager = FileManager.default
        guard let walker = manager.enumerator(at: directory, includingPropertiesForKeys: [.isRegularFileKey], options: [.skipsHiddenFiles]) else { return nil }
        let base = directory.standardizedFileURL.path(percentEncoded: false)
        var out: [String: String] = [:]
        for case let file as URL in walker {
            guard (try? file.resourceValues(forKeys: [.isRegularFileKey]))?.isRegularFile == true,
                  let text = try? String(contentsOf: file, encoding: .utf8) else { continue }
            var path = file.standardizedFileURL.path(percentEncoded: false)
            if path.hasPrefix(base) { path.removeFirst(base.count) }
            out[path.hasPrefix("/") ? String(path.dropFirst()) : path] = text
        }
        return manager.fileExists(atPath: directory.path(percentEncoded: false)) ? out : nil
    }

    func readPractice() -> PracticeOutcome? {
        try? SessionJSON.read(PracticeOutcome.self, from: practiceURL)
    }
}

extension SessionRecord {
    /// The record of a practice attempt. The interview-only fields get neutral values (text,
    /// standard, no interviewer) because `SessionRecord` is shared with every History reader;
    /// read `kind` before them. `durationMinutes` is the timer's target.
    public static func practice(
        sessionID: UUID = UUID(), startedAt: Date, problem: ProblemDossier, isRandom: Bool, language: CodeLanguage,
        targetMinutes: Double, candidateName: String?, settings: OpenGrindSettings
    ) -> SessionRecord {
        var record = SessionRecord(
            sessionID: sessionID, startedAt: startedAt, problem: SessionProblem(problem), isRandom: isRandom,
            language: language, durationMinutes: targetMinutes, strictness: .standard, mode: .text, interviewerName: "",
            candidateName: candidateName, settings: settings, voiceUsed: nil)
        record.kind = .practice
        return record
    }
}

extension SessionHistoryEntry {
    /// What the session was, for every place that sorts sessions by kind: a Codebase Interview is kept as a Codebase attempt
    /// but was an interview, so it counts as one.
    public var kind: SessionKind { practice?.codebaseInterview == true ? .interview : record.kind }
    public var isPractice: Bool { record.kind == .practice }
    public var isLearn: Bool { record.kind == .learn }
    /// A help session: saved like a lesson, with no summary.
    public var isHelp: Bool { record.kind == .help }
    /// Whether History lists it as a row: a help session has none, its practice's row and page show it.
    public var hasOwnRow: Bool { !isHelp }
    /// A practice attempt that had help joined at least once.
    public var hadHelp: Bool { practice?.hadHelp == true }
    /// The button that opens this entry: a lesson (or help) has no report.
    public var openLabel: String { kept != nil ? "Resume practice" : isPractice ? "Open attempt" : record.kind.speaksWithTeacher ? "Open summary" : "Open report" }
    /// What the setup's footer calls this entry: a lesson isn't an attempt.
    public var lastLabel: String { record.kind.speaksWithTeacher ? "Last lesson" : "Last attempt" }
}

/// A practice attempt's whiteboard at Finish: the Excalidraw scene and its picture.
public struct PracticeBoard: Sendable, Hashable {
    public var scene: String
    public var picture: Data

    public init(scene: String, picture: Data) {
        self.scene = scene
        self.picture = picture
    }
}

extension SessionStore {
    /// Saves a finished practice attempt: its directory, `config.json` and `practice.json`, the
    /// drafts of languages the editor was switched away from (`drafts/`), and the whiteboard
    /// (`board.excalidraw`, `board.png`) when it was drawn on.
    @discardableResult
    public func savePractice(
        _ record: SessionRecord, outcome: PracticeOutcome, drafts: [CodeDraft] = [], board: PracticeBoard? = nil, project: BuildProject? = nil,
        start: BuildProject? = nil
    ) throws -> SessionDirectory {
        let directory = try create(record)
        do {
            try directory.writePractice(outcome)
            try directory.writeDrafts(drafts)
            if let project { try directory.writeProject(project) }
            if let start { try directory.writeStart(start) }
            if let board {
                try Data(board.scene.utf8).write(to: directory.boardSceneURL, options: .atomic)
                try board.picture.write(to: directory.boardImageURL, options: .atomic)
            }
        } catch {
            // Half an attempt (a record with no outcome) would show as interrupted forever.
            try? FileManager.default.removeItem(at: directory.url)
            throw error
        }
        return directory
    }
}
