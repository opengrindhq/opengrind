import Foundation
import Testing
@testable import OpenGrindCore

/// An ML system design round: the same engine as HLD, with its own phase names, rubric and words.
extension Fixtures {
    static var mlDossier: ProblemDossier {
        var d = designDossier
        d.id = "ml-sample"
        d.timePlan = DesignRound.ml.timePlan
        d.design?.track = "Machine Learning Systems"
        d.design?.trackID = "ml"
        return d
    }
}

@Suite("Design rounds: ML")
struct DesignRoundTests {
    let interview = InterviewConfig(dossier: Fixtures.mlDossier)
    var learn: InterviewConfig { var c = interview; c.purpose = .learn; return c }

    @Test("A track picks its round, and a track without one is run as HLD")
    func rounds() {
        #expect(DesignRound(trackID: "ml") == .ml)
        #expect(DesignRound(trackID: "hld") == .hld)
        #expect(DesignRound(trackID: "genai") == .hld)
        #expect(DesignRound(trackID: nil) == .hld)
        #expect(Fixtures.mlDossier.designRound == .ml)
        #expect(Fixtures.designDossier.designRound == .hld)
    }

    @Test("An ML round names its phases for what they are, and HLD's names are unchanged")
    func names() {
        #expect(Phase.clarify.name(for: .systemDesign, round: .ml) == "Problem framing")
        #expect(Phase.approach.name(for: .systemDesign, round: .ml) == "Data and features")
        #expect(Phase.followUps.name(for: .systemDesign, round: .ml) == "Evaluation and monitoring")
        #expect(Phase.wrapUp.name(for: .systemDesign, round: .ml) == "Wrap-up")
        #expect(Phase.approach.name(for: .systemDesign) == "Estimation and API")
        #expect(Phase.coding.name(for: .coding, round: .ml) == "Coding")
    }

    @Test("An ML round is judged on its own six dimensions")
    func dimensions() {
        let ml = RubricDimension.dimensions(for: .systemDesign, round: .ml)
        #expect(ml == [.framing, .dataAndFeatures, .modelChoice, .evaluation, .servingAndMonitoring, .communication])
        #expect(RubricDimension.dimensions(for: .systemDesign).contains(.estimation))
        #expect(DesignRound.ml.timePlan.total == 45)
    }

    @Test("Every role's prompt takes the ML round's words, with nothing left to fill")
    func prompts() throws {
        let talker = try TalkerPrompt(config: interview).systemPrompt
        #expect(talker.contains("Problem framing 6 min"))
        #expect(talker.contains("- Data and features:"))
        #expect(!talker.contains("- Estimation and API:"))
        #expect(!talker.contains("{{"))
        let teacher = try TalkerPrompt(config: learn).systemPrompt
        #expect(teacher.contains("- Problem framing:"))
        #expect(!teacher.contains("{{"))
        let thinker = try ThinkerSession(config: interview).systemPrompt
        #expect(thinker.contains("approach is data and features"))
        #expect(!thinker.contains("{{"))
        #expect(try !ThinkerSession(config: learn).systemPrompt.contains("{{"))
    }

    @Test("The report and the notebook ask for the ML dimensions")
    func schemas() throws {
        let input = ReportInput(
            config: interview, transcript: [TranscriptEntry(speaker: .candidate, text: "hello", start: 1, end: 2)], codeTimeline: [], testRuns: [],
            evidence: [], finalNotebook: nil, phaseTimeline: [PhaseMark(phase: .approach, at: 400)], hintLevelGiven: 0, endReason: .completed, elapsed: 900)
        let request = try ReportGenerator().request(for: input)
        let system = request.system.first?.text ?? ""
        #expect(system.contains("framing, dataAndFeatures, modelChoice, evaluation, servingAndMonitoring, communication"))
        #expect(ReportGenerator.renderSession(input).contains("Data and features 6:40"))
        let schema = String(describing: Report.schema(for: .systemDesign, round: .ml))
        #expect(schema.contains("servingAndMonitoring") && !schema.contains("\"estimation\""))
        #expect(String(describing: Notebook.schema(for: .systemDesign, round: .ml)).contains("dataAndFeatures"))
    }

    @Test("Directives speak of the ML round's steps")
    func directives() {
        let moved = Directive.movedToFollowUps(left: "8 minutes").text(for: .systemDesign, round: .ml)
        #expect(moved.contains("evaluation and monitoring"))
        let intro = Directive.intro(interviewerName: "Sam", minutes: 45).text(for: .systemDesign, round: .ml)
        #expect(intro.contains("what success means"))
        #expect(Directive.movedToFollowUps(left: "8 minutes").text(for: .systemDesign).contains("trade-offs"))
    }

    @Test("A saved ML dossier without a track id reads back as an HLD round")
    func oldFiles() throws {
        var notes = Fixtures.mlDossier.design!
        notes.trackID = nil
        let data = try JSONEncoder().encode(notes)
        let back = try JSONDecoder().decode(DesignNotes.self, from: data)
        #expect(back.trackID == nil)
        #expect(DesignRound(trackID: back.trackID) == .hld)
    }
}
