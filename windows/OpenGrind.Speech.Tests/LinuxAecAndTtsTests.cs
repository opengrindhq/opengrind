using System.Buffers.Binary;
using System.Text;
using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

public class LinuxAecAndTtsTests
{
    [Fact]
    public void WebRtcEchoCancellerReturnsCleanReasonWhenNativeLibraryMissing()
    {
        if (!OperatingSystem.IsLinux()) { Assert.Skip("Linux software AEC tests run on Linux only"); return; }
        var canceller = WebRtcEchoCanceller.TryCreate(out var why, libraryPath: "/nonexistent/libopengrind_aec.so");
        Assert.Null(canceller);
        Assert.False(string.IsNullOrWhiteSpace(why));
    }

    [Fact]
    public void WebRtcEchoCancellerAttenuatesSyntheticEcho()
    {
        if (!OperatingSystem.IsLinux()) { Assert.Skip("Linux software AEC tests run on Linux only"); return; }
        using var canceller = WebRtcEchoCanceller.TryCreate(out var why);
        if (canceller is null) Assert.Fail($"libopengrind_aec.so was not loaded: {why}");

        const int rate = 16_000;
        const int frame = 160; // 10 ms
        const int totalFrames = 250; // 2.5 s so AEC converges cleanly
        const int delaySamples = 320; // 20 ms acoustic delay
        var rng = new Random(42);
        var farSignal = new float[totalFrames * frame];
        for (var i = 0; i < farSignal.Length; i++)
        {
            var t = i / (double)rate;
            // Speech-like broadband + harmonic signal (AEC converges rapidly on non-stationary/broadband audio).
            var envelope = (float)(0.5 + 0.5 * Math.Sin(2 * Math.PI * 3.2 * t));
            var noise = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.25f;
            var harmonic = 0.2f * MathF.Sin((float)(2 * Math.PI * 310 * t)) + 0.15f * MathF.Sin((float)(2 * Math.PI * 740 * t));
            farSignal[i] = Math.Clamp((noise + harmonic) * envelope, -0.9f, 0.9f);
        }

        // Mic receives attenuated delayed far-end echo (0.6x, 20 ms delay) with no near-end speech.
        var micSignal = new float[farSignal.Length];
        for (var i = delaySamples; i < micSignal.Length; i++)
            micSignal[i] = 0.6f * farSignal[i - delaySamples];

        var cleaned = new List<float>(farSignal.Length);
        var renderBlock = new float[frame];
        var micBlock = new float[frame];
        for (var f = 0; f < totalFrames; f++)
        {
            Array.Copy(farSignal, f * frame, renderBlock, 0, frame);
            Array.Copy(micSignal, f * frame, micBlock, 0, frame);
            canceller.AddReference(renderBlock);
            var outBlock = canceller.Process(micBlock, rate);
            if (outBlock is not null) cleaned.AddRange(outBlock);
        }

        Assert.Equal(farSignal.Length, cleaned.Count);
        // Measure over the final 1.0 s (after 1.5 s of convergence).
        var start = 150 * frame;
        var count = 100 * frame;
        double Rms(IReadOnlyList<float> s) => Math.Sqrt(Enumerable.Range(start, count).Sum(i => (double)s[i] * s[i]) / count);
        var inputRms = Rms(micSignal);
        var outputRms = Rms(cleaned);
        var attenuationDb = 20.0 * Math.Log10(inputRms / Math.Max(outputRms, 1e-9));
        Assert.True(attenuationDb >= 10.0, $"Expected >= 10 dB echo attenuation, got {attenuationDb:F2} dB (in={inputRms:F4}, out={outputRms:F4})");

        // Double Dispose must be idempotent (no double dlclose).
        canceller.Dispose();
        canceller.Dispose();
    }

