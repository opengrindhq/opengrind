using OpenGrind.Session;

namespace OpenGrind.Speech;

/// Decides when the candidate starts speaking, pauses and resumes, from two signals: an energy gate on 20 ms frames (fast, precise
/// timing, fooled by noise) and Silero VAD probabilities on 256 ms windows (robust, but coarse and slow to let go). The Mac's
/// `VoiceActivityTracker`, line for line: onsets come from the energy gate and must be confirmed by a Silero window that overlaps them;
/// pauses come from the energy gate; Silero ends speech on its own only when energy never drops. Pure logic over sample indices.
/// (docs/mac/modules/audio.md § The ears.)
public sealed class VoiceActivityTracker
{
    public abstract record Transition
    {
        public sealed record SpeechStarted(int Sample) : Transition;
        public sealed record Paused(int Sample) : Transition;
        public sealed record Resumed(int Sample) : Transition;
    }

    public enum StateType
    {
        /// No speech since the turn was committed (or ever).
        Idle,
        Speaking,
        /// Speech stopped inside the current turn.
        Paused,
    }

    public StateType State { get; private set; } = StateType.Idle;
    /// Latest frame energy and the tracked noise floor, for the level meter and diagnostics.
    public float LastEnergyDB { get; private set; } = -100;
    public float NoiseFloorDB { get; private set; } = -60;
    public bool InterviewerSpeaking { get; set; }

    /// The thresholds. `VoiceActivityConfiguration` (Session) holds the ones a room setting changes; the rest are the measured defaults.
    public sealed record Tuning
    {
        public double FrameSeconds { get; init; } = 0.02;
        public float AbsoluteFloorDB { get; init; } = -55;
        public double NoiseFloorWindowSeconds { get; init; } = 5.0;
        public float FloorRiseDBPerSecond { get; init; } = 3;
        public float SilenceThreshold { get; init; } = 0.3f;
        public double MinPauseSeconds { get; init; } = 0.2;
        public double VadPauseSeconds { get; init; } = 0.6;
        public double OnsetTimeoutSeconds { get; init; } = 0.6;
        public float InterviewerExtraMarginDB { get; init; } = 8;
        public float InterviewerSpeechThreshold { get; init; } = 0.85f;
        public int InterviewerOnsetFrames { get; init; } = 5;
    }

    private readonly VoiceActivityConfiguration config;
    private readonly Tuning tuning;
    private float marginDB;
    private readonly int sampleRate;
    private readonly int frameSamples;

    private int runLength;
    private int runStart;
    private int? pendingOnset;
    /// End of the last loud run long enough to be speech (tracked in every state).
    private int lastLoudEnd = int.MinValue / 2;
    private int speakingSince;
    private bool energyTracked;
    private int lastSpeechEnd = int.MinValue / 2;
    private int? vadSilenceStart;
    private int? vadOnlyRunStart;
    private readonly float[] floorHistory;
    private int floorIndex;
    private float smoothedFloor = -60;

    public VoiceActivityTracker(VoiceActivityConfiguration? configuration = null, int sampleRate = 16_000, Tuning? tuning = null)
    {
        config = configuration ?? new VoiceActivityConfiguration();
        this.tuning = tuning ?? new Tuning();
        marginDB = config.MarginDB;
        this.sampleRate = sampleRate;
        frameSamples = (int)Math.Round(this.tuning.FrameSeconds * sampleRate);
        var frames = Math.Max(1, (int)(this.tuning.NoiseFloorWindowSeconds / this.tuning.FrameSeconds));
        floorHistory = new float[frames];
        Array.Fill(floorHistory, -60f);
    }

    /// Samples per energy frame.
    public int FrameLength => frameSamples;
    /// The margin above the floor a frame needs to be loud (outside the interviewer's lines).
    public float MarginDB => marginDB;
    /// The level a frame must exceed to be loud, now.
    public float ThresholdDB => Math.Max(NoiseFloorDB + Margin, tuning.AbsoluteFloorDB);
    /// The speech threshold Silero windows are held to, now.
    public float CurrentSpeechThreshold => SpeechThreshold;

    /// Starts the floor at a measured room level instead of the default −60 dBFS, and sets the margin.
    public void Calibrate(float floorDB, float marginDB)
    {
        Array.Fill(floorHistory, floorDB);
        smoothedFloor = floorDB;
        NoiseFloorDB = floorDB;
        this.marginDB = marginDB;
    }

    /// The interviewer's tail is over: back to the candidate's thresholds, and an onset seen during the tail is forgotten unless its sound
    /// is still going.
    public void EndInterviewerTail()
    {
        InterviewerSpeaking = false;
        if (runLength == 0) pendingOnset = null;
        vadOnlyRunStart = null;
    }

    /// Ends speech in progress at `sample` (push-to-talk released); null when not speaking.
    public Transition? ForcePause(int sample) =>
        State == StateType.Speaking ? Pause(Math.Max(sample, speakingSince + frameSamples)) : null;

