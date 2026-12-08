using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Versioning;

namespace OpenGrind.Speech;

/// Windows' own software echo canceller, the Voice Capture DSP (`mfwmaaec.dll`), driven as a plain DMO in "filter mode":
/// the app hands it the microphone on input stream 0 and the reference (what the speakers play) on stream 1, both 16 kHz,
/// and gets the cleaned microphone back. It needs no audio device, so the bench can feed it a synthetic echo and measure.
/// Source-generated COM (`GeneratedComInterface`, `StrategyBasedComWrappers`): Native AOT has no built-in COM interop.
[SupportedOSPlatform("windows")]
public sealed unsafe partial class VoiceCaptureDsp : IDisposable
{
    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(in Guid clsid, nint outer, uint context, in Guid iid, out nint instance);

    private static readonly StrategyBasedComWrappers Wrappers = new();
    private static readonly Guid Clsid = new("745057c7-f353-4f2d-a7ee-58434477730e");
    private static readonly Guid PropertyGroup = new("6f52c567-0360-4bd2-9617-ccbf1421c939");
    private static readonly Guid MediaObjectId = new("d8ad0f58-5494-4102-97c5-ec798e59bcf4");
    private static readonly Guid MediaBufferId = new("59eff8b9-938c-4a26-82f2-95cb84cdc837");
    private readonly IMediaObject dmo;
    private readonly int outputSize;

