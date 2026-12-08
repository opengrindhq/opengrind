namespace OpenGrind.Speech;

/// Maps sample indices of the 16 kHz stream to the engine's clock.
///
/// The microphone delivers blocks late and with jitter, never early, so each observation "sample n had been captured by time t" bounds the
/// stream's origin from above: origin ≤ t − n/rate. The best estimate is the smallest such bound over recent blocks. Keeping only a window
/// of recent observations lets the estimate follow slow drift between the audio device's crystal and the system clock.
public sealed class SampleClock
{
    public double SampleRate { get; }
    private readonly List<(double Time, double Origin)> bounds = [];
    private readonly double window;
    public double? Origin { get; private set; }

    public SampleClock(double sampleRate = 16_000, double window = 10)
    {
        SampleRate = sampleRate;
        this.window = window;
    }

    /// The first `sampleCount` samples had all been captured by `time`.
    public void Observe(int sampleCount, double time)
    {
        bounds.Add((time, time - sampleCount / SampleRate));
        if (time - bounds[0].Time > window) bounds.RemoveAll(b => time - b.Time > window);
        Origin = bounds.Min(b => b.Origin);
    }

    /// Capture stopped and started again (a device change). The sample count carries on but skips the gap, so every bound from before it is
    /// too early by the gap and, being the minimum, would win for a whole window: a breath pause would read as seconds of silence.
    public void Restart()
    {
        bounds.Clear();
        Origin = null;
    }

    /// Engine time at which `sample` was captured.
    public double TimeOfSample(int sample) => (Origin ?? 0) + sample / SampleRate;
}
