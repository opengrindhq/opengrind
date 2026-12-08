using System.Diagnostics;
using System.Globalization;
using Microsoft.ML.OnnxRuntime;

namespace VoiceBench;

/// Options shared by every command: `--models <dir> --clips <dir> --ep cpu|dml --threads <n> --runs <n> --precision int8|fp32`.
public sealed class Options
{
    readonly Dictionary<string, string> values = new();
    public List<string> Positional { get; } = [];

    public Options(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i].StartsWith("--", StringComparison.Ordinal))
                values[args[i][2..]] = i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal) ? args[++i] : "true";
            else Positional.Add(args[i]);
        }
    }

    public string Get(string key, string fallback) => values.TryGetValue(key, out var v) ? v : fallback;
    public int Int(string key, int fallback) => values.TryGetValue(key, out var v) ? int.Parse(v, CultureInfo.InvariantCulture) : fallback;
    public bool Has(string key) => values.ContainsKey(key);

    public string Models => Get("models", OperatingSystem.IsWindows() ? @"C:\vbmodels" : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "VMs", "opengrind-win11", "voice-models"));
    public string Clips => Get("clips", OperatingSystem.IsWindows() ? @"C:\vbclips" : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "VMs", "opengrind-win11", "voice-clips"));
    public string ExecutionProvider => Get("ep", "cpu");
    public int Threads => Int("threads", Math.Min(Environment.ProcessorCount, 4));
    public int Runs => Int("runs", 20);
    public string Precision => Get("precision", "int8");
}

/// One ONNX Runtime session on the chosen execution provider, with how long it took to load.
public sealed class Model : IDisposable
{
    public InferenceSession Session { get; }
    public double LoadMs { get; }
    public string Path { get; }

    public Model(string path, Options o, bool allowDml = true)
    {
        Path = path;
        var sw = Stopwatch.StartNew();
        var so = new SessionOptions { GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL };
        so.IntraOpNumThreads = o.Threads;
        so.InterOpNumThreads = 1;
        // With spinning on, ORT's workers busy-wait after each run (docs/mac/modules/audio.md, "Smart Turn": it burns a core per thread).
        so.AddSessionConfigEntry("session.intra_op.allow_spinning", "0");
        if (o.ExecutionProvider == "dml" && allowDml)
        {
#if DML
            so.EnableMemoryPattern = false;
            so.ExecutionMode = ExecutionMode.ORT_SEQUENTIAL;
            so.AppendExecutionProvider_DML(0);
#else
            throw new InvalidOperationException("this build has no DirectML: build with -p:Dml=true");
#endif
        }
        Session = new InferenceSession(path, so);
        LoadMs = sw.Elapsed.TotalMilliseconds;
    }

    public void Dispose() => Session.Dispose();
}

public static class Stats
{
    public static double Percentile(IReadOnlyList<double> values, double p)
    {
        if (values.Count == 0) return double.NaN;
        var s = values.OrderBy(x => x).ToArray();
        var rank = p / 100 * (s.Length - 1);
        var lo = (int)Math.Floor(rank);
        var hi = (int)Math.Ceiling(rank);
        return s[lo] + (s[hi] - s[lo]) * (rank - lo);
    }

    public static string Summary(IReadOnlyList<double> ms) =>
        $"median {Percentile(ms, 50):F2} ms, p95 {Percentile(ms, 95):F2} ms, max {ms.Max():F2} ms (n={ms.Count})";
}

public static class Mem
{
    /// Working set and peak working set of this process, in MB, after a collection.
    public static (double Current, double Peak) Now()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        var p = Process.GetCurrentProcess();
        p.Refresh();
        return (p.WorkingSet64 / 1048576.0, p.PeakWorkingSet64 / 1048576.0);
    }

    public static string Line(string label, double baselineMb)
    {
        var (cur, peak) = Now();
        return $"memory {label}: working set {cur:F0} MB (+{cur - baselineMb:F0} over the empty process), peak {peak:F0} MB";
    }
}

public static class Out
{
    public static void Head(string s) => Console.WriteLine($"\n== {s}");
    public static void Row(string key, string value) => Console.WriteLine($"{key,-34} {value}");
    public static string F(double v, int d = 2) => v.ToString("F" + d, CultureInfo.InvariantCulture);
}

