using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace VoiceBench;

/// Windows' own software echo canceller, the Voice Capture DSP (`mfwmaaec.dll`), driven as a plain DMO in "filter mode":
/// the app hands it the microphone on input stream 0 and the reference (what the speakers play) on stream 1, both 16 kHz,
/// and gets the cleaned microphone back. It needs no audio device, so the bench can feed it a synthetic echo and measure.
/// Classic COM interop; the app's version would use source-generated COM.
[SupportedOSPlatform("windows")]
public sealed class VoiceCaptureDsp : IDisposable
{
    static readonly Guid Clsid = new("745057c7-f353-4f2d-a7ee-58434477730e");
    static readonly Guid PropertyGroup = new("6f52c567-0360-4bd2-9617-ccbf1421c939");
    readonly IMediaObject dmo;
    readonly int outputSize;

    public VoiceCaptureDsp(bool echoOnly = true)
    {
        var type = Type.GetTypeFromCLSID(Clsid) ?? throw new InvalidOperationException("the Voice Capture DSP is not registered");
        dmo = (IMediaObject)Activator.CreateInstance(type)!;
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

    DmoMediaType Offered(int stream, bool output)
    {
        var mem = Marshal.AllocHGlobal(Marshal.SizeOf<DmoMediaType>());
        for (var i = 0; i < 100; i++)
        {
            var hr = output ? dmo.GetOutputType(stream, i, mem) : dmo.GetInputType(stream, i, mem);
            if (hr < 0) break;
            var t = Marshal.PtrToStructure<DmoMediaType>(mem);
            var f = new byte[18];
            Marshal.Copy(t.Format, f, 0, 18);
            if (BitConverter.ToUInt16(f, 0) == 1 && BitConverter.ToUInt16(f, 2) == 1 && BitConverter.ToInt32(f, 4) == 16000 && BitConverter.ToUInt16(f, 14) == 16) return t;
        }
        throw new InvalidOperationException("the Voice Capture DSP offers no 16 kHz mono 16-bit type");
    }

    /// Which input formats the DMO accepts in filter mode, for every channel count and rate it might: the contract is not documented well.
    public static IEnumerable<string> Scan()
    {
        var type = Type.GetTypeFromCLSID(Clsid)!;
        {
            var d = (IMediaObject)Activator.CreateInstance(type)!;
            Set((IPropertyStore)d, 3, false);
            d.GetStreamCount(out var ins, out var outs);
            yield return $"filter mode: {ins} input stream(s), {outs} output stream(s)";
            var mem = Marshal.AllocHGlobal(Marshal.SizeOf<DmoMediaType>());
            for (var stream = 0; stream < ins + outs; stream++)
                for (var i = 0; i < 100; i++)
                {
                    var hr = stream < ins ? d.GetInputType(stream, i, mem) : d.GetOutputType(stream - ins, i, mem);
                    if (hr < 0) break;
                    var t = Marshal.PtrToStructure<DmoMediaType>(mem);
                    var f = new byte[Math.Max(0, Math.Min(t.FormatSize, 18))];
                    if (f.Length >= 16) Marshal.Copy(t.Format, f, 0, f.Length);
                    yield return $"  {(stream < ins ? "input" : "output")} {(stream < ins ? stream : stream - ins)} type {i}: tag {BitConverter.ToUInt16(f, 0)}, {BitConverter.ToUInt16(f, 2)} ch, {BitConverter.ToInt32(f, 4)} Hz, {BitConverter.ToUInt16(f, 14)} bit";
                }
        }
        foreach (var mode in new[] { 0, 2, 4 })
            foreach (var channels in new[] { 1, 2, 3, 4 })
                foreach (var rate in new[] { 8000, 11025, 16000, 22050 })
                {
                    var d = (IMediaObject)Activator.CreateInstance(type)!;
                    var store = (IPropertyStore)d;
                    Set(store, 3, false);
                    Set(store, 2, mode);
                    var t = Pcm(channels, rate);
                    var hr = d.SetInputType(0, ref t, 0);
                    if (hr >= 0) yield return $"system mode {mode}: input {channels} ch {rate} Hz accepted";
                    Marshal.ReleaseComObject(d);
                }
    }

    static DmoMediaType Pcm(int channels, int rate = 16000)
    {
        var wf = new byte[18];
        BitConverter.TryWriteBytes(wf.AsSpan(0), (short)1);
        BitConverter.TryWriteBytes(wf.AsSpan(2), (short)channels);
        BitConverter.TryWriteBytes(wf.AsSpan(4), rate);
        BitConverter.TryWriteBytes(wf.AsSpan(8), rate * 2 * channels);
        BitConverter.TryWriteBytes(wf.AsSpan(12), (short)(2 * channels));
        BitConverter.TryWriteBytes(wf.AsSpan(14), (short)16);
        var p = Marshal.AllocHGlobal(18);
        Marshal.Copy(wf, 0, p, 18);
        return new DmoMediaType
        {
            MajorType = new Guid("73647561-0000-0010-8000-00aa00389b71"),
            SubType = new Guid("00000001-0000-0010-8000-00aa00389b71"),
            FixedSizeSamples = 1, SampleSize = 2 * channels,
            FormatType = new Guid("05589f81-c356-11ce-bf01-00aa0055595e"),
            FormatSize = 18, Format = p,
        };
    }

    static void Set(IPropertyStore store, uint pid, bool value) => Set(store, pid, 11, value ? 0xFFFF : 0);

    static void Set(IPropertyStore store, uint pid, int value) => Set(store, pid, 3, value);

    static void Set(IPropertyStore store, uint pid, ushort vt, int value)
    {
        var key = new PropertyKey { Id = PropertyGroup, Pid = pid };
        var v = new PropVariant { Vt = vt, Value = value };
        Check(store.SetValue(ref key, ref v), $"property {pid}");
    }

    static void Check(int hr, string what)
    {
        if (hr < 0) throw new InvalidOperationException($"Voice Capture DSP {what}: 0x{hr:X8}");
    }

    /// Cleans `mic` with `reference` (both 16 kHz mono, the same length), 10 ms at a time.
    public short[] Process(short[] mic, short[] reference)
    {
        var output = new List<short>(mic.Length);
        const int frame = 160;
        for (var at = 0; at + frame <= mic.Length; at += frame)
        {
            var micBuffer = new Buffer(frame * 2);
            var refBuffer = new Buffer(frame * 2);
            for (var i = 0; i < frame; i++)
            {
                Marshal.WriteInt16(micBuffer.Ptr, i * 2, mic[at + i]);
                Marshal.WriteInt16(refBuffer.Ptr, i * 2, reference[at + i]);
            }
            micBuffer.Length = refBuffer.Length = frame * 2;
            var hr = dmo.ProcessInput(1, refBuffer, 0, 0, 0);   // the reference first, so the microphone's output can use it
            if (hr < 0 && hr != 1) throw new InvalidOperationException($"ProcessInput (reference) 0x{hr:X8}");
            hr = dmo.ProcessInput(0, micBuffer, 0, 0, 0);
            if (hr < 0 && hr != 1) throw new InvalidOperationException($"ProcessInput (microphone) 0x{hr:X8}");
            while (true)
            {
                var o = new Buffer(Math.Max(outputSize, frame * 2));
                // DMO_OUTPUT_DATA_BUFFER: the buffer's COM pointer, a status word, two 64-bit times.
                var native = Marshal.AllocHGlobal(32);
                for (var b = 0; b < 32; b += 8) Marshal.WriteInt64(native, b, 0);
                var comPointer = Marshal.GetComInterfaceForObject(o, typeof(IMediaBuffer));
                Marshal.WriteIntPtr(native, 0, comPointer);
                hr = dmo.ProcessOutput(0, 1, native, out _);
                var status = Marshal.ReadInt32(native, 8);
                Marshal.Release(comPointer);
                Marshal.FreeHGlobal(native);
                if (hr < 0) throw new InvalidOperationException($"ProcessOutput 0x{hr:X8}");
                if (hr == 1 && o.Length == 0) break;   // S_FALSE: nothing more
                var n = o.Length / 2;
                for (var i = 0; i < n; i++) output.Add(Marshal.ReadInt16(o.Ptr, i * 2));
                if ((status & 1) == 0) break;   // not INCOMPLETE
            }
        }
        return [.. output];
    }

    public void Dispose() => Marshal.ReleaseComObject(dmo);

    [StructLayout(LayoutKind.Sequential)]
    struct DmoMediaType
    {
        public Guid MajorType, SubType;
        public int FixedSizeSamples, TemporalCompression, SampleSize;
        public Guid FormatType;
        public IntPtr Unknown;
        public int FormatSize;
        public IntPtr Format;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct PropertyKey { public Guid Id; public uint Pid; }

    [StructLayout(LayoutKind.Explicit, Size = 16)]
    struct PropVariant
    {
        [FieldOffset(0)] public ushort Vt;
        [FieldOffset(8)] public int Value;
    }

    [ComImport, Guid("d8ad0f58-5494-4102-97c5-ec798e59bcf4"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMediaObject
    {
        [PreserveSig] int GetStreamCount(out int inputs, out int outputs);
        [PreserveSig] int GetInputStreamInfo(int index, out int flags);
        [PreserveSig] int GetOutputStreamInfo(int index, out int flags);
        [PreserveSig] int GetInputType(int index, int typeIndex, IntPtr type);
        [PreserveSig] int GetOutputType(int index, int typeIndex, IntPtr type);
        [PreserveSig] int SetInputType(int index, ref DmoMediaType type, int flags);
        [PreserveSig] int SetOutputType(int index, ref DmoMediaType type, int flags);
        [PreserveSig] int GetInputCurrentType(int index, IntPtr type);
        [PreserveSig] int GetOutputCurrentType(int index, IntPtr type);
        [PreserveSig] int GetInputSizeInfo(int index, out int size, out int lookahead, out int alignment);
        [PreserveSig] int GetOutputSizeInfo(int index, out int size, out int alignment);
        [PreserveSig] int GetInputMaxLatency(int index, out long latency);
        [PreserveSig] int SetInputMaxLatency(int index, long latency);
        [PreserveSig] int Flush();
        [PreserveSig] int Discontinuity(int index);
        [PreserveSig] int AllocateStreamingResources();
        [PreserveSig] int FreeStreamingResources();
        [PreserveSig] int GetInputStatus(int index, out int flags);
        [PreserveSig] int ProcessInput(int index, [MarshalAs(UnmanagedType.Interface)] IMediaBuffer buffer, int flags, long timestamp, long length);
        [PreserveSig] int ProcessOutput(int flags, int count, IntPtr buffers, out int status);
        [PreserveSig] int Lock(int @lock);
    }

    [ComImport, Guid("59eff8b9-938c-4a26-82f2-95cb84cdc837"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IMediaBuffer
    {
        [PreserveSig] int SetLength(int length);
        [PreserveSig] int GetMaxLength(out int max);
        [PreserveSig] int GetBufferAndLength(out IntPtr buffer, out int length);
    }

    [ComImport, Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IPropertyStore
    {
        [PreserveSig] int GetCount(out int count);
        [PreserveSig] int GetAt(int index, out PropertyKey key);
        [PreserveSig] int GetValue(ref PropertyKey key, out PropVariant value);
        [PreserveSig] int SetValue(ref PropertyKey key, ref PropVariant value);
        [PreserveSig] int Commit();
    }

    /// A buffer the DMO reads or fills.
    sealed class Buffer : IMediaBuffer
    {
        public IntPtr Ptr { get; }
        readonly int max;
        public int Length { get; set; }
        public Buffer(int size) { max = size; Ptr = Marshal.AllocHGlobal(size); }
        public int SetLength(int length) { Length = length; return 0; }
        public int GetMaxLength(out int m) { m = max; return 0; }
        public int GetBufferAndLength(out IntPtr buffer, out int length) { buffer = Ptr; length = Length; return 0; }
    }
}
