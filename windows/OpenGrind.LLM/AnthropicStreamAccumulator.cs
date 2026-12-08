using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// Folds Messages API stream events into text deltas, usage, the stop reason and the
/// assistant content blocks, reassembled exactly as a non-streaming response would have
/// returned them, so they can be replayed verbatim.
internal sealed class AnthropicStreamAccumulator
{
    /// A mid-stream `error` event.
    internal sealed class StreamError : Exception
    {
        public string? Type { get; set; }
        public string ErrorMessage { get; set; }

        public StreamError(string? type, string message) : base(message)
        {
            Type = type; ErrorMessage = message;
        }
    }

    public Usage Usage { get; private set; } = new();
    public ChatCompletion.StopReasonType? StopReason { get; private set; }
    public string? Model { get; private set; }
    public bool Finished { get; private set; }
    private readonly Dictionary<int, BlockBuilder> blocks = [];

    /// Handles one SSE event and returns the visible text it added (if any).
    public string? Handle(SSEParser.Event @event)
    {
        JSONValue payload;
        try
        {
            payload = JSONValue.Parse(@event.Data);
        }
        catch (JsonException)
        {
            throw new ChatModelError.Decoding($"unparseable stream event {@event.Name ?? "?"}: {TextElements.Prefix(@event.Data, 200)}");
        }
        switch (payload["type"]?.StringValue ?? @event.Name)
        {
            case "message_start":
            {
                var message = payload["message"];
                Model = message?["model"]?.StringValue;
                if (message?["usage"] is { } u) MergeUsage(u);
                break;
            }
            case "content_block_start":
            {
                if (payload["index"]?.IntValue is not { } index || payload["content_block"]?.ObjectValue is not { } block)
                    throw new ChatModelError.Decoding("content_block_start without index or block");
                var builder = new BlockBuilder(block);
                blocks[(int)index] = builder;
                // A text block may open with text already in it.
                if (builder.Text is { Length: > 0 } text) return text;
                break;
            }
            case "content_block_delta":
            {
                if (payload["index"]?.IntValue is not { } index || payload["delta"] is not { } delta)
                    throw new ChatModelError.Decoding("content_block_delta without index or delta");
                return blocks.TryGetValue((int)index, out var builder) ? builder.Apply(delta) : null;
            }
            case "message_delta":
                if (payload["delta"]?["stop_reason"]?.StringValue is { } reason) StopReason = ToStopReason(reason);
                if (payload["usage"] is { } usage) MergeUsage(usage);
                break;
            case "message_stop":
                Finished = true;
                break;
            case "error":
                throw new StreamError(payload["error"]?["type"]?.StringValue, payload["error"]?["message"]?.StringValue ?? @event.Data);
            default:
                break;  // ping, content_block_stop, and event types added after this was written
        }
        return null;
    }

    /// The assistant content blocks in order.
    public List<JSONValue> Content => blocks.Keys.Order().Select(k => blocks[k].Build()).ToList();

    /// The visible text: every text block, in order.
    public string Text => string.Concat(blocks.Keys.Order().Select(k => blocks[k].Text).OfType<string>());

    /// `message_start` carries input and cache counts; `message_delta` carries cumulative
    /// counts that supersede them for whatever fields it includes.
    private void MergeUsage(JSONValue json)
    {
        int? Value(string key) => json[key]?.IntValue is { } v ? (int)v : null;
        if (Value("input_tokens") is { } input) Usage.InputTokens = input;
        if (Value("output_tokens") is { } output) Usage.OutputTokens = output;
        if (Value("cache_read_input_tokens") is { } read) Usage.CacheReadTokens = read;
        if (Value("cache_creation_input_tokens") is { } write) Usage.CacheWriteTokens = write;
    }

    public static ChatCompletion.StopReasonType ToStopReason(string raw) => raw switch
    {
        "end_turn" => ChatCompletion.StopReasonType.EndTurn,
        "max_tokens" => ChatCompletion.StopReasonType.MaxTokens,
        "stop_sequence" => ChatCompletion.StopReasonType.StopSequence,
        "refusal" => ChatCompletion.StopReasonType.Refusal,
        _ => ChatCompletion.StopReasonType.Other,  // tool_use, pause_turn, model_context_window_exceeded, …
    };
}

/// One content block being streamed.
internal sealed class BlockBuilder
{
    private readonly Dictionary<string, JSONValue> start;
    public string? Text { get; private set; }
    private string? thinking;
    private string? signature;
    private string? partialJSON;
    private readonly List<JSONValue> citations = [];

    public BlockBuilder(Dictionary<string, JSONValue> start)
    {
        this.start = start;
        switch (start.GetValueOrDefault("type")?.StringValue)
        {
            case "text":
                Text = start.GetValueOrDefault("text")?.StringValue ?? "";
                break;
            case "thinking":
                thinking = start.GetValueOrDefault("thinking")?.StringValue ?? "";
                signature = start.GetValueOrDefault("signature")?.StringValue;
                break;
            case "tool_use" or "server_tool_use":
                partialJSON = "";
                break;
            default:
                break;  // redacted_thinking and others arrive complete in the start event
        }
    }

    /// Applies a delta; returns visible text it added.
    public string? Apply(JSONValue delta)
    {
        switch (delta["type"]?.StringValue)
        {
            case "text_delta":
            {
                var piece = delta["text"]?.StringValue ?? "";
                Text = (Text ?? "") + piece;
                return piece.Length == 0 ? null : piece;
            }
            case "thinking_delta":
                thinking = (thinking ?? "") + (delta["thinking"]?.StringValue ?? "");
                break;
            case "signature_delta":
                signature = (signature ?? "") + (delta["signature"]?.StringValue ?? "");
                break;
            case "input_json_delta":
                partialJSON = (partialJSON ?? "") + (delta["partial_json"]?.StringValue ?? "");
                break;
            case "citations_delta":
                if (delta["citation"] is { } citation) citations.Add(citation);
                break;
            default:
                break;
        }
        return null;
    }

    public JSONValue Build()
    {
        var block = new Dictionary<string, JSONValue>(start);
        if (Text is { } text) block["text"] = text;
        if (thinking is { } thought) block["thinking"] = thought;
        if (signature is { } sign) block["signature"] = sign;
        if (partialJSON is { Length: > 0 } json)
        {
            try
            {
                block["input"] = JSONValue.Parse(json);
            }
            catch (JsonException)
            {
            }
        }
        if (citations.Count > 0)
            block["citations"] = new List<JSONValue>([.. block.GetValueOrDefault("citations")?.ArrayValue ?? [], .. citations]);
        return block;
    }
}
