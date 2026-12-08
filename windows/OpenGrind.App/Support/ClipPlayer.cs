// Ported in part: the interface and the demo's player. `SpeakerClipPlayer`, which plays through the speakers, is Windows' own (Platform/SpeakerClipPlayer.cs).
namespace OpenGrind.App;

/// Plays back a recording or an upload's chosen 10 s in Add a voice. Output only.
public interface IClipPlaying
{
    void Play(float[] samples, double sampleRate);
    void Stop();
}

/// The demo's: plays nothing.
public sealed class SilentClipPlayer : IClipPlaying
{
    public void Play(float[] samples, double sampleRate) { }
    public void Stop() { }
}