    private int Samples(double seconds) => (int)Math.Round(seconds * sampleRate);
    private int OnsetFrames => InterviewerSpeaking ? tuning.InterviewerOnsetFrames : config.OnsetFrames;
    private float SpeechThreshold => InterviewerSpeaking ? tuning.InterviewerSpeechThreshold : config.SpeechThreshold;
    private float Margin => marginDB + (InterviewerSpeaking ? tuning.InterviewerExtraMarginDB : 0);

    /// Starts a new turn: the next confirmed speech is `SpeechStarted`.
    public void CommitTurn()
    {
        if (State == StateType.Paused) State = StateType.Idle;
        pendingOnset = null;
        vadOnlyRunStart = null;
    }

    /// One energy frame: RMS dBFS over `FrameLength` samples ending at `endSample`.
    public List<Transition> IngestFrame(float energyDB, int endSample)
    {
        LastEnergyDB = energyDB;
        UpdateNoiseFloor(energyDB);
        var threshold = Math.Max(NoiseFloorDB + Margin, tuning.AbsoluteFloorDB);
        if (energyDB > threshold)
        {
            if (runLength == 0) runStart = endSample - frameSamples;
            runLength++;
        }
        else runLength = 0;
        if (runLength >= config.EvidenceFrames) lastLoudEnd = endSample;

        switch (State)
        {
            case StateType.Idle:
            case StateType.Paused:
                if (pendingOnset is { } onset && endSample - onset > Samples(tuning.OnsetTimeoutSeconds)) pendingOnset = null;
                if (pendingOnset is null && runLength >= OnsetFrames && runStart > lastSpeechEnd) pendingOnset = runStart;
                return [];
            default:
                if (lastLoudEnd > speakingSince) energyTracked = true;
                if (!energyTracked) return [];
                var evidence = Math.Max(lastLoudEnd, speakingSince + frameSamples);
                if (endSample - evidence >= Samples(tuning.MinPauseSeconds)) return [Pause(evidence)];
                return [];
        }
    }

    /// One Silero window covering `[startSample, endSample)`.
    public List<Transition> IngestVAD(float probability, int startSample, int endSample)
    {
        switch (State)
        {
            case StateType.Idle:
            case StateType.Paused:
                // Only windows that begin after the last speech ended can vouch for new speech.
                if (startSample < lastSpeechEnd - frameSamples) return [];
                if (pendingOnset is { } onset)
                {
                    if (probability >= SpeechThreshold && endSample > onset + 2 * frameSamples) return [Start(onset, true)];
                    return [];
                }
                if (probability < Math.Max(SpeechThreshold, config.VadOnlyThreshold))
                {
                    vadOnlyRunStart = null;
                    return [];
                }
                // Quiet speech the energy gate missed: two high windows in a row confirm it.
                if (vadOnlyRunStart is { } first) return [Start(Math.Max(first, lastSpeechEnd), false)];
                vadOnlyRunStart = Math.Max(startSample, endSample - Samples(0.07));
                return [];
            default:
                // Silero never extends speech; it only ends speech the energy gate can't see end.
                if (probability >= tuning.SilenceThreshold)
                {
                    vadSilenceStart = null;
                    return [];
                }
                vadSilenceStart ??= Math.Max(startSample, speakingSince);
                if (vadSilenceStart is { } silence && endSample - silence >= Samples(tuning.VadPauseSeconds)) return [Pause(silence)];
                return [];
        }
    }

    private Transition Start(int sample, bool tracked)
    {
        Transition transition = State == StateType.Idle ? new Transition.SpeechStarted(sample) : new Transition.Resumed(sample);
        State = StateType.Speaking;
        speakingSince = sample;
        energyTracked = tracked;
        pendingOnset = null;
        vadOnlyRunStart = null;
        vadSilenceStart = null;
        return transition;
    }

    private Transition Pause(int sample)
    {
        State = StateType.Paused;
        lastSpeechEnd = sample;
        pendingOnset = null;
        vadSilenceStart = null;
        vadOnlyRunStart = null;
        return new Transition.Paused(sample);
    }

    private void UpdateNoiseFloor(float energy)
    {
        floorHistory[floorIndex] = energy;
        floorIndex = (floorIndex + 1) % floorHistory.Length;
        var minimum = floorHistory.Min();
        var maxRise = tuning.FloorRiseDBPerSecond * (float)tuning.FrameSeconds;
        smoothedFloor = minimum < smoothedFloor ? minimum : Math.Min(minimum, smoothedFloor + maxRise);
        NoiseFloorDB = smoothedFloor;
    }

    /// RMS level in dBFS of `samples`.
    public static float EnergyDB(ReadOnlySpan<float> samples)
    {
        if (samples.Length == 0) return -100;
        float sum = 0;
        foreach (var s in samples) sum += s * s;
        return 10 * MathF.Log10(sum / samples.Length + 1e-10f);
    }
}
