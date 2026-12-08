// Ported in part: a list's questions in order with their groups, how far along a list is, and the timed interview from a list. Missing: a
// company list's members (company lists aren't shown on Windows), `lastSolved` (it reads History), and `Rule.shape`.
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Helpers for Home, Lists and Companies: walking a list in order, what to do next, and the evidence lines those screens share.
public sealed partial class AppModel
{
    /// Every question of a list in order with its groups. Questions missing from the catalog are left out.
    public List<ListPlacement> Placements(ListView view)
    {
        var kinds = WorkKindsOfCatalog;
        var output = new List<ListPlacement>();
        void Walk(CatalogLists.Group group, List<string> trail)
        {
            trail = [.. trail, group.Name];
            foreach (var item in group.Items ?? []) if (kinds.ContainsKey(item.Id)) output.Add(new ListPlacement(item, trail));
            foreach (var child in group.Groups ?? []) Walk(child, trail);
        }
        foreach (var item in view.List.Items ?? []) if (kinds.ContainsKey(item.Id)) output.Add(new ListPlacement(item, []));
        foreach (var group in view.List.Groups ?? []) Walk(group, []);
        return output;
    }

    /// Done and total over the questions the catalog has (a list may name one it doesn't yet).
    public (int Solved, int Total) CatalogProgress(ListView view, CatalogLists.Tier? tier = null)
    {
        var tally = Tally(view, tier);
        return (tally.Done, tally.Total);
    }

    /// A timed interview on an unsolved question from the list, picked at random. The pick opens on its setup, so it isn't hidden: the screens
    /// say so.
    public void StartAssessment(List<string> from) => StartRandomInterview(AssessmentPool(from));

    /// The questions on show that can be the interview: unsolved, and able to be one.
    public List<string> AssessmentPool(IEnumerable<string> shown) => [.. shown.Where(id => !Status(id).IsSolved && CanBeInterview(id))];
}
