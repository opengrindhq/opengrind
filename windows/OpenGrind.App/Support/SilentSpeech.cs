using OpenGrind.Core;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// A mouth that makes no sound: it runs each sentence through its engine, throws the audio away, and reports the line as heard at the pace of
/// that audio. The demo's voice sample (the demo plays nothing) and, with a fake engine, the speakers in tests.
public sealed class SilentSpeechOutput : ISpeechOutput
{
    private readonly EventStream<PlaybackEvent> stream = new();
    public IAsyncEnumerable<PlaybackEvent> Events => stream.Stream;
    private readonly ISpeechEngine engine;
    private readonly SystemClock clock = new();
    private readonly Lock gate = new();
    private (Guid Id, CancellationTokenSource Cancel)? line;
    private List<string> heard = [];

    public SilentSpeechOutput(ISpeechEngine engine)
    {
        this.engine = engine;
    }

    public Task Prepare(List<string> phrases) => Task.CompletedTask;

    /// One line at a time: a new one replaces the one playing.
    public async Task Speak(Guid id, IAsyncEnumerable<string> chunks)
    {
        await Stop(null).ConfigureAwait(false);
        var cancel = new CancellationTokenSource();
        lock (gate)
        {
            heard = [];
            line = (id, cancel);
        }
        _ = Task.Run(() => Play(id, chunks, cancel.Token));
    }

    public Task Stop(Guid? id)
    {
        (Guid Id, CancellationTokenSource Cancel) stopped;
        string text;
        lock (gate)
        {
            if (line is not { } current || (id is not null && id != current.Id)) return Task.CompletedTask;
            stopped = current;
            line = null;
            text = string.Join(" ", heard);
        }
        stopped.Cancel.Cancel();
        stream.Yield(new PlaybackEvent.Finished(stopped.Id, text, false, clock.Now));
        return Task.CompletedTask;
    }

    private async Task Play(Guid id, IAsyncEnumerable<string> chunks, CancellationToken token)
    {
        var started = false;
        try
        {
            await foreach (var text in chunks.WithCancellation(token).ConfigureAwait(false))
            {
                try
                {
                    await foreach (var piece in engine.Synthesize(text, token).ConfigureAwait(false))
                    {
                        token.ThrowIfCancellationRequested();
                        if (!started && piece.Length > 0)
                        {
                            started = true;
                            stream.Yield(new PlaybackEvent.Started(id, clock.Now));
                        }
                        await Task.Delay(TimeSpan.FromSeconds(piece.Length / engine.SampleRate), token).ConfigureAwait(false);
                    }
                }
                catch (OperationCanceledException) { return; } // `Stop` said `Finished`
                catch { continue; } // the engine failed on this sentence: it goes unheard
                string soFar;
                lock (gate)
                {
                    if (line?.Id != id) return;
                    heard.Add(text);
                    soFar = string.Join(" ", heard);
                }
                stream.Yield(new PlaybackEvent.Progress(id, soFar, clock.Now));
            }
        }
        catch (OperationCanceledException) { return; }
        string all;
        lock (gate)
        {
            if (line?.Id != id) return;
            line = null;
            all = string.Join(" ", heard);
        }
        stream.Yield(new PlaybackEvent.Finished(id, all, started, clock.Now));
    }
}

/// The demo's voice: silence as long as the sentence would take to say (0.065 s a character, the pace `HeardText` assumes).
public sealed class SilentTTS : ISpeechEngine
{
    public string EngineID => "silent";
    public string VoiceID => "silent";
    public double SampleRate => 24_000.0;

    public Task Prepare() => Task.CompletedTask;

    public async IAsyncEnumerable<float[]> Synthesize(string text, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await Task.Yield();
        var samples = (int)(text.Length * 0.065 * SampleRate);
        // A tiny value, not zero, so "started" means what it does on a real mouth.
        var piece = new float[samples];
        Array.Fill(piece, 1e-4f);
        yield return piece;
    }
}
