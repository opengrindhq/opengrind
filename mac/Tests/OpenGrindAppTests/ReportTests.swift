import Foundation
import OpenGrindCore
import OpenGrindLLM
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Report")
struct ReportTests {
    @Test func phaseTimingsCompareTheRunWithTheTimePlan() {
        let plan = TimePlan.standard45
        let marks = [
            PhaseMark(phase: .intro, at: 0), PhaseMark(phase: .clarify, at: 90), PhaseMark(phase: .coding, at: 400),
            PhaseMark(phase: .testing, at: 1900), PhaseMark(phase: .ended, at: 2000),
        ]
        let rows = PhaseTiming.rows(marks: marks, plan: plan, elapsed: 2000)
        #expect(rows.map(\.phase) == [.intro, .clarify, .approach, .coding, .testing, .followUps, .wrapUp])
        #expect(rows[0].planned == 120 && rows[0].actual == 90)
        #expect(rows[1].actual == 310)
        #expect(rows[2].actual == nil && rows[2].start == nil, "skipped straight to coding")
        #expect(rows[3].actual == 1500 && rows[3].overrun == 1500 - 18 * 60)
        #expect(rows[4].actual == 100, "ends at the `ended` mark")
        #expect(rows[5].actual == nil && rows[6].actual == nil)
    }

    @Test func theLastPhaseRunsToTheEndOfTheInterview() {
        let rows = PhaseTiming.rows(marks: [PhaseMark(phase: .intro, at: 0), PhaseMark(phase: .clarify, at: 60)],
                                    plan: .standard45, elapsed: 200)
        #expect(rows[1].actual == 140)
    }

    @Test func evidenceJumpsToTheLineSpokenAtThatMinute() {
        let lines = [
            TranscriptEntry(speaker: .interviewer, text: "Hi", start: 0),
            TranscriptEntry(speaker: .candidate, text: "Can it be empty?", start: 50),
            TranscriptEntry(speaker: .interviewer, text: "No.", start: 70),
        ]
        #expect(ReportDocument.entryID(nearMinute: 0.9, in: lines) == lines[1].id)
        #expect(ReportDocument.entryID(nearMinute: 1.2, in: lines) == lines[2].id)
        #expect(ReportDocument.entryID(nearMinute: 0, in: lines) == lines[0].id)
        #expect(ReportDocument.entryID(nearMinute: 1, in: []) == nil)
    }

