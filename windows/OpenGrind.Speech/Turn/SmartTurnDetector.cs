using Microsoft.ML.OnnxRuntime;

namespace OpenGrind.Speech;

/// Smart Turn v3.2: the probability that a speaker has finished their turn, from the audio alone. The Mac runs the converted fp32 model on
/// Core ML; here it is the published fp32 ONNX file on the CPU (the int8 file's output is chaotic: audio.md § fp32, not int8). The
/// preprocessing is pipecat's exactly: the last 8 s of 16 kHz audio, zero-padded at the front when shorter, normalised over the whole
/// window, as Whisper log-mel `[1, 80, 800]`. On the Mac's fixture signal it scores 0.3089938 here and 0.3089932 there.
public sealed class SmartTurnDetector : ITurnEndModel, IDisposable
{
    public const int SampleRate = 16_000;
    public const int WindowSamples = 8 * 16_000;
    /// Feature frames in the window: the model's input is fixed at `[1, 80, 800]`.
    public const int Frames = 800;

    private readonly OnnxModel model;
    private readonly WhisperLogMel extractor = new();
    private readonly Lock gate = new();

    public SmartTurnDetector(string path) => model = new OnnxModel(path);

    /// The 8 s window the model sees: the tail of `samples`, left-padded with zeros.
    public static float[] Window(float[] samples)
    {
        if (samples.Length >= WindowSamples) return samples[^WindowSamples..];
        var window = new float[WindowSamples];
        Array.Copy(samples, 0, window, WindowSamples - samples.Length, samples.Length);
        return window;
    }

    public Task<double> Probability(float[] turnAudio) => Task.FromResult(Predict(turnAudio));

    /// Scores the turn so far. Pass the whole turn (or at least its last 8 s), ending at the pause.
    public double Predict(float[] samples)
    {
        var features = extractor.Features(WhisperLogMel.Normalize(Window(samples)));
        return Run(features);
    }

    /// Runs the model on precomputed `[80 × 800]` features, mel band major.
    public double Run(float[] features)
    {
        if (features.Length != 80 * Frames) throw new InvalidOperationException($"Smart Turn: expected {80 * Frames} feature values, got {features.Length}");
        lock (gate)
        {
            using var x = Ort.Floats(features, 1, 80, Frames);
            using var results = model.Run(new Dictionary<string, OrtValue> { ["input_features"] = x }, [model.Session.OutputNames[0]]);
            return results[0].GetTensorDataAsSpan<float>()[0];
        }
    }

    public void Dispose() => model.Dispose();
}
