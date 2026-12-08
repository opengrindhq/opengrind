import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

/// Chunks of `streamGenerateContent?alt=sse`: each event is a whole `GenerateContentResponse`.
enum GeminiSSE {
    static func chunk(_ json: String) -> String { "data: \(json)\r\n\r\n" }

    static func text(_ piece: String, thought: Bool = false) -> String {
        let part = thought ? #"{"text":\#(ClaudeSSE.quoted(piece)),"thought":true}"# : #"{"text":\#(ClaudeSSE.quoted(piece))}"#
        return chunk(#"{"candidates":[{"content":{"parts":[\#(part)],"role":"model"},"index":0}],"modelVersion":"gemini-3.8-flash"}"#)
    }

    static func finish(_ reason: String = "STOP", prompt: Int = 9_000, cached: Int = 8_000, output: Int = 20, thoughts: Int = 5) -> String {
        chunk(#"""
        {"candidates":[{"content":{"parts":[{"text":""}],"role":"model"},"finishReason":"\#(reason)","index":0}],\#
        "usageMetadata":{"promptTokenCount":\#(prompt),"cachedContentTokenCount":\#(cached),"candidatesTokenCount":\#(output),\#
        "thoughtsTokenCount":\#(thoughts),"totalTokenCount":\#(prompt + output + thoughts)},"modelVersion":"gemini-3.8-flash"}
        """#)
    }

    static func reply(_ pieces: [String], reason: String = "STOP") -> String {
        pieces.map { text($0) }.joined() + finish(reason)
    }

    static func errorBody(_ code: Int, _ status: String, _ message: String, details: String = "[]") -> String {
        #"{"error":{"code":\#(code),"message":\#(ClaudeSSE.quoted(message)),"status":"\#(status)","details":\#(details)}}"#
    }
}

@Suite struct GeminiClientTests {
    private func client(_ server: MockServer, retry: RetryPolicy = .none, maxOutput: Int? = nil) -> GeminiClient {
        GeminiClient(
            configuration: .init(apiKey: { "g-test" }, baseURL: server.baseURL, idleTimeout: 5, retryPolicy: retry,
                                 maxOutputTokens: maxOutput),
            transport: server.transport)
    }

    private static func talker(_ model: String = "gemini-3.5-flash-lite", messages: [ChatMessage]) -> ChatRequest {
        ChatRequest.talker(model: model, messages: messages)
    }

    @Test func sendsTheKeyTheModelPathAndAFoldedConversation() async throws {
        let server = MockServer(replies: [.sse(GeminiSSE.reply(["Yes."]))])
        let thinking: JSONValue = ["type": "thinking", "thinking": "", "signature": "abc"]
        var request = Self.talker(messages: [
            .user("Hi."),
            ChatMessage(role: .assistant, content: [.raw(thinking), .raw(["type": "text", "text": "Hello."])]),
            ChatMessage(role: .user, content: [.text("Sorted?")], cacheBreakpoint: true),
            .system("Clock: 40:00 left.", turnScoped: true),
        ])
        request.system.append(SystemBlock("Dossier: two sum.", cache: true))
        request.stopSequences = ["\n\n"]
        _ = try await collect(client(server).stream(request))

        let sent = try #require(server.requests.first)
        #expect(sent.method == "POST")
        #expect(sent.url.path() == "/v1beta/models/gemini-3.5-flash-lite:streamGenerateContent")
        #expect(sent.url.query() == "alt=sse")
        #expect(sent.header("x-goog-api-key") == "g-test")
        #expect(sent.header("authorization") == nil)
        #expect(sent.json == [
            "systemInstruction": ["parts": [["text": "You are Sam, a calm interviewer."], ["text": "Dossier: two sum."]]],
            "contents": [
                ["role": "user", "parts": [["text": "Hi."]]],
                ["role": "model", "parts": [["text": "Hello."]]],
                ["role": "user", "parts": [
                    ["text": "Sorted?"],
                    ["text": "<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>"],
                ]],
            ],
            // Thinking off on Flash-Lite is its lowest level, `minimal`; no temperature is ever sent.
            "generationConfig": ["maxOutputTokens": 250, "stopSequences": ["\n\n"], "thinkingConfig": ["thinkingLevel": "minimal"]],
        ])
    }

    @Test func thinkingFollowsEachModelsLevels() {
        func config(_ model: String, _ thinking: ThinkingMode, _ effort: Effort?) -> JSONValue? {
            GeminiWire.thinkingConfig(ChatRequest(model: model, system: [], messages: [.user("x")], maxTokens: 10,
                                                  thinking: thinking, effort: effort, purpose: .other))
        }
        // 3.8 Flash and 4 Argon reject `minimal`: thinking off is their lowest level, `low`.
        #expect(config("gemini-3.8-flash", .disabled, .low) == ["thinkingLevel": "low"])
        #expect(config("gemini-4-argon", .disabled, .high) == ["thinkingLevel": "low"])
        #expect(config("gemini-3.6-flash", .disabled, .low) == ["thinkingLevel": "minimal"])
        #expect(config("gemini-3.8-flash", .adaptive, .medium) == ["thinkingLevel": "medium"])
        #expect(config("gemini-4-argon", .adaptive, .max) == ["thinkingLevel": "high"], "above high is high")
        #expect(config("gemini-3.8-flash", .adaptive, nil) == nil, "no effort leaves the model's default")
        #expect(config("gemini-2.5-flash", .disabled, .low) == ["thinkingBudget": 0])
        #expect(config("gemini-2.5-pro", .disabled, .low) == nil, "2.5 Pro can't stop thinking")
        #expect(config("gemini-2.5-flash", .adaptive, .high) == nil, "budgets aren't mapped from efforts")
        #expect(config("gemini-3.9-flash", .disabled, .low) == ["thinkingLevel": "low"], "a typed Gemini 3 id")
        #expect(config("gemma-4-27b", .disabled, .low) == nil, "not a thinking model")
    }

    @Test(arguments: [false, true])
    func streamsTextSkipsThoughtsAndReadsUsage(crlf: Bool) async throws {
        let pieces = ["Okay. ", "Naïve — café ✓, ", "and 𝑛 log 𝑛", " works."]
        var body = GeminiSSE.text("let me think", thought: true) + pieces.map { GeminiSSE.text($0) }.joined() + GeminiSSE.finish()
        if !crlf { body = body.replacingOccurrences(of: "\r\n", with: "\n") }
        let server = MockServer(replies: [.sse(body, chunkSizes: awkwardSizes)])
        let out = try await collect(client(server).stream(Self.talker(messages: [.user("Sorted?")])))
        #expect(out.firstByteCameFirst)
        #expect(out.deltas == pieces)
        let completion = try #require(out.completion)
        #expect(completion.text == pieces.joined())
        #expect(completion.stopReason == .endTurn)
        // promptTokenCount includes the cached tokens; thoughts are billed as output.
        #expect(completion.usage == Usage(inputTokens: 1_000, outputTokens: 25, cacheReadTokens: 8_000))
        #expect(completion.model == "gemini-3.5-flash-lite")
        #expect(completion.rawContent == [["type": "text", "text": .string(pieces.joined())]])
    }

    @Test(arguments: [
        ("MAX_TOKENS", ChatCompletion.StopReason.maxTokens), ("SAFETY", .refusal), ("RECITATION", .refusal),
        ("PROHIBITED_CONTENT", .refusal), ("MALFORMED_RESPONSE", .other), ("STOP", .endTurn),
    ])
    func finishReasonsMapToStopReasons(reason: String, expected: ChatCompletion.StopReason) async throws {
        let server = MockServer(replies: [.sse(GeminiSSE.reply(["Partial"], reason: reason))])
        let completion = try #require(try await collect(client(server).stream(Self.talker(messages: [.user("x")]))).completion)
        #expect(completion.stopReason == expected)
    }

    @Test func aBlockedPromptIsARefusal() async throws {
        let body = GeminiSSE.chunk(#"{"promptFeedback":{"blockReason":"PROHIBITED_CONTENT"},"usageMetadata":{"promptTokenCount":12}}"#)
        let server = MockServer(replies: [.sse(body)])
        let completion = try #require(try await collect(client(server).stream(Self.talker(messages: [.user("x")]))).completion)
        #expect(completion.stopReason == .refusal)
        #expect(completion.text.isEmpty)
        #expect(completion.usage.inputTokens == 12)
    }

    @Test func structuredOutputSendsTheSchemaAndReturnsTheObject() async throws {
        let schema: JSONValue = ["type": "object", "properties": ["ok": ["type": "boolean"]], "required": ["ok"],
                                 "additionalProperties": false]
        let server = MockServer(replies: [.sse(GeminiSSE.reply(["```json\n", #"{"ok": true}"#, "\n```"]))])
        let request = ChatRequest(model: "gemini-3.8-flash", system: [SystemBlock("Judge.")], messages: [.user("Go")],
                                  maxTokens: 8000, thinking: .adaptive, effort: .medium, jsonSchema: schema, purpose: .thinker)
        let completion = try #require(try await collect(client(server).stream(request)).completion)
        #expect(completion.text == #"{"ok": true}"#)
        let generation = try #require(server.requests.first?.json["generationConfig"])
        #expect(generation["responseMimeType"] == "application/json")
        #expect(generation["responseJsonSchema"] == schema)
        #expect(generation["thinkingConfig"] == ["thinkingLevel": "medium"])
    }

    @Test func aRejectedSchemaMovesIntoThePromptOnce() async throws {
        let schema: JSONValue = ["type": "object", "properties": ["ok": ["type": "boolean"]]]
        let server = MockServer(replies: [
            .json(400, GeminiSSE.errorBody(400, "INVALID_ARGUMENT", "Invalid JSON payload: unknown name \"responseJsonSchema\"")),
            .sse(GeminiSSE.reply([#"{"ok": true}"#])),
        ])
        let gemini = client(server)
        let request = ChatRequest(model: "gemini-3.8-flash", system: [SystemBlock("Judge.")], messages: [.user("Go")],
                                  maxTokens: 100, jsonSchema: schema, purpose: .report)
        let completion = try #require(try await collect(gemini.stream(request)).completion)
        #expect(completion.text == #"{"ok": true}"#)
        #expect(gemini.usesPromptedJSON)
        let retried = server.requests[1].json
        #expect(retried["generationConfig"]?["responseJsonSchema"] == nil)
        #expect(retried["generationConfig"]?["responseMimeType"] == "application/json")
        let system = retried["systemInstruction"]?["parts"]?.arrayValue?.last?["text"]?.stringValue ?? ""
        #expect(system.contains(schema.compactText))
    }

    @Test func aRejectedThinkingSettingIsDropped() async throws {
        let server = MockServer(replies: [
            .json(400, GeminiSSE.errorBody(400, "INVALID_ARGUMENT", "Thinking level MINIMAL is not supported for this model.")),
            .sse(GeminiSSE.reply(["Hi."])),
        ])
        let gemini = client(server)
        _ = try await collect(gemini.stream(Self.talker("gemini-3.6-flash", messages: [.user("x")])))
        #expect(server.requests.count == 2)
        #expect(server.requests[1].json["generationConfig"]?["thinkingConfig"] == nil)
        #expect(!gemini.sendsThinkingConfig)
    }

    @Test func errorsKeepTheStatusAndMessage() async throws {
        let server = MockServer(replies: [.json(400, GeminiSSE.errorBody(400, "INVALID_ARGUMENT", "Request contains an invalid argument."))])
        let (_, error) = await collectUntilError(client(server).stream(Self.talker(messages: [.user("x")])))
        #expect(error as? ChatModelError == .http(status: 400, type: "INVALID_ARGUMENT", message: "Request contains an invalid argument."))
        // Some endpoints wrap the error in a list.
        let wrapped = MockServer(replies: [.json(403, "[" + GeminiSSE.errorBody(403, "PERMISSION_DENIED", "Denied.") + "]")])
        let (_, other) = await collectUntilError(client(wrapped).stream(Self.talker(messages: [.user("x")])))
        #expect(other as? ChatModelError == .http(status: 403, type: "PERMISSION_DENIED", message: "Denied."))
    }

    @Test func aLongRetryDelayIsNotWaitedFor() async throws {
        let details = #"[{"@type":"type.googleapis.com/google.rpc.RetryInfo","retryDelay":"42s"}]"#
        let server = MockServer(replies: [.json(429, GeminiSSE.errorBody(429, "RESOURCE_EXHAUSTED", "Quota exceeded.", details: details))])
        let (_, error) = await collectUntilError(client(server, retry: quickRetry).stream(Self.talker(messages: [.user("x")])))
        #expect((error as? ChatModelError) == .http(status: 429, type: "RESOURCE_EXHAUSTED", message: "Quota exceeded."))
        #expect(server.requests.count == 1, "RetryInfo asked for 42 s; the policy allows 0.5")
    }

    @Test func anOverloadIsRetriedBeforeText() async throws {
        let server = MockServer(replies: [
            .json(503, GeminiSSE.errorBody(503, "UNAVAILABLE", "The model is overloaded.")),
            .sse(GeminiSSE.reply(["Fine."])),
        ])
        let out = try await collect(client(server, retry: quickRetry).stream(Self.talker(messages: [.user("x")])))
        #expect(out.completion?.text == "Fine.")
        #expect(server.requests.count == 2)
    }

    @Test func aStreamWithoutAFinishReasonIsCutShort() async throws {
        let server = MockServer(replies: [.sse(GeminiSSE.text("Half"))])
        let (out, error) = await collectUntilError(client(server, retry: quickRetry).stream(Self.talker(messages: [.user("x")])))
        #expect(out.deltas == ["Half"])
        guard case .transport(let message)? = error as? ChatModelError else {
            Issue.record("expected a transport error, got \(String(describing: error))")
            return
        }
        #expect(message.contains("finish reason"))
        #expect(server.requests.count == 1, "the talker's text was out: no retry")
    }

    @Test func anErrorInsideTheStreamFailsTheCall() async throws {
        let body = GeminiSSE.text("Hel") + GeminiSSE.chunk(GeminiSSE.errorBody(500, "INTERNAL", "Internal error."))
        let server = MockServer(replies: [.sse(body)])
        let (out, error) = await collectUntilError(client(server).stream(Self.talker(messages: [.user("x")])))
        #expect(out.deltas == ["Hel"])
        #expect(error as? ChatModelError == .http(status: 500, type: "INTERNAL", message: "Internal error."))
    }

    @Test func theOutputLimitIsCappedToTheModels() async throws {
        let server = MockServer(replies: [.sse(GeminiSSE.reply(["x"]))])
        let request = ChatRequest(model: "gemini-4-argon", system: [], messages: [.user("x")], maxTokens: 100_000, purpose: .report)
        _ = try await collect(client(server, maxOutput: 65_536).stream(request))
        #expect(server.requests.first?.json["generationConfig"]?["maxOutputTokens"] == 65_536)
    }

    @Test func noKeyFailsBeforeSending() async {
        let server = MockServer(replies: [.sse(GeminiSSE.reply(["x"]))])
        let gemini = GeminiClient(configuration: .init(apiKey: { "" }, baseURL: server.baseURL), transport: server.transport)
        let (_, error) = await collectUntilError(gemini.stream(Self.talker(messages: [.user("x")])))
        #expect(error as? ChatModelError == .missingAPIKey)
        #expect(server.requests.isEmpty)
    }

    @Test func warmUpListsOneModelWithTheKey() async throws {
        let server = MockServer(replies: [.json(200, #"{"models":[]}"#)])
        #expect(await client(server).warmUp() != nil)
        let sent = try #require(server.requests.first)
        #expect(sent.method == "GET")
        #expect(sent.url.path() == "/v1beta/models")
        #expect(sent.url.query() == "pageSize=1")
        #expect(sent.header("x-goog-api-key") == "g-test")
    }

    @Test func cancellingStopsTheRequest() async throws {
        let server = MockServer(replies: [MockReply(chunks: [Data(GeminiSSE.text("Hi").utf8)], holdOpen: true)])
        for try await event in client(server).stream(Self.talker(messages: [.user("x")])) {
            if case .textDelta = event { break }
        }
        #expect(await server.waitUntil { $0.cancellations == 1 })
    }
}
