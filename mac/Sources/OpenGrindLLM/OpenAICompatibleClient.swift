import Foundation
import OpenGrindCore
import Synchronization

/// `ChatModel` for servers that speak the OpenAI chat-completions protocol: local ones
/// (`mlx_lm.server`, LM Studio, Ollama) and hosted ones with a key (OpenRouter,
/// Groq, a custom URL).
///
/// These servers know nothing of Claude's request features, so the client maps what has
/// an equivalent and degrades the rest: system blocks become one leading system message,
/// mid-conversation system messages are folded into user turns, provider-native blocks
/// are dropped, cache breakpoints and thinking settings are ignored (the server's own
/// prefix cache works as long as the prompt prefix is byte-identical).
///
/// Structured output: by default the JSON schema goes into the system prompt as well as into
/// `response_format`, because `mlx_lm.server` 0.32 accepts `response_format` and ignores it
/// without an error, so a model that is only sent the field never sees the schema
/// (`Configuration.schemaInPrompt`).
public final class OpenAICompatibleClient: ChatModel {
    /// Sampling parameters for every request. A nil field isn't sent, which leaves the
    /// server's default: for `mlx_lm.server` that is greedy decoding (temperature 0), which
    /// made a small talker repeat itself verbatim.
    public struct Sampling: Sendable, Hashable {
        public var temperature: Double?
        /// Nucleus sampling, `top_p`.
        public var topP: Double?
        /// Sent as a top-level `top_k`, the field `extraBody` would otherwise carry: it isn't
        /// in the OpenAI protocol, but servers built for local models (`mlx_lm.server`,
        /// llama.cpp, vLLM) take it there, and the official API is never this client's target.
        public var topK: Int?

        public init(temperature: Double? = nil, topP: Double? = nil, topK: Int? = nil) {
            self.temperature = temperature; self.topP = topP; self.topK = topK
        }

        /// Send nothing; the server decides.
        public static let serverDefault = Sampling()
        /// Qwen's recommendation for Qwen3 Instruct models (temperature 0.7, top-p 0.8, top-k 20).
        public static let qwen3Instruct = Sampling(temperature: 0.7, topP: 0.8, topK: 20)
    }

    /// How a server takes a reasoning setting. Local servers get none (a model's thinking
    /// switch is a chat-template argument there, sent with `extraBody`).
    public struct Reasoning: Sendable, Hashable {
        public enum Style: Sendable, Hashable {
            /// Top-level `reasoning_effort` (Groq).
            case reasoningEffort
            /// `reasoning: {"effort": …}` (OpenRouter).
            case reasoningObject
        }
        public var style: Style
        public var levels: ReasoningLevels
        public init(style: Style, levels: ReasoningLevels) { self.style = style; self.levels = levels }
    }

    public struct Configuration: Sendable {
        /// The API root including the version segment, as OpenAI SDKs expect it:
        /// `http://127.0.0.1:8080/v1` (mlx_lm.server), `http://127.0.0.1:1234/v1` (LM Studio),
        /// `http://127.0.0.1:11434/v1` (Ollama). `chat/completions` is appended.
        public var baseURL: URL
        /// Sent as a bearer token when set; local servers usually need none.
        public var apiKey: (@Sendable () async throws -> String)?
        /// Sent instead of `ChatRequest.model`, which holds a Claude model ID when the
        /// engine is configured for Claude and the local server is swapped in.
        public var model: String?
        /// Longest silence between bytes. Generous: a cold local model can take many
        /// seconds to prefill a long system prompt before the first token.
        public var idleTimeout: TimeInterval
        public var retryPolicy: RetryPolicy
        /// Ask for a final usage chunk (`stream_options.include_usage`).
        public var includeUsage: Bool
        /// The chat template opens `<think>` itself, so the output starts mid-thought.
        public var outputStartsInsideThink: Bool
        /// Extra top-level request fields for server- or model-specific switches, e.g.
        /// `["chat_template_kwargs": ["enable_thinking": false]]`. Never overrides a field
        /// the client sets.
        public var extraBody: [String: JSONValue]
        /// Temperature, top-p and top-k for every request. Nothing by default; OpenGrind's
        /// settings give local roles Qwen3 Instruct's values (`ChatModelFactory`).
        public var sampling: Sampling
        /// Describe a structured-output request's JSON schema in the system prompt as well as
        /// sending `response_format`. On by default: a server that ignores `response_format`
        /// (mlx_lm.server 0.32) otherwise leaves the model guessing at the fields. Off trusts
        /// the server's constrained decoding alone and saves the schema's prompt tokens; the
        /// schema still goes into the prompt if the server rejects `response_format`.
        public var schemaInPrompt: Bool
        /// Sent from the request's thinking mode and effort when set. A 4xx naming
        /// "reasoning" stops it being sent by this instance.
        public var reasoning: Reasoning?
        /// The model's output limit when known (Groq's Qwen3.8 27B stops at 16,384); requests
        /// asking for more are capped to it rather than refused.
        public var maxOutputTokens: Int?
        /// Sent on every request besides the client's own headers (the plan's server asks for
        /// `OpenGrind-Client` and `OpenGrind-Role`). Never overrides a header the client sets.
        public var extraHeaders: [String: String]