    public VoiceCaptureDsp(bool echoOnly = true)
    {
        var made = CoCreateInstance(Clsid, 0, 1, MediaObjectId, out var pointer);
        if (made < 0 || pointer == 0) throw new InvalidOperationException("the Voice Capture DSP is not registered");
        try { dmo = (IMediaObject)Wrappers.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.UniqueInstance); }
        finally { Marshal.Release(pointer); }
        var store = (IPropertyStore)dmo;
        // Filter mode, and a single-channel echo canceller (system mode 0) without the array and noise stages.
        Set(store, 3, false);
        Set(store, 2, echoOnly ? 0 : 4);
        // The types the DMO offers are the types it accepts: take 16 kHz mono 16-bit from its own list.
        var mic = Offered(0, false);
        var reference = Offered(1, false);
        Check(dmo.SetInputType(0, ref mic, 0), "microphone type");
        Check(dmo.SetInputType(1, ref reference, 0), "reference type");
        var output = mic;   // the cleaned microphone comes back in the microphone's own format
        Check(dmo.SetOutputType(0, ref output, 0), "output type");
        Check(dmo.AllocateStreamingResources(), "allocate");
        Check(dmo.GetOutputSizeInfo(0, out outputSize, out _), "output size");
    }

    private DmoMediaType Offered(int stream, bool output)
    {
        var mem = Marshal.AllocHGlobal(sizeof(DmoMediaType));
        try
        {
            for (var i = 0; i < 100; i++)
            {
                var hr = output ? dmo.GetOutputType(stream, i, mem) : dmo.GetInputType(stream, i, mem);
                if (hr < 0) break;
                var t = *(DmoMediaType*)mem;
                var f = new ReadOnlySpan<byte>((void*)t.Format, 18);
                if (BitConverter.ToUInt16(f[0..]) == 1 && BitConverter.ToUInt16(f[2..]) == 1 && BitConverter.ToInt32(f[4..]) == 16000 && BitConverter.ToUInt16(f[14..]) == 16) return t;
            }
        }
        finally { Marshal.FreeHGlobal(mem); }
        throw new InvalidOperationException("the Voice Capture DSP offers no 16 kHz mono 16-bit type");
    }

    private static void Set(IPropertyStore store, uint pid, bool value) => Set(store, pid, 11, value ? 0xFFFF : 0);

    private static void Set(IPropertyStore store, uint pid, int value) => Set(store, pid, 3, value);

    private static void Set(IPropertyStore store, uint pid, ushort vt, int value)
    {
        var key = new PropertyKey { Id = PropertyGroup, Pid = pid };
        var v = new PropVariant { Vt = vt, Value = value };
        Check(store.SetValue(ref key, ref v), $"property {pid}");
    }

    private static void Check(int hr, string what)
    {
        if (hr < 0) throw new InvalidOperationException($"Voice Capture DSP {what}: 0x{hr:X8}");
    }

    // The buffers the DMO reads and fills, made once: a live interview runs 100 frames a second for as long as it lasts.
    private const int Frame = 160;
    private Buffer? micBuffer, refBuffer, outBuffer;
    private nint outputData;

    /// Cleans `mic` with `reference` (both 16 kHz mono, the same length), 10 ms at a time; a trailing part of a frame is dropped.
    public short[] Process(short[] mic, short[] reference)
    {
        var output = new List<short>(mic.Length);
        var m = new short[Frame];
        var r = new short[Frame];
        for (var at = 0; at + Frame <= mic.Length; at += Frame)
        {
            Array.Copy(mic, at, m, 0, Frame);
            Array.Copy(reference, at, r, 0, Frame);
            ProcessFrame(m, r, output);
        }
        return [.. output];
    }

    /// One 10 ms frame (160 samples of each) in; what the DMO has ready comes out on `output`.
    public void ProcessFrame(short[] mic, short[] reference, List<short> output)
    {
        micBuffer ??= new Buffer(Frame * 2);
        refBuffer ??= new Buffer(Frame * 2);
        if (outBuffer is null)
        {
            outBuffer = new Buffer(Math.Max(outputSize, Frame * 2));
            outputData = Marshal.AllocHGlobal(32);
        }
        mic.AsSpan(0, Frame).CopyTo(new Span<short>((void*)micBuffer.Ptr, Frame));
        reference.AsSpan(0, Frame).CopyTo(new Span<short>((void*)refBuffer.Ptr, Frame));
        micBuffer.Length = refBuffer.Length = Frame * 2;
        var hr = dmo.ProcessInput(1, refBuffer.Com, 0, 0, 0);   // the reference first, so the microphone's output can use it
        if (hr < 0 && hr != 1) throw new InvalidOperationException($"ProcessInput (reference) 0x{hr:X8}");
        hr = dmo.ProcessInput(0, micBuffer.Com, 0, 0, 0);
        if (hr < 0 && hr != 1) throw new InvalidOperationException($"ProcessInput (microphone) 0x{hr:X8}");
        while (true)
        {
            outBuffer.Length = 0;
            // DMO_OUTPUT_DATA_BUFFER: the buffer's COM pointer, a status word, two 64-bit times.
            new Span<byte>((void*)outputData, 32).Clear();
            *(nint*)outputData = outBuffer.Com;
            hr = dmo.ProcessOutput(0, 1, outputData, out _);
            var status = *(int*)(outputData + 8);
            if (hr < 0) throw new InvalidOperationException($"ProcessOutput 0x{hr:X8}");
            if (hr == 1 && outBuffer.Length == 0) break;   // S_FALSE: nothing more
            var n = outBuffer.Length / 2;
            output.AddRange(new ReadOnlySpan<short>((void*)outBuffer.Ptr, n));
            if ((status & 1) == 0) break;   // not INCOMPLETE
        }
    }

    public void Dispose()
    {
        if (outputData != 0) Marshal.FreeHGlobal(outputData);
        micBuffer?.Free();
        refBuffer?.Free();
        outBuffer?.Free();
        ((ComObject)(object)dmo).FinalRelease();
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct DmoMediaType
    {
        public Guid MajorType, SubType;
        public int FixedSizeSamples, TemporalCompression, SampleSize;
        public Guid FormatType;
        public nint Unknown;
        public int FormatSize;
        public nint Format;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct PropertyKey { public Guid Id; public uint Pid; }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    internal struct PropVariant
    {
        [FieldOffset(0)] public ushort Vt;
        [FieldOffset(8)] public int Value;
    }

    // The buffers go in as raw IMediaBuffer pointers (`Buffer.Com`), made once, so a frame marshals nothing.
    [GeneratedComInterface, Guid("d8ad0f58-5494-4102-97c5-ec798e59bcf4")]
    internal partial interface IMediaObject
    {
        [PreserveSig] int GetStreamCount(out int inputs, out int outputs);
        [PreserveSig] int GetInputStreamInfo(int index, out int flags);
        [PreserveSig] int GetOutputStreamInfo(int index, out int flags);
        [PreserveSig] int GetInputType(int index, int typeIndex, nint type);
        [PreserveSig] int GetOutputType(int index, int typeIndex, nint type);
        [PreserveSig] int SetInputType(int index, ref DmoMediaType type, int flags);
        [PreserveSig] int SetOutputType(int index, ref DmoMediaType type, int flags);
        [PreserveSig] int GetInputCurrentType(int index, nint type);
        [PreserveSig] int GetOutputCurrentType(int index, nint type);
        [PreserveSig] int GetInputSizeInfo(int index, out int size, out int lookahead, out int alignment);
        [PreserveSig] int GetOutputSizeInfo(int index, out int size, out int alignment);
        [PreserveSig] int GetInputMaxLatency(int index, out long latency);
        [PreserveSig] int SetInputMaxLatency(int index, long latency);
        [PreserveSig] int Flush();
        [PreserveSig] int Discontinuity(int index);
        [PreserveSig] int AllocateStreamingResources();
        [PreserveSig] int FreeStreamingResources();
        [PreserveSig] int GetInputStatus(int index, out int flags);
        [PreserveSig] int ProcessInput(int index, nint buffer, int flags, long timestamp, long length);
        [PreserveSig] int ProcessOutput(int flags, int count, nint buffers, out int status);
        [PreserveSig] int Lock(int @lock);
    }

    [GeneratedComInterface, Guid("59eff8b9-938c-4a26-82f2-95cb84cdc837")]
    internal partial interface IMediaBuffer
    {
        [PreserveSig] int SetLength(int length);
        [PreserveSig] int GetMaxLength(out int max);
        [PreserveSig] int GetBufferAndLength(out nint buffer, out int length);
    }

    [GeneratedComInterface, Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99")]
    internal partial interface IPropertyStore
    {
        [PreserveSig] int GetCount(out int count);
        [PreserveSig] int GetAt(int index, out PropertyKey key);
        [PreserveSig] int GetValue(ref PropertyKey key, out PropVariant value);
        [PreserveSig] int SetValue(ref PropertyKey key, ref PropVariant value);
        [PreserveSig] int Commit();
    }

    /// A buffer the DMO reads or fills, with its IMediaBuffer pointer made once and released with it.
    [GeneratedComClass]
    internal sealed partial class Buffer : IMediaBuffer
    {
        public nint Ptr { get; }
        public nint Com { get; }
        private readonly int max;
        public int Length { get; set; }

        public Buffer(int size)
        {
            max = size;
            Ptr = Marshal.AllocHGlobal(size);
            var unknown = Wrappers.GetOrCreateComInterfaceForObject(this, CreateComInterfaceFlags.None);
            try
            {
                Marshal.ThrowExceptionForHR(Marshal.QueryInterface(unknown, in MediaBufferId, out var com));
                Com = com;
            }
            finally { Marshal.Release(unknown); }
        }

        public void Free()
        {
            Marshal.Release(Com);
            Marshal.FreeHGlobal(Ptr);
        }

        public int SetLength(int length) { Length = length; return 0; }
        public int GetMaxLength(out int m) { m = max; return 0; }
        public int GetBufferAndLength(out nint buffer, out int length) { buffer = Ptr; length = Length; return 0; }
    }
}
