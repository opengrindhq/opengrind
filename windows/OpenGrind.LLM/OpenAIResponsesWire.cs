using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// Builds OpenAI Responses API request bodies (`POST /v1/responses`) and reads its stream
/// events. Pure functions, testable without a network. Field names are from the API
/// reference's `create` and streaming-events pages and the prompt-caching guide (30 Oct 2026).
internal static class OpenAIResponsesWire
{
    /// What an instance has learnt the API rejects.
    public sealed record Fallbacks
    {
        /// `text.format` json_schema was rejected: the schema goes into the developer message.
        public bool PromptedJSON { get; set; }
        /// `reasoning` was rejected (a model without reasoning): it is no longer sent.
        public bool NoReasoning { get; set; }
        /// `prompt_cache_breakpoint` was rejected (models before GPT-5.6): implicit caching only.
        public bool NoCacheBreakpoints { get; set; }
    }

    /// Explicit breakpoints considered per lookup; marking more than this many earns nothing.
    public const int MaxExplicitBreakpoints = 50;

    private sealed record RenderedBlock(string Text, JSONValue? Image, bool Cache);

    private sealed record RenderedMessage(string Role, List<RenderedBlock> Blocks, bool Cached);

    public static JSONValue Render(ChatRequest request, Fallbacks fallbacks, int? maxOutputTokens)
    {
        JSONValue breakpoint = new Dictionary<string, JSONValue> { ["mode"] = "explicit" };
        var budget = MaxExplicitBreakpoints;

        // The system prompt is the opening developer message rather than `instructions`: the
        // end of the initial developer messages is always a cache lookup boundary, and only an
        // input block can carry an explicit breakpoint.
        var developer = new List<JSONValue>();
        foreach (var block in request.System)
        {
            if (block.Text.Length == 0) continue;
            var item = new Dictionary<string, JSONValue> { ["type"] = "input_text", ["text"] = block.Text };
            if (block.Cache && !fallbacks.NoCacheBreakpoints && budget > 0)
            {
                item["prompt_cache_breakpoint"] = breakpoint;
                budget--;
            }
            developer.Add(item);
        }
        if (request.JsonSchema is { } schema && fallbacks.PromptedJSON)
        {
            developer.Add(new Dictionary<string, JSONValue>
            {
                ["type"] = "input_text", ["text"] = OpenAICompatibleClient.SchemaInstruction(schema.CompactText),
            });
        }

        // Durable system messages keep operator authority as developer messages; turn-scoped
        // ones are folded into their user turn (earlier copies kept, so the history stays
        // append-only and the cached prefix keeps matching).
        var wire = SystemMessageFolding.Fold(SystemMessageFolding.WireMessages(request.Messages), SystemMessageMode.FoldTurnScoped);
        var input = new List<JSONValue>();
        if (developer.Count > 0)
            input.Add(new Dictionary<string, JSONValue> { ["role"] = "developer", ["content"] = developer });
        var rendered = new List<RenderedMessage>();
        foreach (var message in wire)
        {
            var blocks = message.Blocks
                .Select(block =>
                {
                    if (!(block.Content is ContentBlock.Image image && message.Role == ChatMessage.RoleType.User))
                        return new RenderedBlock(SystemMessageFolding.PlainText([block.Content]), null, block.Cache);
                    // `detail: high` keeps the board at its own size: handwriting is what a
                    // smaller rendering loses first.
                    JSONValue picture = new Dictionary<string, JSONValue>
                    {
                        ["type"] = "input_image",
                        ["image_url"] = $"data:{image.MediaType};base64,{Convert.ToBase64String(image.Data)}",
                        ["detail"] = "high",
                    };
                    return new RenderedBlock("", picture, block.Cache);
                })
                .Where(b => b.Text.Length > 0 || b.Image is not null)
                .ToList();
            if (blocks.Count == 0) continue;
            var role = message.Role switch
            {
                ChatMessage.RoleType.User => "user",
                ChatMessage.RoleType.Assistant => "assistant",
                ChatMessage.RoleType.System => "developer",
                _ => throw new ArgumentOutOfRangeException(nameof(message)),
            };
            rendered.Add(new RenderedMessage(role, blocks, blocks.Any(b => b.Cache)));
        }
        // A user message with a breakpoint gets one on every text block, newest first within the
        // budget: the thinker's log grows by a block per run inside one message, and a later
        // request can only reuse a prefix that ends at one of its own breakpoints or message
        // endings, not in the middle of a message. Pictures get none: the guide documents
        // breakpoints on text input only.
        var marks = rendered.Select(m => m.Blocks.Select(_ => false).ToList()).ToList();
        if (!fallbacks.NoCacheBreakpoints)
        {
            for (var m = rendered.Count - 1; m >= 0; m--)
            {
                if (!(rendered[m].Role == "user" && rendered[m].Cached)) continue;
                for (var b = rendered[m].Blocks.Count - 1; b >= 0; b--)
                {
                    if (!(budget > 0 && rendered[m].Blocks[b].Image is null)) continue;
                    marks[m][b] = true;
                    budget--;
                }
            }
        }
        for (var m = 0; m < rendered.Count; m++)
        {
            var message = rendered[m];
            if (message.Role == "assistant")
            {
                // Plain string content: the model's own earlier words.
                input.Add(new Dictionary<string, JSONValue>
                {
                    ["role"] = "assistant", ["content"] = string.Join("\n\n", message.Blocks.Select(b => b.Text)),
                });
                continue;
            }
            var content = new List<JSONValue>();
            for (var b = 0; b < message.Blocks.Count; b++)
            {
                var block = message.Blocks[b];
                if (block.Image is { } image)
                {
                    content.Add(image);
                    continue;
                }
                var item = new Dictionary<string, JSONValue> { ["type"] = "input_text", ["text"] = block.Text };
                if (marks[m][b]) item["prompt_cache_breakpoint"] = breakpoint;
                content.Add(item);
            }
            input.Add(new Dictionary<string, JSONValue> { ["role"] = message.Role, ["content"] = content });
        }

        var body = new Dictionary<string, JSONValue>
        {
            ["model"] = request.Model,
            ["input"] = input,
            ["stream"] = true,
            // Nothing is kept on OpenAI's side beyond the cache: every request carries its context.
            ["store"] = false,
            // The API's minimum is 16.
            ["max_output_tokens"] = (long)Math.Max(16, maxOutputTokens is { } cap ? Math.Min(cap, request.MaxTokens) : request.MaxTokens),
            ["prompt_cache_key"] = $"opengrind-{RawEnum.Of(request.Purpose)}",
        };
        if (!fallbacks.NoReasoning
            && OpenAIModelProfile.ForModel(request.Model).Value(request.Thinking, request.Effort) is { } effort)
        {
            body["reasoning"] = new Dictionary<string, JSONValue> { ["effort"] = effort };
        }
        if (request.JsonSchema is { } jsonSchema && !fallbacks.PromptedJSON)
        {
            body["text"] = new Dictionary<string, JSONValue>
            {
                ["format"] = new Dictionary<string, JSONValue>
                {
                    ["type"] = "json_schema", ["name"] = "response", ["schema"] = jsonSchema, ["strict"] = true,
                },
            };
        }
        return body;
    }

