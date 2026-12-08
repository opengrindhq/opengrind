import AppKit
import Foundation
import OpenGrindCore
import OpenGrindSession

/// `--report-look --demo --snapshots=<dir>`: sample reports and attempts saved under the demo's data root, the
/// report screen (coding, system design, ML design, Build) and the attempt pages (a practice, one with hints, help and a language
/// switch, a Build practice, a Codebase Interview, a With AI review, an On your own attempt) and two Learn summaries (a whole lesson,
/// with one step's board opened, and a short one with no board) photographed in light and dark, at the top and further down. Each scored
/// sample has earlier reports on the same question, so its rows show a change and a line and its verdict scale the last one dashed;
/// the design and Build samples have a board and a made-up reference figure. Every number and quote here is invented so the screen
/// can be looked at; none of it reaches real data.
@MainActor
enum ReportLookTour {
    static func run(_ app: AppModel) async {
        try? await Task.sleep(for: .seconds(1))
        for entry in sampleQuestions { app.listedForTests[entry.id] = entry }
        let ids = saveSamples(app.store)
        _ = saveProgressSamples(app.store)
        // Your progress is a page with no session of its own: its token stands where a session's id would.
        let pages = saveRunSamples(app.store) + (HistoryPage.showsProgress ? [("progress", HistoryPage.progressToken)] : [])
        let attempts = saveAttemptSamples(app.store) + saveMoreSamples(app.store) + saveLearnSamples(app.store) + pages
        await app.reloadHistory()
        guard let directory = app.options.snapshotDirectory else { return }
        app.go(.history)
        // A wide window, a common laptop one (its first screen only: a scored report's verdict, radar and where to focus must be
        // in it), and the narrowest the library allows.
        for (size, label) in [(NSSize(width: 1800, height: 1000), "large"), (NSSize(width: 1440, height: 900), "mid"), (NSSize(width: 1100, height: 760), "small")] {
            NSApp.windows.first(where: \.isVisible)?.setContentSize(size)
            for appearance in [AppAppearance.light, .dark] {
                app.appearance = appearance
                let suffix = "\(label)-\(appearance == .light ? "light" : "dark")"
                // Anything already saved under this data root (a real run copied here) is looked at too.
                let others = app.history.filter { !$0.problem.id.hasPrefix(samplePrefix) }.map { ($0.isLearn ? "real-learn" : "real-interview", $0.id) }
                for (name, id) in [("dsa", ids.coding), ("design", ids.design)] + attempts + others {
                    app.historyPath = [id]
                    try? await Task.sleep(for: .seconds(2.2))
                    await WindowSnapshot.saveAll("report-\(name)-top-\(suffix)", into: directory)
                    if label == "mid" {
                        app.historyPath = []
                        try? await Task.sleep(for: .seconds(0.6))
                        continue
                    }
                    if name == "learn" {
                        // A step's board opened larger.
                        NotificationCenter.default.post(name: LearnStepBoards.tourOpen, object: true)
                        try? await Task.sleep(for: .seconds(1.2))
                        await WindowSnapshot.saveAll("report-\(name)-step-\(suffix)", into: directory)
                        NotificationCenter.default.post(name: LearnStepBoards.tourOpen, object: false)
                        try? await Task.sleep(for: .seconds(0.8))
                    }
                    scroll(by: 760)
                    try? await Task.sleep(for: .seconds(0.5))
                    await WindowSnapshot.saveAll("report-\(name)-middle-\(suffix)", into: directory)
                    scroll(by: 760)
                    try? await Task.sleep(for: .seconds(0.5))
                    await WindowSnapshot.saveAll("report-\(name)-lower-\(suffix)", into: directory)
                    app.historyPath = []
                    try? await Task.sleep(for: .seconds(0.6))
                }
            }
        }
        NSApp.terminate(nil)
    }

    /// Every sample session, saved under `store`'s data root in the order `run` saves them, by name: `coding`, `design`, `practice`,
    /// `build-practice`, `codebase`, `codebase-review`, `codebase-own`, `design-ml`, `build-interview`, `practice-help`, `learn` and
    /// `learn-short`. The shared tour's report stops (`shared/tour.json`) open these.
    static func saveAllSamples(_ store: SessionStore) -> [String: String] {
        let ids = saveSamples(store)
        var all = ["coding": ids.coding, "design": ids.design]
        for (name, id) in saveAttemptSamples(store) + saveMoreSamples(store) + saveLearnSamples(store) + saveProgressSamples(store)
            + saveRunSamples(store) { all[name] = id }
        return all
    }

