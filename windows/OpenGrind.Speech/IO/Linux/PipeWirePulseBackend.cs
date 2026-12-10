using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using OpenGrind.Core;

namespace OpenGrind.Speech;

/// Internal contract shared between `PipeWirePulseBackend` and `WebRtcEchoCanceller`.
internal interface ILinuxEchoCanceller : IDisposable
{
    void AddReference(float[] samples16k);
    float[]? Process(float[] block, int rate);
}

/// PipeWire (`pipewire-pulse`) and PulseAudio audio backend on Linux through `libpulse.so.0`.
///
/// Mirrors `WasapiBackend`: 24 kHz mono pull playback, mono capture with `media.role=phone` + `filter.want=echo-cancel` (falling back
/// to in-process `WebRtcEchoCanceller` when server-side AEC is inactive and the output is not headphones), stream latency reporting,
/// active sink port `Route`/`RouteChanged`, and default-sink hotplug `Rebuilt`.
[SupportedOSPlatform("linux")]
public sealed unsafe class PipeWirePulseBackend : IAudioBackend
{
    private const int PlaybackRate = 24_000;
    private const int CaptureRate = 16_000;
    private const int PullFrames = 480; // 20 ms at 24 kHz

    /// Hook used to construct the software AEC when PulseAudio/PipeWire lacks server-side AEC; defaults to `WebRtcEchoCanceller`.
    internal static Func<(ILinuxEchoCanceller? Canceller, string? Why)>? SoftwareCancellerFactory { get; set; } = () =>
    {
        var made = WebRtcEchoCanceller.TryCreate(out var why);
        return (made, why);
    };

    private readonly string? serverOverride;
    private readonly Lock gate = new();
    private nint mainloop, context;
    private nint playbackStream, captureStream;
    private GCHandle selfHandle;
    private IPlaybackSource? source;
    private Action<float[], int>? onBlock;
    private ILinuxEchoCanceller? canceller;
    private readonly float[] pullScratch = new float[PullFrames];
    private float[] playbackBuffer = new float[PullFrames * 2];
    private StreamingResampler referenceResampler = new(PlaybackRate, CaptureRate);
    private readonly Queue<float> queuedOutput = new();
    private string? activeSinkName;
    private bool systemEchoControl;
    private double latencySeconds = 0.04;
    private volatile bool disposed;

    public PipeWirePulseBackend() : this(null) { }

    internal PipeWirePulseBackend(string? server) => serverOverride = server;

    public OutputRoute Route { get; private set; } = OutputRoute.Speakers;
    public double OutputLatencySeconds => Volatile.Read(ref latencySeconds);
    /// What echo cancellation mode is active: `system`, `software`, or `none (...)`.
    public string EchoMode { get; private set; } = "none";

    public event Action<OutputRoute>? RouteChanged;
    public event Action<string>? Problem;
    public event Action? Rebuilt;

    /// Pulls one mono block from `source`, optionally feeds its 16 kHz resampled reference to `onEchoReference` right at render
    /// time (never early at schedule time), and optionally resamples to the output stream's rate.
    internal static float[] PullBlock(
        IPlaybackSource source,
        float[] scratch,
        StreamingResampler? outputResampler,
        StreamingResampler? referenceResampler,
        Action<float[]>? onEchoReference)
    {
        source.Read(scratch);
        if (onEchoReference is not null)
        {
            var reference = referenceResampler is not null ? referenceResampler.Process(scratch) : scratch;
            if (reference.Length > 0) onEchoReference(reference);
        }
        return outputResampler is not null ? outputResampler.Process(scratch) : [.. scratch];
    }

    public void StartPlayback(IPlaybackSource source)
    {
        OutputRoute route;
        string? problem = null;
        try
        {
            lock (gate)
            {
                ObjectDisposedException.ThrowIf(disposed, this);
                this.source = source;
                StartPlaybackLocked();
                route = Route;
            }
        }
        catch (InvalidOperationException ex)
        {
            problem = ex.Message;
            Problem?.Invoke(problem);
            throw;
        }
        RouteChanged?.Invoke(route);
    }

