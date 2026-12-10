using System.Runtime.Versioning;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Plays a voice sample clip through the speakers via `PipeWirePulseBackend` (output only, never touches the microphone).
[SupportedOSPlatform("linux")]
public sealed class SpeakerClipPlayer : IClipPlaying, IDisposable
{
    private PipeWirePulseBackend? backend;

    public void Play(float[] samples, double sampleRate)
    {
        Stop();
        var clip = Math.Abs(sampleRate - 24_000) < 0.5 ? samples : StreamingResampler.Resample(samples, sampleRate, 24_000);
        var device = new PipeWirePulseBackend();
        try { device.StartPlayback(new ClipSource(clip)); }
        catch { device.Dispose(); throw; }
        backend = device;
    }

    public void Stop()
    {
        var device = backend;
        backend = null;
        if (device is null) return;
        try { device.StopPlayback(); } catch { }
        device.Dispose();
    }

    public void Dispose() => Stop();

    private sealed class ClipSource(float[] samples) : IPlaybackSource
    {
        private int position;
        public int Rate => 24_000;

        public void Read(Span<float> destination)
        {
            destination.Clear();
            var count = Math.Min(destination.Length, samples.Length - position);
            if (count <= 0) return;
            samples.AsSpan(position, count).CopyTo(destination);
            position += count;
        }
    }
}
