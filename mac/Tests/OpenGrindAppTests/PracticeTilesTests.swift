import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A practice attempt's top: Solved or Not solved with its tests, and four figures that say only what the attempt kept.
@Suite("Practice tiles")
struct PracticeTilesTests {
    private static func run(_ passed: Int, of total: Int, hidden: Int = 0, at: TimeInterval) -> PracticeRunTally {
        let cases = (0..<total).map { CaseResult(testID: "t\($0)", passed: $0 < passed, visible: $0 < total - hidden, args: [], expected: .null, actual: .null) }
        return PracticeRunTally(RunResult(status: passed == total && total > 0 ? .passed : .failed, language: .python, cases: cases, wallTimeMs: 30), at: at)
    }

    private static func practice(_ runs: [PracticeRunTally], taken: TimeInterval = 1_500, hints: [TimeInterval] = [],
                                 solutionAt: TimeInterval? = nil) -> PracticeOutcome {
        var outcome = PracticeOutcome(
            endedAt: Date(), timeTaken: taken, timerUsed: true, targetMinutes: 30, lastRun: runs.last, lastSubmit: nil, runs: runs.count,
            submits: 0, finalCode: "", hintsRevealed: hints.enumerated().map { PracticeHint(level: $0.offset + 1, text: "hint", at: $0.element) },
            solutionShown: solutionAt != nil, solutionShownAt: solutionAt, continuedFrom: nil)
        outcome.runLog = runs
        return outcome
    }

    static let solvedRuns = [run(1, of: 3, at: 360), run(2, of: 3, at: 660), run(14, of: 22, hidden: 19, at: 1_140), run(22, of: 22, hidden: 19, at: 1_500)]

    @Test func theHeadlineSaysSolvedAndTheTests() {
        let solved = Self.practice(Self.solvedRuns)
        #expect(PracticeTiles.headline(solved) == "Solved")
        #expect(PracticeTiles.testsLine(solved) == "22 of 22 tests · examples 3/3 · hidden 19/19")
        let failed = Self.practice([Self.run(14, of: 22, hidden: 19, at: 900)])
        #expect(PracticeTiles.headline(failed) == "Not solved")
        #expect(PracticeTiles.testsLine(Self.practice([])) == "The tests never ran")
        // A Codebase project says its tasks, which its judge passed.
        var project = Self.practice([])
        project.phasesPassed = ["fix", "scale"]
        #expect(PracticeTiles.testsLine(project, tasks: 3) == "2 of 3 tasks passed")
    }

    @Test func theTimeIsComparedWithTheLastSolve() {
        let solved = Self.practice(Self.solvedRuns)
        let past = [PastSolve(date: Date(timeIntervalSince1970: 0), seconds: 32 * 60)]
        let quicker = PracticeTiles.time(solved, past: past)
        #expect(quicker.label == "Time to solve" && quicker.value == "25 min")
        #expect(quicker.detail == "▼ 7 min vs last time" && quicker.tone == .good)
        let slower = PracticeTiles.time(solved, past: [PastSolve(date: Date(timeIntervalSince1970: 0), seconds: 20 * 60)])
        #expect(slower.detail == "▲ 5 min vs last time" && slower.tone == .bad)
        #expect(PracticeTiles.time(solved, past: []).detail == "first solve")
        #expect(PracticeTiles.time(solved, past: [PastSolve(date: Date(), seconds: nil)]).detail == "of 30 min", "a last solve with no time says nothing about it")
        // Not solved, or a Build attempt: the time taken, never against the last solve.
        let failed = PracticeTiles.time(Self.practice([Self.run(1, of: 3, at: 60)], taken: 1_800), past: past)
        #expect(failed.label == "Time taken" && failed.value == "30 min" && failed.tone == .plain)
        var build = solved
        build.buildFormat = .implementation
        #expect(PracticeTiles.time(build, past: past).label == "Time taken")
    }