    // MARK: - Response

    public sealed class Accumulator
    {
        private readonly StringBuilder textBuilder = new();
        private readonly StringBuilder refusalBuilder = new();
        public string Text => textBuilder.ToString();
        public string Refusal => refusalBuilder.ToString();
        public Usage Usage { get; set; } = new();
        public string? Model { get; set; }
        /// Set by the terminal event: `response.completed` or `response.incomplete`.
        public ChatCompletion.StopReasonType? StopReason { get; set; }

        /// The visible text an event adds. `response.failed` and `error` throw.
        public string Handle(JSONValue @event, bool beforeOutput)
        {
            switch (@event["type"]?.StringValue)
            {
                case "response.output_text.delta":
                {
                    var delta = @event["delta"]?.StringValue ?? "";
                    textBuilder.Append(delta);
                    return delta;
                }
                case "response.refusal.delta":
                    refusalBuilder.Append(@event["delta"]?.StringValue ?? "");
                    return "";
                case "response.completed" or "response.incomplete":
                {
                    var response = @event["response"];
                    if (response?["model"]?.StringValue is { } model) Model = model;
                    if (response?["usage"] is { } usage && usage.ObjectValue is not null) Usage = OpenAIResponsesWire.ToUsage(usage);
                    var refused = refusalBuilder.Length > 0 || ContainsRefusal(response);
                    StopReason = refused
                        ? ChatCompletion.StopReasonType.Refusal
                        : OpenAIResponsesWire.ToStopReason(
                            response?["status"]?.StringValue, response?["incomplete_details"]?["reason"]?.StringValue);
                    return "";
                }
                case "response.failed":
                {
                    var error = @event["response"]?["error"];
                    throw OpenAIResponsesWire.Failure(error?["code"]?.StringValue, error?["message"]?.StringValue, null, beforeOutput);
                }
                case "error":
                    throw OpenAIResponsesWire.Failure(
                        @event["code"]?.StringValue, @event["message"]?.StringValue, @event["param"]?.StringValue, beforeOutput);
                default:
                    return "";
            }
        }

