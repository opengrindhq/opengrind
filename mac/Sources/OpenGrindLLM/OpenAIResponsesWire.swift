import Foundation
import OpenGrindCore

/// Builds OpenAI Responses API request bodies (`POST /v1/responses`) and reads its stream
/// events. Pure functions, testable without a network. Field names are from the API
/// reference's `create` and streaming-events pages and the prompt-caching guide (30 Oct 2026).
enum OpenAIResponsesWire {
    /// What an instance has learnt the API rejects.
    struct Fallbacks: Sendable, Hashable {
        /// `text.format` json_schema was rejected: the schema goes into the developer message.
        var promptedJSON = false
        /// `reasoning` was rejected (a model without reasoning): it is no longer sent.
        var noReasoning = false
        /// `prompt_cache_breakpoint` was rejected (models before GPT-5.6): implicit caching only.
        var noCacheBreakpoints = false
    }

    /// Explicit breakpoints considered per lookup; marking more than this many earns nothing.
    static let maxExplicitBreakpoints = 50

    static func render(_ request: ChatRequest, fallbacks: Fallbacks, maxOutputTokens: Int?) -> JSONValue {
        let breakpoint: JSONValue = ["mode": "explicit"]
        var budget = maxExplicitBreakpoints

        // The system prompt is the opening developer message rather than `instructions`: the
        // end of the initial developer messages is always a cache lookup boundary, and only an
        // input block can carry an explicit breakpoint.
        var developer: [JSONValue] = []
        for block in request.system where !block.text.isEmpty {
            var item: [String: JSONValue] = ["type": "input_text", "text": .string(block.text)]
            if block.cache, !fallbacks.noCacheBreakpoints, budget > 0 {
                item["prompt_cache_breakpoint"] = breakpoint
                budget -= 1
            }
            developer.append(.object(item))
        }
        if let schema = request.jsonSchema, fallbacks.promptedJSON {
            developer.append(["type": "input_text", "text": .string(OpenAICompatibleClient.schemaInstruction(schema.compactText))])
        }

        // Durable system messages keep operator authority as developer messages; turn-scoped
        // ones are folded into their user turn (earlier copies kept, so the history stays
        // append-only and the cached prefix keeps matching).
        let wire = SystemMessageFolding.fold(SystemMessageFolding.wireMessages(request.messages), mode: .foldTurnScoped)
        var input: [JSONValue] = developer.isEmpty ? [] : [["role": "developer", "content": .array(developer)]]
        var rendered: [(role: String, blocks: [(text: String, image: JSONValue?, cache: Bool)], cached: Bool)] = []
        for message in wire {
            let blocks = message.blocks
                .map { block -> (text: String, image: JSONValue?, cache: Bool) in
                    guard case .image(let data, let mediaType) = block.content, message.role == .user else {
                        return (SystemMessageFolding.plainText([block.content]), nil, block.cache)
                    }
                    // `detail: high` keeps the board at its own size: handwriting is what a
                    // smaller rendering loses first.
                    let image: JSONValue = [
                        "type": "input_image", "image_url": .string("data:\(mediaType);base64,\(data.base64EncodedString())"),
                        "detail": "high",
                    ]
                    return ("", image, block.cache)
                }
                .filter { !$0.text.isEmpty || $0.image != nil }
            guard !blocks.isEmpty else { continue }
            let role: String = switch message.role {
            case .user: "user"
            case .assistant: "assistant"
            case .system: "developer"
            }
            rendered.append((role, blocks, blocks.contains(where: \.cache)))
        }
        // A user message with a breakpoint gets one on every text block, newest first within the
        // budget: the thinker's log grows by a block per run inside one message, and a later
        // request can only reuse a prefix that ends at one of its own breakpoints or message
        // endings, not in the middle of a message. Pictures get none: the guide documents
        // breakpoints on text input only.
        var marks: [[Bool]] = rendered.map { $0.blocks.map { _ in false } }
        if !fallbacks.noCacheBreakpoints {
            for m in rendered.indices.reversed() where rendered[m].role == "user" && rendered[m].cached {
                for b in rendered[m].blocks.indices.reversed() where budget > 0 && rendered[m].blocks[b].image == nil {
                    marks[m][b] = true
                    budget -= 1
                }
            }
        }
        for (m, message) in rendered.enumerated() {
            if message.role == "assistant" {
                // Plain string content: the model's own earlier words.
                input.append(["role": "assistant", "content": .string(message.blocks.map(\.text).joined(separator: "\n\n"))])
                continue
            }
            let content: [JSONValue] = message.blocks.enumerated().map { b, block in
                if let image = block.image { return image }
                var item: [String: JSONValue] = ["type": "input_text", "text": .string(block.text)]
                if marks[m][b] { item["prompt_cache_breakpoint"] = breakpoint }
                return .object(item)
            }
            input.append(["role": .string(message.role), "content": .array(content)])
        }

        var body: [String: JSONValue] = [
            "model": .string(request.model),
            "input": .array(input),
            "stream": true,
            // Nothing is kept on OpenAI's side beyond the cache: every request carries its context.
            "store": false,
            // The API's minimum is 16.
            "max_output_tokens": .int(Int64(max(16, maxOutputTokens.map { min($0, request.maxTokens) } ?? request.maxTokens))),
            "prompt_cache_key": .string("opengrind-\(request.purpose.rawValue)"),
        ]
        if !fallbacks.noReasoning,
           let effort = OpenAIModelProfile.forModel(request.model).value(thinking: request.thinking, effort: request.effort) {
            body["reasoning"] = ["effort": .string(effort)]
        }
        if let schema = request.jsonSchema, !fallbacks.promptedJSON {
            body["text"] = ["format": ["type": "json_schema", "name": "response", "schema": schema, "strict": true]]
        }
        return .object(body)
    }

