using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

// System design questions, as the build publishes them: `system-design.json` lists them, `q/<id>.json` holds one.
// They are a second domain beside DSA and have their own types because their difficulty has four levels and they have nothing to run.

[JsonConverter(typeof(RawEnum<SystemDesignDifficulty>))]
public enum SystemDesignDifficulty { Easy, Medium, Hard, Expert }

public static class SystemDesignDifficultyExtensions
{
    extension(SystemDesignDifficulty difficulty)
    {
        public string Title => difficulty switch
        {
            SystemDesignDifficulty.Easy => "Easy",
            SystemDesignDifficulty.Medium => "Medium",
            SystemDesignDifficulty.Hard => "Hard",
            _ => "Expert",
        };

        /// The three-level scale a session's record uses: expert reads as hard there.
        public Difficulty CommonLevel => difficulty switch
        {
            SystemDesignDifficulty.Easy => Difficulty.Easy,
            SystemDesignDifficulty.Medium => Difficulty.Medium,
            _ => Difficulty.Hard,
        };
    }
}

/// One row of the listing.
public sealed record SystemDesignListing
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    public List<string>? KnownAs { get; set; }
    [JsonRequired] public string Track { get; set; } = "";
    [JsonRequired] public string Category { get; set; } = "";
    [JsonRequired] public SystemDesignDifficulty Difficulty { get; set; }
    [JsonRequired] public bool HasSolution { get; set; }
    /// The rooms it has, from which files it ships: `learn` and `interview` need a dossier.
    public List<string>? Modes { get; set; }

    public SystemDesignListing(string id, string title, List<string>? knownAs = null, string track = "", string category = "",
        SystemDesignDifficulty difficulty = SystemDesignDifficulty.Easy, bool hasSolution = false, List<string>? modes = null)
    {
        Id = id; Title = title; KnownAs = knownAs; Track = track;
        Category = category; Difficulty = difficulty; HasSolution = hasSolution; Modes = modes;
    }

    [JsonConstructor] internal SystemDesignListing() { }

    /// Whether Learn and Interview can open it.
    [JsonIgnore] public bool HasRooms => Modes?.Contains("interview") == true || Modes?.Contains("learn") == true;
}

/// `system-design.json`: the tracks, each with its categories, and the listing.
public sealed record SystemDesignIndex
{
    public sealed record Track
    {
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public Dictionary<string, string> Categories { get; set; } = [];

        public Track(string name, Dictionary<string, string> categories) { Name = name; Categories = categories; }

        [JsonConstructor] internal Track() { }
    }

    [JsonRequired] public Dictionary<string, Track> Tracks { get; set; } = [];
    [JsonRequired] public List<SystemDesignListing> Questions { get; set; } = [];

    public SystemDesignIndex(Dictionary<string, Track> tracks, List<SystemDesignListing> questions)
    {
        Tracks = tracks; Questions = questions;
    }

    [JsonConstructor] internal SystemDesignIndex() { }

    /// The order the tracks are shown in; a track the app doesn't know yet follows by name.
    public static readonly List<string> TrackOrder = ["hld", "lld", "ml", "genai", "aiinfra", "data", "mobile", "frontend", "embedded"];

    [JsonIgnore]
    public List<(string Id, string Name)> OrderedTracks
    {
        get
        {
            static int Rank(string id) => TrackOrder.IndexOf(id) is var i and >= 0 ? i : int.MaxValue;
            return Tracks.Keys.OrderBy(Rank).ThenBy(id => id, StringComparer.Ordinal)
                .Select(id => (id, Tracks.TryGetValue(id, out var t) ? t.Name : id)).ToList();
        }
    }

    public string TrackName(string id) => Tracks.TryGetValue(id, out var t) ? t.Name : id;

    public string CategoryName(string track, string category) =>
        Tracks.TryGetValue(track, out var t) && t.Categories.TryGetValue(category, out var name) ? name : category;
}

/// Explore's filters. Search looks at the title and the other names a question is known by.
public sealed record SystemDesignFilter
{
    public string? Track { get; set; }
    public HashSet<SystemDesignDifficulty> Difficulties { get; set; } = [];
    public string Search { get; set; } = "";

    public SystemDesignFilter(string? track = null, HashSet<SystemDesignDifficulty>? difficulties = null, string search = "")
    {
        Track = track; Difficulties = difficulties ?? []; Search = search;
    }

    public bool IsFiltering => Track is not null || Difficulties.Count > 0 || CatalogQuestion.TrimSpaces(Search).Length > 0;