    private static func scroll(by y: CGFloat) {
        guard let root = NSApp.windows.first(where: \.isVisible)?.contentView else { return }
        func all(_ view: NSView) -> [NSScrollView] { ((view as? NSScrollView).map { [$0] } ?? []) + view.subviews.flatMap(all) }
        for scroller in all(root) where scroller.documentView.map({ $0.frame.height > scroller.frame.height + 200 }) == true {
            let top = scroller.contentView.bounds.origin.y
            // Not past the page's end: a page shorter than two steps would otherwise be photographed empty.
            let end = max(0, (scroller.documentView?.frame.height ?? 0) - scroller.contentView.bounds.height)
            scroller.contentView.scroll(to: NSPoint(x: 0, y: min(top + y, end)))
            scroller.reflectScrolledClipView(scroller.contentView)
        }
    }

    /// Sample sessions with invented reports, saved under `store`'s data root: the demo's here,
    /// the click tour's own scratch folder in `ClickTour.prepare`.
    static func saveSamples(_ store: SessionStore) -> (coding: String, design: String) {
        let now = Date()
        // Earlier reports, for the trend lines.
        let history: [[Int]] = [[2, 3, 1, 2, 3], [3, 3, 2, 2, 3], [3, 4, 2, 3, 3]]
        for (index, scores) in history.enumerated() {
            _ = save(store, dossier: codingDossier, started: now.addingTimeInterval(Double(index - 5) * 86_400),
                     report: codingReport(scores: scores, overall: .leanNoHire), transcript: [], runs: [])
        }
        let coding = save(store, dossier: codingDossier, started: now.addingTimeInterval(-3_600),
                          report: codingReport(scores: [4, 5, 2, 3, 4], overall: .leanHire),
                          transcript: sampleTranscript(), runs: sampleRuns())
        for (index, scores) in [[2, 2, 3, 2, 2, 3], [3, 2, 3, 3, 2, 3], [3, 3, 3, 3, 3, 4]].enumerated() {
            _ = save(store, dossier: designDossier, started: now.addingTimeInterval(Double(index - 9) * 86_400),
                     report: designReport(scores: scores, overall: .leanNoHire), transcript: [], runs: [])
        }
        // The last board, a small design, with the sample reference (`sampleReferenceFigure`) behind the report's "Yours | Reference".
        let design = save(store, dossier: designDossier, started: now,
                          report: designReport(scores: [5, 3, 4, 2, 3, 4], overall: .hire), transcript: sampleTranscript(), runs: [],
                          board: sampleDesignPicture(build: false))
        return (coding, design)
    }

    /// `board`: the final board's picture, for a design or Build sample.
    static func save(_ store: SessionStore, dossier: ProblemDossier, started: Date, report: Report,
                     transcript: [TranscriptEntry], runs: [TestRunRecord], code: String? = nil, board: Data? = nil) -> String {
        let record = SessionRecord(
            sessionID: UUID(), startedAt: started, problem: SessionProblem(dossier), isRandom: false, language: .python,
            durationMinutes: 45, strictness: .standard, mode: .voice, interviewerName: "Sam", candidateName: nil,
            settings: OpenGrindSettings(), voiceUsed: nil)
        guard let directory = try? store.create(record) else { return "" }
        let config = InterviewConfig(dossier: dossier, durationMinutes: 45)
        let marks = zip(Phase.plannable, [0, 60, 300, 780, 1_680, 2_220, 2_520.0]).map { PhaseMark(phase: $0, at: $1) }
        let input = ReportInput(config: config, transcript: transcript, codeTimeline: dossier.isDesign ? [] : (0..<14).map {
            CodeSnapshot(at: 800 + Double($0) * 62, code: code ?? "line \($0)")
        }, testRuns: runs, evidence: [], finalNotebook: nil, phaseTimeline: marks, hintLevelGiven: 1, endReason: .completed, elapsed: 2_610)
        try? directory.writeTranscript(transcript)
        try? directory.writeReportInput(input)
        try? directory.writeReport(report)
        if let board { try? board.write(to: directory.boardImageURL, options: .atomic) }
        try? directory.writeOutcome(SessionOutcome(
            endedAt: started.addingTimeInterval(2_610), endReason: .completed, elapsed: 2_610, lastPhase: .wrapUp, overall: report.overall,
            reportError: nil, lastRun: nil, cost: .empty, latency: .empty))
        return directory.id
    }

