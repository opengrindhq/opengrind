// Ported whole: the voice as the settings keep it and its selection, the clips and embeddings on disk, and the steps and errors of cloning.
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// A voice cloned from a recording (Settings → Voice → Add a voice), listed in
/// `OpenGrindSettings.clonedVoices`. The clip itself is a file under `AudioPaths.clonedVoices`;
/// the embedding PocketTTS makes from it is cached beside the other voices.
///
/// Decoded leniently: a missing name, file or date takes a stand-in rather than failing the
/// whole settings file, which `Backfill` can't fill for list items.
[JsonConverter(typeof(Coding))]
public sealed record ClonedVoice
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    /// The clip's file name in `AudioPaths.clonedVoices` (`<id>.wav`).
    public string File { get; set; }
    public DateTimeOffset Created { get; set; }
    /// The clip's length, for the list.
    public double? Seconds { get; set; }

    /// Swift's `.distantPast`, as far back as a `DateTimeOffset` goes.
    public static readonly DateTimeOffset DistantPast = DateTimeOffset.MinValue;

    /// Swift's `init(id: = UUID(), name:, created: = Date(), seconds:)`.
    public ClonedVoice(Guid id, string name, DateTimeOffset? created = null, double? seconds = null)
    {
        Id = id;
        Name = name;
        File = FileName(id);
        // Whole seconds, as the file keeps it, so a saved voice reads back equal.
        Created = SwiftDate.FromSeconds(Math.Floor(SwiftDate.Seconds(created ?? DateTimeOffset.UtcNow)));
        Seconds = seconds;
    }

    /// A new voice with a new id.
    public ClonedVoice(string name, DateTimeOffset? created = null, double? seconds = null) : this(Guid.NewGuid(), name, created, seconds) { }

    private ClonedVoice(Guid id, string name, string file, DateTimeOffset created, double? seconds)
    {
        Id = id; Name = name; File = file; Created = created; Seconds = seconds;
    }

    /// Clips are named by the voice's id, so a selection (`VoiceSettings.cloneID`) finds its
    /// clip without the list: a voice being previewed isn't in the list yet.
    public static string FileName(Guid id) => $"{SwiftUUID.Text(id)}.wav";

    /// Written as ISO 8601 text, whatever the file. A number (seconds since 2001) is read too.
    public sealed class Coding : JsonConverter<ClonedVoice>
    {
        public override ClonedVoice Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject) throw new JsonException("ClonedVoice: expected an object");
            using var document = JsonDocument.ParseValue(ref reader);
            var o = document.RootElement;
            string? Text(string key) => o.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

            var file = Text("file");
            Guid? fromFile = file is not null && Guid.TryParseExact(Path.GetFileNameWithoutExtension(file), "D", out var f) ? f : null;
            Guid? stored = Text("id") is { } idText && Guid.TryParseExact(idText, "D", out var parsed) ? parsed : null;
            var id = stored ?? fromFile ?? Guid.NewGuid();
            var name = Text("name")?.Trim();
            var created = DistantPast;
            if (Text("created") is { } dateText && Iso8601(dateText) is { } date) created = date;
            else if (o.TryGetProperty("created", out var number) && number.ValueKind == JsonValueKind.Number) created = SwiftDate.FromSeconds(number.GetDouble());
            double? seconds = o.TryGetProperty("seconds", out var s) && s.ValueKind == JsonValueKind.Number ? s.GetDouble() : null;
            return new ClonedVoice(id, string.IsNullOrEmpty(name) ? "Cloned voice" : name, file ?? FileName(id), created, seconds);
        }

        public override void Write(Utf8JsonWriter writer, ClonedVoice value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("id", SwiftUUID.Text(value.Id));
            writer.WriteString("name", value.Name);
            writer.WriteString("file", value.File);
            writer.WriteString("created", value.Created.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));
            if (value.Seconds is { } seconds) writer.WriteNumber("seconds", seconds);
            writer.WriteEndObject();
        }

        private static DateTimeOffset? Iso8601(string text) =>
            text.EndsWith('Z') && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var date) ? date : null;
    }
}

