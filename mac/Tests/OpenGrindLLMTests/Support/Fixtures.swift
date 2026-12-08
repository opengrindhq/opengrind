import Foundation
import OpenGrindCore
@testable import OpenGrindLLM

/// Builders for Messages API event streams in the documented SSE format.
enum ClaudeSSE {
    static func event(_ name: String, _ json: String) -> String { "event: \(name)\ndata: \(json)\n\n" }

    static func quoted(_ s: String) -> String { JSONValue.string(s).compactText }

    static func messageStart(model: String = "claude-haiku-5-5", input: Int = 12, cacheRead: Int = 0, cacheWrite: Int = 0) -> String {
        event("message_start", """
        {"type":"message_start","message":{"id":"msg_01","type":"message","role":"assistant","model":"\(model)",\
        "content":[],"stop_reason":null,"stop_sequence":null,"usage":{"input_tokens":\(input),\
        "cache_creation_input_tokens":\(cacheWrite),"cache_read_input_tokens":\(cacheRead),"output_tokens":1}}}
        """)
    }

    static func textBlock(index: Int, _ pieces: [String]) -> String {
        var s = event("content_block_start", #"{"type":"content_block_start","index":\#(index),"content_block":{"type":"text","text":""}}"#)
        for piece in pieces {
            s += event("content_block_delta",
                       #"{"type":"content_block_delta","index":\#(index),"delta":{"type":"text_delta","text":\#(quoted(piece))}}"#)
        }
        return s + event("content_block_stop", #"{"type":"content_block_stop","index":\#(index)}"#)
    }

    static func thinkingBlock(index: Int, thinking: [String], signature: [String]) -> String {
        var s = event("content_block_start",
                      #"{"type":"content_block_start","index":\#(index),"content_block":{"type":"thinking","thinking":"","signature":""}}"#)
        for piece in thinking {
            s += event("content_block_delta",
                       #"{"type":"content_block_delta","index":\#(index),"delta":{"type":"thinking_delta","thinking":\#(quoted(piece))}}"#)
        }
        for piece in signature {
            s += event("content_block_delta",
                       #"{"type":"content_block_delta","index":\#(index),"delta":{"type":"signature_delta","signature":\#(quoted(piece))}}"#)
        }
        return s + event("content_block_stop", #"{"type":"content_block_stop","index":\#(index)}"#)
    }

    static func redactedBlock(index: Int, data: String) -> String {
        event("content_block_start",
              #"{"type":"content_block_start","index":\#(index),"content_block":{"type":"redacted_thinking","data":\#(quoted(data))}}"#)
            + event("content_block_stop", #"{"type":"content_block_stop","index":\#(index)}"#)
    }

    static func messageEnd(stopReason: String = "end_turn", output: Int = 9) -> String {
        event("message_delta",
              #"{"type":"message_delta","delta":{"stop_reason":"\#(stopReason)","stop_sequence":null},"usage":{"output_tokens":\#(output)}}"#)
            + event("message_stop", #"{"type":"message_stop"}"#)
    }

    static let ping = event("ping", #"{"type": "ping"}"#)

    static func error(_ type: String, _ message: String) -> String {
        event("error", #"{"type":"error","error":{"type":"\#(type)","message":\#(quoted(message))}}"#)
    }

    static func errorBody(_ type: String, _ message: String) -> String {
        #"{"type":"error","error":{"type":"\#(type)","message":\#(quoted(message))},"request_id":"req_01"}"#
    }

    /// A complete plain-text response.
    static func reply(_ pieces: [String], stopReason: String = "end_turn") -> String {
        messageStart() + textBlock(index: 0, pieces) + messageEnd(stopReason: stopReason)
    }
}

/// Everything a stream produced.
struct Collected {
    var events: [ChatEvent] = []
    var deltas: [String] = []
    var completion: ChatCompletion?
    var firstByteLatency: TimeInterval?

    var firstByteCameFirst: Bool {
        guard case .firstByte = events.first else { return false }
        return true
    }
}

func collect(_ stream: AsyncThrowingStream<ChatEvent, Error>) async throws -> Collected {
    var out = Collected()
    for try await event in stream {
        out.events.append(event)
        switch event {
        case .firstByte(let latency): out.firstByteLatency = latency
        case .textDelta(let text): out.deltas.append(text)
        case .completed(let completion): out.completion = completion
        }
    }
    return out
}

/// Collects what a stream produced before it failed, and the error.
func collectUntilError(_ stream: AsyncThrowingStream<ChatEvent, Error>) async -> (Collected, Error?) {
    var out = Collected()
    do {
        for try await event in stream {
            out.events.append(event)
            if case .textDelta(let text) = event { out.deltas.append(text) }
            if case .completed(let completion) = event { out.completion = completion }
        }
        return (out, nil)
    } catch {
        return (out, error)
    }
}

extension ChatRequest {
    static func talker(
        model: String = "claude-haiku-5-5", messages: [ChatMessage] = [.user("Can I assume the array is sorted?")],
        thinking: ThinkingMode = .disabled, effort: Effort? = .low
    ) -> ChatRequest {
        ChatRequest(
            model: model,
            system: [SystemBlock("You are Sam, a calm interviewer.", cache: true)],
            messages: messages, maxTokens: 250, thinking: thinking, effort: effort, purpose: .talker)
    }
}

func anthropicClient(_ server: MockServer, retry: RetryPolicy = .none, mode: SystemMessageMode = .native) -> AnthropicClient {
    AnthropicClient(
        configuration: .init(apiKey: { "sk-test" }, baseURL: server.baseURL, idleTimeout: 5, retryPolicy: retry,
                             initialSystemMessageMode: mode),
        transport: server.transport)
}

/// Fast retries for tests.
let quickRetry = RetryPolicy(maxRetries: 2, initialBackoff: 0.001, maxBackoff: 0.005, maxRetryAfter: 0.5)

/// Chunk sizes that split lines, events, multi-byte characters and CRLF pairs.
let awkwardSizes = [1, 7, 3, 64, 2, 13, 5, 1, 1, 29]
