using System.Runtime.Versioning;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using OpenGrind.Core;

namespace OpenGrind.Speech;

/// The real audio devices, through NAudio 3.3's WASAPI builders: event-driven capture and playback in the
/// communications category, so Windows' own voice processing is on offer, with MMCSS priority.
///
/// **Echo.** The microphone is opened in the communications category with the speaker as the echo reference
/// (`WithEchoCancellationReferenceEndpoint`); when the capture endpoint offers an acoustic echo cancellation control, the system
/// cancels. When it doesn't, `SoftwareEchoCanceller` (the Voice Capture DSP) does, with the reference being what this backend itself
/// hands the speaker. `EchoFilter` in the engine is the net under both. An endpoint whose echo effect refuses a reference (Windows before 11
/// 22621, and many drivers after it) has the microphone opened again without one, never left closed.
///
/// **Playback** is a pull: the device asks for frames at its own rate, the source (24 kHz mono) is resampled to the device's mix rate and
/// spread over its channels. The render position the rest of the app sees is the count of source samples handed over.
[SupportedOSPlatform("windows")]
public sealed class WasapiBackend : IAudioBackend
{
    private readonly Lock gate = new();
    private MMDeviceEnumerator? devices;
    private IWavePlayer? player;
    private WasapiRecorder? recorder;
    private SoftwareEchoCanceller? canceller;
    private Action<float[], int>? onBlock;
    private IPlaybackSource? source;
    private PlaybackProvider? provider;
    private double latency;
    private volatile bool systemEchoControl;

    public OutputRoute Route { get; private set; } = OutputRoute.Speakers;
    public double OutputLatencySeconds => latency;
    /// What the capture path found: the system's echo control, the software canceller, or none (a headset needs none, and a canceller that
    /// failed to start says why).
    public string EchoMode { get; private set; } = "none";
    public event Action<OutputRoute>? RouteChanged;
    public event Action<string>? Problem;
    public event Action? Rebuilt;

    /// Playing sound while capturing: which render endpoint, for tests and the VM (the build VM has two "Speakers"; `Speakers (2-` reaches the Mac).
    public static string? RenderNameContains { get; set; } = Environment.GetEnvironmentVariable("OG_RENDER_DEVICE");

