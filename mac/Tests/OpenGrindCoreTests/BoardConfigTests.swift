import CryptoKit
import Foundation
import Testing
@testable import OpenGrindCore

/// The board engine's one switch and its new types: with no board data a config is byte for byte what it was.
@Suite struct BoardConfigTests {
    static func digest(_ config: InterviewConfig) throws -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys]
        return SHA256.hash(data: try encoder.encode(config)).map { String(format: "%02x", $0) }.joined()
    }

    static let facts: JSONValue = .object(["kind": .null, "has": .object(["tests": .bool(false)])])

    @Test func noBoardEncodesAsBefore() throws {
        // Digests of these two configs' encodings taken before InterviewConfig had a board field.
        #expect(try Self.digest(InterviewConfig(dossier: Fixtures.dossier)) == "adfc2f44873735e022fc0191c4e1db76544091575aeeae18f361a7ee21138b8c")
        #expect(try Self.digest(InterviewConfig(dossier: Fixtures.dossier, strictness: .demanding, purpose: .learn))
            == "1cf6c4314344dfdd30f2fc2b402fb7af3d976277e34b615f43f04e41a992593f")
        #expect(!InterviewConfig(dossier: Fixtures.dossier).usesCues)
    }

    @Test func boardRoundTrips() throws {
        let board = BoardData(facts: Self.facts, figures: [.object(["format": .int(1), "id": .string("f")])])
        let config = InterviewConfig(dossier: Fixtures.dossier, board: board)
        #expect(config.usesCues)
        let data = try JSONEncoder().encode(config)
        let back = try JSONDecoder().decode(InterviewConfig.self, from: data)
        #expect(back.board == board)
        #expect(back == config)
        let object = try #require(try JSONSerialization.jsonObject(with: data) as? [String: Any])
        let stored = try #require(object["board"] as? [String: Any])
        #expect(stored["format"] as? Int == 1)
        #expect(stored["values"] == nil)
    }

    @Test func newerBoardDataIsRefused() {
        let json = #"{"format": 2, "facts": {}}"#
        #expect(throws: DecodingError.self) { try JSONDecoder().decode(BoardData.self, from: Data(json.utf8)) }
    }

    @Test func clientInfoIsTheBundledCopy() throws {
        let client = ClientInfo.current
        #expect(client.client >= 1)
        #expect(!client.verbs.isEmpty)
        let cues = try #require(try JSONSerialization.jsonObject(with: BoardFormats.data("cues")) as? [String: Any])
        let verbs = try #require(cues["verbs"] as? [String: Any])
        #expect(Set(client.verbs).isSubset(of: Set(verbs.keys)))
        for name in ["figure", "sheet"] { #expect(BoardFormats.url(name) != nil) }
    }

    @Test func cuesTravelAsADrawing() throws {
        let tag = CueTag(text: #"[BOARD show f; callout p "a \x5bword\x5d"]"#, cues: [
            Cue(verb: "show", text: "show f", args: ["figure": .string("f")]),
            Cue(verb: "callout", text: #"callout p "a \x5bword\x5d""#),
        ])
        let drawing = BoardDrawing.cues(tag)
        #expect(drawing.tag == tag.text)
        #expect(drawing.cues == tag.cues)
        #expect(tag.cues.flatMap { BoardDrawing.quotedWords($0.text) } == ["a [word]"])
    }

    @Test func aRequestCarriesItsOp() throws {
        let tag = CueTag(text: "[BOARD add]", cues: [Cue(verb: "add", text: "add")])
        let data = try JSONEncoder().encode(BoardRequest(id: "r1", op: .cue(seq: 3, tag: tag)))
        let object = try #require(try JSONSerialization.jsonObject(with: data) as? [String: Any])
        #expect(object["v"] as? Int == 1)
        #expect(object["op"] as? String == "cue")
        #expect(object["seq"] as? Int == 3)
        #expect(object["post"] == nil)
        let response = #"{"v": 1, "id": "r1", "ok": false, "error": {"code": "not-open", "hint": "open first"}}"#
        let read = try JSONDecoder().decode(BoardResponse.self, from: Data(response.utf8))
        #expect(read.error?.code == .notOpen)
    }

    @Test func aLessonsCueCarriesItsHeading() throws {
        let tag = CueTag(text: "[BOARD note \"30 TB\"]", cues: [Cue(verb: "note", text: "note \"30 TB\"")])
        let with = try JSONEncoder().encode(BoardRequest(id: "r1", op: .cue(seq: 3, tag: tag, heading: "How big is it?")))
        #expect((try JSONSerialization.jsonObject(with: with) as? [String: Any])?["heading"] as? String == "How big is it?")
        let without = try JSONEncoder().encode(BoardRequest(id: "r1", op: .cue(seq: 3, tag: tag)))
        #expect((try JSONSerialization.jsonObject(with: without) as? [String: Any])?["heading"] == nil)
        let lesson = LessonProgress(titles: ["The big picture", "How big is it?"], current: 1, waitingForGoOn: false)
        #expect(BoardRequest.noteHeading(lesson: lesson, stage: "Idea") == "How big is it?")
        #expect(BoardRequest.noteHeading(lesson: nil, stage: "Idea") == "Idea")
        #expect(BoardRequest.noteHeading(lesson: LessonProgress(titles: ["A"], current: nil, waitingForGoOn: false), stage: nil) == nil)
    }

    /// A Socratic lesson's notes go under the stage its room's track shows, never the engine's code-round phase names.
    @Test func aSocraticLessonsHeadingIsTheTracksStage() {
        for phase in [Phase.approach, .coding] {
            #expect(Fixtures.designDossier.learnStage(phase) == DesignStage(phase).title(.hld))
            #expect(Fixtures.mlDossier.learnStage(phase) == DesignStage(phase).title(.ml))
            #expect(Fixtures.buildDossier().learnStage(phase) == phase.name(for: .build))
            #expect(Fixtures.dossier.learnStage(phase) == LearnStage(phase).title)
            for problem in [Fixtures.designDossier, Fixtures.mlDossier, Fixtures.buildDossier(), Fixtures.dossier] {
                #expect(problem.learnStage(phase) != phase.displayName, "\(problem.id) \(phase)")
            }
        }
    }
}
