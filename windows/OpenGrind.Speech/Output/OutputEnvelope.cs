using OpenGrind.Session;

namespace OpenGrind.Speech;

/// How loud the interviewer's voice is as it leaves the speaker, for Sam's orb: the Mac's `VoiceLevelMeter` engine. Every buffer is
/// recorded as it is scheduled with the player sample time it will play at, in 5 ms frames on that timeline; reading looks up the frames at
/// the position the speaker has reached (render position net of output latency), so the level follows what is heard, not when it was
/// synthesised (Pocket TTS runs about 7 times real time, so synthesis is seconds ahead of the sound). While audio is scheduled a timer
/// publishes the smoothed level at 60 Hz into the session's `VoiceLevelMeter`.
public sealed class OutputEnvelope : IDisposable
{
    public readonly record struct Reading(float Level, float Anticipation, bool Playing)
    {
        public static readonly Reading Silent = new(0, 0, false);
    }

    public sealed record Tuning
    {
        public float FloorDB { get; init; } = -42;
        public float CeilingDB { get; init; } = -12;
        /// The RMS window, centred on the played position.
        public double Window { get; init; } = 0.03;
        public double Attack { get; init; } = 0.06;
        public double Release { get; init; } = 0.24;
        /// How far ahead a coming sound raises `Anticipation`.
        public double LeadWindow { get; init; } = 0.25;
        public double LookAhead { get; init; } = 0.06;
        public double PublishInterval { get; init; } = 1.0 / 60;
    }

    public const double FrameSeconds = 0.005;
    private const int Capacity = 1 << 14;

    private readonly Tuning tuning;
    private readonly bool automatic;
    private readonly Lock gate = new();
    private readonly int frameSamples;
    private readonly float[] sums = new float[Capacity];
    private readonly long[] tags = new long[Capacity];
    private long endFrame;
    private bool recorded;
    private float smoothed, anticipation;
    private double? lastTick;
    private Reading reading = Reading.Silent;
    private Timer? timer;
    private Func<double, double?>? position;
    private readonly VoiceLevelMeter? sink;
    public int Ticks { get; private set; }

    /// `sink`: the session's meter, which the room reads. `automaticTicks` is false for tests, which call `Tick` themselves.
    public OutputEnvelope(double sampleRate = 24_000, VoiceLevelMeter? sink = null, Tuning? tuning = null, bool automaticTicks = true)
    {
        this.tuning = tuning ?? new Tuning();
        this.sink = sink;
        automatic = automaticTicks;
        frameSamples = Math.Max(1, (int)Math.Round(sampleRate * FrameSeconds));
        Array.Fill(tags, -1L);
    }

    public Reading Current { get { lock (gate) return reading; } }

    /// Whether any audio has been recorded since the last reset.
    public bool HasAudio { get { lock (gate) return recorded; } }

    /// Played position (player samples, net of output latency) at a host time in seconds; null before the first render.
    public void SetPositionSource(Func<double, double?>? source)
    {
        lock (gate) position = source;
    }

    /// Records `samples` (mono, at the meter's rate) starting at `sampleTime` on the player's timeline. Called when they are scheduled.
    public void Record(ReadOnlySpan<float> samples, long sampleTime)
    {
        if (samples.Length == 0) return;
        var start = sampleTime;
        var offset = 0;
        if (start < 0)
        {
            offset = (int)-start;
            start = 0;
            if (offset >= samples.Length) return;
        }
        lock (gate)
        {
            long t = start;
            var i = offset;
            while (i < samples.Length)
            {
                var frame = t / frameSamples;
                var count = (int)Math.Min(samples.Length - i, (frame + 1) * frameSamples - t);
                float energy = 0;
                for (var k = 0; k < count; k++) energy += samples[i + k] * samples[i + k];
                var slot = (int)(frame % Capacity);
                if (tags[slot] != frame)
                {
                    tags[slot] = frame;
                    sums[slot] = 0;
                }
                sums[slot] += energy;
                i += count;
                t += count;
            }
            endFrame = Math.Max(endFrame, (t + frameSamples - 1) / frameSamples);
            recorded = true;
            if (automatic && timer is null) timer = new Timer(_ => Tick(HostSeconds()), null, 0, (int)Math.Round(tuning.PublishInterval * 1000));
        }
    }

