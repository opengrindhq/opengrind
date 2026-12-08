using System.Globalization;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// Builds `generateContent` request bodies and reads its stream chunks. Pure functions, so the
/// wire shape is unit-testable without a network. Field names are from the Gemini API
/// reference and its text-generation, structured-output and thinking pages (30 Oct 2026).
internal static class GeminiWire
{
    /// What an instance has learnt the API rejects.
    public sealed record Fallbacks
    {
        /// `responseJsonSchema` was rejected: the schema goes into the system instruction and
        /// only `responseMimeType` is sent.
        public bool PromptedJSON { get; set; }
        /// `thinkingConfig` was rejected: it is no longer sent.
        public bool NoThinkingConfig { get; set; }
    }

    public static JSONValue Render(ChatRequest request, Fallbacks fallbacks, int? maxOutputTokens)
    {
        var systemParts = request.System.Select(b => b.Text).Where(t => t.Length > 0).ToList();
        if (request.JsonSchema is { } schema && fallbacks.PromptedJSON)
            systemParts.Add(OpenAICompatibleClient.SchemaInstruction(schema.CompactText));

        // Gemini has no mid-conversation system role, so every system message is folded into
        // the user turn it follows, earlier copies kept (append-only, so the implicit prefix
        // cache keeps matching). Cache breakpoints mean nothing here: caching is implicit.
        var contents = new List<(string Role, List<JSONValue> Parts)>();
        foreach (var message in SystemMessageFolding.Fold(SystemMessageFolding.WireMessages(request.Messages), SystemMessageMode.FoldAll))
        {
            var parts = new List<JSONValue>();
            foreach (var block in message.Blocks)
            {
                if (block.Content is ContentBlock.Image image)
                {
                    parts.Add(new Dictionary<string, JSONValue>
                    {
                        ["inline_data"] = new Dictionary<string, JSONValue>
                        {
                            ["mime_type"] = image.MediaType, ["data"] = Convert.ToBase64String(image.Data),
                        },
                    });
                    continue;
                }
                var text = SystemMessageFolding.PlainText([block.Content]);
                if (text.Length > 0) parts.Add(new Dictionary<string, JSONValue> { ["text"] = text });
            }
            if (parts.Count == 0) continue;
            var role = message.Role == ChatMessage.RoleType.Assistant ? "model" : "user";
            if (contents.Count > 0 && contents[^1].Role == role)
                contents[^1].Parts.AddRange(parts);
            else
                contents.Add((role, parts));
        }

        var generation = new Dictionary<string, JSONValue>
        {
            ["maxOutputTokens"] = (long)(maxOutputTokens is { } cap ? Math.Min(cap, request.MaxTokens) : request.MaxTokens),
        };
        // The API takes at most five.
        if (request.StopSequences.Count > 0)
            generation["stopSequences"] = request.StopSequences.Take(5).Select(s => (JSONValue)s).ToList();
        if (request.JsonSchema is { } jsonSchema)
        {
            generation["responseMimeType"] = "application/json";
            if (!fallbacks.PromptedJSON) generation["responseJsonSchema"] = jsonSchema;
        }
        if (!fallbacks.NoThinkingConfig && ThinkingConfig(request) is { } thinking) generation["thinkingConfig"] = thinking;

        var body = new Dictionary<string, JSONValue>
        {
            ["contents"] = contents.Select(c => (JSONValue)new Dictionary<string, JSONValue> { ["role"] = c.Role, ["parts"] = c.Parts }).ToList(),
            ["generationConfig"] = generation,
        };
        if (systemParts.Count > 0)
        {
            body["systemInstruction"] = new Dictionary<string, JSONValue>
            {
                ["parts"] = systemParts.Select(t => (JSONValue)new Dictionary<string, JSONValue> { ["text"] = t }).ToList(),
            };
        }
        return body;
    }

    /// `thinkingLevel` or `thinkingBudget`, from the model's profile; null leaves the model's
    /// default. Thoughts are never asked for (`includeThoughts` stays off).
    public static JSONValue? ThinkingConfig(ChatRequest request)
    {
        switch (GeminiModelProfile.ForModel(request.Model))
        {
            case GeminiModelProfile.Levels levels:
                return levels.Value.Value(request.Thinking, request.Effort) is { } level
                    ? (JSONValue)new Dictionary<string, JSONValue> { ["thinkingLevel"] = level }
                    : null;
            case GeminiModelProfile.Budget budget:
                if (request.Thinking != ThinkingMode.Disabled || budget.Off is not { } off) return null;
                return new Dictionary<string, JSONValue> { ["thinkingBudget"] = (long)off };
            default:
                return null;
        }
    }

    /// The model path segment: a typed `models/gemini-…` loses its prefix.
    public static string ModelPath(string model) =>
        model.StartsWith("models/", StringComparison.Ordinal) ? model["models/".Length..] : model;

    // MARK: - Response

    /// Folds stream chunks (each a whole `GenerateContentResponse`) into a reply.
    public sealed class Accumulator
    {
        private readonly StringBuilder textBuilder = new();
        public string Text => textBuilder.ToString();
        public string? FinishReason { get; set; }
        public string? BlockReason { get; set; }
        public Usage Usage { get; set; } = new();
        public string? ModelVersion { get; set; }