        /// A refusal can also arrive whole, as a `refusal` content part of the output message.
        public static bool ContainsRefusal(JSONValue? response)
        {
            foreach (var item in response?["output"]?.ArrayValue ?? [])
            {
                foreach (var part in item["content"]?.ArrayValue ?? [])
                {
                    if (part["type"]?.StringValue == "refusal") return true;
                }
            }
            return false;
        }
    }

    public static ChatCompletion.StopReasonType ToStopReason(string? status, string? incompleteReason)
    {
        if (status == "completed") return ChatCompletion.StopReasonType.EndTurn;
        if (incompleteReason == "max_output_tokens") return ChatCompletion.StopReasonType.MaxTokens;
        if (incompleteReason == "content_filter") return ChatCompletion.StopReasonType.Refusal;
        return ChatCompletion.StopReasonType.Other;
    }

    /// `input_tokens` counts cached and newly cached tokens too; mapped to Claude's meaning
    /// (input excludes cache reads and writes). Reasoning tokens are already in `output_tokens`.
    public static Usage ToUsage(JSONValue json)
    {
        var input = (int)(json["input_tokens"]?.IntValue ?? 0);
        var cached = (int)(json["input_tokens_details"]?["cached_tokens"]?.IntValue ?? 0);
        var written = (int)(json["input_tokens_details"]?["cache_write_tokens"]?.IntValue ?? 0);
        return new Usage(inputTokens: Math.Max(0, input - cached - written), outputTokens: (int)(json["output_tokens"]?.IntValue ?? 0),
                         cacheReadTokens: cached, cacheWriteTokens: written);
    }

    /// An error inside a 200 stream, with the HTTP status its code stands for.
    public static AttemptFailure Failure(string? code, string? message, string? param, bool beforeOutput)
    {
        var status = code switch
        {
            "rate_limit_exceeded" or "insufficient_quota" => 429,
            "invalid_prompt" or "invalid_request_error" or "unsupported_parameter" or "invalid_value" => 400,
            _ => 500,
        };
        var text = message ?? "The response failed.";
        if (param is not null && !text.Contains(param, StringComparison.Ordinal)) text += $" ({param})";
        return new AttemptFailure(new AttemptFailure.KindType.Http(status, code, text, null), beforeOutput);
    }

    /// `{"error": {"message", "type", "param", "code"}}`. The parameter is added to the
    /// message when the message doesn't name it, so the fallbacks can match on it.
    public static AttemptFailure HttpFailure(int status, byte[] body, double? retryAfter)
    {
        var failure = OpenAICompatibleClient.HttpFailure(status, body, retryAfter);
        JSONValue? json = null;
        try
        {
            json = JSONValue.Parse(Encoding.UTF8.GetString(body));
        }
        catch (System.Text.Json.JsonException)
        {
        }
        if (json?["error"]?["param"]?.StringValue is { } param && failure.Kind is AttemptFailure.KindType.Http http
            && !http.Message.Contains(param, StringComparison.Ordinal))
        {
            failure.Kind = http with { Message = $"{http.Message} ({param})" };
        }
        return failure;
    }
}
