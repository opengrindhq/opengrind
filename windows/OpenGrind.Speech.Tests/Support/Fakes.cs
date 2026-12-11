using OpenGrind.Core;
using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

/// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac with every
/// core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
public static class Hang
{
    public static readonly TimeSpan Limit = TimeSpan.FromSeconds(240);

    /// Polls `condition` until it holds, failing the test as hung after `Limit`. The Mac's `eventually`.
    public static async Task Eventually(string what, Func<Task<bool>> condition)
    {
        var deadline = DateTime.UtcNow + Limit;
        while (!await condition())
        {
            if (DateTime.UtcNow > deadline) throw new TimeoutException($"Waited for {what} and it never came.");
            await Task.Delay(10);
        }
    }
}

public static class Audio
{
    /// "Speech" for pipeline tests: a 220 Hz tone at −20 dBFS. The fakes below treat it as voice.
    public static float[] Tone(double seconds, float amplitude = 0.14f, double frequency = 220, double rate = 16_000) =>
        Enumerable.Range(0, (int)(seconds * rate)).Select(i => (float)Math.Sin(2 * Math.PI * frequency * i / rate) * amplitude).ToArray();

    public static float[] Silence(double seconds, double rate = 16_000) => new float[(int)(seconds * rate)];

    public static float[] Concat(params float[][] parts) => parts.SelectMany(p => p).ToArray();
}

/// Behaves like Silero on the measured boundary cases: a window scores 1.0 once at least ~70 ms of it is voice, 0.1 otherwise.
public sealed class FakeVoice(float score = 1.0f) : IVoiceProbabilityModel
{
    public int WindowSamples => 4096;

    public Task<float> Probability(float[] window, int end)
    {
        // The test tone is above 0.02 for ~90% of its samples, so 1000 loud samples ≈ 70 ms of it.
        var loud = window.Count(s => Math.Abs(s) > 0.02f);
        return Task.FromResult(loud >= 1000 ? score : 0.1f);
    }
}

/// One word per 0.4 s of voice; end of utterance 0.3 s after the voice stops.
public sealed class FakeStreaming : IStreamingTranscriber
{
    private int voiced, quietAfterVoice;
    public List<string> Vocabulary { get; private set; } = [];
    public int Resets { get; private set; }

    public Task SetVocabulary(List<string> terms)
    {
        Vocabulary = terms;
        return Task.CompletedTask;
    }

    public Task<StreamingTranscript> Append(float[] samples)
    {
        for (var start = 0; start < samples.Length; start += 160)
        {
            var slice = samples.AsSpan(start, Math.Min(160, samples.Length - start));
            var loud = false;
            foreach (var s in slice) if (Math.Abs(s) > 0.02f) loud = true;
            if (loud)
            {
                voiced += slice.Length;
                quietAfterVoice = 0;
            }
            else if (voiced > 0) quietAfterVoice += slice.Length;
        }
        var words = voiced / 6_400;
        return Task.FromResult(new StreamingTranscript(string.Join(" ", Enumerable.Repeat("word", words)), voiced > 0 && quietAfterVoice >= 4_800));
    }

    public Task Reset()
    {
        voiced = 0;
        quietAfterVoice = 0;
        Resets++;
        return Task.CompletedTask;
    }
}

public sealed class FixedTurnEnd(double value) : ITurnEndModel
{
    public Task<double> Probability(float[] turnAudio) => Task.FromResult(value);
}

/// Smart Turn that takes 300 ms, to let the speech resume while it's still thinking.
public sealed class SlowTurnEnd : ITurnEndModel
{
    public async Task<double> Probability(float[] turnAudio)
    {
        await Task.Delay(300);
        return 0.9;
    }
}

/// "Decodes" by reporting how much audio it was given, so tests can check what it saw.
public sealed class FakeTranscriber : ITurnTranscriber
{
    private readonly List<int> calls = [];
    public List<int> Calls { get { lock (calls) return [.. calls]; } }
    public List<string> Vocabulary { get; private set; } = [];

