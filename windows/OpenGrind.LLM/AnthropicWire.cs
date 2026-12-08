using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// Builds Claude Messages API request bodies from `ChatRequest`. Pure functions, so the
/// exact wire shape is unit-testable without a network.
internal static class AnthropicWire
{
    /// Beta header for turn-scoped system messages (`clear_at`).
    public const string ClearAtBeta = "mid-conversation-system-clear-at-2026-08-21";
    /// The API allows at most four `cache_control` breakpoints per request.
    public const int MaxCacheBreakpoints = 4;

    public abstract record Shape
    {
        private Shape() { }

        /// `POST /v1/messages` with `"stream": true`.
        public sealed record Streaming : Shape;
        /// Non-streaming, to write the prompt cache. `max_tokens: 0` is rejected together
        /// with `stream: true` and with `output_config.format`, so both are left out.
        public sealed record PrimeCache(int MaxTokens) : Shape;
    }

    public sealed record Rendered
    {
        public JSONValue Body { get; set; }
        public List<string> Betas { get; set; }

        public Rendered(JSONValue body, List<string> betas)
        {
            Body = body; Betas = betas;
        }

        /// Sorted keys: identical requests serialize to identical bytes, which keeps
        /// request logs diffable when hunting a cache invalidator.
        public byte[] Data => Encoding.UTF8.GetBytes(Body.CompactText);
    }

    public static Rendered Render(ChatRequest request, SystemMessageMode mode, Shape shape)
    {
        if (request.Messages.Count > 0 && request.Messages[^1].Role == ChatMessage.RoleType.Assistant)
        {
            throw new ChatModelError.UnsupportedFeature(
                "assistant prefill: the last message is an assistant turn, which current Claude models reject");
        }
        var profile = AnthropicModelProfile.ForModel(request.Model);

        var wire = SystemMessageFolding.Fold(SystemMessageFolding.WireMessages(request.Messages), mode);
        ValidatePlacement(wire);
        var system = request.System.Select(b => new WireBlock(new ContentBlock.Text(b.Text), b.Cache)).ToList();
        CapCacheBreakpoints(system, wire);

        var body = new Dictionary<string, JSONValue>
        {
            ["model"] = request.Model,
            ["messages"] = wire.Select(RenderMessage).ToList(),
        };
        var renderedSystem = system.Select(RenderBlock).OfType<JSONValue>().ToList();
        if (renderedSystem.Count > 0) body["system"] = renderedSystem;
        if (ThinkingField(request, profile) is { } thinking) body["thinking"] = thinking;
        if (request.StopSequences.Count > 0) body["stop_sequences"] = request.StopSequences.Select(s => (JSONValue)s).ToList();

        var outputConfig = new Dictionary<string, JSONValue>();
        if (request.Effort is { } effort) outputConfig["effort"] = RawEnum.Of(effort);

        switch (shape)
        {
            case Shape.Streaming:
                body["stream"] = true;
                body["max_tokens"] = (long)request.MaxTokens;
                if (request.JsonSchema is { } schema)
                    outputConfig["format"] = new Dictionary<string, JSONValue> { ["type"] = "json_schema", ["schema"] = schema };
                break;
            case Shape.PrimeCache prime:
                body["max_tokens"] = (long)prime.MaxTokens;
                break;
        }
        if (outputConfig.Count > 0) body["output_config"] = outputConfig;

        var betas = wire.Any(m => m.Role == ChatMessage.RoleType.System && m.TurnScoped) ? new List<string> { ClearAtBeta } : [];
        return new Rendered(body, betas);
    }

    // MARK: - Pieces

    private static JSONValue? ThinkingField(ChatRequest request, AnthropicModelProfile profile)
    {
        switch (request.Thinking)
        {
            case ThinkingMode.ProviderDefault:
                return null;
            case ThinkingMode.Adaptive:
                return new Dictionary<string, JSONValue> { ["type"] = "adaptive" };
            case ThinkingMode.Disabled:
                string type;
                switch (profile.ThinkingOff)
                {
                    case AnthropicModelProfile.ThinkingOffType.AlwaysOn: return null;
                    case AnthropicModelProfile.ThinkingOffType.Disabled: type = "disabled"; break;
                    case AnthropicModelProfile.ThinkingOffType.BetweenTools: type = "between_tools"; break;
                    default: throw new ArgumentOutOfRangeException(nameof(profile));
                }
                if (profile.MaxEffortWithThinkingOff is { } cap && request.Effort is { } effort && effort.Rank > cap.Rank)
                {
                    throw new ChatModelError.UnsupportedFeature(
                        $"{request.Model} accepts thinking off only at effort {RawEnum.Of(cap)} or lower, not {RawEnum.Of(effort)}");
                }
                return new Dictionary<string, JSONValue> { ["type"] = type };
            default:
                throw new ArgumentOutOfRangeException(nameof(request));
        }
    }

