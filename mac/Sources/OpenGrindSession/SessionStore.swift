import Foundation
import OpenGrindCore

/// Which problem a session was about.
public struct SessionProblem: Codable, Sendable, Hashable {
    public var id: String
    public var title: String
    public var difficulty: Difficulty
    /// Coding, system design or Build; files from before there were two read as coding.
    public var format: SessionFormat?
    /// A system design round other than HLD; nil for HLD and for every other format.
    public var round: DesignRound?

    public init(id: String, title: String, difficulty: Difficulty, format: SessionFormat? = nil, round: DesignRound? = nil) {
        self.id = id; self.title = title; self.difficulty = difficulty; self.format = format; self.round = round
    }

    public init(_ dossier: ProblemDossier) {
        self.init(id: dossier.id, title: dossier.title, difficulty: dossier.difficulty, format: dossier.format == .coding ? nil : dossier.format,
                  round: dossier.isDesign && dossier.designRound != .hld ? dossier.designRound : nil)
    }

    public var sessionFormat: SessionFormat { format ?? .coding }
    public var designRound: DesignRound { round ?? .hld }
}

/// `config.json`: how the interview was set up. Written when it starts, never changed.
public struct SessionRecord: Codable, Sendable, Hashable {
    /// The format this build writes.
    public static let currentFormat = 1

    public var format: Int
    /// An interview, or practice with no AI (`SessionStore.savePractice`). Files from before
    /// practice existed read as interviews (the backfill).
    public var kind: SessionKind = .interview
    /// How a Build attempt was run. Nil for every other session.
    public var buildFormat: BuildFormat? = nil
    /// How a Codebase attempt was run. Nil for every other session.
    public var codebaseFormat: CodebaseFormat? = nil
    /// How a Learn lesson was taught. Nil for every other session, and for a lesson from before there were two styles (read as Socratic).
    public var teaching: TeachingStyle? = nil
    public var sessionID: UUID
    public var startedAt: Date
    public var problem: SessionProblem
    /// Started with "Random interview": the problem's identity was hidden until the report.
    public var isRandom: Bool
    public var language: CodeLanguage
    public var durationMinutes: Double
    public var strictness: Strictness
    public var mode: IOMode
    public var interviewerName: String
    public var candidateName: String?
    /// The settings in force (model ids and efforts, provider, voice, turn-taking). Holds no
    /// secrets: keys live in the Keychain.
    public var settings: OpenGrindSettings
    /// The TTS engine and voice actually used ("pocket/alba"), which differs from the settings
    /// when the requested engine wasn't available. Nil in text mode.
    public var voiceUsed: String?
    /// The online assessment this attempt was a part of; nil for every other session (`AssessmentRunMark`).
    public var run: AssessmentRunMark? = nil

    public init(
        sessionID: UUID, startedAt: Date, problem: SessionProblem, isRandom: Bool, language: CodeLanguage,
        durationMinutes: Double, strictness: Strictness, mode: IOMode, interviewerName: String, candidateName: String?,
        settings: OpenGrindSettings, voiceUsed: String?
    ) {
        format = Self.currentFormat
        self.sessionID = sessionID; self.startedAt = startedAt; self.problem = problem; self.isRandom = isRandom
        self.language = language; self.durationMinutes = durationMinutes; self.strictness = strictness; self.mode = mode
        self.interviewerName = interviewerName; self.candidateName = candidateName; self.settings = settings
        self.voiceUsed = voiceUsed
    }
}

/// Passed and total tests in a run.
public struct TestTally: Codable, Sendable, Hashable {
    public var passed: Int
    public var total: Int
    public var status: RunResult.Status

    public init(_ result: RunResult) {
        passed = result.passedCount
        total = result.testedCases.count
        status = result.status
    }
}

