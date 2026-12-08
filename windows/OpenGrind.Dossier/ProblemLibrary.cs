using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// What the library list shows without loading whole dossiers.
public sealed record ProblemSummary
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    [JsonRequired] public Difficulty Difficulty { get; set; }
    [JsonRequired] public List<string> Topics { get; set; } = [];

    public ProblemSummary(string id, string title, Difficulty difficulty, List<string> topics)
    {
        Id = id;
        Title = title;
        Difficulty = difficulty;
        Topics = topics;
    }

    [JsonConstructor] internal ProblemSummary() { }
}

public abstract class ProblemLibraryError(string message) : Exception(message)
{
    public sealed class NotFound(string id) : ProblemLibraryError($"No problem with the id \"{id}\".")
    {
        public string Id { get; } = id;
        public override bool Equals(object? obj) => obj is NotFound other && other.Id == Id;
        public override int GetHashCode() => HashCode.Combine(nameof(NotFound), Id);
    }

    /// In the catalog's listing, but its file isn't on this machine (questions download when first opened; `CatalogStore`).
    public sealed class NotDownloaded(string id) : ProblemLibraryError("This question hasn't been downloaded yet. Connect to the internet to open it.")
    {
        public string Id { get; } = id;
        public override bool Equals(object? obj) => obj is NotDownloaded other && other.Id == Id;
        public override int GetHashCode() => HashCode.Combine(nameof(NotDownloaded), Id);
    }

    public sealed class InvalidID(string id) : ProblemLibraryError($"\"{id}\" can't be used as a problem id; ids are lowercase words joined by hyphens.")
    {
        public string Id { get; } = id;
        public override bool Equals(object? obj) => obj is InvalidID other && other.Id == Id;
        public override int GetHashCode() => HashCode.Combine(nameof(InvalidID), Id);
    }

    public sealed class Unreadable(string file, string reason) : ProblemLibraryError($"{file} couldn't be read: {reason}")
    {
        public string File { get; } = file;
        public string Reason { get; } = reason;
        public override bool Equals(object? obj) => obj is Unreadable other && other.File == File && other.Reason == Reason;
        public override int GetHashCode() => HashCode.Combine(nameof(Unreadable), File, Reason);
    }
}

/// Catalog questions, read from built catalog folders.
///
/// Catalog questions are the catalog's built files (`index.json`, `q/<id>.json`, schema 2),
/// read from each of `CatalogDirectories` in turn: the download cache first, then the files
/// bundled with the app. The bundle lists every question but holds none, so a question is
/// listed before its file is on disk (`NotDownloaded` until `CatalogStore` fetches it). They're
/// converted to dossiers on load (`CatalogQuestion.Dossier()`).
///
/// Stateless: every call reads the directories, so files added by hand or by another
/// process show up without a reload.
public sealed partial class ProblemLibrary
{
    /// Newest first: a question is read from the first directory that has it.
    public IReadOnlyList<string> CatalogDirectories { get; }

    public ProblemLibrary(IReadOnlyList<string>? catalogDirectories = null)
    {
        CatalogDirectories = catalogDirectories ?? (BundledCatalogDirectory is { } bundled ? [bundled] : []);
    }

