// Ported in part: every row and key of the box, and the catalog's three groups. Missing: "Your stories" and your own lists (stories and
// progress aren't read on Windows yet) and the monitor that catches keys typed before the field is live (the field takes the keyboard when
// the box is drawn, on the same turn).
using System.Globalization;
using System.Text;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One row of the search box.
public sealed record SearchHit(
    string Id, SearchHit.KindType Kind, SearchHit.TargetType Target, string Title, string? KnownAs = null, string? Detail = null,
    Difficulty? Difficulty = null, bool CanPractice = false)
{
    public enum KindType
    {
        Company, List, Question, Story, More,
    }

    public abstract record TargetType
    {
        public sealed record Question(string Id) : TargetType;
        public sealed record List(string Id) : TargetType;
        public sealed record Company(string Id) : TargetType;
        /// The rest of a group, by the group's title: a row of the box that opens no page.
        public sealed record More(string Group) : TargetType;
    }
}

public static class SearchHitKindExtensions
{
    extension(SearchHit.KindType kind)
    {
        public string SystemImage => kind switch
        {
            SearchHit.KindType.More => "ellipsis",
            SearchHit.KindType.Company => "building.2",
            SearchHit.KindType.List => "square.stack.3d.up",
            SearchHit.KindType.Question => "doc.text",
            _ => "text.bubble",
        };
    }
}

public sealed record SearchGroup(string Title, List<SearchHit> Hits)
{
    public string Id => Title;
}

/// The places opened last, newest first, kept between launches. Only pages you can open again by name are kept.
public sealed record RecentPlaces
{
    public const int Limit = 8;

    public List<SearchHit.TargetType> Targets { get; private set; } = [];

    public RecentPlaces() { }

    public RecentPlaces(List<SearchHit.TargetType> targets) => Targets = targets;

    public RecentPlaces(IEnumerable<string> stored)
    {
        foreach (var line in stored)
        {
            var parts = line.Split(':', 2);
            if (parts.Length != 2) continue;
            SearchHit.TargetType? target = parts[0] switch
            {
                "q" => new SearchHit.TargetType.Question(parts[1]),
                "l" => new SearchHit.TargetType.List(parts[1]),
                "c" => new SearchHit.TargetType.Company(parts[1]),
                _ => null,
            };
            if (target is not null) Targets.Add(target);
        }
    }

    public List<string> Stored => [.. Targets.Select(t => t switch
    {
        SearchHit.TargetType.Question q => $"q:{q.Id}",
        SearchHit.TargetType.List l => $"l:{l.Id}",
        SearchHit.TargetType.Company c => $"c:{c.Id}",
        _ => null,
    }).OfType<string>()];

    public void Note(SearchHit.TargetType target)
    {
        Targets = [.. Targets.Where(t => t != target)];
        Targets.Insert(0, target);
        if (Targets.Count > Limit) Targets.RemoveRange(Limit, Targets.Count - Limit);
    }
}

#if !OG_PURE
public sealed partial class AppModel
{
    /// The place a page is, for the search box's recent places.
    public static SearchHit.TargetType? SearchTarget(Route route) => route switch
    {
        Route.Question q => new SearchHit.TargetType.Question(q.Id),
        Route.SystemDesignQuestion q => new SearchHit.TargetType.Question(q.Id),
        Route.Story s => new SearchHit.TargetType.Question(s.Id),
        Route.List l => new SearchHit.TargetType.List(l.Id),
        Route.Company c => new SearchHit.TargetType.Company(c.Id),
        _ => null,
    };
}

#endif

/// What a key does while the search box is open.
public abstract record SearchKey
{
    public sealed record Up : SearchKey;
    public sealed record Down : SearchKey;
    public sealed record Open : SearchKey;
    public sealed record Practice : SearchKey;
    public sealed record Close : SearchKey;
    /// A command of the app's own (Ctrl+N, Ctrl+[): the box closes and the command goes on.
    public sealed record Leave : SearchKey;
    /// The field's, or the box's own toggle: nothing to do here.
    public sealed record Nothing : SearchKey;

