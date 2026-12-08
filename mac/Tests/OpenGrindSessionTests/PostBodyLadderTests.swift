import Foundation
import Testing
@testable import OpenGrindSession

/// A role and level picked from the company's ladder go to the API as a family and a band, so the post joins its What to expect
/// page as it is; typed ones go as words for the review to map.
@Suite("A post's role and level")
struct PostBodyLadderTests {
    static func post(family: String?, band: String?) throws -> [String: Any] {
        var experience = Experience(
            id: -1, company: "amazon", role: "Software engineer", level: "SDE II", date: Date(timeIntervalSince1970: 1_790_000_000),
            precision: "month", postedAt: Date(), rounds: [.init(position: 1, kind: "coding", minutes: 60, notes: nil, questions: [])])
        experience.family = family
        experience.band = band
        let body = try #require(PostBody.body(from: experience, clientID: "00000000-0000-4000-8000-000000000000"))
        return try #require(try JSONSerialization.jsonObject(with: Data(body.utf8)) as? [String: Any])
    }

    @Test func pickedFromTheLadderSendsTheFamilyAndBand() throws {
        let post = try Self.post(family: "swe", band: "mid")
        #expect(post["family"] as? String == "swe" && post["band"] as? String == "mid")
        #expect(post["role_text"] == nil && post["level_text"] == nil)
    }

    @Test func typedSendsTheWords() throws {
        let post = try Self.post(family: nil, band: nil)
        #expect(post["role_text"] as? String == "Software engineer" && post["level_text"] as? String == "SDE II")
        #expect(post["family"] == nil && post["band"] == nil)
    }
}
