using System.Runtime.CompilerServices;
using System.Threading.Channels;
using OpenGrind.Core;

namespace OpenGrind.LLM;

/// Where a client's `Run` puts the events it produces: Swift's `AsyncThrowingStream.Continuation`.
internal sealed class ChatContinuation
{
    private readonly ChannelWriter<ChatEvent> writer;

    internal ChatContinuation(ChannelWriter<ChatEvent> writer)
    {
        this.writer = writer;
    }

    public void Yield(ChatEvent @event) => writer.TryWrite(@event);
}

/// Swift's `AsyncThrowingStream { continuation in Task { ... } }` with `onTermination = { task.cancel() }`: the work runs on its
/// own task and puts events in an unbounded queue; the consumer reads them in order, then sees the work's error, if any. Ending
/// the consumer early (a `break`, a dropped enumerator) cancels the work, whose HTTP stream then stops.
internal static class ChatStream
{
    public static async IAsyncEnumerable<ChatEvent> Run(
        Func<ChatContinuation, CancellationToken, Task> work, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var channel = Channel.CreateUnbounded<ChatEvent>(new UnboundedChannelOptions { SingleReader = true, SingleWriter = true });
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var continuation = new ChatContinuation(channel.Writer);
        _ = Task.Run(async () =>
        {
            try
            {
                await work(continuation, cts.Token);
                channel.Writer.TryComplete();
            }
            catch (Exception error)
            {
                channel.Writer.TryComplete(error);
            }
        }, CancellationToken.None);
        try
        {
            await foreach (var @event in channel.Reader.ReadAllAsync(cancellationToken)) yield return @event;
        }
        finally
        {
            cts.Cancel();
        }
    }
}
