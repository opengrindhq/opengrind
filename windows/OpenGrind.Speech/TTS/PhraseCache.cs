using System.Security.Cryptography;
using System.Text;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// Pre-rendered interviewer lines: backchannels, stock lines, dossier hints and clarifications. A hit plays with no synthesis at all, and
/// stock lines sound identical every time, which is what a person's "Okay." does too. Two tiers: an LRU in memory and WAV files on disk
/// under `voices\cache\<engine>\`, keyed by engine + voice (+ weights) + text so a voice change never plays a stale rendering. The
/// Mac's `PhraseCache`.
public sealed class PhraseCache
{
    private readonly string? directory;
    private readonly int memoryLimit;
    private readonly Dictionary<string, TtsAudio> memory = [];
    private readonly List<string> order = [];
    private int memoryBytes;
    private readonly Lock gate = new();

    /// `directory` is usually `AudioPaths.PhraseCache`; null keeps the cache in memory only. 32 MB holds about six minutes of 24 kHz audio.
    public PhraseCache(string? directory, int memoryLimitBytes = 32 << 20)
    {
        this.directory = directory;
        memoryLimit = memoryLimitBytes;
    }

    /// The text as it is keyed: trimmed, runs of whitespace collapsed. Case and punctuation stay, because they change how the line is spoken.
    public static string Normalize(string text) => string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    /// SHA-256 of `engine|voice|normalized text` (`engine|voice|weights|normalized text` when the engine names its weights), hex.
    public static string Key(string engineID, string voiceID, string weightsID, string text)
    {
        var voice = weightsID.Length == 0 ? voiceID : $"{voiceID}|{weightsID}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"{engineID}|{voice}|{Normalize(text)}")));
    }

    private static string KeyOf(ISpeechEngine engine, string text) => Key(engine.EngineID, engine.VoiceID, engine.WeightsID, text);

    public TtsAudio? Audio(string text, ISpeechEngine engine)
    {
        var key = KeyOf(engine, text);
        lock (gate)
        {
            if (memory.TryGetValue(key, out var hit))
            {
                Touch(key);
                return hit;
            }
        }
        if (FileFor(key, engine.EngineID) is not { } file || !System.IO.File.Exists(file)) return null;
        TtsAudio audio;
        try
        {
            var (samples, rate) = WavFile.Read(file);
            audio = new TtsAudio(samples, rate);
        }
        catch { return null; }
        lock (gate) Remember(audio, key);
        return audio;
    }

    public bool Contains(string text, ISpeechEngine engine) => Audio(text, engine) is not null;

    /// Stores `audio`; `persist` also writes it to disk (stock lines yes, one-off live lines no).
    public void Store(TtsAudio audio, string text, ISpeechEngine engine, bool persist = true)
    {
        var key = KeyOf(engine, text);
        lock (gate) Remember(audio, key);
        if (!persist || FileFor(key, engine.EngineID) is not { } file) return;
        try { WavFile.Write(file, audio.Samples, (int)audio.SampleRate); } catch { }
    }

    /// Renders every phrase that isn't cached yet. Returns how many were rendered.
    public async Task<int> Prepare(IEnumerable<string> phrases, ISpeechEngine engine, CancellationToken cancellationToken = default)
    {
        var rendered = 0;
        foreach (var phrase in phrases.Select(Normalize).Where(p => p.Length > 0).Distinct().Order(StringComparer.Ordinal))
        {
            if (cancellationToken.IsCancellationRequested) break;
            if (Audio(phrase, engine) is not null) continue;
            try
            {
                var audio = await engine.Render(phrase, cancellationToken).ConfigureAwait(false);
                Store(SpeechTrimmer.Trim(audio), phrase, engine);
                rendered++;
            }
            catch (OperationCanceledException) { break; }
            catch { }
        }
        return rendered;
    }

    private void Remember(TtsAudio audio, string key)
    {
        if (!memory.ContainsKey(key)) memoryBytes += audio.Samples.Length * 4;
        memory[key] = audio;
        Touch(key);
        while (memoryBytes > memoryLimit && order.Count > 0)
        {
            var oldest = order[0];
            order.RemoveAt(0);
            if (memory.Remove(oldest, out var evicted)) memoryBytes -= evicted.Samples.Length * 4;
        }
    }

    private void Touch(string key)
    {
        order.Remove(key);
        order.Add(key);
    }

    private string? FileFor(string key, string engineID) => directory is null ? null : Path.Combine(directory, engineID, key + ".wav");
}

/// Removes leading and trailing near-silence from rendered speech, keeping a little margin. TTS output starts and ends with silence; for a
/// cached "Okay." every millisecond of leading silence is latency the candidate hears.
public static class SpeechTrimmer
{
    public static TtsAudio Trim(TtsAudio audio, float thresholdDB = -45, double marginSeconds = 0.03)
    {
        if (SpeechSpan(audio.Samples, audio.SampleRate, thresholdDB) is not { } span) return audio;
        var margin = (int)(marginSeconds * audio.SampleRate);
        var start = Math.Max(0, span.Start - margin);
        var end = Math.Min(audio.Samples.Length, span.End + margin);
        return new TtsAudio(audio.Samples[start..end], audio.SampleRate);
    }

    /// First and last sample of 10 ms windows louder than `thresholdDB` (peak), or null if silent.
    public static (int Start, int End)? SpeechSpan(ReadOnlySpan<float> samples, double sampleRate, float thresholdDB = -45)
    {
        var window = Math.Max(1, (int)(sampleRate / 100));
        var threshold = MathF.Pow(10, thresholdDB / 20);
        int? first = null, last = null;
        var start = 0;
        while (start < samples.Length)
        {
            var end = Math.Min(samples.Length, start + window);
            float peak = 0;
            for (var i = start; i < end; i++) peak = Math.Max(peak, Math.Abs(samples[i]));
            if (peak >= threshold)
            {
                first ??= start;
                last = end;
            }
            start = end;
        }
        return first is { } f && last is { } l ? (f, l) : null;
    }
}