    /// The `--demo` interview through a real `InterviewSession`, start to report, and the report
    /// screen's document and Markdown built from what was saved.
    @Test(.timeLimit(.minutes(10)))
    func theDemoInterviewRunsToAReportAndExports() async throws {
        let temp = TemporaryDirectory()
        let dossier = AppFixtures.dossier()
        let setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text)
        let store = SessionStore(root: temp.url)
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(DemoInterview.models(for: dossier, language: .python)), store: store,
                                      baseEngineSettings: DemoInterview.engineSettings))

        await session.prepare()
        guard case .ready = await session.state.status else {
            Issue.record("not ready: \(await session.state.status)")
            return
        }
        try await session.start()
        func interviewerLines() async -> Int {
            await session.latestSnapshot?.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count ?? 0
        }
        try await eventually { await interviewerLines() >= 1 }
        // One typed turn per scripted line until the interviewer says [END].
        for turn in 1..<DemoInterview.talkerLines.count {
            guard case .running = await session.state.status else { break }
            await session.send("Candidate turn \(turn).")
            try await eventually {
                if case .running = await session.state.status { return await interviewerLines() >= turn + 1 }
                return true
            }
        }
        try await eventually {
            if case .finished = await session.state.status { return true }
            return false
        }
        guard case .finished(let result) = await session.state.status else { return }
        #expect(result.outcome.endReason == .completed, "the scripted interviewer closed it")
        #expect(result.report?.overall == .leanHire)
        #expect(result.report?.headline.contains("Demo") == true, "the demo report says what it is")

        let saved = try store.load(id: try #require(result.directory?.id))
        let document = ReportDocument(saved: saved)
        #expect(document.title == "Pair With Gap")
        #expect(document.report == result.report)
        #expect(document.transcript.contains { $0.text == "Candidate turn 1." })
        #expect(document.phaseTimings.contains { $0.phase == .followUps && $0.actual != nil }, "the script reached follow-ups")
        #expect(document.canWriteReport)

        let markdown = ReportMarkdown.render(document)
        #expect(markdown.hasPrefix("# Pair With Gap\n"))
        for heading in ["## Overall: Lean hire", "## By dimension", "### Problem solving: ", "/5, Lean hire", "## Strengths",
                        "## Where to focus", "## Time plan", "## Optimal solution: Seen set", "## Transcript"] {
            #expect(markdown.contains(heading), "\(heading)")
        }
        #expect(!markdown.contains("Cost and latency"), "the debug drawer has those, not the report")
        #expect(markdown.contains(#/\*\*\d+:\d\d Sam:\*\* Hi, I'm Sam/#), "his first line, at the time it was said (a busy Mac is seconds in by then)")
        #expect(markdown.contains("You:** Candidate turn 1."))
        #expect(markdown.contains("```python\ndef has_pair_with_gap"))
        #expect(ReportMarkdown.suggestedFileName(document).hasSuffix(" Pair With Gap.md"))
    }

    /// Quotes are looked up in the session; a score left with none says so.
    @Test func aDimensionWithNoQuoteSaysSoInMarkdown() {
        let dossier = AppFixtures.dossier()
        let setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text)
        let input = ReportInput(
            config: InterviewConfig(dossier: dossier), transcript: [TranscriptEntry(speaker: .candidate, text: "Can k be zero?", start: 30)],
            codeTimeline: [], testRuns: [], evidence: [], finalNotebook: nil, phaseTimeline: [], hintLevelGiven: 0,
            endReason: .userEnded, elapsed: 600)
        let written = Report(
            overall: .leanHire, headline: "h",
            dimensions: [
                Report.DimensionAssessment(dimension: .communication, signal: .hire, summary: "Asked first.",
                                           evidence: [Report.EvidenceQuote(minute: 0.5, quote: "Can k be zero?", comment: "c", cite: "T1")]),
                Report.DimensionAssessment(dimension: .testing, signal: .leanHire, summary: "Tested little.",
                                           evidence: [Report.EvidenceQuote(minute: 9, quote: "I tested it all", comment: "c", cite: "T9")]),
            ],
            strengths: [], focusAreas: [], timeline: [], optimalSolution: .init(
                name: "n", idea: "i", timeComplexity: "t", spaceComplexity: "s", explanation: "e", code: "c", comparedToCandidate: "x"))
        func markdown(_ report: Report) -> String {
            let result = SessionResult(
                problem: SessionProblem(dossier), directory: nil,
                outcome: .provisional(from: input, endedAt: Date(), reportError: nil), report: report, transcript: input.transcript,
                finalCode: nil, lastRun: nil)
            return ReportMarkdown.render(ReportDocument(result: result, setup: setup, phaseMarks: []))
        }
        let checked = markdown(written.citing(input))
        #expect(checked.contains("Tested little.\n\n_\(Report.noQuoteLine)_"))
        #expect(!checked.contains("I tested it all"))
        #expect(checked.components(separatedBy: Report.noQuoteLine).count == 2, "only under the score that lost its quote")
        #expect(!markdown(written).contains(Report.noQuoteLine), "a report from before lookups reads as it did")
    }

    /// The model's complexity sentences keep one stop each, not their own and the join's.
    @Test func theComplexityKeepsOneStop() {
        #expect(ReportMarkdown.complexity(time: "O(n), one pass with O(1) per element.", space: "O(n) for every value except the last.")
            == "Time O(n), one pass with O(1) per element, space O(n) for every value except the last.")
        #expect(ReportMarkdown.complexity(time: "O(n)", space: "O(1)") == "Time O(n), space O(1).")
    }

    @Test func theDemoReportComesFromTheDossier() {
        let dossier = AppFixtures.dossier()
        let report = DemoInterview.report(for: dossier, language: .java)
        #expect(report.dimensions.map(\.dimension) == [.problemSolving])
        #expect(report.optimalSolution.name == "Seen set")
        #expect(report.optimalSolution.code.isEmpty, "the reference is Python only; nothing is invented for Java")
        #expect(DemoInterview.talkerLines.last?.hasPrefix("[END]") == true)
    }

    @MainActor
    @Test("The top shows up to three places to focus; the rest go below, numbered on")
    func focusOnTop() {
        let report = ReportLookTour.codingReport(scores: [4, 5, 2, 3, 4], overall: .leanHire)
        #expect(ScoredTop.focusShown == 3)
        #expect(ScoredTop.shownFocus(report, limit: 1) == (1, false))
        #expect(ScoredTop.shownFocus(report) == (2, false))
    }

    @MainActor
    @Test("A design's reference is framed to the figure's shape, never taller than the cap")
    func referenceFrame() {
        #expect(abs((DesignBoardPair.aspect(svg: "<svg viewBox=\"0 0 580 280\"></svg>") ?? 0) - 280.0 / 580.0) < 0.0001)
        #expect(DesignBoardPair.aspect(svg: "<svg viewBox='0,0,400,200'/>") == 0.5)
        #expect(DesignBoardPair.aspect(svg: "<svg width=\"10\"/>") == nil)
        #expect(DesignBoardPair.referenceHeight(width: 424, aspect: 0.5) == 224)
        #expect(DesignBoardPair.referenceHeight(width: 1200, aspect: 0.5) == DesignBoardPair.maxHeight)
        #expect(DesignBoardPair.referenceHeight(width: 600, aspect: nil) == DesignBoardPair.maxHeight)
    }

    @MainActor
    @Test("A sample design report has its board, the last report on the question, and each skill's change and line")
    func theTourShowsTheNewBlocks() throws {
        let store = SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-report").url))
        let ids = ReportLookTour.saveSamples(store)
        let history = store.history()
        let entry = try #require(history.first { $0.id == ids.design })
        let document = ReportDocument(saved: try store.load(id: ids.design))
        let report = try #require(document.report)
        #expect(document.boardImage != nil)
        #expect(ReportView.showsDesignSection(document, reference: nil), "a board alone still has its section")
        #expect(ReportView.showsDesignSection(document, reference: ReportLookTour.sampleReferenceFigure(format: document.format)))
        let earlier = try #require(EarlierScores.interview(before: ids.design, date: entry.date, problemID: entry.problem.id, in: history, store: store))
        #expect(earlier.overall == .leanNoHire && report.overall == .hire, "the scale lights one step and dashes another")
        let points = history.filter { $0.problem.id == entry.problem.id && $0.id != ids.design }.compactMap { other -> SkillTrendPoint? in
            guard let past = try? store.load(id: other.id).report else { return nil }
            return SkillTrendPoint(date: other.date, scores: Dictionary(past.dimensions.map { ($0.dimension, $0.score) }, uniquingKeysWith: { a, _ in a }))
        }
        let rows = SkillScoreRow.rows(report, format: document.format, round: document.designRound, date: document.startedAt, earlier: earlier, history: points)
        #expect(rows.count == 6 && rows.allSatisfy { $0.change != nil && $0.trend.count == 4 })
        #expect(rows.contains { ($0.change ?? 0) > 0 } && rows.contains { $0.change == 0 })

        // The top waits for the reference only where it could reflow: a design with no board of yours.
        #expect(!ReportView.holdsTop(document, canLookUp: true, lookedUp: nil), "a board of yours lays the top out at once")
        var boardless = document
        boardless.boardImage = nil
        #expect(ReportView.holdsTop(boardless, canLookUp: true, lookedUp: nil))
        #expect(ReportView.holdsTop(boardless, canLookUp: true, lookedUp: "another session"))
        #expect(!ReportView.holdsTop(boardless, canLookUp: true, lookedUp: boardless.sessionID))
        #expect(!ReportView.holdsTop(boardless, canLookUp: false, lookedUp: nil), "nothing to wait for")

        let coding = ReportDocument(saved: try store.load(id: ids.coding))
        #expect(!ReportView.showsDesignSection(coding, reference: nil), "a coding report has no design section")
        #expect(!ReportView.holdsTop(coding, canLookUp: true, lookedUp: nil))
        #expect(ReportLookTour.sampleReferenceFigure(format: .coding) == nil)
        #expect(ReportLookTour.sampleReferenceFigure(format: .build)?.hasPrefix("<svg class=\"sd\"") == true)
    }

    @Test("The report has no Over time block: each skill's row carries its line")
    func noOverTimeBlock() throws {
        let source = try String(contentsOf: URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent()
            .deletingLastPathComponent().appending(path: "Sources/OpenGrindApp/Report/ReportView.swift"), encoding: .utf8)
        #expect(!source.contains("SkillTrends("))
        #expect(source.contains("SkillScoreRows(") && source.contains("VerdictScale(") && source.contains("ReportHeader("))
    }
}

