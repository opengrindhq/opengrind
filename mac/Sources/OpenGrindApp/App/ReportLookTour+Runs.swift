import Foundation
import OpenGrindCore
import OpenGrindSession

/// The report-look tour's online assessment: one run with its two parts, for the assessment's own page. Part 1 is a coding practice
/// that passed every test; part 2 an app task submitted with some tests failing. Every name and number here is made up so the page can
/// be looked at.
@MainActor
extension ReportLookTour {
    /// The pages to photograph, by name and `historyPath` token ("run-<uuid>").
    static func saveRunSamples(_ store: SessionStore) -> [(name: String, id: String)] {
        let run = UUID()
        let started = Date().addingTimeInterval(-26 * 3_600)
        guard runCoding(store, run: run, started: started) != nil,
              runApp(store, run: run, started: started.addingTimeInterval(AssessmentRunPick.codingMinutes * 60)) != nil else { return [] }
        return [("assessment-run", HistoryPage.run(run).token)]
    }

    private static func runCoding(_ store: SessionStore, run: UUID, started: Date) -> String? {
        var dossier = codingDossier
        dossier.id = "sample-assessment-coding"
        dossier.title = "Sample Assessment Question"
        var record = SessionRecord.practice(
            startedAt: started, problem: dossier, isRandom: true, language: .python, targetMinutes: AssessmentRunPick.codingMinutes,
            candidateName: nil, settings: OpenGrindSettings())
        record.run = AssessmentRunMark(id: run, part: 1, minutes: AssessmentRunPick.codingMinutes)
        let runs = [tally(1, 3, at: 840), tally(3, 3, at: 1_260), tally(16, 16, hidden: 13, at: 1_980)]
        var outcome = PracticeOutcome(
            endedAt: started.addingTimeInterval(2_000), timeTaken: 1_990, timerUsed: true, targetMinutes: AssessmentRunPick.codingMinutes,
            lastRun: runs.last, lastSubmit: nil, runs: runs.count, submits: 0,
            finalCode: "def sample(values):\n    # Sample code for looking at the page.\n    return sorted(values)[:3]\n",
            hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        outcome.runLog = runs
        return try? store.savePractice(record, outcome: outcome).id
    }

    private static func runApp(_ store: SessionStore, run: UUID, started: Date) -> String? {
        var dossier = codingDossier
        dossier.id = "sample-assessment-app"
        dossier.title = "Sample App Task"
        var record = SessionRecord.practice(
            startedAt: started, problem: dossier, isRandom: true, language: .java, targetMinutes: AssessmentRunPick.appMinutes,
            candidateName: nil, settings: OpenGrindSettings())
        record.codebaseFormat = .assessment
        record.run = AssessmentRunMark(id: run, part: 2, minutes: AssessmentRunPick.appMinutes)
        let submitted = tally(6, 14, hidden: 10, at: 3_120)
        let judged: [String: Any] = [
            "at": 3_120.0, "status": "failed",
            "phases": [["stage": "build", "passed": 6, "total": 14]],
            "result": ["cases": [] as [Any], "language": "java", "status": "failed", "wallTimeMs": 1_400.0],
            "outcomes": [
                ["phase": "build", "title": "Add the waiting list", "examples": ["passed": 4, "total": 4], "hidden": ["passed": 2, "total": 10],
                 "large": ["passed": 0, "total": 0]],
            ],
        ]
        guard let data = try? JSONSerialization.data(withJSONObject: judged),
              let submission = try? JSONDecoder().decode(CodebaseAttempt.Run.self, from: data) else { return nil }
        let log = [(600, 1, 4), (1_500, 2, 4), (2_400, 2, 4)].enumerated().map { index, run in
            CodebaseWorkLogLine(id: index + 1, at: run.0 * 1_000, action: .run(phase: "build", passed: run.1, of: run.2))
        }
        let files = ["Main.java": "/** Sample project for looking at the page. */\npublic class Main {\n    public static void main(String[] args) {}\n}\n"]
        let project = BuildProject(language: .java, files: files, entry: "Main.java")
        let attempt = CodebaseAttempt(
            question: dossier.id, format: .assessment, language: .java, project: project, phasesOpened: ["build"], phasesPassed: [],
            answers: [:], chat: [], log: log, lastRun: nil, submission: submission, seconds: 3_130)
        var outcome = PracticeOutcome(
            endedAt: started.addingTimeInterval(3_130), timeTaken: 3_130, timerUsed: false, targetMinutes: AssessmentRunPick.appMinutes,
            lastRun: nil, lastSubmit: submitted, runs: log.count, submits: 1, finalCode: files["Main.java"] ?? "", hintsRevealed: [],
            solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        outcome.codebaseFormat = .assessment
        outcome.phasesPassed = []
        guard let directory = try? store.savePractice(record, outcome: outcome, project: project, start: project) else { return nil }
        try? directory.writeCodebase(attempt)
        return directory.id
    }
}
