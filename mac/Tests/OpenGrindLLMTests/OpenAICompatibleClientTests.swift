import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

@Suite struct OpenAICompatibleClientTests {
    private func client(_ server: MockServer, model: String? = "qwen3-4b", startsInsideThink: Bool = false,
                        extraBody: [String: JSONValue] = [:], sampling: OpenAICompatibleClient.Sampling = .serverDefault,
                        schemaInPrompt: Bool = true) -> OpenAICompatibleClient {
        OpenAICompatibleClient(
            configuration: .init(baseURL: server.baseURL.appending(path: "v1"), model: model, idleTimeout: 5,
                                 outputStartsInsideThink: startsInsideThink, extraBody: extraBody, sampling: sampling,
                                 schemaInPrompt: schemaInPrompt),
            transport: server.transport)
    }

    /// The system message the server received on request `index`.
    private static func systemText(_ server: MockServer, _ index: Int = 0) -> String? {
        server.requests[index].json["messages"]?.arrayValue?.first?["content"]?.stringValue
    }

    private static func chunk(_ content: String?, finish: String? = nil) -> String {
        let delta = content.map { #"{"content":\#(JSONValue.string($0).compactText)}"# } ?? "{}"
        let reason = finish.map { "\"\($0)\"" } ?? "null"
        return #"data: {"id":"c1","object":"chat.completion.chunk","choices":[{"index":0,"delta":\#(delta),"finish_reason":\#(reason)}]}"#
            + "\n\n"
    }

    private static func stream(_ pieces: [String], finish: String = "stop", usage: String? = nil) -> String {
        var s = pieces.map { chunk($0) }.joined() + chunk(nil, finish: finish)
        if let usage { s += #"data: {"id":"c1","choices":[],"usage":\#(usage)}"# + "\n\n" }
        return s + "data: [DONE]\n\n"
    }

    @Test func requestFoldsStateAndDropsClaudeOnlyParts() async throws {
        let server = MockServer(replies: [.sse(Self.stream(["Sure."]))])
        let thinking: JSONValue = ["type": "thinking", "thinking": "", "signature": "abc"]
        let request = ChatRequest(
            model: "claude-haiku-5-5",
            system: [SystemBlock("You are Sam.", cache: true), SystemBlock("Dossier: two sum.", cache: true)],
            messages: [
                .user("Hi."),
                ChatMessage(role: .assistant, content: [.raw(thinking), .raw(["type": "text", "text": "Hello."])]),
                ChatMessage(role: .user, content: [.text("Sorted?")], cacheBreakpoint: true),
                .system("Clock: 40:00 left.", turnScoped: true),
            ],
            maxTokens: 250, thinking: .disabled, effort: .low, stopSequences: ["\n\n"], purpose: .talker)
        _ = try await collect(client(server, extraBody: ["chat_template_kwargs": ["enable_thinking": false], "model": "ignored"])
            .stream(request))

        let sent = try #require(server.requests.first)
        #expect(sent.url.path() == "/v1/chat/completions")
        #expect(sent.header("authorization") == nil)
        #expect(sent.json == [
            "model": "qwen3-4b",
            "stream": true,
            "max_tokens": 250,
            "stop": ["\n\n"],
            "stream_options": ["include_usage": true],
            "chat_template_kwargs": ["enable_thinking": false],
            "messages": [
                ["role": "system", "content": "You are Sam.\n\nDossier: two sum."],
                ["role": "user", "content": "Hi."],
                ["role": "assistant", "content": "Hello."],
                ["role": "user", "content": "Sorted?\n\n<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>"],
            ],
        ])
    }

