import Foundation
import Testing
@testable import OpenGrindCore

/// Help on a system design question: the design lesson's prompts take help's slots, and the engine joins a
/// page that makes no attempt: no code, no runs, only a drawing or none.
@Suite struct HelpDesignTests {
    static func seed(drawn: Bool?, solutionShownAt: TimeInterval? = nil) -> HelpSeed {
        HelpSeed(code: "", solutionShownAt: solutionShownAt, openSeconds: 600, drawn: drawn)
    }

    static func config(_ dossier: ProblemDossier, drawn: Bool?, purpose: SessionPurpose = .help) -> InterviewConfig {
        var config = InterviewConfig(dossier: dossier, mode: .text, purpose: purpose)
        if purpose == .help { config.help = seed(drawn: drawn) }
        return config
    }

    @Test(arguments: [Fixtures.designDossier, Fixtures.mlDossier])
    func aDesignHelpPromptSaysItJoinedTheDrawing(dossier: ProblemDossier) throws {
        let teacher = try TalkerPrompt(config: Self.config(dossier, drawn: true)).systemPrompt
        #expect(teacher.contains("# Joining their attempt") && teacher.contains("Open for 10:00 before help was asked for."))
        #expect(teacher.contains("They had drawn on the board already: it is in front of you."))
        #expect(teacher.contains("No drawing yet: start from the requirements") && teacher.contains("A drawing: work from it"))
        #expect(teacher.contains("- Intro: none.") && teacher.contains("The whole design is not yours to give"))
        #expect(teacher.contains("it is on the question's page"))
        // Nothing a coding attempt has: no runs, no editor, no solution button, no run of their own to put up.
        for coding in ["Their runs, oldest first", "An empty editor", "their own run", "solution button", "write it themselves"] {
            #expect(!teacher.contains(coding), "\(coding)")
        }
        #expect(!teacher.contains("their summary is on its way") && !teacher.contains("Their written summary comes after the session"))
        #expect(PromptLibrary.placeholders(in: teacher).isEmpty)
        let mentor = try ThinkerSession(config: Self.config(dossier, drawn: true)).systemPrompt
        #expect(mentor.contains("This session joined their own practice partway") && mentor.contains("a later help session on this question"))
        #expect(mentor.contains("then say the solution is on the question's page") && !mentor.contains("solution button"))
        #expect(PromptLibrary.placeholders(in: mentor).isEmpty)
    }

    @Test func theNoteSaysWhetherThereWasADrawing() throws {
        let dossier = Fixtures.designDossier
        #expect(try TalkerPrompt(config: Self.config(dossier, drawn: false)).systemPrompt.contains("They had not drawn anything yet."))
        let unknown = try TalkerPrompt(config: Self.config(dossier, drawn: nil)).systemPrompt
        #expect(!unknown.contains("They had not drawn") && !unknown.contains("They had drawn"))
    }

    /// A lesson keeps its own words, and a coding help keeps its runs and its editor.
    @Test func aLessonAndACodingHelpAreAsTheyWere() throws {
        let lesson = try TalkerPrompt(config: Self.config(Fixtures.designDossier, drawn: nil, purpose: .learn)).systemPrompt
        #expect(!lesson.contains("Joining their attempt") && lesson.contains("say back, in their own words, what it must do"))
        #expect(lesson.contains("explain it fully and kindly, a part at a time") && lesson.contains("the question that shaped the design most"))
        #expect(lesson.contains("their summary is on its way"))
        #expect(try ThinkerSession(config: Self.config(Fixtures.designDossier, drawn: nil, purpose: .learn)).systemPrompt
            .contains("(encourage one more try first, then the explanation in a few plain sentences)"))

