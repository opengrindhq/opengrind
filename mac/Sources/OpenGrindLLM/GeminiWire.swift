import Foundation
import OpenGrindCore

/// Builds `generateContent` request bodies and reads its stream chunks. Pure functions, so the
/// wire shape is unit-testable without a network. Field names are from the Gemini API
/// reference and its text-generation, structured-output and thinking pages (30 Oct 2026).
enum GeminiWire {
    /// What an instance has learnt the API rejects.
    struct Fallbacks: Sendable, Hashable {
        /// `responseJsonSchema` was rejected: the schema goes into the system instruction and
        /// only `responseMimeType` is sent.
        var promptedJSON = false
        /// `thinkingConfig` was rejected: it is no longer sent.
        var noThinkingConfig = false
    }

    static func render(_ request: ChatRequest, fallbacks: Fallbacks, maxOutputTokens: Int?) -> JSONValue {
        var systemParts = request.system.map(\.text).filter { !$0.isEmpty }
        if let schema = request.jsonSchema, fallbacks.promptedJSON {
            systemParts.append(OpenAICompatibleClient.schemaInstruction(schema.compactText))
        }

        // Gemini has no mid-conversation system role, so every system message is folded into
        // the user turn it follows, earlier copies kept (append-only, so the implicit prefix
        // cache keeps matching). Cache breakpoints mean nothing here: caching is implicit.
        var contents: [(role: String, parts: [JSONValue])] = []
        for message in SystemMessageFolding.fold(SystemMessageFolding.wireMessages(request.messages), mode: .foldAll) {
            let parts = message.blocks.compactMap { block -> JSONValue? in
                if case .image(let data, let mediaType) = block.content {
                    return ["inline_data": ["mime_type": .string(mediaType), "data": .string(data.base64EncodedString())]]
                }
                let text = SystemMessageFolding.plainText([block.content])
                return text.isEmpty ? nil : ["text": .string(text)]
            }
            guard !parts.isEmpty else { continue }
            let role = message.role == .assistant ? "model" : "user"
            if contents.last?.role == role {
                contents[contents.count - 1].parts += parts
            } else {
                contents.append((role, parts))
            }
        }

        var generation: [String: JSONValue] = [
            "maxOutputTokens": .int(Int64(maxOutputTokens.map { min($0, request.maxTokens) } ?? request.maxTokens)),
        ]
        // The API takes at most five.
        if !request.stopSequences.isEmpty {
            generation["stopSequences"] = .array(request.stopSequences.prefix(5).map { .string($0) })
        }
        if let schema = request.jsonSchema {
            generation["responseMimeType"] = "application/json"
            if !fallbacks.promptedJSON { generation["responseJsonSchema"] = schema }
        }
        if !fallbacks.noThinkingConfig, let thinking = thinkingConfig(request) {
            generation["thinkingConfig"] = thinking
        }

        var body: [String: JSONValue] = [
            "contents": .array(contents.map { ["role": .string($0.role), "parts": .array($0.parts)] }),
            "generationConfig": .object(generation),
        ]
        if !systemParts.isEmpty {
            body["systemInstruction"] = ["parts": .array(systemParts.map { ["text": .string($0)] })]
        }
        return .object(body)
    }

    /// `thinkingLevel` or `thinkingBudget`, from the model's profile; nil leaves the model's
    /// default. Thoughts are never asked for (`includeThoughts` stays off).
    static func thinkingConfig(_ request: ChatRequest) -> JSONValue? {
        switch GeminiModelProfile.forModel(request.model) {
        case .levels(let levels):
            return levels.value(thinking: request.thinking, effort: request.effort).map { ["thinkingLevel": .string($0)] }
        case .budget(let off):
            guard request.thinking == .disabled, let off else { return nil }
            return ["thinkingBudget": .int(Int64(off))]
        case .none:
            return nil
        }
    }

    /// The model path segment: a typed `models/gemini-…` loses its prefix.
    static func modelPath(_ model: String) -> String {
        model.hasPrefix("models/") ? String(model.dropFirst("models/".count)) : model
    }

    // MARK: - Response

    /// Folds stream chunks (each a whole `GenerateContentResponse`) into a reply.
    struct Accumulator {
        var text = ""
        var finishReason: String?
        var blockReason: String?
        var usage = Usage()
        var modelVersion: String?

