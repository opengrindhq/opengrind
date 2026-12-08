import Foundation
import Testing
@testable import OpenGrindCore

/// What a person reads when a model fails, and what the candidate hears when a reply has nothing
/// to say.
@Suite(.serialized) struct EngineErrorTests {
    /// The thinker's notice used to read "returned something unreadable: The model refused to write
    /// the Notebook" for a refusal, a cut-off reply and an unreadable one alike.
    @Test func anUnreadableNotebookSaysWhy() async throws {
        let cases: [(ScriptedChatModel.Reply, String)] = [
            (ScriptedChatModel.Reply(deltas: [], stopReason: .refusal), "declined to answer (a refusal)"),
            (.text("{\"summary\": \"They are", stopReason: .maxTokens), "was cut off"),
            (.text("I think they're doing fine."), "had no JSON object in it"),
        ]
        for (reply, says) in cases {
            let h = try Harness(mode: .text, thinkerEnabled: true)
            try await h.startThroughIntro()
            h.thinker.enqueue(reply)
            try await h.typed("Can the list be empty?", replies: "No, there's at least one value.")
            try await h.advance(by: 1.25)
            try await eventually("a notice") { await h.snapshot().notices.contains { $0.kind == .modelError } }
            let notice = try #require(await h.snapshot().notices.last)
            #expect(notice.message.hasPrefix("The thinker model"), "\(notice.message)")
            #expect(notice.message.contains(says), "\(notice.message)")
            await h.engine.end()
        }
    }

    /// A rejected key pauses the interview with the failure sorted, rather than a stock line
    /// that covers for a model that will fail again.
    @Test func aFailedTalkerPausesTheInterviewWithTheFailure() async throws {
        let h = try Harness(mode: .text)
        try await h.startThroughIntro()
        h.talker.enqueue(.failure(.http(status: 401, type: "authentication_error", message: "invalid x-api-key")))
        await h.engine.candidateTyped("Can k be zero?")
        try await eventually { await h.snapshot().talkerFailure != nil }
        let snap = await h.snapshot()
        #expect(snap.isPaused)
        #expect(snap.interviewer == .idle)
        #expect(snap.talkerFailure?.kind == .keyRejected)
        #expect(snap.talkerFailure?.purpose == .talker)
        #expect(snap.talkerFailure?.detail == "HTTP 401 authentication_error: invalid x-api-key")
        #expect(snap.transcript.last?.text == "Can k be zero?", "nothing is said in the model's place")
    }

    /// A reply that reached the output limit inside a code fence has nothing to say. It used to be
    /// treated as [WAIT], leaving a candidate who asked something in silence.
    @Test func aReplyCutOffBeforeAnythingSayableGetsAStockLine() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        let fence = "```python\ndef has_pair_with_gap(nums, k):\n    seen = set()\n"
        h.talker.enqueue(.text(fence, stopReason: .maxTokens))
        try await h.typed("How would you start?")
        #expect(await interviewerLines(h).last == OutputFilter.fallbackLine(for: .clarify))
        #expect(guardNotes(h).contains { $0.contains("reached the token limit (250) with nothing to say") })
        #expect(h.replyRecords.last?.stopReason == .maxTokens)
    }

    @Test func anIntroCutOffBeforeAnythingSayableStillPresentsTheProblem() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        h.talker.enqueue(.text("[NOTE: greet them warmly and then present the problem on their screen", stopReason: .maxTokens))
        await h.engine.start()
        try await eventually { await h.phase() == .clarify }
        #expect(await interviewerLines(h).first == EngineSettings().lines.introFallback)
        #expect(await h.snapshot().problemRevealed)
    }
}
