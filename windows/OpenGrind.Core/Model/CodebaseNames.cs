using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The names a Codebase question's texts use, in each language. A text is written
/// once, with markers: `{{file:key}}`, `{{path:key}}`, `{{id:snake_name}}` and `{{sig:method}}`; the room fills them in for the
/// language it runs in. `jobs/verify/codebase_names.py` is this file's twin for authors; the two must fill a text the same way.
public sealed record CodebaseNames
{
    /// A file as each language names it: one name for Java (which keeps every file in one flat folder), or a path per language.
    [JsonConverter(typeof(Coding))]
    public sealed record File
    {
        public Dictionary<string, string> Paths { get; set; }

        public File(Dictionary<string, string> paths) { Paths = paths; }

        public sealed class Coding : JsonConverter<File>
        {
            public override File Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType == JsonTokenType.String) return new File(new Dictionary<string, string> { ["java"] = reader.GetString()! });
                var paths = JsonSerializer.Deserialize(ref reader,
                    (System.Text.Json.Serialization.Metadata.JsonTypeInfo<Dictionary<string, string>>)options.GetTypeInfo(typeof(Dictionary<string, string>)));
                return new File(paths ?? throw new JsonException("file is null"));
            }

            public override void Write(Utf8JsonWriter writer, File value, JsonSerializerOptions options) =>
                SwiftEnum.Write(writer, value.Paths, options);
        }
    }

    /// Where the Python, C++ and JavaScript projects keep their files: `<folder>/<key>.py`, `.hpp`, `.js`.
    public string? Folder { get; set; }
    public Dictionary<string, File> Files { get; set; }
    /// Names that aren't the plain camelCase of the snake_case word: key -> language word -> name.
    public Dictionary<string, Dictionary<string, string>> Ids { get; set; }
    /// Each method of the question's class -> the names of its parameters, in order.
    public Dictionary<string, List<string>> Calls { get; set; }

    /// Every key may be missing.
    public CodebaseNames(string? folder = null, Dictionary<string, File>? files = null, Dictionary<string, Dictionary<string, string>>? ids = null,
                         Dictionary<string, List<string>>? calls = null)
    {
        Folder = folder; Files = files ?? []; Ids = ids ?? []; Calls = calls ?? [];
    }

    private static readonly Dictionary<CodeLanguage, string> fileExtension = new()
    {
        [CodeLanguage.Python] = "py", [CodeLanguage.Cpp] = "hpp", [CodeLanguage.JavaScript] = "js",
    };

    /// `snake_case` as the others write it: `zone_at` is `zoneAt`.
    internal static string CamelCase(string name)
    {
        var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return name;
        return parts[0] + string.Concat(parts.Skip(1).Select(p => Characters.Prefix(p, 1).ToUpperInvariant() + p[Characters.Prefix(p, 1).Length..]));
    }

    /// A method, parameter or helper in `language`: Python as written, the others in camelCase, unless `Ids` says otherwise.
    public string Identifier(string key, CodeLanguage @in) =>
        Ids.TryGetValue(key, out var own) && own.TryGetValue(RawEnum.Of(@in), out var name) ? name : @in == CodeLanguage.Python ? key : CamelCase(key);

    /// The path of file `key` in `language`: its own entry, else `<folder>/<key>.<extension>`; null for a Java file without one.
    public string? Path(string key, CodeLanguage @in)
    {
        if (Files.TryGetValue(key, out var file) && file.Paths.TryGetValue(RawEnum.Of(@in), out var own)) return own;
        if (!fileExtension.TryGetValue(@in, out var ext)) return null;
        return (Folder is { } folder ? folder + "/" : "") + key + "." + ext;
    }

    private static readonly Regex marker = new(@"\{\{(file|path|id|sig):([A-Za-z0-9_./-]+)\}\}", RegexOptions.CultureInvariant);

    /// `text` with every marker filled in for `language`.
    public string Fill(string text, CodeLanguage @in)
    {
        if (!text.Contains("{{", StringComparison.Ordinal)) return text;
        return marker.Replace(text, m => Filled(m.Groups[1].Value, m.Groups[2].Value, @in) ?? m.Value);
    }

    private static string LastPathComponent(string path)
    {
        var trimmed = path.TrimEnd('/');
        if (trimmed.Length == 0) return path.Length == 0 ? "" : "/";
        var slash = trimmed.LastIndexOf('/');
        return slash < 0 ? trimmed : trimmed[(slash + 1)..];
    }

    private string? Filled(string kind, string key, CodeLanguage language) => kind switch
    {
        "file" => Path(key, language) is { } p ? LastPathComponent(p) : null,
        "path" => Path(key, language),
        "id" => Identifier(key, language),
        _ => Calls.TryGetValue(key, out var parameters)
            ? $"{Identifier(key, language)}({string.Join(", ", parameters.Select(p => Identifier(p, language)))})"
            : null,
    };

    /// Whether `text` still holds a marker: one the question's names don't cover.
    public static bool HasMarker(string text) => marker.IsMatch(text);
}

