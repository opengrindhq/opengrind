import Foundation
import OpenGrindCore
import OpenGrindSession

/// The report-look tour's remaining kinds: an ML system design report, a Build interview report, and a practice attempt with
/// hints, the solution, a language switch and a joined help session. Every name, number and line is made up so the pages can be
/// looked at; none of it is anyone's session.
@MainActor
extension ReportLookTour {
    static func saveMoreSamples(_ store: SessionStore) -> [(name: String, id: String)] {
        var out: [(String, String)] = []
        if let id = mlDesign(store) { out.append(("design-ml", id)) }
        if let id = buildInterview(store) { out.append(("build-interview", id)) }
        if let id = helpedPractice(store) { out.append(("practice-help", id)) }
        return out
    }

    private static func mlDesign(_ store: SessionStore) -> String? {
        var dossier = designDossier
        dossier.id = "sample-ml"
        dossier.title = "Sample ML System Design Question"
        dossier.design = DesignNotes(level: "medium", track: "ML system design", trackID: "ml")
        dossier.timePlan = DesignRound.ml.timePlan
        for (index, scores) in [[2, 3, 2, 2, 3, 3], [3, 3, 3, 2, 3, 3]].enumerated() {
            _ = save(store, dossier: dossier, started: Date().addingTimeInterval(Double(index - 6) * 86_400),
                     report: designReport(scores: scores, overall: .leanNoHire, round: .ml), transcript: [], runs: [])
        }
        // No board of its own: the report shows the sample reference alone, labelled Reference.
        return save(store, dossier: dossier, started: Date().addingTimeInterval(-600),
                    report: designReport(scores: [4, 3, 4, 2, 3, 4], overall: .leanHire, round: .ml), transcript: sampleTranscriptShort(), runs: [])
    }

    private static func buildInterview(_ store: SessionStore) -> String? {
        var dossier = codingDossier
        dossier.id = "sample-build"
        dossier.title = "Sample Build Question"
        dossier.buildRound = BuildRoundNotes(format: .implementation)
        let project = BuildProject(language: .python, files: [
            "solution.py": "from store import Store\n\n\nclass Sample:\n    def __init__(self):\n        self.store = Store()\n\n    def add(self, item):\n        self.store.put(item)\n\n    def count(self):\n        return self.store.size()\n",
            "store.py": "class Store:\n    \"\"\"Sample file for looking at the page.\"\"\"\n\n    def __init__(self):\n        self.items = []\n\n    def put(self, item):\n        self.items.append(item)\n\n    def size(self):\n        return len(self.items)\n",
            "rules.py": "def allowed(item):\n    return item is not None\n",
        ], entry: "solution.py")
        for (index, scores) in [[2, 2, 3, 2, 2, 3], [3, 3, 3, 3, 3, 3]].enumerated() {
            _ = save(store, dossier: dossier, started: Date().addingTimeInterval(Double(index - 8) * 86_400),
                     report: codingReport(scores: scores, overall: .leanNoHire, format: .build), transcript: [], runs: [])
        }
        // The class design on the board, beside the sample reference behind "Yours | Reference".
        return save(store, dossier: dossier, started: Date().addingTimeInterval(-1_200),
                    report: codingReport(scores: [4, 3, 4, 3, 2, 4], overall: .leanHire, format: .build),
                    transcript: sampleTranscriptShort(), runs: sampleRuns(), code: BuildProjectText.text(project), board: sampleDesignPicture(build: true))
    }

    private static func helpedPractice(_ store: SessionStore) -> String? {
        let started = Date().addingTimeInterval(-9_000)
        // The help session: the teacher joined for a few minutes, 10 minutes into the attempt.
        var helpRecord = SessionRecord(
            sessionID: UUID(), startedAt: started.addingTimeInterval(600), problem: SessionProblem(codingDossier), isRandom: false,
            language: .python, durationMinutes: 45, strictness: .standard, mode: .text, interviewerName: "Sam", candidateName: nil,
            settings: OpenGrindSettings(), voiceUsed: nil)
        helpRecord.kind = .help
        let lines = [
            TranscriptEntry(speaker: .interviewer, text: "Sample line: what have you tried so far?", start: 2, end: 6),
            TranscriptEntry(speaker: .candidate, text: "Sample line: a loop over every pair, and it is too slow.", start: 9, end: 16),
            TranscriptEntry(speaker: .interviewer, text: "Sample line: what would you need to remember to skip the second loop?", start: 20, end: 27),
            TranscriptEntry(speaker: .candidate, text: "Sample line: the values I have already seen.", start: 33, end: 38),
        ]
        guard let help = try? store.create(helpRecord) else { return nil }
        try? help.writeTranscript(lines)
        try? help.writeOutcome(SessionOutcome(
            endedAt: helpRecord.startedAt.addingTimeInterval(300), endReason: .completed, elapsed: 300, lastPhase: .wrapUp, overall: nil,
            reportError: nil, lastRun: nil, cost: .empty, latency: .empty))

        let record = SessionRecord.practice(
            startedAt: started, problem: codingDossier, isRandom: false, language: .python, targetMinutes: 30, candidateName: nil,
            settings: OpenGrindSettings())
        let runs = [tally(0, 3, at: 300), tally(1, 3, at: 520), tally(1, 3, at: 1_030), tally(14, 22, hidden: 19, at: 1_350), tally(22, 22, hidden: 19, at: 1_700)]
        var outcome = PracticeOutcome(
            endedAt: started.addingTimeInterval(1_900), timeTaken: 1_900, timerUsed: true, targetMinutes: 30, lastRun: runs.last, lastSubmit: nil,
            runs: runs.count, submits: 0, finalCode: "def sample(values):\n    seen = set()\n    for v in values:\n        if v in seen:\n            return v\n        seen.add(v)\n    return None\n",
            hintsRevealed: [PracticeHint(level: 1, text: "Sample hint: what would let you check a value without a second loop?", at: 420),
                            PracticeHint(level: 2, text: "Sample hint: a set answers membership in constant time.", at: 1_100)],
            solutionShown: true, solutionShownAt: 1_250, continuedFrom: nil)
        outcome.runLog = runs
        outcome.helpSessions = [help.id]
        outcome.languageSwitches = [LanguageSwitch(at: 700, from: .python, to: .cpp), LanguageSwitch(at: 880, from: .cpp, to: .python)]
        return try? store.savePractice(record, outcome: outcome).id
    }

    private static func sampleTranscriptShort() -> [TranscriptEntry] {
        var lines: [TranscriptEntry] = []
        var at = 8.0
        for index in 0..<32 {
            lines.append(TranscriptEntry(speaker: .interviewer, text: "Sample question \(index).", start: at, end: at + 5))
            at += 7
            lines.append(TranscriptEntry(speaker: .candidate, text: "Sample answer \(index).", start: at, end: at + 28))
            at += 52
        }
        return lines
    }
}