        public init(
            baseURL: URL = URL(string: "http://127.0.0.1:8080/v1")!,
            apiKey: (@Sendable () async throws -> String)? = nil,
            model: String? = nil,
            idleTimeout: TimeInterval = 120,
            retryPolicy: RetryPolicy = .none,
            includeUsage: Bool = true,
            outputStartsInsideThink: Bool = false,
            extraBody: [String: JSONValue] = [:],
            sampling: Sampling = .serverDefault,
            schemaInPrompt: Bool = true,
            reasoning: Reasoning? = nil,
            maxOutputTokens: Int? = nil,
            extraHeaders: [String: String] = [:]
        ) {
            self.baseURL = baseURL; self.apiKey = apiKey; self.model = model; self.idleTimeout = idleTimeout
            self.retryPolicy = retryPolicy; self.includeUsage = includeUsage
            self.outputStartsInsideThink = outputStartsInsideThink; self.extraBody = extraBody
            self.sampling = sampling; self.schemaInPrompt = schemaInPrompt
            self.reasoning = reasoning; self.maxOutputTokens = maxOutputTokens
            self.extraHeaders = extraHeaders
        }
    }

    public let providerName: String
    public let configuration: Configuration
    private let transport: HTTPTransport
    private let schemaUnsupported = Mutex(false)
    private let reasoningUnsupported = Mutex(false)

    public init(configuration: Configuration, transport: HTTPTransport = .shared, providerName: String = "local") {
        self.configuration = configuration
        self.transport = transport
        self.providerName = providerName
    }

    /// True once the server has rejected `response_format`; from then on this instance stops
    /// sending it and relies on the schema in the system prompt (even with `schemaInPrompt`
    /// off) and on extracting the JSON from the text.
    public var usesPromptedJSON: Bool { schemaUnsupported.withLock { $0 } }

