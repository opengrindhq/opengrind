import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

@Suite("Online assessment's pick")
struct AssessmentRunPickTests {
    typealias Candidate = AssessmentRunPick.Candidate
    typealias Past = AssessmentRunPick.Past

    static let now = Date(timeIntervalSince1970: 1_800_000_000)
    static func daysAgo(_ days: Double) -> Date { now.addingTimeInterval(-days * 24 * 60 * 60) }

    static let candidates: [Candidate] = [
        Candidate(id: "easy", difficulty: .easy, status: .none),
        Candidate(id: "medium-a", difficulty: .medium, status: .none),
        Candidate(id: "medium-b", difficulty: .medium, status: .solved),
        Candidate(id: "hard", difficulty: .hard, status: .none),
    ]

    static func ids(_ pool: [Candidate]) -> Set<String> { Set(pool.map(\.id)) }

    @Test func mediumOnly() {
        #expect(Self.ids(AssessmentRunPick.pool(Self.candidates, past: [], now: Self.now)) == ["medium-a", "medium-b"])
    }

    @Test func languageAndFrameworkFilters() {
        var candidates = Self.candidates
        candidates[1].fits = false
        #expect(Self.ids(AssessmentRunPick.pool(candidates, past: [], now: Self.now)) == ["medium-b"])
        candidates[2].fits = false
        #expect(AssessmentRunPick.pool(candidates, past: [], now: Self.now).isEmpty, "only the filters empty a pool")
    }

    @Test func skipsTheRecentAndTheEarlierRunsQuestions() {
        let extra = Candidate(id: "medium-c", difficulty: .medium, status: .attempted)
        let past = [
            Past(id: "medium-a", startedAt: Self.daysAgo(3), inRun: false),
            Past(id: "medium-b", startedAt: Self.daysAgo(200), inRun: true),
            Past(id: "medium-c", startedAt: Self.daysAgo(31), inRun: false),
        ]
        #expect(Self.ids(AssessmentRunPick.pool(Self.candidates + [extra], past: past, now: Self.now)) == ["medium-c"])
    }

    @Test func fallsBackInOrder() {
        // Every Medium question is recent: the 30-day rule goes, the earlier run's question stays out.
        let recent = [
            Past(id: "medium-a", startedAt: Self.daysAgo(2), inRun: false),
            Past(id: "medium-b", startedAt: Self.daysAgo(2), inRun: true),
        ]
        #expect(Self.ids(AssessmentRunPick.pool(Self.candidates, past: recent, now: Self.now)) == ["medium-a"])
        // Every one was in an earlier run too: the whole pool.
        let used = recent.map { Past(id: $0.id, startedAt: $0.startedAt, inRun: true) }
        #expect(Self.ids(AssessmentRunPick.pool(Self.candidates, past: used, now: Self.now)) == ["medium-a", "medium-b"])
        // One Medium app task, done last week: still picked.
        let one = [Candidate(id: "clinic", difficulty: .medium, status: .attempted)]
        var generator = RandomPickTests.Seeded(state: 7)
        #expect(AssessmentRunPick.choose(
            from: one, past: [Past(id: "clinic", startedAt: Self.daysAgo(7), inRun: true)], now: Self.now, using: &generator) == "clinic")
    }

    @Test func aListsIdsLimitTheRightPart() {
        #expect(Self.ids(AssessmentRunPick.pool(Self.candidates, past: [], now: Self.now, within: ["medium-b", "hard"])) == ["medium-b"])
        #expect(AssessmentRunPick.pool(Self.candidates, past: [], now: Self.now, within: ["easy"]).isEmpty)
    }

    @Test func seededAndRepeatable() {
        let many = (0..<20).map { Candidate(id: "q\($0)", difficulty: .medium, status: $0 % 2 == 0 ? .none : .solved) }
        func picks(_ seed: UInt64) -> [String] {
            var generator = RandomPickTests.Seeded(state: seed)
            return (0..<10).compactMap { _ in AssessmentRunPick.choose(from: many, past: [], now: Self.now, using: &generator) }
        }
        #expect(picks(11) == picks(11))
        #expect(picks(11).count == 10)
    }
}
