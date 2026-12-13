import Foundation
import Testing
@testable import OpenGrindCore

/// A system design session on the shared engine.
extension Fixtures {
    static var designDossier: ProblemDossier {
        var d = dossier
        d.id = "hld-sample"
        d.title = "Sample System"
        d.examples = []
        d.constraints = []
        d.tests = []
        d.timePlan = TimePlan(intro: 1, clarify: 4, approach: 5, coding: 10, testing: 15, followUps: 8, wrapUp: 2)
        d.design = DesignNotes(
            level: "expert", track: "High-level design", referenceDesign: "REFERENCE-DESIGN-TEXT", scale: ["About a million a day."],
            deepDives: [FollowUp(question: "What happens when the cache dies?", goodAnswer: "It falls back.")])
        return d
    }
}

@Suite("System design: phases and tags")
struct SystemDesignPhaseTests {
    let guards = PhaseGuards(settings: PhaseGuardSettings())

    func facts(
        _ phase: Phase, at minute: Double, phaseStartedAt start: Double? = nil, words: Int = 0, drawn: Bool = false,
        turns: Int = 0, stop: Bool = false, untimed: Bool = false
    ) -> PhaseFacts {
        PhaseFacts(
            phase: phase, elapsed: minute * 60, total: 45 * 60, phaseStartedAt: (start ?? minute) * 60,
            plan: Fixtures.designDossier.timePlan, timeLimits: TimeLimitSettings().scaled(toMinutes: 45), approachWords: words,
            testingTurns: turns, askedToStop: stop, untimed: untimed, designing: true, hasDrawn: drawn)
    }

    func refused(_ v: PhaseVerdict) -> Bool { if case .refuse = v { true } else { false } }

    @Test("Phases go by their design names, and coding ones stay as they are")
    func names() {
        #expect(Phase.coding.name(for: .systemDesign) == "High-level design")
        #expect(Phase.testing.name(for: .systemDesign) == "Deep dive")
        #expect(Phase.followUps.name(for: .systemDesign) == "Trade-offs")
        #expect(Phase.coding.name(for: .coding) == "Coding")
    }

    @Test("Design tags read as the engine's tags, in any spelling")
    func tags() {
        #expect(ControlTag(loose: "TO_DESIGN") == .toCoding)
        #expect(ControlTag(loose: "to deep dive") == .toTesting)
        #expect(ControlTag(loose: "TO-TRADEOFFS") == .toFollowUps)
        #expect(ControlTag.toTesting.literal(for: .systemDesign) == "[TO_DEEP_DIVE]")
        #expect(ControlTag.toTesting.literal(for: .coding) == "[TO_TESTING]")
    }

    @Test("A reply starting with a design tag moves the phase and speaks the rest")
    func parsing() {
        var parser = TalkerReplyParser()
        let out = parser.feed("[TO_DEEP_DIVE] Alright. What happens on a miss? ") + parser.finish()
        #expect(out.contains(.tag(.toTesting)))
        #expect(out.contains(.sentence("Alright.")))
    }

    @Test("The first picture needs them to have said something")
    func designStart() {
        #expect(refused(guards.verdict(for: .toCoding, facts(.approach, at: 6, phaseStartedAt: 5))))
        #expect(guards.verdict(for: .toCoding, facts(.approach, at: 6, phaseStartedAt: 5, words: 20)) == .accept)
        #expect(guards.verdict(for: .toCoding, facts(.approach, at: 6, phaseStartedAt: 5, drawn: true)) == .accept)
    }

    @Test("The deep dive needs a design, drawn or in words, and no code at all")
    func deepDive() {
        #expect(refused(guards.verdict(for: .toTesting, facts(.coding, at: 12, phaseStartedAt: 10))))
        #expect(guards.verdict(for: .toTesting, facts(.coding, at: 12, phaseStartedAt: 10, drawn: true)) == .accept)
        #expect(guards.verdict(for: .toTesting, facts(.coding, at: 12, phaseStartedAt: 10, words: 40)) == .accept)
    }

