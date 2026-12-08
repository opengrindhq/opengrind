using System.Diagnostics;
using Microsoft.ML.OnnxRuntime;

namespace VoiceBench;

public static class Ort
{
    public static OrtValue Floats(float[] data, params long[] shape) => OrtValue.CreateTensorValueFromMemory(data, shape);
    public static OrtValue Longs(long[] data, params long[] shape) => OrtValue.CreateTensorValueFromMemory(data, shape);
    public static OrtValue Ints(int[] data, params long[] shape) => OrtValue.CreateTensorValueFromMemory(data, shape);

    /// Names and shapes of a session's inputs and outputs, for a first look at an unfamiliar model.
    public static string Describe(InferenceSession s)
    {
        string One(KeyValuePair<string, NodeMetadata> kv) => $"{kv.Key}:{kv.Value.ElementType.Name}[{string.Join(',', kv.Value.Dimensions)}]";
        return $"in {string.Join(' ', s.InputMetadata.Select(One))} -> out {string.Join(' ', s.OutputMetadata.Select(One))}";
    }
}

/// Silero VAD v6.2.1, the model the Mac runs as FluidAudio's Core ML conversion. This is the published ONNX file:
/// 512-sample windows (32 ms) with 64 samples of context, one state of 2×1×128.
public sealed class SileroVad : IDisposable
{
    public const int Window = 512, Context = 64;
    readonly Model model;
    readonly float[] state = new float[2 * 128];
    readonly float[] input = new float[Context + Window];
    readonly long[] rate = [16000];
    public double LoadMs => model.LoadMs;
    public string Describe => Ort.Describe(model.Session);

    public SileroVad(string dir, Options o) => model = new Model(Path.Combine(dir, "silero", "silero_vad.onnx"), o);

    public void Reset() { Array.Clear(state); Array.Clear(input, 0, Context); }

    /// Speech probability of the next 512 samples.
    public float Process(ReadOnlySpan<float> chunk)
    {
        // The context is the last 64 samples of the previous window.
        Array.Copy(input, Window, input, 0, Context);
        chunk.CopyTo(input.AsSpan(Context));
        using var x = Ort.Floats(input, 1, input.Length);
        using var st = Ort.Floats(state, 2, 1, 128);
        using var sr = Ort.Longs(rate);
        using var results = model.Session.Run(new RunOptions(),
            new Dictionary<string, OrtValue> { ["input"] = x, ["state"] = st, ["sr"] = sr }, ["output", "stateN"]);
        results[1].GetTensorDataAsSpan<float>().CopyTo(state);
        return results[0].GetTensorDataAsSpan<float>()[0];
    }

    public void Dispose() => model.Dispose();
}

/// Smart Turn v3.2 (fp32), exactly as the Mac's `SmartTurnDetector` feeds it: the last 8 s, zero-padded at the front,
/// normalised over the whole window, as Whisper log-mel `[1, 80, 800]`; the output is already a probability.
public sealed class SmartTurn : IDisposable
{
    public const int WindowSamples = 8 * 16000, Frames = 800;
    readonly Model model;
    readonly WhisperLogMel mel = new();
    public double LoadMs => model.LoadMs;
    public string Describe => Ort.Describe(model.Session);
    public double LastFeatureMs, LastModelMs;

    public SmartTurn(string dir, Options o) => model = new Model(Path.Combine(dir, "smartturn", "smart-turn-v3.2-gpu.onnx"), o);

    public static float[] Window(float[] samples)
    {
        if (samples.Length >= WindowSamples) return samples[^WindowSamples..];
        var w = new float[WindowSamples];
        Array.Copy(samples, 0, w, WindowSamples - samples.Length, samples.Length);
        return w;
    }

    public float[] Features(float[] samples) => mel.Features(WhisperLogMel.Normalize(Window(samples)));

    public float Score(float[] samples)
    {
        var sw = Stopwatch.StartNew();
        var features = Features(samples);
        LastFeatureMs = sw.Elapsed.TotalMilliseconds;
        return ScoreFeatures(features);
    }

    public float ScoreFeatures(float[] features)
    {
        var sw = Stopwatch.StartNew();
        using var x = Ort.Floats(features, 1, 80, Frames);
        using var results = model.Session.Run(new RunOptions(), new Dictionary<string, OrtValue> { ["input_features"] = x }, [model.Session.OutputNames[0]]);
        var p = results[0].GetTensorDataAsSpan<float>()[0];
        LastModelMs = sw.Elapsed.TotalMilliseconds;
        return p;
    }

    public void Dispose() => model.Dispose();
}