/// `outcome.json`: how the interview ended. Written as "report pending" before the report call
/// and again once the report is in; a session directory without one was interrupted (the app
/// quit or crashed mid-interview).
public struct SessionOutcome: Codable, Sendable, Hashable {
    public var endedAt: Date
    public var endReason: EndReason?
    /// Interview time actually used, pauses excluded.
    public var elapsed: TimeInterval
    /// The last phase reached before the end.
    public var lastPhase: Phase
    /// The report's overall signal; nil without a report.
    public var overall: Report.HireSignal?
    /// Why there is no report, when one was wanted.
    public var reportError: String?
    /// The report model's failure, sorted, when that is why there is no report: the report
    /// screen's failure card reads it. Nil for older sessions and other causes.
    public var reportFailure: ModelFailure?
    /// The candidate's last test run, if any.
    public var lastRun: TestTally?
    public var cost: CostSummary
    public var latency: LatencySummary
    /// The editor's language at the end, when the candidate switched it during the interview
    /// (`SessionRecord.language` is the one it started in); nil when it never changed.
    public var finalLanguage: CodeLanguage?
    /// Learn: the pattern its summary named, for History's row; nil without a summary (and for
    /// an interview, which has `overall` instead). A Learn session never has a hire signal.
    public var pattern: String? = nil

    public init(
        endedAt: Date, endReason: EndReason?, elapsed: TimeInterval, lastPhase: Phase, overall: Report.HireSignal?,
        reportError: String?, lastRun: TestTally?, cost: CostSummary, latency: LatencySummary,
        finalLanguage: CodeLanguage? = nil
    ) {
        self.endedAt = endedAt; self.endReason = endReason; self.elapsed = elapsed; self.lastPhase = lastPhase
        self.overall = overall; self.reportError = reportError; self.lastRun = lastRun; self.cost = cost
        self.latency = latency; self.finalLanguage = finalLanguage
    }
}

/// One row of the History list.
public struct SessionHistoryEntry: Sendable, Hashable, Identifiable {
    /// The directory name, e.g. `2026-10-29-1830-trapping-rain-water-3fa2c1`.
    public var id: String
    public var directory: URL
    public var record: SessionRecord
    /// Nil if the interview never finished saving, and for practice.
    public var outcome: SessionOutcome?
    /// A practice attempt's `practice.json`; nil for an interview.
    public var practice: PracticeOutcome?
    /// A Codebase practice kept to resume (`resume.json`), until it is finished or thrown away. Nil for every other session.
    public var kept: CodebaseResume? = nil

    public var problem: SessionProblem { record.problem }
    public var date: Date { record.startedAt }
    /// Time actually used; nil if unknown (interrupted).
    public var duration: TimeInterval? { outcome?.elapsed ?? practice?.timeTaken }
    public var overall: Report.HireSignal? { outcome?.overall }
    /// A finished interview or a saved practice attempt.
    public var isComplete: Bool { outcome != nil || practice != nil }
    /// The language the session ended in: the one it started in unless the editor was switched.
    public var language: CodeLanguage { practice?.finalLanguage ?? outcome?.finalLanguage ?? record.language }
    /// The editor was switched to another language at least once.
    public var switchedLanguage: Bool {
        practice?.languageSwitches?.isEmpty == false || (outcome?.finalLanguage.map { $0 != record.language } ?? false)
    }
}

/// Everything saved for one session.
public struct SavedSession: Sendable {
    public var entry: SessionHistoryEntry
    public var transcript: [TranscriptEntry]
    /// Editor snapshots in time order, read from `code/`. Times are whole seconds (the file
    /// names); `reportInput` has the exact ones.
    public var codeSnapshots: [CodeSnapshot]
    public var notebook: Notebook?
    public var report: Report?
    /// Learn's summary (`summary.json`), in place of a report.
    public var summary: LearnSummary? = nil
    /// What the report is written from, for regenerating it later.
    public var reportInput: ReportInput?

    public var directory: SessionDirectory { SessionDirectory(url: entry.directory) }

    /// The session log, parsed. Lines that don't decode (a newer build's event kinds, a line
    /// cut short by a crash) are skipped.
    public func events() throws -> [SessionEvent] {
        let text = try String(contentsOf: directory.eventsURL, encoding: .utf8)
        let decoder = JSONDecoder()
        return text.split(separator: "\n").compactMap { try? decoder.decode(SessionEvent.self, from: Data($0.utf8)) }
    }
}

