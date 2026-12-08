using System.Text;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// How a client sends `ChatMessage`s whose role is `.system` (mid-conversation operator
/// messages). Ordered from most to least native; a client only ever
/// moves forward along it.
public enum SystemMessageMode
{
    /// `role: "system"` messages, turn-scoped ones with `clear_at` and the beta header.
    Native = 0,
    /// Durable system messages stay native; turn-scoped ones are folded into the user
    /// turn they follow. For accounts where the `clear_at` beta is not enabled.
    FoldTurnScoped = 1,
    /// Every system message is folded into the user turn it follows. For models or
    /// servers without mid-conversation system messages.
    FoldAll = 2,
}

internal static class SystemMessageModeExtensions
{
    extension(SystemMessageMode mode)
    {
        internal bool Folds(WireMessage message)
        {
            if (message.Role != ChatMessage.RoleType.System) return false;
            return mode switch
            {
                SystemMessageMode.Native => false,
                SystemMessageMode.FoldTurnScoped => message.TurnScoped,
                SystemMessageMode.FoldAll => true,
                _ => throw new ArgumentOutOfRangeException(nameof(mode)),
            };
        }
    }
}

/// A content block plus whether a cache breakpoint sits on it. `ChatMessage` marks
/// breakpoints per message; on the wire they belong to one block, and folding moves
/// blocks between messages, so the renderers work on this flatter form.
internal record struct WireBlock(ContentBlock Content, bool Cache = false);

/// A struct in Swift: a copy changes alone. Here a message that is put in a second list is copied first (`Copy`), so changing the
/// copy's blocks never reaches the first list.
internal sealed record WireMessage
{
    public ChatMessage.RoleType Role { get; set; }
    public List<WireBlock> Blocks { get; set; }
    public bool TurnScoped { get; set; }

    public WireMessage(ChatMessage.RoleType role, List<WireBlock> blocks, bool turnScoped)
    {
        Role = role; Blocks = blocks; TurnScoped = turnScoped;
    }

    public WireMessage Copy() => new(Role, [.. Blocks], TurnScoped);
}

internal static class SystemMessageFolding
{
    /// The wrapper used for operator text that has to travel inside a user turn. Earlier
    /// copies stay in the history, so the model has to be told (the talker prompt's job) that
    /// a wrapped block is never the candidate's words and only the newest one is current. The
    /// tag name is part of that sentence: change both together.
    public static string Wrap(string text) => $"<interviewer_state>\n{text}\n</interviewer_state>";

    /// Converts messages to wire form, placing each message's cache breakpoint on its last
    /// block that can carry one. A breakpoint asked for on a turn-scoped system message
    /// moves to the user turn before it: the API rejects `cache_control` on a turn-scoped
    /// message and documents the preceding user turn as the place for it.
    public static List<WireMessage> WireMessages(List<ChatMessage> messages)
    {
        var @out = new List<WireMessage>();
        foreach (var message in messages)
        {
            var wire = new WireMessage(
                message.Role, message.Content.Select(c => new WireBlock(c)).ToList(),
                message.Role == ChatMessage.RoleType.System && message.TurnScoped);
            if (message.CacheBreakpoint)
            {
                if (wire.TurnScoped)
                {
                    var u = @out.FindLastIndex(m => m.Role == ChatMessage.RoleType.User);
                    if (u >= 0) MarkLastCacheable(@out[u]);
                }
                else
                {
                    MarkLastCacheable(wire);
                }
            }
            @out.Add(wire);
        }
        return @out;
    }

    /// Folds the system messages `mode` selects into the user turn they follow, as a text
    /// block wrapped in `<interviewer_state>`. Earlier copies stay where they were, so the
    /// history stays append-only and the prompt cache keeps matching (the documented
    /// no-beta form of a per-turn reminder). Adjacent user turns produced by folding are
    /// merged so roles still alternate.
    public static List<WireMessage> Fold(List<WireMessage> messages, SystemMessageMode mode)
    {
        if (mode == SystemMessageMode.Native) return messages;
        var @out = new List<WireMessage>();
        foreach (var message in messages)
        {
            if (mode.Folds(message))
            {
                var text = PlainText(message.Blocks.Select(b => b.Content));
                var cache = message.Blocks.Any(b => b.Cache);
                var block = new WireBlock(new ContentBlock.Text(Wrap(text)), cache);
                if (@out.Count > 0 && @out[^1].Role == ChatMessage.RoleType.User)
                    @out[^1].Blocks.Add(block);
                else
                    @out.Add(new WireMessage(ChatMessage.RoleType.User, [block], turnScoped: false));
            }
            else if (message.Role == ChatMessage.RoleType.User && @out.Count > 0 && @out[^1].Role == ChatMessage.RoleType.User)
            {
                @out[^1].Blocks.AddRange(message.Blocks);
            }
            else
            {
                @out.Add(message.Copy());
            }
        }
        return @out;
    }

    /// The text of a message: `.text` blocks and raw blocks of type `text`, in order.
    public static string PlainText(IEnumerable<ContentBlock> blocks)
    {
        var text = new StringBuilder();
        foreach (var block in blocks)
        {
            switch (block)
            {
                case ContentBlock.Text t: text.Append(t.Value); break;
                case ContentBlock.Image: break;
                case ContentBlock.Raw raw:
                    if (raw.Value["type"]?.StringValue == "text" && raw.Value["text"]?.StringValue is { } piece) text.Append(piece);
                    break;
            }
        }
        return text.ToString();
    }

    private static void MarkLastCacheable(WireMessage message)
    {
        var i = message.Blocks.FindLastIndex(b => CanCarryCacheControl(b.Content));
        if (i >= 0) message.Blocks[i] = message.Blocks[i] with { Cache = true };
    }

    /// Thinking blocks must be replayed byte-for-byte, so a breakpoint never goes on one;
    /// empty text blocks are dropped by the renderer, so it can't go there either.
    public static bool CanCarryCacheControl(ContentBlock block)
    {
        switch (block)
        {
            case ContentBlock.Text t: return t.Value.Length > 0;
            case ContentBlock.Image: return true;
            case ContentBlock.Raw raw:
                var type = raw.Value["type"]?.StringValue;
                return raw.Value.ObjectValue is not null && type != "thinking" && type != "redacted_thinking";
            default: return false;
        }
    }
}