    [Fact]
    public void LinuxSystemVoiceEngineDecodesAndResamplesWavTo24kHz()
    {
        const int srcRate = 16_000;
        const int srcSamples = 1600; // 0.1 s
        var pcm = new short[srcSamples];
        for (var i = 0; i < srcSamples; i++)
            pcm[i] = (short)Math.Round(0.5 * 32767.0 * Math.Sin(2.0 * Math.PI * 440.0 * i / srcRate));

        var wav = BuildPcm16Wav(pcm, srcRate, channels: 1);
        var decoded = LinuxSystemVoiceEngine.DecodeWav(wav);
        Assert.InRange(decoded.Length, 2370, 2430); // ~0.1 s at 24 kHz
        var peak = decoded.Max(MathF.Abs);
        Assert.InRange(peak, 0.45f, 0.55f);

        // Streamed WAVs often carry 0xFFFFFFFF as the data chunk length; DecodeWav must clamp to buffer length.
        var streamed = (byte[])wav.Clone();
        BinaryPrimitives.WriteUInt32LittleEndian(streamed.AsSpan(40, 4), uint.MaxValue);
        var decodedStreamed = LinuxSystemVoiceEngine.DecodeWav(streamed);
        Assert.Equal(decoded.Length, decodedStreamed.Length);

        // Malformed huge non-data chunk size must terminate cleanly without overflowing.
        var bad = (byte[])wav.Clone();
        Encoding.ASCII.GetBytes("JUNK").CopyTo(bad, 36);
        BinaryPrimitives.WriteUInt32LittleEndian(bad.AsSpan(40, 4), 0x7FFF_FFF0u);
        Assert.Empty(LinuxSystemVoiceEngine.DecodeWav(bad));
    }

    [Fact]
    public async Task LinuxSystemVoiceEngineSynthesizesNonEmptyAudioWithEspeakNg()
    {
        if (!OperatingSystem.IsLinux()) { Assert.Skip("espeak-ng synthesis test runs on Linux only"); return; }
        if (!LinuxSystemVoiceEngine.IsAvailable) { Assert.Skip("espeak-ng is not installed"); return; }

        var engine = new LinuxSystemVoiceEngine();
        await engine.Prepare();
        var chunks = new List<float[]>();
        await foreach (var chunk in engine.Synthesize("Hello from OpenGrind"))
            chunks.Add(chunk);

        var totalSamples = chunks.Sum(c => c.Length);
        Assert.True(totalSamples > 2400, $"Expected > 0.1 s of 24 kHz audio, got {totalSamples} samples");
        var peak = chunks.SelectMany(c => c).Max(MathF.Abs);
        Assert.True(peak > 0.01f, $"Expected audible energy, got peak {peak}");

        var voices = LinuxSystemVoiceEngine.ListVoices();
        Assert.NotEmpty(voices);
    }

    [Fact]
    public async Task LinuxSystemVoiceEngineDegradesQuietlyWhenMissing()
    {
        var engine = new LinuxSystemVoiceEngine(voice: null, executable: "/nonexistent/espeak-ng");
        await engine.Prepare();
        var chunks = new List<float[]>();
        await foreach (var chunk in engine.Synthesize("Fallback silence test"))
            chunks.Add(chunk);
        Assert.NotEmpty(chunks);
        Assert.All(chunks.SelectMany(c => c), s => Assert.Equal(0f, s));
    }

    private static byte[] BuildPcm16Wav(short[] pcm, int sampleRate, short channels)
    {
        var dataBytes = pcm.Length * 2;
        var wav = new byte[44 + dataBytes];
        Encoding.ASCII.GetBytes("RIFF").CopyTo(wav, 0);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(4, 4), 36 + dataBytes);
        Encoding.ASCII.GetBytes("WAVE").CopyTo(wav, 8);
        Encoding.ASCII.GetBytes("fmt ").CopyTo(wav, 12);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(16, 4), 16);
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(20, 2), 1); // PCM
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(22, 2), channels);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(24, 4), sampleRate);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(28, 4), sampleRate * channels * 2);
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(32, 2), (short)(channels * 2));
        BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(34, 2), 16);
        Encoding.ASCII.GetBytes("data").CopyTo(wav, 36);
        BinaryPrimitives.WriteInt32LittleEndian(wav.AsSpan(40, 4), dataBytes);
        for (var i = 0; i < pcm.Length; i++)
            BinaryPrimitives.WriteInt16LittleEndian(wav.AsSpan(44 + i * 2, 2), pcm[i]);
        return wav;
    }
}
