using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenGrind.Speech;

/// AOT-compatible `libpulse.so.0` bindings working identically on PulseAudio (Ubuntu 22.04) and PipeWire (`pipewire-pulse`, Ubuntu 24.04+).
internal static unsafe partial class PulseAudioNative
{
    private const string Lib = "libpulse.so.0";

    private static readonly Lazy<bool> libraryAvailable = new(() =>
    {
        if (!OperatingSystem.IsLinux()) return false;
        if (!NativeLibrary.TryLoad(Lib, out var handle)) return false;
        NativeLibrary.Free(handle);
        return true;
    });

    internal static bool IsAvailable => libraryAvailable.Value;

    internal const int PA_SAMPLE_FLOAT32LE = 5;
    internal const int PA_CONTEXT_NOFLAGS = 0;
    internal const int PA_CONTEXT_NOAUTOSPAWN = 1;
    internal const int PA_CONTEXT_READY = 4;
    internal const int PA_CONTEXT_FAILED = 5;
    internal const int PA_CONTEXT_TERMINATED = 6;

    internal const int PA_STREAM_READY = 2;
    internal const int PA_STREAM_FAILED = 3;
    internal const int PA_STREAM_TERMINATED = 4;

    internal const int PA_STREAM_INTERPOLATE_TIMING = 0x2;
    internal const int PA_STREAM_AUTO_TIMING_UPDATE = 0x8;
    internal const int PA_STREAM_ADJUST_LATENCY = 0x2000;

    internal const int PA_SUBSCRIPTION_MASK_SINK = 0x1;
    internal const int PA_SUBSCRIPTION_MASK_SERVER = 0x80;
    internal const int PA_SUBSCRIPTION_EVENT_FACILITY_MASK = 0xF;
    internal const int PA_SUBSCRIPTION_EVENT_SINK = 0x0;
    internal const int PA_SUBSCRIPTION_EVENT_SERVER = 0x7;

    internal const int PA_SEEK_RELATIVE = 0;

    // Verified LP64 offsets against /usr/include/pulse/introspect.h (identical on Linux x86_64 and aarch64).
    internal const int ServerInfoDefaultSinkNameOffset = 48;
    internal const int SinkInfoNameOffset = 0;
    internal const int SinkInfoDescriptionOffset = 16;
    internal const int SinkInfoProplistOffset = 344;
    internal const int SinkInfoActivePortOffset = 392;
    internal const int SinkPortInfoNameOffset = 0;
    internal const int SinkPortInfoDescriptionOffset = 8;

    [StructLayout(LayoutKind.Sequential)]
    internal struct PaSampleSpec
    {
        public int Format;
        public uint Rate;
        public byte Channels;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct PaBufferAttr
    {
        public uint MaxLength;
        public uint TargetLength;
        public uint Prebuf;
        public uint MinReq;
        public uint FragSize;
    }

    // Threaded mainloop
    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_new")]
    internal static partial nint ThreadedMainloopNew();

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_free")]
    internal static partial void ThreadedMainloopFree(nint m);

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_start")]
    internal static partial int ThreadedMainloopStart(nint m);

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_stop")]
    internal static partial void ThreadedMainloopStop(nint m);

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_lock")]
    internal static partial void ThreadedMainloopLock(nint m);

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_unlock")]
    internal static partial void ThreadedMainloopUnlock(nint m);

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_wait")]
    internal static partial void ThreadedMainloopWait(nint m);

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_signal")]
    internal static partial void ThreadedMainloopSignal(nint m, int waitForAccept);

    [LibraryImport(Lib, EntryPoint = "pa_threaded_mainloop_get_api")]
    internal static partial nint ThreadedMainloopGetApi(nint m);

