using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using OpenGrind.Core;

namespace OpenGrind.Speech;

/// Linux default audio output route classification and PipeWire/PulseAudio sink-port watcher.
public static unsafe class LinuxOutputRoutes
{
    private static readonly string[] HeadphoneTokens =
    [
        "headphone", "headset", "handset", "earpiece", "earphone", "earbud",
        "a2dp", "hfp", "hsp", "handsfree", "airpods", "buds",
    ];

    private static readonly string[] SpeakerTokens =
    [
        "speaker", "hdmi", "displayport", "spdif", "iec958",
    ];

    /// Classifies PulseAudio/PipeWire sink metadata (`portName`, `iconName`, `description`, optional `sinkName`/`sinkDescription`) into `OutputRoute`.
    public static OutputRoute ClassifyPort(
        string? portName,
        string? iconName,
        string? description,
        string? sinkName = null,
        string? sinkDescription = null)
    {
        if (MatchesAny(portName, HeadphoneTokens)
            || MatchesAny(iconName, HeadphoneTokens)
            || MatchesAny(description, HeadphoneTokens)
            || MatchesAny(sinkDescription, HeadphoneTokens))
            return OutputRoute.Headphones;
        if (MatchesAny(portName, SpeakerTokens)
            || MatchesAny(iconName, SpeakerTokens)
            || MatchesAny(description, SpeakerTokens)
            || MatchesAny(sinkDescription, SpeakerTokens))
            return OutputRoute.Speakers;
        // Bluetooth sinks without an explicit speaker/headphone hint default to Headphones (headsets/earbuds are the common case).
        if (MatchesAny(portName, ["bluez", "bluetooth"]) || MatchesAny(sinkName, ["bluez", "bluetooth"]))
            return OutputRoute.Headphones;
        return OutputRoute.Unknown;
    }

