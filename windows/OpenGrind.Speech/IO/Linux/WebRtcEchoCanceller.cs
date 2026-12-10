using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace OpenGrind.Speech;

/// Linux in-process software acoustic echo canceller backed by `libopengrind_aec.so` (WebRTC `AudioProcessing`), mirroring Windows'
/// `SoftwareEchoCanceller`: microphone blocks in at any rate, 16 kHz cleaned mono blocks out in 10 ms (160-sample) frames against a
/// capped 200 ms render reference ring.
[SupportedOSPlatform("linux")]
public sealed unsafe class WebRtcEchoCanceller : ILinuxEchoCanceller
{
    private const int SampleRate = 16_000;
    private const int Frame = 160;
    private const int MaxReferenceSamples = 3200; // 200 ms at 16 kHz

    private nint libraryHandle;
    private nint nativeHandle;
    private readonly delegate* unmanaged[Cdecl]<nint, float*, int> processRender;
    private readonly delegate* unmanaged[Cdecl]<nint, float*, float*, int> processCapture;
    private readonly delegate* unmanaged[Cdecl]<nint, void> destroy;
    private readonly Lock gate = new();
    private readonly Lock referenceGate = new();
    private readonly Queue<float> reference = new();
    private readonly List<float> pending = [];
    private StreamingResampler? resampler;
    private int resamplerRate;
    private readonly float[] mic = new float[Frame];
    private readonly float[] far = new float[Frame];
    private readonly float[] cleanedFrame = new float[Frame];

    private WebRtcEchoCanceller(
        nint libraryHandle,
        nint nativeHandle,
        delegate* unmanaged[Cdecl]<nint, float*, int> processRender,
        delegate* unmanaged[Cdecl]<nint, float*, float*, int> processCapture,
        delegate* unmanaged[Cdecl]<nint, void> destroy)
    {
        this.libraryHandle = libraryHandle;
        this.nativeHandle = nativeHandle;
        this.processRender = processRender;
        this.processCapture = processCapture;
        this.destroy = destroy;
    }

    /// Loads `libopengrind_aec.so` dynamically (100% Native AOT compatible) or returns null with a plain failure reason.
    public static WebRtcEchoCanceller? TryCreate(out string? why, string? libraryPath = null)
    {
        why = null;
        if (!OperatingSystem.IsLinux())
        {
            why = "WebRtcEchoCanceller is only available on Linux.";
            return null;
        }
        var candidates = libraryPath is not null
            ? new[] { libraryPath }
            : CandidateLibraryPaths().ToArray();

        nint lib = 0;
        var lastError = "libopengrind_aec.so was not found";
        foreach (var candidate in candidates)
        {
            if (NativeLibrary.TryLoad(candidate, out lib)) break;
            lastError = $"could not load {candidate}";
        }
        if (lib == 0)
        {
            why = lastError;
            return null;
        }

        try
        {
            if (!NativeLibrary.TryGetExport(lib, "og_aec_create", out var createPtr)
                || !NativeLibrary.TryGetExport(lib, "og_aec_process_render", out var renderPtr)
                || !NativeLibrary.TryGetExport(lib, "og_aec_process_capture", out var capturePtr)
                || !NativeLibrary.TryGetExport(lib, "og_aec_destroy", out var destroyPtr))
            {
                NativeLibrary.Free(lib);
                why = "libopengrind_aec.so is missing required og_aec_* symbols.";
                return null;
            }
            var create = (delegate* unmanaged[Cdecl]<int, nint>)createPtr;
            var handle = create(SampleRate);
            if (handle == 0)
            {
                NativeLibrary.Free(lib);
                why = "og_aec_create(16000) returned null.";
                return null;
            }
            return new WebRtcEchoCanceller(
                lib,
                handle,
                (delegate* unmanaged[Cdecl]<nint, float*, int>)renderPtr,
                (delegate* unmanaged[Cdecl]<nint, float*, float*, int>)capturePtr,
                (delegate* unmanaged[Cdecl]<nint, void>)destroyPtr);
        }
        catch (Exception ex)
        {
            NativeLibrary.Free(lib);
            why = ex.Message;
            return null;
        }
    }

    private static IEnumerable<string> CandidateLibraryPaths()
    {
        if (Environment.GetEnvironmentVariable("OG_AEC_LIB") is { Length: > 0 } envPath)
            yield return envPath;
        yield return Path.Combine(AppContext.BaseDirectory, "libopengrind_aec.so");
        var rid = RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? "linux-arm64" : "linux-x64";
        yield return Path.Combine(AppContext.BaseDirectory, "runtimes", rid, "native", "libopengrind_aec.so");
        // Walk up from BaseDirectory to support repo-local dev/test runs without copying binaries into git.
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var repoBuilt = Path.Combine(dir.FullName, "linux", "native", "aec", "build", "libopengrind_aec.so");
            if (File.Exists(repoBuilt))
            {
                yield return repoBuilt;
                break;
            }
        }
        yield return "libopengrind_aec.so";
    }

    /// Feeds 16 kHz mono render reference samples (called on the playback thread; never blocks on capture processing).
    public void AddReference(float[] samples)
    {
        lock (referenceGate)
        {
            foreach (var s in samples) reference.Enqueue(s);
            while (reference.Count > MaxReferenceSamples) reference.Dequeue();
        }
    }

    /// Cleans one captured microphone block (mono at `rate`), returning 16 kHz mono output for all complete 10 ms frames.
    public float[]? Process(float[] block, int rate)
    {
        lock (gate)
        {
            if (nativeHandle == 0) return null;
            if (rate == SampleRate)
            {
                pending.AddRange(block);
            }
            else
            {
                if (resampler is null || resamplerRate != rate)
                {
                    resampler = new StreamingResampler(rate, SampleRate);
                    resamplerRate = rate;
                }
                pending.AddRange(resampler.Process(block));
            }

            var cleaned = new List<float>();
            while (pending.Count >= Frame)
            {
                for (var i = 0; i < Frame; i++) mic[i] = pending[i];
                pending.RemoveRange(0, Frame);
                lock (referenceGate)
                {
                    for (var i = 0; i < Frame; i++) far[i] = reference.Count > 0 ? reference.Dequeue() : 0f;
                }
                fixed (float* farPtr = far)
                fixed (float* micPtr = mic)
                fixed (float* outPtr = cleanedFrame)
                {
                    processRender(nativeHandle, farPtr);
                    if (processCapture(nativeHandle, micPtr, outPtr) == 0)
                        cleaned.AddRange(cleanedFrame);
                    else
                        cleaned.AddRange(mic);
                }
            }
            return cleaned.Count > 0 ? [.. cleaned] : null;
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (nativeHandle != 0)
            {
                destroy(nativeHandle);
                nativeHandle = 0;
            }
            if (libraryHandle != 0)
            {
                var lib = libraryHandle;
                libraryHandle = 0;
                try { NativeLibrary.Free(lib); } catch { }
            }
        }
    }
}