/// Word error rate with a plain normaliser: lower case, letters, digits and apostrophes only.
public static class Wer
{
    public static string[] Words(string text)
    {
        var chars = text.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) || c == '\'' ? c : ' ').ToArray();
        return new string(chars).Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    /// (edit distance, reference length)
    public static (int Errors, int Length) Score(string reference, string hypothesis)
    {
        var r = Words(reference);
        var h = Words(hypothesis);
        var d = new int[r.Length + 1, h.Length + 1];
        for (var i = 0; i <= r.Length; i++) d[i, 0] = i;
        for (var j = 0; j <= h.Length; j++) d[0, j] = j;
        for (var i = 1; i <= r.Length; i++)
            for (var j = 1; j <= h.Length; j++)
                d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (r[i - 1] == h[j - 1] ? 0 : 1));
        return (d[r.Length, h.Length], r.Length);
    }
}

public sealed record Clip(string File, string Voice, string Id, string Kind, string Text);

public static class Clips
{
    public static List<Clip> Load(string dir)
    {
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "clips.json")));
        return doc.RootElement.GetProperty("clips").EnumerateArray().Select(c => new Clip(
            Path.Combine(dir, c.GetProperty("file").GetString()!), c.GetProperty("voice").GetString()!,
            c.GetProperty("id").GetString()!, c.GetProperty("kind").GetString()!, c.GetProperty("text").GetString()!)).ToList();
    }
}

public static class Wav
{
    /// A 16-bit PCM or 32-bit float WAV file as mono floats, and its sample rate.
    public static (float[] Samples, int Rate) Read(string path)
    {
        var b = File.ReadAllBytes(path);
        if (b.Length < 44 || b[0] != 'R' || b[8] != 'W') throw new InvalidDataException($"{path} is not a WAV file");
        int pos = 12, channels = 1, rate = 16000, bits = 16, format = 1;
        int dataAt = -1, dataLen = 0;
        while (pos + 8 <= b.Length)
        {
            var id = System.Text.Encoding.ASCII.GetString(b, pos, 4);
            var len = BitConverter.ToInt32(b, pos + 4);
            if (id == "fmt ")
            {
                format = BitConverter.ToUInt16(b, pos + 8);
                channels = BitConverter.ToUInt16(b, pos + 10);
                rate = BitConverter.ToInt32(b, pos + 12);
                bits = BitConverter.ToUInt16(b, pos + 22);
            }
            else if (id == "data") { dataAt = pos + 8; dataLen = Math.Min(len < 0 ? int.MaxValue : len, b.Length - dataAt); break; }
            pos += 8 + len + (len & 1);
        }
        if (dataAt < 0) throw new InvalidDataException($"{path} has no data chunk");
        var frameBytes = channels * bits / 8;
        var n = dataLen / frameBytes;
        var s = new float[n];
        for (var i = 0; i < n; i++)
        {
            double sum = 0;
            for (var c = 0; c < channels; c++)
            {
                var at = dataAt + i * frameBytes + c * bits / 8;
                sum += bits == 16 ? BitConverter.ToInt16(b, at) / 32768.0
                    : format == 3 && bits == 32 ? BitConverter.ToSingle(b, at)
                    : bits == 32 ? BitConverter.ToInt32(b, at) / 2147483648.0
                    : throw new InvalidDataException($"{bits}-bit WAV not supported");
            }
            s[i] = (float)(sum / channels);
        }
        return (s, rate);
    }

    /// The file's samples at `rate` Hz.
    public static float[] Read(string path, int rate)
    {
        var (s, r) = Read(path);
        return r == rate ? s : Resample.Linear(s, r, rate);
    }

    public static void Write(string path, float[] samples, int rate)
    {
        using var f = File.Create(path);
        using var w = new BinaryWriter(f);
        w.Write("RIFF"u8); w.Write(36 + samples.Length * 2); w.Write("WAVE"u8);
        w.Write("fmt "u8); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data"u8); w.Write(samples.Length * 2);
        foreach (var x in samples) w.Write((short)Math.Clamp((int)Math.Round(x * 32767), short.MinValue, short.MaxValue));
    }
}

public static class Resample
{
    /// Linear interpolation: fine for these clips (they are speech at 16 kHz or 24 kHz, and the models take 16 kHz).
    /// The app's resampler is the audio layer's job (the Mac uses AVAudioConverter at mastering quality).
    public static float[] Linear(float[] x, int from, int to)
    {
        if (from == to) return x;
        var n = (int)((long)x.Length * to / from);
        var y = new float[n];
        var step = (double)from / to;
        for (var i = 0; i < n; i++)
        {
            var p = i * step;
            var k = (int)p;
            var f = (float)(p - k);
            y[i] = k + 1 < x.Length ? x[k] * (1 - f) + x[k + 1] * f : x[^1];
        }
        return y;
    }
}
