// From windows/tools/voice-bench/Features.cs, where it was measured against the Mac fixture.
namespace OpenGrind.Speech;

/// A complex FFT of any size whose prime factors are small (400 = 2^4 · 5^2, 512 = 2^9), by recursive decimation in time.
/// Whisper's window is 400 samples, a size vDSP, and most FFT libraries, don't offer; zero-padding it to 512 would change the bins.
public sealed class MixedRadixFft
{
    readonly int n;
    readonly int[] factors;
    readonly double[] twRe, twIm;

    public MixedRadixFft(int size)
    {
        n = size;
        var f = new List<int>();
        var rest = size;
        for (var p = 2; rest > 1;)
        {
            if (rest % p == 0) { f.Add(p); rest /= p; } else p++;
        }
        factors = [.. f];
        twRe = new double[n];
        twIm = new double[n];
        for (var k = 0; k < n; k++)
        {
            twRe[k] = Math.Cos(2 * Math.PI * k / n);
            twIm[k] = -Math.Sin(2 * Math.PI * k / n);
        }
    }

    public void Transform(double[] inRe, double[] inIm, double[] outRe, double[] outIm) =>
        Rec(inRe, inIm, 0, 1, outRe, outIm, 0, n, 0);

    void Rec(double[] ir, double[] ii, int inOff, int stride, double[] or, double[] oi, int outOff, int len, int fi)
    {
        if (len == 1) { or[outOff] = ir[inOff]; oi[outOff] = ii[inOff]; return; }
        var p = factors[fi];
        var m = len / p;
        for (var q = 0; q < p; q++) Rec(ir, ii, inOff + q * stride, stride * p, or, oi, outOff + q * m, m, fi + 1);
        var scale = n / len;   // W_len^j = W_n^(j * n / len)
        Span<double> tr = stackalloc double[p], ti = stackalloc double[p];
        for (var k = 0; k < m; k++)
        {
            for (var q = 0; q < p; q++)
            {
                var w = q * k * scale % n;
                var yr = or[outOff + q * m + k];
                var yi = oi[outOff + q * m + k];
                tr[q] = yr * twRe[w] - yi * twIm[w];
                ti[q] = yr * twIm[w] + yi * twRe[w];
            }
            for (var r = 0; r < p; r++)
            {
                double sr = 0, si = 0;
                for (var q = 0; q < p; q++)
                {
                    var w = (q * r % p) * (n / p) % n;
                    sr += tr[q] * twRe[w] - ti[q] * twIm[w];
                    si += tr[q] * twIm[w] + ti[q] * twRe[w];
                }
                or[outOff + k + r * m] = sr;
                oi[outOff + k + r * m] = si;
            }
        }
    }
}

public static class Mel
{
    /// Slaney-scale triangular filters with Slaney area normalisation, `[bins × melBands]` row-major
    /// (the Mac's `WhisperLogMel.slaneyMelFilters`; librosa's `filters.mel(htk=False, norm="slaney")`).
    public static float[] Slaney(int fftSize, int sampleRate, int melBands, double maxFrequency)
    {
        var bins = fftSize / 2 + 1;
        var melMin = HertzToMel(0);
        var melMax = HertzToMel(maxFrequency);
        var edges = Enumerable.Range(0, melBands + 2).Select(i => MelToHertz(melMin + (melMax - melMin) * i / (melBands + 1))).ToArray();
        var filters = new float[bins * melBands];
        for (var m = 0; m < melBands; m++)
        {
            double lower = edges[m], centre = edges[m + 1], upper = edges[m + 2];
            var norm = 2 / (upper - lower);
            for (var b = 0; b < bins; b++)
            {
                var f = b * (sampleRate / 2.0) / (bins - 1);
                var down = (f - lower) / (centre - lower);
                var up = (upper - f) / (upper - centre);
                filters[b * melBands + m] = (float)(Math.Max(0, Math.Min(down, up)) * norm);
            }
        }
        return filters;
    }

