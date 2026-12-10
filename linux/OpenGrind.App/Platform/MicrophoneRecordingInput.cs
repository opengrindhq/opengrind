using OpenGrind.Speech;

namespace OpenGrind.App;

/// Plain raw microphone input for voice cloning and level metering on Linux (`LinuxMicrophoneTap` via `MicrophoneTapFactory`).
public sealed class MicrophoneRecordingInput : IVoiceRecordingInput
{
    private readonly Lock gate = new();
    private IMicrophoneTap? microphone;
    private int generation;

    public async Task Start(Action<float[], double> receive, Action<string> onProblem)
    {
        IMicrophoneTap? previous;
        IMicrophoneTap tap;
        int myGeneration;
        lock (gate)
        {
            previous = microphone;
            microphone = null;
            myGeneration = ++generation;
            tap = MicrophoneTapFactory.Create();
            microphone = tap;
        }
        previous?.Dispose();

        try
        {
            await Task.Run(() =>
            {
                lock (gate)
                {
                    if (generation != myGeneration || !ReferenceEquals(microphone, tap)) return;
                }
                tap.Start((block, rate) => receive(block, rate), onProblem);
            }).ConfigureAwait(false);
        }
        catch
        {
            var shouldDispose = false;
            lock (gate)
            {
                if (ReferenceEquals(microphone, tap))
                {
                    microphone = null;
                    shouldDispose = true;
                }
            }
            if (shouldDispose) tap.Dispose();
            throw;
        }
    }

    public void Stop()
    {
        IMicrophoneTap? current;
        lock (gate)
        {
            generation++;
            current = microphone;
            microphone = null;
        }
        current?.Dispose();
    }
}
