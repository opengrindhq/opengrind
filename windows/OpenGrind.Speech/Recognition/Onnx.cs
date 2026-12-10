using Microsoft.ML.OnnxRuntime;

namespace OpenGrind.Speech;

/// One ONNX Runtime session on the CPU provider, with the settings the bench measured: four intra-op threads, one inter-op,
/// and no spinning (with spinning on, ORT's workers busy-wait after each run and burn a core per thread for the whole interview).
public sealed class OnnxModel : IDisposable
{
    public InferenceSession Session { get; }
    public string Path { get; }
    /// The options every run passes, made once and kept here.
    private readonly RunOptions options = new();

    /// The threads a model gets by default: as many as the machine has up to four, as on the Mac.
    public static int DefaultThreads => Math.Min(Environment.ProcessorCount, 4);

    /// `shrinkArena` hands the CPU arena's unused memory back to the system at the end of every run. By default the arena keeps the peak of the
    /// largest run for as long as the model lives (about 1.2 GB after a 60 s decode); shrinking keeps the speed and gives that back.
    /// Leave it off for a model that runs many tiny steps, where freeing and growing the arena each time only costs.
    public OnnxModel(string path, int? threads = null, bool shrinkArena = false)
    {
        Path = path;
        if (shrinkArena) this.options.AddRunConfigEntry("memory.enable_memory_arena_shrinkage", "cpu:0");
        var options = new SessionOptions
        {
            GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL,
            IntraOpNumThreads = threads ?? DefaultThreads,
            InterOpNumThreads = 1,
        };
        options.AddSessionConfigEntry("session.intra_op.allow_spinning", "0");
        Session = new InferenceSession(path, options);
    }

    /// Runs the model. ONNX Runtime hands the native run only the handles of the options and the inputs, so nothing keeps those objects
    /// alive while it runs: the collector may finalize them, freeing the native options or unpinning an input's array, under the running
    /// model. Native AOT's collector did, and ONNX Runtime crashed reading freed memory. Every run goes through here.
    public IDisposableReadOnlyCollection<OrtValue> Run(IReadOnlyDictionary<string, OrtValue> inputs, IReadOnlyCollection<string> outputs)
    {
        var results = Session.Run(options, inputs, outputs);
        GC.KeepAlive(inputs);
        GC.KeepAlive(options);
        return results;
    }

    /// Runs the model on bound inputs and outputs, as `Run` does; returns every output, the pre-bound ones too.
    public IDisposableReadOnlyCollection<OrtValue> RunBound(OrtIoBinding binding)
    {
        Session.RunWithBinding(options, binding);
        GC.KeepAlive(options);
        return binding.GetOutputValues();
    }

    /// Ends the run under way and fails any that start, until `Resume`: ONNX Runtime checks the flag between kernels. For a model whose runs
    /// one caller serialises (`ParakeetTdtTranscriber`).
    public void Terminate() => options.Terminate = true;

    public void Resume() => options.Terminate = false;

    public void Dispose()
    {
        Session.Dispose();
        options.Dispose();
    }
}

/// Tensor construction over arrays the caller keeps alive for the call.
public static class Ort
{
    public static OrtValue Floats(float[] data, params long[] shape) => OrtValue.CreateTensorValueFromMemory(data, shape);
    public static OrtValue Longs(long[] data, params long[] shape) => OrtValue.CreateTensorValueFromMemory(data, shape);
    public static OrtValue Ints(int[] data, params long[] shape) => OrtValue.CreateTensorValueFromMemory(data, shape);
}
