import Foundation
import OpenGrindCore
import OpenGrindSession

/// One phase's planned and actual time, for the report's "timeline vs time plan".
struct PhaseTiming: Equatable, Identifiable {
    var phase: Phase
    /// Seconds the scaled time plan gave the phase.
    var planned: TimeInterval
    /// When the phase began, seconds into the interview; nil if it never happened.
    var start: TimeInterval?
    /// Seconds spent in it; nil if it never happened.
    var actual: TimeInterval?
    var id: Phase { phase }

    /// Positive when the phase ran over its plan.
    var overrun: TimeInterval? { actual.map { $0 - planned } }

    /// Every plannable phase in order, with the actual time from the engine's phase marks: a
    /// phase lasts until the next mark (or the end of the interview). Skipped phases have no
    /// actual time. Marks for `notStarted`/`ended` only bound the others.
    static func rows(marks: [PhaseMark], plan: TimePlan, elapsed: TimeInterval) -> [PhaseTiming] {
        let ordered = marks.sorted { $0.at < $1.at }
        let phases: [Phase] = Phase.plannable
        return phases.map { phase in
            let planned = plan.minutes(for: phase) * 60
            guard let index = ordered.firstIndex(where: { $0.phase == phase }) else {
                return PhaseTiming(phase: phase, planned: planned, start: nil, actual: nil)
            }
            let start = ordered[index].at
            let end = ordered[(index + 1)...].first { $0.phase != phase }?.at ?? max(elapsed, start)
            return PhaseTiming(phase: phase, planned: planned, start: start, actual: max(0, end - start))
        }
    }
}

/// A walkthrough's move to a lesson step: its number from 1, its title, and when, seconds in.
struct LessonMark: Equatable, Sendable {
    var number: Int
    var title: String
    var at: TimeInterval
}

/// Everything the report screen and the Markdown export show about one finished session,
/// gathered from what was saved (`SavedSession`), so a report just written and one opened
/// from History look the same.
struct ReportDocument: Equatable, Sendable {
    var sessionID: String
    var directory: URL?
    var problem: SessionProblem
    var isRandom: Bool
    var startedAt: Date
    /// The language the interview ended in: the final code's.
    var language: CodeLanguage
    /// The language it started in, when the editor was switched; nil otherwise.
    var startLanguage: CodeLanguage?
    /// The drafts of other languages kept in the session folder.
    var otherDrafts: [CodeDraft] = []
    var mode: IOMode
    var strictness: Strictness
    var durationMinutes: Double
    var interviewerName: String
    var outcome: SessionOutcome?
    var report: Report?
    /// A Learn session: its page is the summary, not a report.
    var isLearn = false
    var summary: LearnSummary?
    var transcript: [TranscriptEntry]
    var finalCode: String?
    var lastRun: RunResult?
    /// Every test run, for the session's lanes.
    var testRuns: [TestRunRecord] = []
    /// When the code was seen to change, seconds in.
    var codeChanges: [TimeInterval] = []
    var phaseTimings: [PhaseTiming]
    /// The whiteboard's last picture (`board.png`), when the candidate drew.
    var boardImage: Data?
    /// When the candidate's board settled on a new picture, and when the interviewer drew on it, seconds in (`events.jsonl`).
    var boardChanges: [TimeInterval] = []
    var interviewerDrew: [TimeInterval] = []
    /// A Learn session's board as each phase ended (`boards/`); empty data is a cleared board. None before 27 Nov.
    var stageBoards: [Phase: Data] = [:]
    /// A walkthrough's steps as the lesson moved to each, in order (`events.jsonl` lessonStep); empty for any other session.
    var lessonSteps: [LessonMark] = []
    /// A walkthrough's board as each step ended, by the step's number (`boards/step-N.png`), the last board that held anything in the step; empty data is a board clear for the whole step.
    var stepBoards: [Int: Data] = [:]
    /// A Build round's files against the start, which was the entry file's starter alone; nil for one file.
    var changes: ProjectChanges?
    /// Whether `ReportInput` was saved, so the report can be (re)written.
    var canWriteReport: Bool

