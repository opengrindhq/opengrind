import Foundation
import OpenGrindCore

/// Builds Claude Messages API request bodies from `ChatRequest`. Pure functions, so the
/// exact wire shape is unit-testable without a network.
enum AnthropicWire {
    /// Beta header for turn-scoped system messages (`clear_at`).
    static let clearAtBeta = "mid-conversation-system-clear-at-2026-08-21"
    /// The API allows at most four `cache_control` breakpoints per request.
    static let maxCacheBreakpoints = 4

    enum Shape {
        /// `POST /v1/messages` with `"stream": true`.
        case streaming
        /// Non-streaming, to write the prompt cache. `max_tokens: 0` is rejected together
        /// with `stream: true` and with `output_config.format`, so both are left out.
        case primeCache(maxTokens: Int)
    }

    struct Rendered {
        var body: JSONValue
        var betas: [String]

        var data: Data {
            let encoder = JSONEncoder()
            // Sorted keys: identical requests serialize to identical bytes, which keeps
            // request logs diffable when hunting a cache invalidator.
            encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
            return (try? encoder.encode(body)) ?? Data()
        }
    }

    static func render(_ request: ChatRequest, mode: SystemMessageMode, shape: Shape) throws -> Rendered {
        if request.messages.last?.role == .assistant {
            throw ChatModelError.unsupportedFeature(
                "assistant prefill: the last message is an assistant turn, which current Claude models reject")
        }
        let profile = AnthropicModelProfile.forModel(request.model)

        var wire = SystemMessageFolding.fold(SystemMessageFolding.wireMessages(request.messages), mode: mode)
        try validatePlacement(wire)
        var system = request.system.map { WireBlock(content: .text($0.text), cache: $0.cache) }
        capCacheBreakpoints(system: &system, messages: &wire)

        var body: [String: JSONValue] = [
            "model": .string(request.model),
            "messages": .array(wire.map(renderMessage)),
        ]
        let renderedSystem = system.compactMap(renderBlock)
        if !renderedSystem.isEmpty { body["system"] = .array(renderedSystem) }
        if let thinking = try thinkingField(request, profile: profile) { body["thinking"] = thinking }
        if !request.stopSequences.isEmpty { body["stop_sequences"] = .array(request.stopSequences.map { .string($0) }) }

        var outputConfig: [String: JSONValue] = [:]
        if let effort = request.effort { outputConfig["effort"] = .string(effort.rawValue) }

        switch shape {
        case .streaming:
            body["stream"] = true
            body["max_tokens"] = .int(Int64(request.maxTokens))
            if let schema = request.jsonSchema {
                outputConfig["format"] = ["type": "json_schema", "schema": schema]
            }
        case .primeCache(let maxTokens):
            body["max_tokens"] = .int(Int64(maxTokens))
        }
        if !outputConfig.isEmpty { body["output_config"] = .object(outputConfig) }

        let betas = wire.contains(where: { $0.role == .system && $0.turnScoped }) ? [clearAtBeta] : []
        return Rendered(body: .object(body), betas: betas)
    }

    // MARK: - Pieces

    private static func thinkingField(_ request: ChatRequest, profile: AnthropicModelProfile) throws -> JSONValue? {
        switch request.thinking {
        case .providerDefault:
            return nil
        case .adaptive:
            return ["type": "adaptive"]
        case .disabled:
            let type: String
            switch profile.thinkingOff {
            case .alwaysOn: return nil
            case .disabled: type = "disabled"
            case .betweenTools: type = "between_tools"
            }
            if let cap = profile.maxEffortWithThinkingOff, let effort = request.effort, effort.rank > cap.rank {
                throw ChatModelError.unsupportedFeature(
                    "\(request.model) accepts thinking off only at effort \(cap.rawValue) or lower, not \(effort.rawValue)")
            }
            return .object(["type": .string(type)])
        }
    }

    private static func renderMessage(_ message: WireMessage) -> JSONValue {
        var out: [String: JSONValue] = ["role": .string(message.role.rawValue)]
        if message.role == .system {
            // The documented form is a plain string; blocks are only needed to carry a
            // cache breakpoint (never present on a turn-scoped message) or several blocks.
            if message.blocks.count == 1, case .text(let text) = message.blocks[0].content, !message.blocks[0].cache {
                out["content"] = .string(text)
            } else {
                out["content"] = .array(message.blocks.compactMap(renderBlock))
            }
            if message.turnScoped { out["clear_at"] = "next_user_message" }
        } else {
            out["content"] = .array(message.blocks.compactMap(renderBlock))
        }
        return .object(out)
    }

    /// Text becomes a text block (empty text is dropped: the API rejects empty text
    /// blocks). Raw blocks go out verbatim; only a breakpoint is ever added to one, and
    /// never to a thinking block (see `SystemMessageFolding.canCarryCacheControl`).
    private static func renderBlock(_ block: WireBlock) -> JSONValue? {
        switch block.content {
        case .text(let text):
            guard !text.isEmpty else { return nil }
            var object: [String: JSONValue] = ["type": "text", "text": .string(text)]
            if block.cache { object["cache_control"] = ephemeral }
            return .object(object)
        case .image(let data, let mediaType):
            var object: [String: JSONValue] = [
                "type": "image",
                "source": ["type": "base64", "media_type": .string(mediaType), "data": .string(data.base64EncodedString())],
            ]
            if block.cache { object["cache_control"] = ephemeral }
            return .object(object)
        case .raw(let json):
            if block.cache, case .object(var object) = json {
                object["cache_control"] = ephemeral
                return .object(object)
            }
            return json
        }
    }

    private static let ephemeral: JSONValue = ["type": "ephemeral"]

    /// A system message must follow a user message and be the last message or be followed
    /// by an assistant message (it can't be first). Checked here so that a malformed
    /// conversation fails loudly instead of being mistaken for "this model doesn't support
    /// system messages" and pushing the client into its fallback for good.
    private static func validatePlacement(_ messages: [WireMessage]) throws {
        for (i, message) in messages.enumerated() where message.role == .system {
            let before = messages[..<i].last(where: { $0.role != .system })
            let after = messages[(i + 1)...].first(where: { $0.role != .system })
            guard before?.role == .user, after == nil || after?.role == .assistant else {
                throw ChatModelError.unsupportedFeature(
                    "messages[\(i)]: a system message must follow a user message and be last or followed by an assistant message")
            }
        }
    }

    /// Keeps at most four breakpoints: every system one first (that prefix is the most
    /// valuable and never moves), then the latest message ones.
    private static func capCacheBreakpoints(system: inout [WireBlock], messages: inout [WireMessage]) {
        var budget = maxCacheBreakpoints
        for i in system.indices where system[i].cache {
            if budget > 0 { budget -= 1 } else { system[i].cache = false }
        }
        for m in messages.indices.reversed() {
            for b in messages[m].blocks.indices.reversed() where messages[m].blocks[b].cache {
                if budget > 0 { budget -= 1 } else { messages[m].blocks[b].cache = false }
            }
        }
    }
}
