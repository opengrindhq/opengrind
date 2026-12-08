import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindLLM

/// Responses API streaming events, as `event:` + `data:` lines.
enum ResponsesSSE {
    static func event(_ json: String) -> String {
        let type = (try? JSONValue.parse(json))?["type"]?.stringValue ?? "message"
        return "event: \(type)\ndata: \(json)\n\n"
    }

    static let created = event(#"{"type":"response.created","sequence_number":0,"response":{"id":"resp_1","status":"in_progress","output":[]}}"#)

    static func delta(_ text: String, _ n: Int = 1) -> String {
        event(#"{"type":"response.output_text.delta","item_id":"msg_1","output_index":0,"content_index":0,"delta":\#(ClaudeSSE.quoted(text)),"sequence_number":\#(n),"logprobs":[]}"#)
    }

    static func usage(input: Int = 9_000, cached: Int = 8_000, written: Int = 500, output: Int = 30) -> String {
        #"{"input_tokens":\#(input),"input_tokens_details":{"cached_tokens":\#(cached),"cache_write_tokens":\#(written)},"output_tokens":\#(output),"output_tokens_details":{"reasoning_tokens":10},"total_tokens":\#(input + output)}"#
    }

    static func completed(output: String = "[]", usage: String = ResponsesSSE.usage()) -> String {
        event(#"{"type":"response.completed","sequence_number":99,"response":{"id":"resp_1","status":"completed","model":"gpt-6.1-terra-2026-10-01","output":\#(output),"usage":\#(usage)}}"#)
    }

    static func incomplete(_ reason: String) -> String {
        event(#"{"type":"response.incomplete","sequence_number":99,"response":{"id":"resp_1","status":"incomplete","incomplete_details":{"reason":"\#(reason)"},"output":[],"usage":\#(usage())}}"#)
    }

    static func reply(_ pieces: [String]) -> String {
        created + pieces.enumerated().map { delta($1, $0 + 1) }.joined() + completed()
    }

    static func errorBody(_ message: String, type: String = "invalid_request_error", param: String? = nil, code: String? = nil) -> String {
        let p = param.map { "\"\($0)\"" } ?? "null"
        let c = code.map { "\"\($0)\"" } ?? "null"
        return #"{"error":{"message":\#(ClaudeSSE.quoted(message)),"type":"\#(type)","param":\#(p),"code":\#(c)}}"#
    }
}

@Suite struct OpenAIResponsesClientTests {
    private func client(_ server: MockServer, retry: RetryPolicy = .none, maxOutput: Int? = nil) -> OpenAIResponsesClient {
        OpenAIResponsesClient(
            configuration: .init(apiKey: { "sk-openai-test" }, baseURL: server.baseURL.appending(path: "v1"), idleTimeout: 5,
                                 retryPolicy: retry, maxOutputTokens: maxOutput),
            transport: server.transport)
    }

    @Test func sendsDeveloperInstructionsFoldedStateAndNoStorage() async throws {
        let server = MockServer(replies: [.sse(ResponsesSSE.reply(["Yes."]))])
        let thinking: JSONValue = ["type": "thinking", "thinking": "", "signature": "abc"]
        let request = ChatRequest.talker(model: "gpt-6.1-terra", messages: [
            .user("Hi."),
            ChatMessage(role: .assistant, content: [.raw(thinking), .raw(["type": "text", "text": "Hello."])]),
            ChatMessage(role: .user, content: [.text("Sorted?")], cacheBreakpoint: true),
            .system("Clock: 40:00 left.", turnScoped: true),
        ])
        _ = try await collect(client(server).stream(request))

        let sent = try #require(server.requests.first)
        #expect(sent.method == "POST")
        #expect(sent.url.path() == "/v1/responses")
        #expect(sent.header("authorization") == "Bearer sk-openai-test")
        let breakpoint: JSONValue = ["mode": "explicit"]
        #expect(sent.json == [
            "model": "gpt-6.1-terra",
            "stream": true,
            "store": false,
            "max_output_tokens": 250,
            "prompt_cache_key": "opengrind-talker",
            // Thinking off on Terra is `none`.
            "reasoning": ["effort": "none"],
            "input": [
                ["role": "developer", "content": [
                    ["type": "input_text", "text": "You are Sam, a calm interviewer.", "prompt_cache_breakpoint": breakpoint],
                ]],
                ["role": "user", "content": [["type": "input_text", "text": "Hi."]]],
                ["role": "assistant", "content": "Hello."],
                ["role": "user", "content": [
                    ["type": "input_text", "text": "Sorted?", "prompt_cache_breakpoint": breakpoint],
                    ["type": "input_text", "text": "<interviewer_state>\nClock: 40:00 left.\n</interviewer_state>",
                     "prompt_cache_breakpoint": breakpoint],
                ]],
            ],
        ])
    }

    /// The thinker's log grows by a block per run inside one user message; every block carries a
    /// breakpoint so the next run can match the previous run's prefix. Its state is a durable
    /// system message: a developer message after the log, uncached.
    @Test func theThinkersLogIsCachedBlockByBlockAndItsStateStaysDeveloper() throws {
        let log = ChatMessage(role: .user, content: [.text("run 1"), .text("run 2"), .text("run 3")], cacheBreakpoint: true)
        let schema: JSONValue = ["type": "object", "properties": [:], "required": [], "additionalProperties": false]
        let request = ChatRequest(
            model: "gpt-6.1-sol", system: [SystemBlock("You are the thinker.", cache: true)],
            messages: [log, .system("Notebook and code.")], maxTokens: 8000, thinking: .adaptive, effort: .medium,
            jsonSchema: schema, purpose: .thinker)
        let body = OpenAIResponsesWire.render(request, fallbacks: .init(), maxOutputTokens: 128_000)
        let input = try #require(body["input"]?.arrayValue)
        #expect(input.count == 3)
        #expect(input[1]["content"]?.arrayValue?.allSatisfy { $0["prompt_cache_breakpoint"] != nil } == true)
        #expect(input[2] == ["role": "developer", "content": [["type": "input_text", "text": "Notebook and code."]]])
        #expect(body["reasoning"] == ["effort": "medium"])
        #expect(body["text"] == ["format": ["type": "json_schema", "name": "response", "schema": schema, "strict": true]])
        #expect(body["prompt_cache_key"] == "opengrind-thinker")
    }

    @Test func effortFollowsEachModelsLevels() {
        func effort(_ model: String, _ thinking: ThinkingMode, _ effort: Effort?) -> JSONValue? {
            OpenAIResponsesWire.render(
                ChatRequest(model: model, system: [], messages: [.user("x")], maxTokens: 10, thinking: thinking, effort: effort,
                            purpose: .other),
                fallbacks: .init(), maxOutputTokens: nil)["reasoning"]
        }
        // Astra answers `none` with a 400, and Sol doesn't take it either: their lowest is `low`.
        #expect(effort("gpt-6-astra", .disabled, .low) == ["effort": "low"])
        #expect(effort("gpt-6.1-sol", .disabled, .medium) == ["effort": "low"])
        #expect(effort("gpt-6-luna", .disabled, .low) == ["effort": "none"])
        #expect(effort("gpt-6-astra", .adaptive, .max) == ["effort": "max"])
        #expect(effort("gpt-6.1-sol-2026-09-01", .disabled, .low) == ["effort": "low"], "a dated snapshot")
        #expect(effort("gpt-6-astra", .adaptive, nil) == nil, "no effort leaves the default")
        #expect(effort("o-unknown", .adaptive, .xhigh) == ["effort": "high"], "unknown models get low–high")
    }

    @Test(arguments: [false, true])
    func streamsDeltasAndReadsUsage(crlf: Bool) async throws {
        let pieces = ["Okay. ", "Naïve — café ✓, ", "and 𝑛 log 𝑛", " works."]
        var body = ResponsesSSE.created + ": keep-alive\n\n" + pieces.enumerated().map { ResponsesSSE.delta($1, $0 + 1) }.joined()
            + ResponsesSSE.event(#"{"type":"response.output_text.done","text":"ignored","sequence_number":9}"#)
            + ResponsesSSE.completed()
        if crlf { body = body.replacingOccurrences(of: "\n", with: "\r\n") }
        let server = MockServer(replies: [.sse(body, chunkSizes: awkwardSizes)])
        let out = try await collect(client(server).stream(.talker(model: "gpt-6.1-terra")))
        #expect(out.firstByteCameFirst)
        #expect(out.deltas == pieces)
        let completion = try #require(out.completion)
        #expect(completion.text == pieces.joined())
        #expect(completion.stopReason == .endTurn)
        // input_tokens counts cached and newly written tokens too.
        #expect(completion.usage == Usage(inputTokens: 500, outputTokens: 30, cacheReadTokens: 8_000, cacheWriteTokens: 500))
        #expect(completion.model == "gpt-6.1-terra", "the id chosen, which the price table knows")
    }

    @Test(arguments: [("max_output_tokens", ChatCompletion.StopReason.maxTokens), ("content_filter", .refusal), ("steered", .other)])
    func incompleteResponsesSayWhy(reason: String, expected: ChatCompletion.StopReason) async throws {
        let server = MockServer(replies: [.sse(ResponsesSSE.created + ResponsesSSE.delta("Par") + ResponsesSSE.incomplete(reason))])
        let completion = try #require(try await collect(client(server).stream(.talker(model: "gpt-6-luna"))).completion)
        #expect(completion.stopReason == expected)
        #expect(completion.usage.outputTokens == 30)
    }

    @Test func aRefusalIsARefusal() async throws {
        let refusalDelta = ResponsesSSE.event(#"{"type":"response.refusal.delta","item_id":"msg_1","output_index":0,"content_index":0,"delta":"I can't help with that.","sequence_number":1}"#)
        let server = MockServer(replies: [.sse(ResponsesSSE.created + refusalDelta + ResponsesSSE.completed())])
        let out = try await collect(client(server).stream(.talker(model: "gpt-6-luna")))
        #expect(out.deltas.isEmpty, "refusal text is never spoken")
        #expect(out.completion?.stopReason == .refusal)
        // …and when it only appears in the final output.
        let whole = #"[{"type":"message","content":[{"type":"refusal","refusal":"No."}]}]"#
        let second = MockServer(replies: [.sse(ResponsesSSE.created + ResponsesSSE.completed(output: whole))])
        #expect(try await collect(client(second).stream(.talker(model: "gpt-6-luna"))).completion?.stopReason == .refusal)
    }

    @Test func aFailedResponseIsRetriedBeforeText() async throws {
        let failed = ResponsesSSE.event(#"{"type":"response.failed","sequence_number":1,"response":{"id":"resp_1","status":"failed","error":{"code":"server_error","message":"The model failed to generate a response."}}}"#)
        let server = MockServer(replies: [.sse(ResponsesSSE.created + failed), .sse(ResponsesSSE.reply(["Fine."]))])
        let out = try await collect(client(server, retry: quickRetry).stream(.talker(model: "gpt-6-luna")))
        #expect(out.completion?.text == "Fine.")
        #expect(server.requests.count == 2)

        let once = MockServer(replies: [.sse(ResponsesSSE.created + failed)])
        let (_, error) = await collectUntilError(client(once).stream(.talker(model: "gpt-6-luna")))
        #expect(error as? ChatModelError == .http(status: 500, type: "server_error", message: "The model failed to generate a response."))
    }

    @Test func anErrorEventMapsItsCode() async throws {
        let error = ResponsesSSE.event(#"{"type":"error","code":"rate_limit_exceeded","message":"Slow down.","param":null,"sequence_number":1}"#)
        let server = MockServer(replies: [.sse(ResponsesSSE.delta("Hel") + error)])
        let (out, failure) = await collectUntilError(client(server, retry: quickRetry).stream(.talker(model: "gpt-6-luna")))
        #expect(out.deltas == ["Hel"])
        #expect(failure as? ChatModelError == .http(status: 429, type: "rate_limit_exceeded", message: "Slow down."))
        #expect(server.requests.count == 1, "text was out: the talker isn't retried")
    }

    @Test func httpErrorsKeepTheProvidersWords() async throws {
        let server = MockServer(replies: [.json(401, ResponsesSSE.errorBody("Incorrect API key provided.", code: "invalid_api_key"))])
        let (_, error) = await collectUntilError(client(server).stream(.talker(model: "gpt-6-luna")))
        // `code` names the error more precisely than `type` ("invalid_request_error").
        #expect(error as? ChatModelError == .http(status: 401, type: "invalid_api_key", message: "Incorrect API key provided."))
        #expect((error as? ChatModelError)?.localizedDescription.contains("Check the key") == true)
    }

    @Test func aStreamWithoutATerminalEventIsCutShort() async throws {
        let server = MockServer(replies: [.sse(ResponsesSSE.created + ResponsesSSE.delta("Half"))])
        let (_, error) = await collectUntilError(client(server).stream(.talker(model: "gpt-6-luna")))
        guard case .transport(let message)? = error as? ChatModelError else {
            Issue.record("expected a transport error, got \(String(describing: error))")
            return
        }
        #expect(message.contains("response.completed"))
    }

    @Test func rejectedFieldsAreDroppedOneAtATime() async throws {
        let schema: JSONValue = ["type": "object", "properties": ["ok": ["type": "boolean"]]]
        let server = MockServer(replies: [
            .json(400, ResponsesSSE.errorBody("Unsupported parameter.", param: "prompt_cache_breakpoint")),
            .json(400, ResponsesSSE.errorBody("Unsupported parameter: 'reasoning.effort' is not supported with this model.",
                                              param: "reasoning.effort", code: "unsupported_parameter")),
            .json(400, ResponsesSSE.errorBody("Invalid schema for response_format 'response'.", param: "text.format.schema")),
            .sse(ResponsesSSE.reply([#"{"ok": true}"#])),
        ])
        let openai = client(server)
        let request = ChatRequest(model: "gpt-4.1", system: [SystemBlock("Judge.", cache: true)], messages: [.user("Go")],
                                  maxTokens: 100, thinking: .adaptive, effort: .high, jsonSchema: schema, purpose: .report)
        let completion = try #require(try await collect(openai.stream(request)).completion)
        #expect(completion.text == #"{"ok": true}"#)
        #expect(server.requests.count == 4)
        let last = server.requests[3].json
        #expect(last["reasoning"] == nil)
        #expect(last["text"] == nil)
        #expect(!last.compactText.contains("prompt_cache_breakpoint"))
        let developer = last["input"]?.arrayValue?.first?["content"]?.arrayValue?.last?["text"]?.stringValue ?? ""
        #expect(developer.contains(schema.compactText), "the schema moved into the developer message")
        #expect(openai.currentFallbacks == .init(promptedJSON: true, noReasoning: true, noCacheBreakpoints: true))

        // An unrelated 400 surfaces.
        let plain = MockServer(replies: [.json(400, ResponsesSSE.errorBody("Input is too long."))])
        let (_, error) = await collectUntilError(client(plain).stream(.talker(model: "gpt-6-luna")))
        #expect(error as? ChatModelError == .http(status: 400, type: "invalid_request_error", message: "Input is too long."))
        #expect(plain.requests.count == 1)
    }

    @Test func theOutputLimitIsCappedAndNeverBelowTheMinimum() {
        let big = ChatRequest(model: "gpt-6-astra", system: [], messages: [.user("x")], maxTokens: 200_000, purpose: .report)
        #expect(OpenAIResponsesWire.render(big, fallbacks: .init(), maxOutputTokens: 128_000)["max_output_tokens"] == 128_000)
        let tiny = ChatRequest(model: "gpt-6-luna", system: [], messages: [.user("x")], maxTokens: 1, purpose: .warmup)
        #expect(OpenAIResponsesWire.render(tiny, fallbacks: .init(), maxOutputTokens: nil)["max_output_tokens"] == 16)
    }

    @Test func warmUpListsModelsWithTheKey() async throws {
        let server = MockServer(replies: [.json(200, #"{"data":[]}"#)])
        #expect(await client(server).warmUp() != nil)
        let sent = try #require(server.requests.first)
        #expect(sent.method == "GET")
        #expect(sent.url.path() == "/v1/models")
        #expect(sent.header("authorization") == "Bearer sk-openai-test")
    }
}

/// The presets for hosted OpenAI-compatible services: the reasoning parameter and the output cap.
@Suite struct HostedCompatibleTests {
    private static func done() -> String {
        #"data: {"id":"c1","choices":[{"index":0,"delta":{"content":"Hi."},"finish_reason":"stop"}]}"# + "\n\ndata: [DONE]\n\n"
    }

    private func client(_ server: MockServer, style: OpenAICompatibleClient.Reasoning.Style, levels: ReasoningLevels,
                        maxOutput: Int? = nil) -> OpenAICompatibleClient {
        OpenAICompatibleClient(
            configuration: .init(baseURL: server.baseURL.appending(path: "v1"), apiKey: { "k" }, model: "m", idleTimeout: 5,
                                 schemaInPrompt: false, reasoning: .init(style: style, levels: levels), maxOutputTokens: maxOutput),
            transport: server.transport)
    }

    @Test func groqTakesATopLevelEffortAndOpenRouterAnObject() async throws {
        let qwen = ReasoningLevels(["low", "medium", "high"], off: "none")
        let groq = MockServer(replies: [.sse(Self.done())])
        _ = try await collect(client(groq, style: .reasoningEffort, levels: qwen).stream(.talker()))
        #expect(groq.requests.first?.json["reasoning_effort"] == "none", "the talker's thinking off")
        #expect(groq.requests.first?.header("authorization") == "Bearer k")

        let router = MockServer(replies: [.sse(Self.done())])
        let request = ChatRequest(model: "x", system: [], messages: [.user("x")], maxTokens: 64_000, thinking: .adaptive,
                                  effort: .xhigh, purpose: .report)
        _ = try await collect(client(router, style: .reasoningObject, levels: ReasoningLevels(["low", "medium", "high"]),
                                     maxOutput: 16_384).stream(request))
        #expect(router.requests.first?.json["reasoning"] == ["effort": "high"])
        #expect(router.requests.first?.json["max_tokens"] == 16_384, "capped to the model's output limit")
        #expect(router.requests.first?.json["reasoning_effort"] == nil)
    }

    @Test func aRejectedReasoningSettingIsDropped() async throws {
        let server = MockServer(replies: [
            .json(400, #"{"error":{"message":"reasoning_effort is not supported with this model","type":"invalid_request_error"}}"#),
            .sse(Self.done()),
        ])
        let out = try await collect(client(server, style: .reasoningEffort, levels: ReasoningLevels(["low"])).stream(.talker()))
        #expect(out.completion?.text == "Hi.")
        #expect(server.requests.count == 2)
        #expect(server.requests[1].json["reasoning_effort"] == nil)
    }
}

@Suite struct ReasoningLevelsTests {
    @Test func mapsThinkingAndEffortOntoWhatTheModelTakes() {
        let gpt = ReasoningLevels(["low", "medium", "high", "xhigh", "max"], off: "none")
        #expect(gpt.value(thinking: .disabled, effort: .high) == "none")
        #expect(gpt.value(thinking: .adaptive, effort: .xhigh) == "xhigh")
        #expect(gpt.value(thinking: .providerDefault, effort: nil) == nil)
        let flash = ReasoningLevels(["low", "medium", "high"])
        #expect(!flash.canTurnOff)
        #expect(flash.value(thinking: .disabled, effort: .max) == "low", "off is the lowest level")
        #expect(flash.value(thinking: .adaptive, effort: .max) == "high")
        let lite = ReasoningLevels(["minimal", "low", "medium", "high"])
        #expect(lite.value(thinking: .disabled, effort: .low) == "minimal")
        #expect(lite.value(thinking: .adaptive, effort: .low) == "low")
        let highOnly = ReasoningLevels(["high", "max"])
        #expect(highOnly.value(thinking: .adaptive, effort: .low) == "high", "everything above: the lowest")
    }
}