    // MARK: - Response

    struct Accumulator {
        var text = ""
        var refusal = ""
        var usage = Usage()
        var model: String?
        /// Set by the terminal event: `response.completed` or `response.incomplete`.
        var stopReason: ChatCompletion.StopReason?

        /// The visible text an event adds. `response.failed` and `error` throw.
        mutating func handle(_ event: JSONValue, beforeOutput: Bool) throws -> String {
            switch event["type"]?.stringValue {
            case "response.output_text.delta":
                let delta = event["delta"]?.stringValue ?? ""
                text += delta
                return delta
            case "response.refusal.delta":
                refusal += event["delta"]?.stringValue ?? ""
                return ""
            case "response.completed", "response.incomplete":
                let response = event["response"]
                if let model = response?["model"]?.stringValue { self.model = model }
                if let usage = response?["usage"], usage.objectValue != nil { self.usage = OpenAIResponsesWire.usage(usage) }
                let refused = !refusal.isEmpty || Self.containsRefusal(response)
                stopReason = refused ? .refusal : OpenAIResponsesWire.stopReason(
                    status: response?["status"]?.stringValue, incompleteReason: response?["incomplete_details"]?["reason"]?.stringValue)
                return ""
            case "response.failed":
                let error = event["response"]?["error"]
                throw OpenAIResponsesWire.failure(code: error?["code"]?.stringValue, message: error?["message"]?.stringValue,
                                                  param: nil, beforeOutput: beforeOutput)
            case "error":
                throw OpenAIResponsesWire.failure(code: event["code"]?.stringValue, message: event["message"]?.stringValue,
                                                  param: event["param"]?.stringValue, beforeOutput: beforeOutput)
            default:
                return ""
            }
        }

        /// A refusal can also arrive whole, as a `refusal` content part of the output message.
        static func containsRefusal(_ response: JSONValue?) -> Bool {
            for item in response?["output"]?.arrayValue ?? [] {
                for part in item["content"]?.arrayValue ?? [] where part["type"]?.stringValue == "refusal" { return true }
            }
            return false
        }
    }

    static func stopReason(status: String?, incompleteReason: String?) -> ChatCompletion.StopReason {
        switch (status, incompleteReason) {
        case ("completed", _): .endTurn
        case (_, "max_output_tokens"): .maxTokens
        case (_, "content_filter"): .refusal
        default: .other
        }
    }

    /// `input_tokens` counts cached and newly cached tokens too; mapped to Claude's meaning
    /// (input excludes cache reads and writes). Reasoning tokens are already in `output_tokens`.
    static func usage(_ json: JSONValue) -> Usage {
        let input = Int(json["input_tokens"]?.intValue ?? 0)
        let cached = Int(json["input_tokens_details"]?["cached_tokens"]?.intValue ?? 0)
        let written = Int(json["input_tokens_details"]?["cache_write_tokens"]?.intValue ?? 0)
        return Usage(inputTokens: max(0, input - cached - written), outputTokens: Int(json["output_tokens"]?.intValue ?? 0),
                     cacheReadTokens: cached, cacheWriteTokens: written)
    }

    /// An error inside a 200 stream, with the HTTP status its code stands for.
    static func failure(code: String?, message: String?, param: String?, beforeOutput: Bool) -> AttemptFailure {
        let status = switch code {
        case "rate_limit_exceeded", "insufficient_quota": 429
        case "invalid_prompt", "invalid_request_error", "unsupported_parameter", "invalid_value": 400
        case "server_error", nil: 500
        default: 500
        }
        var text = message ?? "The response failed."
        if let param, !text.contains(param) { text += " (\(param))" }
        return AttemptFailure(kind: .http(status: status, type: code, message: text, retryAfter: nil), beforeOutput: beforeOutput)
    }

    /// `{"error": {"message", "type", "param", "code"}}`. The parameter is added to the
    /// message when the message doesn't name it, so the fallbacks can match on it.
    static func httpFailure(status: Int, body: Data, retryAfter: TimeInterval?) -> AttemptFailure {
        var failure = OpenAICompatibleClient.httpFailure(status: status, body: body, retryAfter: retryAfter)
        let json = try? JSONValue.parse(String(decoding: body, as: UTF8.self))
        if let param = json?["error"]?["param"]?.stringValue, case .http(let s, let type, let message, let after) = failure.kind,
           !message.contains(param) {
            failure.kind = .http(status: s, type: type, message: "\(message) (\(param))", retryAfter: after)
        }
        return failure
    }
}
