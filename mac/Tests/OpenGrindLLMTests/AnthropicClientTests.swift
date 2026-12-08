import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

/// The client against a mock server that speaks the documented SSE format.
@Suite struct AnthropicClientTests {
    @Test func sendsHeadersAndBody() async throws {
        let server = MockServer(replies: [.sse(ClaudeSSE.reply(["Yes."]))])
        let request = ChatRequest.talker(messages: [.user("Sorted?"), .system("state", turnScoped: true)])
        _ = try await collect(anthropicClient(server).stream(request))

        let sent = try #require(server.requests.first)
        #expect(sent.method == "POST")
        #expect(sent.url.path() == "/v1/messages")
        #expect(sent.header("x-api-key") == "sk-test")
        #expect(sent.header("anthropic-version") == "2026-10-21")
        #expect(sent.header("anthropic-beta") == "mid-conversation-system-clear-at-2026-08-21")
        #expect(sent.header("content-type") == "application/json")
        #expect(sent.json == (try AnthropicWire.render(request, mode: .native, shape: .streaming)).body)
    }

    @Test func noBetaHeaderWithoutTurnScopedMessages() async throws {
        let server = MockServer(replies: [.sse(ClaudeSSE.reply(["Yes."]))])
        _ = try await collect(anthropicClient(server).stream(.talker()))
        #expect(server.requests.first?.header("anthropic-beta") == nil)
    }

    @Test(arguments: [false, true])
    func streamsDeltasSplitAtAwkwardBoundaries(crlf: Bool) async throws {
        let pieces = ["Okay. ", "Naïve — café ✓, ", "and 𝑛 log 𝑛", " works."]
        var body = ClaudeSSE.messageStart(input: 40, cacheRead: 2048, cacheWrite: 0)
            + ClaudeSSE.ping + ": keep-alive comment\n\n" + ClaudeSSE.textBlock(index: 0, pieces)
            + ClaudeSSE.messageEnd(output: 17)
        if crlf { body = body.replacingOccurrences(of: "\n", with: "\r\n") }
        let server = MockServer(replies: [.sse(body, chunkSizes: awkwardSizes)])

        let out = try await collect(anthropicClient(server).stream(.talker()))
        #expect(out.firstByteCameFirst)
        #expect(out.deltas == pieces)
        let completion = try #require(out.completion)
        #expect(completion.text == pieces.joined())
        #expect(completion.stopReason == .endTurn)
        #expect(completion.usage == Usage(inputTokens: 40, outputTokens: 17, cacheReadTokens: 2048, cacheWriteTokens: 0))
        #expect(completion.model == "claude-haiku-5-5")
        #expect(completion.rawContent == [["type": "text", "text": .string(pieces.joined())]])
        #expect(completion.timeToFirstToken != nil)
        #expect(completion.totalTime >= completion.timeToFirstToken!)
    }