    @Test("Skipping the design is refused while there's time for it")
    func skipping() {
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.approach, at: 6, phaseStartedAt: 5))))
        #expect(refused(guards.verdict(for: .toWrapUp, facts(.clarify, at: 2, phaseStartedAt: 1))))
        #expect(guards.verdict(for: .toWrapUp, facts(.clarify, at: 2, phaseStartedAt: 1, stop: true)) == .accept)
    }

    @Test("Trade-offs open after a real go at the deep dive, or by the clock")
    func tradeoffs() {
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.testing, at: 16, phaseStartedAt: 15, drawn: true, turns: 1))))
        #expect(refused(guards.verdict(for: .toFollowUps, facts(.testing, at: 16, phaseStartedAt: 15, drawn: true, turns: PhaseGuards.deepDiveTurns))),
                "four quick turns are not yet a real go")
        let half = 15 + Fixtures.designDossier.timePlan.minutes(for: .testing) / 2
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, at: half, phaseStartedAt: 15, drawn: true, turns: PhaseGuards.deepDiveTurns)) == .accept)
        #expect(guards.verdict(for: .toFollowUps, facts(.testing, at: 30, phaseStartedAt: 15, drawn: true, turns: 1)) == .accept)
    }

    @Test("A design interview's reply keeps its closing question past the cap")
    func aDesignInterviewKeepsItsClosingQuestion() async throws {
        #expect(await (try Harness(dossier: Fixtures.designDossier)).engine.settings.outputFilter.keepsClosingQuestion)
        #expect(await !(try Harness()).engine.settings.outputFilter.keepsClosingQuestion, "a coding interview's cap stays as it was")
    }

    @Test("Trade-offs keep the time until the last five minutes")
    func tradeoffsKeepTheTime() {
        let opens = 45 * 60 - max(Fixtures.designDossier.timePlan.minutes(for: .wrapUp) * 60, PhaseGuards.designClosesWithin)
        #expect(guards.closeOpensAt(facts(.followUps, at: 26, phaseStartedAt: 25, drawn: true)) == opens)
        #expect(refused(guards.verdict(for: .toWrapUp, facts(.followUps, at: 34, phaseStartedAt: 25, drawn: true))),
                "11 minutes left is no time to close")
        #expect(guards.verdict(for: .toWrapUp, facts(.followUps, at: opens / 60, phaseStartedAt: 25, drawn: true)) == .accept)
        #expect(guards.verdict(for: .toWrapUp, facts(.followUps, at: 34, phaseStartedAt: 25, drawn: true, stop: true)) == .accept)
        #expect(guards.verdict(for: .end, facts(.followUps, at: 41, phaseStartedAt: 25, drawn: true)) == .accept, "a goodbye with four minutes left")
    }

    @Test("Learn has no clock: the same moves, on the work alone")
    func learn() {
        #expect(refused(guards.verdict(for: .toTesting, facts(.coding, at: 200, phaseStartedAt: 10, untimed: true))))
        #expect(guards.verdict(for: .toTesting, facts(.coding, at: 200, phaseStartedAt: 10, drawn: true, untimed: true)) == .accept)
        #expect(refused(guards.verdict(for: .end, facts(.testing, at: 200, phaseStartedAt: 10, drawn: true, untimed: true))))
        #expect(guards.verdict(for: .end, facts(.followUps, at: 200, phaseStartedAt: 10, drawn: true, untimed: true)) == .accept)
    }

    @Test("The \"Not yet\" lines use the design's tags")
    func notes() {
        let note = guards.note(facts(.coding, at: 12, phaseStartedAt: 10))
        #expect(note?.contains("[TO_DEEP_DIVE]") == true)
        #expect(guards.note(facts(.coding, at: 12, phaseStartedAt: 10, drawn: true)) == nil)
    }

    @Test("Directives talk about the board, not code")
    func directives() {
        let format = SessionFormat.systemDesign
        for directive in [Directive.intro(interviewerName: "Sam", minutes: 45), .timeWarning(left: "10 minutes"), .overBudget(.coding), .overBudget(.testing),
                          .moveRefused(.toTesting, stay: .coding, reason: "no design yet"), .wordlessMove(.toCoding, phase: .coding, moved: true)] {
            let text = directive.text(for: format).lowercased()
            #expect(!text.contains("[to_coding]") && !text.contains("[to_testing]") && !text.contains("code it") && !text.contains("run the tests"), "\(text)")
        }
        #expect(Directive.overBudget(.coding).text.contains("[TO_TESTING]"), "coding keeps its own wording")
    }
}

@Suite("System design: prompts")
struct SystemDesignPromptTests {
    let interview = InterviewConfig(dossier: Fixtures.designDossier, durationMinutes: 45, mode: .voice)
    var learn: InterviewConfig {
        var c = interview
        c.purpose = .learn
        return c
    }

    @Test("Each role has its own prompt, with nothing left to fill")
    func prompts() throws {
        let talker = try TalkerPrompt(config: interview).systemPrompt
        #expect(talker.contains("system design interview"))
        #expect(talker.contains("Requirements 4 min"))
        #expect(talker.contains("[TO_DEEP_DIVE]"))
        #expect(!talker.contains("{{"))
        let teacher = try TalkerPrompt(config: learn).systemPrompt
        #expect(teacher.contains("working through one system design question"))
        #expect(!teacher.contains("{{"))
        #expect(try !ThinkerSession(config: interview).systemPrompt.contains("{{"))
        #expect(try !ThinkerSession(config: learn).systemPrompt.contains("{{"))
    }

