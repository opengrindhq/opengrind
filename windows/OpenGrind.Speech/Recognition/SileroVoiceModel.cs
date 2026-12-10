using Microsoft.ML.OnnxRuntime;

namespace OpenGrind.Speech;

/// Silero VAD 6.2.1 as the published ONNX file: 512-sample windows (32 ms) with 64 samples of context and one recurrent state of 2×1×128.
///
/// The ears' timing is built on the Mac's 256 ms "unified" window (eight 32 ms windows in one call; docs/mac/modules/audio.md), so this
/// model keeps that interface: a call takes 4096 samples and scores its eight windows. The Mac's window scores high once about 70 ms of it
/// is speech, so the value returned is the second highest of the eight: two windows (64 ms) of speech, not one 32 ms burst, which is what
/// a click or a chair looks like to this model.
///
/// The Mac runs four streams because its model only takes 256 ms at a time. This one scores every 32 ms window, so it runs one stream and
/// scores each window once: a call whose window follows on from the last one's end only runs the windows past it, and the eight scores
/// that cover the call's window give its value. A quarter of the four streams' work, for the same windows and scores.
public sealed class SileroVoiceModel : IVoiceProbabilityModel, IDisposable
{
    public const int SubWindow = 512, Context = 64;
    public int WindowSamples => 4096;

    private readonly OnnxModel model;
    private readonly Lock gate = new();
    private readonly float[] state = new float[2 * 128];
    private readonly float[] input = new float[Context + SubWindow];
    /// The scores of the last eight 32 ms windows, oldest first.
    private readonly float[] recent = new float[4096 / SubWindow];
    /// Where the audio scored so far ends; −1 before any.
    private int scoredUntil = -1;

    public SileroVoiceModel(string path) => model = new OnnxModel(path, threads: 1);

    public Task<float> Probability(float[] window, int end)
    {
        lock (gate) return Task.FromResult(Run(window, end));
    }

    private float Run(float[] window, int end)
    {
        if (window.Length != WindowSamples) throw new ArgumentException($"a window is {WindowSamples} samples, not {window.Length}");
        var start = end - window.Length;
        // Audio that doesn't follow on from the last call (a new session, or a gap) starts the stream again.
        if (end <= scoredUntil || start > scoredUntil || (end - scoredUntil) % SubWindow != 0)
        {
            Array.Clear(state);
            Array.Clear(input);
            scoredUntil = start;
        }
        var rate = new long[] { 16000 };
        for (var at = scoredUntil - start; at < window.Length; at += SubWindow)
        {
            // The context is the last 64 samples of the previous window.
            Array.Copy(input, SubWindow, input, 0, Context);
            Array.Copy(window, at, input, Context, SubWindow);
            using var x = Ort.Floats(input, 1, input.Length);
            using var s = Ort.Floats(state, 2, 1, 128);
            using var sr = Ort.Longs(rate);
            using var results = model.Run(
                new Dictionary<string, OrtValue> { ["input"] = x, ["state"] = s, ["sr"] = sr }, ["output", "stateN"]);
            results[1].GetTensorDataAsSpan<float>().CopyTo(state);
            Array.Copy(recent, 1, recent, 0, recent.Length - 1);
            recent[^1] = results[0].GetTensorDataAsSpan<float>()[0];
        }
        scoredUntil = end;
        return SecondHighest(recent);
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
