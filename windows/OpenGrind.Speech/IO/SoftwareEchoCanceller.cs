using System.Runtime.Versioning;

namespace OpenGrind.Speech;

/// Windows' own software echo canceller (the Voice Capture DSP) as a stream: microphone blocks in at any rate, 16 kHz cleaned blocks out,
/// 10 ms at a time, against a reference of what the speaker was handed (`AddReference`, 16 kHz mono). The reference ring starts empty
/// and runs on zeros when nothing plays; if the two clocks drift apart it is trimmed to 50 ms rather than left to grow.
[SupportedOSPlatform("windows")]
public sealed class SoftwareEchoCanceller : IDisposable
{
    private const int Frame = 160;
    private readonly VoiceCaptureDsp dsp;
    private readonly Lock gate = new();
    /// The reference has a lock of its own: the speaker's thread adds to it, and must never wait while a frame is being cleaned.
    private readonly Lock referenceGate = new();
    private readonly Queue<short> reference = new();
    private readonly List<float> pending = [];
    private StreamingResampler? resampler;
    private int resamplerRate;
    private readonly List<short> output = [];
    private readonly short[] mic = new short[Frame], far = new short[Frame];

    private SoftwareEchoCanceller(VoiceCaptureDsp dsp) => this.dsp = dsp;

    /// The canceller, or null where the DSP isn't there (a Windows without the Voice Capture DSP, which the desktop editions have);
    /// `why` says what failed, for the log.
    public static SoftwareEchoCanceller? TryCreate(out string? why)
    {
        why = null;
        try { return new SoftwareEchoCanceller(new VoiceCaptureDsp()); }
        catch (Exception error) { why = error.Message; return null; }
    }

    /// What the speaker was handed (16 kHz mono).
    public void AddReference(float[] samples)
    {
        lock (referenceGate)
        {
            foreach (var s in samples) reference.Enqueue((short)Math.Clamp((int)Math.Round(s * 32767), short.MinValue, short.MaxValue));
            while (reference.Count > 3200) reference.Dequeue();
        }
    }

    /// Cleans one block from the microphone (mono at `rate`); returns the 16 kHz samples of the whole frames it made, or null when there weren't any yet.
    public float[]? Process(float[] block, int rate)
    {
        lock (gate)
        {
            if (resampler is null || resamplerRate != rate)
            {
                resampler = new StreamingResampler(rate, 16_000);
                resamplerRate = rate;
            }
            pending.AddRange(resampler.Process(block));
            var cleaned = new List<float>();
            while (pending.Count >= Frame)
            {
                for (var i = 0; i < Frame; i++) mic[i] = (short)Math.Clamp((int)Math.Round(pending[i] * 32767), short.MinValue, short.MaxValue);
                lock (referenceGate)
                {
                    for (var i = 0; i < Frame; i++) far[i] = reference.Count > 0 ? reference.Dequeue() : (short)0;
                }
                pending.RemoveRange(0, Frame);
                output.Clear();
                dsp.ProcessFrame(mic, far, output);
                foreach (var s in output) cleaned.Add(s / 32768f);
            }
            return cleaned.Count > 0 ? [.. cleaned] : null;
        }
    }

    public void Dispose() => dsp.Dispose();
}
