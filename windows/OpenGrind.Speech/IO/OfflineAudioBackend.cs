using OpenGrind.Core;

namespace OpenGrind.Speech;

/// An audio backend with no devices (the Mac's `AudioIO.Mode.offline`): playback is pulled by `Render`, capture is pushed by `Push`.
/// For tests, and for a headless run that wants to hear what the interviewer said without a speaker.
public sealed class OfflineAudioBackend : IAudioBackend
{
    private IPlaybackSource? source;
    private Action<float[], int>? onBlock;
    public OutputRoute Route { get; set; } = OutputRoute.Headphones;
    public double OutputLatencySeconds { get; set; }
    public event Action<OutputRoute>? RouteChanged;
    public event Action<string>? Problem;
    public event Action? Rebuilt;
    public bool Capturing => onBlock is not null;
    public bool Playing => source is not null;

    public void StartPlayback(IPlaybackSource source) => this.source = source;
    public void StopPlayback() => source = null;
    public void StartCapture(Action<float[], int> onBlock) => this.onBlock = onBlock;
    public void StopCapture() => onBlock = null;

    /// Renders `count` samples of what is being played.
    public float[] Render(int count)
    {
        var block = new float[count];
        source?.Read(block);
        return block;
    }

    /// Delivers a block from the "microphone".
    public void Push(float[] block, int rate = 16_000) => onBlock?.Invoke(block, rate);

    public void ChangeRoute(OutputRoute route)
    {
        Route = route;
        RouteChanged?.Invoke(route);
    }

    public void RaiseProblem(string message) => Problem?.Invoke(message);
    public void Rebuild() => Rebuilt?.Invoke();

    public void Dispose() { }
}