    private static bool MatchesAny(string? value, string[] tokens)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        foreach (var token in tokens)
            if (value.Contains(token, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    /// Queries the current default sink's active port via `libpulse.so.0`; returns `Unknown` when unavailable.
    public static OutputRoute TryGetDefaultRoute()
    {
        if (!OperatingSystem.IsLinux() || !PulseAudioNative.IsAvailable) return OutputRoute.Unknown;
        nint mainloop = 0, context = 0;
        var locked = false;
        try
        {
            mainloop = PulseAudioNative.ThreadedMainloopNew();
            if (mainloop == 0) return OutputRoute.Unknown;
            var api = PulseAudioNative.ThreadedMainloopGetApi(mainloop);
            context = PulseAudioNative.ContextNew(api, "OpenGrind-Route");
            if (context == 0) return OutputRoute.Unknown;

            PulseAudioNative.ThreadedMainloopLock(mainloop);
            locked = true;
            PulseAudioNative.ContextSetStateCallback(context, &PulseAudioNative.SignalMainloopOnContext, mainloop);
            if (PulseAudioNative.ContextConnect(context, null, PulseAudioNative.PA_CONTEXT_NOAUTOSPAWN, 0) < 0
                || PulseAudioNative.ThreadedMainloopStart(mainloop) < 0
                || !PulseAudioNative.WaitContextReady(mainloop, context, TimeSpan.FromSeconds(2)))
                return OutputRoute.Unknown;

            var (_, route) = QueryDefaultSinkLocked(mainloop, context, TimeSpan.FromSeconds(2));
            return route;
        }
        catch
        {
            return OutputRoute.Unknown;
        }
        finally
        {
            if (locked && mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
            CleanupContext(mainloop, context);
        }
    }

    /// Watches PulseAudio/PipeWire default sink and active-port changes until disposed.
    public static IDisposable Watch(Action<OutputRoute> onChanged)
    {
        if (!OperatingSystem.IsLinux() || !PulseAudioNative.IsAvailable) return EmptyDisposable.Instance;
        return new RouteWatcher(onChanged);
    }

    /// Queries the default sink name and classified route while the mainloop lock is held.
    /// Always cancels any still-pending `pa_operation` under the mainloop lock before freeing its `GCHandle`.
    internal static (string? SinkName, OutputRoute Route) QueryDefaultSinkLocked(nint mainloop, nint context, TimeSpan timeout)
    {
        var serverResult = new QueryState();
        var serverHandle = GCHandle.Alloc(serverResult);
        nint serverOp = 0;
        try
        {
            serverOp = PulseAudioNative.ContextGetServerInfo(context, &OnServerInfo, GCHandle.ToIntPtr(serverHandle));
            if (serverOp == 0) return (null, OutputRoute.Unknown);
            WaitForDoneLocked(mainloop, serverResult, timeout);
        }
        finally
        {
            if (serverOp != 0)
            {
                if (!Volatile.Read(ref serverResult.Done)) PulseAudioNative.OperationCancel(serverOp);
                PulseAudioNative.OperationUnref(serverOp);
            }
            serverHandle.Free();
        }
        if (string.IsNullOrEmpty(serverResult.SinkName)) return (null, OutputRoute.Unknown);

        var sinkResult = new QueryState { SinkName = serverResult.SinkName };
        var sinkHandle = GCHandle.Alloc(sinkResult);
        nint sinkOp = 0;
        try
        {
            sinkOp = PulseAudioNative.ContextGetSinkInfoByName(context, serverResult.SinkName, &OnSinkInfo, GCHandle.ToIntPtr(sinkHandle));
            if (sinkOp == 0) return (serverResult.SinkName, OutputRoute.Unknown);
            WaitForDoneLocked(mainloop, sinkResult, timeout);
            return (sinkResult.SinkName, sinkResult.Route);
        }
        finally
        {
            if (sinkOp != 0)
            {
                if (!Volatile.Read(ref sinkResult.Done)) PulseAudioNative.OperationCancel(sinkOp);
                PulseAudioNative.OperationUnref(sinkOp);
            }
            sinkHandle.Free();
        }
    }

    private static void WaitForDoneLocked(nint mainloop, QueryState state, TimeSpan timeout)
    {
        var deadline = Environment.TickCount64 + (long)timeout.TotalMilliseconds;
        while (!Volatile.Read(ref state.Done) && Environment.TickCount64 < deadline)
        {
            PulseAudioNative.ThreadedMainloopUnlock(mainloop);
            try { Thread.Sleep(5); }
            finally { PulseAudioNative.ThreadedMainloopLock(mainloop); }
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnServerInfo(nint context, nint info, nint userdata)
    {
        try
        {
            if (userdata == 0) return;
            var state = (QueryState?)GCHandle.FromIntPtr(userdata).Target;
            if (state is null) return;
            state.SinkName = PulseAudioNative.ReadUtf8Ptr(info, PulseAudioNative.ServerInfoDefaultSinkNameOffset);
            Volatile.Write(ref state.Done, true);
        }
        catch { }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnSinkInfo(nint context, nint info, int eol, nint userdata)
    {
        try
        {
            if (userdata == 0) return;
            var state = (QueryState?)GCHandle.FromIntPtr(userdata).Target;
            if (state is null) return;
            if (eol != 0 || info == 0)
            {
                Volatile.Write(ref state.Done, true);
                return;
            }
            var sinkName = PulseAudioNative.ReadUtf8Ptr(info, PulseAudioNative.SinkInfoNameOffset);
            var activePort = PulseAudioNative.ReadPtr(info, PulseAudioNative.SinkInfoActivePortOffset);
            var portName = activePort != 0 ? PulseAudioNative.ReadUtf8Ptr(activePort, PulseAudioNative.SinkPortInfoNameOffset) : null;
            var portDesc = activePort != 0 ? PulseAudioNative.ReadUtf8Ptr(activePort, PulseAudioNative.SinkPortInfoDescriptionOffset) : null;
            var sinkDesc = PulseAudioNative.ReadUtf8Ptr(info, PulseAudioNative.SinkInfoDescriptionOffset);
            var proplist = PulseAudioNative.ReadPtr(info, PulseAudioNative.SinkInfoProplistOffset);
            var iconPtr = proplist != 0 ? PulseAudioNative.ProplistGets(proplist, "device.icon_name") : 0;
            var iconName = iconPtr != 0 ? Marshal.PtrToStringUTF8(iconPtr) : null;
            state.Route = ClassifyPort(portName, iconName, portDesc, sinkName, sinkDesc);
        }
        catch { }
    }

    internal static void CleanupContext(nint mainloop, nint context)
    {
        if (mainloop != 0)
        {
            try { PulseAudioNative.ThreadedMainloopStop(mainloop); } catch { }
        }
        if (context != 0)
        {
            try
            {
                PulseAudioNative.ContextSetStateCallback(context, null, 0);
                PulseAudioNative.ContextSetSubscribeCallback(context, null, 0);
                PulseAudioNative.ContextDisconnect(context);
                PulseAudioNative.ContextUnref(context);
            }
            catch { }
        }
        if (mainloop != 0)
        {
            try { PulseAudioNative.ThreadedMainloopFree(mainloop); } catch { }
        }
    }

    private sealed class QueryState
    {
        public string? SinkName;
        public OutputRoute Route = OutputRoute.Unknown;
        public bool Done;
    }

    private sealed class EmptyDisposable : IDisposable
    {
        public static readonly EmptyDisposable Instance = new();
        public void Dispose() { }
    }

    private sealed class RouteWatcher : IDisposable
    {
        private readonly Action<OutputRoute> onChanged;
        private readonly Lock gate = new();
        private nint mainloop, context;
        private GCHandle selfHandle;
        private OutputRoute lastRoute = OutputRoute.Unknown;
        private bool disposed;

        public RouteWatcher(Action<OutputRoute> onChanged)
        {
            this.onChanged = onChanged;
            Start();
        }

        private void Start()
        {
            var locked = false;
            try
            {
                mainloop = PulseAudioNative.ThreadedMainloopNew();
                if (mainloop == 0) return;
                context = PulseAudioNative.ContextNew(PulseAudioNative.ThreadedMainloopGetApi(mainloop), "OpenGrind-RouteWatch");
                if (context == 0) { Cleanup(); return; }

                selfHandle = GCHandle.Alloc(this);
                PulseAudioNative.ThreadedMainloopLock(mainloop);
                locked = true;
                PulseAudioNative.ContextSetStateCallback(context, &PulseAudioNative.SignalMainloopOnContext, mainloop);
                PulseAudioNative.ContextSetSubscribeCallback(context, &OnSubscriptionEvent, GCHandle.ToIntPtr(selfHandle));
                if (PulseAudioNative.ContextConnect(context, null, PulseAudioNative.PA_CONTEXT_NOAUTOSPAWN, 0) < 0
                    || PulseAudioNative.ThreadedMainloopStart(mainloop) < 0
                    || !PulseAudioNative.WaitContextReady(mainloop, context, TimeSpan.FromSeconds(2)))
                {
                    PulseAudioNative.ThreadedMainloopUnlock(mainloop);
                    locked = false;
                    Cleanup();
                    return;
                }

                var (_, initial) = QueryDefaultSinkLocked(mainloop, context, TimeSpan.FromSeconds(2));
                lastRoute = initial;
                var subOp = PulseAudioNative.ContextSubscribe(context,
                    PulseAudioNative.PA_SUBSCRIPTION_MASK_SINK | PulseAudioNative.PA_SUBSCRIPTION_MASK_SERVER, null, 0);
                if (subOp != 0) PulseAudioNative.OperationUnref(subOp);
                PulseAudioNative.ThreadedMainloopUnlock(mainloop);
                locked = false;
            }
            catch
            {
                if (locked && mainloop != 0) PulseAudioNative.ThreadedMainloopUnlock(mainloop);
                Cleanup();
            }
        }

        [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
        private static void OnSubscriptionEvent(nint context, int type, uint idx, nint userdata)
        {
            try
            {
                if (userdata == 0) return;
                var facility = type & PulseAudioNative.PA_SUBSCRIPTION_EVENT_FACILITY_MASK;
                if (facility is not (PulseAudioNative.PA_SUBSCRIPTION_EVENT_SINK or PulseAudioNative.PA_SUBSCRIPTION_EVENT_SERVER)) return;
                var watcher = (RouteWatcher?)GCHandle.FromIntPtr(userdata).Target;
                if (watcher is null || watcher.disposed) return;
                ThreadPool.QueueUserWorkItem(_ => watcher.Refresh());
            }
            catch { }
        }

        private void Refresh()
        {
            OutputRoute? changed = null;
            lock (gate)
            {
                if (disposed || mainloop == 0 || context == 0) return;
                PulseAudioNative.ThreadedMainloopLock(mainloop);
                try
                {
                    var (_, route) = QueryDefaultSinkLocked(mainloop, context, TimeSpan.FromSeconds(2));
                    if (route != lastRoute)
                    {
                        lastRoute = route;
                        changed = route;
                    }
                }
                finally
                {
                    PulseAudioNative.ThreadedMainloopUnlock(mainloop);
                }
            }
            if (changed is { } r) onChanged(r);
        }

        private void Cleanup()
        {
            CleanupContext(mainloop, context);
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
                Cleanup();
            }
        }
    }
}
