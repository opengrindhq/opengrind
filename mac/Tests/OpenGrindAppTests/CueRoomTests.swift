import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindApp

/// The room's side of the new board: the page's posted answer is known, and a tag of cues is news for a board
/// not on screen unless all it does is point or clear.
@Suite("Cues in the room")
struct CueRoomTests {
    @Test func thePagesPostedAnswerIsKnown() {
        #expect(BoardMessage(body: ["type": "board", "v": 1, "id": "c1", "ok": true]) == .board(id: "c1"))
        #expect(BoardMessage(body: ["type": "board", "ok": true]) == nil)
    }

    /// A call that failed or that the page refused whole fails every cue of its tag, with the page's code and hint.
    @Test func aCallWithNothingDoneHasOneReason() throws {
        func response(_ json: String) throws -> BoardResponse { try JSONDecoder().decode(BoardResponse.self, from: Data(json.utf8)) }
        #expect(BoardPageAnswer.wholeFailure(nil)?.hasPrefix("not-open: ") == true)
        let refused = try response(#"{"v": 1, "id": "c2", "ok": false, "error": {"code": "newer-format", "hint": "h"}}"#)
        #expect(BoardPageAnswer.wholeFailure(refused) == "newer-format: h")
        #expect(BoardPageAnswer.wholeFailure(try response(#"{"v": 1, "id": "c3", "ok": true, "seq": 1, "results": []}"#)) == nil)
    }

    @Test func aTagOfCuesIsNewsUnlessItOnlyPointsOrClears() {
        func tag(_ verbs: [String]) -> BoardDrawing {
            .cues(CueTag(text: "[BOARD …]", cues: verbs.map { Cue(verb: $0, text: $0) }))
        }
        #expect(!InterviewModel.isNews(tag(["point"]), notesColumn: false))
        #expect(!InterviewModel.isNews(tag(["point", "clear"]), notesColumn: false))
        #expect(InterviewModel.isNews(tag(["show", "point"]), notesColumn: false))
    }

    /// A lesson's note goes to the notes column, read when the learner looks: never worth taking them to the board. A note on a
    /// figure (named), or any note in an interview, is still news.
    @Test func aLessonsColumnNoteIsNoNews() {
        let column = Cue(verb: "note", text: "note \"seen = passed\"")
        let named = Cue(verb: "note", text: "note a \"start\"", args: ["named": .string("a")])
        func tag(_ cues: [Cue]) -> BoardDrawing { .cues(CueTag(text: "[BOARD …]", cues: cues)) }
        #expect(!InterviewModel.isNews(tag([column]), notesColumn: true))
        #expect(!InterviewModel.isNews(tag([column, Cue(verb: "point", text: "point a")]), notesColumn: true))
        #expect(InterviewModel.isNews(tag([column]), notesColumn: false))
        #expect(InterviewModel.isNews(tag([named]), notesColumn: true))
        #expect(InterviewModel.isNews(tag([column, Cue(verb: "show", text: "show a")]), notesColumn: true))
        #expect(!InterviewModel.isNews(.code(CodeLines(text: "[CODE 4-9]", path: nil, first: 4, last: 9)), notesColumn: true),
                "lines pointed at in the code are no drawing")
    }
}