    public func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        AsyncThrowingStream { continuation in
            let task = Task {
                do {
                    try await self.run(request, continuation)
                    continuation.finish()
                } catch {
                    continuation.finish(throwing: error)
                }
            }
            continuation.onTermination = { _ in task.cancel() }
        }
    }

    private func run(_ request: ChatRequest, _ continuation: AsyncThrowingStream<ChatEvent, Error>.Continuation) async throws {
        let clock = Stopwatch()
        var key: String?
        if let provider = configuration.apiKey { key = try await provider() }
        var firstByteSent = false
        var timeToFirstToken: TimeInterval?

        try await withRetries(policy: configuration.retryPolicy, family: ProviderFamily(providerName: providerName), recover: {
            self.stopSendingReasoning(request, after: $0) || self.fallBackToPromptedJSON(request, after: $0)
        }) {
            let urlRequest = makeRequest(
                body: render(request, serverRejectedSchema: usesPromptedJSON, sendReasoning: !reasoningUnsupported.withLock { $0 }),
                key: key)
            var parser = SSEParser()
            var filter = ThinkTagFilter(startsInside: configuration.outputStartsInsideThink)
            var visible = ""
            var finishReason: String?
            var sawDone = false
            var usage = Usage()
            var status = 0
            var errorBody = Data()
            var retryAfter: TimeInterval?

            func deliver(_ text: String) {
                guard !text.isEmpty else { return }
                if timeToFirstToken == nil { timeToFirstToken = clock.elapsed }
                visible += text
                continuation.yield(.textDelta(text))
            }

            func consume(_ events: [SSEParser.Event]) throws {
                for event in events {
                    if event.data == "[DONE]" { sawDone = true; continue }
                    guard let json = try? JSONValue.parse(event.data) else {
                        throw ChatModelError.decoding("unparseable stream chunk: \(event.data.prefix(200))")
                    }
                    if let error = json["error"] {
                        // OpenRouter reports a failure after the 200 as a chunk whose `error.code`
                        // is the status it stands for.
                        let status = error["code"]?.intValue.map(Int.init).flatMap { (400..<600).contains($0) ? $0 : nil } ?? 500
                        throw AttemptFailure(
                            kind: .http(status: status, type: Self.errorType(error), message: Self.errorMessage(error) ?? event.data,
                                        retryAfter: nil),
                            beforeOutput: timeToFirstToken == nil)
                    }
                    let choice = json["choices"]?.arrayValue?.first
                    // `reasoning_content` / `reasoning` deltas (LM Studio, Ollama, vLLM) are
                    // the model's thinking, split out by the server: never spoken.
                    if let content = choice?["delta"]?["content"]?.stringValue { deliver(filter.feed(content)) }
                    if let reason = choice?["finish_reason"]?.stringValue { finishReason = reason }
                    if let u = json["usage"], u.objectValue != nil { usage = Self.usage(u) }
                }
            }

            do {
                for try await chunk in transport.stream(urlRequest) {
                    switch chunk {
                    case .response(let response):
                        status = response.statusCode
                        retryAfter = RetryPolicy.retryAfter(from: response)
                    case .data(let data) where (200..<300).contains(status):
                        if !firstByteSent {
                            firstByteSent = true
                            continuation.yield(.firstByte(latency: clock.elapsed))
                        }
                        try consume(parser.feed(data))
                    case .data(let data):
                        errorBody.append(data)
                    }
                }
            } catch let failure as AttemptFailure {
                throw failure
            } catch let error as ChatModelError {
                throw error
            } catch {
                if error.isCancellation || Task.isCancelled { throw CancellationError() }
                throw AttemptFailure(kind: .transport(error.localizedDescription), beforeOutput: timeToFirstToken == nil)
            }
            try Task.checkCancellation()

            guard (200..<300).contains(status) else {
                throw Self.httpFailure(status: status, body: errorBody, retryAfter: retryAfter)
            }
            try consume(parser.finish())
            deliver(filter.finish())
            guard sawDone || finishReason != nil else {
                throw AttemptFailure(kind: .transport("stream ended before [DONE]"), beforeOutput: timeToFirstToken == nil)
            }

            var text = visible
            if request.jsonSchema != nil, let object = StructuredReply.firstJSONObject(in: visible) { text = object }
            continuation.yield(.completed(ChatCompletion(
                text: text, stopReason: Self.stopReason(finishReason), usage: usage,
                rawContent: text.isEmpty ? [] : [["type": "text", "text": .string(text)]],
                timeToFirstToken: timeToFirstToken, totalTime: clock.elapsed,
                model: configuration.model ?? request.model)))
        }
    }

    // MARK: - Request

    func render(_ request: ChatRequest, serverRejectedSchema: Bool, sendReasoning: Bool = true) -> JSONValue {
        var systemParts = request.system.map(\.text).filter { !$0.isEmpty }
        if let schema = request.jsonSchema, configuration.schemaInPrompt || serverRejectedSchema {
            let schemaText = schema.compactText
            // A caller that already put the schema in the prompt (the CLI did, before this
            // client did it itself) shouldn't pay for it twice.
            if !systemParts.contains(where: { $0.contains(schemaText) }) {
                systemParts.append(Self.schemaInstruction(schemaText))
            }
        }
        var messages: [JSONValue] = []
        if !systemParts.isEmpty {
            messages.append(["role": "system", "content": .string(systemParts.joined(separator: "\n\n"))])
        }
        for message in SystemMessageFolding.fold(SystemMessageFolding.wireMessages(request.messages), mode: .foldAll) {
            let role: JSONValue = message.role == .assistant ? "assistant" : "user"
            let hasImage = message.blocks.contains { if case .image = $0.content { true } else { false } }
            if hasImage && message.role == .user {
                // Content parts only when there is a picture: the vision form, which only a
                // server for a vision model would be sent (`acceptsImages` is false here).
                let parts: [JSONValue] = message.blocks.compactMap { block in
                    if case .image(let data, let mediaType) = block.content {
                        return ["type": "image_url", "image_url": ["url": .string("data:\(mediaType);base64,\(data.base64EncodedString())")]]
                    }
                    let text = SystemMessageFolding.plainText([block.content])
                    return text.isEmpty ? nil : ["type": "text", "text": .string(text)]
                }
                messages.append(["role": role, "content": .array(parts)])
                continue
            }
            // Plain string content: several local chat templates can't render content arrays.
            let text = message.blocks
                .map { SystemMessageFolding.plainText([$0.content]) }
                .filter { !$0.isEmpty }
                .joined(separator: "\n\n")
            messages.append(["role": role, "content": .string(text)])
        }

        var body: [String: JSONValue] = [
            "model": .string(configuration.model ?? request.model),
            "messages": .array(messages),
            "stream": true,
            "max_tokens": .int(Int64(configuration.maxOutputTokens.map { min($0, request.maxTokens) } ?? request.maxTokens)),
        ]
        if sendReasoning, let reasoning = configuration.reasoning,
           let value = reasoning.levels.value(thinking: request.thinking, effort: request.effort) {
            switch reasoning.style {
            case .reasoningEffort: body["reasoning_effort"] = .string(value)
            case .reasoningObject: body["reasoning"] = ["effort": .string(value)]
            }
        }
        if !request.stopSequences.isEmpty { body["stop"] = .array(request.stopSequences.map { .string($0) }) }
        if configuration.includeUsage { body["stream_options"] = ["include_usage": true] }
        let sampling = configuration.sampling
        if let temperature = sampling.temperature { body["temperature"] = .double(temperature) }
        if let topP = sampling.topP { body["top_p"] = .double(topP) }
        if let topK = sampling.topK { body["top_k"] = .int(Int64(topK)) }
        if let schema = request.jsonSchema, !serverRejectedSchema {
            body["response_format"] = [
                "type": "json_schema",
                "json_schema": ["name": "response", "schema": schema, "strict": true],
            ]
        }
        for (key, value) in configuration.extraBody where body[key] == nil { body[key] = value }
        return .object(body)
    }

    /// The system-prompt paragraph that asks for JSON matching `schemaText`. The thinker and
    /// report prompts don't list their fields (they rely on structured output), so without it
    /// an unconstrained model can only guess them.
    static func schemaInstruction(_ schemaText: String) -> String {
        "Respond with one JSON object and nothing else: no prose before or after it, no code fences. "
            + "It must conform to this JSON Schema (every property is required; use null where the schema "
            + "allows it):\n\(schemaText)"
    }

    private func makeRequest(body: JSONValue, key: String?) -> URLRequest {
        var request = URLRequest(url: configuration.baseURL.appending(path: "chat/completions"),
                                 timeoutInterval: configuration.idleTimeout)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "content-type")
        if let key, !key.isEmpty { request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization") }
        for (name, value) in configuration.extraHeaders where request.value(forHTTPHeaderField: name) == nil {
            request.setValue(value, forHTTPHeaderField: name)
        }
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        request.httpBody = try? encoder.encode(body)
        return request
    }

    /// Stops sending the reasoning setting once a client error names it (a model that takes
    /// none, or not the level sent). Checked before the schema fallback, whose match is broad.
    private func stopSendingReasoning(_ request: ChatRequest, after failure: AttemptFailure) -> Bool {
        guard configuration.reasoning != nil, let status = failure.status, (400..<500).contains(status),
              failure.message.lowercased().contains("reasoning")
        else { return false }
        return reasoningUnsupported.withLock { unsupported in
            guard !unsupported else { return false }
            unsupported = true
            return true
        }
    }

    /// Switches to prompted JSON when a request carrying `response_format` is rejected as
    /// a client error. Servers word this differently (400 or 422, "unsupported",
    /// "unknown field", a grammar error), so any 4xx that isn't about auth, routing or
    /// rate limits counts, as does any error that names the field.
    private func fallBackToPromptedJSON(_ request: ChatRequest, after failure: AttemptFailure) -> Bool {
        guard request.jsonSchema != nil, let status = failure.status else { return false }
        let message = failure.message.lowercased()
        let namesField = message.contains("response_format") || message.contains("json_schema")
        let clientError = (400..<500).contains(status) && ![401, 403, 404, 408, 429].contains(status)
        guard namesField || clientError else { return false }
        return schemaUnsupported.withLock { unsupported in
            guard !unsupported else { return false }
            unsupported = true
            return true
        }
    }

    // MARK: - Response mapping

    static func stopReason(_ finishReason: String?) -> ChatCompletion.StopReason {
        switch finishReason {
        // The protocol reports a matched stop sequence as "stop" too.
        case "stop": .endTurn
        case "length": .maxTokens
        case "content_filter": .refusal
        default: .other
        }
    }

    /// `prompt_tokens` includes cached tokens; Claude's `input_tokens` doesn't. Mapped to
    /// Claude's meaning so cost and cache accounting read the same for both providers.
    static func usage(_ json: JSONValue) -> Usage {
        let prompt = Int(json["prompt_tokens"]?.intValue ?? 0)
        let cached = Int(json["prompt_tokens_details"]?["cached_tokens"]?.intValue ?? 0)
        return Usage(inputTokens: max(0, prompt - cached), outputTokens: Int(json["completion_tokens"]?.intValue ?? 0),
                     cacheReadTokens: cached)
    }

    /// Error bodies vary: OpenAI and LM Studio `{"error": {"message", "type", "code"}}`,
    /// Ollama `{"error": "message"}`, FastAPI-based servers `{"detail": …}`.
    static func httpFailure(status: Int, body: Data, retryAfter: TimeInterval?) -> AttemptFailure {
        let text = String(decoding: body, as: UTF8.self)
        let json = try? JSONValue.parse(text)
        let error = json?["error"]
        let message = error.flatMap(errorMessage) ?? json?["detail"].map(describe) ?? json?["message"]?.stringValue
            ?? (text.isEmpty ? HTTPURLResponse.localizedString(forStatusCode: status) : String(text.prefix(500)))
        return AttemptFailure(
            kind: .http(status: status, type: error.flatMap(errorType), message: message, retryAfter: retryAfter),
            beforeOutput: true)
    }

    /// The most specific name the body gives the error: OpenAI's and Groq's `code`
    /// (`insufficient_quota`, `rate_limit_exceeded`, `model_not_found`: their `type` is only a
    /// category, "tokens" or "invalid_request_error"), else `type`, else OpenRouter's
    /// `metadata.error_type` (its `code` is the HTTP status, a number).
    private static func errorType(_ error: JSONValue) -> String? {
        error["code"]?.stringValue ?? error["type"]?.stringValue ?? error["metadata"]?["error_type"]?.stringValue
    }

    private static func errorMessage(_ error: JSONValue) -> String? {
        error.stringValue ?? error["message"]?.stringValue
    }

    private static func describe(_ json: JSONValue) -> String { json.stringValue ?? json.compactText }
}