/// One session's directory and the files in it (docs/mac/architecture.md § Persistence):
///
/// ```
/// config.json        SessionRecord, at start
/// events.jsonl       the engine's session log, as it happens
/// transcript.json    [TranscriptEntry], at the end
/// code/<t>.<ext>     editor snapshots, t = seconds into the interview, ext the language's
/// drafts/solution.<ext>  the code of each language left behind when the editor was switched
/// notebook.json      the thinker's last notebook
/// report-input.json  ReportInput, so the report can be regenerated
/// report.json        Report
/// summary.json       LearnSummary, in place of report.json for a Learn session
/// outcome.json       SessionOutcome, written as "report pending" before the report call and again at the end
/// board.excalidraw   the whiteboard's scene, after each settled change (absent if never drawn on)
/// board.png          its last picture; removed when the board is cleared
/// boards/<phase>.png a Learn session's board as it stood at the end of each phase; empty when it was cleared
/// ```
public struct SessionDirectory: Sendable, Hashable {
    public let url: URL

    public init(url: URL) {
        self.url = url
    }

    public var id: String { url.lastPathComponent }
    public var configURL: URL { file("config.json") }
    public var eventsURL: URL { file("events.jsonl") }
    public var transcriptURL: URL { file("transcript.json") }
    public var codeDirectory: URL { url.appending(path: "code", directoryHint: .isDirectory) }
    /// The drafts of languages not in use at the end (an interview or attempt whose editor was
    /// switched); absent otherwise.
    public var draftsDirectory: URL { url.appending(path: "drafts", directoryHint: .isDirectory) }
    public var notebookURL: URL { file("notebook.json") }
    public var reportInputURL: URL { file("report-input.json") }
    public var reportURL: URL { file("report.json") }
    public var summaryURL: URL { file("summary.json") }
    public var outcomeURL: URL { file("outcome.json") }
    /// The whiteboard as Excalidraw left it (scene JSON), and its last picture.
    public var boardSceneURL: URL { file("board.excalidraw") }
    public var boardImageURL: URL { file("board.png") }
    /// A Learn session's board at the end of each of its phases, for the summary's steps.
    public var stageBoardsDirectory: URL { url.appending(path: "boards", directoryHint: .isDirectory) }

    private func file(_ name: String) -> URL { url.appending(path: name, directoryHint: .notDirectory) }

    // MARK: Writing

    public func writeRecord(_ record: SessionRecord) throws { try SessionJSON.write(record, to: configURL) }
    public func writeTranscript(_ transcript: [TranscriptEntry]) throws { try SessionJSON.write(transcript, to: transcriptURL) }
    public func writeNotebook(_ notebook: Notebook) throws { try SessionJSON.write(notebook, to: notebookURL) }
    public func writeReportInput(_ input: ReportInput) throws { try SessionJSON.write(input, to: reportInputURL) }
    public func writeReport(_ report: Report) throws { try SessionJSON.write(report, to: reportURL) }
    public func writeSummary(_ summary: LearnSummary) throws { try SessionJSON.write(summary, to: summaryURL) }
    public func writeOutcome(_ outcome: SessionOutcome) throws { try SessionJSON.write(outcome, to: outcomeURL) }

    /// Saves the whiteboard: the scene always, the picture unless the board is empty (then a
    /// picture from before is removed, so nothing shows a board the candidate cleared).
    /// Keeps the board's picture as the one `phase` ends with: each settled picture replaces the last in that phase, and a
    /// cleared board leaves an empty file, so the step reads as cleared rather than as the step before it.
    public func writeStageBoard(_ picture: BoardSnapshot, phase: Phase) throws {
        try FileManager.default.createDirectory(at: stageBoardsDirectory, withIntermediateDirectories: true)
        let png = picture.isEmpty ? Data() : picture.png
        try png.write(to: stageBoardsDirectory.appending(path: "\(phase.rawValue).png", directoryHint: .notDirectory), options: .atomic)
    }

