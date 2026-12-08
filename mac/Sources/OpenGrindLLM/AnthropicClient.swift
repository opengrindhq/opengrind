import Foundation
import OpenGrindCore
import Synchronization

/// `ChatModel` for the Claude Messages API: SSE streaming, prompt caching, mid-conversation
/// system messages with a fallback, structured output, retries, cache priming and
/// connection warm-up. The wire format is documented in docs/mac/modules/llm.md.
public final class AnthropicClient: ChatModel {
    public struct Configuration: Sendable {
        /// Returns the API key. Called once per request, so a key changed in the Keychain
        /// takes effect without rebuilding the client.
        public var apiKey: @Sendable () async throws -> String
        public var baseURL: URL
        /// Sent as `anthropic-version`.
        public var apiVersion: String
        /// Longest silence allowed between bytes of a response (`URLRequest.timeoutInterval`).
        /// The API sends `ping` events while a model thinks, so this bounds a stall, not a
        /// long answer.
        public var idleTimeout: TimeInterval
        public var retryPolicy: RetryPolicy
        /// Where mid-conversation system messages start. The client moves further along
        /// `SystemMessageMode` by itself when the API rejects the current shape.
        public var initialSystemMessageMode: SystemMessageMode
        /// Sent on every request besides the client's own headers (the plan's server asks for
        /// `OpenGrind-Client` and `OpenGrind-Role`). Never overrides a header the client sets.
        public var extraHeaders: [String: String]

        public init(
            apiKey: @escaping @Sendable () async throws -> String,
            baseURL: URL = URL(string: "https://api.anthropic.com")!,
            apiVersion: String = AnthropicClient.defaultAPIVersion,
            idleTimeout: TimeInterval = 60,
            retryPolicy: RetryPolicy = .standard,
            initialSystemMessageMode: SystemMessageMode = .native,
            extraHeaders: [String: String] = [:]
        ) {
            self.apiKey = apiKey; self.baseURL = baseURL; self.apiVersion = apiVersion
            self.idleTimeout = idleTimeout; self.retryPolicy = retryPolicy
            self.initialSystemMessageMode = initialSystemMessageMode
            self.extraHeaders = extraHeaders
        }
    }

    /// The API version this client's wire format was written against.
    public static let defaultAPIVersion = "2026-10-21"

    public let providerName: String
    public let configuration: Configuration
    private let transport: HTTPTransport
    private let mode: Mutex<SystemMessageMode>

    public init(configuration: Configuration, transport: HTTPTransport = .shared, providerName: String = "anthropic") {
        self.configuration = configuration
        self.transport = transport
        self.providerName = providerName
        self.mode = Mutex(configuration.initialSystemMessageMode)
    }

    /// How this instance currently sends system messages. Moves forward (never back) when
    /// the API rejects the native form; worth logging once per session.
    public var systemMessageMode: SystemMessageMode { mode.withLock { $0 } }

    /// Every Claude model takes pictures; only the ones the profile table knows are promised.
    public static func acceptsImages(model: String) -> Bool { AnthropicModelProfile.known[model] != nil }
    public func acceptsImages(model: String) -> Bool { Self.acceptsImages(model: model) }

