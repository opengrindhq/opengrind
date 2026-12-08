using System.Runtime.Versioning;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// The microphone through a plain input tap (`MicrophoneTap`), as the level meter reads it. It opens off the window's thread and comes back by
/// itself after a device change.
[SupportedOSPlatform("windows")]
public sealed class MicrophoneRecordingInput : IVoiceRecordingInput
{
    private MicrophoneTap? microphone;

    public async Task Start(Action<float[], double> receive, Action<string> onProblem)
    {
        var tap = new MicrophoneTap();
        microphone = tap;
        try
        {
            await Task.Run(() => tap.Start((block, rate) => receive(block, rate), onProblem));
        }
        catch
        {
            microphone = null;
            tap.Dispose();
            throw;
        }
    }

    public void Stop()
    {
        microphone?.Dispose();
        microphone = null;
    }
}