    /// Keeps the board's picture as the one a walkthrough's lesson step `number` (from 1) ends with, as `writeStageBoard` does for a
    /// phase: `step-N.png` beside the phases' pictures. A step's picture is the last board that held anything during the step: a
    /// teacher who clears the board at the step's end, before the next step opens, leaves it be. An empty picture is kept only when
    /// the board was clear for the whole step.
    public func writeStepBoard(_ picture: BoardSnapshot, step number: Int) throws {
        try FileManager.default.createDirectory(at: stageBoardsDirectory, withIntermediateDirectories: true)
        let file = stageBoardsDirectory.appending(path: "step-\(number).png", directoryHint: .notDirectory)
        if picture.isEmpty, let size = try? FileManager.default.attributesOfItem(atPath: file.path)[.size] as? Int, size > 0 { return }
        try (picture.isEmpty ? Data() : picture.png).write(to: file, options: .atomic)
    }

    /// The pictures `writeStageBoard` kept, by phase; an empty one is a cleared board. None for a session saved before them.
    public func readStageBoards() -> [Phase: Data] {
        var out: [Phase: Data] = [:]
        for phase in Phase.allCases {
            if let png = try? Data(contentsOf: stageBoardsDirectory.appending(path: "\(phase.rawValue).png", directoryHint: .notDirectory)) {
                out[phase] = png
            }
        }
        return out
    }

    public func writeBoard(scene: String, picture: BoardSnapshot) throws {
        try Data(scene.utf8).write(to: boardSceneURL, options: .atomic)
        if picture.isEmpty || picture.png.isEmpty {
            if FileManager.default.fileExists(atPath: boardImageURL.path) { try FileManager.default.removeItem(at: boardImageURL) }
        } else {
            try picture.png.write(to: boardImageURL, options: .atomic)
        }
    }

    /// The report input with its whiteboard's picture read back from `board.png` (the JSON
    /// keeps only the facts); without the file the report goes without the picture.
    func readReportInput() throws -> ReportInput {
        var input = try SessionJSON.read(ReportInput.self, from: reportInputURL)
        if input.board != nil, let png = try? Data(contentsOf: boardImageURL) { input.board?.png = png }
        return input
    }

    /// Writes each snapshot as `code/<t>.<ext>`, `t` the whole seconds into the interview,
    /// zero-padded so the files sort in time order. Snapshots in the same second get `-1`, `-2`.
    /// The extension is the snapshot's own language, `language` (the interview's) when it has none.
    public func writeCode(_ snapshots: [CodeSnapshot], language: CodeLanguage) throws {
        guard !snapshots.isEmpty else { return }
        try FileManager.default.createDirectory(at: codeDirectory, withIntermediateDirectories: true)
        var used = Set<String>()
        for snapshot in snapshots {
            let base = String(format: "%04d", Int(max(0, snapshot.at).rounded(.down)))
            var name = base
            var counter = 1
            while used.contains(name) {
                name = "\(base)-\(counter)"
                counter += 1
            }
            used.insert(name)
            let ext = Self.fileExtension(for: snapshot.language(startingWith: language))
            let file = codeDirectory.appending(path: "\(name).\(ext)", directoryHint: .notDirectory)
            try Data(snapshot.code.utf8).write(to: file, options: .atomic)
        }
    }

    /// Writes each draft as `drafts/solution.<ext>` (nothing when there are none).
    public func writeDrafts(_ drafts: [CodeDraft]) throws {
        guard !drafts.isEmpty else { return }
        try FileManager.default.createDirectory(at: draftsDirectory, withIntermediateDirectories: true)
        for draft in drafts {
            let file = draftsDirectory.appending(path: "solution.\(Self.fileExtension(for: draft.language))", directoryHint: .notDirectory)
            try Data(draft.code.utf8).write(to: file, options: .atomic)
        }
    }

    /// The drafts saved by `writeDrafts`, in `CodeLanguage` order.
    public func readDrafts() -> [CodeDraft] {
        CodeLanguage.allCases.compactMap { language in
            let file = draftsDirectory.appending(path: "solution.\(Self.fileExtension(for: language))", directoryHint: .notDirectory)
            return (try? String(contentsOf: file, encoding: .utf8)).map { CodeDraft(language: language, code: $0) }
        }
    }

