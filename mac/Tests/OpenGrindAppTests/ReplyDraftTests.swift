import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Typing in the reply box tells the session a reply is being written: only a non-empty draft, at most every 5 s, and only while live.
@MainActor @Suite("Reply draft", .serialized)
struct ReplyDraftTests {
    @Test(.timeLimit(.minutes(10)))
    func editsToAnUnsentReplyAreToldAtMostEveryFiveSeconds() async throws {
        let temp = TemporaryDirectory()
        let (room, _, _) = try await ReportChoiceTests.room(.ask, store: SessionStore(root: temp.url))
        defer { room.close() }
        try await eventually { room.snapshot.problemRevealed }
        var clock = Date(timeIntervalSince1970: 1_000)
        room.now = { clock }

        room.draft = "   "
        #expect(room.draftEditsTold == 0, "a blank box isn't a reply")

        room.draft = "I think"
        #expect(room.draftEditsTold == 1)
        clock += 4
        room.draft = "I think a heap"
        #expect(room.draftEditsTold == 1, "within 5 s of the last")
        clock += 1
        room.draft = "I think a heap,"
        #expect(room.draftEditsTold == 2)

        room.end()
        try await eventually { room.result != nil }
        clock += 10
        room.draft = "I think a heap, then"
        #expect(room.draftEditsTold == 2, "nothing after the end")
    }
}
