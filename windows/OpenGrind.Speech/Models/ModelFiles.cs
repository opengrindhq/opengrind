using System.Text.Json;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// One piece of a hosted model file: where it is, how many bytes, and the first 32 hex characters of its SHA-256 (the files host's file hash).
public sealed record ModelPart(string Url, long Bytes, string Hash);

/// One file of a speech model: its size and SHA-256, the address it was taken from at a pinned revision (`Url`), and, for a file OpenGrind
/// hosts, the parts it is served in from the files host (`Parts`, tried first). The numbers are `formats/models.json`'s.
public sealed record ModelFile(string Set, string Name, string Url, long Size, string Sha256, IReadOnlyList<ModelPart>? Parts = null)
{
    public string RelativePath => Path.Combine(Set, Name.Replace('/', Path.DirectorySeparatorChar));
}

/// What each speech model needs on disk to load without the network, and where each file comes from. A model's folder existing proves
/// little (a quit mid-download leaves some files); a file counts only at its exact size, and `.part` files are never read.
/// The pins live in `formats/models.json` (read from the app's copy); this only says which files each model uses.
public static class ModelFiles
{
    private static readonly Lazy<IReadOnlyDictionary<(string Set, string Name), ModelFile>> Manifest = new(() => Read(BundledManifest(), ServerFile.DefaultBaseURL));

    private static byte[] BundledManifest()
    {
        using var stream = typeof(ModelFiles).Assembly.GetManifestResourceStream("formats/models.json")
            ?? throw new InvalidOperationException("formats/models.json is not in this build");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    /// The manifest's files, each with its parts' addresses on `host` (`<host>/m/<hash>`).
    internal static IReadOnlyDictionary<(string Set, string Name), ModelFile> Read(byte[] json, Uri host)
    {
        using var document = JsonDocument.Parse(json);
        var files = new Dictionary<(string, string), ModelFile>();
        foreach (var entry in document.RootElement.GetProperty("files").EnumerateArray())
        {
            var set = entry.GetProperty("set").GetString()!;
            var name = entry.GetProperty("name").GetString()!;
            var hosted = !(entry.TryGetProperty("hosted", out var flag) && flag.ValueKind == JsonValueKind.False);
            List<ModelPart>? parts = null;
            if (hosted && entry.TryGetProperty("parts", out var list))
                parts = [.. list.EnumerateArray().Select(p => new ModelPart($"{host.ToString().TrimEnd('/')}/m/{p.GetProperty("h").GetString()}", p.GetProperty("bytes").GetInt64(), p.GetProperty("h").GetString()!))];
            files[(set, name)] = new ModelFile(set, name, entry.GetProperty("upstream").GetString()!, entry.GetProperty("size").GetInt64(), entry.GetProperty("sha256").GetString()!, parts);
        }
        return files;
    }

    private static ModelFile F(string set, string name) =>
        Manifest.Value.TryGetValue((set, name), out var file) ? file : throw new InvalidOperationException($"formats/models.json has no {set}/{name}");

    /// The files of `model`; null for a model Windows has no export of (the other Parakeet recognisers, Kokoro, vocabulary boosting).
    public static IReadOnlyList<ModelFile>? Files(ModelManager.Model model) => model switch
    {
        ModelManager.Model.Vad => [F("silero", "silero_vad.onnx"), F("smartturn", "smart-turn-v3.2-gpu.onnx")],
        ModelManager.Model.StreamingASR => [F("eou", "parakeet-eou-encoder.onnx"), F("eou", "parakeet-eou-decoder.onnx"), F("eou", "parakeet-eou-joint.onnx"), F("eou", "config.json"), F("eou", "vocab.json")],
        ModelManager.Model.BatchASR => [F("tdt", "nemo128.onnx"), F("tdt", "vocab.txt"), F("tdt", "decoder_joint-model.int8.onnx"), F("tdt", "encoder-model.int8.onnx")],
        ModelManager.Model.PocketTTS =>
        [
            F("pocket", "bundle.json"), F("pocket", "bos_before_voice.npy"), F("pocket", "tokenizer.model"), F("pocket", "text_conditioner.onnx"),
            F("pocket", "flow_lm_main_int8.onnx"), F("pocket", "flow_lm_flow_int8.onnx"), F("pocket", "mimi_decoder_int8.onnx"),
            // The default voice comes with the model; the others are fetched when first chosen (`SpeechModelManager.EnsureVoice`).
            VoiceFile(PocketTtsEngine.DefaultVoice)!,
        ],
        ModelManager.Model.VoiceEncoder => [F("pocket", "mimi_encoder.onnx")],
        _ => null,
    };

    /// The file of a built-in Pocket voice (`voices/<name>.safetensors` in the pack's folder), or null for a name this build doesn't offer.
    public static ModelFile? VoiceFile(string name) =>
        Manifest.Value.TryGetValue(("pocket", $"voices/{name}.safetensors"), out var file) ? file : null;

    /// Whether `name` is a built-in voice this build can fetch.
    public static bool HasVoice(string name) => VoiceFile(name) is not null;

    /// Whether this build has a model to download for `model`.
    public static bool IsAvailable(ModelManager.Model model) => Files(model) is not null;

    /// Whether every file of `model` is on disk at its size. Nothing is loaded or hashed, so this is safe to call from a view.
    public static bool IsComplete(ModelManager.Model model, string modelsRoot)
    {
        if (Files(model) is not { } files) return false;
        foreach (var file in files)
        {
            var info = new FileInfo(Path.Combine(modelsRoot, file.RelativePath));
            if (!info.Exists || info.Length != file.Size) return false;
        }
        return true;
    }

    public static long TotalBytes(ModelManager.Model model) => Files(model)?.Sum(f => f.Size) ?? 0;
}