    // Context
    [LibraryImport(Lib, EntryPoint = "pa_context_new", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint ContextNew(nint mainloopApi, string name);

    [LibraryImport(Lib, EntryPoint = "pa_context_unref")]
    internal static partial void ContextUnref(nint c);

    [LibraryImport(Lib, EntryPoint = "pa_context_disconnect")]
    internal static partial void ContextDisconnect(nint c);

    [LibraryImport(Lib, EntryPoint = "pa_context_connect", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int ContextConnect(nint c, string? server, int flags, nint api);

    [LibraryImport(Lib, EntryPoint = "pa_context_get_state")]
    internal static partial int ContextGetState(nint c);

    [LibraryImport(Lib, EntryPoint = "pa_context_errno")]
    internal static partial int ContextErrno(nint c);

    [LibraryImport(Lib, EntryPoint = "pa_context_set_state_callback")]
    internal static partial void ContextSetStateCallback(nint c, delegate* unmanaged[Cdecl]<nint, nint, void> cb, nint userdata);

    [LibraryImport(Lib, EntryPoint = "pa_context_get_server_info")]
    internal static partial nint ContextGetServerInfo(nint c, delegate* unmanaged[Cdecl]<nint, nint, nint, void> cb, nint userdata);

    [LibraryImport(Lib, EntryPoint = "pa_context_get_sink_info_by_name", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint ContextGetSinkInfoByName(nint c, string name, delegate* unmanaged[Cdecl]<nint, nint, int, nint, void> cb, nint userdata);

    [LibraryImport(Lib, EntryPoint = "pa_context_subscribe")]
    internal static partial nint ContextSubscribe(nint c, int mask, delegate* unmanaged[Cdecl]<nint, int, nint, void> cb, nint userdata);

    [LibraryImport(Lib, EntryPoint = "pa_context_set_subscribe_callback")]
    internal static partial void ContextSetSubscribeCallback(nint c, delegate* unmanaged[Cdecl]<nint, int, uint, nint, void> cb, nint userdata);

    // Operation
    [LibraryImport(Lib, EntryPoint = "pa_operation_cancel")]
    internal static partial void OperationCancel(nint o);

    [LibraryImport(Lib, EntryPoint = "pa_operation_unref")]
    internal static partial void OperationUnref(nint o);

    // Proplist
    [LibraryImport(Lib, EntryPoint = "pa_proplist_new")]
    internal static partial nint ProplistNew();

    [LibraryImport(Lib, EntryPoint = "pa_proplist_free")]
    internal static partial void ProplistFree(nint p);

    [LibraryImport(Lib, EntryPoint = "pa_proplist_sets", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int ProplistSets(nint p, string key, string value);

    [LibraryImport(Lib, EntryPoint = "pa_proplist_gets", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint ProplistGets(nint p, string key);

    // Stream
    [LibraryImport(Lib, EntryPoint = "pa_stream_new_with_proplist", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nint StreamNewWithProplist(nint c, string name, PaSampleSpec* ss, nint map, nint proplist);

    [LibraryImport(Lib, EntryPoint = "pa_stream_unref")]
    internal static partial void StreamUnref(nint s);

    [LibraryImport(Lib, EntryPoint = "pa_stream_disconnect")]
    internal static partial int StreamDisconnect(nint s);

    [LibraryImport(Lib, EntryPoint = "pa_stream_get_state")]
    internal static partial int StreamGetState(nint s);

    [LibraryImport(Lib, EntryPoint = "pa_stream_set_state_callback")]
    internal static partial void StreamSetStateCallback(nint s, delegate* unmanaged[Cdecl]<nint, nint, void> cb, nint userdata);

    [LibraryImport(Lib, EntryPoint = "pa_stream_set_write_callback")]
    internal static partial void StreamSetWriteCallback(nint s, delegate* unmanaged[Cdecl]<nint, nuint, nint, void> cb, nint userdata);

    [LibraryImport(Lib, EntryPoint = "pa_stream_set_read_callback")]
    internal static partial void StreamSetReadCallback(nint s, delegate* unmanaged[Cdecl]<nint, nuint, nint, void> cb, nint userdata);

    [LibraryImport(Lib, EntryPoint = "pa_stream_connect_playback", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int StreamConnectPlayback(nint s, string? dev, PaBufferAttr* attr, int flags, nint volume, nint syncStream);

    [LibraryImport(Lib, EntryPoint = "pa_stream_connect_record", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial int StreamConnectRecord(nint s, string? dev, PaBufferAttr* attr, int flags);

    [LibraryImport(Lib, EntryPoint = "pa_stream_write")]
    internal static partial int StreamWrite(nint s, void* data, nuint nbytes, nint freeCb, long offset, int seek);

    [LibraryImport(Lib, EntryPoint = "pa_stream_peek")]
    internal static partial int StreamPeek(nint s, out nint data, out nuint nbytes);

    [LibraryImport(Lib, EntryPoint = "pa_stream_drop")]
    internal static partial int StreamDrop(nint s);

    [LibraryImport(Lib, EntryPoint = "pa_stream_get_latency")]
    internal static partial int StreamGetLatency(nint s, out ulong usec, out int negative);

    [LibraryImport(Lib, EntryPoint = "pa_stream_get_device_name")]
    internal static partial nint StreamGetDeviceName(nint s);

    [LibraryImport(Lib, EntryPoint = "pa_strerror")]
    internal static partial nint StrError(int error);

    internal static string ErrorText(int error)
    {
        var ptr = StrError(error);
        return ptr == 0 ? $"PulseAudio error {error}" : Marshal.PtrToStringUTF8(ptr) ?? $"PulseAudio error {error}";
    }

    internal static string? ReadUtf8Ptr(nint structPtr, int offset)
    {
        if (structPtr == 0) return null;
        var p = *(nint*)(structPtr + offset);
        return p == 0 ? null : Marshal.PtrToStringUTF8(p);
    }

    internal static nint ReadPtr(nint structPtr, int offset) => structPtr == 0 ? 0 : *(nint*)(structPtr + offset);

    /// Shared callback helper that simply signals a `pa_threaded_mainloop*` passed as `userdata`.
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static void SignalMainloopOnContext(nint context, nint userdata)
    {
        if (userdata != 0) ThreadedMainloopSignal(userdata, 0);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static void SignalMainloopOnStream(nint stream, nint userdata)
    {
        if (userdata != 0) ThreadedMainloopSignal(userdata, 0);
    }

    /// Waits for a PulseAudio context to reach READY (true) or FAILED/TERMINATED (false), assuming the mainloop lock is held.
    internal static bool WaitContextReady(nint mainloop, nint context, TimeSpan timeout)
    {
        var deadline = Environment.TickCount64 + (long)timeout.TotalMilliseconds;
        while (true)
        {
            var state = ContextGetState(context);
            if (state == PA_CONTEXT_READY) return true;
            if (state is PA_CONTEXT_FAILED or PA_CONTEXT_TERMINATED) return false;
            if (Environment.TickCount64 >= deadline) return false;
            ThreadedMainloopUnlock(mainloop);
            Thread.Sleep(10);
            ThreadedMainloopLock(mainloop);
        }
    }

    /// Waits for a PulseAudio stream to reach READY (true) or FAILED/TERMINATED (false), assuming the mainloop lock is held.
    internal static bool WaitStreamReady(nint mainloop, nint stream, TimeSpan timeout)
    {
        var deadline = Environment.TickCount64 + (long)timeout.TotalMilliseconds;
        while (true)
        {
            var state = StreamGetState(stream);
            if (state == PA_STREAM_READY) return true;
            if (state is PA_STREAM_FAILED or PA_STREAM_TERMINATED) return false;
            if (Environment.TickCount64 >= deadline) return false;
            ThreadedMainloopUnlock(mainloop);
            Thread.Sleep(10);
            ThreadedMainloopLock(mainloop);
        }
    }
}
