using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What a list's page decides by rule, apart from drawing: which rows show, when Next is held, what an empty list says. Pure, so it is tested
/// without a window.
public sealed partial class ListDetailView
{
    /// The rows the filters leave, in the order the page shows them: those outside any section, then section by section.
    public static List<ListPlacement> ShownRows(ListOutline.Node tree, Func<ListPlacement, bool> isVisible)
    {
        static List<ListPlacement> Ordered(ListOutline.Node node) => [.. node.Items, .. node.Children.SelectMany(Ordered)];
        return [.. Ordered(tree).Where(isVisible)];
    }

    /// Only a list with a row that shows a difficulty offers to narrow by one. A story or a card has none.
    public static bool ShowsDifficulty(IEnumerable<WorkKind?> kinds) => kinds.Any(RowShowsDifficulty);

    public static bool RowShowsDifficulty(WorkKind? kind) => kind is not null && kind != WorkKind.Behavioural && kind != WorkKind.Fundamentals;

    /// With a difficulty chosen, only rows that show it stay: a story or a card has none, and page after page of them would not be "Hard".
    public static bool Meets(Difficulty? wanted, WorkKind? kind, Func<Difficulty?> difficulty) => wanted is null || (RowShowsDifficulty(kind) && difficulty() == wanted);

    /// More questions can mean a new next question to open around. Taking one out doesn't: the section under the pointer stays open.
    public static bool HoldsNextAgain(int questionsWere, int questionsAre) => questionsAre > questionsWere;

    /// With Hide done on, finishing a section's last question takes the section away. The next question is then somewhere else.
    public static bool HoldIsStale(HashSet<string> held, IEnumerable<string> showing) => !held.IsSubsetOf(showing);

    public const string EmptyCatalogListNote = "Pick another from Lists, or browse every question in Explore.";
}
