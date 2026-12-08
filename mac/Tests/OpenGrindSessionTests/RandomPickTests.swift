import Foundation
import Testing
@testable import OpenGrindSession

@Suite("Random pick")
struct RandomPickTests {
    /// The same rolls every run.
    struct Seeded: RandomNumberGenerator {
        var state: UInt64
        mutating func next() -> UInt64 {
            state = state &* 6364136223846793005 &+ 1442695040888963407
            return state
        }
    }

    static let candidates: [(id: String, status: QuestionStatus)] = [
        ("new", .none), ("tried", .attempted), ("helped", .solvedWithHelp), ("done", .solved),
    ]

    static func counts(for kind: SessionKind, last: String? = nil, rolls: Int = 6000) -> [String: Int] {
        var generator = Seeded(state: 42)
        var counts: [String: Int] = [:]
        for _ in 0..<rolls {
            if let id = RandomPick.choose(from: candidates, for: kind, last: last, using: &generator) { counts[id, default: 0] += 1 }
        }
        return counts
    }

    @Test func learnLeansToQuestionsNotStarted() {
        let counts = Self.counts(for: .learn)
        #expect(counts["new", default: 0] > counts["tried", default: 0])
        #expect(counts["tried", default: 0] > counts["done", default: 0])
        #expect(counts["done", default: 0] > 0, "a solved question can still come up")
    }

    @Test func practiceLeansToUnsolvedAttempts() {
        let counts = Self.counts(for: .practice)
        #expect(counts["tried", default: 0] > counts["helped", default: 0])
        #expect(counts["helped", default: 0] > counts["new", default: 0])
        #expect(counts["new", default: 0] > counts["done", default: 0])
    }

    @Test func interviewLeansToUnsolved() {
        let counts = Self.counts(for: .interview)
        #expect(counts["new", default: 0] > counts["helped", default: 0])
        #expect(counts["helped", default: 0] > counts["done", default: 0])
    }

    @Test func skipsTheLastQuestionWhileThereIsAnother() {
        #expect(Self.counts(for: .practice, last: "tried")["tried"] == nil)
        var generator = Seeded(state: 1)
        #expect(RandomPick.choose(from: [("only", .solved)], for: .learn, last: "only", using: &generator) == "only")
    }

    @Test func nothingToPickFromIsNil() {
        #expect(RandomPick.choose(from: [], for: .interview, last: nil) == nil)
    }
}
