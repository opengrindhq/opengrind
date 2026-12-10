using OpenGrind.Speech;

namespace OpenGrind.App;

/// The system voice on Linux: delegates to `OpenGrind.Speech.LinuxSystemVoiceEngine` (`espeak-ng --stdout`),
/// returning 24 kHz mono PCM chunks matching `ISpeechEngine`.
public sealed class SystemVoiceEngine : ISpeechEngine
{
    private readonly LinuxSystemVoiceEngine inner;

    public SystemVoiceEngine(string? identifier)
    {
        inner = new LinuxSystemVoiceEngine(identifier);
    }

    public string EngineID => inner.EngineID;
    public string VoiceID => inner.VoiceID;
    public double SampleRate => inner.SampleRate;

    public Task Prepare() => inner.Prepare();

    public IAsyncEnumerable<float[]> Synthesize(string text, CancellationToken cancellationToken = default) =>
        inner.Synthesize(text, cancellationToken);

    internal static float[] Decode(byte[] wav) => LinuxSystemVoiceEngine.DecodeWav(wav);
}
