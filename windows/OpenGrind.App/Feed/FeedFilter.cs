using System.Globalization;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What narrows the feed: your companies (the goal's and the pinned ones), all of them or the posts you saved; then the kind of round and the
/// level.
public sealed record FeedFilter
{
    public enum ScopeKind { Yours, All, Saved }

    public static readonly ScopeKind[] Scopes = [ScopeKind.Yours, ScopeKind.All, ScopeKind.Saved];

    /// A kind of round, by the categories it was about.
    public enum KindType { Coding, SystemDesign, Behavioural }

    public static readonly KindType[] Kinds = [KindType.Coding, KindType.SystemDesign, KindType.Behavioural];

    public ScopeKind Scope { get; init; }
    public KindType? Kind { get; init; }
    public string? Level { get; init; }

    public bool IsFiltered => Kind is not null || Level is not null;

    /// `saved` is passed whole, not picked out of `feed`: the feed holds only the newest few hundred posts, and a saved one can be older.
    public List<Experience> InScope(List<Experience> feed, HashSet<string> yours, List<Experience>? saved = null) => Scope switch
    {
        ScopeKind.All => feed,
        ScopeKind.Yours => [.. feed.Where(p => yours.Contains(p.Company))],
        _ => saved ?? [],
    };

    public List<Experience> Posts(List<Experience> feed, HashSet<string> yours, List<Experience>? saved = null) =>
        [.. InScope(feed, yours, saved).Where(post => (Kind is not { } kind || kind.Matches(post)) && (Level is null || LevelOf(post) == Level))];

    /// A post's level as the level menu lists it.
    public static string? LevelOf(Experience post) => post.Level?.Trim(' ', '\t') is { Length: > 0 } level ? level : null;

    /// The levels the posts have, for the level menu: the most common first.
    public static List<string> Levels(List<Experience> posts)
    {
        var counts = new Dictionary<string, int>();
        foreach (var post in posts) if (LevelOf(post) is { } level) counts[level] = counts.GetValueOrDefault(level) + 1;
        return [.. counts.OrderByDescending(c => c.Value).ThenBy(c => c.Key, StringComparer.Ordinal).Select(c => c.Key)];
    }

    /// A level no post in view has can't be picked from the menu, so it can't stay chosen once the view narrows.
    public FeedFilter KeepOnlyWhatIsIn(List<Experience> posts) =>
        Level is { } chosen && !posts.Any(p => LevelOf(p) == chosen) ? this with { Level = null } : this;

    // Grouping

    public sealed record Group(string Title, List<Experience> Posts);

    /// The posts, newest first, under "This week", "Last week", then their month ("November", or "November 2025" in another year). The weeks
    /// start on `firstDay` in `zone`: this PC's by default.
    public static List<Group> Groups(List<Experience> posts, DateTimeOffset? now = null, TimeZoneInfo? zone = null, DayOfWeek? firstDay = null)
    {
        var groups = new List<Group>();
        foreach (var post in posts.OrderByDescending(p => p.PostedAt))
        {
            var title = GroupTitle(post.PostedAt, now ?? DateTimeOffset.Now, zone ?? TimeZoneInfo.Local, firstDay ?? CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);
            if (groups.Count > 0 && groups[^1].Title == title) groups[^1].Posts.Add(post);
            else groups.Add(new Group(title, [post]));
        }
        return groups;
    }

    public static string GroupTitle(DateTimeOffset date, DateTimeOffset now, TimeZoneInfo zone, DayOfWeek firstDay)
    {
        var today = TimeZoneInfo.ConvertTime(now, zone);
        var back = ((int)today.DayOfWeek - (int)firstDay + 7) % 7;
        var weekStart = new DateTimeOffset(today.Year, today.Month, today.Day, 0, 0, 0, today.Offset).AddDays(-back);
        if (date >= weekStart) return "This week";
        if (date >= weekStart.AddDays(-7)) return "Last week";
        var local = TimeZoneInfo.ConvertTime(date, zone);
        var month = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(local.Month);
        return local.Year == today.Year ? month : $"{month} {local.Year}";
    }
}

public static class FeedScopeWords
{
    public static string Title(this FeedFilter.ScopeKind scope) => scope switch { FeedFilter.ScopeKind.Yours => "Your companies", FeedFilter.ScopeKind.All => "All", _ => "Saved" };
    public static string Raw(this FeedFilter.ScopeKind scope) => scope switch { FeedFilter.ScopeKind.Yours => "yours", FeedFilter.ScopeKind.All => "all", _ => "saved" };
    public static FeedFilter.ScopeKind? Parse(string? raw) => raw switch { "yours" => FeedFilter.ScopeKind.Yours, "all" => FeedFilter.ScopeKind.All, "saved" => FeedFilter.ScopeKind.Saved, _ => null };
}

public static class FeedKindWords
{
    public static string Title(this FeedFilter.KindType kind) => kind switch
    {
        FeedFilter.KindType.Coding => "Coding",
        FeedFilter.KindType.SystemDesign => "System design",
        _ => "Behavioural",
    };

    public static string Raw(this FeedFilter.KindType kind) => kind switch
    {
        FeedFilter.KindType.Coding => "coding",
        FeedFilter.KindType.SystemDesign => "system-design",
        _ => "behavioural",
    };

    public static FeedFilter.KindType? Parse(string? raw) => raw switch
    {
        "coding" => FeedFilter.KindType.Coding,
        "system-design" => FeedFilter.KindType.SystemDesign,
        "behavioural" => FeedFilter.KindType.Behavioural,
        _ => null,
    };

    /// Coding is every category that is written as code.
    public static HashSet<string> Categories(this FeedFilter.KindType kind) => kind switch
    {
        FeedFilter.KindType.Coding => ["dsa", "sql", "build", "debug-review"],
        FeedFilter.KindType.SystemDesign => ["system-design"],
        _ => ["behavioural"],
    };

    public static bool Matches(this FeedFilter.KindType kind, Experience post) =>
        post.Rounds.Any(r => r.RoundCategory is { } category && kind.Categories().Contains(category));
}

/// "3 of 12 posts", for a list a filter has narrowed. Nothing when every row is showing, since the sidebar has the count, or when none is, since
/// the empty state says so.
public static class FilteredCount
{
    public static string? Line(int shown, int total, string noun) =>
        shown > 0 && shown < total ? $"{shown:N0} of {total:N0} {noun}s" : null;
}
