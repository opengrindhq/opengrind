using OpenGrind.Speech;

namespace OpenGrind.App;

/// Plain raw microphone input for voice cloning and level metering on Linux (`LinuxMicrophoneTap` via `MicrophoneTapFactory`).
public sealed class MicrophoneRecordingInput : IVoiceRecordingInput
{
    private IMicrophoneTap? microphone;

    public async Task Start(Action<float[], double> receive, Action<string> onProblem)
    {
        var tap = MicrophoneTapFactory.Create();
        microphone = tap;
        try
        {
            await Task.Run(() => tap.Start((block, rate) => receive(block, rate), onProblem)).ConfigureAwait(false);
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