    /// `key` is the virtual key's name: "Up", "Down", "Enter", "Escape", "Left", "Right", "Back", "Delete", or the letter.
    public static SearchKey Of(string key, bool control)
    {
        switch (key)
        {
            case "Up": return new Up();
            case "Down": return new Down();
            case "Enter": return control ? new Practice() : new Open();
            case "Escape": return new Close();
            // Ctrl+Left, Ctrl+Right, Ctrl+Backspace, Ctrl+Delete move or clear within the line: the field's.
            case "Left": case "Right": case "Back": case "Delete": return new Nothing();
            // Windows reports a modifier as a key of its own: Ctrl on its way to Ctrl+Enter is no command yet.
            case "Control": case "LeftControl": case "RightControl": case "Shift": case "LeftShift": case "RightShift":
            case "Menu": case "LeftMenu": case "RightMenu": case "LeftWindows": case "RightWindows": return new Nothing();
            default:
                if (!control) return new Nothing();
                // Ctrl+K is the box's own; the others are the field's editing keys.
                return key.ToLowerInvariant() is "a" or "c" or "v" or "x" or "z" or "k" ? new Nothing() : new Leave();
        }
    }
}

#if !OG_PURE
/// The search box's text and results. Every keystroke asks the catalog off the UI thread, the newest question wins, and the rows on screen
/// stay until its answer is in, so typing is never held up and the list doesn't flicker.
public sealed class SearchBoxModel : Observable
{
    public const int Companies = 3;
    public const int Lists = 3;
    public const int Questions = 6;
    public const int Stories = 3;
    /// A group opened with See all has no limit of its own: more than the catalog holds, and the rows are built as they scroll in.
    public const int ExpandedLimit = 1 << 24;

    private string text = "";
    public string Text
    {
        get => text;
        set
        {
            if (text == value) return;
            text = value;
            Changed(nameof(Text));
            expanded = [];
            Search();
        }
    }

    private List<SearchGroup> groups = [];
    public List<SearchGroup> Groups { get => groups; private set => Set(ref groups, value); }
    public string? SelectedID { get; private set; }
    /// Rises when the selected row should be brought into sight: keys and new results do, the pointer doesn't.
    public int Reveals { get; private set; }
    private HashSet<string> expanded = [];
    /// The groups opened with See all, until the words change.
    public IReadOnlySet<string> Expanded => expanded;
    private bool isEmptyResult;
    /// Nothing matched the words on screen.
    public bool IsEmptyResult { get => isEmptyResult; private set => Set(ref isEmptyResult, value); }

    private readonly AppModel? app;
    private readonly Dictionary<string, string> categoryNames;
    private int asked;
    private (double X, double Y)? pointerSeen;
    /// The group just opened, and how many of its rows were showing: the selection goes to the first new one.
    private (string Group, int Shown)? justExpanded;
    private bool fieldIsLive;

    public SearchBoxModel(AppModel app)
    {
        this.app = app;
        categoryNames = app.ShownCategories.GroupBy(c => c.Id).ToDictionary(g => g.Key, g => g.First().Name);
        ShowRecent();
    }

    /// Typing before the field is live lands in the text; true when it did.
    public bool TypeBeforeFieldIsLive(string characters, string key)
    {
        if (fieldIsLive) return false;
        if (key == "Back")
        {
            if (Text.Length > 0) Text = Text[..^1];
            return true;
        }
        // Return, Escape, the arrows and the function keys have no letters of their own (control codes).
        var typed = new string([.. characters.Where(c => c >= 0x20 && c != 0x7F)]);
        if (typed.Length == 0) return false;
        Text += typed;
        return true;
    }

    /// The field has the keyboard: what it holds is its own from here.
    public void FieldIsNowLive() => fieldIsLive = true;