    // MARK: - Streaming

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
            // Ending the consumer (break, cancel, drop) cancels the task, whose HTTP stream
            // cancels the URLSession task: the request stops within one callback.
            continuation.onTermination = { _ in task.cancel() }
        }
    }

    private func run(_ request: ChatRequest, _ continuation: AsyncThrowingStream<ChatEvent, Error>.Continuation) async throws {
        let clock = Stopwatch()
        let key = try await apiKey()
        var firstByteSent = false
        var timeToFirstToken: TimeInterval?

        try await withRetries(policy: configuration.retryPolicy, family: ProviderFamily(providerName: providerName), recover: { self.escalate(request, after: $0) }) {
            let rendered = try AnthropicWire.render(request, mode: mode.withLock { $0 }, shape: .streaming)
            var parser = SSEParser()
            var accumulator = AnthropicStreamAccumulator()
            var status = 0
            var errorBody = Data()
            var retryAfter: TimeInterval?

            func consume(_ events: [SSEParser.Event]) throws {
                for event in events {
                    do {
                        if let text = try accumulator.handle(event) {
                            if timeToFirstToken == nil { timeToFirstToken = clock.elapsed }
                            continuation.yield(.textDelta(text))
                        }
                    } catch let error as AnthropicStreamAccumulator.StreamError {
                        throw AttemptFailure(
                            kind: .http(status: Self.status(forErrorType: error.type), type: error.type,
                                        message: error.message, retryAfter: nil),
                            beforeOutput: timeToFirstToken == nil)
                    }
                }
            }

            do {
                for try await chunk in transport.stream(makeRequest(rendered, key: key)) {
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
            // A cancelled consumer ends the HTTP stream quietly; don't mistake that for a
            // truncated response worth retrying.
            try Task.checkCancellation()

            guard (200..<300).contains(status) else {
                throw Self.httpFailure(status: status, body: errorBody, retryAfter: retryAfter)
            }
            try consume(parser.finish())
            guard accumulator.finished || accumulator.stopReason != nil else {
                throw AttemptFailure(kind: .transport("stream ended before message_stop"), beforeOutput: timeToFirstToken == nil)
            }
            continuation.yield(.completed(ChatCompletion(
                text: accumulator.text, stopReason: accumulator.stopReason ?? .other, usage: accumulator.usage,
                rawContent: accumulator.content, timeToFirstToken: timeToFirstToken, totalTime: clock.elapsed,
                model: accumulator.model ?? request.model)))
        }
    }

    // MARK: - Cache priming and warm-up

    /// Writes the prompt cache for `request`'s prefix before it is needed, so the first
    /// real talker turn reads it instead of paying the cold prefill.
    ///
    /// Sends the request without streaming and with `max_tokens: 0`, which runs prefill and
    /// returns no output (the documented pre-warm). Keep `thinking` and `effort` the same as
    /// the real traffic: both are part of what the cache matches. Structured output is
    /// dropped because `max_tokens: 0` rejects it. Put the breakpoint on the last block the
    /// real requests share (normally the system prompt), not on a placeholder user turn.
    ///
    /// - Returns: The usage of the priming call; `cacheWriteTokens` shows what was written.
    @discardableResult
    public func primeCache(_ request: ChatRequest) async throws -> Usage {
        let key = try await apiKey()
        var maxTokens = 0
        return try await withRetries(policy: configuration.retryPolicy, family: ProviderFamily(providerName: providerName), recover: { failure in
            if self.escalate(request, after: failure) { return true }
            // `max_tokens: 0` is documented, but if some deployment refuses it, the older
            // workaround (one output token) still writes the cache.
            if maxTokens == 0, failure.status == 400, failure.message.contains("max_tokens") {
                maxTokens = 1
                return true
            }
            return false
        }) {
            let rendered = try AnthropicWire.render(request, mode: mode.withLock { $0 }, shape: .primeCache(maxTokens: maxTokens))
            let (response, body) = try await send(makeRequest(rendered, key: key))
            guard (200..<300).contains(response.statusCode) else {
                throw Self.httpFailure(status: response.statusCode, body: body, retryAfter: RetryPolicy.retryAfter(from: response))
            }
            guard let usage = try? JSONValue.parse(String(decoding: body, as: UTF8.self))["usage"] else {
                throw ChatModelError.decoding("cache priming response has no usage")
            }
            return Usage(
                inputTokens: Int(usage["input_tokens"]?.intValue ?? 0),
                outputTokens: Int(usage["output_tokens"]?.intValue ?? 0),
                cacheReadTokens: Int(usage["cache_read_input_tokens"]?.intValue ?? 0),
                cacheWriteTokens: Int(usage["cache_creation_input_tokens"]?.intValue ?? 0))
        }
    }

    /// Opens the TLS + HTTP/2 connection to the API host ahead of the first real request by
    /// listing one model (free, no tokens). The response is ignored; the connection stays in
    /// the shared session's pool for the talker to reuse.
    ///
    /// - Returns: How long the round trip took, or nil if it failed (offline, bad key).
    ///   Useful as a network baseline for latency logs.
    @discardableResult
    public func warmUp() async -> TimeInterval? {
        let clock = Stopwatch()
        var components = URLComponents(url: endpoint("v1/models"), resolvingAgainstBaseURL: false)
        components?.queryItems = [URLQueryItem(name: "limit", value: "1")]
        guard let url = components?.url else { return nil }
        var request = URLRequest(url: url, timeoutInterval: configuration.idleTimeout)
        request.httpMethod = "GET"
        request.setValue(configuration.apiVersion, forHTTPHeaderField: "anthropic-version")
        if let key = try? await apiKey() { request.setValue(key, forHTTPHeaderField: "x-api-key") }
        guard (try? await transport.send(request)) != nil else { return nil }
        return clock.elapsed
    }

    // MARK: - Helpers

    private func apiKey() async throws -> String {
        let key = try? await configuration.apiKey()
        guard let key, !key.isEmpty else { throw ChatModelError.missingAPIKey }
        return key
    }

    private func endpoint(_ path: String) -> URL { configuration.baseURL.appending(path: path) }

    private func makeRequest(_ rendered: AnthropicWire.Rendered, key: String) -> URLRequest {
        var request = URLRequest(url: endpoint("v1/messages"), timeoutInterval: configuration.idleTimeout)
        request.httpMethod = "POST"
        request.setValue("application/json", forHTTPHeaderField: "content-type")
        request.setValue(key, forHTTPHeaderField: "x-api-key")
        request.setValue(configuration.apiVersion, forHTTPHeaderField: "anthropic-version")
        for (name, value) in configuration.extraHeaders where request.value(forHTTPHeaderField: name) == nil {
            request.setValue(value, forHTTPHeaderField: name)
        }
        if !rendered.betas.isEmpty {
            request.setValue(rendered.betas.joined(separator: ","), forHTTPHeaderField: "anthropic-beta")
        }
        request.httpBody = rendered.data
        return request
    }

    private func send(_ request: URLRequest) async throws -> (HTTPURLResponse, Data) {
        do {
            return try await transport.send(request)
        } catch {
            if error.isCancellation || Task.isCancelled { throw CancellationError() }
            throw AttemptFailure(kind: .transport(error.localizedDescription), beforeOutput: true)
        }
    }

    /// Moves to a more conservative system-message shape when a 400 says the current one
    /// isn't supported. Returns true if the request should be repeated in the new shape.
    private func escalate(_ request: ChatRequest, after failure: AttemptFailure) -> Bool {
        guard failure.status == 400 else { return false }
        let message = failure.message.lowercased()
        let hasSystem = request.messages.contains { $0.role == .system }
        let hasTurnScoped = request.messages.contains { $0.role == .system && $0.turnScoped }

        let target: SystemMessageMode
        if hasSystem, message.contains("system"), message.contains("role") {
            // e.g. "role 'system' is not supported on this model"
            target = .foldAll
        } else if hasTurnScoped, message.contains("clear_at") || message.contains(AnthropicWire.clearAtBeta) {
            // e.g. "Unexpected value(s) `mid-conversation-system-clear-at-2026-08-21` for the
            // `anthropic-beta` header." when the beta isn't enabled for the organization.
            target = .foldTurnScoped
        } else {
            return false
        }
        return mode.withLock { current in
            guard current < target else { return false }
            current = target
            return true
        }
    }

    /// The HTTP status matching an error type, for errors that arrive inside a 200 stream.
    static func status(forErrorType type: String?) -> Int {
        switch type {
        case "invalid_request_error": 400
        case "authentication_error": 401
        case "billing_error": 402
        case "permission_error": 403
        case "not_found_error": 404
        case "request_too_large": 413
        case "rate_limit_error": 429
        case "overloaded_error": 529
        default: 500
        }
    }

    /// Maps an error response (`{"type":"error","error":{"type","message"}}`) to a failure.
    static func httpFailure(status: Int, body: Data, retryAfter: TimeInterval?) -> AttemptFailure {
        let text = String(decoding: body, as: UTF8.self)
        let json = try? JSONValue.parse(text)
        // The plan's server sends `{error: {code, message}}` with no type: its code stands in.
        let type = json?["error"]?["type"]?.stringValue ?? json?["error"]?["code"]?.stringValue
        var message = json?["error"]?["message"]?.stringValue
            ?? (text.isEmpty ? HTTPURLResponse.localizedString(forStatusCode: status) : String(text.prefix(500)))
        // The monthly spend cap is a `rate_limit_error` 429 like any rate limit; only
        // `details.error_code` tells it apart, and retrying it fails until next month.
        if let code = json?["error"]?["details"]?["error_code"]?.stringValue, !message.contains(code) {
            message += " (\(code))"
        }
        return AttemptFailure(kind: .http(status: status, type: type, message: message, retryAfter: retryAfter), beforeOutput: true)
    }
}
