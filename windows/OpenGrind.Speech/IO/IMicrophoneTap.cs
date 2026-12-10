namespace OpenGrind.Speech;

/// Plain raw microphone input (no AEC/NS/AGC) for level meters and voice cloning across Windows and Linux.
public interface IMicrophoneTap : IDisposable
{
    void Start(Action<float[], int> onBlock, Action<string> onProblem);
    void Stop();
}

/// Platform factory selecting `MicrophoneTap` (WASAPI) on Windows and `LinuxMicrophoneTap` (PipeWire/PulseAudio) on Linux.
public static class MicrophoneTapFactory
{
    public static IMicrophoneTap Create()
    {
        if (OperatingSystem.IsWindows()) return new MicrophoneTap();
        if (OperatingSystem.IsLinux()) return new LinuxMicrophoneTap();
        return new UnsupportedMicrophoneTap();
    }

    private sealed class UnsupportedMicrophoneTap : IMicrophoneTap
    {
        public void Start(Action<float[], int> onBlock, Action<string> onProblem) =>
            onProblem("No microphone backend is available on this platform.");
        public void Stop() { }
        public void Dispose() { }
    }
}