    init(saved: SavedSession) {
        let record = saved.entry.record
        sessionID = saved.entry.id
        directory = saved.entry.directory
        problem = record.problem
        isRandom = record.isRandom
        startedAt = record.startedAt
        language = saved.entry.language
        startLanguage = language == record.language ? nil : record.language
        otherDrafts = saved.directory.readDrafts()
        mode = record.mode
        strictness = record.strictness
        durationMinutes = record.durationMinutes
        interviewerName = record.interviewerName
        outcome = saved.entry.outcome
        report = saved.report
        isLearn = saved.entry.record.kind.speaksWithTeacher
        summary = saved.summary
        transcript = saved.transcript.isEmpty ? (saved.reportInput?.transcript ?? []) : saved.transcript
        finalCode = saved.reportInput?.codeTimeline.last?.code ?? saved.codeSnapshots.last?.code
        lastRun = saved.reportInput?.testRuns.last?.result
        testRuns = saved.reportInput?.testRuns ?? []
        codeChanges = (saved.reportInput?.codeTimeline ?? saved.codeSnapshots).map(\.at)
        boardImage = try? Data(contentsOf: saved.directory.boardImageURL)
        for event in (try? saved.events()) ?? [] {
            switch event.kind {
            // Only your own pictures: one whose only change was the interviewer's drawing is in `interviewerDrew`.
            case .boardChanged(_, _, _, _, let byCandidate): if byCandidate != false { boardChanges.append(event.t) }
            case .interviewerDrew: interviewerDrew.append(event.t)
            case .lessonStep(let number, let title): lessonSteps.append(LessonMark(number: number, title: title, at: event.t))
            default: break
            }
        }
        if isLearn { stageBoards = saved.directory.readStageBoards() }
        if isLearn, !lessonSteps.isEmpty { stepBoards = Self.readStepBoards(saved.directory.stageBoardsDirectory, steps: lessonSteps) }
        if let dossier = saved.reportInput?.config.dossier, dossier.format == .build, let finalCode {
            changes = Self.buildChanges(finalCode: finalCode, dossier: dossier, language: language)
        }
        let plan = saved.reportInput?.config.timePlan ?? TimePlan.standard45.scaled(to: record.durationMinutes)
        phaseTimings = PhaseTiming.rows(
            marks: saved.reportInput?.phaseTimeline ?? [], plan: plan,
            elapsed: saved.reportInput?.elapsed ?? saved.entry.outcome?.elapsed ?? 0)
        // The report input is all a report needs; a missing outcome (the app quit while the
        // report was being written) is rebuilt from it when the report is written.
        canWriteReport = saved.reportInput != nil
    }

    /// The result the session kept in memory, for when nothing could be saved or read back:
    /// a full disk mustn't cost the user a report that was already written.
    init(result: SessionResult, setup: InterviewSetup, phaseMarks: [PhaseMark]) {
        sessionID = result.directory?.id ?? "unsaved"
        directory = result.directory?.url
        problem = result.problem
        isRandom = setup.isRandom
        startedAt = result.outcome.endedAt.addingTimeInterval(-result.outcome.elapsed)
        language = result.outcome.finalLanguage ?? setup.language
        startLanguage = language == setup.language ? nil : setup.language
        mode = setup.mode
        strictness = setup.strictness
        durationMinutes = setup.durationMinutes
        interviewerName = setup.interviewerName
        outcome = result.outcome
        report = result.report
        isLearn = setup.isLearn
        summary = result.summary
        transcript = result.transcript
        finalCode = result.finalCode
        lastRun = result.lastRun
        boardImage = result.directory.flatMap { try? Data(contentsOf: $0.boardImageURL) }
        phaseTimings = PhaseTiming.rows(marks: phaseMarks, plan: setup.engineConfig.timePlan, elapsed: result.outcome.elapsed)
        // `InterviewSession.retryReport()` works from the input it holds in memory.
        canWriteReport = true
    }

    /// A walkthrough's step pictures, `step-N.png` beside the phases' in `boards/`, for the steps the lesson reached.
    static func readStepBoards(_ folder: URL, steps: [LessonMark]) -> [Int: Data] {
        var out: [Int: Data] = [:]
        for number in Set(steps.map(\.number)) {
            if let png = try? Data(contentsOf: folder.appending(path: stepBoardName(number), directoryHint: .notDirectory)) { out[number] = png }
        }
        return out
    }

    /// The file a walkthrough's step picture is kept in, inside `boards/`.
    static func stepBoardName(_ number: Int) -> String { "step-\(number).png" }

    /// A Build round's project as the interview left it, against its start: the entry file's starter and nothing else.
    static func buildChanges(finalCode: String, dossier: ProblemDossier, language: CodeLanguage) -> ProjectChanges {
        let entry = BuildProject.entryFile(for: language, signature: dossier.signature)
        return ProjectChanges(
            // A Build round's starter is project text with the entry file's header, read the same way as the end.
            start: BuildProjectText.files(in: ProblemCatalog.starterCode(for: dossier, language: language), entry: entry),
            end: BuildProjectText.files(in: finalCode, entry: entry), entry: entry)
    }

    var title: String { problem.title }
    var format: SessionFormat { problem.sessionFormat }
    var designRound: DesignRound { problem.designRound }
    /// A system design session: a board and a conversation, no code and no tests.
    var isDesign: Bool { format == .systemDesign }

    /// The transcript line to scroll to for evidence at `minute`: the last line that started
    /// at or before it (a quote is said during a line), else the first line.
    static func entryID(nearMinute minute: Double, in transcript: [TranscriptEntry]) -> UUID? {
        let seconds = minute * 60
        return (transcript.last { $0.start <= seconds + 0.5 } ?? transcript.first)?.id
    }
}