    public string Query => Text.Trim();
    public List<SearchHit> Hits => [.. Groups.SelectMany(g => g.Hits)];
    /// Whether there is a row for the arrow keys to move through.
    public bool CanMove => Groups.Count > 0;
    /// Words that found nothing leave the footer with nothing to say.
    public bool ShowsFooter => Query.Length == 0 || CanMove;
    public SearchHit? Selected => Hits.FirstOrDefault(h => h.Id == SelectedID) ?? Hits.FirstOrDefault();

    public void Move(int step)
    {
        var all = Hits;
        if (all.Count == 0) return;
        var index = SelectedID is { } id ? Math.Max(0, all.FindIndex(h => h.Id == id)) : 0;
        SelectedID = all[Math.Max(0, Math.Min(all.Count - 1, index + step))].Id;
        Reveals += 1;
        Changed(nameof(SelectedID));
    }

    /// The pointer moved over a row. A list scrolled by the keys under a still pointer reports it too, and that must not take the selection.
    public void PointerMoved((double X, double Y) location, string id)
    {
        var seen = pointerSeen;
        pointerSeen = location;
        if (seen is not { } before || before == location) return;
        Select(id);
    }

    public void Select(string id)
    {
        if (Hits.Any(h => h.Id == id)) { SelectedID = id; Changed(nameof(SelectedID)); }
    }

    /// See all: the group's other rows, in place.
    public void Expand(string group)
    {
        if (expanded.Contains(group)) return;
        expanded = [.. expanded, group];
        justExpanded = (group, Groups.FirstOrDefault(g => g.Title == group) is { } open ? open.Hits.Count - 1 : 0);
        Search();
    }

    private int Limit(string group, int shown) => expanded.Contains(group) ? ExpandedLimit : shown;

    private async void Search()
    {
        asked += 1;
        var turn = asked;
        var query = Query;
        if (query.Length == 0) { ShowRecent(); return; }
        var repo = app?.Repo;
        // One more than is shown, to know whether there is more.
        int companies = Limit("Companies", Companies) + 1, lists = Limit("Lists", Lists) + 1, questions = Limit("Questions", Questions) + 1;
        CatalogRepository.QuickSearch? found;
        try { found = await Task.Run(() => repo?.Quick(query, companies, lists, questions)); } catch { found = null; }
        Show(found ?? new CatalogRepository.QuickSearch(), query, turn);
    }

    private void Show(CatalogRepository.QuickSearch found, string query, int turn)
    {
        if (turn != asked) return;
        var result = new List<SearchGroup>();
        void Add(string title, List<SearchHit> hits, int shows)
        {
            if (hits.Count == 0) return;
            var limit = Limit(title, shows);
            var shown = hits.Take(limit).ToList();
            if (hits.Count > limit && !expanded.Contains(title)) shown.Add(SeeAll(title));
            result.Add(new SearchGroup(title, shown));
        }
        Add("Companies", [.. found.Companies.Select(Company)], Companies);
        Add("Lists", ListHits(found.Lists), Lists);
        Add("Questions", [.. found.Questions.Select(q => Question(q, query))], Questions);
        Groups = result;
        IsEmptyResult = result.Count == 0;
        if (justExpanded is { } opened && result.FirstOrDefault(g => g.Title == opened.Group) is { } group && opened.Shown >= 0 && opened.Shown < group.Hits.Count)
        {
            SelectedID = group.Hits[opened.Shown].Id;
        }
        else
        {
            SelectedID = result.FirstOrDefault()?.Hits.FirstOrDefault()?.Id;
        }
        justExpanded = null;
        Reveals += 1;
        Changed(nameof(SelectedID));
    }

    /// The last row of a group with more to show. It moves and opens like any row.
    public static SearchHit SeeAll(string group) =>
        new($"more-{group}", SearchHit.KindType.More, new SearchHit.TargetType.More(group), "See all");

    private void ShowRecent()
    {
        var hits = app?.RecentHits() ?? [];
        Groups = hits.Count == 0 ? [] : [new SearchGroup("Recent", hits)];
        IsEmptyResult = false;
        SelectedID = hits.FirstOrDefault()?.Id;
        Reveals += 1;
        Changed(nameof(SelectedID));
    }

