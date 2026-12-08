using System.Diagnostics;

namespace VoiceBench;

public static partial class Commands
{
    /// The inputs and outputs of every model file under --models, as ONNX Runtime reads them.
    public static void Inspect(Options o)
    {
        foreach (var file in Directory.EnumerateFiles(o.Models, "*.onnx", SearchOption.AllDirectories).Order())
        {
            var so = new Microsoft.ML.OnnxRuntime.SessionOptions { GraphOptimizationLevel = Microsoft.ML.OnnxRuntime.GraphOptimizationLevel.ORT_DISABLE_ALL };
            try { using var s = new Microsoft.ML.OnnxRuntime.InferenceSession(file, so); Out.Row(Path.GetRelativePath(o.Models, file), Ort.Describe(s)); }
            catch (Exception e) { Out.Row(Path.GetRelativePath(o.Models, file), "FAILED " + e.Message.Split('\n')[0]); }
        }
    }

    /// Speech probability per 32 ms window over every clip; per-window latency and real-time factor.
    public static void Vad(Options o, double baseline)
    {
        Out.Head("Silero VAD v6.2.1 (ONNX)");
        using var vad = new SileroVad(o.Models, o);
        Out.Row("signature", vad.Describe);
        Out.Row("load", $"{Out.F(vad.LoadMs, 0)} ms");
        Console.WriteLine(Mem.Line("after load", baseline));
        var clips = Clips.Load(o.Clips);
        var ms = new List<double>();
        double audioSeconds = 0, computeSeconds = 0;
        var speechShare = new List<double>();
        foreach (var rep in Enumerable.Range(0, 3))
            foreach (var clip in clips)
            {
                var x = Wav.Read(clip.File, 16000);
                vad.Reset();
                var probs = new List<float>();
                for (var i = 0; i + SileroVad.Window <= x.Length; i += SileroVad.Window)
                {
                    var t = Stopwatch.GetTimestamp();
                    probs.Add(vad.Process(x.AsSpan(i, SileroVad.Window)));
                    var dt = Stopwatch.GetElapsedTime(t).TotalMilliseconds;
                    if (rep > 0) { ms.Add(dt); computeSeconds += dt / 1000; audioSeconds += SileroVad.Window / 16000.0; }
                }
                if (rep == 0) speechShare.Add(probs.Count(p => p > 0.5) / (double)probs.Count);
            }
        Out.Row("windows timed", $"{ms.Count} ({Out.F(audioSeconds, 1)} s of audio)");
        Out.Row("per 32 ms window", Stats.Summary(ms));
        Out.Row("real-time factor", $"{Out.F(audioSeconds / computeSeconds, 0)}x faster than real time");
        Out.Row("speech share of windows", $"median {Out.F(Stats.Percentile(speechShare, 50) * 100, 0)} % over {clips.Count} clips (speech with short lead and tail)");
        vad.Reset();
        var silence = new float[SileroVad.Window];
        var quiet = Enumerable.Range(0, 30).Select(_ => vad.Process(silence)).Max();
        Out.Row("max probability on silence", Out.F(quiet, 3));
    }

    /// Smart Turn v3.2: the reference check against the Mac's recorded values, then scores and latency on the clips.
    public static void Turn(Options o, double baseline)
    {
        Out.Head("Smart Turn v3.2 fp32 (ONNX)");
        using var turn = new SmartTurn(o.Models, o);
        Out.Row("signature", turn.Describe);
        Out.Row("load", $"{Out.F(turn.LoadMs, 0)} ms");
        Console.WriteLine(Mem.Line("after load", baseline));

        // The Mac's fixture (mac/Tests/OpenGrindAudioTests/Fixtures): the same synthetic signal, scored by the Python reference.
        var signal = Fixture.Signal();
        var features = turn.Features(signal);
        var p = turn.ScoreFeatures(features);
        Out.Row("fixture: feature max", $"{Out.F(features.Max(), 6)} (Mac fixture 1.754848)");
        Out.Row("fixture: feature mean", $"{Out.F(features.Average(), 6)} (Mac fixture -0.01462766)");
        Out.Row("fixture: probability", $"{Out.F(p, 7)} (Mac fixture 0.3089932, Core ML on the Mac)");

        var clips = Clips.Load(o.Clips);
        var featureMs = new List<double>();
        var modelMs = new List<double>();
        foreach (var clip in clips.Take(6))
        {
            var x = Wav.Read(clip.File, 16000);
            var whole = turn.Score(x);
            var cut = turn.Score(x[..(int)(x.Length * 0.45)]);
            Out.Row($"{clip.Voice} {clip.Id}", $"whole {Out.F(whole, 3)}  cut at 45% {Out.F(cut, 3)}  \"{clip.Text[..Math.Min(48, clip.Text.Length)]}\"");
        }
        var window = Wav.Read(clips[0].File, 16000);
        for (var i = 0; i < o.Runs; i++)
        {
            turn.Score(window);
            if (i > 0) { featureMs.Add(turn.LastFeatureMs); modelMs.Add(turn.LastModelMs); }
        }
        Out.Row("log-mel front end, 8 s window", Stats.Summary(featureMs));
        Out.Row("model", Stats.Summary(modelMs));
        Out.Row("per pause (front end + model)", $"median {Out.F(Stats.Percentile(featureMs, 50) + Stats.Percentile(modelMs, 50))} ms");
    }
}

/// The synthetic signal the Mac's tests and its Python fixture both generate, sample for sample.
public static class Fixture
{
    public static float[] Signal(int n = 32000)
    {
        var s = new float[n];
        long state = 12345;
        var duration = n / 16000.0;
        for (var i = 0; i < n; i++)
        {
            var t = i / 16000.0;
            var envelope = Math.Min(1.0, t / 0.02) * Math.Min(1.0, (duration - t) / 0.02);
            var tone = 0.30 * Math.Sin(2 * Math.PI * 150 * t) + 0.20 * Math.Sin(2 * Math.PI * 450 * t + 0.3)
                + 0.10 * Math.Sin(2 * Math.PI * 1200 * t + 1.1) + 0.05 * Math.Sin(2 * Math.PI * 2500 * t + 2.0)
                + 0.02 * Math.Sin(2 * Math.PI * 5000 * t);
            state = (state * 1103515245 + 12345) % 2147483648;
            var noise = (state / 2147483648.0 - 0.5) * 0.02;
            s[i] = (float)(envelope * tone + noise);
        }
        return s;
    }
}
