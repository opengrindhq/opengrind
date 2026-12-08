// Ported in part: the filters and their rules. Missing: the evidence filters (`askedWithin`, `countWindow`, `matchesEvidence` and the
// "asked in the last" words of `randomScope`: no EvidenceWindow or QuestionEvidence on Windows yet) and `LibraryDefaults`' user defaults keys
// (the show-topics and sidebar choices are in `LocalDefaults`).
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Explore's filters and sort: difficulty, how recently a question was asked, company, topic, your status, list, search. A value type so the
/// rules are unit-tested.
public sealed record LibraryFilters
{
    public enum StatusFilter { Any, NotStarted, Attempted, Solved }

    /// Which rooms a question must have. Practice is on every question, so it has no option here.
    public enum ModeFilter { Any, Learn, Interview, Both }

    public enum Sort { LastAsked, TimesAsked, Difficulty, Title }

    public HashSet<Difficulty> Difficulties { get; init; } = [];
    /// `dsa` or `sql` (the catalog's `domain`); null is both.
    public string? Domain { get; init; }
    public string? Company { get; init; }
    /// A topic group id ("graphs").
    public string? Topic { get; init; }
    public StatusFilter Status { get; init; } = StatusFilter.Any;
    public ModeFilter Modes { get; init; } = ModeFilter.Any;
    public string? List { get; init; }
    public string Search { get; init; } = "";
    public Sort SortBy { get; init; } = Sort.LastAsked;

    public bool IsFiltering =>
        Difficulties.Count > 0 || Domain is not null || Company is not null || Topic is not null || Status != StatusFilter.Any || Modes != ModeFilter.Any || List is not null || Search.Length > 0;

    /// The part `ProblemCatalog.entries(matching:)` applies; the rest needs evidence and progress.
    public ProblemFilter ProblemFilterOf => new(Difficulties, Search);

    /// The random interview's description of what it picks from, e.g. "Medium or Hard, asked at Google". Search text is left out: it is visible in
    /// the field.
    public string RandomScope(Func<string, string> companyName)
    {
        var parts = new List<string>();
        var chosen = Enum.GetValues<Difficulty>().Where(Difficulties.Contains).ToList();
        if (chosen.Count > 0 && chosen.Count < Enum.GetValues<Difficulty>().Length)
        {
            var names = chosen.Select(Format.DifficultyWord).ToList();
            parts.Add(names.Count == 1 ? names[0] : string.Join(", ", names.Take(names.Count - 1)) + " or " + names[^1]);
        }
        if (Company is { } company) parts.Add($"asked at {companyName(company)}");
        switch (Status)
        {
            case StatusFilter.NotStarted: parts.Add("not started"); break;
            case StatusFilter.Attempted: parts.Add("tried"); break;
            case StatusFilter.Solved: parts.Add("done before"); break;
        }
        return parts.Count == 0 ? "Any question" : string.Join(", ", parts);
    }
}

public static class LibraryFilterWords
{
    extension(LibraryFilters.StatusFilter filter)
    {
        public string Title => filter switch
        {
            LibraryFilters.StatusFilter.Any => "Any status",
            LibraryFilters.StatusFilter.NotStarted => "Not started",
            LibraryFilters.StatusFilter.Attempted => "Tried",
            _ => "Solved",
        };

        public bool Matches(QuestionStatus status) => filter switch
        {
            LibraryFilters.StatusFilter.Any => true,
            LibraryFilters.StatusFilter.NotStarted => status == QuestionStatus.None,
            LibraryFilters.StatusFilter.Attempted => status == QuestionStatus.Attempted,
            _ => status.IsSolved,
        };
    }

    extension(LibraryFilters.ModeFilter filter)
    {
        public string Title => filter switch
        {
            LibraryFilters.ModeFilter.Any => "Any mode",
            LibraryFilters.ModeFilter.Learn => "Has Learn",
            LibraryFilters.ModeFilter.Interview => "Has Interview",
            _ => "Has Learn and Interview",
        };

        public bool Matches(CatalogEntry entry) => filter switch
        {
            LibraryFilters.ModeFilter.Any => true,
            LibraryFilters.ModeFilter.Learn => entry.Supports(SessionKind.Learn),
            LibraryFilters.ModeFilter.Interview => entry.Supports(SessionKind.Interview),
            _ => entry.Supports(SessionKind.Learn) && entry.Supports(SessionKind.Interview),
        };
    }

    extension(LibraryFilters.Sort sort)
    {
        public string Title => sort switch
        {
            LibraryFilters.Sort.LastAsked => "Last asked",
            LibraryFilters.Sort.TimesAsked => "Times asked",
            LibraryFilters.Sort.Difficulty => "Difficulty",
            _ => "Title",
        };
    }
}