public sealed partial record VoiceSettings
{
    /// How a cloned voice is named in `voice`: "clone:" and its id.
    public const string ClonePrefix = "clone:";

    /// PocketTTS speaking with the cloned voice `id`. Swift's `clone(_:)`: a record can't have a member named `Clone`.
    public static VoiceSettings CloneVoice(Guid id) => new() { Engine = VoiceEngine.Pocket, Voice = ClonePrefix + SwiftUUID.Text(id) };

    /// The cloned voice this selects, if it selects one (only PocketTTS clones).
    [JsonIgnore]
    public Guid? CloneID =>
        Engine == VoiceEngine.Pocket && Voice is { } voice && voice.StartsWith(ClonePrefix, StringComparison.Ordinal)
        && Guid.TryParseExact(voice[ClonePrefix.Length..], "D", out var id) ? id : null;

    /// Whether `voice` names a clone at all, even one whose id doesn't parse.
    [JsonIgnore]
    public bool IsClone => Voice?.StartsWith(ClonePrefix, StringComparison.Ordinal) == true;
}

/// The cloned voices' files: clips under `AudioPaths.ClonedVoices` and the embeddings Pocket TTS cached from them.
public sealed class ClonedVoiceFiles(AudioPaths paths)
{
    public AudioPaths Paths { get; } = paths;

    /// The pack the embeddings are made with: a clone's embedding is conditioning in one pack's space, so it is part of the
    /// file's name. The same pack as the Mac (`PocketTTSEngine.pack`).
    public const string Pack = "english_2026-10";

    public string Clip(Guid id) => System.IO.Path.Combine(Paths.ClonedVoices, ClonedVoice.FileName(id));
    public string Clip(ClonedVoice voice) => System.IO.Path.Combine(Paths.ClonedVoices, voice.File);
    public bool ClipExists(ClonedVoice voice) => File.Exists(Clip(voice));

    /// Saves a prepared clip (24 kHz mono) for `id`.
    public void Write(float[] samples, Guid id) => WavFile.Write(Clip(id), samples, 24_000);

    /// A cloned voice's ID: "clone-" and a fingerprint of the clip's bytes, so phrase-cache entries and the cached embedding follow the
    /// recording, not its file name.
    public static string VoiceID(string clip) => "clone-" + Fingerprint(clip);

    /// Where the embedding cloned from `clip` is cached (written on the first `Prepare`).
    public static string EmbeddingFile(string clip, AudioPaths paths) => System.IO.Path.Combine(paths.Voices, $"{VoiceID(clip)}-{Pack}.bin");

    private static string Fingerprint(string clip)
    {
        try { return Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(clip))[..8]); }
        catch { return System.IO.Path.GetFileName(clip); }
    }

    /// Deletes the clip and the embedding cloned from it. Phrases rendered in the voice stay in the phrase cache (its files are keyed by
    /// a hash, not by voice), a few MB at most.
    public void Delete(ClonedVoice voice) => Delete(Clip(voice));
    public void Delete(Guid id) => Delete(Clip(id));

    private void Delete(string clip)
    {
        if (!File.Exists(clip)) return;
        try { File.Delete(EmbeddingFile(clip, Paths)); } catch { }
        try { File.Delete(clip); } catch { }
    }
}

/// The steps of making a cloned voice, for a progress line.
public abstract record VoiceCloneStep
{
    /// The one-time encoder download; null while the size isn't known yet.
    public sealed record DownloadingEncoder(double? Fraction) : VoiceCloneStep;
    /// Encoding the clip and warming the new voice: a few seconds.
    public sealed record Encoding : VoiceCloneStep;
}

public abstract class VoiceCloneError : Exception
{
    private VoiceCloneError(string message) : base(message) { }
    public sealed class PocketNotDownloaded() : VoiceCloneError("PocketTTS isn't downloaded. Download it in Settings → Voice first: cloned voices speak through it.");
    public sealed class ClipMissing() : VoiceCloneError("The recording to clone from is missing.");
}