    @Test("The voices never see the reference design; the watcher and the report do")
    func reference() {
        let d = Fixtures.designDossier
        #expect(!DossierRenderer.render(d, for: .talker).contains("REFERENCE-DESIGN-TEXT"))
        #expect(!DossierRenderer.render(d, for: .teacher).contains("REFERENCE-DESIGN-TEXT"))
        #expect(DossierRenderer.render(d, for: .thinker).contains("REFERENCE-DESIGN-TEXT"))
        #expect(DossierRenderer.render(d, for: .report).contains("REFERENCE-DESIGN-TEXT"))
    }

    @Test("A design dossier has no signature to show, and says what to push on")
    func rendering() {
        let text = DossierRenderer.render(Fixtures.designDossier, for: .talker)
        #expect(!text.contains("### Signature"))
        #expect(text.contains("### Scale"))
        #expect(text.contains("What happens when the cache dies?"))
        #expect(text.hasPrefix("## Sample System (expert; High-level design)"))
    }

    @Test("A system design interviewer doesn't draw; a system design mentor does")
    func drawing() {
        #expect(interview.drawingPolicy == .off)
        #expect(learn.drawingPolicy == .designTeaching)
    }

    @Test("The live state talks about the board, and code stays out of it")
    func turnState() {
        var state = TalkerTurnState(elapsed: 600, totalDuration: 2700, phase: .coding, phaseElapsed: 10, phaseBudget: 600, language: .python)
        state.format = .systemDesign
        #expect(state.workSoFar.contains("nothing is on the whiteboard"))
        state.drewAgo = 12
        let text = state.render()
        #expect(text.contains("they have drawn on the whiteboard"))
        #expect(text.contains("Phase: high-level design"))
        #expect(!text.contains("editor"))
    }

    @Test("The thinker's schema has no code review, and its evidence uses the design's dimensions")
    func schema() throws {
        let data = try JSONEncoder().encode(Notebook.schema(for: .systemDesign))
        let text = String(decoding: data, as: UTF8.self)
        #expect(!text.contains("codeReview"))
        #expect(text.contains("deepDive"))
        #expect(String(decoding: try JSONEncoder().encode(Notebook.schema), as: UTF8.self).contains("codeReview"))
    }

    @Test("A notebook with no code review still reads")
    func notebook() throws {
        let reply = #"{"summary":"s","understanding":{"level":"understood","evidence":"e"},"approach":{"current":"none","description":"","correctness":"none","concerns":[]},"flags":{"misunderstanding":0,"wrongApproach":0,"stuck":0,"rambling":0,"offTrack":0},"cutIn":{"should":false,"reason":"none","confidence":0,"line":null},"hint":{"levelGiven":0,"due":false,"nextLevel":null,"wording":null},"playbook":[],"phaseAdvice":{"moveTo":null,"reason":""},"newClarifications":[],"evidence":[{"minute":3,"dimension":"deepDive","polarity":"positive","observation":"o","quote":null}]}"#
        let notebook = try StructuredReply.decode(Notebook.self, from: reply)
        #expect(notebook.evidence.first?.dimension == .deepDive)
        #expect(notebook.codeReview.status == .notStarted)
    }

    @Test("The report's request uses the design template and has no code in it")
    func report() throws {
        let input = ReportInput(
            config: interview, transcript: [TranscriptEntry(speaker: .candidate, text: "hello", start: 1, end: 2)], codeTimeline: [], testRuns: [],
            evidence: [], finalNotebook: nil, phaseTimeline: [PhaseMark(phase: .coding, at: 600)], hintLevelGiven: 0, endReason: .completed, elapsed: 900)
        let request = try ReportGenerator().request(for: input)
        #expect(request.system.first?.text.contains("system design interview") == true)
        let session = ReportGenerator.renderSession(input)
        #expect(!session.contains("Code timeline") && !session.contains("Test runs"))
        #expect(session.contains("High-level design 10:00"))
    }

    @Test("A coding interview's report keeps its own template")
    func codingReport() throws {
        let input = ReportInput(
            config: InterviewConfig(dossier: Fixtures.dossier), transcript: [], codeTimeline: [], testRuns: [], evidence: [], finalNotebook: nil,
            phaseTimeline: [], hintLevelGiven: 0, endReason: .completed, elapsed: 60)
        let request = try ReportGenerator().request(for: input)
        #expect(request.system.first?.text.contains("coding interview") == true)
        #expect(ReportGenerator.renderSession(input).contains("Code timeline"))
    }
}