    // Rows

    private static SearchHit Company(CatalogRepository.CompanyRow row) =>
        new($"company-{row.Id}", SearchHit.KindType.Company, new SearchHit.TargetType.Company(row.Id), row.Name,
            Detail: row.Questions > 0 ? Format.Count(row.Questions, "question") : null);

    /// The catalog's lists. (Yours come first on the Mac; yours aren't read on Windows yet.)
    private List<SearchHit> ListHits(List<CatalogRepository.QuickSearch.ListHit> catalog) =>
        [.. catalog.Select(list => new SearchHit($"list-{list.Id}", SearchHit.KindType.List, new SearchHit.TargetType.List(list.Id), list.Name,
            Detail: Format.Count(list.Questions, "question"), CanPractice: list.Id != app?.Progress.Goal?.List))];

    private SearchHit Question(CatalogRepository.QuickSearch.Question found, string query)
    {
        var row = found.Row;
        var opensAPage = row.Domain is "behavioural" or "fundamentals";
        return new SearchHit(
            $"question-{row.Id}", SearchHit.KindType.Question, new SearchHit.TargetType.Question(row.Id), row.Title,
            KnownAs: MatchingName(found.KnownAs, row.Title, query), Detail: categoryNames.GetValueOrDefault(row.Category),
            Difficulty: opensAPage ? null : row.Difficulty, CanPractice: !opensAPage && row.Modes.Contains(SessionKind.Practice));
    }

    // Words

    /// Your lists named by the words, by the same rule as the catalog's: the closest names first, and a match inside a word is no match.
    public static List<CatalogLists.List> YourLists(List<CatalogLists.List> lists, string query) =>
        CatalogRepository.ClosestNamesFirst(lists, Words(query), l => l.Name);

    public static List<string> Words(string text) => CatalogRepository.SearchWords(text);

    /// The name to show beside a title that doesn't hold what was typed.
    public static string? MatchingName(List<string> names, string title, string query)
    {
        var words = Words(query);
        bool Holds(string name) => words.Any(w => CatalogRepository.NameMatchOf(name, [w]) is not null);
        if (words.Count == 0 || Holds(title)) return null;
        return names.FirstOrDefault(Holds);
    }

    /// Where the typed words start a word in `text`, each word's first such place, as (start, length) in `text`. A word found only inside a
    /// longer one is not marked: a row can be found by its summary while its title holds the letters in the middle of something else.
    public static List<(int Start, int Length)> Marks(string text, string query)
    {
        var (folded, origin) = Fold(text);
        var ranges = new List<(int Start, int Length)>();
        foreach (var word in Words(query))
        {
            var needle = Fold(word).Folded;
            if (needle.Length == 0) continue;
            var from = 0;
            while (from < folded.Length && folded.IndexOf(needle, from, StringComparison.Ordinal) is var at and >= 0)
            {
                var start = origin[at];
                var end = at + needle.Length < origin.Count ? origin[at + needle.Length] : text.Length;
                var found = (Start: start, Length: end - start);
                var before = start == 0 ? (char?)null : text[start - 1];
                if (before is not { } c || !char.IsLetterOrDigit(c))
                {
                    if (!ranges.Any(r => r.Start < found.Start + found.Length && found.Start < r.Start + r.Length)) ranges.Add(found);
                    break;
                }
                from = at + needle.Length;
            }
        }
        return [.. ranges.OrderBy(r => r.Start)];
    }

    /// Case and accents folded, with where each folded character came from in the original.
    private static (string Folded, List<int> Origin) Fold(string text)
    {
        var folded = new StringBuilder(text.Length);
        var origin = new List<int>(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            var piece = text[i].ToString().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            foreach (var c in piece)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                folded.Append(c);
                origin.Add(i);
            }
        }
        return (folded.ToString(), origin);
    }
}
#endif
