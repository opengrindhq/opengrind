using System.Diagnostics;
using System.Text.Json;

namespace VoiceBench;

public static partial class Commands
{
    static readonly string[] Sentences =
    [
        "Okay.",
        "Take your time, and tell me what you are thinking.",
        "So how would you check whether two strings are anagrams of each other?",
        "Good, that works, but let us look at the cost of the inner loop, because the input could hold a million numbers.",
    ];

    /// Pocket TTS: time to first audio, real-time factor and memory; with `--save <dir>` also writes the sentences as a clip set
    /// that `tdt --clips <dir>` can transcribe back, which checks the voice is intelligible.
    public static void Tts(Options o, double baseline)
    {
        Out.Head($"Pocket TTS 100M, english_2026-04 (ONNX, {o.Precision})");
        using var tts = new PocketTts(o.Models, o);
        Out.Row("models", tts.Describe);
        Out.Row("load", $"{Out.F(tts.LoadMs, 0)} ms");
        Console.WriteLine(Mem.Line("after load", baseline));

        var reference = Wav.Read(Path.Combine(o.Clips, "reference.wav"), tts.SampleRate);
        var sw = Stopwatch.StartNew();
        var voice = tts.Voice(reference);
        Out.Row("voice from a 6 s recording", $"{Out.F(sw.Elapsed.TotalMilliseconds, 0)} ms, once per voice (encoder plus priming the transformer)");
        tts.Speak(Sentences[1], voice);   // warm-up
        Console.WriteLine(Mem.Line("after first sentence", baseline));

        var save = o.Has("save") ? o.Get("save", "") : null;
        if (save != null) Directory.CreateDirectory(save);
        var firsts = new List<double>(); var frames = new List<double>();
        double audioSeconds = 0, computeSeconds = 0;
        var saved = new List<object>();
        for (var i = 0; i < Sentences.Length; i++)
        {
            var runs = Enumerable.Range(0, 3).Select(_ => tts.Speak(Sentences[i], voice)).ToList();
            var first = runs.Select(r => r.FirstAudioMs).ToList();
            var run = runs[0];
            var seconds = run.Audio.Length / (double)tts.SampleRate;
            var compute = runs.Average(r => r.TotalMs) / 1000;
            audioSeconds += seconds; computeSeconds += compute;
            firsts.Add(Stats.Percentile(first, 50));
            frames.AddRange(run.FrameMs);
            Out.Row($"sentence {i + 1} ({seconds:F1} s of audio)", $"first audio {Out.F(Stats.Percentile(first, 50), 0)} ms, total {Out.F(compute * 1000, 0)} ms, {Out.F(seconds / compute, 1)}x real time");
            if (save != null)
            {
                var name = $"pocket-{i + 1}.wav";
                Wav.Write(Path.Combine(save, name), Resample.Linear(run.Audio, tts.SampleRate, 16000), 16000);
                saved.Add(new { file = name, voice = "pocket", id = $"s{i + 1}", kind = "tts", text = Sentences[i] });
            }
        }
        if (save != null) File.WriteAllText(Path.Combine(save, "clips.json"), JsonSerializer.Serialize(new { clips = saved }));
        Out.Row("first audio, all sentences", $"median {Out.F(Stats.Percentile(firsts, 50), 0)} ms, max {Out.F(firsts.Max(), 0)} ms");
        Out.Row("real-time factor", $"{Out.F(audioSeconds / computeSeconds, 1)}x (audio seconds per compute second; the Mac's Pocket TTS runs 4.2 to 4.9x)");
        Out.Row("per audio frame (80 ms)", Stats.Summary(frames));
    }
}
