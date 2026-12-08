using System.Text;

namespace OpenGrind.LLM;

/// Removes `<think>…</think>` spans from streamed text, for local reasoning models that
/// write their chain of thought inline. Stream-safe: a tag split across chunks is held
/// back until it can be recognised, and text inside a span is never emitted.
internal sealed class ThinkTagFilter
{
    public const string Open = "<think>";
    public const string Close = "</think>";

    private bool inside;
    private string pending = "";
    /// Models put a blank line after `</think>`; it would reach TTS as leading silence.
    private bool skipLeadingWhitespace;

    /// - Parameter startsInside: For chat templates that already open `<think>` in the
    ///   prompt, so the output begins mid-thought and only the closing tag appears.
    public ThinkTagFilter(bool startsInside = false)
    {
        inside = startsInside;
    }

    /// Feeds a chunk; returns the visible text it completes.
    public string Feed(string chunk)
    {
        var buffer = pending + chunk;
        pending = "";
        var visible = new StringBuilder();
        while (true)
        {
            var tag = inside ? Close : Open;
            var at = buffer.IndexOf(tag, StringComparison.Ordinal);
            if (at >= 0)
            {
                if (!inside) visible.Append(Emit(buffer[..at]));
                buffer = buffer[(at + tag.Length)..];
                inside = !inside;
                if (!inside) skipLeadingWhitespace = true;
                continue;
            }
            // Hold back a tail that could be the start of the tag we're looking for.
            var held = LongestSuffix(buffer, tag);
            pending = buffer[(buffer.Length - held)..];
            if (!inside) visible.Append(Emit(buffer[..(buffer.Length - held)]));
            return visible.ToString();
        }
    }

    /// Flushes held-back text at the end of the stream. An unclosed `<think>` swallows the
    /// rest: showing half a thought is worse than showing nothing.
    public string Finish()
    {
        var text = inside ? "" : Emit(pending);
        pending = "";
        return text;
    }

    private string Emit(string text)
    {
        if (!skipLeadingWhitespace) return text;
        var trimmed = TextElements.DropWhileWhitespace(text);
        if (trimmed.Length > 0) skipLeadingWhitespace = false;
        return trimmed;
    }

    private static int LongestSuffix(string text, string tag)
    {
        for (var length = Math.Min(tag.Length - 1, text.Length); length >= 1; length--)
        {
            if (text.EndsWith(tag[..length], StringComparison.Ordinal)) return length;
        }
        return 0;
    }
}
