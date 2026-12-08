import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

@Suite struct ScriptedChatModelTests {
    private func request(_ purpose: ChatRequest.Purpose, _ text: String = "hi") -> ChatRequest {
        ChatRequest(model: "fake", system: [], messages: [.user(text)], maxTokens: 10, purpose: purpose)
    }

    @Test func playsRepliesInOrderAndRecordsRequests() async throws {
        let model = ScriptedChatModel("Okay.", "What's the time complexity?")
        let first = try await collect(model.stream(request(.talker, "one")))
        let second = try await collect(model.stream(request(.talker, "two")))
        #expect(first.completion?.text == "Okay.")
        #expect(second.deltas == ["What's ", "the ", "time ", "complexity?"])
        #expect(second.completion?.rawContent == [["type": "text", "text": "What's the time complexity?"]])
        #expect(model.requests.map(\.messages.last?.text) == ["one", "two"])
        #expect(first.firstByteCameFirst)
    }

    @Test func queuesPerPurposeInterleave() async throws {
        let model = ScriptedChatModel(script: .byPurpose([
            .talker: [.init("T1"), .init("T2")],
            .thinker: [.init(#"{"notes":1}"#)],
        ]))
        #expect(try await model.complete(request(.talker)).text == "T1")
        #expect(try await model.complete(request(.thinker)).text == #"{"notes":1}"#)
        #expect(try await model.complete(request(.talker)).text == "T2")
        await #expect(throws: ScriptedChatModel.ScriptError.exhausted(purpose: .thinker)) {
            try await model.complete(request(.thinker))
        }
    }

    @Test func repeatLastKeepsAnswering() async throws {
        let model = ScriptedChatModel(script: .sequence([.init("a"), .init("b")]), exhaustion: .repeatLast)
        var texts: [String] = []
        for _ in 0..<4 { texts.append(try await model.complete(request(.other)).text) }
        #expect(texts == ["a", "b", "b", "b"])
    }

    @Test func handlerSeesRequestAndIndex() async throws {
        let model = ScriptedChatModel(script: .handler { request, index in
            .init("\(index): \(request.messages.last?.text ?? "")", stopReason: .maxTokens, usage: Usage(outputTokens: 3))
        })
        _ = try await model.complete(request(.talker, "x"))
        let c = try await model.complete(request(.talker, "y"))
        #expect(c.text == "1: y")
        #expect(c.stopReason == .maxTokens)
        #expect(c.usage.outputTokens == 3)
    }

    @Test func pacingDelaysFirstTokenAndSpacesTheRest() async throws {
        let pacing = ScriptedChatModel.Pacing(firstTokenDelay: .milliseconds(60), perTokenDelay: .milliseconds(20))
        let model = ScriptedChatModel("one two three four", pacing: pacing)
        let out = try await collect(model.stream(request(.talker)))
        let completion = try #require(out.completion)
        #expect(try #require(out.firstByteLatency) >= 0.06)
        #expect(try #require(completion.timeToFirstToken) >= 0.06)
        #expect(completion.totalTime >= 0.06 + 3 * 0.02)
        #expect(out.deltas.joined() == "one two three four")
    }

    @Test func scriptedFailureIsThrown() async {
        let model = ScriptedChatModel(script: .sequence([.failure(ChatModelError.http(status: 529, type: "overloaded_error", message: "x"))]))
        await #expect(throws: ChatModelError.http(status: 529, type: "overloaded_error", message: "x")) {
            try await model.complete(request(.talker))
        }
    }

    @Test func cancellationStopsPlayback() async throws {
        let model = ScriptedChatModel("a b c d e f g", pacing: .init(firstTokenDelay: .zero, perTokenDelay: .seconds(600)))
        let started = ContinuousClock.now
        var deltas = 0
        for try await event in model.stream(request(.talker)) {
            if case .textDelta = event { deltas += 1; break }
        }
        #expect(deltas == 1)
        #expect(ContinuousClock.now - started < .seconds(60), "not the 600 s to the next word")
    }

    @Test func tokensJoinBackExactly() {
        for text in ["", "  leading", "trailing  ", "a\n\nb  c", "one"] {
            #expect(ScriptedChatModel.tokens(text).joined() == text)
        }
    }
}
