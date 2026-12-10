using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace OpenGrind.Speech;

/// Plain raw Linux microphone input (no `media.role=phone`, no `filter.want=echo-cancel`) for level meters and voice cloning.
[SupportedOSPlatform("linux")]
public sealed unsafe class LinuxMicrophoneTap : IMicrophoneTap
{
    private const int SampleRate = 48_000;
    private readonly Lock gate = new();
    private nint mainloop, context, stream;
    private GCHandle selfHandle;
    private Action<float[], int>? onBlock;
    private Action<string>? onProblem;
    private volatile bool disposed;

    public void Start(Action<float[], int> onBlock, Action<string> onProblem)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            StopLocked();
            this.onBlock = onBlock;
            this.onProblem = onProblem;
            OpenLocked();
        }
    }

    private void OpenLocked()
    {
        if (!PulseAudioNative.IsAvailable)
            throw new InvalidOperationException("Linux audio library libpulse.so.0 is not installed.");

        mainloop = PulseAudioNative.ThreadedMainloopNew();
        if (mainloop == 0) throw new InvalidOperationException("Could not create PulseAudio mainloop.");
        context = PulseAudioNative.ContextNew(PulseAudioNative.ThreadedMainloopGetApi(mainloop), "OpenGrind-MicTap");
        if (context == 0)
        {
            StopLocked();
            throw new InvalidOperationException("Could not create PulseAudio context.");
        }

        selfHandle = GCHandle.Alloc(this);
        var locked = false;
        try
        {
            PulseAudioNative.ThreadedMainloopLock(mainloop);
            locked = true;
            PulseAudioNative.ContextSetStateCallback(context, &PulseAudioNative.SignalMainloopOnContext, mainloop);

            if (PulseAudioNative.ContextConnect(context, null, PulseAudioNative.PA_CONTEXT_NOAUTOSPAWN, 0) < 0
                || PulseAudioNative.ThreadedMainloopStart(mainloop) < 0
                || !PulseAudioNative.WaitContextReady(mainloop, context, TimeSpan.FromSeconds(3)))
            {
                var err = PulseAudioNative.ErrorText(PulseAudioNative.ContextErrno(context));
                throw new InvalidOperationException($"Linux microphone unavailable: {err}");
            }

            var spec = new PulseAudioNative.PaSampleSpec
            {
                Format = PulseAudioNative.PA_SAMPLE_FLOAT32LE,
                Rate = SampleRate,
                Channels = 1,
            };
            var proplist = PulseAudioNative.ProplistNew();
            if (proplist != 0) PulseAudioNative.ProplistSets(proplist, "application.name", "OpenGrind");
            try
            {
                stream = PulseAudioNative.StreamNewWithProplist(context, "OpenGrind Raw Mic", &spec, 0, proplist);
            }
            finally
            {
                if (proplist != 0) PulseAudioNative.ProplistFree(proplist);
            }
            if (stream == 0)
                throw new InvalidOperationException("Could not create raw Linux microphone stream.");

            PulseAudioNative.StreamSetStateCallback(stream, &OnStreamState, GCHandle.ToIntPtr(selfHandle));
            PulseAudioNative.StreamSetReadCallback(stream, &OnRead, GCHandle.ToIntPtr(selfHandle));

            var attr = new PulseAudioNative.PaBufferAttr
            {
                MaxLength = uint.MaxValue,
                TargetLength = uint.MaxValue,
                Prebuf = uint.MaxValue,
                MinReq = uint.MaxValue,
                FragSize = (uint)(SampleRate / 50 * sizeof(float)), // 20 ms
            };
            if (PulseAudioNative.StreamConnectRecord(stream, null, &attr, PulseAudioNative.PA_STREAM_ADJUST_LATENCY) < 0
                || !PulseAudioNative.WaitStreamReady(mainloop, stream, TimeSpan.FromSeconds(3)))
            {
                var err = PulseAudioNative.ErrorText(PulseAudioNative.ContextErrno(context));
                throw new InvalidOperationException($"Linux microphone failed to start: {err}");
            }
        }
        catch
        {
            if (locked && mainloop != 0)
            {
                PulseAudioNative.ThreadedMainloopUnlock(mainloop);
                locked = false;
            }
            StopLocked();
            throw;
        }
        finally
        {
            if (locked && mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnStreamState(nint stream, nint userdata)
    {
        try
        {
            if (userdata == 0) return;
            var tap = (LinuxMicrophoneTap?)GCHandle.FromIntPtr(userdata).Target;
            if (tap is null) return;
            if (tap.mainloop != 0) PulseAudioNative.ThreadedMainloopSignal(tap.mainloop, 0);
            var state = PulseAudioNative.StreamGetState(stream);
            if (state == PulseAudioNative.PA_STREAM_FAILED && !tap.disposed && Volatile.Read(ref tap.onProblem) is { } handler)
            {
                // Dispatch off the PulseAudio mainloop thread so the handler can safely call Stop() or Dispose().
                ThreadPool.QueueUserWorkItem(_ => handler("The microphone stream failed."));
            }
        }
        catch { }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnRead(nint stream, nuint nbytes, nint userdata)
    {
        try
        {
            if (userdata == 0) return;
            var tap = (LinuxMicrophoneTap?)GCHandle.FromIntPtr(userdata).Target;
            if (tap is null || tap.disposed) return;
            while (PulseAudioNative.StreamPeek(stream, out var data, out var length) == 0 && length > 0)
            {
                try
                {
                    if (data != 0 && length >= sizeof(float))
                    {
                        var samples = (int)(length / sizeof(float));
                        var block = new float[samples];
                        new ReadOnlySpan<float>((void*)data, samples).CopyTo(block);
                        if (Volatile.Read(ref tap.onBlock) is { } sink)
                            ThreadPool.QueueUserWorkItem(_ => sink(block, SampleRate));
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

    public void Stop()
    {
        lock (gate) StopLocked();
    }

    private void StopLocked()
    {
        onBlock = null;
        onProblem = null;
        if (stream != 0)
        {
            if (mainloop != 0) PulseAudioNative.ThreadedMainloopLock(mainloop);
            try
            {
                PulseAudioNative.StreamSetStateCallback(stream, null, 0);
                PulseAudioNative.StreamSetReadCallback(stream, null, 0);
                PulseAudioNative.StreamDisconnect(stream);
                PulseAudioNative.StreamUnref(stream);
                stream = 0;
            }
            finally
            {
                if (mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
            }
        }
        LinuxOutputRoutes.CleanupContext(mainloop, context);
        mainloop = 0;
        context = 0;
        if (selfHandle.IsAllocated) selfHandle.Free();
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            StopLocked();
        }
    }
}
