import Foundation
import Testing
@testable import OpenGrindCore

/// A Build round on the shared engine: stages open on a pass, and the round moves on what the work shows.
/// Both rules were fixed after real mock failures: a round stuck in class design over passing code, and a pass that opened
/// the last stage read as the end of the build.
extension Fixtures {
    static func buildDossier(format: BuildFormat = .implementation) -> ProblemDossier {
        var d = dossier
        d.id = "lld-shelf"
        d.title = "Shelf"
        d.build = BuildBlueprint(
            formats: [.classic, .implementation], scenario: BuildScenario(opener: "Design a shelf.", brief: "A shelf of books."),
            requirements: [], stages: [BuildStage(id: "fill", title: "Fill", goal: "Put books on it."),
                                       BuildStage(id: "empty", title: "Empty", goal: "Take them off."),
                                       BuildStage(id: "lend", title: "Lend", goal: "Lend a book out.")],
            twists: [BuildTwist(id: "share", say: "Two shelves share one catalog.", listenFor: [])],
            design: BuildDesign(overview: ""), methodStages: [:])
        d.buildRound = BuildRoundNotes(format: format)
        return d
    }
}

extension InterviewEngine {
    func recordRunForTest(_ result: RunResult) {
        testRuns.append(TestRunRecord(at: elapsed, code: code, result: result))
    }
    func moveForTest(to target: Phase) { setPhase(target, reason: "test") }
}

@Suite("Build round: stages and phases")
struct BuildEngineTests {
    @Test("A pass opens the next stage and records the stage it covered; a failing run opens nothing")
    func aPassOpensTheNextStage() async throws {
        let h = try Harness(mode: .text, dossier: Fixtures.buildDossier())
        let engine = h.engine
        #expect(await engine.buildStage == "fill")
        await engine.openNextBuildStage(after: Fixtures.passingRun)
        #expect(await engine.buildStage == "fill", "one failing test keeps the stage shut")
        #expect(await engine.buildStagePassed == nil)
        await engine.openNextBuildStage(after: Fixtures.allPassRun)
        #expect(await engine.buildStage == "empty")
        #expect(await engine.buildStagePassed == "fill")
        let directives = await engine.pendingDirectives
        #expect(directives.contains { if case .stageOpened(let label, _, _) = $0 { label == "stage 2 of 3, Empty" } else { false } })
        await engine.openNextBuildStage(after: Fixtures.allPassRun)
        await engine.openNextBuildStage(after: Fixtures.allPassRun)
        #expect(await engine.buildStage == "lend", "nothing opens after the last stage")
        #expect(await engine.buildStagePassed == "lend")
    }

    @Test("A classic round has no stages to open")
    func classicHasNoStages() async throws {
        let h = try Harness(mode: .text, dossier: Fixtures.buildDossier(format: .classic))
        #expect(await h.engine.buildStage == nil)
        await h.engine.openNextBuildStage(after: Fixtures.allPassRun)
        #expect(await h.engine.buildStage == nil)
    }

    @Test("A run moves the round to Build, and only a pass of the last stage moves it to Test")
    func phasesFollowTheWork() async throws {
        let h = try Harness(mode: .text, dossier: Fixtures.buildDossier())
        let engine = h.engine
        try await h.startThroughIntro()
        await engine.checkBuildPhases()
        #expect(await engine.phase == .clarify, "nothing built yet")
        await engine.recordRunForTest(Fixtures.passingRun)
        await engine.checkBuildPhases()
        #expect(await engine.phase == .coding, "a run means they are building")
        await engine.openNextBuildStage(after: Fixtures.allPassRun)
        await engine.checkBuildPhases()
        #expect(await engine.phase == .coding, "a pass that opens a stage is not the end of the build")
        await engine.openNextBuildStage(after: Fixtures.allPassRun)
        await engine.openNextBuildStage(after: Fixtures.allPassRun)
        await engine.checkBuildPhases()
        #expect(await engine.phase == .testing, "every stage passes")
    }

    @Test("Code of their own moves a round in class design to Build")
    func codeMeansBuilding() async throws {
        let h = try Harness(mode: .text, dossier: Fixtures.buildDossier(format: .classic))
        let engine = h.engine
        try await h.startThroughIntro()
        await engine.moveForTest(to: .approach)
        await engine.setCodeLinesForTest(InterviewEngine.buildingLines)
        await engine.checkBuildPhases()
        #expect(await engine.phase == .coding)
    }
}

extension InterviewEngine {
    func setCodeLinesForTest(_ n: Int) { codeLinesWritten = n }
}