    /// The catalog's small files beside the app, in `Catalog`: the manifest, the listing, topics, companies and lists, no
    /// questions (the Mac keeps them in its resource bundle; `mac/scripts/bundle-catalog.sh` fills that from `jobs/build`).
    /// Null when it holds no `index.json`.
    public static string? BundledCatalogDirectory
    {
        get
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Catalog");
            return File.Exists(Path.Combine(path, "index.json")) ? path : null;
        }
    }

    /// The catalog's listing: from the first directory with an `index.json`.
    ///
    /// The SQL questions are listed in `sql.json`, kept out of `index.json` as System Design is; they join
    /// it here, so every screen that lists questions lists them, each marked with its `domain`.
    public CatalogIndex? CatalogIndex()
    {
        if (CatalogIndexFile("index.json") is not { } index) return null;
        if (CatalogIndexFile("sql.json") is { } sql)
        {
            var known = index.Questions.Select(q => q.Id).ToHashSet();
            index.Questions = [.. index.Questions, .. sql.Questions.Where(q => !known.Contains(q.Id))];
        }
        return index;
    }

    private CatalogIndex? CatalogIndexFile(string name)
    {
        foreach (var directory in CatalogDirectories)
        {
            try
            {
                return DossierJson.Read<CatalogIndex>(File.ReadAllBytes(Path.Combine(directory, name)));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
            {
            }
        }
        return null;
    }

    /// A catalog question's file, from the first directory that has it.
    public string? CatalogFile(string id) =>
        CatalogDirectories.Select(d => Path.Combine(d, "q", $"{id}.json")).FirstOrDefault(File.Exists);

    /// Whether the catalog's listing has the question, whether or not its file is on disk.
    public bool IsListed(string id) => CatalogIndex()?.Questions.Any(q => q.Id == id) ?? false;

    /// A catalog question as published, for the question page (statement, editorial, solutions). `hiddenTests: false` leaves its
    /// hidden tests out (`CatalogQuestion.Decode`).
    public OpenGrind.Dossier.CatalogQuestion CatalogQuestion(string id, bool hiddenTests = true)
    {
        if (!DossierInvariants.IsSlug(id)) throw new ProblemLibraryError.InvalidID(id);
        if (CatalogFile(id) is not { } file)
            throw IsListed(id) ? new ProblemLibraryError.NotDownloaded(id) : new ProblemLibraryError.NotFound(id);
        try
        {
            return OpenGrind.Dossier.CatalogQuestion.Decode(File.ReadAllBytes(file), hiddenTests);
        }
        catch (Exception e) when (e is not ProblemLibraryError)
        {
            throw new ProblemLibraryError.Unreadable(Path.GetFileName(file), Describe(e));
        }
    }

    public sealed record Listing
    {
        /// Sorted by difficulty, then title.
        public List<ProblemSummary> Problems { get; set; }

        public Listing(List<ProblemSummary> problems) { Problems = problems; }
    }

    // MARK: - Reading

    public Listing List()
    {
        var problems = (CatalogIndex()?.Questions ?? []).Select(q => new ProblemSummary(q.Id, q.Title, q.Difficulty, q.Topics.All)).ToList();
        var order = RawEnum.AllCases<Difficulty>().Select((d, i) => (d, i)).ToDictionary(p => p.d, p => p.i);
        return new Listing(problems
            .OrderBy(p => order.GetValueOrDefault(p.Difficulty))
            .ThenBy(p => p.Title.ToLowerInvariant(), StringComparer.Ordinal)
            .ThenBy(p => p.Id, StringComparer.Ordinal)
            .ToList());
    }

    /// The catalog question as a dossier; with `hiddenTests: false`, only its examples among its tests.
    public ProblemDossier Load(string id, bool hiddenTests = true)
    {
        if (!DossierInvariants.IsSlug(id)) throw new ProblemLibraryError.InvalidID(id);
        // A system design question sits in the same folder, in its own format.
        if (CatalogFile(id) is { } file && IsSystemDesignFile(file))
        {
            var designQuestion = SystemDesignQuestion(id);
            if (designQuestion.InterviewDossier(SystemDesignIndex()?.TrackName(designQuestion.Track)) is not { } designDossier)
                throw new ProblemLibraryError.NotFound(id);
            return designDossier;
        }
        var question = CatalogQuestion(id, hiddenTests);
        try
        {
            return question.Dossier();
        }
        catch (Exception e)
        {
            throw new ProblemLibraryError.Unreadable($"q/{id}.json", e.Message);
        }
    }

    /// Lowercase ASCII letters and digits joined by single hyphens: "Two Sum II" → "two-sum-ii".
    public static string Slug(string text)
    {
        var words = new List<string>();
        var current = new StringBuilder();
        foreach (var c in text.ToLowerInvariant())
        {
            var folded = c < 128 ? c : WithoutAccent(c);
            if (folded < 128 && char.IsAsciiLetterOrDigit(folded))
            {
                current.Append(folded);
            }
            else if (current.Length > 0)
            {
                words.Add(current.ToString());
                current.Clear();
            }
        }
        if (current.Length > 0) words.Add(current.ToString());
        return string.Join("-", words).ToLowerInvariant();
    }

    /// The letter under an accent (`diacriticInsensitive`), or `c` itself when it has none. The app runs without ICU
    /// (`InvariantGlobalization`), where `Normalize` leaves a letter whole, so the Latin letters are listed here.
    private static char WithoutAccent(char c)
    {
        var decomposed = c.ToString().Normalize(NormalizationForm.FormD);
        if (decomposed.Length > 1 && decomposed[0] < 128) return decomposed[0];
        var at = Accented.IndexOf(c);
        return at >= 0 ? Plain[at] : c;
    }

    private const string Accented = "àáâãäåçèéêëìíîïñòóôõöùúûüýÿāăąćĉċčďēĕėęěĝğġģĥĩīĭįĵķĺļľńņňōŏőŕŗřśŝşšţťũūŭůűųŵŷźżž";
    private const string Plain = "aaaaaaceeeeiiiinooooouuuuyyaaaccccdeeeeegggghiiiijklllnnnooorrrssssttuuuuuuwyzzz";

    // MARK: - Helpers

    /// Why a file couldn't be read, as Swift words a `DecodingError`: the path and what was wrong with it.
    private static string Describe(Exception error) => error is JsonException json
        ? (json.Path is { Length: > 0 } path ? $"{path.TrimStart('$', '.')}: {json.Message}" : json.Message)
        : error.Message;
}