    /// The player's timeline restarted (a stop, a device change): what was recorded will never play.
    public void Reset()
    {
        lock (gate)
        {
            Array.Fill(tags, -1L);
            endFrame = 0;
        }
    }

    /// Advances the smoothing to host time `now` and publishes the result. The timer calls it; tests call it directly.
    public Reading Tick(double now)
    {
        Reading result;
        lock (gate)
        {
            Ticks++;
            var dt = lastTick is { } last ? Math.Min(Math.Max(now - last, 0), 0.1) : tuning.PublishInterval;
            lastTick = now;
            float raw = 0, anticipationTarget = 0;
            var playing = endFrame > 0;
            if (position?.Invoke(now + tuning.LookAhead) is { } at)
            {
                raw = LevelAt(at);
                var frame = (long)Math.Floor(at / frameSamples);
                playing = frame < endFrame;
                if (raw < 0.05 && playing)
                {
                    // Sound that follows silence within the lead window.
                    var leadFrames = (long)(tuning.LeadWindow / FrameSeconds);
                    var threshold = MeanSquareForLevel(0.12f) * frameSamples;
                    for (long ahead = 1; ahead <= leadFrames; ahead++)
                    {
                        var f = frame + ahead;
                        var slot = (int)(f % Capacity);
                        if (f >= 0 && tags[slot] == f && sums[slot] > threshold)
                        {
                            anticipationTarget = 1 - (float)ahead / leadFrames;
                            break;
                        }
                    }
                }
            }
            var tau = raw > smoothed ? tuning.Attack : tuning.Release;
            smoothed += (raw - smoothed) * (float)(1 - Math.Exp(-dt / tau));
            var leadTau = anticipationTarget > anticipation ? 0.05 : 0.12;
            anticipation += (anticipationTarget - anticipation) * (float)(1 - Math.Exp(-dt / leadTau));
            if (smoothed < 0.01 && raw == 0) smoothed = 0;
            if (anticipation < 0.01 && anticipationTarget == 0) anticipation = 0;
            reading = new Reading(smoothed, anticipation, playing);
            if (!playing && smoothed == 0 && anticipation == 0)
            {
                timer?.Dispose();
                timer = null;
                lastTick = null;
            }
            result = reading;
        }
        // What the orb reads: the level, the breath before a line, and whether sound is playing or about to.
        if (sink is not null) sink.Reading = new VoiceLevelMeter.ReadingType(result.Level, result.Anticipation, result.Playing);
        return result;
    }

    /// The unsmoothed level at a played position, for tests and offline rendering.
    public float RawLevel(double at)
    {
        lock (gate) return LevelAt(at);
    }

    private float LevelAt(double at)
    {
        if (at < 0) return 0;
        var count = Math.Max(1, (long)Math.Round(tuning.Window / FrameSeconds));
        var last = (long)Math.Floor(at / frameSamples) + count / 2;
        float sum = 0;
        for (var frame = Math.Max(0, last - count + 1); frame <= last; frame++)
        {
            var slot = (int)(frame % Capacity);
            if (tags[slot] == frame) sum += sums[slot];
        }
        return Normalized(sum / (float)(count * (double)frameSamples), tuning);
    }

    public static float Normalized(float meanSquare, Tuning tuning)
    {
        if (meanSquare <= 0) return 0;
        var db = 10 * MathF.Log10(meanSquare);
        return Math.Min(Math.Max((db - tuning.FloorDB) / (tuning.CeilingDB - tuning.FloorDB), 0), 1);
    }

    private float MeanSquareForLevel(float level) => MathF.Pow(10, (tuning.FloorDB + level * (tuning.CeilingDB - tuning.FloorDB)) / 10);

    /// Now on the host's monotonic clock, in seconds.
    public static double HostSeconds() => System.Diagnostics.Stopwatch.GetTimestamp() / (double)System.Diagnostics.Stopwatch.Frequency;

    public void Dispose()
    {
        lock (gate)
        {
            timer?.Dispose();
            timer = null;
        }
    }
}
