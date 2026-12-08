import Foundation
import Synchronization
import Testing
@testable import OpenGrindCore

/// The cue log's sentences and the page's answers handed to a session: the parts the room and the simulator
/// share.
@Suite("Cue log and the page's answers")
struct CueLogTests {
    @Test func aTagBelongsToTheSentenceItSitsInOrOpens() {
        let tag = "[BOARD see a]"
        #expect(CueLog.sentence(around: tag, in: "First. \(tag) Here are the values. Then more.") == "Here are the values.")
        #expect(CueLog.sentence(around: tag, in: "Look at \(tag) the middle one? Yes.") == "Look at the middle one?")
        #expect(CueLog.sentence(around: tag, in: "\(tag) Start here.") == "Start here.")
        #expect(CueLog.sentence(around: tag, in: "One. Two is 1.5 long. \(tag)") == "Two is 1.5 long.", "after the last sentence")
        #expect(CueLog.sentence(around: tag, in: "No tag here.") == nil)
        #expect(CueLog.sentence(around: tag, in: "A [BOARD point a:0] and \(tag) b.") == "A and b.", "other tags are taken out")
    }

    /// The same tag written twice is two reads, each matched to its own drawing; a read never drawn keeps no seq.
    @Test func aRepeatedTagIsMatchedReadByRead() {
        let tag = "[BOARD clear a]"
        func read(_ t: TimeInterval) -> SessionEvent { SessionEvent(t: t, clock: t, kind: .cuesRead(tag: tag, kept: ["clear a"], drops: [])) }
        func reply(_ t: TimeInterval, _ n: Int) -> SessionEvent {
            SessionEvent(t: t, clock: t, kind: .talkerReply(record: TalkerReplyRecord(
                trigger: "turn", tags: [], raw: "Step \(n). \(tag) Gone \(n).", spoken: "Step \(n). Gone \(n).", dropped: [], directives: [],
                stopReason: nil)))
        }
        let events = [read(1), reply(1.5, 1), read(5), reply(5.5, 2), read(9), reply(9.5, 3)]
        let drawing = { (id: Int, at: TimeInterval) in
            InterviewerDrawing(id: id, at: at, drawing: .cues(CueTag(text: tag, cues: [Cue(verb: "clear", text: "clear a")])))
        }
        let entries = CueLog.entries(events: events, drawings: [drawing(1, 2), drawing(2, 6)], page: [2: .whole("not-open: closed")])
        #expect(entries.map(\.seq) == [1, 2, nil])
        #expect(entries.map(\.sentence) == ["Gone 1.", "Gone 2.", "Gone 3."])
        #expect(entries[1].page == CueLogEntry.Page(ok: false, code: "not-open", hint: "closed"))
        #expect(entries[0].page == nil, "no answer recorded for seq 1")
    }

    /// A run and a step carry the run line the page gave after their tag; another cue of the tag does not.
    @Test func aRunAndAStepCarryTheRunLine() {
        let tag = "[BOARD step; point a:0]"
        let events = [
            SessionEvent(t: 1, clock: 1, kind: .cuesRead(tag: tag, kept: ["step", "point a:0"], drops: [])),
            SessionEvent(t: 1.5, clock: 1.5, kind: .talkerReply(record: TalkerReplyRecord(
                trigger: "turn", tags: [], raw: "Next. \(tag) Here.", spoken: "Next. Here.", dropped: [], directives: [], stopReason: nil))),
        ]
        let drawing = InterviewerDrawing(id: 1, at: 2, drawing: .cues(CueTag(text: tag, cues: [Cue(verb: "step", text: "step"), Cue(verb: "point", text: "point a:0")])))
        let results = [BoardResult(cue: "step", ok: true, did: "step 1 of 3"), BoardResult(cue: "point a:0", ok: true)]
        let entries = CueLog.entries(events: events, drawings: [drawing], page: [1: .performed(results, run: "Run s on t: step 1 of 3.")])
        #expect(entries.map { $0.page?.run } == ["Run s on t: step 1 of 3.", nil])
        #expect(entries.first?.page?.did == "step 1 of 3")
    }

    /// Records what the page's answers tell a session.
    final class Recorder: BoardFeedback, @unchecked Sendable {
        let said = Mutex<[String]>([])
        func boardReport(_ report: BoardReport) async { said.withLock { $0.append("report \(report.through)") } }
        func drawingFailed(tag: String, reason: String) async { said.withLock { $0.append("refused \(tag): \(reason)") } }
        func boardCuesFailed(seq: Int, cues: [String], reason: String) async {
            said.withLock { $0.append("failed \(seq) \(cues.joined(separator: ",")): \(reason)") }
        }
    }

    @Test func thePagesAnswersReachTheSessionAsTheRoomHandsThemOn() async throws {
        func response(_ json: String) throws -> BoardResponse { try JSONDecoder().decode(BoardResponse.self, from: Data(json.utf8)) }
        let tag = CueTag(text: "[BOARD see a; point a:0]", cues: [Cue(verb: "see", text: "see a"), Cue(verb: "point", text: "point a:0")])

        let opened = Recorder()
        #expect(await BoardPageAnswer.opened(try response(#"{"v":1,"id":"c1","ok":true,"report":{"through":0,"figures":[],"text":"empty"}}"#), feedback: opened) == nil)
        #expect(opened.said.withLock { $0 } == ["report 0"])
        #expect(await BoardPageAnswer.opened(nil, feedback: Recorder())?.hasPrefix("not-open: ") == true)

        let performed = Recorder()
        let answer = try response(#"""
            {"v":1,"id":"c2","ok":true,"seq":3,"results":[{"cue":"see a","ok":true,"did":"showed a"},
             {"cue":"point a:0","ok":false,"code":"bad-target","hint":"no a:0"}],"report":{"through":3,"figures":[],"text":"a"}}
            """#)
        let applied = await BoardPageAnswer.applied(answer, seq: 3, tag: tag, feedback: performed)
        #expect(applied == .performed(refused: [BoardPageAnswer.Refusal(cue: "point a:0", reason: "bad-target: no a:0")]))
        #expect(performed.said.withLock { $0 } == ["refused point a:0: bad-target: no a:0", "report 3"])

        let whole = Recorder()
        let refused = try response(#"{"v":1,"id":"c3","ok":false,"error":{"code":"not-open","hint":"open the board first"}}"#)
        #expect(await BoardPageAnswer.applied(refused, seq: 4, tag: tag, feedback: whole) == .whole("not-open: open the board first"))
        #expect(whole.said.withLock { $0 } == ["failed 4 see a,point a:0: not-open: open the board first"])
    }
}
