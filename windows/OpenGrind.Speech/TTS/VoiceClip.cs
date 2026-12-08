// Twin of mac/Sources/OpenGrindAudio/TTS/VoiceClip.swift. `read` takes a WAV file only: there is no decoder for M4A, MP3 or AIFF here.
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// A reference recording for cloning a voice: checked, cut and levelled the same way whether it was recorded in the app or uploaded, then
/// saved as the 24 kHz mono WAV Pocket TTS clones from.
///
/// **Ten seconds at most.** The Mimi encoder has a fixed input of 240,000 samples, 10 s at 24 kHz: shorter audio is zero-padded and longer
/// audio silently truncated. So a longer upload is cut to a 10 s window the user chooses rather than always its first 10 s, which may be
/// an intro or music.
public static class VoiceClip
{
    /// What Pocket TTS clones from.
    public const double SampleRate = 24_000.0;
    /// The encoder's whole input.
    public const double MaximumSeconds = 10.0;
    /// Under ~3 s of speech there is too little voice to copy.
    public const double MinimumSeconds = 3.0;

    /// Why a clip can't be cloned from.
    public abstract class ProblemType : Exception
    {
        private ProblemType(string message) : base(message) { }

        /// Speech spans only `Seconds`.
        public sealed class TooShort(double seconds) : ProblemType($"Only {seconds:F1} s of speech. Clone from at least 3 seconds; 5 to 10 is best.")
        {
            public double Seconds { get; } = seconds;
            public override bool Equals(object? other) => other is TooShort that && that.Seconds == Seconds;
            public override int GetHashCode() => Seconds.GetHashCode();
        }

        /// Nothing above the noise floor, or less than half a second of it.
        public sealed class Silent() : ProblemType("There's no speech in it, only silence or very faint noise.")
        {
            public override bool Equals(object? other) => other is Silent;
            public override int GetHashCode() => 1;
        }

        /// Speech, but far too quiet to carry a voice.
        public sealed class TooQuiet() : ProblemType("It's too quiet. Speak closer to the microphone, or raise its input level in Settings → System → Sound.")
        {
            public override bool Equals(object? other) => other is TooQuiet;
            public override int GetHashCode() => 2;
        }
    }

    /// Levels in 20 ms frames.
    public sealed record Analysis
    {
        public double Duration { get; set; }
        /// Time in frames loud enough to be speech.
        public double SpeechSeconds { get; set; }
        /// The 95th-percentile frame level in dBFS: how loud the speech is, ignoring pauses.
        public double Loudness { get; set; }
        /// From the first speech frame's start to the last one's end; null if none.
        public (double Lower, double Upper)? Speech { get; set; }
    }

    internal const double FrameSeconds = 0.02;
    /// A 20 ms frame above −45 dBFS RMS counts as speech: a quiet room sits around −60, normal speech a hand's width from a laptop's
    /// microphone at −30 to −15.
    internal const double SpeechThreshold = -45.0;
    internal const double SilentLoudness = -55.0;
    internal const double QuietLoudness = -38.0;
    /// Kept around the speech when silence is trimmed off the ends.
    internal const double EdgePadding = 0.15;
    /// Peaks are raised to −1 dBFS, by at most 20 dB, never lowered.
    internal const float TargetPeak = 0.89f;
    internal const float MaximumGain = 10;

    public static Analysis Analyze(float[] samples, double sampleRate = SampleRate)
    {
        var duration = samples.Length / sampleRate;
        var frame = Math.Max(1, (int)(sampleRate * FrameSeconds));
        var levels = new List<double>(samples.Length / frame + 1);
        int? firstSpeech = null, lastSpeech = null;
        var speechFrames = 0;
        var start = 0;
        while (start < samples.Length)
        {
            var end = Math.Min(start + frame, samples.Length);
            float sum = 0;
            for (var i = start; i < end; i++) sum += samples[i] * samples[i];
            var rms = MathF.Sqrt(sum / (end - start));
            var db = 20 * Math.Log10(Math.Max(rms, 1e-7f));
            if (db > SpeechThreshold)
            {
                speechFrames += 1;
                firstSpeech ??= levels.Count;
                lastSpeech = levels.Count;
            }
            levels.Add(db);
            start = end;
        }
        levels.Sort();
        var loudness = levels.Count == 0 ? -140 : levels[Math.Min(levels.Count - 1, (int)(levels.Count * 0.95))];
        (double, double)? speech = null;
        if (firstSpeech is { } first && lastSpeech is { } last)
            speech = (first * FrameSeconds, Math.Min(duration, (last + 1) * FrameSeconds));
        return new Analysis { Duration = duration, SpeechSeconds = speechFrames * FrameSeconds, Loudness = loudness, Speech = speech };
    }