    /// The language a file extension names; nil for one this build doesn't write.
    public static func language(forExtension ext: String) -> CodeLanguage? {
        CodeLanguage.allCases.first { fileExtension(for: $0) == ext }
    }

    public static func fileExtension(for language: CodeLanguage) -> String {
        switch language {
        case .python: "py"
        case .cpp: "cpp"
        case .java: "java"
        case .javascript: "js"
        case .sql: "sql"
        }
    }

    // MARK: Reading

    /// The snapshots in `code/`, each with the language its extension names when that isn't
    /// `interviewLanguage` (nil otherwise, as `CodeSnapshot.language` means).
    func readCode(interviewLanguage: CodeLanguage? = nil) -> [CodeSnapshot] {
        guard let files = try? FileManager.default.contentsOfDirectory(at: codeDirectory, includingPropertiesForKeys: nil) else {
            return []
        }
        return files.compactMap { file -> (key: String, snapshot: CodeSnapshot)? in
            let stem = file.deletingPathExtension().lastPathComponent
            guard let seconds = stem.split(separator: "-").first.flatMap({ Double($0) }),
                  let code = try? String(contentsOf: file, encoding: .utf8)
            else { return nil }
            let language = SessionDirectory.language(forExtension: file.pathExtension)
            return (stem, CodeSnapshot(at: seconds, code: code, language: language == interviewLanguage ? nil : language))
        }
        .sorted { ($0.snapshot.at, $0.key.count, $0.key) < ($1.snapshot.at, $1.key.count, $1.key) }
        .map(\.snapshot)
    }
}

public enum SessionStoreError: Error, Sendable, Hashable, LocalizedError {
    case notFound(id: String)
    case unreadable(id: String, reason: String)

    public var errorDescription: String? {
        switch self {
        case .notFound(let id): "No saved session \"\(id)\"."
        case .unreadable(let id, let reason): "The session \"\(id)\" couldn't be read: \(reason)"
        }
    }
}

/// Saved interviews: one directory each under `~/Library/Application Support/OpenGrind/sessions/`,
/// named `<yyyy-MM-dd-HHmm>-<problem>-<shortid>` so they sort by date in Finder and say what
/// they were. Stateless, like `ProblemLibrary`: every call reads the disk.
public struct SessionStore: Sendable {
    public let root: URL

    public init(root: URL) {
        self.root = root
    }

    public init(paths: OpenGrindPaths = .standard) {
        root = paths.sessions
    }

    /// Creates the directory for a new session and writes `config.json`.
    public func create(_ record: SessionRecord) throws -> SessionDirectory {
        try FileManager.default.createDirectory(at: root, withIntermediateDirectories: true)
        let hex = record.sessionID.uuidString.replacingOccurrences(of: "-", with: "").lowercased()
        // Six hex characters keep names short; a longer suffix only if that ever collides.
        for length in [6, 10, 32] {
            let name = Self.directoryName(date: record.startedAt, problemID: record.problem.id, shortID: String(hex.prefix(length)))
            let url = root.appending(path: name, directoryHint: .isDirectory)
            guard !FileManager.default.fileExists(atPath: url.path) else { continue }
            try FileManager.default.createDirectory(at: url, withIntermediateDirectories: false)
            let directory = SessionDirectory(url: url)
            try directory.writeRecord(record)
            return directory
        }
        throw CocoaError(.fileWriteFileExists)
    }

    /// `2026-10-29-1830-trapping-rain-water-3fa2c1`, in the Mac's time zone (it is read by people).
    public static func directoryName(date: Date, problemID: String, shortID: String, timeZone: TimeZone = .current) -> String {
        let formatter = DateFormatter()
        formatter.locale = Locale(identifier: "en_US_POSIX")
        formatter.timeZone = timeZone
        formatter.dateFormat = "yyyy-MM-dd-HHmm"
        return "\(formatter.string(from: date))-\(problemID)-\(shortID)"
    }

    /// Every saved session, newest first. Directories without a readable `config.json` are
    /// skipped so one damaged session doesn't hide the rest.
    public func history() -> [SessionHistoryEntry] {
        guard let directories = try? FileManager.default.contentsOfDirectory(
            at: root, includingPropertiesForKeys: [.isDirectoryKey], options: [.skipsHiddenFiles])
        else { return [] }
        return directories.compactMap { try? entry(at: $0) }
            .sorted { ($0.record.startedAt, $0.id) > ($1.record.startedAt, $1.id) }
    }

