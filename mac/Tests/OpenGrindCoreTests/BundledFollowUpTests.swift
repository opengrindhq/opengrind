import Foundation
import Testing
@testable import OpenGrindCore

/// The bundled dossiers' follow-ups carry worked examples with their answers. In the first recorded
/// interview the interviewer made up its own example for Best Time to Buy and Sell Stock's
/// unlimited-trades follow-up, got the sums wrong ("4 plus 1 is 5 in total, and it's less than 7"),
/// and agreed that you could hold several shares at once. The builders in tools/problems compute
/// the examples and check them against brute force; this reads what shipped.
@Suite struct BundledFollowUpTests {
    /// The catalog's question files (schema 2) as the server serves them, from the build
    /// `scripts/bundle-catalog.sh` leaves in `mac/build/catalog`: this target doesn't depend on
    /// OpenGrindDossier.
    static let questions = URL(fileURLWithPath: #filePath)
        .deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        .appending(path: "build/catalog/q")

    /// Whether `scripts/bundle-catalog.sh` has been run; these tests skip, with that reason, when it hasn't.
    static var built: Bool { FileManager.default.fileExists(atPath: questions.path) }

    /// The parts of a question file these tests read.
    struct Question: Decodable {
        struct Interview: Decodable { var followUps: [FollowUp] }
        struct Tests: Decodable { var examples: [Example] }
        struct Example: Decodable { var args: JSONValue; var expected: JSONValue }
        var interview: Interview
        var tests: Tests
        var followUps: [FollowUp] { interview.followUps }
    }

    static func question(_ id: String) throws -> Question {
        try JSONValue.decode(Question.self, from: Data(contentsOf: questions.appending(path: "\(id).json")))
    }

    @Test(.enabled(if: BundledFollowUpTests.built, "run mac/scripts/bundle-catalog.sh first")) func unlimitedTradesHasTheRightNumbers() throws {
        let d = try Self.question("best-time-to-buy-and-sell-stock")
        let example = try #require(d.tests.examples.first)
        let prices = try #require(example.args["prices"]?.arrayValue).compactMap(\.intValue).map(Int.init)
        let rises = zip(prices, prices.dropFirst()).map { max(0, $1 - $0) }.reduce(0, +)
        let oneTrade = try #require(example.expected.intValue)
        let answer = d.followUps[0].goodAnswer
        #expect(d.followUps[0].question.contains("as many times as you like"))
        #expect(answer.contains("On \(prices.map(String.init).joined(separator: ", "))"))
        #expect(answer.contains("\(rises) in all, against \(oneTrade) for one trade"), "\(answer)")
        #expect(answer.contains("One share is always enough"))
    }

    /// Follow-ups that change the answer for a given input (a variant, a different output) carry an
    /// example; the ones about method, memory or scale ("why is it safe", "spread across machines",
    /// "bigger than 64 bits" aside) needn't.
    @Test(.enabled(if: BundledFollowUpTests.built, "run mac/scripts/bundle-catalog.sh first"), arguments: [
        ("best-time-to-buy-and-sell-stock", [0, 1, 2, 3]), ("coin-change", [0, 1, 2]), ("coin-change-ii", [0, 1, 2, 3]),
        ("kth-largest-element-in-a-stream", [0, 1]), ("trapping-rain-water", [2, 3]),
    ])
    func variantsCarryAWorkedExample(id: String, indices: [Int]) throws {
        let d = try Self.question(id)
        for i in indices {
            let answer = d.followUps[i].goodAnswer
            #expect(answer.contains(/(On|For|With) [^.]*\d/), "\(id) follow-up \(i + 1): \(answer)")
        }
    }
}
