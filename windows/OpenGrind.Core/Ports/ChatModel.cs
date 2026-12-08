using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// A streaming chat model. OpenGrind.LLM implements it for the Claude Messages API, Gemini's generateContent, OpenAI's Responses
/// API and OpenAI-compatible servers; tests use scripted fakes. The request type is shaped after the Messages API because that is
/// the primary provider; other clients map what they can and ignore the rest.
public interface IChatModel
{
    /// Short name for logs, e.g. "anthropic" or "local-mlx".
    string ProviderName { get; }

    IAsyncEnumerable<ChatEvent> Stream(ChatRequest request);

    /// Whether `model` on this provider can be sent `Image` blocks. False unless a client knows better: a picture sent to a
    /// text-only model is a 400, and a local server's model may be anything.
    bool AcceptsImages(string model) => false;
}

public static class ChatModelExtensions
{
    extension(IChatModel model)
    {
        /// Collects a whole response. For non-latency-critical calls (thinker, report).
        ///
        /// Throws `OperationCanceledException` if `cancellationToken` is cancelled (a cancelled stream ends without an error,
        /// which would otherwise read as `NoCompletion`), or the stream's error.
        public async Task<ChatCompletion> Complete(ChatRequest request, CancellationToken cancellationToken = default)
        {
            ChatCompletion? final = null;
            await foreach (var @event in model.Stream(request).WithCancellation(cancellationToken))
            {
                if (@event is ChatEvent.Completed c) final = c.Value;
            }
            cancellationToken.ThrowIfCancellationRequested();
            return final ?? throw new ChatModelError.NoCompletion();
        }
    }
}

public sealed record ChatRequest
{
    public string Model { get; set; }
    /// Frozen system prompt blocks. Keep byte-identical across a session so the cache holds.
    public List<SystemBlock> System { get; set; }
    public List<ChatMessage> Messages { get; set; }
    public int MaxTokens { get; set; }
    public ThinkingMode Thinking { get; set; }
    public Effort? Effort { get; set; }
    /// JSON schema for structured output (`output_config.format`). Null for free text.
    public JSONValue? JsonSchema { get; set; }
    public List<string> StopSequences { get; set; }
    /// Which role this call plays; used for logging and latency accounting.
    public PurposeType Purpose { get; set; }

    public ChatRequest(
        string model, List<SystemBlock> system, List<ChatMessage> messages, int maxTokens, PurposeType purpose,
        ThinkingMode thinking = ThinkingMode.ProviderDefault, Effort? effort = null, JSONValue? jsonSchema = null,
        List<string>? stopSequences = null)
    {
        Model = model; System = system; Messages = messages; MaxTokens = maxTokens;
        Thinking = thinking; Effort = effort; JsonSchema = jsonSchema;
        StopSequences = stopSequences ?? []; Purpose = purpose;
    }

    /// `sketch` was the teacher's sketch call, removed with the older drawing path; it stays so saved
    /// sessions' model-call events that name it still read. `assistant` is the Codebase room's assistant.
    /// `boardRepair` is the one short call that mends a board tag the page would refuse; `drawer` the drawer's
    /// call, for a figure in words; `lessonNote` the notes fallback's, a lesson's line for a reply that wrote none.
    [JsonConverter(typeof(RawEnum<PurposeType>))]
    public enum PurposeType { Talker, Thinker, Report, SimulatedCandidate, Warmup, Sketch, Other, Assistant, BoardRepair, Drawer, LessonNote }

    /// Whether any message carries an `Image` block.
    public bool HasImages => Messages.Any(m => m.Content.Any(c => c is ContentBlock.Image));

    /// The request with every `Image` block replaced by a text block saying `placeholder`, for a model that can't see pictures but
    /// inherits a history that has some (the room switched to it mid-interview). Deterministic, so the new model's own prompt
    /// cache still matches from one request to the next.
    public ChatRequest ReplacingImages(string placeholder)
    {
        if (!HasImages) return this;
        return this with
        {
            Messages = Messages.Select(m => m with
            {
                Content = m.Content.Select(c => c is ContentBlock.Image ? new ContentBlock.Text(placeholder) : c).ToList(),
            }).ToList(),
        };
    }
}

public sealed record SystemBlock
{
    public string Text { get; set; }
    /// Put a prompt-cache breakpoint after this block.
    public bool Cache { get; set; }

