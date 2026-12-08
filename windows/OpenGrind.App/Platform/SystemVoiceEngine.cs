using System.Runtime.CompilerServices;
using OpenGrind.Speech;
using Windows.Media.SpeechSynthesis;

namespace OpenGrind.App;

/// The system voice on Windows (the Mac's `AVSpeechSynthesizer` one): `SpeechSynthesizer` renders the sentence to a WAV stream, which is
/// decoded and brought to 24 kHz like every other voice. It speaks the sentence as one piece, and is the voice an interview falls back on
/// when the chosen engine isn't downloaded or fails to load.
public sealed class SystemVoiceEngine : ISpeechEngine
{
    public string EngineID => "system";
    public string VoiceID { get; }
    public double SampleRate => 24_000;
    private readonly VoiceInformation? voice;

    /// `identifier` is an installed voice's id; null (or one that is gone) is the best English voice installed.
    public SystemVoiceEngine(string? identifier)
    {
        voice = Pick(identifier);
        VoiceID = voice?.Id ?? identifier ?? "default";
    }

    /// The voice asked for, else English first, a natural one before the rest, else Windows' own default.
    private static VoiceInformation? Pick(string? identifier)
    {
        try
        {
            var all = SpeechSynthesizer.AllVoices;
            if (identifier is not null && all.FirstOrDefault(v => v.Id == identifier) is { } asked) return asked;
            static bool English(VoiceInformation v) => v.Language.StartsWith("en", StringComparison.OrdinalIgnoreCase);
            var best = all.Where(English)
                .OrderBy(v => v.DisplayName.Contains("Natural", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(v => v.Language.Equals("en-US", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .FirstOrDefault();
            if (best is not null) return best;
            return English(SpeechSynthesizer.DefaultVoice) ? SpeechSynthesizer.DefaultVoice : all.FirstOrDefault() ?? SpeechSynthesizer.DefaultVoice;
        }
        catch { return null; }
    }

    public async Task Prepare()
    {
        await this.Render("Okay.").ConfigureAwait(false);
    }

    public async IAsyncEnumerable<float[]> Synthesize(string text, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        float[] audio;
        using (var synthesizer = new SpeechSynthesizer())
        {
            if (voice is not null) synthesizer.Voice = voice;
            using var stream = await synthesizer.SynthesizeTextToStreamAsync(text).AsTask(cancellationToken).ConfigureAwait(false);
            var bytes = new byte[stream.Size];
            using (var read = stream.AsStreamForRead()) await read.ReadExactlyAsync(bytes, cancellationToken).ConfigureAwait(false);
            audio = Decode(bytes);
        }
        yield return audio;
    }

    /// The synthesiser's WAV (16-bit PCM, whatever rate and channels) as mono at 24 kHz.
    internal static float[] Decode(byte[] wav)
    {
        if (wav.Length < 44 || wav[0] != 'R' || wav[1] != 'I' || wav[2] != 'F' || wav[3] != 'F') throw new InvalidDataException("The system voice gave no WAV.");
        int channels = 1, rate = 22_050, bits = 16, at = -1, length = 0, position = 12;
        while (position + 8 <= wav.Length)
        {
            var id = System.Text.Encoding.ASCII.GetString(wav, position, 4);
            var size = BitConverter.ToInt32(wav, position + 4);
            if (id == "fmt ")
            {
                channels = BitConverter.ToUInt16(wav, position + 10);
                rate = BitConverter.ToInt32(wav, position + 12);
                bits = BitConverter.ToUInt16(wav, position + 22);
            }
            else if (id == "data")
            {
                at = position + 8;
                // A streamed WAV may say its length is 0 or unknown: what is left is the audio.
                length = size <= 0 || at + size > wav.Length ? wav.Length - at : size;
                break;
            }
            position += 8 + size + (size & 1);
        }
        if (at < 0 || channels < 1 || bits != 16) throw new InvalidDataException("The system voice's audio isn't 16-bit PCM.");
        var frames = length / (2 * channels);
        var mono = new float[frames];
        for (var i = 0; i < frames; i++)
        {
            double sum = 0;
            for (var c = 0; c < channels; c++) sum += BitConverter.ToInt16(wav, at + (i * channels + c) * 2) / 32768.0;
            mono[i] = (float)(sum / channels);
        }
        return StreamingResampler.Resample(mono, rate, 24_000);
    }
}
