using OpenGrind.Core;

namespace OpenGrind.Session;

/// Fans one stream of values out to any number of subscribers.
///
/// The engine's snapshot stream and the model manager's status stream each allow one
/// consumer; the app (several views) and the CLI may want more. Each subscriber gets the
/// latest value straight away and then keeps only the newest unread value, so a slow
/// subscriber skips intermediate states instead of falling behind (the engine's own policy).
internal sealed class Broadcast<TElement>
{
    private readonly Lock gate = new();
    private readonly Dictionary<Guid, AsyncStreamSource<TElement>> subscribers = [];
    private (bool Has, TElement? Value) latest;
    private bool finished;

    public Broadcast() { }

    /// A new subscription. Finishes when the broadcast finishes (immediately if it already has). Leaving the loop that reads it
    /// (or cancelling it) ends the subscription, as `onTermination` does in Swift.
    public IAsyncEnumerable<TElement> Subscribe()
    {
        var source = AsyncStreamSource<TElement>.Newest(1);
        var id = Guid.NewGuid();
        bool isFinished;
        lock (gate)
        {
            if (latest.Has) source.Yield(latest.Value!);
            if (!finished) subscribers[id] = source;
            isFinished = finished;
        }
        if (isFinished) source.Finish();
        return Read(source, id);
    }

    private async IAsyncEnumerable<TElement> Read(AsyncStreamSource<TElement> source, Guid id,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken token = default)
    {
        try
        {
            await foreach (var value in source.StreamUntil(token)) yield return value;
        }
        finally
        {
            lock (gate) subscribers.Remove(id);
        }
    }

    public void Yield(TElement value)
    {
        List<AsyncStreamSource<TElement>> targets;
        lock (gate)
        {
            if (finished) return;
            latest = (true, value);
            targets = [.. subscribers.Values];
        }
        foreach (var subscriber in targets) subscriber.Yield(value);
    }

    public void Finish()
    {
        List<AsyncStreamSource<TElement>> targets;
        lock (gate)
        {
            finished = true;
            targets = [.. subscribers.Values];
            subscribers.Clear();
        }
        foreach (var subscriber in targets) subscriber.Finish();
    }

    public TElement? Latest
    {
        get { lock (gate) return latest.Has ? latest.Value : default; }
    }
}