    public SystemBlock(string text, bool cache = false)
    {
        Text = text; Cache = cache;
    }
}

public sealed record ChatMessage
{
    public enum RoleType { User, Assistant, System }

    public RoleType Role { get; set; }
    public List<ContentBlock> Content { get; set; }
    /// Only for `System` messages: render for this turn only (Claude `clear_at: next_user_message`).
    public bool TurnScoped { get; set; }
    /// Put a prompt-cache breakpoint on the last block of this message.
    public bool CacheBreakpoint { get; set; }

    public ChatMessage(RoleType role, List<ContentBlock> content, bool turnScoped = false, bool cacheBreakpoint = false)
    {
        Role = role; Content = content; TurnScoped = turnScoped; CacheBreakpoint = cacheBreakpoint;
    }

    public static ChatMessage User(string text) => new(RoleType.User, [new ContentBlock.Text(text)]);
    public static ChatMessage Assistant(string text) => new(RoleType.Assistant, [new ContentBlock.Text(text)]);
    public static ChatMessage System(string text, bool turnScoped = false) =>
        new(RoleType.System, [new ContentBlock.Text(text)], turnScoped: turnScoped);

    public string Text => string.Concat(Content.OfType<ContentBlock.Text>().Select(t => t.Value));
}

public abstract record ContentBlock
{
    private ContentBlock() { }

    public sealed record Text(string Value) : ContentBlock;

    /// A provider-native block replayed verbatim (e.g. a Claude thinking block). Clients that don't understand it drop it.
    public sealed record Raw(JSONValue Value) : ContentBlock;

    /// A picture (the candidate's whiteboard), PNG or JPEG bytes. Clients for models that can't see images never receive one: the
    /// engine checks `IChatModel.AcceptsImages` first.
    public sealed record Image(byte[] Data, string MediaType) : ContentBlock
    {
        public bool Equals(Image? other) => other is not null && MediaType == other.MediaType && Data.AsSpan().SequenceEqual(other.Data);

        public override int GetHashCode() => HashCode.Combine(MediaType, Data.Length);
    }
}

public enum ThinkingMode
{
    /// Whatever the model does when the field is omitted.
    ProviderDefault,
    /// Explicitly off. Claude Haiku 5.5 accepts this at effort `high` or lower.
    Disabled,
    /// Adaptive thinking.
    Adaptive,
}

[JsonConverter(typeof(RawEnum<Effort>))]
public enum Effort { Low, Medium, High, Xhigh, Max }

public abstract record ChatEvent
{
    private ChatEvent() { }

    /// First byte of the response body arrived (connection + model queueing done).
    public sealed record FirstByte(double Latency) : ChatEvent;

    /// Visible text, as it streams.
    public sealed record TextDelta(string Value) : ChatEvent;

    public sealed record Completed(ChatCompletion Value) : ChatEvent;
}

public sealed record ChatCompletion
{
    public string Text { get; set; }
    public StopReasonType StopReason { get; set; }
    public Usage Usage { get; set; }
    /// Provider-native assistant content blocks, for verbatim replay in later requests (Claude requires thinking blocks to be sent
    /// back unchanged).
    public List<JSONValue> RawContent { get; set; }
    public double? TimeToFirstToken { get; set; }
    public double TotalTime { get; set; }
    public string Model { get; set; }

    public ChatCompletion(
        string text, StopReasonType stopReason, Usage usage, double totalTime, string model, List<JSONValue>? rawContent = null,
        double? timeToFirstToken = null)
    {
        Text = text; StopReason = stopReason; Usage = usage; RawContent = rawContent ?? [];
        TimeToFirstToken = timeToFirstToken; TotalTime = totalTime; Model = model;
    }

    [JsonConverter(typeof(RawEnum<StopReasonType>))]
    public enum StopReasonType { EndTurn, MaxTokens, StopSequence, Refusal, Cancelled, Other }
}

public sealed record Usage
{
    [JsonRequired] public int InputTokens { get; set; }
    [JsonRequired] public int OutputTokens { get; set; }
    [JsonRequired] public int CacheReadTokens { get; set; }
    [JsonRequired] public int CacheWriteTokens { get; set; }