    /// For each band, the first and last bin where its filter is not zero: a band touches a few bins, not all 201 or 257.
    public static (int First, int Last)[] Ranges(float[] filters, int bins, int bands)
    {
        var r = new (int, int)[bands];
        for (var m = 0; m < bands; m++)
        {
            int first = -1, last = -1;
            for (var b = 0; b < bins; b++)
                if (filters[b * bands + m] != 0) { if (first < 0) first = b; last = b; }
            r[m] = (first < 0 ? 0 : first, last);
        }
        return r;
    }

    static double HertzToMel(double f) => f >= 1000 ? 15 + Math.Log(f / 1000) * (27 / Math.Log(6.4)) : 3 * f / 200;
    static double MelToHertz(double m) => m >= 15 ? 1000 * Math.Exp(Math.Log(6.4) / 27 * (m - 15)) : 200 * m / 3;
}

/// Whisper's log-mel front end as Hugging Face's `WhisperFeatureExtractor` computes it (the Mac's `WhisperLogMel`):
/// 80 Slaney bands, 400-sample periodic Hann window, hop 160, centred frames with reflect padding, power spectrum,
/// log10, the last frame dropped, a floor 8 below the maximum, then (x + 4) / 4.
public sealed class WhisperLogMel
{
    public const int FftSize = 400, Hop = 160;
    readonly int bands;
    readonly float[] filters;   // [bins × bands]
    readonly (int First, int Last)[] ranges;
    readonly double[] window = new double[FftSize];
    readonly MixedRadixFft fft = new(FftSize);

    public WhisperLogMel(int melBands = 80)
    {
        bands = melBands;
        filters = Mel.Slaney(FftSize, 16000, melBands, 8000);
        ranges = Mel.Ranges(filters, FftSize / 2 + 1, melBands);
        for (var i = 0; i < FftSize; i++) window[i] = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / FftSize);
    }

    public static float[] Normalize(float[] x)
    {
        if (x.Length == 0) return x;
        double mean = 0, sq = 0;
        foreach (var v in x) { mean += v; sq += (double)v * v; }
        mean /= x.Length; sq /= x.Length;
        var scale = 1 / Math.Sqrt(Math.Max(0, sq - mean * mean) + 1e-7);
        var y = new float[x.Length];
        for (var i = 0; i < x.Length; i++) y[i] = (float)((x[i] - mean) * scale);
        return y;
    }

    /// `[bands × frames]` row-major, Whisper's `input_features` layout.
    public float[] Features(float[] samples)
    {
        var frames = samples.Length / Hop;
        if (frames == 0) return [];
        const int bins = FftSize / 2 + 1, half = FftSize / 2;
        var count = samples.Length;
        var padded = new float[count + FftSize];
        for (var i = 0; i < half; i++)
        {
            padded[i] = samples[Math.Min(count - 1, half - i)];
            padded[half + count + i] = samples[Math.Max(0, count - 2 - i)];
        }
        Array.Copy(samples, 0, padded, half, count);

        var mel = new float[bands * frames];
        var re = new double[FftSize]; var im = new double[FftSize]; var oRe = new double[FftSize]; var oIm = new double[FftSize];
        var power = new double[bins];
        for (var f = 0; f < frames; f++)
        {
            for (var t = 0; t < FftSize; t++) { re[t] = padded[f * Hop + t] * window[t]; im[t] = 0; }
            fft.Transform(re, im, oRe, oIm);
            for (var k = 0; k < bins; k++) power[k] = oRe[k] * oRe[k] + oIm[k] * oIm[k];
            for (var m = 0; m < bands; m++)
            {
                double s = 0;
                for (var k = ranges[m].First; k <= ranges[m].Last; k++) s += power[k] * filters[k * bands + m];
                mel[m * frames + f] = (float)Math.Log10(Math.Max(s, 1e-10));
            }
        }
        var max = mel.Max();
        for (var i = 0; i < mel.Length; i++) mel[i] = (Math.Max(mel[i], max - 8) + 4) / 4;
        return mel;
    }
}