        var coding = InterviewConfig(dossier: Fixtures.dossier, mode: .text, purpose: .help)
        coding.help = HelpTests.seed(runs: [HelpTests.failingRun])
        let text = try TalkerPrompt(config: coding).systemPrompt
        #expect(text.contains("Their runs, oldest first") && text.contains("An empty editor: ask where they would start."))
        #expect(text.contains("that run can go up as yours") && text.contains("the solution button has it"))
        #expect(!text.contains("No drawing yet"))
    }

    @Test func theJoinStageFollowsTheDrawing() {
        #expect(Self.seed(drawn: false).joinStage(starter: "") == .clarify, "no drawing: from the requirements")
        #expect(Self.seed(drawn: true).joinStage(starter: "") == .coding, "a drawing: the high-level design")
        // The page has no code to say otherwise.
        #expect(HelpSeed(code: "x", drawn: false).joinStage(starter: "") == .clarify)
    }

    @Test func theEngineJoinsAtThatStageAndKnowsWhereTheSolutionIs() async throws {
        for (drawn, stage) in [(false, Phase.clarify), (true, .coding)] {
            let h = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: Fixtures.designDossier,
                                help: Self.seed(drawn: drawn))
            await h.engine.start()
            try await eventually("the first request") { !h.talkerRequests.isEmpty }
            #expect(await h.phase() == stage)
            let state = h.talkerRequests[0].messages.last { $0.role == .system }?.text ?? ""
            #expect(state.contains("Solution: not opened. Don't give it or name its technique; it is on the question's page."))
            #expect(!state.contains("solution button"))
            #expect(state.contains(Directive.helpJoin.text(for: .systemDesign)))
        }
        // A solution the page had open is shown from the start: the hold on the technique is off.
        let seen = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: Fixtures.designDossier,
                               help: Self.seed(drawn: true, solutionShownAt: 120))
        await seen.engine.start()
        #expect(await seen.engine.helpSolutionShown)
    }

    /// The page's picture reaches the engine through the room's queue after Start, which has made the first request by then: so
    /// the seed, and the picture given before start, are what the first turn knows the drawing from.
    @Test func theFirstTurnKnowsWhatIsDrawn() async throws {
        let picture = BoardSnapshot(png: Data([9, 9, 9]), width: 40, height: 30, elementCount: 3)
        // A seed that says there is a drawing, with no picture: the live state still says so, and not "nothing".
        let seedOnly = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: Fixtures.designDossier,
                                   help: Self.seed(drawn: true))
        await seedOnly.engine.start()
        try await eventually("the first request") { !seedOnly.talkerRequests.isEmpty }
        let bare = seedOnly.talkerRequests[0].messages.last { $0.role == .system }?.text ?? ""
        #expect(bare.contains("they have drawn on the whiteboard") && !bare.contains("nothing is on the whiteboard"))
        #expect(!bare.contains("drawing right now"), "a drawing from before the join is not one in progress")

        // With the picture given before start, the first request carries it too.
        let seen = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, talkerSeesImages: true, purpose: .help,
                               dossier: Fixtures.designDossier, help: Self.seed(drawn: true))
        await seen.engine.setJoinBoard(picture)
        await seen.engine.start()
        try await eventually("the first request") { !seen.talkerRequests.isEmpty }
        let first = seen.talkerRequests[0]
        #expect(first.messages.flatMap(\.content).contains(.image(picture.png, mediaType: "image/png")))
        #expect(first.messages.last { $0.role == .system }?.text.contains("they have drawn on the whiteboard") == true)
        // The room's queue gives the same picture again: nothing changes.
        await seen.engine.boardChanged(picture)
        #expect(await seen.engine.board == picture)

        // Nothing drawn: still nothing on the whiteboard.
        let blank = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: Fixtures.designDossier,
                                help: Self.seed(drawn: false))
        await blank.engine.start()
        try await eventually("the first request") { !blank.talkerRequests.isEmpty }
        #expect(blank.talkerRequests[0].messages.last { $0.role == .system }?.text.contains("nothing is on the whiteboard yet") == true)
    }

    @Test func theSeedKeepsItsDrawingAndAnOlderOneHasNone() throws {
        let seed = Self.seed(drawn: true)
        #expect(try JSONDecoder().decode(HelpSeed.self, from: JSONEncoder().encode(seed)) == seed)
        #expect(try JSONDecoder().decode(HelpSeed.self, from: Data(#"{"code": ""}"#.utf8)).drawn == nil)
    }
}
