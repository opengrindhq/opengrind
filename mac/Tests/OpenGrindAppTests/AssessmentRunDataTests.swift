import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// An online assessment's page as figures: the tests across both parts as a count, each part's card, its timeline marks and what didn't
/// pass. The run read here is the report-look tour's synthetic sample, so nothing is a real session.
@Suite("Assessment run page")
@MainActor
struct AssessmentRunDataTests {
    private func store() -> SessionStore {
        SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-run-page").url))
    }

    private func sample() throws -> (data: AssessmentRunData, part1: SessionHistoryEntry, part2: SessionHistoryEntry) {
        let store = store()
        let token = try #require(ReportLookTour.saveRunSamples(store).first?.id)
        guard case .run(let id) = HistoryPage(token: token) else { throw CancellationError() }
        let parts = store.history().filter { $0.record.run?.id == id }
        let part1 = try #require(parts.first { $0.record.run?.part == 1 })
        let part2 = try #require(parts.first { $0.record.run?.part == 2 })
        let directory = SessionDirectory(url: part2.directory)
        return (AssessmentRunData.make(part1: part1, part2: part2, attempt: directory.readCodebase(), reviewed: directory.readCodebaseReport() != nil),
                part1, part2)
    }

    @Test func theTestsAcrossBothPartsAreACount() throws {
        let data = try sample().data
        #expect(data.headline == "22 of 30")
        #expect(data.line == "tests passed across both parts.")
        #expect(data.facts == ["2 parts", "105 min allowed", "With AI on part 2"])
        #expect(data.offsets == [0, 45], "part 2's band starts where part 1's minutes end")
    }

    @Test func eachPartHasItsTestsTimeAndDetail() throws {
        let (data, part1, part2) = try sample()
        let one = data.parts[0], two = data.parts[1]
        #expect(one.id == part1.id && one.kind == "Coding" && one.tests == .init(passed: 16, total: 16))
        #expect(one.minutesUsed == 33 && one.minutesAllowed == 45)
        #expect(one.detail == "Python 3 · examples 3/3 · hidden 13/13")
        #expect(one.missed.isEmpty)
        #expect(one.marks.count == 3 && one.marks.last?.submit == true && one.marks.filter(\.submit).count == 1)
        #expect(two.id == part2.id && two.kind == "App task" && two.tests == .init(passed: 6, total: 14))
        #expect(two.minutesUsed == 52 && two.minutesAllowed == 60)
        #expect(two.detail == "Java · examples 4/4 · hidden 2/10 · 1 phase opened · not reviewed yet")
        #expect(two.missed == ["Add the waiting list: 8 of 14 tests didn't pass."], "per phase, as counts: no test is named")
        #expect(two.marks.map(\.submit) == [false, false, false, true] && two.marks.last?.minute == 52)
    }

    @Test func aPartNeverStartedIsSaidAndLeftOutOfTheCount() throws {
        let part1 = try sample().part1
        let data = AssessmentRunData.make(part1: part1, part2: nil, attempt: nil, reviewed: false)
        #expect(data.headline == "16 of 16")
        #expect(data.line == "tests passed in part 1. Part 2 was never started.")
        #expect(data.parts[1].title == "Not started" && data.parts[1].missed == ["Not started."] && data.parts[1].detail == "Not started")
        #expect(data.allowedMinutes == 105, "a part never reached keeps its minutes")
        let none = AssessmentRunData.make(part1: nil, part2: nil, attempt: nil, reviewed: false)
        #expect(none.headline == "No tests judged" && none.line == "Part 1 was never started. Part 2 was never started.")
    }

    @Test func whatDidntPassCountsExamplesAndHiddenTestsApart() {
        typealias Count = AssessmentRunData.Count
        #expect(AssessmentRunData.missedLine(examples: Count(passed: 2, total: 3), hidden: Count(passed: 9, total: 13))
            == "Didn't pass: 1 of 3 examples, 4 of 13 hidden tests.")
        #expect(AssessmentRunData.missedLine(examples: Count(passed: 1, total: 1), hidden: Count(passed: 0, total: 1))
            == "Didn't pass: 1 of 1 hidden test.")
        #expect(AssessmentRunData.missedLine(examples: Count(passed: 3, total: 3), hidden: Count(passed: 13, total: 13)) == nil)
    }
}