/// The Parakeet streaming model's front end: pre-emphasis 0.97, a 512-point STFT of a symmetric Hann(400) window,
/// hop 160, centred with zeros, 128 Slaney bands, natural log with a 2^-24 guard. `[128 × frames]` row-major.
public sealed class EouLogMel
{
    public const int Fft = 512, Win = 400, Hop = 160, Bands = 128;
    readonly float[] filters = Mel.Slaney(Fft, 16000, Bands, 8000);
    readonly (int First, int Last)[] ranges;
    readonly double[] window = new double[Fft];
    readonly MixedRadixFft fft = new(Fft);

    public EouLogMel()
    {
        ranges = Mel.Ranges(filters, Fft / 2 + 1, Bands);
        var lead = (Fft - Win) / 2;
        for (var i = 0; i < Win; i++) window[lead + i] = 0.5 - 0.5 * Math.Cos(2 * Math.PI * i / (Win - 1));
    }

    readonly double[] frameRe = new double[Fft], frameIm = new double[Fft], frameOutRe = new double[Fft], frameOutIm = new double[Fft];
    readonly double[] framePower = new double[Fft / 2 + 1];

    /// Pre-emphasis 0.97 of one more block of a stream: `previous` is the last raw sample before it (0 at the start, where the first
    /// output is the sample itself).
    public static void PreEmphasize(ReadOnlySpan<float> raw, float previous, bool first, List<float> into)
    {
        for (var i = 0; i < raw.Length; i++)
        {
            into.Add(first && i == 0 ? raw[0] : raw[i] - 0.97f * (i == 0 ? previous : raw[i - 1]));
        }
    }

    /// Frame `f` of a stream whose pre-emphasised samples are `x[0 .. length)`: the same numbers `Features` gives that frame, so a model
    /// fed frame by frame hears what it hears fed the whole signal. Needs samples up to `f * Hop + Fft / 2`; beyond `length` it reads zeros.
    public void Frame(IReadOnlyList<float> x, int offset, int length, int f, float[] mel, int melStride, int melIndex)
    {
        const int bins = Fft / 2 + 1, pad = Fft / 2;
        var start = f * Hop - pad;
        for (var t = 0; t < Fft; t++)
        {
            var at = start + t;
            var v = at >= 0 && at < length ? x[at - offset] : 0f;
            frameRe[t] = v * window[t];
            frameIm[t] = 0;
        }
        fft.Transform(frameRe, frameIm, frameOutRe, frameOutIm);
        for (var k = 0; k < bins; k++) framePower[k] = frameOutRe[k] * frameOutRe[k] + frameOutIm[k] * frameOutIm[k];
        for (var m = 0; m < Bands; m++)
        {
            double sum = 0;
            for (var k = ranges[m].First; k <= ranges[m].Last; k++) sum += framePower[k] * filters[k * Bands + m];
            mel[m * melStride + melIndex] = (float)Math.Log(sum + Math.Pow(2, -24));
        }
    }

    public float[] Features(float[] audio)
    {
        var x = new float[audio.Length];
        x[0] = audio[0];
        for (var i = 1; i < x.Length; i++) x[i] = audio[i] - 0.97f * audio[i - 1];
        var frames = 1 + x.Length / Hop;
        const int bins = Fft / 2 + 1, pad = Fft / 2;
        var padded = new float[x.Length + Fft];
        Array.Copy(x, 0, padded, pad, x.Length);
        var mel = new float[Bands * frames];
        var re = new double[Fft]; var im = new double[Fft]; var oRe = new double[Fft]; var oIm = new double[Fft];
        var power = new double[bins];
        for (var f = 0; f < frames; f++)
        {
            for (var t = 0; t < Fft; t++) { re[t] = padded[f * Hop + t] * window[t]; im[t] = 0; }
            fft.Transform(re, im, oRe, oIm);
            for (var k = 0; k < bins; k++) power[k] = oRe[k] * oRe[k] + oIm[k] * oIm[k];
            for (var m = 0; m < Bands; m++)
            {
                double s = 0;
                for (var k = ranges[m].First; k <= ranges[m].Last; k++) s += power[k] * filters[k * Bands + m];
                mel[m * frames + f] = (float)Math.Log(s + Math.Pow(2, -24));
            }
        }
        return mel;
    }
}