    @Test func deltasArriveWhileTheResponseIsStillStreaming() async throws {
        let parts = [
            ClaudeSSE.messageStart(),
            ClaudeSSE.event("content_block_start", #"{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}"#),
            ClaudeSSE.event("content_block_delta", #"{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"One. "}}"#),
            ClaudeSSE.event("content_block_delta", #"{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Two."}}"#),
            ClaudeSSE.event("content_block_stop", #"{"type":"content_block_stop","index":0}"#),
            ClaudeSSE.messageEnd(),
        ]
        let server = MockServer(replies: [MockReply(chunks: parts.map { Data($0.utf8) }, chunkDelay: .milliseconds(40))])
        var firstDeltaAt: ContinuousClock.Instant?
        var completedAt: ContinuousClock.Instant?
        for try await event in anthropicClient(server).stream(.talker()) {
            if case .textDelta = event, firstDeltaAt == nil { firstDeltaAt = .now }
            if case .completed = event { completedAt = .now }
        }
        let gap = try #require(completedAt) - (try #require(firstDeltaAt))
        #expect(gap >= .milliseconds(80))
    }

    @Test func multiLineDataAndEventsWithoutNamesParse() async throws {
        // `data:` split over two lines joins with "\n", which is JSON whitespace.
        let start = #"data: {"type":"message_start","message":{"model":"claude-haiku-5-5","usage":{"input_tokens":3}}}"#
        let block = "data: {\"type\":\"content_block_start\",\"index\":0,\ndata: \"content_block\":{\"type\":\"text\",\"text\":\"\"}}"
        let delta = #"data: {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Hi"}}"#
        let body = [start, block, delta, ClaudeSSE.messageEnd()].joined(separator: "\n\n")
        let server = MockServer(replies: [.sse(body, chunkSizes: [5])])
        let out = try await collect(anthropicClient(server).stream(.talker()))
        #expect(out.completion?.text == "Hi")
        #expect(out.completion?.usage.inputTokens == 3)
    }

    @Test func thinkingBlocksAreReassembledForVerbatimReplay() async throws {
        let body = ClaudeSSE.messageStart(model: "claude-sonnet-5-5")
            + ClaudeSSE.thinkingBlock(index: 0, thinking: [], signature: ["EqQBCgIYAhIM", "1gbcDa9GJwZA=="])
            + ClaudeSSE.redactedBlock(index: 1, data: "EmwKAhgBEgy3va3pzix")
            + ClaudeSSE.thinkingBlock(index: 2, thinking: ["The candidate ", "is on two pointers."], signature: ["Sig2"])
            + ClaudeSSE.textBlock(index: 3, [#"{"understanding":"#, #""understood"}"#])
            + ClaudeSSE.messageEnd()
        let server = MockServer(replies: [.sse(body, chunkSizes: awkwardSizes), .sse(ClaudeSSE.reply(["ok"]))])
        let client = anthropicClient(server)

        let request = ChatRequest(model: "claude-sonnet-5-5", system: [SystemBlock("dossier", cache: true)],
                                  messages: [.user("turn 1")], maxTokens: 4000, thinking: .adaptive, purpose: .thinker)
        let completion = try #require(try await collect(client.stream(request)).completion)

        let expected: [JSONValue] = [
            ["type": "thinking", "thinking": "", "signature": "EqQBCgIYAhIM1gbcDa9GJwZA=="],
            ["type": "redacted_thinking", "data": "EmwKAhgBEgy3va3pzix"],
            ["type": "thinking", "thinking": "The candidate is on two pointers.", "signature": "Sig2"],
            ["type": "text", "text": #"{"understanding":"understood"}"#],
        ]
        #expect(completion.rawContent == expected)
        #expect(completion.text == #"{"understanding":"understood"}"#)

        // Replaying the turn sends the blocks back exactly as received.
        var next = request
        next.messages += [ChatMessage(role: .assistant, content: completion.rawContent.map { .raw($0) }), .user("turn 2")]
        _ = try await collect(client.stream(next))
        let replayed = try #require(server.requests.last?.json["messages"]?.arrayValue?[1]["content"])
        #expect(replayed == .array(expected))
    }

    @Test func refusalIsReported() async throws {
        let body = ClaudeSSE.messageStart() + ClaudeSSE.event("message_delta",
            #"{"type":"message_delta","delta":{"stop_reason":"refusal","stop_details":{"category":"cyber"}},"usage":{"output_tokens":0}}"#)
            + ClaudeSSE.event("message_stop", #"{"type":"message_stop"}"#)
        let server = MockServer(replies: [.sse(body)])
        let completion = try #require(try await collect(anthropicClient(server).stream(.talker())).completion)
        #expect(completion.stopReason == .refusal)
        #expect(completion.text.isEmpty)
        #expect(completion.rawContent.isEmpty)
    }

    @Test(arguments: [("max_tokens", ChatCompletion.StopReason.maxTokens), ("stop_sequence", .stopSequence),
                      ("pause_turn", .other)])
    func stopReasonsMap(raw: String, expected: ChatCompletion.StopReason) async throws {
        let server = MockServer(replies: [.sse(ClaudeSSE.reply(["x"], stopReason: raw))])
        let completion = try #require(try await collect(anthropicClient(server).stream(.talker())).completion)
        #expect(completion.stopReason == expected)
    }

    @Test func httpErrorsMapToTypeAndMessage() async throws {
        let server = MockServer(replies: [.json(401, ClaudeSSE.errorBody("authentication_error", "invalid x-api-key"))])
        let (_, error) = await collectUntilError(anthropicClient(server).stream(.talker()))
        #expect(error as? ChatModelError == .http(status: 401, type: "authentication_error", message: "invalid x-api-key"))
    }

    @Test func nonJSONErrorBodyKeepsTheText() async throws {
        let server = MockServer(replies: [MockReply(status: 502, headers: ["content-type": "text/html"],
                                                    chunks: [Data("<html>Bad gateway</html>".utf8)])])
        let (_, error) = await collectUntilError(anthropicClient(server).stream(.talker()))
        #expect(error as? ChatModelError == .http(status: 502, type: nil, message: "<html>Bad gateway</html>"))
    }

    @Test func missingKeyFailsWithoutARequest() async throws {
        let server = MockServer(replies: [.sse(ClaudeSSE.reply(["x"]))])
        let client = AnthropicClient(configuration: .init(apiKey: { "" }, baseURL: server.baseURL), transport: server.transport)
        let (_, error) = await collectUntilError(client.stream(.talker()))
        #expect(error as? ChatModelError == .missingAPIKey)
        #expect(server.requests.isEmpty)
    }

    // MARK: - Retries

    @Test func retriesOverloadedThenSucceeds() async throws {
        let server = MockServer(replies: [
            .json(529, ClaudeSSE.errorBody("overloaded_error", "Overloaded")),
            .json(429, ClaudeSSE.errorBody("rate_limit_error", "slow down"), headers: ["retry-after": "0"]),
            .sse(ClaudeSSE.reply(["Back."])),
        ])
        let out = try await collect(anthropicClient(server, retry: quickRetry).stream(.talker()))
        #expect(out.completion?.text == "Back.")
        #expect(server.requests.count == 3)
    }

    @Test func givesUpWhenRetryAfterExceedsTheBudget() async throws {
        let server = MockServer(replies: [
            .json(429, ClaudeSSE.errorBody("rate_limit_error", "slow down"), headers: ["retry-after": "30"]),
            .sse(ClaudeSSE.reply(["never"])),
        ])
        let (_, error) = await collectUntilError(anthropicClient(server, retry: quickRetry).stream(.talker()))
        #expect(error as? ChatModelError == .http(status: 429, type: "rate_limit_error", message: "slow down"))
        #expect(server.requests.count == 1)
    }

    @Test func stopsAfterMaxRetries() async throws {
        let server = MockServer(replies: [.json(529, ClaudeSSE.errorBody("overloaded_error", "Overloaded"))])
        let (_, error) = await collectUntilError(anthropicClient(server, retry: quickRetry).stream(.talker()))
        #expect(error as? ChatModelError == .http(status: 529, type: "overloaded_error", message: "Overloaded"))
        #expect(server.requests.count == 3)
    }

    @Test func doesNotRetryClientErrors() async throws {
        let server = MockServer(replies: [.json(400, ClaudeSSE.errorBody("invalid_request_error", "max_tokens: too large"))])
        let (_, error) = await collectUntilError(anthropicClient(server, retry: quickRetry).stream(.talker()))
        #expect((error as? ChatModelError) == .http(status: 400, type: "invalid_request_error", message: "max_tokens: too large"))
        #expect(server.requests.count == 1)
    }

    @Test func retriesAMidStreamErrorBeforeAnyText() async throws {
        let failing = ClaudeSSE.messageStart() + ClaudeSSE.ping + ClaudeSSE.error("overloaded_error", "Overloaded")
        let server = MockServer(replies: [.sse(failing), .sse(ClaudeSSE.reply(["Fine."]))])
        let out = try await collect(anthropicClient(server, retry: quickRetry).stream(.talker()))
        #expect(out.deltas == ["Fine."])
        #expect(out.events.filter { if case .firstByte = $0 { true } else { false } }.count == 1)
        #expect(server.requests.count == 2)
    }

    @Test func midStreamErrorAfterTextIsNotRetried() async throws {
        let failing = ClaudeSSE.messageStart()
            + ClaudeSSE.event("content_block_start", #"{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}"#)
            + ClaudeSSE.event("content_block_delta",
                              #"{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Let me "}}"#)
            + ClaudeSSE.error("overloaded_error", "Overloaded")
        let server = MockServer(replies: [.sse(failing), .sse(ClaudeSSE.reply(["again"]))])
        let (out, error) = await collectUntilError(anthropicClient(server, retry: quickRetry).stream(.talker()))
        #expect(out.deltas == ["Let me "])
        #expect(error as? ChatModelError == .http(status: 529, type: "overloaded_error", message: "Overloaded"))
        #expect(server.requests.count == 1)
    }

    /// The thinker and the report only read the finished answer, so an overload after their JSON
    /// has started streaming is retried; it used to fail the whole call.
    @Test func midStreamErrorAfterTextIsRetriedWhenNobodyReadsTheDeltas() async throws {
        let failing = ClaudeSSE.messageStart()
            + ClaudeSSE.event("content_block_start", #"{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}"#)
            + ClaudeSSE.event("content_block_delta",
                              #"{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"{\"overall\":"}}"#)
            + ClaudeSSE.error("overloaded_error", "Overloaded")
        let server = MockServer(replies: [.sse(failing), .sse(ClaudeSSE.reply(["{}"]))])
        var policy = quickRetry
        policy.retriesAfterOutput = true
        let completion = try await anthropicClient(server, retry: policy).complete(.talker())
        #expect(completion.text == "{}", "only the attempt that finished")
        #expect(server.requests.count == 2)
        #expect(RetryPolicy.background.retriesAfterOutput && !RetryPolicy.standard.retriesAfterOutput
            && !RetryPolicy.lowLatency.retriesAfterOutput)
    }

    @Test func retriesADroppedConnection() async throws {
        var dropped = MockReply.sse(ClaudeSSE.messageStart())
        dropped.failure = .networkConnectionLost
        let server = MockServer(replies: [dropped, .sse(ClaudeSSE.reply(["ok"]))])
        let out = try await collect(anthropicClient(server, retry: quickRetry).stream(.talker()))
        #expect(out.completion?.text == "ok")
        #expect(server.requests.count == 2)
    }

    @Test func truncatedStreamIsAnError() async throws {
        let server = MockServer(replies: [.sse(ClaudeSSE.messageStart() + ClaudeSSE.textBlock(index: 0, ["half"]))])
        let (_, error) = await collectUntilError(anthropicClient(server).stream(.talker()))
        guard case .transport = error as? ChatModelError else {
            Issue.record("expected a transport error, got \(String(describing: error))")
            return
        }
    }

    // MARK: - System message fallback

    @Test func unsupportedSystemRoleFallsBackToFoldingAndRemembers() async throws {
        let server = MockServer(replies: [
            .json(400, ClaudeSSE.errorBody("invalid_request_error", "role 'system' is not supported on this model")),
            .sse(ClaudeSSE.reply(["Sure."])),
        ])
        let client = anthropicClient(server)
        let request = ChatRequest.talker(messages: [.user("Sorted?"), .system("Clock: 40:00 left.", turnScoped: true)])

        let out = try await collect(client.stream(request))
        #expect(out.completion?.text == "Sure.")
        #expect(server.requests.count == 2)
        #expect(client.systemMessageMode == .foldAll)

        let retried = try #require(server.requests.last)
        #expect(retried.header("anthropic-beta") == nil)
        #expect(retried.json["messages"] == [["role": "user", "content": [
            ["type": "text", "text": "Sorted?"],
            ["type": "text", "text": "<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>"],
        ]]])

        // The next request goes straight to the fallback shape.
        _ = try await collect(client.stream(request))
        #expect(server.requests.count == 3)
        #expect(server.requests[2].json == retried.json)
    }

    @Test func betaNotEnabledFoldsOnlyTurnScopedMessages() async throws {
        let server = MockServer(replies: [
            .json(400, ClaudeSSE.errorBody("invalid_request_error",
                                           "Unexpected value(s) `mid-conversation-system-clear-at-2026-08-21` for the `anthropic-beta` header.")),
            .sse(ClaudeSSE.reply(["Sure."])),
        ])
        let client = anthropicClient(server)
        let request = ChatRequest.talker(messages: [
            .user("dupes?"), .system("Clarified: duplicates allowed."), .assistant("They can repeat."),
            .user("ok"), .system("state", turnScoped: true),
        ])
        _ = try await collect(client.stream(request))
        #expect(client.systemMessageMode == .foldTurnScoped)
        let retried = try #require(server.requests.last)
        #expect(retried.header("anthropic-beta") == nil)
        let messages = try #require(retried.json["messages"]?.arrayValue)
        #expect(messages[1] == ["role": "system", "content": "Clarified: duplicates allowed."])
        #expect(messages.last?["content"]?.arrayValue?.last?["text"] == "<interviewer_state>\nstate\n</interviewer_state>")
    }

    @Test func unrelatedBadRequestDoesNotTriggerTheFallback() async throws {
        let server = MockServer(replies: [.json(400, ClaudeSSE.errorBody("invalid_request_error", "max_tokens: 0 < 1"))])
        let client = anthropicClient(server)
        let (_, error) = await collectUntilError(client.stream(.talker(messages: [.user("q"), .system("s", turnScoped: true)])))
        #expect(error != nil)
        #expect(client.systemMessageMode == .native)
        #expect(server.requests.count == 1)
    }

    // MARK: - Cancellation

    @Test func breakingOutOfTheStreamCancelsTheHTTPTask() async throws {
        let head = ClaudeSSE.messageStart()
            + ClaudeSSE.event("content_block_start", #"{"type":"content_block_start","index":0,"content_block":{"type":"text","text":""}}"#)
            + ClaudeSSE.event("content_block_delta",
                              #"{"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Hmm"}}"#)
        var reply = MockReply.sse(head)
        reply.holdOpen = true
        let server = MockServer(replies: [reply])

        for try await event in anthropicClient(server).stream(.talker()) {
            if case .textDelta = event { break }
        }
        #expect(await server.waitUntil { $0.cancellations == 1 })
    }

    @Test func cancellingTheConsumingTaskCancelsTheHTTPTask() async throws {
        var reply = MockReply.sse(ClaudeSSE.messageStart())
        reply.holdOpen = true
        let server = MockServer(replies: [reply])
        let client = anthropicClient(server)
        let consumer = Task { try await collect(client.stream(.talker())) }
        #expect(await server.waitUntil { $0.requests.count == 1 })
        let started = ContinuousClock.now
        consumer.cancel()
        #expect(await server.waitUntil { $0.cancellations == 1 })
        #expect(ContinuousClock.now - started < .seconds(60), "the request held open is let go at the cancel")
        _ = await consumer.result
    }

    // MARK: - Priming and warm-up

    @Test func primeCacheSendsMaxTokensZeroWithoutStreaming() async throws {
        let response = #"{"id":"msg_1","type":"message","role":"assistant","content":[],"stop_reason":"max_tokens","#
            + #""usage":{"input_tokens":4,"cache_creation_input_tokens":3100,"cache_read_input_tokens":0,"output_tokens":0}}"#
        let server = MockServer(replies: [.json(200, response)])
        var request = ChatRequest.talker(messages: [.user("warmup")])
        request.jsonSchema = ["type": "object"]
        let usage = try await anthropicClient(server).primeCache(request)

        #expect(usage == Usage(inputTokens: 4, outputTokens: 0, cacheReadTokens: 0, cacheWriteTokens: 3100))
        let sent = try #require(server.requests.first?.json)
        #expect(sent["max_tokens"] == 0)
        #expect(sent["stream"] == nil)
        #expect(sent["output_config"] == ["effort": "low"])
        #expect(sent["thinking"] == ["type": "disabled"])
        #expect(sent["system"]?.arrayValue?.first?["cache_control"] == ["type": "ephemeral"])
    }

    @Test func primeCacheFallsBackToOneTokenIfZeroIsRefused() async throws {
        let ok = #"{"content":[{"type":"text","text":"."}],"usage":{"input_tokens":4,"cache_creation_input_tokens":3100,"output_tokens":1}}"#
        let server = MockServer(replies: [
            .json(400, ClaudeSSE.errorBody("invalid_request_error", "max_tokens: must be greater than or equal to 1")),
            .json(200, ok),
        ])
        let usage = try await anthropicClient(server).primeCache(.talker())
        #expect(usage.cacheWriteTokens == 3100)
        #expect(server.requests.map { $0.json["max_tokens"] } == [0, 1])
    }

    @Test func warmUpListsOneModel() async throws {
        let server = MockServer(replies: [.json(200, #"{"data":[],"has_more":true}"#)])
        let elapsed = await anthropicClient(server).warmUp()
        #expect(elapsed != nil)
        let sent = try #require(server.requests.first)
        #expect(sent.method == "GET")
        #expect(sent.url.path() == "/v1/models")
        #expect(sent.url.query() == "limit=1")
        #expect(sent.header("anthropic-version") == "2026-10-21")
        #expect(sent.header("x-api-key") == "sk-test")
    }
}
