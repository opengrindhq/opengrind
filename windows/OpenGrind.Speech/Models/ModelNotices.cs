using System.Diagnostics;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// The licence notices that go with a model's files. NVIDIA's Open Model License asks that whoever passes on its model gives the
/// recipient a copy of the agreement and a `Notice` text file saying "Licensed by NVIDIA Corporation under the NVIDIA Open Model License";
/// the streaming recogniser (Parakeet EOU) is such a model, so its folder gets that file once its download is complete.
public static class ModelNotices
{
    public const string NvidiaNotice = "Licensed by NVIDIA Corporation under the NVIDIA Open Model License";

    /// The name of the notice file in a model's folder.
    public const string FileName = "NOTICE.txt";

    /// Writes the notice a downloaded `model` needs, if it needs one. Best effort: a notice that can't be saved doesn't undo a good download.
    public static void Write(ModelManager.Model model, string modelsRoot)
    {
        if (model != ModelManager.Model.StreamingASR) return;
        try
        {
            using var stream = typeof(ModelNotices).Assembly.GetManifestResourceStream("notices/nvidia-open-model-license.txt");
            if (stream is null) return;
            using var reader = new StreamReader(stream);
            Directory.CreateDirectory(Path.Combine(modelsRoot, "eou"));
            File.WriteAllText(Path.Combine(modelsRoot, "eou", FileName), reader.ReadToEnd());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Trace.TraceError($"The licence notice for {model} couldn't be saved: {error.Message}");
        }
    }
}
