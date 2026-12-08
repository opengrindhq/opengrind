using System.Text;

namespace OpenGrind.LLM;

/// An incremental parser for `text/event-stream` bodies (the WHATWG server-sent events
/// format), fed with chunks that may split anywhere: inside a line, inside a UTF-8
/// sequence, or between the `\r` and `\n` of a CRLF.
///
/// It splits on bytes rather than characters, which is safe because `\r` and `\n` never
/// occur inside a multi-byte UTF-8 sequence; a line is only decoded once it is complete.
///
/// A class where Swift has a struct: every caller keeps one parser and feeds it.
internal sealed class SSEParser
{
    internal sealed record Event
    {
        /// The `event:` field, if the server sent one.
        public string? Name { get; set; }
        /// The `data:` lines joined with `\n`.
        public string Data { get; set; }

        public Event(string? name, string data)
        {
            Name = name; Data = data;
        }
    }

    private readonly List<byte> line = [];
    private bool previousByteWasCR;
    private bool atStreamStart = true;
    private string? eventName;
    private readonly List<string> dataLines = [];

    /// Consumes a chunk and returns the events it completed.
    public List<Event> Feed(ReadOnlySpan<byte> chunk)
    {
        var events = new List<Event>();
        foreach (var @byte in chunk)
        {
            if (@byte == 0x0A && previousByteWasCR)
            {
                // The LF of a CRLF whose CR ended the line already.
                previousByteWasCR = false;
            }
            else if (@byte == 0x0A || @byte == 0x0D)
            {
                previousByteWasCR = @byte == 0x0D;
                if (EndLine() is { } @event) events.Add(@event);
            }
            else
            {
                previousByteWasCR = false;
                line.Add(@byte);
            }
        }
        return events;
    }

    /// Flushes what is left when the body ends. The spec says to drop an event that was
    /// never terminated by a blank line; we dispatch it instead, so a server that forgets
    /// the final blank line doesn't lose its last event (`message_stop`, `[DONE]`).
    public List<Event> Finish()
    {
        var events = new List<Event>();
        if (line.Count > 0 && EndLine() is { } ended) events.Add(ended);
        if (Dispatch() is { } dispatched) events.Add(dispatched);
        return events;
    }

    private Event? EndLine()
    {
        var bytes = line.ToArray();
        line.Clear();
        var start = 0;
        if (atStreamStart)
        {
            atStreamStart = false;
            // A UTF-8 byte order mark at the very start of the stream is ignored.
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF) start = 3;
        }
        if (bytes.Length - start == 0) return Dispatch();
        var text = Encoding.UTF8.GetString(bytes, start, bytes.Length - start);
        if (text.StartsWith(':')) return null;  // comment / keep-alive
        string field;
        string value;
        var colon = text.IndexOf(':');
        if (colon >= 0)
        {
            field = text[..colon];
            value = text[(colon + 1)..];
            if (value.StartsWith(' ')) value = value[1..];
        }
        else
        {
            field = text;
            value = "";
        }
        switch (field)
        {
            case "event": eventName = value; break;
            case "data": dataLines.Add(value); break;
            default: break;  // `id` and `retry` don't matter for one-shot request streams
        }
        return null;
    }

    private Event? Dispatch()
    {
        var name = eventName;
        var lines = dataLines.ToList();
        eventName = null;
        dataLines.Clear();
        if (lines.Count == 0) return null;
        return new Event(name, string.Join("\n", lines));
    }
}