    @Test func streamsDeltasStripsThinkingAndReportsUsage() async throws {
        let body = Self.stream(["<think>", "they asked about sorting", "</think>\n\n", "Yes, ", "it's sorted."],
                               usage: #"{"prompt_tokens":900,"completion_tokens":20,"prompt_tokens_details":{"cached_tokens":850}}"#)
        let server = MockServer(replies: [.sse(body, chunkSizes: awkwardSizes)])
        let out = try await collect(client(server).stream(.talker()))
        #expect(out.firstByteCameFirst)
        #expect(out.deltas.joined() == "Yes, it's sorted.")
        let completion = try #require(out.completion)
        #expect(completion.text == "Yes, it's sorted.")
        #expect(completion.stopReason == .endTurn)
        #expect(completion.usage == Usage(inputTokens: 50, outputTokens: 20, cacheReadTokens: 850, cacheWriteTokens: 0))
        #expect(completion.model == "qwen3-4b")
        #expect(completion.rawContent == [["type": "text", "text": "Yes, it's sorted."]])
    }

    @Test func reasoningDeltasAreNeverSpoken() async throws {
        let body = #"data: {"choices":[{"index":0,"delta":{"reasoning_content":"hmm"},"finish_reason":null}]}"# + "\n\n"
            + Self.stream(["Okay."])
        let server = MockServer(replies: [.sse(body)])
        let out = try await collect(client(server).stream(.talker()))
        #expect(out.deltas == ["Okay."])
    }

    @Test func templatesThatOpenThinkInThePrompt() async throws {
        let server = MockServer(replies: [.sse(Self.stream(["let me see", "</think>", "\nGo ahead."]))])
        let out = try await collect(client(server, startsInsideThink: true).stream(.talker()))
        #expect(out.completion?.text == "Go ahead.")
    }

    @Test func lengthFinishMapsToMaxTokens() async throws {
        let server = MockServer(replies: [.sse(Self.stream(["cut"], finish: "length"))])
        #expect(try await collect(client(server).stream(.talker())).completion?.stopReason == .maxTokens)
    }

    @Test func structuredOutputUsesResponseFormat() async throws {
        let server = MockServer(replies: [.sse(Self.stream([#"{"ok":"#, #"true}"#]))])
        let schema: JSONValue = ["type": "object", "properties": ["ok": ["type": "boolean"]]]
        var request = ChatRequest.talker()
        request.jsonSchema = schema
        let out = try await collect(client(server).stream(request))
        #expect(out.completion?.text == #"{"ok":true}"#)
        #expect(server.requests.first?.json["response_format"] == [
            "type": "json_schema", "json_schema": ["name": "response", "schema": schema, "strict": true],
        ])
    }

    @Test func rejectedResponseFormatFallsBackToPromptedJSON() async throws {
        let server = MockServer(replies: [
            .json(400, #"{"error":{"message":"Unsupported parameter: response_format","type":"invalid_request_error"}}"#),
            .sse(Self.stream(["Sure! ```json\n", #"{"ok": true}"#, "\n```"])),
        ])
        let schema: JSONValue = ["type": "object"]
        var request = ChatRequest.talker()
        request.jsonSchema = schema
        let c = client(server)
        let out = try await collect(c.stream(request))

        #expect(out.completion?.text == #"{"ok": true}"#)
        #expect(c.usesPromptedJSON)
        let retried = try #require(server.requests.last?.json)
        #expect(retried["response_format"] == nil)
        let system = try #require(retried["messages"]?.arrayValue?.first?["content"]?.stringValue)
        #expect(system.hasPrefix("You are Sam, a calm interviewer.\n\nRespond with one JSON object"))
        #expect(system.hasSuffix(#"{"type":"object"}"#))
        #expect(server.requests.count == 2)
    }

    @Test func theSchemaGoesIntoThePromptByDefault() async throws {
        // mlx_lm.server 0.32 accepts response_format and ignores it, so a model sent only the
        // field never learns the fields the thinker and report prompts rely on.
        let server = MockServer(replies: [.sse(Self.stream([#"{"ok": true}"#]))])
        let schema: JSONValue = ["type": "object", "properties": ["ok": ["type": "boolean"]]]
        var request = ChatRequest.talker()
        request.jsonSchema = schema
        _ = try await collect(client(server).stream(request))

        let system = try #require(Self.systemText(server))
        #expect(system.hasPrefix("You are Sam, a calm interviewer.\n\nRespond with one JSON object"))
        #expect(system.hasSuffix(schema.compactText))
        #expect(server.requests.first?.json["response_format"] != nil, "a server that honours it still gets it")
    }

    @Test func trustingTheServerLeavesThePromptAlone() async throws {
        let server = MockServer(replies: [.sse(Self.stream([#"{"ok": true}"#]))])
        var request = ChatRequest.talker()
        request.jsonSchema = ["type": "object"]
        _ = try await collect(client(server, schemaInPrompt: false).stream(request))
        #expect(Self.systemText(server) == "You are Sam, a calm interviewer.")
        #expect(server.requests.first?.json["response_format"] != nil)
    }

    @Test func aSchemaAlreadyInThePromptIsNotSentTwice() async throws {
        // A caller that already put the schema in its prompt (as the CLI did before the client
        // did it itself) shouldn't pay for it twice.
        let server = MockServer(replies: [.sse(Self.stream([#"{"ok": true}"#]))])
        let schema: JSONValue = ["type": "object", "properties": ["ok": ["type": "boolean"]]]
        var request = ChatRequest.talker()
        request.jsonSchema = schema
        request.system.append(SystemBlock("Answer in JSON matching:\n\(schema.compactText)"))
        _ = try await collect(client(server).stream(request))
        let system = try #require(Self.systemText(server))
        #expect(system.components(separatedBy: schema.compactText).count == 2, "exactly one copy")
        #expect(!system.contains("Respond with one JSON object"))
    }

    @Test func aRejectedResponseFormatPutsTheSchemaInThePromptEvenWhenTrusted() async throws {
        let server = MockServer(replies: [
            .json(422, #"{"detail":"response_format: extra fields not permitted"}"#),
            .sse(Self.stream([#"{"ok": true}"#])),
        ])
        var request = ChatRequest.talker()
        request.jsonSchema = ["type": "object"]
        let c = client(server, schemaInPrompt: false)
        _ = try await collect(c.stream(request))
        #expect(c.usesPromptedJSON)
        #expect(Self.systemText(server, 0) == "You are Sam, a calm interviewer.")
        #expect(Self.systemText(server, 1)?.hasSuffix(#"{"type":"object"}"#) == true)
        #expect(server.requests[1].json["response_format"] == nil)
    }

    @Test func samplingIsSentOnlyWhenConfigured() async throws {
        // Local servers decode greedily unless told otherwise; greedy decoding looped a 4B talker.
        let server = MockServer(replies: [.sse(Self.stream(["a"])), .sse(Self.stream(["b"])), .sse(Self.stream(["c"]))])
        _ = try await collect(client(server, sampling: .qwen3Instruct).stream(.talker()))
        let sampled = try #require(server.requests.first?.json)
        #expect(sampled["temperature"] == 0.7)
        #expect(sampled["top_p"] == 0.8)
        #expect(sampled["top_k"] == 20)

        _ = try await collect(client(server).stream(.talker()))
        let unsampled = server.requests[1].json
        #expect(unsampled["temperature"] == nil && unsampled["top_p"] == nil && unsampled["top_k"] == nil,
                "nothing sent leaves the server's own default")

        // A field left nil can still come from extraBody, which never overrides one the client sets.
        _ = try await collect(client(server, extraBody: ["top_k": 40, "temperature": 0.1, "min_p": 0.05],
                                     sampling: OpenAICompatibleClient.Sampling(temperature: 0.6)).stream(.talker()))
        let mixed = server.requests[2].json
        #expect(mixed["temperature"] == 0.6)
        #expect(mixed["top_k"] == 40)
        #expect(mixed["min_p"] == 0.05)
        #expect(mixed["top_p"] == nil)
    }

    @Test func errorsMapForEachServerStyle() async throws {
        let cases: [(MockReply, ChatModelError)] = [
            (.json(404, #"{"error":"model 'qwen9' not found"}"#), .http(status: 404, type: nil, message: "model 'qwen9' not found")),
            (.json(400, #"{"error":{"message":"bad","type":"invalid_request_error","code":null}}"#),
             .http(status: 400, type: "invalid_request_error", message: "bad")),
            (.json(422, #"{"detail":"messages: field required"}"#), .http(status: 422, type: nil, message: "messages: field required")),
        ]
        for (reply, expected) in cases {
            let server = MockServer(replies: [reply])
            let (_, error) = await collectUntilError(client(server).stream(.talker()))
            #expect(error as? ChatModelError == expected)
        }
    }

    @Test func midStreamErrorIsRaised() async throws {
        let body = Self.chunk("Partial ") + #"data: {"error":{"message":"out of memory","type":"server_error"}}"# + "\n\n"
        let server = MockServer(replies: [.sse(body)])
        let (out, error) = await collectUntilError(client(server).stream(.talker()))
        #expect(out.deltas == ["Partial "])
        #expect(error as? ChatModelError == .http(status: 500, type: "server_error", message: "out of memory"))
    }

    @Test func sendsBearerKeyWhenConfigured() async throws {
        let server = MockServer(replies: [.sse(Self.stream(["x"]))])
        let c = OpenAICompatibleClient(
            configuration: .init(baseURL: server.baseURL.appending(path: "v1"), apiKey: { "lm-studio" }),
            transport: server.transport)
        _ = try await collect(c.stream(.talker()))
        #expect(server.requests.first?.header("authorization") == "Bearer lm-studio")
        #expect(server.requests.first?.json["model"] == "claude-haiku-5-5")
    }

    @Test func cancellingStopsTheRequest() async throws {
        var reply = MockReply.sse(Self.chunk("Hmm"))
        reply.holdOpen = true
        let server = MockServer(replies: [reply])
        for try await event in client(server).stream(.talker()) {
            if case .textDelta = event { break }
        }
        #expect(await server.waitUntil { $0.cancellations == 1 })
    }
}