    private static JSONValue RenderMessage(WireMessage message)
    {
        var @out = new Dictionary<string, JSONValue> { ["role"] = RawEnum.Of(message.Role) };
        if (message.Role == ChatMessage.RoleType.System)
        {
            // The documented form is a plain string; blocks are only needed to carry a
            // cache breakpoint (never present on a turn-scoped message) or several blocks.
            if (message.Blocks.Count == 1 && message.Blocks[0].Content is ContentBlock.Text text && !message.Blocks[0].Cache)
                @out["content"] = text.Value;
            else
                @out["content"] = message.Blocks.Select(RenderBlock).OfType<JSONValue>().ToList();
            if (message.TurnScoped) @out["clear_at"] = "next_user_message";
        }
        else
        {
            @out["content"] = message.Blocks.Select(RenderBlock).OfType<JSONValue>().ToList();
        }
        return @out;
    }

    /// Text becomes a text block (empty text is dropped: the API rejects empty text
    /// blocks). Raw blocks go out verbatim; only a breakpoint is ever added to one, and
    /// never to a thinking block (see `SystemMessageFolding.CanCarryCacheControl`).
    private static JSONValue? RenderBlock(WireBlock block)
    {
        switch (block.Content)
        {
            case ContentBlock.Text text:
            {
                if (text.Value.Length == 0) return null;
                var @object = new Dictionary<string, JSONValue> { ["type"] = "text", ["text"] = text.Value };
                if (block.Cache) @object["cache_control"] = Ephemeral;
                return @object;
            }
            case ContentBlock.Image image:
            {
                var @object = new Dictionary<string, JSONValue>
                {
                    ["type"] = "image",
                    ["source"] = new Dictionary<string, JSONValue>
                    {
                        ["type"] = "base64", ["media_type"] = image.MediaType, ["data"] = Convert.ToBase64String(image.Data),
                    },
                };
                if (block.Cache) @object["cache_control"] = Ephemeral;
                return @object;
            }
            case ContentBlock.Raw raw:
                if (block.Cache && raw.Value is JSONValue.Object json)
                {
                    var @object = new Dictionary<string, JSONValue>(json.Value) { ["cache_control"] = Ephemeral };
                    return @object;
                }
                return raw.Value;
            default:
                return null;
        }
    }

    private static readonly JSONValue Ephemeral = new Dictionary<string, JSONValue> { ["type"] = "ephemeral" };

    /// A system message must follow a user message and be the last message or be followed
    /// by an assistant message (it can't be first). Checked here so that a malformed
    /// conversation fails loudly instead of being mistaken for "this model doesn't support
    /// system messages" and pushing the client into its fallback for good.
    private static void ValidatePlacement(List<WireMessage> messages)
    {
        for (var i = 0; i < messages.Count; i++)
        {
            if (messages[i].Role != ChatMessage.RoleType.System) continue;
            var before = messages.Take(i).LastOrDefault(m => m.Role != ChatMessage.RoleType.System);
            var after = messages.Skip(i + 1).FirstOrDefault(m => m.Role != ChatMessage.RoleType.System);
            if (!(before?.Role == ChatMessage.RoleType.User && (after is null || after.Role == ChatMessage.RoleType.Assistant)))
            {
                throw new ChatModelError.UnsupportedFeature(
                    $"messages[{i}]: a system message must follow a user message and be last or followed by an assistant message");
            }
        }
    }

    /// Keeps at most four breakpoints: every system one first (that prefix is the most
    /// valuable and never moves), then the latest message ones.
    private static void CapCacheBreakpoints(List<WireBlock> system, List<WireMessage> messages)
    {
        var budget = MaxCacheBreakpoints;
        for (var i = 0; i < system.Count; i++)
        {
            if (!system[i].Cache) continue;
            if (budget > 0) budget--; else system[i] = system[i] with { Cache = false };
        }
        for (var m = messages.Count - 1; m >= 0; m--)
        {
            var blocks = messages[m].Blocks;
            for (var b = blocks.Count - 1; b >= 0; b--)
            {
                if (!blocks[b].Cache) continue;
                if (budget > 0) budget--; else blocks[b] = blocks[b] with { Cache = false };
            }
        }
    }
}