    public Task<string> Transcribe(float[] samples)
    {
        lock (calls) calls.Add(samples.Length);
        return Task.FromResult($"audio {samples.Length}");
    }

    public async Task<RecognizedTurn> Recognize(float[] samples) => new(await Transcribe(samples), null);

    public Task SetVocabulary(List<string> terms)
    {
        Vocabulary = terms;
        return Task.CompletedTask;
    }
}

/// `FakeTranscriber`, but no call finishes until the test opens it, so a test decides when a re-decode comes back. A call whose turn ends
/// while it waits gives up.
public sealed class GatedTranscriber : ITurnTranscriber
{
    private readonly List<int> calls = [];
    private readonly TaskCompletionSource opened = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int cancelled;
    public List<int> Calls { get { lock (calls) return [.. calls]; } }
    public int Cancelled => Volatile.Read(ref cancelled);

    public void Open() => opened.TrySetResult();

    public async Task<string> Transcribe(float[] samples) => (await Recognize(samples, CancellationToken.None)).Text;

    public Task<RecognizedTurn> Recognize(float[] samples) => Recognize(samples, CancellationToken.None);

    public async Task<RecognizedTurn> Recognize(float[] samples, CancellationToken cancel)
    {
        lock (calls) calls.Add(samples.Length);
        try
        {
            await opened.Task.WaitAsync(cancel);
        }
        catch (OperationCanceledException)
        {
            Interlocked.Increment(ref cancelled);
            throw;
        }
        return new RecognizedTurn($"audio {samples.Length}", null);
    }
}

/// `FakeTranscriber` taking `secondsPerSecond` of real time per second of audio, as a slow machine's decoder does.
public sealed class SlowTranscriber(double secondsPerSecond) : ITurnTranscriber
{
    private readonly List<int> calls = [];
    public List<int> Calls { get { lock (calls) return [.. calls]; } }

    public async Task<string> Transcribe(float[] samples)
    {
        lock (calls) calls.Add(samples.Length);
        await Task.Delay(TimeSpan.FromSeconds(samples.Length / 16_000.0 * secondsPerSecond));
        return $"audio {samples.Length}";
    }

    public async Task<RecognizedTurn> Recognize(float[] samples) => new(await Transcribe(samples), null);
}

/// A TTS engine that "speaks" a 300 Hz tone, 60 ms per character, in 80 ms pieces like Pocket TTS, with 40 ms of leading silence.
public class ToneTts(string engineID = "tone", string voiceID = "a", double sampleRate = 24_000) : ISpeechEngine
{
    public string EngineID { get; } = engineID;
    public string VoiceID { get; } = voiceID;
    public double SampleRate { get; } = sampleRate;
    public int ShortestSentenceWords { get; set; }
    public TimeSpan PieceDelay { get; set; } = TimeSpan.FromMilliseconds(5);
    /// Seconds of audio in each piece, and in the first one (an engine that hands its first audio on sooner than the rest).
    public double PieceSeconds { get; set; } = 0.08;
    public double? FirstPieceSeconds { get; set; }
    /// Every text it was asked to say, in order.
    public List<string> Said { get; } = [];

    public Task Prepare() => Task.CompletedTask;

    public virtual async IAsyncEnumerable<float[]> Synthesize(string text, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        lock (Said) Said.Add(text);
        var lead = new float[(int)(0.04 * SampleRate)];
        var body = Audio.Tone(text.Length * 0.06, 0.3f, 300, SampleRate);
        var all = Audio.Concat(lead, body);
        int piece = (int)(PieceSeconds * SampleRate), firstPiece = (int)((FirstPieceSeconds ?? PieceSeconds) * SampleRate);
        for (var start = 0; start < all.Length;)
        {
            await Task.Delay(PieceDelay, cancellationToken);
            var end = Math.Min(all.Length, start + (start == 0 ? firstPiece : piece));
            yield return all[start..end];
            start = end;
        }
    }
}