    /// The matches, easiest first and by title within a level.
    public List<SystemDesignListing> Apply(List<SystemDesignListing> questions)
    {
        var tokens = Fold(Search).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return questions.Where(q =>
        {
            if (Track is { } track && q.Track != track) return false;
            if (Difficulties.Count > 0 && !Difficulties.Contains(q.Difficulty)) return false;
            if (tokens.Length == 0) return true;
            var names = new[] { q.Title }.Concat(q.KnownAs ?? []).Select(Fold).ToList();
            return tokens.All(token => names.Any(n => n.Contains(token, StringComparison.Ordinal)));
        }).OrderBy(q => q.Difficulty).ThenBy(q => q.Title, StandardComparer.Instance).ToList();
    }

    /// Case and accents folded, spaces trimmed.
    internal static string Fold(string text)
    {
        var decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var kept = new StringBuilder(decomposed.Length);
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) kept.Append(c);
        }
        return CatalogQuestion.TrimSpaces(kept.ToString().Normalize(NormalizationForm.FormC));
    }

    /// Swift's `localizedStandardCompare`, as far as titles need it: case folded, and runs of digits compared as numbers.
    private sealed class StandardComparer : IComparer<string>
    {
        public static readonly StandardComparer Instance = new();

        public int Compare(string? a, string? b)
        {
            a ??= ""; b ??= "";
            int i = 0, j = 0;
            while (i < a.Length && j < b.Length)
            {
                if (char.IsAsciiDigit(a[i]) && char.IsAsciiDigit(b[j]))
                {
                    int si = i, sj = j;
                    while (i < a.Length && char.IsAsciiDigit(a[i])) i++;
                    while (j < b.Length && char.IsAsciiDigit(b[j])) j++;
                    var x = a[si..i].TrimStart('0');
                    var y = b[sj..j].TrimStart('0');
                    var byNumber = x.Length != y.Length ? x.Length.CompareTo(y.Length) : string.CompareOrdinal(x, y);
                    if (byNumber != 0) return byNumber;
                    continue;
                }
                var byChar = char.ToLowerInvariant(a[i]).CompareTo(char.ToLowerInvariant(b[j]));
                if (byChar != 0) return byChar;
                i++; j++;
            }
            return (a.Length - i).CompareTo(b.Length - j);
        }
    }
}

// A question

public sealed record SystemDesignQuestion
{
    [JsonRequired] public string Id { get; set; } = "";
    [JsonRequired] public string Title { get; set; } = "";
    public List<string>? KnownAs { get; set; }
    [JsonRequired] public string Track { get; set; } = "";
    [JsonRequired] public string Category { get; set; } = "";
    [JsonRequired] public SystemDesignDifficulty Difficulty { get; set; }
    [JsonRequired] public string Statement { get; set; } = "";
    /// The solution as the build publishes it: finished HTML, with its figures drawn and its numbers computed. Null
    /// for a question that has no solution yet.
    public SystemDesignChapterHTML? Chapter { get; set; }
    /// The solution written as a story, which the reader shows in place of the chapter. Null on a question written as a chapter
    /// (whose page then carries no story) or that has no solution yet.
    public SystemDesignStory? Story { get; set; }
    /// What Interview and Learn read; null for a question that has neither yet.
    public SystemDesignDossier? Dossier { get; set; }

    public static SystemDesignQuestion Decode(byte[] data) => DossierJson.Read<SystemDesignQuestion>(data);

    /// The minutes of a 45-minute HLD interview. Requirements take the intro and clarify steps, and the deep dive gets the most, which
    /// is where a system design interview is decided. Another kind of round has its own (`DesignRound.TimePlan`).
    public static TimePlan TimePlan => DesignRound.Hld.TimePlan;

    /// The question as the engine takes it: a dossier with nothing to run. A story question's comes from its written lesson,
    /// interview and practice (`SystemDesignStory.Dossier`). Null without either.
    public ProblemDossier? InterviewDossier(string? trackName = null)
    {
        if (Story is { HasRooms: true } story) return story.Dossier(this, trackName);
        if (Dossier is not { } d) return null;
        var steps = d.Approaches.Select(a => new SolutionStep(
            a.Id, a.Name, a.Idea, "", "", a.Strong == true, a.KeyInsight, commonBugs: a.CommonMistakes ?? [])).ToList();
        var mistakes = string.Join("\n", (d.CommonMistakes ?? []).Select(m => $"- {m}"));
        var notes = d.InterviewerNotes + (mistakes.Length == 0 ? "" : $"\n\nMistakes candidates often make:\n{mistakes}");
        var output = new ProblemDossier(
            Id, Title, Difficulty.CommonLevel, [], Statement, [], [],
            // The engine and the session store want a signature; nothing ever calls it.
            new Signature.Function(new FunctionSignature("design", [], new Core.ValueType.Void())),
            d.Clarifications, steps, d.WrongApproaches, d.Hints, [],
            d.FollowUps, DesignRound.Of(Track).TimePlan, d.Rubric, d.NeverReveal,
            d.Vocabulary ?? [], notes, "catalog");
        output.Teaching = d.Teaching;
        output.SafeWords = d.SafeWords;
        output.Design = new DesignNotes(
            RawEnum.Of(Difficulty), trackName ?? Track, d.ReferenceDesign ?? "", d.Scale, d.DeepDives, Track);
        return output;
    }
}

