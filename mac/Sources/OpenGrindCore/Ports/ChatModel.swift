import Foundation

/// A streaming chat model. OpenGrindLLM implements it for the Claude Messages API, Gemini's
/// generateContent, OpenAI's Responses API and OpenAI-compatible servers; tests use scripted
/// fakes. The request type is shaped after the Messages API because that is the primary
/// provider; other clients map what they can and ignore the rest.
public protocol ChatModel: Sendable {
    /// Short name for logs, e.g. "anthropic" or "local-mlx".
    var providerName: String { get }
    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error>
    /// Whether `model` on this provider can be sent `.image` blocks. False unless a client
    /// knows better: a picture sent to a text-only model is a 400, and a local server's model
    /// may be anything.
    func acceptsImages(model: String) -> Bool
}

extension ChatModel {
    public func acceptsImages(model: String) -> Bool { false }

    /// Collects a whole response. For non-latency-critical calls (thinker, report).
    ///
    /// - Throws: `CancellationError` if the calling task is cancelled (a cancelled stream ends
    ///   without an error, which would otherwise read as `noCompletion`), or the stream's error.
    public func complete(_ request: ChatRequest) async throws -> ChatCompletion {
        var final: ChatCompletion?
        for try await event in stream(request) {
            if case .completed(let c) = event { final = c }
        }
        try Task.checkCancellation()
        guard let final else { throw ChatModelError.noCompletion }
        return final
    }
}

public struct ChatRequest: Sendable, Hashable {
    public var model: String
    /// Frozen system prompt blocks. Keep byte-identical across a session so the cache holds.
    public var system: [SystemBlock]
    public var messages: [ChatMessage]
    public var maxTokens: Int
    public var thinking: ThinkingMode
    public var effort: Effort?
    /// JSON schema for structured output (`output_config.format`). Nil for free text.
    public var jsonSchema: JSONValue?
    public var stopSequences: [String]
    /// Which role this call plays; used for logging and latency accounting.
    public var purpose: Purpose

    public init(
        model: String, system: [SystemBlock], messages: [ChatMessage], maxTokens: Int,
        thinking: ThinkingMode = .providerDefault, effort: Effort? = nil, jsonSchema: JSONValue? = nil,
        stopSequences: [String] = [], purpose: Purpose
    ) {
        self.model = model; self.system = system; self.messages = messages; self.maxTokens = maxTokens
        self.thinking = thinking; self.effort = effort; self.jsonSchema = jsonSchema
        self.stopSequences = stopSequences; self.purpose = purpose
    }

    /// `sketch` was the teacher's sketch call, removed with the older drawing path (last note); it stays so saved
    /// sessions' model-call events that name it still read.
    /// `assistant` is the Codebase room's assistant.
    /// `boardRepair` is the one short call that mends a board tag the page would refuse; `drawer` the drawer's
    /// call, for a figure in words; `lessonNote` the notes fallback's, a lesson's line for a reply that wrote none.
    public enum Purpose: String, Sendable, Codable {
        case talker, thinker, report, simulatedCandidate, warmup, sketch, other, assistant, boardRepair, drawer, lessonNote
    }

    /// Whether any message carries an `.image` block.
    public var hasImages: Bool {
        messages.contains { $0.content.contains { if case .image = $0 { true } else { false } } }
    }

    /// The request with every `.image` block replaced by a text block saying `placeholder`, for
    /// a model that can't see pictures but inherits a history that has some (the room switched
    /// to it mid-interview). Deterministic, so the new model's own prompt cache still matches
    /// from one request to the next.
    public func replacingImages(with placeholder: String) -> ChatRequest {
        guard hasImages else { return self }
        var copy = self
        for m in copy.messages.indices {
            copy.messages[m].content = copy.messages[m].content.map {
                if case .image = $0 { .text(placeholder) } else { $0 }
            }
        }
        return copy
    }
}

public struct SystemBlock: Sendable, Hashable {
    public var text: String
    /// Put a prompt-cache breakpoint after this block.
    public var cache: Bool
    public init(_ text: String, cache: Bool = false) { self.text = text; self.cache = cache }
}

public struct ChatMessage: Sendable, Hashable {
    public enum Role: String, Sendable, Hashable { case user, assistant, system }
    public var role: Role
    public var content: [ContentBlock]
    /// Only for `.system` messages: render for this turn only (Claude `clear_at: next_user_message`).
    public var turnScoped: Bool
    /// Put a prompt-cache breakpoint on the last block of this message.
    public var cacheBreakpoint: Bool

    public init(role: Role, content: [ContentBlock], turnScoped: Bool = false, cacheBreakpoint: Bool = false) {
        self.role = role; self.content = content; self.turnScoped = turnScoped; self.cacheBreakpoint = cacheBreakpoint
    }
    public static func user(_ text: String) -> ChatMessage { ChatMessage(role: .user, content: [.text(text)]) }
    public static func assistant(_ text: String) -> ChatMessage { ChatMessage(role: .assistant, content: [.text(text)]) }
    public static func system(_ text: String, turnScoped: Bool = false) -> ChatMessage {
        ChatMessage(role: .system, content: [.text(text)], turnScoped: turnScoped)
    }

    public var text: String {
        content.compactMap { if case .text(let t) = $0 { return t } else { return nil } }.joined()
    }
}

public enum ContentBlock: Sendable, Hashable {
    case text(String)
    /// A provider-native block replayed verbatim (e.g. a Claude thinking block). Clients that
    /// don't understand it drop it.
    case raw(JSONValue)
    /// A picture (the candidate's whiteboard), PNG or JPEG bytes. Clients for models that can't
    /// see images never receive one: the engine checks `ChatModel.acceptsImages` first.
    case image(Data, mediaType: String)
}