@Suite("The skills radar")
struct RadarGeometryTests {
    let geometry = RadarGeometry(center: CGPoint(x: 100, y: 100), radius: 50, count: 5)

    @Test("The first skill is straight up and a full score reaches the outer ring")
    func first() {
        let top = geometry.point(0, value: 5)
        #expect(abs(top.x - 100) < 0.001 && abs(top.y - 50) < 0.001)
        let zero = geometry.point(3, value: 0)
        #expect(zero == geometry.center)
    }

    @Test("A label starts out from the chart, and never left of its frame")
    func labelStaysInTheColumn() {
        let wide = RadarGeometry(center: CGPoint(x: 240, y: 214), radius: 150, count: 5)
        #expect(wide.labelX(4, gap: 18, width: 88) == 0, "Communication would start 8 pt into the page's margin")
        #expect(abs(wide.labelX(1, gap: 18, width: 88) - wide.labelPoint(1, gap: 18).x) < 0.001, "a label on the right starts at its anchor")
        #expect(abs(wide.labelX(0, gap: 18, width: 88) - (240 - 44)) < 0.001, "the top label is centred")
    }

    @Test("The small chart's frame holds the chart and every label, with nothing to spare")
    func fitted() {
        let labels = [CGSize(width: 90, height: 15), CGSize(width: 40, height: 15), CGSize(width: 50, height: 15),
                      CGSize(width: 110, height: 15), CGSize(width: 96, height: 15)]
        let fit = RadarGeometry.fitted(radius: 80, labels: labels, gap: 10)
        var box = CGRect.null
        for index in labels.indices {
            let label = fit.geometry.labelBox(index, gap: 10, size: labels[index])
            #expect(label.minX >= -0.001 && label.minY >= -0.001 && label.maxX <= fit.size.width + 0.001 && label.maxY <= fit.size.height + 0.001)
            box = box.union(label)
        }
        #expect(abs(box.minX) < 0.001 && abs(box.minY) < 0.001, "the widest label on the left starts at the frame's edge")
        #expect(fit.geometry.labelX(3, gap: 10, width: 110) == fit.geometry.labelBox(3, gap: 10, size: labels[3]).minX, "no label is clamped")
    }