/// A system design question's `dossier.yaml`, as the build publishes it.
public sealed record SystemDesignDossier
{
    public sealed record Approach
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Name { get; set; } = "";
        [JsonRequired] public string Idea { get; set; } = "";
        [JsonRequired] public string KeyInsight { get; set; } = "";
        public bool? Strong { get; set; }
        public List<string>? CommonMistakes { get; set; }
    }

    [JsonRequired] public List<string> Scale { get; set; } = [];
    [JsonRequired] public List<Clarification> Clarifications { get; set; } = [];
    [JsonRequired] public List<Approach> Approaches { get; set; } = [];
    [JsonRequired] public List<WrongApproach> WrongApproaches { get; set; } = [];
    [JsonRequired] public List<Hint> Hints { get; set; } = [];
    [JsonRequired] public List<FollowUp> DeepDives { get; set; } = [];
    [JsonRequired] public List<FollowUp> FollowUps { get; set; } = [];
    [JsonRequired] public List<RubricItem> Rubric { get; set; } = [];
    [JsonRequired] public List<string> NeverReveal { get; set; } = [];
    [JsonRequired] public string InterviewerNotes { get; set; } = "";
    public TeachingNotes? Teaching { get; set; }
    public List<SafeWord>? SafeWords { get; set; }
    public string? ReferenceDesign { get; set; }
    public List<string>? CommonMistakes { get; set; }
    public List<string>? Vocabulary { get; set; }
}

/// A solution's five steps, each finished HTML, shown one at a time or all together.
public sealed record SystemDesignChapterHTML
{
    public sealed record Step
    {
        [JsonRequired, JsonPropertyName("step")] public int StepNumber { get; set; }
        [JsonRequired] public string Title { get; set; } = "";
        [JsonRequired] public string Minutes { get; set; } = "";
        [JsonRequired] public string Html { get; set; } = "";
        [JsonIgnore] public int Id => StepNumber;

        public Step(int step, string title, string minutes, string html)
        {
            StepNumber = step; Title = title; Minutes = minutes; Html = html;
        }

        [JsonConstructor] internal Step() { }
    }

    [JsonRequired] public List<Step> Steps { get; set; } = [];

    public SystemDesignChapterHTML(List<Step> steps) { Steps = steps; }

    [JsonConstructor] internal SystemDesignChapterHTML() { }
}

// MARK: - Reading the files

public sealed partial class ProblemLibrary
{
    /// The listing and tracks, from the first catalog directory that has `system-design.json`.
    public SystemDesignIndex? SystemDesignIndex()
    {
        foreach (var directory in CatalogDirectories)
        {
            try
            {
                return DossierJson.Read<SystemDesignIndex>(File.ReadAllBytes(Path.Combine(directory, "system-design.json")));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
            {
            }
        }
        return null;
    }

    /// Whether a catalog file on this machine holds a system design question. Its `domain` is found by a scan that stops there, near
    /// the top: parsing the whole file for it was a whole extra parse of every question opened.
    internal bool IsSystemDesignFile(string file)
    {
        try
        {
            var data = File.ReadAllBytes(file);
            if (OpenGrind.Dossier.CatalogQuestion.ValueRange(["domain"], data) is not { } domain) return false;
            return data.AsSpan(domain).SequenceEqual("\"system-design\""u8);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// One question as published. `NotDownloaded` when it is listed but its file isn't on disk.
    public SystemDesignQuestion SystemDesignQuestion(string id)
    {
        if (!DossierInvariants.IsSlug(id)) throw new ProblemLibraryError.InvalidID(id);
        if (CatalogFile(id) is not { } file)
        {
            var listed = SystemDesignIndex()?.Questions.Any(q => q.Id == id) ?? false;
            throw listed ? new ProblemLibraryError.NotDownloaded(id) : new ProblemLibraryError.NotFound(id);
        }
        try
        {
            return DossierJson.Read<SystemDesignQuestion>(File.ReadAllBytes(file));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new ProblemLibraryError.Unreadable(Path.GetFileName(file), e.Message);
        }
    }
}