/// `ToneTts`, except that the sentences in `Failing` throw, after `SecondsBeforeFailing` of tone: an engine error, or Pocket TTS running
/// out of cache partway through a long sentence.
public sealed class FlakyTts(HashSet<string> failing, string engineID = "flaky") : ToneTts(engineID)
{
    public double SecondsBeforeFailing { get; set; }

    public override async IAsyncEnumerable<float[]> Synthesize(string text, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (!failing.Contains(text))
        {
            await foreach (var piece in base.Synthesize(text, cancellationToken)) yield return piece;
            yield break;
        }
        if (SecondsBeforeFailing > 0) yield return Audio.Tone(SecondsBeforeFailing, 0.3f, 300, SampleRate);
        await Task.Delay(5, cancellationToken);
        throw new InvalidOperationException("the voice failed");
    }
}

/// A clock tests can read; it follows wall time from its creation.
public sealed class TestClock : IInterviewClock
{
    private readonly long origin = System.Diagnostics.Stopwatch.GetTimestamp();
    public double Now => System.Diagnostics.Stopwatch.GetElapsedTime(origin).TotalSeconds;

    public async Task Sleep(double until, CancellationToken cancellationToken = default)
    {
        var wait = until - Now;
        if (wait > 0) await Task.Delay(TimeSpan.FromSeconds(wait), cancellationToken);
    }
}

/// Collects events from a stream in the background.
public sealed class EventLog<T>
{
    private readonly List<T> events = [];
    public List<T> Events { get { lock (events) return [.. events]; } }

    public void Follow(IAsyncEnumerable<T> stream) => _ = Task.Run(async () =>
    {
        try { await foreach (var item in stream) lock (events) events.Add(item); }
        catch { }
    });

    /// Waits until the log has seen `count` events: what a `FileSpeechInput` has sent (`EventsSent`), so nothing is still on its way.
    public Task CatchUp(int count) => WaitFor(all => all.Count >= count);

    /// Waits until `predicate` holds, or the wait looks hung (`Hang.Limit`); returns the events either way.
    public async Task<List<T>> WaitFor(Func<List<T>, bool> predicate)
    {
        var deadline = DateTime.UtcNow + Hang.Limit;
        while (!predicate(Events) && DateTime.UtcNow < deadline) await Task.Delay(10);
        return Events;
    }
}

public static class SpeechEventExtensions
{
    /// The event without its payload, for checking order.
    public static string Kind(this SpeechInputEvent e) => e switch
    {
        SpeechInputEvent.SpeechStarted => "started",
        SpeechInputEvent.Partial => "partial",
        SpeechInputEvent.Paused => "paused",
        SpeechInputEvent.Resumed => "resumed",
        SpeechInputEvent.TurnScore => "score",
        SpeechInputEvent.Transcript => "transcript",
        SpeechInputEvent.Level => "level",
        SpeechInputEvent.Problem => "problem",
        SpeechInputEvent.Evidence => "evidence",
        SpeechInputEvent.RoomMeasured => "room",
        _ => "?",
    };
}

/// Where the speech models are on this machine, for the tests that run them: `OG_SPEECH_MODELS`, else the build VM's folder on the
/// Mac that has it (windows/tools/voice-bench/fetch-models.ps1 makes one). A test that needs a set the folder lacks is skipped, with the reason.
public static class ModelsFolder
{
    public static string? Root { get; } = Find();

    private static string? Find()
    {
        var configured = Environment.GetEnvironmentVariable("OG_SPEECH_MODELS");
        if (configured is { Length: > 0 } && Directory.Exists(configured)) return configured;
        var vm = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "VMs", "opengrind-win11", "voice-models");
        return Directory.Exists(vm) ? vm : null;
    }

    /// The folder of one model set, or skips the test.
    public static string Require(string set, string file)
    {
        var path = Root is null ? null : Path.Combine(Root, set);
        if (path is null || !File.Exists(Path.Combine(path, file)))
            Assert.Skip($"the {set} model isn't on this machine (set OG_SPEECH_MODELS to a folder made by windows/tools/voice-bench/fetch-models.ps1)");
        return path;
    }
}