    private void StartPlaybackLocked()
    {
        StopPlaybackLocked();
        EnsureContextLocked();
        PulseAudioNative.ThreadedMainloopLock(mainloop);
        try
        {
            var (sinkName, route) = LinuxOutputRoutes.QueryDefaultSinkLocked(mainloop, context, TimeSpan.FromSeconds(2));
            activeSinkName = sinkName;
            Route = route;
            referenceResampler = new StreamingResampler(source!.Rate, CaptureRate);

            var spec = new PulseAudioNative.PaSampleSpec
            {
                Format = PulseAudioNative.PA_SAMPLE_FLOAT32LE,
                Rate = (uint)source.Rate,
                Channels = 1,
            };
            var proplist = PulseAudioNative.ProplistNew();
            if (proplist != 0)
            {
                PulseAudioNative.ProplistSets(proplist, "media.role", "phone");
                PulseAudioNative.ProplistSets(proplist, "application.name", "OpenGrind");
            }
            nint stream;
            try
            {
                stream = PulseAudioNative.StreamNewWithProplist(context, "OpenGrind Playback", &spec, 0, proplist);
            }
            finally
            {
                if (proplist != 0) PulseAudioNative.ProplistFree(proplist);
            }
            if (stream == 0) throw new InvalidOperationException("Could not create Linux audio playback stream.");

            PulseAudioNative.StreamSetStateCallback(stream, &PulseAudioNative.SignalMainloopOnStream, mainloop);
            PulseAudioNative.StreamSetWriteCallback(stream, &OnPlaybackWrite, GCHandle.ToIntPtr(selfHandle));

            var targetBytes = (uint)(PullFrames * sizeof(float) * 2); // 40 ms target buffer
            var attr = new PulseAudioNative.PaBufferAttr
            {
                MaxLength = uint.MaxValue,
                TargetLength = targetBytes,
                Prebuf = uint.MaxValue,
                MinReq = (uint)(PullFrames * sizeof(float)),
                FragSize = uint.MaxValue,
            };
            var flags = PulseAudioNative.PA_STREAM_INTERPOLATE_TIMING
                | PulseAudioNative.PA_STREAM_AUTO_TIMING_UPDATE
                | PulseAudioNative.PA_STREAM_ADJUST_LATENCY;

            if (PulseAudioNative.StreamConnectPlayback(stream, null, &attr, flags, 0, 0) < 0
                || !PulseAudioNative.WaitStreamReady(mainloop, stream, TimeSpan.FromSeconds(3)))
            {
                var err = PulseAudioNative.ErrorText(PulseAudioNative.ContextErrno(context));
                PulseAudioNative.StreamSetStateCallback(stream, null, 0);
                PulseAudioNative.StreamSetWriteCallback(stream, null, 0);
                PulseAudioNative.StreamDisconnect(stream);
                PulseAudioNative.StreamUnref(stream);
                throw new InvalidOperationException($"Linux audio playback failed to connect: {err}");
            }

            queuedOutput.Clear();
            playbackStream = stream;
            if (PulseAudioNative.StreamGetLatency(stream, out var usec, out var negative) == 0)
                Volatile.Write(ref latencySeconds, negative != 0 ? 0.0 : usec / 1_000_000.0);
        }
        finally
        {
            PulseAudioNative.ThreadedMainloopUnlock(mainloop);
        }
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
        if (playbackStream == 0) return;
        if (mainloop != 0) PulseAudioNative.ThreadedMainloopLock(mainloop);
        try
        {
            PulseAudioNative.StreamSetStateCallback(playbackStream, null, 0);
            PulseAudioNative.StreamSetWriteCallback(playbackStream, null, 0);
            PulseAudioNative.StreamDisconnect(playbackStream);
            PulseAudioNative.StreamUnref(playbackStream);
            playbackStream = 0;
        }
        finally
        {
            if (mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
        }
    }

    public void StartCapture(Action<float[], int> onBlock)
    {
        try
        {
            lock (gate)
            {
                ObjectDisposedException.ThrowIf(disposed, this);
                this.onBlock = onBlock;
                StartCaptureLocked();
            }
        }
        catch (InvalidOperationException ex)
        {
            Problem?.Invoke(ex.Message);
            throw;
        }
    }

    private void StartCaptureLocked()
    {
        StopCaptureLocked();
        EnsureContextLocked();
        PulseAudioNative.ThreadedMainloopLock(mainloop);
        try
        {
            if (activeSinkName is null)
            {
                var (sinkName, route) = LinuxOutputRoutes.QueryDefaultSinkLocked(mainloop, context, TimeSpan.FromSeconds(2));
                activeSinkName = sinkName;
                Route = route;
            }

            var spec = new PulseAudioNative.PaSampleSpec
            {
                Format = PulseAudioNative.PA_SAMPLE_FLOAT32LE,
                Rate = CaptureRate,
                Channels = 1,
            };
            var proplist = PulseAudioNative.ProplistNew();
            if (proplist != 0)
            {
                PulseAudioNative.ProplistSets(proplist, "media.role", "phone");
                PulseAudioNative.ProplistSets(proplist, "application.name", "OpenGrind");
                if (Route != OutputRoute.Headphones)
                    PulseAudioNative.ProplistSets(proplist, "filter.want", "echo-cancel");
            }
            nint stream;
            try
            {
                stream = PulseAudioNative.StreamNewWithProplist(context, "OpenGrind Capture", &spec, 0, proplist);
            }
            finally
            {
                if (proplist != 0) PulseAudioNative.ProplistFree(proplist);
            }
            if (stream == 0) throw new InvalidOperationException("Could not create Linux audio capture stream.");

            PulseAudioNative.StreamSetStateCallback(stream, &PulseAudioNative.SignalMainloopOnStream, mainloop);
            PulseAudioNative.StreamSetReadCallback(stream, &OnCaptureRead, GCHandle.ToIntPtr(selfHandle));

            var fragBytes = (uint)(CaptureRate / 50 * sizeof(float)); // 20 ms = 320 samples
            var attr = new PulseAudioNative.PaBufferAttr
            {
                MaxLength = uint.MaxValue,
                TargetLength = uint.MaxValue,
                Prebuf = uint.MaxValue,
                MinReq = uint.MaxValue,
                FragSize = fragBytes,
            };

            if (PulseAudioNative.StreamConnectRecord(stream, null, &attr, PulseAudioNative.PA_STREAM_ADJUST_LATENCY) < 0
                || !PulseAudioNative.WaitStreamReady(mainloop, stream, TimeSpan.FromSeconds(3)))
            {
                var err = PulseAudioNative.ErrorText(PulseAudioNative.ContextErrno(context));
                PulseAudioNative.StreamSetStateCallback(stream, null, 0);
                PulseAudioNative.StreamSetReadCallback(stream, null, 0);
                PulseAudioNative.StreamDisconnect(stream);
                PulseAudioNative.StreamUnref(stream);
                throw new InvalidOperationException($"Linux microphone capture failed to connect: {err}");
            }

            var devPtr = PulseAudioNative.StreamGetDeviceName(stream);
            var deviceName = devPtr != 0 ? Marshal.PtrToStringUTF8(devPtr) : null;
            systemEchoControl = deviceName is not null
                && (deviceName.Contains("echo-cancel", StringComparison.OrdinalIgnoreCase)
                    || deviceName.Contains("aec", StringComparison.OrdinalIgnoreCase));
            captureStream = stream;
        }
        finally
        {
            PulseAudioNative.ThreadedMainloopUnlock(mainloop);
        }

        UpdateSoftwareCancellerLocked();
    }

    /// Evaluates whether software AEC is needed for the current `(systemEchoControl, Route)` and swaps `canceller` while holding
    /// the PulseAudio mainloop lock so `OnPlaybackWrite` / `OnCaptureRead` never touch a disposed instance.
    private void UpdateSoftwareCancellerLocked()
    {
        var needsSoftware = captureStream != 0 && !systemEchoControl && Route != OutputRoute.Headphones;
        ILinuxEchoCanceller? desired = null;
        if (systemEchoControl)
        {
            EchoMode = "system";
        }
        else if (needsSoftware)
        {
            if (Volatile.Read(ref canceller) is not null)
            {
                EchoMode = "software";
                return;
            }
            if (SoftwareCancellerFactory is { } factory)
            {
                var (made, why) = factory();
                desired = made;
                EchoMode = made is not null ? "software" : $"none (the software canceller failed: {why})";
            }
            else
            {
                EchoMode = "none (no software canceller registered)";
            }
        }
        else
        {
            EchoMode = "none";
        }

        ILinuxEchoCanceller? old = null;
        if (mainloop != 0) PulseAudioNative.ThreadedMainloopLock(mainloop);
        try
        {
            old = Interlocked.Exchange(ref canceller, desired);
        }
        finally
        {
            if (mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
        }
        old?.Dispose();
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
        ILinuxEchoCanceller? old = null;
        if (mainloop != 0) PulseAudioNative.ThreadedMainloopLock(mainloop);
        try
        {
            if (captureStream != 0)
            {
                PulseAudioNative.StreamSetStateCallback(captureStream, null, 0);
                PulseAudioNative.StreamSetReadCallback(captureStream, null, 0);
                PulseAudioNative.StreamDisconnect(captureStream);
                PulseAudioNative.StreamUnref(captureStream);
                captureStream = 0;
            }
            old = Interlocked.Exchange(ref canceller, null);
        }
        finally
        {
            if (mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
        }
        old?.Dispose();
    }

    private void EnsureContextLocked()
    {
        if (context != 0 && PulseAudioNative.ContextGetState(context) == PulseAudioNative.PA_CONTEXT_READY) return;
        TeardownContextLocked();
        if (!PulseAudioNative.IsAvailable)
            throw new InvalidOperationException("Linux audio library libpulse.so.0 is not installed.");

        mainloop = PulseAudioNative.ThreadedMainloopNew();
        if (mainloop == 0) throw new InvalidOperationException("Could not create PulseAudio mainloop.");
        context = PulseAudioNative.ContextNew(PulseAudioNative.ThreadedMainloopGetApi(mainloop), "OpenGrind");
        if (context == 0)
        {
            TeardownContextLocked();
            throw new InvalidOperationException("Could not create PulseAudio context.");
        }

        if (!selfHandle.IsAllocated) selfHandle = GCHandle.Alloc(this);
        var locked = false;
        try
        {
            PulseAudioNative.ThreadedMainloopLock(mainloop);
            locked = true;
            PulseAudioNative.ContextSetStateCallback(context, &PulseAudioNative.SignalMainloopOnContext, mainloop);
            PulseAudioNative.ContextSetSubscribeCallback(context, &OnSubscriptionEvent, GCHandle.ToIntPtr(selfHandle));

            if (PulseAudioNative.ContextConnect(context, serverOverride, PulseAudioNative.PA_CONTEXT_NOAUTOSPAWN, 0) < 0
                || PulseAudioNative.ThreadedMainloopStart(mainloop) < 0
                || !PulseAudioNative.WaitContextReady(mainloop, context, TimeSpan.FromSeconds(3)))
            {
                var err = PulseAudioNative.ErrorText(PulseAudioNative.ContextErrno(context));
                PulseAudioNative.ThreadedMainloopUnlock(mainloop);
                locked = false;
                TeardownContextLocked();
                throw new InvalidOperationException($"No Linux audio server is available: {err}");
            }

            var subOp = PulseAudioNative.ContextSubscribe(context,
                PulseAudioNative.PA_SUBSCRIPTION_MASK_SINK | PulseAudioNative.PA_SUBSCRIPTION_MASK_SERVER, null, 0);
            if (subOp != 0) PulseAudioNative.OperationUnref(subOp);
        }
        finally
        {
            if (locked && mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
        }
    }

    private void TeardownContextLocked()
    {
        LinuxOutputRoutes.CleanupContext(mainloop, context);
        mainloop = 0;
        context = 0;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnPlaybackWrite(nint stream, nuint nbytes, nint userdata)
    {
        try
        {
            if (userdata == 0 || nbytes == 0) return;
            var backend = (PipeWirePulseBackend?)GCHandle.FromIntPtr(userdata).Target;
            if (backend is null || backend.disposed) return;
            var src = Volatile.Read(ref backend.source);
            if (src is null) return;

            var framesNeeded = (int)(nbytes / sizeof(float));
            if (framesNeeded <= 0) return;
            var activeCanceller = Volatile.Read(ref backend.canceller);
            while (backend.queuedOutput.Count < framesNeeded)
            {
                var block = PullBlock(src, backend.pullScratch, outputResampler: null, backend.referenceResampler,
                    activeCanceller is not null ? activeCanceller.AddReference : null);
                foreach (var sample in block) backend.queuedOutput.Enqueue(sample);
            }
            if (backend.playbackBuffer.Length < framesNeeded)
                backend.playbackBuffer = new float[framesNeeded];
            for (var i = 0; i < framesNeeded; i++) backend.playbackBuffer[i] = backend.queuedOutput.Dequeue();
            fixed (float* ptr = backend.playbackBuffer)
            {
                PulseAudioNative.StreamWrite(stream, ptr, (nuint)(framesNeeded * sizeof(float)), 0, 0, PulseAudioNative.PA_SEEK_RELATIVE);
            }
            if (PulseAudioNative.StreamGetLatency(stream, out var usec, out var negative) == 0)
                Volatile.Write(ref backend.latencySeconds, negative != 0 ? 0.0 : usec / 1_000_000.0);
        }
        catch { }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnCaptureRead(nint stream, nuint nbytes, nint userdata)
    {
        try
        {
            if (userdata == 0) return;
            var backend = (PipeWirePulseBackend?)GCHandle.FromIntPtr(userdata).Target;
            if (backend is null || backend.disposed) return;

            while (PulseAudioNative.StreamPeek(stream, out var data, out var length) == 0 && length > 0)
            {
                try
                {
                    if (data != 0 && length >= sizeof(float))
                    {
                        var samples = (int)(length / sizeof(float));
                        var block = new float[samples];
                        new ReadOnlySpan<float>((void*)data, samples).CopyTo(block);
                        if (Volatile.Read(ref backend.onBlock) is { } sink)
                        {
                            if (Volatile.Read(ref backend.canceller) is { } software)
                            {
                                if (software.Process(block, CaptureRate) is { } cleaned) sink(cleaned, CaptureRate);
                            }
                            else
                            {
                                sink(block, CaptureRate);
                            }
                        }
                    }
                }
                finally
                {
                    PulseAudioNative.StreamDrop(stream);
                }
            }
        }
        catch { }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnSubscriptionEvent(nint context, int type, uint idx, nint userdata)
    {
        try
        {
            if (userdata == 0) return;
            var facility = type & PulseAudioNative.PA_SUBSCRIPTION_EVENT_FACILITY_MASK;
            if (facility is not (PulseAudioNative.PA_SUBSCRIPTION_EVENT_SINK or PulseAudioNative.PA_SUBSCRIPTION_EVENT_SERVER)) return;
            var backend = (PipeWirePulseBackend?)GCHandle.FromIntPtr(userdata).Target;
            if (backend is null || backend.disposed) return;
            ThreadPool.QueueUserWorkItem(_ => backend.HandleTopologyChange());
        }
        catch { }
    }

    private void HandleTopologyChange()
    {
        OutputRoute? newRoute = null;
        var rebuilt = false;
        lock (gate)
        {
            if (disposed || mainloop == 0 || context == 0) return;
            string? sinkName;
            OutputRoute route;
            PulseAudioNative.ThreadedMainloopLock(mainloop);
            try
            {
                (sinkName, route) = LinuxOutputRoutes.QueryDefaultSinkLocked(mainloop, context, TimeSpan.FromSeconds(2));
            }
            finally
            {
                PulseAudioNative.ThreadedMainloopUnlock(mainloop);
            }

            if (route != Route)
            {
                Route = route;
                newRoute = route;
            }
            var sinkChanged = sinkName is not null && activeSinkName is not null
                && !string.Equals(sinkName, activeSinkName, StringComparison.Ordinal);
            if (sinkChanged)
            {
                activeSinkName = sinkName;
                try
                {
                    if (source is not null) StartPlaybackLocked();
                    if (onBlock is not null) StartCaptureLocked();
                    rebuilt = true;
                }
                catch { }
            }
            else if (newRoute is not null && captureStream != 0)
            {
                UpdateSoftwareCancellerLocked();
            }
        }
        if (newRoute is { } r) RouteChanged?.Invoke(r);
        if (rebuilt) Rebuilt?.Invoke();
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            source = null;
            onBlock = null;
            StopCaptureLocked();
            StopPlaybackLocked();
            TeardownContextLocked();
            if (selfHandle.IsAllocated) selfHandle.Free();
        }
    }
}
