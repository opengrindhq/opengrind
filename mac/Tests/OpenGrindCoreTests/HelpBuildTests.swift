import Foundation
import Testing
@testable import OpenGrindCore

/// Help on a Build question: the Build lesson's prompts take help's slots, and the engine joins the
/// attempt at its own stage, with its skipped stages holding nothing shut.
@Suite struct HelpBuildTests {
    /// The Build fixture with a test per stage, and the round's notes, so `buildRound(format:)` can make each format's round.
    static func dossier(format: BuildFormat = .implementation) -> ProblemDossier {
        var d = Fixtures.buildDossier(format: format)
        // A Build question's class: a run covers only the stages open.
        d.signature = .design(DesignSignature(className: "Shelf", constructor: [], methods: []))
        d.tests = [
            TestCase(id: "fill-a", args: [], expected: 1, visible: true, stage: "fill"),
            TestCase(id: "empty-a", args: [], expected: 1, visible: true, stage: "empty"),
            TestCase(id: "lend-a", args: [], expected: 1, visible: true, stage: "lend"),
        ]
        return d
    }

    static func run(_ passed: [String: Bool]) -> RunResult {
        let cases = ["fill-a", "empty-a", "lend-a"].compactMap { id in
            passed[id].map { CaseResult(testID: id, passed: $0, visible: true, args: [], expected: 1, actual: $0 ? 1 : 0) }
        }
        return RunResult(status: cases.allSatisfy(\.passed) ? .passed : .failed, language: .python, cases: cases, wallTimeMs: 5)
    }

    static func seed(_ attempt: HelpSeed.BuildAttempt) -> HelpSeed {
        HelpSeed(code: "=== shelf.py ===\nclass Shelf:\n    def put(self): return 1\n", openSeconds: 600, build: attempt)
    }

    @Test func aBuildHelpPromptSaysItJoinedTheAttempt() throws {
        let staged = HelpSeed.BuildAttempt(format: .machineCoding, stage: "empty", skipped: ["fill"])
        var config = InterviewConfig(dossier: Self.dossier(), mode: .text, purpose: .help)
        config.help = Self.seed(staged)
        let teacher = try TalkerPrompt(config: config).systemPrompt
        #expect(teacher.contains("# Joining their attempt") && teacher.contains("Open for 10:00 before help was asked for."))
        #expect(teacher.contains("They were practising machine coding") && teacher.contains("They skipped stage 1 of 3, Fill"))
        #expect(teacher.contains("- Intro: none.") && teacher.contains("The full solution is not yours to give"))
        #expect(!teacher.contains("Their written summary comes after the session") && !teacher.contains("say their summary is on its way"))
        #expect(PromptLibrary.placeholders(in: teacher).isEmpty)
        let mentor = try ThinkerSession(config: config).systemPrompt
        #expect(mentor.contains("This session joined their own practice partway") && mentor.contains("a later help session on this question"))
        #expect(mentor.contains("then say the solution button has it"))

        var classic = InterviewConfig(dossier: Self.dossier(format: .classic), mode: .text, purpose: .help)
        classic.help = Self.seed(.init(format: .classic, drawnOut: ["Where do books go?"]))
        let talk = try TalkerPrompt(config: classic).systemPrompt
        #expect(talk.contains("They were practising the classic round") && talk.contains("they have drawn out \"Where do books go?\"."))

        // A Build lesson keeps its own words.
        let lesson = InterviewConfig(dossier: Self.dossier(), mode: .text, purpose: .learn)
        let teaching = try TalkerPrompt(config: lesson).systemPrompt
        #expect(!teaching.contains("Joining their attempt") && teaching.contains("Ask what things in it they'd start from"))
        #expect(teaching.contains("a class at a time") && teaching.contains("the decision that shaped the design most"))
        #expect(try ThinkerSession(config: lesson).systemPrompt.contains("the classes and their jobs in a few plain sentences"))
    }

    @Test func theEngineJoinsAtTheAttemptsStage() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: Self.dossier(),
                            help: Self.seed(.init(format: .implementation, stage: "empty")))
        await h.engine.start()
        #expect(await h.engine.buildStage == "empty")
        #expect(await h.engine.buildStagePassed == "fill")
        #expect(await h.engine.buildStageLine?.contains("stage 2 of 3, Empty") == true)
    }

    @Test func aSkippedStageHoldsNothingShut() async throws {
        let h = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help, dossier: Self.dossier(),
                            help: Self.seed(.init(format: .implementation, stage: "empty", skipped: ["fill"])))
        await h.engine.start()
        await h.engine.openNextBuildStage(after: Self.run(["fill-a": false, "empty-a": false]))
        #expect(await h.engine.buildStage == "empty", "the open stage's own test fails")
        await h.engine.openNextBuildStage(after: Self.run(["fill-a": false, "empty-a": true]))
        #expect(await h.engine.buildStage == "lend", "the skipped stage's failing test doesn't hold it shut")

        // Without help, every test of the stages open must pass, as before.
        let lesson = try Harness(mode: .text, dossier: Self.dossier())
        await lesson.engine.openNextBuildStage(after: Self.run(["fill-a": true]))
        #expect(await lesson.engine.buildStage == "empty")
    }

    @Test func classicJoinsOnTheWorkNotOnAFailingRun() {
        let failing = TestRunRecord(at: 60, code: "x", result: Self.run(["fill-a": false]))
        let classic = HelpSeed(code: "x", runs: [failing], starter: "", build: .init(format: .classic))
        #expect(classic.joinStage(starter: "") == .coding, "classic's tests don't decide it")
        let staged = HelpSeed(code: "x", runs: [failing], build: .init(format: .implementation, stage: "fill"))
        #expect(staged.joinStage(starter: "") == .testing)
        // The room's own starter is not theirs.
        #expect(HelpSeed(code: "# note\n", starter: "# note\n").joinStage(starter: "something else") == .approach)
    }

    @Test func machineCodingRunsAsImplementation() throws {
        var dossier = Self.dossier()
        dossier.build?.dossier = BuildDossier(
            clarifications: [], entities: [], approaches: [], wrongApproaches: [], hints: [], deepDives: [], followUps: [], rubric: [],
            neverReveal: [], interviewerNotes: "")
        #expect(dossier.buildRound(format: .machineCoding)?.buildRound?.format == .implementation)
        #expect(dossier.buildRound(format: .classic)?.buildRound?.format == .classic)
    }
}
