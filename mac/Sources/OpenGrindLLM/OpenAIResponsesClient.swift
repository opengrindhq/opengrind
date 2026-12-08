import Foundation
import OpenGrindCore
import Synchronization

/// `ChatModel` for OpenAI's Responses API (`POST /v1/responses`, SSE) with an API key.
/// Durable system messages are developer messages, turn-scoped ones are folded, cache
/// breakpoints become `prompt_cache_breakpoint`s, effort is `reasoning.effort`, structured
/// output is a strict `text.format` json_schema, and nothing is stored (`store: false`).
/// Reasons and unverified points: docs/mac/modules/llm.md § OpenAI.
public final class OpenAIResponsesClient: ChatModel {
    public struct Configuration: Sendable {
        public var apiKey: @Sendable () async throws -> String
        /// The API root including `/v1`; `responses` is appended.
        public var baseURL: URL
        public var idleTimeout: TimeInterval
        public var retryPolicy: RetryPolicy
        /// The model's output limit when known (128K for the GPT-6 family); larger requests are
        /// capped to it.
        public var maxOutputTokens: Int?

        public init(
            apiKey: @escaping @Sendable () async throws -> String,
            baseURL: URL = URL(string: "https://api.openai.com/v1")!,
            idleTimeout: TimeInterval = 60, retryPolicy: RetryPolicy = .standard, maxOutputTokens: Int? = nil
        ) {
            self.apiKey = apiKey; self.baseURL = baseURL; self.idleTimeout = idleTimeout
            self.retryPolicy = retryPolicy; self.maxOutputTokens = maxOutputTokens
        }
    }

    public let providerName: String
    public let configuration: Configuration
    private let transport: HTTPTransport
    private let fallbacks = Mutex(OpenAIResponsesWire.Fallbacks())

    public init(configuration: Configuration, transport: HTTPTransport = .shared, providerName: String = "openai") {
        self.configuration = configuration
        self.transport = transport
        self.providerName = providerName
    }

    /// The GPT-6 models the profile table knows (and their dated snapshots) take pictures.
    public static func acceptsImages(model: String) -> Bool { OpenAIModelProfile.isKnown(model) }
    public func acceptsImages(model: String) -> Bool { Self.acceptsImages(model: model) }

    /// What this instance has stopped sending after the API rejected it.
    var currentFallbacks: OpenAIResponsesWire.Fallbacks { fallbacks.withLock { $0 } }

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
        let key = try await apiKey()
        var firstByteSent = false
        var timeToFirstToken: TimeInterval?

        try await withRetries(policy: configuration.retryPolicy, family: ProviderFamily(providerName: providerName), recover: { self.fallBack(request, after: $0) }) {
            let body = OpenAIResponsesWire.render(
                request, fallbacks: fallbacks.withLock { $0 }, maxOutputTokens: configuration.maxOutputTokens)
            var parser = SSEParser()
            var accumulator = OpenAIResponsesWire.Accumulator()
            var status = 0
            var errorBody = Data()
            var retryAfter: TimeInterval?

            func consume(_ events: [SSEParser.Event]) throws {
                for event in events {
                    if event.data == "[DONE]" { continue }
                    guard let json = try? JSONValue.parse(event.data) else {
                        throw ChatModelError.decoding("unparseable stream event: \(event.data.prefix(200))")
                    }
                    let text = try accumulator.handle(json, beforeOutput: timeToFirstToken == nil)
                    if !text.isEmpty {
                        if timeToFirstToken == nil { timeToFirstToken = clock.elapsed }
                        continuation.yield(.textDelta(text))
                    }
                }
            }

            do {
                for try await chunk in transport.stream(makeRequest(body: body, key: key)) {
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
                throw OpenAIResponsesWire.httpFailure(status: status, body: errorBody, retryAfter: retryAfter)
            }
            try consume(parser.finish())
            guard let stopReason = accumulator.stopReason else {
                throw AttemptFailure(kind: .transport("stream ended before response.completed"), beforeOutput: timeToFirstToken == nil)
            }
            var text = accumulator.text
            if request.jsonSchema != nil, let object = StructuredReply.firstJSONObject(in: text) { text = object }
            continuation.yield(.completed(ChatCompletion(
                text: text, stopReason: stopReason, usage: accumulator.usage,
                rawContent: text.isEmpty ? [] : [["type": "text", "text": .string(text)]],
                timeToFirstToken: timeToFirstToken, totalTime: clock.elapsed, model: request.model)))
        }
    }

    // MARK: - Warm-up

    /// Opens the connection ahead of the first request by listing models (free). Nil if it failed.
    @discardableResult
    public func warmUp() async -> TimeInterval? {
        let clock = Stopwatch()
        var request = URLRequest(url: configuration.baseURL.appending(path: "models"), timeoutInterval: configuration.idleTimeout)
        request.httpMethod = "GET"
        if let key = try? await apiKey() { request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization") }
        guard (try? await transport.send(request)) != nil else { return nil }
        return clock.elapsed
    }

    // MARK: - Helpers

    private func apiKey() async throws -> String {
        let key = try? await configuration.apiKey()
        guard let key, !key.isEmpty else { throw ChatModelError.missingAPIKey }
        return key
    }

    private func makeRequest(body: JSONValue, key: String) -> URLRequest {
        var request = URLRequest(url: configuration.baseURL.appending(path: "responses"), timeoutInterval: configuration.idleTimeout)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "content-type")
        request.setValue("Bearer \(key)", forHTTPHeaderField: "authorization")
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        request.httpBody = try? encoder.encode(body)
        return request
    }

    /// One step back per rejected field, each at most once per instance, matched on the field
    /// the 400 names (the message plus its `param`): explicit cache breakpoints (models before
    /// GPT-5.6), `reasoning` (a model without it), the json_schema format (a schema the strict
    /// decoder won't take). An unrelated 400 surfaces.
    private func fallBack(_ request: ChatRequest, after failure: AttemptFailure) -> Bool {
        guard failure.status == 400 else { return false }
        let message = failure.message.lowercased()
        return fallbacks.withLock { state in
            if !state.noCacheBreakpoints, message.contains("prompt_cache_breakpoint") {
                state.noCacheBreakpoints = true
                return true
            }
            if !state.noReasoning, message.contains("reasoning") {
                state.noReasoning = true
                return true
            }
            if request.jsonSchema != nil, !state.promptedJSON,
               message.contains("schema") || message.contains("text.format") || message.contains("json_schema") {
                state.promptedJSON = true
                return true
            }
            return false
        }
    }
}
