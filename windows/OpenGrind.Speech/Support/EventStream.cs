using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace OpenGrind.Speech;

/// Swift's `AsyncStream.makeStream`: values go in with `Yield` from any thread, come out as one `IAsyncEnumerable` that ends after `Finish`.
/// (`OpenGrind.Core` has the same thing, internal to it.)
public sealed class EventStream<T>
{
    private readonly Channel<T> channel = Channel.CreateUnbounded<T>(new UnboundedChannelOptions { SingleReader = true });

    public void Yield(T value) => channel.Writer.TryWrite(value);

    public void Finish() => channel.Writer.TryComplete();

    public IAsyncEnumerable<T> Stream => Read(CancellationToken.None);

    private async IAsyncEnumerable<T> Read([EnumeratorCancellation] CancellationToken token = default)
    {
        while (await channel.Reader.WaitToReadAsync(token).ConfigureAwait(false))
            while (channel.Reader.TryRead(out var value)) yield return value;
    }
}