    private MMDevice? RenderDevice()
    {
        devices ??= new MMDeviceEnumerator();
        if (RenderNameContains is { Length: > 0 } name)
            return devices.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active).FirstOrDefault(d => d.FriendlyName.Contains(name, StringComparison.OrdinalIgnoreCase));
        return devices.GetDefaultAudioEndpoint(DataFlow.Render, Role.Communications);
    }

    public void StartPlayback(IPlaybackSource source)
    {
        lock (gate)
        {
            this.source = source;
            StartPlaybackLocked();
        }
    }

    private void StartPlaybackLocked()
    {
        StopPlaybackLocked();
        var device = RenderDevice() ?? throw new InvalidOperationException("No speaker is available.");
        var mix = device.AudioClient.MixFormat;
        provider = new PlaybackProvider(source!, mix.SampleRate, mix.Channels, canceller);
        player = new WasapiPlayerBuilder().WithDevice(device).WithCategory(AudioStreamCategory.Communications).WithEventSync().WithLowLatency(false).Build();
        player.Init(provider);
        latency = player is WasapiPlayer wasapi ? wasapi.LatencyMilliseconds / 1000.0 : 0.05;
        player.Play();
        Route = RouteOf(device);
        RouteChanged?.Invoke(Route);
    }

    private static OutputRoute RouteOf(MMDevice device)
    {
        try
        {
            // PKEY_AudioEndpoint_FormFactor: 1 speakers, 3 headphones, 5 headset (and 6 handset).
            var factor = device.Properties[new PropertyKey(new Guid("1da5d803-d492-4edd-8c23-e0c0ffee7f0e"), 0)].Value;
            return factor is uint f ? (f is 3 or 5 or 6 ? OutputRoute.Headphones : f == 1 ? OutputRoute.Speakers : OutputRoute.Unknown) : OutputRoute.Unknown;
        }
        catch { return OutputRoute.Unknown; }
    }

    public void StopPlayback()
    {
        lock (gate)
        {
            source = null;
            StopPlaybackLocked();
        }
    }

    private void StopPlaybackLocked()
    {
        try { player?.Stop(); } catch { }
        player?.Dispose();
        player = null;
    }

    public void StartCapture(Action<float[], int> onBlock)
    {
        lock (gate)
        {
            this.onBlock = onBlock;
            StartCaptureLocked();
        }
    }

    private void StartCaptureLocked(bool withReference = true)
    {
        StopCaptureLocked();
        devices ??= new MMDeviceEnumerator();
        var capture = devices.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
        var render = withReference ? RenderDevice() : null;
        var wasapi = Recorder(capture, render);
        var rate = wasapi.WaveFormat.SampleRate;
        var channels = wasapi.WaveFormat.Channels;
        var isFloat = wasapi.WaveFormat.Encoding == WaveFormatEncoding.IeeeFloat || wasapi.WaveFormat.BitsPerSample == 32;
        wasapi.DataAvailable += (buffer, flags, position, qpc) =>
        {
            var frames = isFloat ? buffer.Length / (4 * channels) : buffer.Length / (2 * channels);
            var mono = new float[frames];
            for (var i = 0; i < frames; i++)
            {
                float sum = 0;
                for (var c = 0; c < channels; c++)
                    sum += isFloat ? BitConverter.ToSingle(buffer.Slice((i * channels + c) * 4, 4)) : BitConverter.ToInt16(buffer.Slice((i * channels + c) * 2, 2)) / 32768f;
                mono[i] = sum / channels;
            }
            // Never `gate`: StopRecording, called with it held, waits for this thread to finish.
            if (Volatile.Read(ref onBlock) is not { } sink) return;
            if (Volatile.Read(ref canceller) is { } software)
            {
                if (software.Process(mono, rate) is { } cleaned) sink(cleaned, 16_000);
            }
            else sink(mono, rate);
        };
        wasapi.RecordingStopped += (_, e) =>
        {
            if (e.Exception is not null) Problem?.Invoke($"The microphone stopped: {e.Exception.Message}");
        };
        recorder = wasapi;
        try
        {
            wasapi.StartRecording();
        }
        catch (NotSupportedException error) when (render is not null)
        {
            // The capture endpoint's echo effect can't take the speaker as its reference: it needs Windows 11 22621 and a driver whose
            // effect allows it, and many don't (seen 10 Dec 2026 on a laptop's own microphone). Open the microphone without the
            // reference rather than not at all; the software canceller covers speakers, as on any endpoint with no system control.
            StopCaptureLocked();
            StartCaptureLocked(withReference: false);
            EchoMode += $" (no system echo reference: {error.Message})";
            return;
        }
        // Which canceller, decided once the stream is up: NAudio offers the endpoint's echo control only after `StartRecording` has initialised
        // the stream, and before that it is always null, which ran the software canceller over the system's. A headset or headphones can't
        // echo into the microphone: nothing to cancel. Speakers on an endpoint with no system control get the software canceller. The few
        // blocks heard before it is in place go through as they are.
        systemEchoControl = wasapi.AcousticEchoCancellationControl is not null;
        var needsSoftware = !systemEchoControl && Route != OutputRoute.Headphones;
        EchoMode = systemEchoControl ? "system" : needsSoftware ? "software" : "none";
        string? why = null;
        var made = needsSoftware ? SoftwareEchoCanceller.TryCreate(out why) : null;
        if (needsSoftware && made is null) EchoMode = $"none (the software canceller failed: {why})";
        Volatile.Write(ref canceller, made);
        provider?.SetCanceller(made);
    }

    private static WasapiRecorder Recorder(MMDevice capture, MMDevice? reference)
    {
        var builder = new WasapiRecorderBuilder().WithDevice(capture).WithCommunicationsMode().WithEventSync().WithLowLatency(false);
        if (reference is not null) builder = builder.WithEchoCancellationReferenceEndpoint(reference);
        return builder.Build();
    }

    public void StopCapture()
    {
        lock (gate)
        {
            onBlock = null;
            StopCaptureLocked();
        }
    }

    private void StopCaptureLocked()
    {
        try { recorder?.StopRecording(); } catch { }
        recorder?.Dispose();
        recorder = null;
        canceller?.Dispose();
        canceller = null;
        provider?.SetCanceller(null);
    }

    public void Dispose()
    {
        StopCapture();
        StopPlayback();
        devices?.Dispose();
        _ = Rebuilt;
    }

    /// The device pulls: 24 kHz mono from the source, at the mix rate over every channel. What it takes is also the software canceller's reference.
    private sealed class PlaybackProvider : IWaveProvider
    {
        private readonly IPlaybackSource source;
        private readonly StreamingResampler resampler;
        private readonly int channels;
        private readonly Queue<float> queued = new();
        private readonly StreamingResampler referenceResampler = new(24_000, 16_000);
        private SoftwareEchoCanceller? canceller;
        /// 20 ms of the source, read into the same array every time: the speaker's thread allocates as little as it can.
        private readonly float[] block = new float[480];
        public WaveFormat WaveFormat { get; }

        public PlaybackProvider(IPlaybackSource source, int rate, int channels, SoftwareEchoCanceller? canceller)
        {
            this.source = source;
            this.channels = channels;
            this.canceller = canceller;
            resampler = new StreamingResampler(source.Rate, rate);
            WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(rate, channels);
        }

        public void SetCanceller(SoftwareEchoCanceller? value) => Volatile.Write(ref canceller, value);

        public int Read(Span<byte> buffer)
        {
            var frames = buffer.Length / (4 * channels);
            while (queued.Count < frames)
            {
                source.Read(block);
                Volatile.Read(ref canceller)?.AddReference(referenceResampler.Process(block));
                foreach (var s in resampler.Process(block)) queued.Enqueue(s);
            }
            for (var i = 0; i < frames; i++)
            {
                var s = queued.Dequeue();
                for (var c = 0; c < channels; c++) BitConverter.TryWriteBytes(buffer.Slice((i * channels + c) * 4, 4), s);
            }
            return frames * channels * 4;
        }
    }
}
