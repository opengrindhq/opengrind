using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.Speech.Tests;

public class LinuxAudioTests
{

    [Theory]
    [InlineData("analog-output-headphones", null, null, OutputRoute.Headphones)]
    [InlineData("headset-output", null, null, OutputRoute.Headphones)]
    [InlineData("bluez-output", "audio-headset", "Bluetooth Headset", OutputRoute.Headphones)]
    [InlineData("a2dp-sink", "audio-headphones", "WH-1000XM5", OutputRoute.Headphones)]
    [InlineData("analog-output-speaker", null, "Built-in Audio Speakers", OutputRoute.Speakers)]
    [InlineData("hdmi-output-0", null, "HDMI / DisplayPort", OutputRoute.Speakers)]
    [InlineData("analog-output-lineout", null, null, OutputRoute.Unknown)]
    [InlineData(null, null, null, OutputRoute.Unknown)]
    public void ClassifyPortIdentifiesHeadphonesHeadsetBluetoothSpeakersAndUnknown(
        string? portName, string? iconName, string? description, OutputRoute expected)
    {
        Assert.Equal(expected, LinuxOutputRoutes.ClassifyPort(portName, iconName, description));
    }

    [Fact]
    public void PipeWirePulseBackendDegradesGracefullyWithoutAudioServer()
    {
        if (!OperatingSystem.IsLinux()) { Assert.Skip("Linux audio backend tests run on Linux only"); return; }
        var previous = Environment.GetEnvironmentVariable("PULSE_SERVER");
        Environment.SetEnvironmentVariable("PULSE_SERVER", "unix:/tmp/opengrind-nonexistent-pulse-socket");
        try
        {
            using var backend = new PipeWirePulseBackend();
            var problems = new List<string>();
            backend.Problem += problems.Add;
            var source = new ConstantSource(24_000, 0.25f);
            try
            {
                backend.StartPlayback(source);
            }
            catch (InvalidOperationException ex)
            {
                Assert.False(string.IsNullOrWhiteSpace(ex.Message));
            }
            try
            {
                backend.StartCapture((_, _) => { });
            }
            catch (InvalidOperationException ex)
            {
                Assert.False(string.IsNullOrWhiteSpace(ex.Message));
            }
            backend.StopCapture();
            backend.StopPlayback();
            backend.Dispose();
            backend.Dispose();
        }
        finally
        {
            Environment.SetEnvironmentVariable("PULSE_SERVER", previous);
        }
    }

    [Fact]
    public void MicrophoneTapFactoryReturnsLinuxImplementationOnLinux()
    {
        if (!OperatingSystem.IsLinux()) { Assert.Skip("Linux audio backend tests run on Linux only"); return; }
        using var tap = MicrophoneTapFactory.Create();
        Assert.IsType<LinuxMicrophoneTap>(tap);
        tap.Stop();
        tap.Dispose();
    }

    [Fact]
    public void AudioIOTimelineWorksWithPipeWirePulsePlaybackResampling()
    {
        if (!OperatingSystem.IsLinux()) { Assert.Skip("Linux audio backend tests run on Linux only"); return; }
        var source = new ToneSource(24_000, 440, 0.5f);
        var scratch = new float[480]; // 20 ms at 24 kHz
        var outResampler = new StreamingResampler(24_000, 48_000);
        var refResampler = new StreamingResampler(24_000, 16_000);
        var renderedOut = new List<float>();
        var echoRefs = new List<float>();

        for (var i = 0; i < 10; i++)
        {
            var block = PipeWirePulseBackend.PullBlock(source, scratch, outResampler, refResampler, echoRefs.AddRange);
            renderedOut.AddRange(block);
        }

        // 10 * 20 ms = 200 ms: ~9600 samples at 48 kHz output, ~3200 samples at 16 kHz echo reference.
        Assert.InRange(renderedOut.Count, 9500, 9700);
        Assert.InRange(echoRefs.Count, 3150, 3250);
        Assert.Equal(4800, source.SamplesRead);
        var rmsOut = Math.Sqrt(renderedOut.Skip(1000).Take(7000).Sum(v => (double)v * v) / 7000);
        var rmsRef = Math.Sqrt(echoRefs.Skip(400).Take(2400).Sum(v => (double)v * v) / 2400);
        Assert.InRange(rmsOut, 0.30, 0.40);
        Assert.InRange(rmsRef, 0.30, 0.40);
    }

    [Fact]
    public void WindowsSpeechStackSelectsPipeWirePulseBackendOnLinux()
    {
        if (!OperatingSystem.IsLinux()) { Assert.Skip("Linux audio backend tests run on Linux only"); return; }
        var root = Path.Combine(Path.GetTempPath(), $"opengrind-speech-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        try
        {
            using var stack = new WindowsSpeechStack(new AudioPaths(root));
            using var backend = stack.BackendFactory();
            Assert.IsType<PipeWirePulseBackend>(backend);
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch { }
        }
    }

    private sealed class ConstantSource(int rate, float value) : IPlaybackSource
    {
        public int Rate => rate;
        public void Read(Span<float> destination) => destination.Fill(value);
    }

    private sealed class ToneSource(int rate, double frequencyHz, float amplitude) : IPlaybackSource
    {
        private long phase;
        public int Rate => rate;
        public long SamplesRead => phase;
        public void Read(Span<float> destination)
        {
            for (var i = 0; i < destination.Length; i++)
            {
                destination[i] = amplitude * MathF.Sin((float)(2.0 * Math.PI * frequencyHz * phase / rate));
                phase++;
            }
        }
    }
}