        /// The visible text this chunk adds. Thought parts (sent only with `includeThoughts`,
        /// which is never set) are skipped anyway.
        mutating func handle(_ chunk: JSONValue) -> String {
            if let version = chunk["modelVersion"]?.stringValue { modelVersion = version }
            if let metadata = chunk["usageMetadata"], metadata.objectValue != nil { usage = GeminiWire.usage(metadata) }
            if let reason = chunk["promptFeedback"]?["blockReason"]?.stringValue { blockReason = reason }
            guard let candidate = chunk["candidates"]?.arrayValue?.first else { return "" }
            if let reason = candidate["finishReason"]?.stringValue { finishReason = reason }
            var added = ""
            for part in candidate["content"]?["parts"]?.arrayValue ?? [] where part["thought"]?.boolValue != true {
                if let piece = part["text"]?.stringValue { added += piece }
            }
            text += added
            return added
        }

        var finished: Bool { finishReason != nil || blockReason != nil }

        var stopReason: ChatCompletion.StopReason {
            if blockReason != nil { return .refusal }
            return GeminiWire.stopReason(finishReason)
        }
    }

    /// `promptTokenCount` includes the cached tokens and `thoughtsTokenCount` is billed as
    /// output; mapped to Claude's meaning (input excludes cache reads) so costs read alike.
    static func usage(_ json: JSONValue) -> Usage {
        let prompt = Int(json["promptTokenCount"]?.intValue ?? 0)
        let cached = Int(json["cachedContentTokenCount"]?.intValue ?? 0)
        let output = Int(json["candidatesTokenCount"]?.intValue ?? 0) + Int(json["thoughtsTokenCount"]?.intValue ?? 0)
        return Usage(inputTokens: max(0, prompt - cached), outputTokens: output, cacheReadTokens: cached)
    }

    /// `STOP` covers a matched stop sequence too. Every blocking reason is a refusal: its
    /// partial text is discarded like Claude's.
    static func stopReason(_ finishReason: String?) -> ChatCompletion.StopReason {
        switch finishReason {
        case "STOP": .endTurn
        case "MAX_TOKENS": .maxTokens
        case "SAFETY", "RECITATION", "BLOCKLIST", "PROHIBITED_CONTENT", "SPII", "IMAGE_SAFETY",
             "IMAGE_PROHIBITED_CONTENT", "IMAGE_RECITATION", "LANGUAGE":
            .refusal
        default: .other
        }
    }

    /// The error body is `{"error": {"code", "message", "status", "details"}}`; some endpoints
    /// wrap it in a one-element array. `status` (`INVALID_ARGUMENT`, `RESOURCE_EXHAUSTED`)
    /// becomes the error type. A `RetryInfo` detail's `retryDelay` ("20s") counts as
    /// `retry-after`.
    static func failure(status: Int, body: Data, retryAfter: TimeInterval?) -> AttemptFailure {
        let text = String(decoding: body, as: UTF8.self)
        var json = try? JSONValue.parse(text)
        if let first = json?.arrayValue?.first { json = first }
        let error = json?["error"]
        var message = error?["message"]?.stringValue
            ?? (text.isEmpty ? HTTPURLResponse.localizedString(forStatusCode: status) : String(text.prefix(500)))
        // A 429's message reads the same for a per-minute limit and a used-up daily quota; the
        // `QuotaFailure` detail's quota ids ("…PerDay…") are what tell them apart.
        let quotas = (error?["details"]?.arrayValue ?? []).flatMap { $0["violations"]?.arrayValue ?? [] }
            .compactMap { $0["quotaId"]?.stringValue }
        if !quotas.isEmpty { message += " (quota: \(quotas.joined(separator: ", ")))" }
        let code = error?["code"]?.intValue.map(Int.init)
        return AttemptFailure(
            kind: .http(status: status == 200 ? (code ?? 500) : status, type: error?["status"]?.stringValue ?? error?["code"]?.stringValue,
                        message: message, retryAfter: retryAfter ?? error.flatMap(retryDelay)),
            beforeOutput: true)
    }

    static func retryDelay(_ error: JSONValue) -> TimeInterval? {
        for detail in error["details"]?.arrayValue ?? [] {
            guard let delay = detail["retryDelay"]?.stringValue, delay.hasSuffix("s") else { continue }
            return TimeInterval(delay.dropLast())
        }
        return nil
    }
}