    @Test("Axes go clockwise")
    func clockwise() {
        #expect(geometry.point(1, value: 5).x > 100)
        #expect(geometry.point(4, value: 5).x < 100)
    }

    @Test("The pointer picks the nearest axis, near the chart only")
    func hover() {
        #expect(geometry.axis(at: CGPoint(x: 100, y: 60), reach: 20) == 0)
        #expect(geometry.axis(at: geometry.point(2, value: 4), reach: 20) == 2)
        #expect(geometry.axis(at: CGPoint(x: 100, y: 100), reach: 20) == nil, "the middle is on no axis")
        #expect(geometry.axis(at: CGPoint(x: 400, y: 400), reach: 20) == nil)
    }
}

@Suite("Skills over time")
struct SkillTrendRowsTests {
    @Test("Every row of cards reaches the column's edge: three at most, never one alone")
    func rows() {
        #expect(SkillTrends.rows([1, 2, 3, 4, 5]).map(\.count) == [3, 2], "a coding report's five skills leave no hole")
        #expect(SkillTrends.rows([1, 2, 3, 4, 5, 6]).map(\.count) == [3, 3])
        #expect(SkillTrends.rows([1, 2, 3, 4]).map(\.count) == [2, 2])
        #expect(SkillTrends.rows([1, 2, 3, 4, 5, 6, 7]).map(\.count) == [3, 2, 2])
        #expect(SkillTrends.rows([1, 2]).map(\.count) == [2])
        #expect(SkillTrends.rows([Int]()).isEmpty)
        #expect(SkillTrends.rows([1, 2, 3, 4, 5]).flatMap { $0 } == [1, 2, 3, 4, 5], "in the rubric's order")
    }
}

@Suite("The session's lanes")
struct SessionLanesTests {
    @Test("Lines close together join into one span, and an open line is estimated from its words")
    func spans() {
        let lines = [
            TranscriptEntry(speaker: .candidate, text: "one", start: 0, end: 5),
            TranscriptEntry(speaker: .candidate, text: "two", start: 7, end: 10),
            TranscriptEntry(speaker: .candidate, text: "three", start: 40, end: 45),
            TranscriptEntry(speaker: .interviewer, text: "not theirs", start: 11, end: 20),
            TranscriptEntry(speaker: .candidate, text: "a b c d e", start: 100),
        ]
        let spans = SessionLanes.spans(lines, .candidate)
        #expect(spans.count == 3)
        #expect(spans[0].start == 0 && spans[0].end == 10)
        #expect(spans[2].end == 102)
    }