    public Usage(int inputTokens = 0, int outputTokens = 0, int cacheReadTokens = 0, int cacheWriteTokens = 0)
    {
        InputTokens = inputTokens; OutputTokens = outputTokens; CacheReadTokens = cacheReadTokens; CacheWriteTokens = cacheWriteTokens;
    }

    public static Usage operator +(Usage a, Usage b) =>
        new(a.InputTokens + b.InputTokens, a.OutputTokens + b.OutputTokens, a.CacheReadTokens + b.CacheReadTokens,
            a.CacheWriteTokens + b.CacheWriteTokens);
}

/// Why a model call failed. `Message` is a sentence a person can act on: it says what happened and what to do, then the server's
/// own words. The provider isn't part of the error, so the wording names Claude only for what only Claude sends (HTTP 529,
/// `overloaded_error`); the rest reads right for a local server too.
public abstract class ChatModelError : Exception
{
    private ChatModelError(string message) : base(message) { }

    /// The response ended without a completed message.
    public sealed class NoCompletion() : ChatModelError("The model's answer ended before it was complete.")
    {
        public override bool Equals(object? obj) => obj is NoCompletion;
        public override int GetHashCode() => 1;
    }

    public sealed class MissingAPIKey() : ChatModelError("No API key is set for this model's provider. Add it in Settings → Keys.")
    {
        public override bool Equals(object? obj) => obj is MissingAPIKey;
        public override int GetHashCode() => 2;
    }

    /// An error status from the server (or an error event inside a stream), with the provider's error type when it sent one and
    /// its message (`ErrorMessage`: Swift's `message`).
    public sealed class Http(int status, string? type, string message) : ChatModelError(DescribeHTTP(status, type, message))
    {
        public int Status { get; } = status;
        public string? Type { get; } = type;
        public string ErrorMessage { get; } = message;
        public override bool Equals(object? obj) => obj is Http o && o.Status == Status && o.Type == Type && o.ErrorMessage == ErrorMessage;
        public override int GetHashCode() => HashCode.Combine(Status, Type, ErrorMessage);
    }

    /// Refused locally before sending: the request asks for something the model can't do.
    public sealed class UnsupportedFeature(string detail) : ChatModelError($"The model doesn't support this request: {detail}")
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is UnsupportedFeature o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(3, Detail);
    }

    /// The response arrived but couldn't be parsed.
    public sealed class Decoding(string detail) : ChatModelError($"The model's answer couldn't be read: {detail}")
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is Decoding o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(4, Detail);
    }

    /// The connection failed or the stream was cut short.
    public sealed class Transport(string detail) : ChatModelError($"Couldn't reach the model: {detail}")
    {
        public string Detail { get; } = detail;
        public override bool Equals(object? obj) => obj is Transport o && o.Detail == Detail;
        public override int GetHashCode() => HashCode.Combine(5, Detail);
    }

    private static string DescribeHTTP(int status, string? type, string message)
    {
        var detail = $"HTTP {status}{(type is null ? "" : " " + type)}: {message}";
        if (status == 529 || type == "overloaded_error")
            return $"Claude is overloaded right now ({detail}). Try again in a minute.";
        if (status == 401 || type == "authentication_error")
            return $"The API key was rejected ({detail}). Check the key in Settings.";
        if (status == 403 || type == "permission_error")
            return $"The API key isn't allowed to do this ({detail}). Check the key's permissions.";
        if (status == 402 || type == "billing_error")
            return $"The API account has a billing problem ({detail}).";
        if (status == 429 || type == "rate_limit_error")
            return $"Too many requests: the rate limit was hit ({detail}). Wait a moment and try again.";
        // mlx_lm.server's answer to every request once its generation thread has crashed (a Metal out-of-memory error, 30 Oct).
        // Not a missing model.
        if (status == 404 && message.Contains("thread died", StringComparison.OrdinalIgnoreCase))
            return $"The local model server has stopped generating ({detail}). Restart it.";
        if (status == 404 || type == "not_found_error")
            return $"The model or endpoint wasn't found ({detail}). Check the model name and server URL in Settings.";
        if (status == 413 || type == "request_too_large")
            return $"The request was too large for the model ({detail}).";
        if (status == 400 || status == 422 || type == "invalid_request_error")
            return $"The model rejected the request ({detail}).";
        if (status is >= 500 and < 600 || type == "api_error")
            return $"The model's server had an error ({detail}). Try again.";
        return $"The model's server answered {detail}.";
    }
}