    static func sampleTranscript() -> [TranscriptEntry] {
        var lines: [TranscriptEntry] = []
        var at = 8.0
        for index in 0..<46 {
            let long = index % 5 == 2
            lines.append(TranscriptEntry(speaker: .interviewer, text: "Sample question \(index).", start: at, end: at + 5))
            at += 7
            lines.append(TranscriptEntry(speaker: .candidate, text: "Sample answer \(index).", start: at, end: at + (long ? 62 : 24)))
            at += long ? 72 : 44
        }
        return lines
    }

    static func sampleRuns() -> [TestRunRecord] {
        zip([1_390.0, 1_610, 1_790, 2_010], [(2, 7), (5, 7), (6, 7), (7, 7)]).map { at, counts in
            let cases = (0..<counts.1).map { i in
                CaseResult(testID: "t\(i)", passed: i < counts.0, visible: i < 2, args: [], expected: .null, actual: .null)
            }
            return TestRunRecord(at: at, code: "", result: RunResult(
                status: counts.0 == counts.1 ? .passed : .failed, language: .python, cases: cases, wallTimeMs: 40))
        }
    }

    static func codingReport(scores: [Int], overall: Report.HireSignal, format: SessionFormat = .coding) -> Report {
        let rows = zip(RubricDimension.dimensions(for: format), scores).map { dimension, score in
            Report.DimensionAssessment(
                dimension: dimension, signal: signal(score), score: score,
                summary: "Sample text for looking at the screen. It runs to about two lines so the row shows its real height and rhythm.",
                evidence: [Report.EvidenceQuote(minute: 12.5, quote: "A sample quote, for the look of it.", comment: "Why a quote like this would matter.")])
        }
        return Report(
            overall: overall, headline: "Sample report for looking at the screen. Reached the optimal idea with one nudge, wrote it cleanly, but tested only after being asked.",
            dimensions: rows,
            strengths: [
                Report.Insight(title: "Clean code on the first pass", detail: "Sample detail: the loop and its names read clearly, and the first run nearly passed.", dimension: .coding, minute: 23),
                Report.Insight(title: "Stated complexity unprompted", detail: "Sample detail: gave time and space before starting, and both were right.", dimension: .complexity, minute: 11),
            ],
            focusAreas: [
                Report.Insight(title: "Test before saying done", detail: "Sample detail: the empty case failed on the first run, and a trace would have shown it.", dimension: .testing, minute: 29, nextTime: "Trace one normal and one edge case aloud before you run anything."),
                Report.Insight(title: "Ask about input size early", detail: "Sample detail: the limits only came up after the approach was chosen.", dimension: .communication, nextTime: "Ask for the input limits in your first minute."),
            ],
            timeline: [
                .init(minute: 1, phase: .clarify, event: "Asked about duplicates and the empty case."),
                .init(minute: 9, phase: .approach, event: "Moved from the brute force to one pass, after one nudge."),
                .init(minute: 23, phase: .coding, event: "First run: 2 of 7."),
                .init(minute: 33, phase: .testing, event: "All 7 pass."),
            ],
            optimalSolution: .init(name: "One pass", idea: "Sample idea.", timeComplexity: "O(n)", spaceComplexity: "O(1)", explanation: "Sample explanation.", code: "def sample():\n    pass", comparedToCandidate: "The same idea."))
    }

