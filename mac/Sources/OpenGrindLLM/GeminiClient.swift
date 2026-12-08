import Foundation
import OpenGrindCore
import Synchronization

/// `ChatModel` for the Gemini API (`models/{model}:streamGenerateContent?alt=sse`) with an AI
/// Studio key. System messages are folded into user turns, caching is Gemini's implicit
/// prefix cache, structured output is `responseJsonSchema`, thinking is `thinkingLevel` (or a
/// budget on 2.5). Reasons and unverified points: docs/mac/modules/llm.md § Gemini.
public final class GeminiClient: ChatModel {
    public struct Configuration: Sendable {
        /// Called once per request; the factory passes the key it read at session start.
        public var apiKey: @Sendable () async throws -> String
        public var baseURL: URL
        /// Longest silence between bytes of a response.
        public var idleTimeout: TimeInterval
        public var retryPolicy: RetryPolicy
        /// The model's output limit, when known: requests asking for more are capped to it
        /// rather than refused (4 Argon's streaming limit is 65,536).
        public var maxOutputTokens: Int?
        /// Sent on every request besides the client's own headers (the plan's server asks for
        /// `OpenGrind-Client` and `OpenGrind-Role`). Never overrides a header the client sets.
        public var extraHeaders: [String: String]

        public init(
            apiKey: @escaping @Sendable () async throws -> String,
            baseURL: URL = URL(string: "https://generativelanguage.googleapis.com")!,
            idleTimeout: TimeInterval = 60, retryPolicy: RetryPolicy = .standard, maxOutputTokens: Int? = nil,
            extraHeaders: [String: String] = [:]
        ) {
            self.apiKey = apiKey; self.baseURL = baseURL; self.idleTimeout = idleTimeout
            self.retryPolicy = retryPolicy; self.maxOutputTokens = maxOutputTokens
            self.extraHeaders = extraHeaders
        }
    }

    public let providerName: String
    public let configuration: Configuration
    private let transport: HTTPTransport
    private let fallbacks = Mutex(GeminiWire.Fallbacks())

    public init(configuration: Configuration, transport: HTTPTransport = .shared, providerName: String = "gemini") {
        self.configuration = configuration
        self.transport = transport
        self.providerName = providerName
    }

    /// Gemini models are multimodal; only the ones the profile table knows are promised.
    public static func acceptsImages(model: String) -> Bool { GeminiModelProfile.known[GeminiWire.modelPath(model)] != nil }
    public func acceptsImages(model: String) -> Bool { Self.acceptsImages(model: model) }

    /// True once the API has rejected `responseJsonSchema` and the schema travels in the prompt.
    public var usesPromptedJSON: Bool { fallbacks.withLock { $0.promptedJSON } }
    /// True once the API has rejected `thinkingConfig` and it is no longer sent.
    public var sendsThinkingConfig: Bool { fallbacks.withLock { !$0.noThinkingConfig } }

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
            let body = GeminiWire.render(request, fallbacks: fallbacks.withLock { $0 }, maxOutputTokens: configuration.maxOutputTokens)
            var parser = SSEParser()
            var accumulator = GeminiWire.Accumulator()
            var status = 0
            var errorBody = Data()
            var retryAfter: TimeInterval?

            func consume(_ events: [SSEParser.Event]) throws {
                for event in events {
                    guard let json = try? JSONValue.parse(event.data) else {
                        throw ChatModelError.decoding("unparseable stream chunk: \(event.data.prefix(200))")
                    }
                    if json["error"] != nil {
                        var failure = GeminiWire.failure(status: 200, body: Data(event.data.utf8), retryAfter: nil)
                        failure.beforeOutput = timeToFirstToken == nil
                        throw failure
                    }
                    let text = accumulator.handle(json)
                    if !text.isEmpty {
                        if timeToFirstToken == nil { timeToFirstToken = clock.elapsed }
                        continuation.yield(.textDelta(text))
                    }
                }
            }

            do {
                for try await chunk in transport.stream(try makeRequest(body: body, model: request.model, key: key)) {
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
                throw GeminiWire.failure(status: status, body: errorBody, retryAfter: retryAfter)
            }
            try consume(parser.finish())
            // The stream has no end marker of its own: the last chunk carries the finish reason.
            guard accumulator.finished else {
                throw AttemptFailure(kind: .transport("stream ended without a finish reason"), beforeOutput: timeToFirstToken == nil)
            }
            var text = accumulator.text
            if request.jsonSchema != nil, let object = StructuredReply.firstJSONObject(in: text) { text = object }
            continuation.yield(.completed(ChatCompletion(
                text: text, stopReason: accumulator.stopReason, usage: accumulator.usage,
                rawContent: text.isEmpty ? [] : [["type": "text", "text": .string(text)]],
                timeToFirstToken: timeToFirstToken, totalTime: clock.elapsed, model: request.model)))
        }
    }

    // MARK: - Warm-up

    /// Opens the connection ahead of the first request by listing one model (free). Nil if it
    /// failed.
    @discardableResult
    public func warmUp() async -> TimeInterval? {
        let clock = Stopwatch()
        var components = URLComponents(url: configuration.baseURL.appending(path: "v1beta/models"), resolvingAgainstBaseURL: false)
        components?.queryItems = [URLQueryItem(name: "pageSize", value: "1")]
        guard let url = components?.url else { return nil }
        var request = URLRequest(url: url, timeoutInterval: configuration.idleTimeout)
        request.httpMethod = "GET"
        if let key = try? await apiKey() { request.setValue(key, forHTTPHeaderField: "x-goog-api-key") }
        guard (try? await transport.send(request)) != nil else { return nil }
        return clock.elapsed
    }

    // MARK: - Helpers

    private func apiKey() async throws -> String {
        let key = try? await configuration.apiKey()
        guard let key, !key.isEmpty else { throw ChatModelError.missingAPIKey }
        return key
    }

    private func makeRequest(body: JSONValue, model: String, key: String) throws -> URLRequest {
        let path = "v1beta/models/\(GeminiWire.modelPath(model)):streamGenerateContent"
        var components = URLComponents(url: configuration.baseURL.appending(path: path), resolvingAgainstBaseURL: false)
        components?.queryItems = [URLQueryItem(name: "alt", value: "sse")]
        guard let url = components?.url else { throw ChatModelError.unsupportedFeature("model id \"\(model)\" can't be put in a URL") }
        var request = URLRequest(url: url, timeoutInterval: configuration.idleTimeout)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "content-type")
        request.setValue(key, forHTTPHeaderField: "x-goog-api-key")
        for (name, value) in configuration.extraHeaders where request.value(forHTTPHeaderField: name) == nil {
            request.setValue(value, forHTTPHeaderField: name)
        }
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        request.httpBody = try? encoder.encode(body)
        return request
    }

    /// One step back per kind of 400, each at most once per instance: a rejected schema moves
    /// it into the prompt, a rejected thinking setting stops it being sent. Matched on the
    /// field names the error mentions; an unrelated 400 surfaces.
    private func fallBack(_ request: ChatRequest, after failure: AttemptFailure) -> Bool {
        guard failure.status == 400 else { return false }
        let message = failure.message.lowercased()
        return fallbacks.withLock { state in
            if request.jsonSchema != nil, !state.promptedJSON,
               message.contains("schema") || message.contains("response_mime_type") || message.contains("responsemimetype") {
                state.promptedJSON = true
                return true
            }
            if !state.noThinkingConfig, message.contains("thinking"), GeminiWire.thinkingConfig(request) != nil {
                state.noThinkingConfig = true
                return true
            }
            return false
        }
    }
}
