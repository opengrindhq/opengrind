using System.Diagnostics;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace VoiceBench;

public static partial class Commands
{
    /// What Windows gives an app that talks and listens: the endpoints, the formats and periods of a shared-mode stream,
    /// whether a capture stream can be opened in the communications category, whether the system offers echo
    /// cancellation for it, whether a loopback copy of what is played is available (the reference a software canceller
    /// needs), and what the Voice Capture DSP, Windows' own software canceller, does to a synthetic echo.
    public static void Audio(Options o, double baseline)
    {
        if (!OperatingSystem.IsWindows()) { Console.WriteLine("the audio probe runs on Windows only"); return; }
        Out.Head("Windows audio: WASAPI through NAudio 3.3.0");
        using var devices = new MMDeviceEnumerator();
        foreach (var flow in new[] { DataFlow.Render, DataFlow.Capture })
            foreach (var d in devices.EnumerateAudioEndPoints(flow, DeviceState.All))
                Out.Row($"{flow} endpoint", $"{d.FriendlyName} [{d.State}]");
        var capture = devices.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
        var render = devices.GetDefaultAudioEndpoint(DataFlow.Render, Role.Communications);
        // `--render <part of a name>` picks another speaker endpoint. The build VM has two; only the one named "Speakers (2-" reaches the Mac.
        if (o.Has("render"))
            render = devices.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active).First(d => d.FriendlyName.Contains(o.Get("render", ""), StringComparison.OrdinalIgnoreCase));
        Out.Row("default communications capture", capture.FriendlyName);
        Out.Row("default communications render", render.FriendlyName);

        foreach (var (name, device) in new[] { ("capture", capture), ("render", render) })
        {
            using var client = device.CreateAudioClient();
            var mix = client.MixFormat;
            Out.Row($"{name} mix format", $"{mix.SampleRate} Hz, {mix.Channels} ch, {mix.BitsPerSample}-bit {mix.Encoding}");
            Out.Row($"{name} periods", $"default {client.DefaultDevicePeriod / 10000.0:F1} ms, minimum {client.MinimumDevicePeriod / 10000.0:F1} ms");
            Out.Row($"{name} IAudioClient2 / 3", $"{client.SupportsAudioClient2} / {client.SupportsAudioClient3}");
            Out.Row($"{name} 16 kHz mono 16-bit, shared", client.IsFormatSupported(AudioClientShareMode.Shared, new WaveFormat(16000, 16, 1)) ? "accepted as is" : "not as is (the app uses the mix format and resamples)");
            try
            {
                client.SetClientProperties(AudioStreamCategory.Communications);
                Out.Row($"{name} category Communications", "accepted");
            }
            catch (Exception e) { Out.Row($"{name} category Communications", "refused: " + e.Message); }
        }

        // A capture stream in the communications category, as the app would open it: does it deliver, how often, and does the
        // system offer echo cancellation for it?
        var heard = new List<float>();
        var gaps = new List<double>();
        var last = Stopwatch.GetTimestamp();
        using (var mic = new WasapiRecorderBuilder().WithDevice(capture).WithCommunicationsMode().WithEventSync().WithLowLatency(false).WithEchoCancellationReferenceEndpoint(render).Build())
        {
            mic.DataAvailable += (buffer, flags, devicePosition, qpcPosition) =>
            {
                var now = Stopwatch.GetTimestamp();
                gaps.Add(Stopwatch.GetElapsedTime(last, now).TotalMilliseconds);
                last = now;
                var f = mic.WaveFormat;
                if (f.Encoding == WaveFormatEncoding.IeeeFloat || f.BitsPerSample == 32)
                    for (var i = 0; i + 3 < buffer.Length; i += 4 * f.Channels) heard.Add(BitConverter.ToSingle(buffer.Slice(i, 4)));
                else
                    for (var i = 0; i + 1 < buffer.Length; i += 2 * f.Channels) heard.Add(BitConverter.ToInt16(buffer.Slice(i, 2)) / 32768f);
            };
            mic.StartRecording();
            Thread.Sleep(1500);
            Out.Row("system echo cancellation control", mic.AcousticEchoCancellationControl == null
                ? "not offered by this capture endpoint (it needs a driver with an AEC effect)"
                : "offered: the render reference can be chosen");
            Out.Row("low latency capture", mic.LowLatencyActive ? "active" : "not active: " + mic.LowLatencyUnavailableReason);
            mic.StopRecording();
            Out.Row("capture, 1.5 s", $"{heard.Count} samples at {mic.WaveFormat.SampleRate} Hz, {gaps.Count} callbacks, every {Out.F(Stats.Percentile(gaps.Skip(1).ToList(), 50), 1)} ms (median), peak {Out.F(heard.Count == 0 ? 0 : heard.Max(Math.Abs), 4)}");
        }

        // Play a clip with a loopback capture of the same endpoint running: the render path, its latency, and the reference signal.
        var clip = Path.Combine(o.Clips, "reference.wav");
        if (!File.Exists(clip)) { Out.Row("render", "no reference.wav in --clips; skipped"); return; }
        var mixFormat = render.CreateAudioClient().MixFormat;
        var mono = Wav.Read(clip, mixFormat.SampleRate);
        var bytes = new byte[mono.Length * mixFormat.Channels * 4];
        for (var i = 0; i < mono.Length; i++)
            for (var c = 0; c < mixFormat.Channels; c++) BitConverter.TryWriteBytes(bytes.AsSpan((i * mixFormat.Channels + c) * 4), mono[i] * 0.5f);
        var looped = new List<float>();
        using var loopback = new WasapiRecorderBuilder().WithDevice(render).WithLoopbackCapture().Build();
        loopback.DataAvailable += (buffer, flags, devicePosition, qpcPosition) =>
        {
            for (var i = 0; i + 3 < buffer.Length; i += 4 * loopback.WaveFormat.Channels) looped.Add(BitConverter.ToSingle(buffer.Slice(i, 4)));
        };
        using var player = new WasapiPlayerBuilder().WithDevice(render).WithCategory(AudioStreamCategory.Communications).WithEventSync().WithLowLatency(false).Build();
        player.Init(new RawSourceWaveStream(bytes, 0, bytes.Length, WaveFormat.CreateIeeeFloatWaveFormat(mixFormat.SampleRate, mixFormat.Channels)));
        loopback.StartRecording();
        var play = Stopwatch.StartNew();
        player.Play();
        var seconds = mono.Length / (double)mixFormat.SampleRate;
        Thread.Sleep((int)(seconds * 1000) + 400);
        player.Stop();
        loopback.StopRecording();
        Out.Row("render", $"played {Out.F(seconds, 1)} s in {Out.F(play.Elapsed.TotalSeconds, 1)} s through {render.FriendlyName}");
        Out.Row("render latency", $"{player.OutputWaveFormat.SampleRate} Hz, {player.OutputWaveFormat.Channels} ch; buffer {player.LatencyMilliseconds} ms; low latency {(player.LowLatencyActive ? "active" : "not active: " + player.LowLatencyUnavailableReason)}");
        var rms = looped.Count == 0 ? 0 : Math.Sqrt(looped.Sum(x => (double)x * x) / looped.Count);
        Out.Row("loopback of what was played", $"{looped.Count} samples, RMS {Out.F(rms, 4)}, peak {Out.F(looped.Count == 0 ? 0 : looped.Max(Math.Abs), 3)}");
    }
}
