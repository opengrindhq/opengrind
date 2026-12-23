using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What a list's page decides by rule, apart from drawing: which rows show and what the page says about the list. Pure, so it is tested
/// without a window.
public sealed partial class ListDetailView
{
    /// Only a list with a row that shows a difficulty offers to narrow by one. A story or a card has none.
    public static bool ShowsDifficulty(IEnumerable<WorkKind?> kinds) => kinds.Any(RowShowsDifficulty);

    public static bool RowShowsDifficulty(WorkKind? kind) => kind is not null && kind != WorkKind.Behavioural && kind != WorkKind.Fundamentals;

    /// With a difficulty chosen, only rows that show it stay: a story or a card has none, and page after page of them would not be "Hard".
    public static bool Meets(Difficulty? wanted, WorkKind? kind, Func<Difficulty?> difficulty) => wanted is null || (RowShowsDifficulty(kind) && difficulty() == wanted);

    /// The line under a curated list's name: what the home file says about it, else its card's words, else the catalog's.
    public static string About(HomeFile.ListWords? words, string description)
    {
        var line = words?.About ?? words?.Card ?? description;
        return line.Length == 0 || ".!?".Contains(line[^1]) ? line : line + ".";
    }

    /// "4 of 10 done", or just how many there are while none is.
    public static string SectionCount(int done, int total) => done == 0 ? $"{total:N0}" : $"{done:N0} of {total:N0} done";

    public const string EmptyCatalogListNote = "Pick another from Lists, or browse every question in Explore.";
}
