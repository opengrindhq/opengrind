import Foundation
import OpenGrindCore

/// Folds Messages API stream events into text deltas, usage, the stop reason and the
/// assistant content blocks, reassembled exactly as a non-streaming response would have
/// returned them, so they can be replayed verbatim.
struct AnthropicStreamAccumulator {
    /// A mid-stream `error` event.
    struct StreamError: Error {
        var type: String?
        var message: String
    }

    private(set) var usage = Usage()
    private(set) var stopReason: ChatCompletion.StopReason?
    private(set) var model: String?
    private(set) var finished = false
    private var blocks: [Int: BlockBuilder] = [:]

    /// Handles one SSE event and returns the visible text it added (if any).
    mutating func handle(_ event: SSEParser.Event) throws -> String? {
        let payload: JSONValue
        do {
            payload = try JSONValue.parse(event.data)
        } catch {
            throw ChatModelError.decoding("unparseable stream event \(event.name ?? "?"): \(event.data.prefix(200))")
        }
        switch payload["type"]?.stringValue ?? event.name {
        case "message_start":
            let message = payload["message"]
            model = message?["model"]?.stringValue
            if let u = message?["usage"] { mergeUsage(u) }
        case "content_block_start":
            guard let index = payload["index"]?.intValue, let block = payload["content_block"]?.objectValue else {
                throw ChatModelError.decoding("content_block_start without index or block")
            }
            let builder = BlockBuilder(start: block)
            blocks[Int(index)] = builder
            // A text block may open with text already in it.
            if let text = builder.text, !text.isEmpty { return text }
        case "content_block_delta":
            guard let index = payload["index"]?.intValue, let delta = payload["delta"] else {
                throw ChatModelError.decoding("content_block_delta without index or delta")
            }
            return blocks[Int(index)]?.apply(delta)
        case "message_delta":
            if let reason = payload["delta"]?["stop_reason"]?.stringValue { stopReason = Self.stopReason(reason) }
            if let u = payload["usage"] { mergeUsage(u) }
        case "message_stop":
            finished = true
        case "error":
            throw StreamError(
                type: payload["error"]?["type"]?.stringValue,
                message: payload["error"]?["message"]?.stringValue ?? event.data)
        default:
            break  // ping, content_block_stop, and event types added after this was written
        }
        return nil
    }

    /// The assistant content blocks in order.
    var content: [JSONValue] {
        blocks.keys.sorted().compactMap { blocks[$0]?.build() }
    }

    /// The visible text: every text block, in order.
    var text: String {
        blocks.keys.sorted().compactMap { blocks[$0]?.text }.joined()
    }

    /// `message_start` carries input and cache counts; `message_delta` carries cumulative
    /// counts that supersede them for whatever fields it includes.
    private mutating func mergeUsage(_ json: JSONValue) {
        func value(_ key: String) -> Int? { json[key]?.intValue.map(Int.init) }
        if let v = value("input_tokens") { usage.inputTokens = v }
        if let v = value("output_tokens") { usage.outputTokens = v }
        if let v = value("cache_read_input_tokens") { usage.cacheReadTokens = v }
        if let v = value("cache_creation_input_tokens") { usage.cacheWriteTokens = v }
    }

    static func stopReason(_ raw: String) -> ChatCompletion.StopReason {
        switch raw {
        case "end_turn": .endTurn
        case "max_tokens": .maxTokens
        case "stop_sequence": .stopSequence
        case "refusal": .refusal
        default: .other  // tool_use, pause_turn, model_context_window_exceeded, …
        }
    }
}

/// One content block being streamed.
private struct BlockBuilder {
    var start: [String: JSONValue]
    var text: String?
    var thinking: String?
    var signature: String?
    var partialJSON: String?
    var citations: [JSONValue] = []

    init(start: [String: JSONValue]) {
        self.start = start
        switch start["type"]?.stringValue {
        case "text":
            text = start["text"]?.stringValue ?? ""
        case "thinking":
            thinking = start["thinking"]?.stringValue ?? ""
            signature = start["signature"]?.stringValue
        case "tool_use", "server_tool_use":
            partialJSON = ""
        default:
            break  // redacted_thinking and others arrive complete in the start event
        }
    }

    /// Applies a delta; returns visible text it added.
    mutating func apply(_ delta: JSONValue) -> String? {
        switch delta["type"]?.stringValue {
        case "text_delta":
            let piece = delta["text"]?.stringValue ?? ""
            text = (text ?? "") + piece
            return piece.isEmpty ? nil : piece
        case "thinking_delta":
            thinking = (thinking ?? "") + (delta["thinking"]?.stringValue ?? "")
        case "signature_delta":
            signature = (signature ?? "") + (delta["signature"]?.stringValue ?? "")
        case "input_json_delta":
            partialJSON = (partialJSON ?? "") + (delta["partial_json"]?.stringValue ?? "")
        case "citations_delta":
            if let citation = delta["citation"] { citations.append(citation) }
        default:
            break
        }
        return nil
    }

    func build() -> JSONValue {
        var block = start
        if let text { block["text"] = .string(text) }
        if let thinking { block["thinking"] = .string(thinking) }
        if let signature { block["signature"] = .string(signature) }
        if let partialJSON, !partialJSON.isEmpty, let input = try? JSONValue.parse(partialJSON) {
            block["input"] = input
        }
        if !citations.isEmpty { block["citations"] = .array((block["citations"]?.arrayValue ?? []) + citations) }
        return .object(block)
    }
}
