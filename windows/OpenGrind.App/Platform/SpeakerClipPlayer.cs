using System.Runtime.Versioning;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// Through the speakers (`ClipPlayer.swift`'s `SpeakerClipPlayer`): the clip as the source of a plain output device, which needs no audio
/// engine of the interview's and never touches the input.
[SupportedOSPlatform("windows")]
public sealed class SpeakerClipPlayer : IClipPlaying
{
    private WasapiBackend? backend;

    public void Play(float[] samples, double sampleRate)
    {
        Stop();
        var clip = Math.Abs(sampleRate - 24_000) < 0.5 ? samples : StreamingResampler.Resample(samples, sampleRate, 24_000);
        var device = new WasapiBackend();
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

    /// The clip once, then silence.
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