    static func designReport(scores: [Int], overall: Report.HireSignal, round: DesignRound = .hld) -> Report {
        let rows = zip(RubricDimension.dimensions(for: .systemDesign, round: round), scores).map { dimension, score in
            Report.DimensionAssessment(
                dimension: dimension, signal: signal(score), score: score,
                summary: "Sample text for looking at the screen. It runs to about two lines so the row shows its real height and rhythm.",
                evidence: [Report.EvidenceQuote(minute: 18, quote: "A sample quote, for the look of it.", comment: "Why a quote like this would matter.")])
        }
        return Report(
            overall: overall, headline: "Sample report for looking at the screen. Scoped the problem well and drew a sound design, but stayed on the surface when pushed on one part.",
            dimensions: rows,
            strengths: [Report.Insight(title: "Split reads from writes early", detail: "Sample detail: named the read to write ratio and let it shape the design.", dimension: .requirements, minute: 4)],
            focusAreas: [Report.Insight(title: "Go one level deeper when pushed", detail: "Sample detail: named a cache without saying what happens when it misses or goes stale.", dimension: .deepDive, minute: 27, nextTime: "For each part you add, say how it fails and what you do then.")],
            timeline: [.init(minute: 4, phase: .clarify, event: "Fixed the scale."), .init(minute: 19, phase: .coding, event: "The first full diagram.")],
            optimalSolution: .init(name: "A reference design", idea: "Sample idea.", timeComplexity: "", spaceComplexity: "", explanation: "Sample explanation.", code: "", comparedToCandidate: "Much the same at the top level."))
    }

    /// Every sample question's id starts with this; no catalog question's does.
    static let samplePrefix = "sample-"

    /// The reference figure a sample design or Build question shows beside its board: a made-up drawing in the chapter figures' own
    /// classes, so the toggle can be looked at. nil for a format with no design.
    static func sampleReferenceFigure(format: SessionFormat) -> String? {
        func box(_ x: Int, _ y: Int, _ w: Int, _ label: String, added: Bool = false) -> String {
            let stroke = added ? "var(--good)" : "var(--ink)"
            return "<rect x=\"\(x)\" y=\"\(y)\" width=\"\(w)\" height=\"40\" rx=\"8\" style=\"fill:var(--node);stroke:\(stroke);stroke-width:1.6\"/>"
                + "<text x=\"\(x + w / 2)\" y=\"\(y + 25)\" text-anchor=\"middle\" style=\"fill:\(stroke);font:600 13px -apple-system,sans-serif\">\(label)</text>"
        }
        func line(_ x1: Int, _ y1: Int, _ x2: Int, _ y2: Int) -> String {
            "<line x1=\"\(x1)\" y1=\"\(y1)\" x2=\"\(x2)\" y2=\"\(y2)\" style=\"stroke:var(--ink2);stroke-width:1.5\"/>"
        }
        let parts: [String]
        switch format {
        case .systemDesign:
            parts = [box(10, 130, 90, "Client"), box(140, 130, 100, "Load bal."), box(280, 50, 110, "Cache"), box(280, 130, 110, "Database"),
                     box(280, 210, 110, "Queue"), box(430, 130, 120, "Read replica", added: true),
                     line(100, 150, 140, 150), line(240, 145, 280, 75), line(240, 150, 280, 150), line(240, 155, 280, 230), line(390, 150, 430, 150)]
        case .build:
            parts = [box(20, 40, 140, "Sample"), box(220, 40, 140, "Store"), box(420, 40, 140, "Item"),
                     box(20, 190, 140, "Rules"), box(220, 190, 140, "Validator", added: true),
                     line(160, 60, 220, 60), line(360, 60, 420, 60), line(90, 80, 90, 190), line(290, 80, 290, 190)]
        default:
            return nil
        }
        return "<svg class=\"sd\" xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 580 280\" role=\"img\" aria-label=\"Sample reference\">"
            + parts.joined() + "</svg>"
    }

    static func signal(_ score: Int) -> Report.HireSignal {
        switch score {
        case 1: .noHire
        case 2: .leanNoHire
        case 3: .leanHire
        case 4: .hire
        default: .strongHire
        }
    }

    /// Also the click tour's question of your own, saved under its data root.
    static let codingDossier = ProblemDossier(
        id: "sample-coding", title: "Sample Coding Question", difficulty: .medium, topics: [], statement: "", examples: [], constraints: [],
        signature: .function(FunctionSignature(name: "sample", params: [], returns: .void)), clarifications: [], solutionLadder: [],
        wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: .standard45, rubric: [], neverReveal: [], vocabulary: [],
        interviewerNotes: "", provenance: "sample")

    static let designDossier: ProblemDossier = {
        var d = codingDossier
        d.id = "sample-design"
        d.title = "Sample System Design Question"
        d.timePlan = TimePlan(intro: 1, clarify: 4, approach: 5, coding: 10, testing: 15, followUps: 8, wrapUp: 2)
        d.design = DesignNotes(level: "medium", track: "High-level design")
        return d
    }()
}