        /// The visible text this chunk adds. Thought parts (sent only with `includeThoughts`,
        /// which is never set) are skipped anyway.
        public string Handle(JSONValue chunk)
        {
            if (chunk["modelVersion"]?.StringValue is { } version) ModelVersion = version;
            if (chunk["usageMetadata"] is { } metadata && metadata.ObjectValue is not null) Usage = GeminiWire.ToUsage(metadata);
            if (chunk["promptFeedback"]?["blockReason"]?.StringValue is { } block) BlockReason = block;
            if (chunk["candidates"]?.ArrayValue?.FirstOrDefault() is not { } candidate) return "";
            if (candidate["finishReason"]?.StringValue is { } reason) FinishReason = reason;
            var added = new StringBuilder();
            foreach (var part in candidate["content"]?["parts"]?.ArrayValue ?? [])
            {
                if (part["thought"]?.BoolValue == true) continue;
                if (part["text"]?.StringValue is { } piece) added.Append(piece);
            }
            textBuilder.Append(added);
            return added.ToString();
        }

        public bool Finished => FinishReason is not null || BlockReason is not null;

        public ChatCompletion.StopReasonType StopReason =>
            BlockReason is not null ? ChatCompletion.StopReasonType.Refusal : GeminiWire.ToStopReason(FinishReason);
    }

    /// `promptTokenCount` includes the cached tokens and `thoughtsTokenCount` is billed as
    /// output; mapped to Claude's meaning (input excludes cache reads) so costs read alike.
    public static Usage ToUsage(JSONValue json)
    {
        var prompt = (int)(json["promptTokenCount"]?.IntValue ?? 0);
        var cached = (int)(json["cachedContentTokenCount"]?.IntValue ?? 0);
        var output = (int)(json["candidatesTokenCount"]?.IntValue ?? 0) + (int)(json["thoughtsTokenCount"]?.IntValue ?? 0);
        return new Usage(inputTokens: Math.Max(0, prompt - cached), outputTokens: output, cacheReadTokens: cached);
    }

    /// `STOP` covers a matched stop sequence too. Every blocking reason is a refusal: its
    /// partial text is discarded like Claude's.
    public static ChatCompletion.StopReasonType ToStopReason(string? finishReason) => finishReason switch
    {
        "STOP" => ChatCompletion.StopReasonType.EndTurn,
        "MAX_TOKENS" => ChatCompletion.StopReasonType.MaxTokens,
        "SAFETY" or "RECITATION" or "BLOCKLIST" or "PROHIBITED_CONTENT" or "SPII" or "IMAGE_SAFETY"
            or "IMAGE_PROHIBITED_CONTENT" or "IMAGE_RECITATION" or "LANGUAGE" => ChatCompletion.StopReasonType.Refusal,
        _ => ChatCompletion.StopReasonType.Other,
    };

    /// The error body is `{"error": {"code", "message", "status", "details"}}`; some endpoints
    /// wrap it in a one-element array. `status` (`INVALID_ARGUMENT`, `RESOURCE_EXHAUSTED`)
    /// becomes the error type. A `RetryInfo` detail's `retryDelay` ("20s") counts as
    /// `retry-after`.
    public static AttemptFailure Failure(int status, byte[] body, double? retryAfter)
    {
        var text = Encoding.UTF8.GetString(body);
        JSONValue? json = null;
        try
        {
            json = JSONValue.Parse(text);
        }
        catch (System.Text.Json.JsonException)
        {
        }
        if (json?.ArrayValue?.FirstOrDefault() is { } first) json = first;
        var error = json?["error"];
        var message = error?["message"]?.StringValue
            ?? (text.Length == 0 ? HttpStatusText.Localized(status) : TextElements.Prefix(text, 500));
        // A 429's message reads the same for a per-minute limit and a used-up daily quota; the
        // `QuotaFailure` detail's quota ids ("…PerDay…") are what tell them apart.
        var quotas = (error?["details"]?.ArrayValue ?? []).SelectMany(d => d["violations"]?.ArrayValue ?? [])
            .Select(v => v["quotaId"]?.StringValue).OfType<string>().ToList();
        if (quotas.Count > 0) message += $" (quota: {string.Join(", ", quotas)})";
        var code = error?["code"]?.IntValue is { } c ? (int?)c : null;
        return new AttemptFailure(
            new AttemptFailure.KindType.Http(
                status == 200 ? (code ?? 500) : status, error?["status"]?.StringValue ?? error?["code"]?.StringValue, message,
                retryAfter ?? (error is { } e ? RetryDelay(e) : null)),
            beforeOutput: true);
    }

    public static double? RetryDelay(JSONValue error)
    {
        foreach (var detail in error["details"]?.ArrayValue ?? [])
        {
            if (detail["retryDelay"]?.StringValue is not { } delay || !delay.EndsWith('s')) continue;
            return double.TryParse(delay[..^1], NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) ? seconds : null;
        }
        return null;
    }
}