    @Test("A typed turn counts: its words make the share, and it has a span that ends when it was sent")
    func typedTurns() {
        // A Text-mode interview: typed messages are saved with no length (end == start).
        let lines = [
            TranscriptEntry(speaker: .interviewer, text: "Tell me how you would start.", start: 5, end: 8),
            TranscriptEntry(speaker: .candidate, text: Array(repeating: "word", count: 30).joined(separator: " "), start: 60, end: 60),
            TranscriptEntry(speaker: .interviewer, text: "Go on.", start: 62, end: 63),
            TranscriptEntry(speaker: .candidate, text: Array(repeating: "word", count: 20).joined(separator: " "), start: 120, end: 120),
            TranscriptEntry(speaker: .event, text: "Ran the tests and many other words", start: 130, end: 130),
        ]
        let share = SessionLanes.share(lines)
        #expect(share != nil && abs(share! - 50.0 / 58.0) < 1e-9, "50 of the 58 words were the candidate's")
        let spans = SessionLanes.spans(lines, .candidate)
        #expect(spans.count == 2)
        #expect(spans[0] == .init(start: 48, end: 60), "30 words at 2.5 a second, ending when sent")
        #expect(spans[1] == .init(start: 112, end: 120))
        #expect(SessionLanes.share([TranscriptEntry(speaker: .event, text: "Ran", start: 0)]) == nil, "nobody said anything")
        let early = SessionLanes.spans([TranscriptEntry(speaker: .candidate, text: Array(repeating: "word", count: 30).joined(separator: " "), start: 5, end: 5)], .candidate)
        #expect(early == [.init(start: 0, end: 12)], "sent 5 s in, 30 words still draw 12 s, from the start")
    }

    @Test("Moments are listed in the order they happened, each with its time")
    func momentsInOrder() {
        let moments = SessionLanes.moments([
            Report.TimelineEntry(minute: 20, phase: .coding, event: "Found the bug"),
            Report.TimelineEntry(minute: 4, phase: .clarify, event: "Asked about duplicates"),
        ])
        #expect(moments.map(\.text) == ["Asked about duplicates", "Found the bug"])
        #expect(moments.map(\.at) == [240, 1200])
    }
}

@Suite("The time chart's labels")
struct TimeChartLabelTests {
    private func run(_ at: TimeInterval, _ passed: Int, _ total: Int) -> SessionLanes.Run {
        .init(at: at, passed: passed, total: total, clean: passed == total)
    }

    @Test("Test runs too close to draw apart share one chip, showing the latest; chips never overlap")
    func testChipsNeverOverlap() {
        // The demo's three runs in the first minute of a 45-minute bar 880 pt wide.
        let runs = [run(40, 0, 17), run(52, 17, 17), run(63, 0, 3)]
        let chips = TestLabels.place(runs, scaleSeconds: 45 * 60, width: 880)
        #expect(chips.count == 1)
        #expect(chips[0].shown == runs[2])
        #expect(chips[0].help.split(separator: "\n").count == 3, "the hover lists every run")

        let apart = TestLabels.place([run(60, 1, 3), run(600, 3, 3), run(2690, 3, 3)], scaleSeconds: 45 * 60, width: 880)
        #expect(apart.count == 3, "runs far apart keep their own chips")
        #expect(apart.last!.x + TestLabels.width(apart.last!.shown) <= 880, "the last stays inside the lane")

        let tiny = run(30, 17, 17)
        #expect(TestLabels.place([tiny], scaleSeconds: 2700, width: TestLabels.width(tiny) - 1).isEmpty, "no room for the count: no chip past the edge")

        // Many runs at random times on narrow and wide lanes: no two chips touch, none leaves the lane.
        var generator = SystemRandomNumberGenerator()
        for lane in [120.0, 300, 880] as [CGFloat] {
            let many = (0..<40).map { _ in run(Double.random(in: 0...2700, using: &generator), Int.random(in: 0...12, using: &generator), 12) }
            let placed = TestLabels.place(many, scaleSeconds: 2700, width: lane)
            #expect(placed.map(\.runs.count).reduce(0, +) == 40, "every run is in some chip")
            for (a, b) in zip(placed, placed.dropFirst()) {
                #expect(a.x + TestLabels.width(a.shown) + TestLabels.gap <= b.x + 1e-9)
            }
            for chip in placed {
                #expect(chip.x >= 0 && chip.x + TestLabels.width(chip.shown) <= lane + 1e-9)
            }
        }
    }

    @Test("A narrow planned phase still has a name to show")
    func abbreviations() {
        #expect(PhaseTimelineLayout.abbreviation("Wrap-up") == "Wrap")
        #expect(PhaseTimelineLayout.abbreviation("Follow-ups") == "Follow")
        #expect(PhaseTimelineLayout.abbreviation("Clarify") == "Clar.")
        #expect(PhaseTimelineLayout.abbreviation("Deep dive") == "Deep")
        #expect(PhaseTimelineLayout.abbreviation("Intro") == "Intro")
        let layout = PhaseTimelineLayout(timings: [PhaseTiming(phase: .wrapUp, planned: 120, start: 0, actual: 60)], durationMinutes: 45, elapsed: 60)
        #expect(layout.planned.map(\.short) == ["Wrap"])
    }
}