    /// Problems with at least one finished session, for the library's practiced filter.
    /// Practice attempts count: the filter answers "have I seen this problem?", and practising
    /// it (hints, perhaps the solution) spoils it for a mock interview as much as an interview.
    public func practicedProblemIDs() -> Set<String> {
        Set(history().filter(\.isComplete).map(\.problem.id))
    }

    /// Everything saved for one session.
    public func load(id: String) throws -> SavedSession {
        let url = try directoryURL(id: id)
        let entry = try entry(at: url)
        let directory = SessionDirectory(url: url)
        return SavedSession(
            entry: entry,
            transcript: (try? SessionJSON.read([TranscriptEntry].self, from: directory.transcriptURL)) ?? [],
            codeSnapshots: directory.readCode(interviewLanguage: entry.record.language),
            notebook: try? SessionJSON.read(Notebook.self, from: directory.notebookURL),
            report: try? SessionJSON.read(Report.self, from: directory.reportURL),
            summary: entry.isLearn ? try? SessionJSON.read(LearnSummary.self, from: directory.summaryURL) : nil,
            reportInput: try? directory.readReportInput())
    }

    /// Removes a session directory and everything in it.
    public func delete(id: String) throws {
        try FileManager.default.removeItem(at: try directoryURL(id: id))
    }

    private func directoryURL(id: String) throws -> URL {
        // A plain child name only: no separators, no "..".
        guard !id.isEmpty, !id.contains("/"), !id.hasPrefix(".") else { throw SessionStoreError.notFound(id: id) }
        let url = root.appending(path: id, directoryHint: .isDirectory)
        var isDirectory: ObjCBool = false
        guard FileManager.default.fileExists(atPath: url.path, isDirectory: &isDirectory), isDirectory.boolValue else {
            throw SessionStoreError.notFound(id: id)
        }
        return url
    }

    private func entry(at url: URL) throws -> SessionHistoryEntry {
        let directory = SessionDirectory(url: url)
        let record: SessionRecord
        do {
            record = try SessionJSON.read(SessionRecord.self, from: directory.configURL)
        } catch {
            throw SessionStoreError.unreadable(id: directory.id, reason: error.localizedDescription)
        }
        let outcome = try? SessionJSON.read(SessionOutcome.self, from: directory.outcomeURL)
        let practice = record.kind == .practice ? directory.readPractice() : nil
        // Only a practice not yet finished can be kept: a `resume.json` left beside a `practice.json` is the end of a Finish cut short.
        let kept = record.kind == .practice && practice == nil ? directory.readResume() : nil
        return SessionHistoryEntry(id: directory.id, directory: url, record: record, outcome: outcome, practice: practice, kept: kept)
    }
}

/// JSON files in a session directory: pretty-printed with sorted keys (readable, stable diffs),
/// ISO 8601 dates, written atomically.
enum SessionJSON {
    static func write<T: Encodable>(_ value: T, to url: URL) throws {
        try encode(value).write(to: url, options: .atomic)
    }

    static func read<T: Decodable>(_ type: T.Type, from url: URL) throws -> T {
        try decode(type, from: Data(contentsOf: url))
    }

    static func read<T: Backfilled>(_ type: T.Type, from url: URL) throws -> T {
        try decode(type, from: Data(contentsOf: url))
    }

    static func encode<T: Encodable>(_ value: T) throws -> Data {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
        encoder.dateEncodingStrategy = .iso8601
        return try encoder.encode(value)
    }

    static func decode<T: Decodable>(_ type: T.Type, from data: Data) throws -> T {
        try decoder.decode(type, from: data)
    }

    /// A file an older build wrote may lack keys this build added; they are filled in first.
    static func decode<T: Backfilled>(_ type: T.Type, from data: Data) throws -> T {
        try Backfill.decode(type, from: data, decoder: decoder)
    }

    private static var decoder: JSONDecoder {
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        return decoder
    }
}
