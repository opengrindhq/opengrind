import Foundation
import Testing
@testable import OpenGrindCore

@Suite struct RunBriefTests {
    static func failing(_ id: String, args: [JSONValue], visible: Bool = false, error: String? = nil) -> CaseResult {
        CaseResult(testID: id, passed: false, visible: visible, args: args, expected: true, actual: error == nil ? false : nil, error: error)
    }

    @Test func smallestFailingInputComesFirst() {
        let result = RunResult(status: .failed, language: .python, cases: [
            Self.failing("big", args: [[1, 2, 3, 4, 5, 6], 1]),
            CaseResult(testID: "ok", passed: true, visible: true, args: [[1], 0], expected: true, actual: true),
            Self.failing("small-a", args: [[1, 1], 0]),
            Self.failing("small-b", args: [[2, 2], 0]),
        ], wallTimeMs: 10)
        let brief = RunBrief(result, in: Fixtures.dossier)
        #expect(brief.failing.map(\.testID) == ["small-a", "small-b", "big"], "smallest first, ties in test order")
        #expect(brief.smallestFailure?.input == "nums = [1, 1], k = 0", "named after the signature")
        #expect(brief.smallestFailure?.got == "false")
        #expect(brief.passingIDs == ["ok"] && brief.passed == 1 && brief.total == 4)
        #expect(brief.tally(in: .python) == "1 of 4 passed")
    }

    /// `failing` keeps only the smallest ten: a hidden test past them is still marked hidden, in the
    /// thinker's state as well as the fact sheet.
    @Test func hiddenFailuresPastTheSmallestTenAreStillHidden() {
        let examples = (1...10).map { Self.failing("e\($0)", args: [.int(Int64($0))], visible: true) }
        let large = (1...4).map { Self.failing("h-large-\($0)", args: [.array(Array(repeating: .int(7), count: 50))]) }
        let result = RunResult(status: .failed, language: .python, cases: examples + large, wallTimeMs: 10)
        let brief = RunBrief(result, in: Fixtures.dossier)
        #expect(brief.failing.count == 10 && !brief.failing.contains { $0.testID.hasPrefix("h-") })
        let hidden = brief.hiddenFailingIDs(examples: Set(examples.map(\.testID)))
        #expect(hidden == Set(large.map(\.testID)))
        let note = QuietCheckNote(
            check: QuietCheck(at: 60, language: .python, stage: nil, brief: brief), ofCurrentCode: true,
            examples: Set(examples.map(\.testID)))
        let failingLine = try! #require(note.lines().first { $0.hasPrefix("  Failing:") })
        #expect(failingLine.contains("h-large-1 (hidden), h-large-2 (hidden)"))
        #expect(failingLine.contains("e10,") && !failingLine.contains("e10 (hidden)"))
    }

    @Test func notRunCasesAreNeitherPassingNorFailing() {
        let result = RunResult(status: .timeout, language: .python, cases: [
            CaseResult(testID: "a", passed: true, visible: true, args: [1], expected: 1, actual: 1),
            Self.failing("b", args: [2], error: "Timed out after 2 s"),
            // Not run by its outcome; its words are never read.
            CaseResult(testID: "c", passed: false, visible: false, args: [3], expected: 3, actual: nil,
                       error: "skipped after test 2", outcome: .notRun),
        ], wallTimeMs: 2100)
        let brief = RunBrief(result, in: Fixtures.dossier)
        #expect(brief.passingIDs == ["a"] && brief.failingIDs == ["b"] && brief.notRunIDs == ["c"])
        #expect(brief.mayBeLoad && brief.coarse == .unknown)
        #expect(brief.tally(in: .python).contains("possibly because the Mac was busy"))
    }

    @Test func compileErrorKeepsTheMessageCut() {
        let message = String(repeating: "x", count: 5_000)
        let brief = RunBrief(RunResult(status: .compileError, language: .java, cases: [], message: message, wallTimeMs: 300),
                             in: Fixtures.dossier)
        #expect(brief.message?.count == RunBrief.maxMessage)
        #expect(!brief.saysWhichTestsPass && brief.coarse == .doesNotRun)
        #expect(brief.tally(in: .java) == "it did not compile")
    }

    @Test func aLoadErrorSaysNothingAboutAnyTest() {
        let error = "NameError: name 'sean' is not defined"
        let result = RunResult(status: .runtimeError, language: .python, cases: [
            Self.failing("a", args: [1], error: error), Self.failing("b", args: [2], error: error),
        ], message: error, wallTimeMs: 40)
        let brief = RunBrief(result, in: Fixtures.dossier)
        #expect(brief.loadError == true && !brief.saysWhichTestsPass && brief.coarse == .doesNotRun)
        // One crash among answers is not a load error.
        let mixed = RunResult(status: .runtimeError, language: .python, cases: [
            Self.failing("a", args: [1], error: error), Self.failing("b", args: [2]),
        ], message: nil, wallTimeMs: 40)
        #expect(RunBrief(mixed, in: Fixtures.dossier).loadError == nil)
    }

    @Test func aHugeHiddenInputIsAbbreviated() {
        let huge = JSONValue.array((0..<20_000).map { JSONValue.int(Int64($0)) })
        let brief = RunBrief(RunResult(status: .failed, language: .python, cases: [Self.failing("large", args: [huge, 1])], wallTimeMs: 900),
                             in: Fixtures.dossier)
        let failure = try! #require(brief.failing.first)
        #expect(failure.input.count < 460)
        #expect(failure.input.hasPrefix("nums = 20000 items: [0, 1,") && failure.input.contains("19999]"), "\(failure.input)")
        #expect(failure.input.hasSuffix("(full input: test large)"))
        #expect(failure.size == 20_001, "the size is the real input's, by type: items, and one for k")
    }

    @Test func theRoomShowsTheFirstFailingExampleElseTheFirstHiddenFailure() {
        let result = RunResult(status: .failed, language: .python, cases: [
            Self.failing("h1", args: [1]), Self.failing("e2", args: [2], visible: true), Self.failing("h3", args: [3]),
        ], wallTimeMs: 10)
        #expect(result.shownFailure?.testID == "e2")
        let hiddenOnly = RunResult(status: .failed, language: .python, cases: [Self.failing("h1", args: [1]), Self.failing("h3", args: [3])], wallTimeMs: 10)
        #expect(hiddenOnly.shownFailure?.testID == "h1")
    }
}
