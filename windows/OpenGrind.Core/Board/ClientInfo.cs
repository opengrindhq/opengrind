using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// What this build's board engine performs: `formats/client.json`, read from the copy in this module's resources.
/// The cue reader drops a verb not in `verbs` with newer-format, and the session sheet never names one.
public sealed record ClientInfo
{
    [JsonRequired] public int Client { get; set; }
    [JsonRequired] public int Figure { get; set; }
    [JsonRequired] public int Cues { get; set; }
    [JsonRequired] public List<string> Verbs { get; set; }
    [JsonRequired] public List<string> Forms { get; set; }

    public ClientInfo(int client, int figure, int cues, List<string> verbs, List<string> forms)
    {
        Client = client; Figure = figure; Cues = cues; Verbs = verbs; Forms = forms;
    }

    /// The copy bundled with the app: the one `formats/client.json`, embedded as a resource. jobs/verify/formats.py keeps the Mac's
    /// copy equal to it.
    public static ClientInfo Current { get; } = Load();

    private static ClientInfo Load()
    {
        byte[] data;
        try
        {
            data = BoardFormats.Data("client");
        }
        catch (Exception)
        {
            throw new InvalidOperationException("the bundled Formats/client.json is missing");
        }
        try
        {
            return JsonSerializer.Deserialize(data, CoreJson.Default.ClientInfo)!;
        }
        catch (Exception e)
        {
            throw new InvalidOperationException($"the bundled Formats/client.json can't be read: {e.Message}");
        }
    }
}

/// The format files the app reads as data: formats/cues.json, figure.json, sheet.json, client.json and the rest, embedded as
/// `Formats/<name>.json` (`OpenGrind.Core.csproj`); the Mac keeps copies in its resources.
public static class BoardFormats
{
    /// The logical name of a format file's resource, or null when it is not embedded.
    public static string? Url(string name)
    {
        var resource = $"Formats/{name}.json";
        return typeof(BoardFormats).Assembly.GetManifestResourceInfo(resource) is not null ? resource : null;
    }

    public static byte[] Data(string name)
    {
        if (Url(name) is not { } resource) throw new FileNotFoundException($"Formats/{name}.json");
        using var stream = typeof(BoardFormats).Assembly.GetManifestResourceStream(resource)
            ?? throw new FileNotFoundException($"Formats/{name}.json");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
