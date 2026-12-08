import Foundation
import Testing
@testable import OpenGrindCore

/// A run gives one result per test it was given, and every total comes from those tests: never
/// from however many cases a runner returned, and never from the words of an error.
@Suite struct RunCoverageTests {
    static let tests = [
        TestCase(id: "t1", args: [[1, 5, 3], 2], expected: true, visible: true),
        TestCase(id: "t2", args: [[4, 4], 0], expected: true),
        TestCase(id: "t3", args: [[1], 0], expected: false),
    ]

    static func ok(_ id: String) -> CaseResult {
        CaseResult(testID: id, passed: true, visible: id == "t1", args: [], expected: true, actual: true, outcome: .passed)
    }

    @Test("Covering gives one case per test, in the tests' order, and a missing one is not run")
    func coveringFillsGaps() {
        let returned = RunResult(status: .timeout, language: .python, cases: [Self.ok("t2"), Self.ok("t1"), Self.ok("other")], wallTimeMs: 9)
        let covered = returned.covering(Self.tests)
        #expect(covered.cases.map(\.testID) == ["t1", "t2", "t3"])
        #expect(covered.cases.map(\.status) == [.passed, .passed, .notRun])
        #expect(covered.cases[2].args == Self.tests[2].args && covered.cases[2].expected == Self.tests[2].expected)
        #expect(covered.notRunCount == 1)
        #expect(covered.covering(Self.tests) == covered, "covering twice changes nothing")
    }

    @Test("A brief's total is the tests given, for a runner that returned fewer cases and for a compile error")
    func totalsComeFromTheTests() {
        let fewer = RunResult(status: .timeout, language: .sql, cases: [Self.ok("t1")], wallTimeMs: 2000)
        let brief = RunBrief(fewer, tests: Self.tests, in: Fixtures.dossier)
        #expect(brief.total == 3 && brief.passed == 1 && brief.notRunIDs == ["t2", "t3"] && brief.failingIDs.isEmpty)

        let compile = RunResult(status: .compileError, language: .java, cases: [], message: "error: ';' expected", wallTimeMs: 300)
        let none = RunBrief(compile, tests: Self.tests, in: Fixtures.dossier)
        #expect(none.total == 3 && none.notRunIDs.count == 3 && none.failingIDs.isEmpty && none.failing.isEmpty)
        #expect(!none.saysWhichTestsPass)
    }

    @Test("Not run comes from the outcome: an error that starts with the old words is just an error")
    func notRunIsAnOutcomeNotWords() {
        let worded = CaseResult(testID: "t2", passed: false, visible: false, args: [], expected: true, actual: nil,
                                error: "Not run: something the code itself printed", outcome: .error)
        let run = RunResult(status: .runtimeError, language: .python, cases: [Self.ok("t1"), worded], wallTimeMs: 5)
        let brief = RunBrief(run, tests: Self.tests, in: Fixtures.dossier)
        #expect(brief.failingIDs == ["t2"] && brief.notRunIDs == ["t3"])
    }

    @Test("A case saved before outcomes reads by passed; the runner's own old marker reads as not run")
    func oldCasesDecode() throws {
        let old = """
        [{"testID":"a","passed":true,"visible":true,"args":[],"expected":1,"actual":1,"stdout":"","timeMs":0},
         {"testID":"b","passed":false,"visible":false,"args":[],"expected":1,"actual":2,"stdout":"","timeMs":0},
         {"testID":"c","passed":false,"visible":false,"args":[],"expected":1,"stdout":"","error":"Not run: stopped after test 2 (timeout)","timeMs":0}]
        """
        let cases = try JSONDecoder().decode([CaseResult].self, from: Data(old.utf8))
        #expect(cases.map(\.status) == [.passed, .wrong, .notRun])
        #expect(cases[0].outcome == nil && cases[1].outcome == nil, "only the marker is mapped")
        // A new case keeps its outcome through a save, and its words never change it.
        let saved = try JSONEncoder().encode(Self.ok("t1"))
        #expect(try JSONDecoder().decode(CaseResult.self, from: saved).outcome == .passed)
    }

    @Test("A runtime error's summary names only tests that ran and failed, and counts the rest as not run")
    func summaryNamesNoSkippedTestAsFailing() {
        let crashed = CaseResult(testID: "t2", passed: false, visible: false, args: [[4, 4], 0], expected: true, actual: nil,
                                 error: "IndexError", outcome: .error)
        let run = RunResult(status: .runtimeError, language: .python, cases: [Self.ok("t1"), crashed], wallTimeMs: 5).covering(Self.tests)
        #expect(run.summary.hasPrefix("1/3 tests passed, 1 not run; failing: t2 (expected true got IndexError)"))
        #expect(!run.summary.contains("t3"))
    }

    @Test("A run that never reached the tests shows no cases, and its stages tally nothing")
    func testedCasesAreEmptyWhenNothingRan() {
        for status in [RunResult.Status.compileError, .unavailable, .internalError] {
            let run = RunResult(status: status, language: .python, cases: [], wallTimeMs: 1).covering(Self.tests)
            #expect(run.cases.count == 3 && run.testedCases.isEmpty && !status.ranTests)
            #expect(run.shownFailure == nil)
        }
        #expect(RunResult.Status.timeout.ranTests && RunResult.Status.runtimeError.ranTests)
    }

    @Test("The thinker's log lists no skipped test, and none at all for a run that never reached the tests")
    func thinkerLogSkipsNotRun() {
        let tests = (1...40).map { TestCase(id: "h\($0)", args: [.array([.int(Int64($0))]), 0], expected: true) }
        let compile = RunResult(status: .compileError, language: .python, cases: [], message: "SyntaxError", wallTimeMs: 3).covering(tests)
        var update = ThinkerUpdate(
            reasons: [.testRun], elapsed: 60, totalDuration: 2700, phase: .coding, phaseElapsed: 10, phaseBudget: 600,
            hintLevelGiven: 0, newTranscript: [], code: nil, language: .python,
            testRuns: [TestRunRecord(at: 60, code: "x", result: compile)])
        #expect(update.logLines().count == 1, "\(update.logLines())")
        let wrong = (1...40).map {
            CaseResult(testID: "h\($0)", passed: false, visible: false, args: [.array([.int(Int64($0))]), 0], expected: true, actual: false, outcome: .wrong)
        }
        update.testRuns = [TestRunRecord(at: 60, code: "x", result: RunResult(status: .failed, language: .python, cases: wrong, wallTimeMs: 3))]
        #expect(update.logLines().count == 1 + RunBrief.maxFailing)
    }
}
