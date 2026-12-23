import Foundation
import Testing
@testable import OpenGrindSession

/// A round goes to the API as a stage and the taxonomy's round kind, comes back the same, and shows as an older screen's
/// word, which must agree with `older_words` in catalog/round-words.yaml.
@Suite("Round words")
struct RoundWordsTests {
    static func roundTrip(_ round: Experience.Round) throws -> (sent: [String: Any], back: Experience.Round) {
        let experience = Experience(id: -1, company: "amazon", date: Date(timeIntervalSince1970: 1_790_000_000), precision: "month", postedAt: Date(), rounds: [round])
        let clientID = "00000000-0000-4000-8000-000000000000"
        let body = try #require(PostBody.body(from: experience, clientID: clientID))
        let json = try #require(try JSONSerialization.jsonObject(with: Data(body.utf8)) as? [String: Any])
        let sent = try #require((json["rounds"] as? [[String: Any]])?.first)
        let back = try #require(PostBody.experience(fromBody: body, serverID: nil, clientID: clientID)?.rounds.first)
        return (sent, back)
    }

    @Test func aPickedRoundGoesAsItsStageAndKindAndComesBack() throws {
        let (sent, back) = try Self.roundTrip(.init(position: 1, kind: "other", stage: "loop", category: "build"))
        #expect(sent["stage"] as? String == "loop" && sent["kind"] as? String == "lld")
        #expect(back.stage == "loop" && back.category == "build" && back.kind == "other")

        let (oa, oaBack) = try Self.roundTrip(.init(position: 1, kind: "online-assessment", stage: "oa", category: "dsa"))
        #expect(oa["stage"] as? String == "oa" && oa["kind"] as? String == "dsa")
        #expect(oaBack.kind == "online-assessment" && oaBack.category == "dsa")

        let (none, _) = try Self.roundTrip(.init(position: 1, kind: "other", stage: "team-match", category: nil))
        #expect(none["stage"] as? String == "team-match" && none["kind"] as? String == "other")
    }

    @Test func anOlderRoundStillGoesByItsWord() throws {
        let (sent, back) = try Self.roundTrip(.init(position: 1, kind: "system-design"))
        #expect(sent["stage"] as? String == "loop" && sent["kind"] as? String == "system-design")
        #expect(back.stage == "loop" && back.category == "system-design")
        var draft = ShareDraft.DraftRound()
        draft.stage = nil
        draft.category = nil
        draft.kind = "phone"
        #expect(draft.roundStage == "phone" && draft.roundCategory == "dsa", "an older draft reads its one word")
    }

    @Test func everyCategoryHasAKindAndBack() {
        for category in ["dsa", "build", "system-design", "sql", "behavioural", "fundamentals"] {
            #expect(RoundWords.category(forKind: RoundWords.kind(forCategory: category)) == category)
        }
        #expect(RoundWords.kind(forCategory: "debug-review") == "other" && RoundWords.kind(forCategory: nil) == "other")
        #expect(RoundWords.category(forKind: "machine-coding") == "build" && RoundWords.category(forKind: "implementation") == "build")
    }

    @Test func aRoundSaysItsStageAndCategory() {
        func round(_ kind: String, _ stage: String?, _ category: String?) -> Experience.Round { .init(position: 1, kind: kind, stage: stage, category: category) }
        #expect(RoundWords.title(of: round("other", "loop", "sql")) == "The loop · SQL", "the word alone would say Other")
        #expect(RoundWords.title(of: round("other", "take-home", "build")) == "Take-home project · Low-level design")
        #expect(RoundWords.title(of: round("other", "team-match", nil)) == "Team match")
        #expect(RoundWords.title(of: round("coding", nil, nil)) == "The loop · Coding", "an older round reads its one word")
        #expect(RoundWords.title(of: round("phone", nil, nil)) == "Phone screen · Coding")
        #expect(RoundWords.shape(of: round("other", "loop", "sql")) == "SQL")
        #expect(RoundWords.shape(of: round("other", "loop", nil)) == "Interview")
        #expect(RoundWords.shape(of: round("online-assessment", "oa", "dsa")) == "Online assessment")
    }

    /// `categories` are the taxonomy's, read from the file itself, under the app's own names. A name the taxonomy has and the app
    /// doesn't is one of the older ones, so a section of a list of yours that has it is still known.
    @Test func theCategoriesAreTheTaxonomys() throws {
        let file = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../../catalog/taxonomy.yaml").standardized
        let lines = try String(contentsOf: file, encoding: .utf8).components(separatedBy: "\n")
        var found: [(id: String, name: String)] = []
        for (index, line) in lines.enumerated() where line.hasPrefix("  - id: ") {
            let name = lines[index + 1].replacingOccurrences(of: "    name: ", with: "").trimmingCharacters(in: CharacterSet(charactersIn: "\" "))
            found.append((String(line.dropFirst("  - id: ".count)), name))
        }
        #expect(Set(found.map(\.id)) == Set(RoundWords.categories.map(\.id)) && found.count == RoundWords.categories.count)
        for (id, name) in found { #expect(HomeFile.shared.presentName(name) == RoundWords.name(ofCategory: id)) }
    }

    /// `importWord` is `older_words` in catalog/round-words.yaml, read from the file itself.
    @Test func theImportWordsAreTheCatalogs() throws {
        let file = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../../catalog/round-words.yaml").standardized
        let text = try String(contentsOf: file, encoding: .utf8)
        func map(_ key: String) throws -> [String: String] {
            let line = try #require(text.components(separatedBy: "\n").first { $0.trimmingCharacters(in: .whitespaces).hasPrefix(key + ": {") })
            let inner = line[line.index(after: try #require(line.firstIndex(of: "{")))..<(try #require(line.firstIndex(of: "}")))]
            return Dictionary(uniqueKeysWithValues: inner.split(separator: ",").map { pair in
                let parts = pair.split(separator: ":").map { $0.trimmingCharacters(in: .whitespaces) }
                return (parts[0], parts[1])
            })
        }
        let kinds = try map("kinds"), stages = try map("stages")
        #expect(kinds.count >= 9)
        for (kind, word) in kinds {
            #expect(RoundWords.importWord(stage: "loop", kind: kind) == word, "\(kind)")
        }
        for (stage, word) in stages {
            #expect(RoundWords.importWord(stage: stage, kind: "dsa") == word, "\(stage)")
        }
    }
}