    @Test func runsToGreenCountTheRunsAndSayTheFirst() {
        let tile = PracticeTiles.runs(Self.practice(Self.solvedRuns))
        #expect(tile.label == "Runs to green" && tile.value == "4" && tile.detail == "first 1/3 at 6 min")
        #expect(PracticeTiles.runs(Self.practice([Self.run(3, of: 3, at: 200)])).detail == "green on the first run")
        let never = PracticeTiles.runs(Self.practice([Self.run(1, of: 3, at: 60), Self.run(2, of: 3, at: 120)]))
        #expect(never.label == "Runs" && never.value == "2" && never.detail == "best 2/3")
        let compileError = PracticeTiles.runs(Self.practice([Self.run(0, of: 0, at: 60)] + Self.solvedRuns))
        #expect(compileError.label == "Runs to green" && compileError.detail == "first run didn't compile")
        #expect(PracticeTiles.runs(Self.practice([Self.run(0, of: 0, at: 60)])).detail == "never compiled")
        // Green, then broken: Not solved, so its runs aren't "to green".
        let broke = PracticeTiles.runs(Self.practice(Self.solvedRuns + [Self.run(20, of: 22, hidden: 19, at: 1_600)]))
        #expect(broke.label == "Runs" && broke.value == "5")
        var old = Self.practice([])
        old.runLog = nil
        old.runs = 3
        #expect(PracticeTiles.runs(old).detail == "their times weren't kept")
        // A Build attempt says its stages passed, and its best run when it kept no stage.
        var build = Self.practice([Self.run(2, of: 6, at: 900), Self.run(6, of: 6, at: 1_700)])
        build.buildFormat = .implementation
        build.stagesPassed = []
        #expect(PracticeTiles.runs(build).detail == "best 6/6")
        build.stagesPassed = ["one", "two"]
        #expect(PracticeTiles.runs(build).detail == "2 stages passed")
    }

    @Test func hintsSayOfHowManyOnlyWhenKnown() {
        let one = Self.practice(Self.solvedRuns, hints: [840])
        #expect(PracticeTiles.hints(one, total: 3) == PracticeTile(label: "Hints", value: "1", detail: "of 3 · at 14 min"))
        #expect(PracticeTiles.hints(one, total: nil).detail == "at 14 min")
        #expect(PracticeTiles.hints(Self.practice(Self.solvedRuns), total: nil).detail == "none asked")
        #expect(PracticeTiles.hints(Self.practice(Self.solvedRuns), total: 2).detail == "of 2")
    }

    @Test func theSolutionSaysWhenItWasOpened() {
        let own = PracticeTiles.solution(Self.practice(Self.solvedRuns))
        #expect(own.value == "Not opened" && own.detail == "solved on your own" && own.isWords)
        #expect(PracticeTiles.solution(Self.practice(Self.solvedRuns, hints: [60])).detail == "", "a hint was help")
        let opened = PracticeTiles.solution(Self.practice(Self.solvedRuns, solutionAt: 1_200))
        #expect(opened.value == "Opened" && opened.detail == "at 20 min")
    }

    @Test func lastTimeIsASolveBeforeThisAttemptOnly() {
        let now = Date()
        let history = [
            ReportLookSamples.entry(id: "earlier", ended: now.addingTimeInterval(-86_400), solvedAt: 1_800),
            ReportLookSamples.entry(id: "later", ended: now.addingTimeInterval(86_400), solvedAt: 600),
            ReportLookSamples.entry(id: "this", ended: now, solvedAt: 1_500),
        ]
        let past = PracticeTiles.pastSolves(history, question: "q", attempt: "this", endedAt: now, mark: nil)
        #expect(past.map(\.seconds) == [1_800])
    }
}

/// History entries for the tiles' tests: a solved practice of question "q".
private enum ReportLookSamples {
    static func entry(id: String, ended: Date, solvedAt: TimeInterval) -> SessionHistoryEntry {
        let dossier = ProblemDossier(
            id: "q", title: "Q", difficulty: .easy, topics: [], statement: "S", examples: [], constraints: [],
            signature: .function(FunctionSignature(name: "f", params: [], returns: .bool)), clarifications: [], solutionLadder: [],
            wrongApproaches: [], hints: [], tests: [], followUps: [], timePlan: .standard45, rubric: [], neverReveal: [], vocabulary: [],
            interviewerNotes: "", provenance: "test fixture")
        let record = SessionRecord.practice(
            startedAt: ended.addingTimeInterval(-solvedAt - 60), problem: dossier, isRandom: false, language: .python, targetMinutes: 30,
            candidateName: nil, settings: OpenGrindSettings())
        let runs = [PracticeTilesTests.solvedRuns[0], PracticeTilesTests.solvedRuns[3]].enumerated().map { index, run -> PracticeRunTally in
            var run = run
            run.at = index == 0 ? 60 : solvedAt
            return run
        }
        var outcome = PracticeOutcome(
            endedAt: ended, timeTaken: solvedAt + 60, timerUsed: true, targetMinutes: 30, lastRun: runs.last, lastSubmit: nil, runs: runs.count,
            submits: 0, finalCode: "", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        outcome.runLog = runs
        return SessionHistoryEntry(id: id, directory: URL(fileURLWithPath: "/tmp/\(id)"), record: record, outcome: nil, practice: outcome)
    }
}