public static class CodebaseNamesExtensions
{
    extension(JSONValue value)
    {
        /// The same value with every string filled in for `language`.
        internal JSONValue Filled(CodebaseNames by, CodeLanguage @in) => value switch
        {
            JSONValue.String s => new JSONValue.String(by.Fill(s.Value, @in)),
            JSONValue.Array a => new JSONValue.Array(a.Value.Select(v => v.Filled(by, @in)).ToList()),
            JSONValue.Object o => new JSONValue.Object(o.Value.ToDictionary(pair => pair.Key, pair => pair.Value.Filled(by, @in))),
            _ => value,
        };
    }
}

public sealed partial record CodebaseQuestion
{
    /// The question with every name filled in for `language`: what the room, the assistant and the interviewer read. A question
    /// without names, or one already filled, comes back as it is.
    public CodebaseQuestion Rendered(CodeLanguage @in)
    {
        if (Names is not { } names) return this;
        return this with
        {
            Statement = names.Fill(Statement, @in),
            Phases = Phases.Select(p => p with { Title = names.Fill(p.Title, @in), Brief = names.Fill(p.Brief, @in) }).ToList(),
            Explain = Explain.Select(q => new CodebaseExplainQuestion(q.Id, q.Phase, names.Fill(q.Question, @in))).ToList(),
            Dossier = Dossier with
            {
                Statement = names.Fill(Dossier.Statement, @in),
                Examples = Dossier.Examples.Select(e => e with { Explanation = e.Explanation is { } x ? names.Fill(x, @in) : null }).ToList(),
                Tests = Dossier.Tests.Select(t => t with { Note = t.Note is { } n ? names.Fill(n, @in) : null }).ToList(),
            },
        };
    }
}

public sealed partial record CodebaseHeldBack
{
    /// The held-back part with every name filled in for `language`. It carries the question's names, as the build copies them
    /// here, so a reader of the chapter alone needs no question; `names` stands in for a file built without them.
    public CodebaseHeldBack Rendered(CodeLanguage @in, CodebaseNames? names = null)
    {
        if ((Names ?? names) is not { } n) return this;
        return this with
        {
            Bugs = Bugs.Select(b => b with { Reported = b.Reported is { } r ? n.Fill(r, @in) : null, What = n.Fill(b.What, @in) }).ToList(),
            Explain = Explain.Select(k => k with { Key = n.Fill(k.Key, @in) }).ToList(),
            Wrong = Wrong?.Select(w => w with { Idea = n.Fill(w.Idea, @in) }).ToList(),
            Chapter = Chapter is { } chapter
                ? new BuildChapter(chapter.Formats.ToDictionary(pair => pair.Key, pair => new BuildChapter.FormatType(
                    pair.Value.Parts.Select(part => new BuildChapter.Part(part.PartName, n.Fill(part.Title, @in), n.Fill(part.Html, @in))).ToList())))
                : null,
            Dossier = Dossier?.Filled(n, @in),
        };
    }
}