    /// Silent first, then too quiet, then too short: the most useful thing to fix first.
    public static ProblemType? Problem(Analysis analysis)
    {
        if (analysis.Speech is not { } speech || analysis.SpeechSeconds < 0.5 || analysis.Loudness <= SilentLoudness) return new ProblemType.Silent();
        if (analysis.Loudness < QuietLoudness) return new ProblemType.TooQuiet();
        var span = speech.Upper - speech.Lower;
        if (span < MinimumSeconds) return new ProblemType.TooShort(span);
        return null;
    }

    public static ProblemType? Problem(float[] samples, double sampleRate = SampleRate) => Problem(Analyze(samples, sampleRate));

    /// The latest start a 10 s window can have in a clip of `duration` seconds.
    public static double LatestStart(double duration) => Math.Max(0, duration - MaximumSeconds);

    /// The part of a clip of `duration` seconds the encoder will hear when it starts at `start` (clamped into the clip).
    public static (double Lower, double Upper) Window(double start, double duration)
    {
        var from = Math.Min(Math.Max(0, start), LatestStart(duration));
        return (from, Math.Min(duration, from + MaximumSeconds));
    }

    /// `samples[window]` for a window in seconds.
    public static float[] Cut(float[] samples, (double Lower, double Upper) window, double sampleRate = SampleRate)
    {
        var from = Math.Min(samples.Length, Math.Max(0, (int)Math.Round(window.Lower * sampleRate, MidpointRounding.AwayFromZero)));
        var to = Math.Min(samples.Length, Math.Max(from, (int)Math.Round(window.Upper * sampleRate, MidpointRounding.AwayFromZero)));
        return samples[from..to];
    }

    /// What is cloned from: the 10 s window at `start`, resampled to 24 kHz, silence trimmed off both ends (a recording starts with the
    /// click of the button), quiet speech raised to a normal level.
    ///
    /// Throws a `ProblemType` when the window has too little usable speech.
    public static float[] Prepare(float[] samples, double inputRate = SampleRate, double start = 0)
    {
        var audio = StreamingResampler.Resample(samples, inputRate, SampleRate);
        var duration = audio.Length / SampleRate;
        var windowed = Cut(audio, Window(start, duration));
        var analysis = Analyze(windowed);
        if (Problem(analysis) is { } problem) throw problem;
        if (analysis.Speech is not { } speech) throw new ProblemType.Silent();
        var trimmed = Cut(windowed, (Math.Max(0, speech.Lower - EdgePadding), Math.Min(analysis.Duration, speech.Upper + EdgePadding)));
        return Normalized(trimmed);
    }

    /// Raised so the loudest sample sits at −1 dBFS, by at most 20 dB; never lowered.
    internal static float[] Normalized(float[] samples)
    {
        var peak = 0f;
        foreach (var sample in samples) peak = Math.Max(peak, Math.Abs(sample));
        if (peak <= 0) return samples;
        var gain = Math.Min(MaximumGain, TargetPeak / peak);
        if (gain <= 1) return samples;
        return samples.Select(sample => sample * gain).ToArray();
    }

    /// Saves a prepared clip as 24 kHz mono WAV.
    public static void Write(float[] samples, string path) => WavFile.Write(path, samples, (int)SampleRate);

    /// A WAV file as 24 kHz mono. Throws `InvalidDataException` for anything else: no other format is decoded on Windows.
    public static float[] Read(string path)
    {
        var (samples, rate) = WavFile.Read(path);
        return StreamingResampler.Resample(samples, rate, SampleRate);
    }
}
