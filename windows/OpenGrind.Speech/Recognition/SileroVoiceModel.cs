using Microsoft.ML.OnnxRuntime;

namespace OpenGrind.Speech;

/// Silero VAD 6.2.1 as the published ONNX file: 512-sample windows (32 ms) with 64 samples of context and one recurrent state of 2×1×128.
///
/// The ears' timing is built on the Mac's 256 ms "unified" window (eight 32 ms windows in one call; docs/mac/modules/audio.md), so this
/// model keeps that interface: a call takes 4096 samples and runs its eight windows through the stream's own state, in order. The Mac's
/// window scores high once about 70 ms of it is speech, so the value returned is the second highest of the eight: two windows (64 ms)
/// of speech, not one 32 ms burst, which is what a click or a chair looks like to this model.
public sealed class SileroVoiceModel : IVoiceProbabilityModel, IDisposable
{
    public const int SubWindow = 512, Context = 64;
    public int WindowSamples => 4096;

    private readonly OnnxModel model;
    private readonly Dictionary<int, Stream> streams = [];

    private sealed class Stream
    {
        public readonly float[] State = new float[2 * 128];
        public readonly float[] Input = new float[Context + SubWindow];
    }

    public SileroVoiceModel(string path) => model = new OnnxModel(path, threads: 1);

    public Task<float> Probability(float[] window, int stream) => Task.FromResult(Run(window, stream));

    private float Run(float[] window, int streamIndex)
    {
        if (!streams.TryGetValue(streamIndex, out var stream)) streams[streamIndex] = stream = new Stream();
        Span<float> scores = stackalloc float[window.Length / SubWindow];
        var rate = new long[] { 16000 };
        for (var i = 0; i < scores.Length; i++)
        {
            // The context is the last 64 samples of the previous window.
            Array.Copy(stream.Input, SubWindow, stream.Input, 0, Context);
            Array.Copy(window, i * SubWindow, stream.Input, Context, SubWindow);
            using var x = Ort.Floats(stream.Input, 1, stream.Input.Length);
            using var state = Ort.Floats(stream.State, 2, 1, 128);
            using var sr = Ort.Longs(rate);
            using var results = model.Run(
                new Dictionary<string, OrtValue> { ["input"] = x, ["state"] = state, ["sr"] = sr }, ["output", "stateN"]);
            results[1].GetTensorDataAsSpan<float>().CopyTo(stream.State);
            scores[i] = results[0].GetTensorDataAsSpan<float>()[0];
        }
        return SecondHighest(scores);
    }

    /// The second highest of `scores` (the highest when there is one).
    public static float SecondHighest(ReadOnlySpan<float> scores)
    {
        float first = 0, second = 0;
        foreach (var s in scores)
        {
            if (s > first) { second = first; first = s; }
            else if (s > second) second = s;
        }
        return scores.Length > 1 ? second : first;
    }

    public void Dispose() => model.Dispose();
}
