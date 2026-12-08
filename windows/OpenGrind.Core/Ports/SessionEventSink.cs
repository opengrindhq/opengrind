using System.Text;

namespace OpenGrind.Core;

/// Receives the session log as it happens. `Record` is called from the engine and must not block: implementations buffer or hand
/// off to their own queue.
public interface ISessionEventSink
{
    void Record(SessionEvent @event);
}

/// Keeps every event in memory. Used by tests, the CLI and the report builder.
public sealed class RecordingEventSink : ISessionEventSink
{
    private readonly Lock gate = new();
    private readonly List<SessionEvent> storage = [];

    public RecordingEventSink() { }

    public void Record(SessionEvent @event)
    {
        lock (gate) storage.Add(@event);
    }

    public List<SessionEvent> Events
    {
        get { lock (gate) return [.. storage]; }
    }
}

/// Appends events to a JSON Lines file (`events.jsonl`), one object per line.
public sealed class JSONLinesEventSink : ISessionEventSink
{
    private readonly Lock gate = new();
    private readonly FileStream handle;

    /// Creates the file if needed and appends to it.
    public JSONLinesEventSink(string path)
    {
        handle = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
    }

    public void Record(SessionEvent @event)
    {
        string line;
        try { line = @event.JsonLine(); }
        catch { return; }
        lock (gate)
        {
            // A full disk shouldn't take the interview down; the log is best effort.
            try
            {
                var bytes = Encoding.UTF8.GetBytes(line + "\n");
                handle.Write(bytes, 0, bytes.Length);
                handle.Flush();
            }
            catch { }
        }
    }

    public void Close()
    {
        lock (gate)
        {
            try { handle.Close(); } catch { }
        }
    }
}