public enum ThinkingMode: Sendable, Hashable {
    /// Whatever the model does when the field is omitted.
    case providerDefault
    /// Explicitly off. Claude Haiku 5.5 accepts this at effort `high` or lower.
    case disabled
    /// Adaptive thinking.
    case adaptive
}

public enum Effort: String, Sendable, Hashable, Codable { case low, medium, high, xhigh, max }

public enum ChatEvent: Sendable {
    /// First byte of the response body arrived (connection + model queueing done).
    case firstByte(latency: TimeInterval)
    /// Visible text, as it streams.
    case textDelta(String)
    case completed(ChatCompletion)
}

public struct ChatCompletion: Sendable {
    public var text: String
    public var stopReason: StopReason
    public var usage: Usage
    /// Provider-native assistant content blocks, for verbatim replay in later requests
    /// (Claude requires thinking blocks to be sent back unchanged).
    public var rawContent: [JSONValue]
    public var timeToFirstToken: TimeInterval?
    public var totalTime: TimeInterval
    public var model: String

    public init(
        text: String, stopReason: StopReason, usage: Usage, rawContent: [JSONValue] = [],
        timeToFirstToken: TimeInterval? = nil, totalTime: TimeInterval, model: String
    ) {
        self.text = text; self.stopReason = stopReason; self.usage = usage; self.rawContent = rawContent
        self.timeToFirstToken = timeToFirstToken; self.totalTime = totalTime; self.model = model
    }

    public enum StopReason: String, Sendable, Codable { case endTurn, maxTokens, stopSequence, refusal, cancelled, other }
}

public struct Usage: Sendable, Codable, Hashable {
    public var inputTokens: Int
    public var outputTokens: Int
    public var cacheReadTokens: Int
    public var cacheWriteTokens: Int
    public init(inputTokens: Int = 0, outputTokens: Int = 0, cacheReadTokens: Int = 0, cacheWriteTokens: Int = 0) {
        self.inputTokens = inputTokens; self.outputTokens = outputTokens
        self.cacheReadTokens = cacheReadTokens; self.cacheWriteTokens = cacheWriteTokens
    }
    public static func + (a: Usage, b: Usage) -> Usage {
        Usage(inputTokens: a.inputTokens + b.inputTokens, outputTokens: a.outputTokens + b.outputTokens,
              cacheReadTokens: a.cacheReadTokens + b.cacheReadTokens, cacheWriteTokens: a.cacheWriteTokens + b.cacheWriteTokens)
    }
}

/// Why a model call failed. `localizedDescription` is a sentence a person can act on.
public enum ChatModelError: Error, Sendable, Equatable {
    /// The response ended without a completed message.
    case noCompletion
    case missingAPIKey
    /// An error status from the server (or an error event inside a stream), with the
    /// provider's error type when it sent one and its message.
    case http(status: Int, type: String?, message: String)
    /// Refused locally before sending: the request asks for something the model can't do.
    case unsupportedFeature(String)
    /// The response arrived but couldn't be parsed.
    case decoding(String)
    /// The connection failed or the stream was cut short.
    case transport(String)
}

extension ChatModelError: LocalizedError {
    /// Says what happened and what to do, then the server's own words. The provider isn't
    /// part of the error, so the wording names Claude only for what only Claude sends (HTTP
    /// 529, `overloaded_error`); the rest reads right for a local server too.
    public var errorDescription: String? {
        switch self {
        case .noCompletion:
            "The model's answer ended before it was complete."
        case .missingAPIKey:
            "No API key is set for this model's provider. Add it in Settings → Keys."
        case .http(let status, let type, let message):
            Self.describeHTTP(status: status, type: type, message: message)
        case .unsupportedFeature(let detail):
            "The model doesn't support this request: \(detail)"
        case .decoding(let detail):
            "The model's answer couldn't be read: \(detail)"
        case .transport(let detail):
            "Couldn't reach the model: \(detail)"
        }
    }

    private static func describeHTTP(status: Int, type: String?, message: String) -> String {
        let detail = "HTTP \(status)\(type.map { " \($0)" } ?? ""): \(message)"
        switch (status, type) {
        case (529, _), (_, "overloaded_error"):
            return "Claude is overloaded right now (\(detail)). Try again in a minute."
        case (401, _), (_, "authentication_error"):
            return "The API key was rejected (\(detail)). Check the key in Settings."
        case (403, _), (_, "permission_error"):
            return "The API key isn't allowed to do this (\(detail)). Check the key's permissions."
        case (402, _), (_, "billing_error"):
            return "The API account has a billing problem (\(detail))."
        case (429, _), (_, "rate_limit_error"):
            return "Too many requests: the rate limit was hit (\(detail)). Wait a moment and try again."
        case (404, _) where message.localizedCaseInsensitiveContains("thread died"):
            // mlx_lm.server's answer to every request once its generation thread has crashed
            // (a Metal out-of-memory error, 30 Oct). Not a missing model.
            return "The local model server has stopped generating (\(detail)). Restart it."
        case (404, _), (_, "not_found_error"):
            return "The model or endpoint wasn't found (\(detail)). Check the model name and server URL in Settings."
        case (413, _), (_, "request_too_large"):
            return "The request was too large for the model (\(detail))."
        case (400, _), (422, _), (_, "invalid_request_error"):
            return "The model rejected the request (\(detail))."
        case (500..<600, _), (_, "api_error"):
            return "The model's server had an error (\(detail)). Try again."
        default:
            return "The model's server answered \(detail)."
        }
    }
}
