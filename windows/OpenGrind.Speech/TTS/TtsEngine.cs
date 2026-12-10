using System.Threading.Channels;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// Mono PCM audio.
public sealed record TtsAudio(float[] Samples, double SampleRate)
{
    public double Duration => Samples.Length / SampleRate;
}

/// A text-to-speech engine that streams audio for one sentence at a time. The output layer calls `Synthesize` once per sentence as the
/// talker streams, and schedules each piece as soon as it arrives; engines that can't stream yield one piece.
public interface ISpeechEngine : ITTSEngine
{
    /// The weights the voice is rendered with, when they can change under the same voice name (Pocket TTS's English pack); part of
    /// phrase-cache keys, so audio from older weights is never replayed. Empty for engines whose voices don't change.
    string WeightsID => "";
    /// Rate of the samples `Synthesize` yields.
    double SampleRate { get; }
    /// Sentences with fewer words than this are joined to the next sentence of the line before they are synthesised, for an engine that
    /// says short sentences badly. 0: every sentence is synthesised on its own.
    int ShortestSentenceWords => 0;
    /// Audio for `text`, in order, as soon as each piece is ready. Cancelling `cancellationToken` stops synthesis.
    IAsyncEnumerable<float[]> Synthesize(string text, CancellationToken cancellationToken = default);
}

public static class SpeechEngineExtensions
{
    /// Collects a whole sentence.
    public static async Task<TtsAudio> Render(this ISpeechEngine engine, string text, CancellationToken cancellationToken = default)
    {
        var samples = new List<float>();
        await foreach (var piece in engine.Synthesize(text, cancellationToken).ConfigureAwait(false)) samples.AddRange(piece);
        return new TtsAudio([.. samples], engine.SampleRate);
    }

    /// An async stream fed by `body` on a worker that stops when the consumer cancels.
    public static IAsyncEnumerable<float[]> Producing(Action<Action<float[]>, CancellationToken> body, CancellationToken cancellationToken) =>
        Read(body, cancellationToken);

    private static async IAsyncEnumerable<float[]> Read(
        Action<Action<float[]>, CancellationToken> body, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var channel = Channel.CreateUnbounded<float[]>(new UnboundedChannelOptions { SingleReader = true, SingleWriter = true });
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        // Its own thread: a sentence's synthesis blocks for seconds, and on a thread-pool thread it leaves one fewer for the work that
        // hands its audio on (on two cores the pool ran short and finished pieces waited up to a second, and the voice broke up).
        var worker = Task.Factory.StartNew(() =>
        {
            try { body(piece => channel.Writer.TryWrite(piece), stop.Token); channel.Writer.TryComplete(); }
            catch (Exception error) { channel.Writer.TryComplete(error); }
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        try
        {
            while (await channel.Reader.WaitToReadAsync(cancellationToken).ConfigureAwait(false))
                while (channel.Reader.TryRead(out var piece)) yield return piece;
        }
        finally
        {
            stop.Cancel();
            await worker.ConfigureAwait(false);
        }
    }
}

public sealed class TtsFailure(string message) : Exception(message)
{
    public static TtsFailure NotPrepared(string detail) => new($"Text-to-speech isn't ready: {detail}.");
}