@Suite("Reports: scores and insights")
struct ReportScoreTests {
    @Test("A score is read, kept in range, and comes from the signal when missing")
    func scores() throws {
        let reply = #"{"overall":"hire","headline":"h","dimensions":[{"dimension":"coding","signal":"hire","score":5,"summary":"s","evidence":[]},{"dimension":"testing","signal":"leanNoHire","summary":"s","evidence":[]},{"dimension":"complexity","signal":"hire","score":9,"summary":"s","evidence":[]}]}"#
        let report = try StructuredReply.decode(Report.self, from: reply)
        #expect(report.dimensions.map(\.score) == [5, 2, 5])
    }

    @Test("Strengths and focus areas keep their parts")
    func insights() throws {
        let reply = #"{"overall":"hire","headline":"h","dimensions":[],"strengths":[{"title":"Traced it","detail":"d","dimension":"testing","minute":3}],"focusAreas":[{"title":"Ask early","detail":"d","dimension":"communication","minute":null,"nextTime":"Ask first."}]}"#
        let report = try StructuredReply.decode(Report.self, from: reply)
        #expect(report.strengths.first?.dimension == .testing && report.strengths.first?.minute == 3)
        #expect(report.focusAreas.first?.nextTime == "Ask first.")
        #expect(report.toWorkOn.first?.contains("Next time: Ask first.") == true)
    }

    @Test("An older report's plain lines still show")
    func older() throws {
        let reply = #"{"overall":"hire","headline":"h","dimensions":[],"wentWell":["Traced it"],"toWorkOn":["Ask early"]}"#
        let report = try StructuredReply.decode(Report.self, from: reply)
        #expect(report.strengths.map(\.title) == ["Traced it"] && report.focusAreas.map(\.title) == ["Ask early"])
    }

    @Test("A report round-trips through its file")
    func roundTrip() throws {
        let report = Report(
            overall: .hire, headline: "h",
            dimensions: [Report.DimensionAssessment(dimension: .architecture, signal: .hire, score: 4, summary: "s", evidence: [])],
            strengths: [Report.Insight(title: "t", detail: "d", dimension: .architecture, minute: 2)],
            focusAreas: [Report.Insight(title: "f", nextTime: "n")], timeline: [], optimalSolution: .init(name: "", idea: "", timeComplexity: "", spaceComplexity: "", explanation: "", code: "", comparedToCandidate: ""))
        let back = try JSONDecoder().decode(Report.self, from: JSONEncoder().encode(report))
        #expect(back == report)
    }

    @Test("The rows keep a fixed order, whatever order the model wrote them in")
    func order() {
        let rows = [RubricDimension.communication, .coding, .problemSolving].map {
            Report.DimensionAssessment(dimension: $0, signal: .hire, score: 3, summary: "", evidence: [])
        }
        let report = Report(overall: .hire, headline: "", dimensions: rows, strengths: [], focusAreas: [], timeline: [], optimalSolution: .init(name: "", idea: "", timeComplexity: "", spaceComplexity: "", explanation: "", code: "", comparedToCandidate: ""))
        #expect(report.dimensionsInRubricOrder(for: .coding).map(\.dimension) == [.problemSolving, .coding, .communication])
    }

    @Test("Nothing is called strongest or weakest when every score is the same")
    func standouts() {
        func report(_ scores: [Int]) -> Report {
            let rows = zip(RubricDimension.dimensions(for: .coding), scores).map {
                Report.DimensionAssessment(dimension: $0, signal: .hire, score: $1, summary: "", evidence: [])
            }
            return Report(overall: .hire, headline: "", dimensions: rows, strengths: [], focusAreas: [], timeline: [], optimalSolution: .init(name: "", idea: "", timeComplexity: "", spaceComplexity: "", explanation: "", code: "", comparedToCandidate: ""))
        }
        #expect(report([3, 3, 3]).strongest(for: .coding) == nil)
        #expect(report([3, 5, 1]).strongest(for: .coding)?.dimension == .coding)
        #expect(report([3, 5, 1]).weakest(for: .coding)?.dimension == .testing)
    }

    @Test("The report's schema names the format's dimensions")
    func schema() throws {
        let design = String(decoding: try JSONEncoder().encode(Report.schema(for: .systemDesign)), as: UTF8.self)
        #expect(design.contains("deepDive") && !design.contains("problemSolving"))
        let coding = String(decoding: try JSONEncoder().encode(Report.schema), as: UTF8.self)
        #expect(coding.contains("problemSolving") && !coding.contains("deepDive"))
    }
}
