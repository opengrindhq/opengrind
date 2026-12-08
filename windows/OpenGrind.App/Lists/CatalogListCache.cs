// Ported in full: the catalog's lists, read once per catalog.
using OpenGrind.Dossier;

namespace OpenGrind.App;

/// The catalog's lists as read for this catalog, read once when the catalog changes. Loop plans and company lists are left out: a
/// company's questions are on its page, and a published catalog may still hold them.
public sealed class CatalogListCache
{
    private int? revision;
    private Dictionary<string, ListView> byID = [];
    private List<ListView> shown = [];

    /// Whether a list is one every screen shows. Plans and company lists are not.
    public static bool IsShown(CatalogLists.Kind kind) => kind != CatalogLists.Kind.Plan && kind != CatalogLists.Kind.Company;

    /// The lists to show, in the catalog's order. `read` is called once per list and catalog.
    public List<ListView> Views(int revision, Func<List<CatalogLists.List>> heads, Func<CatalogLists.List, ListView?> read)
    {
        if (this.revision != revision)
        {
            this.revision = revision;
            byID = [];
            shown = [];
            foreach (var head in heads())
            {
                if (!IsShown(head.Kind) || read(head) is not { } view) continue;
                byID[head.Id] = view;
                shown.Add(view);
            }
        }
        return shown;
    }

    public ListView? View(string id, int revision) => this.revision == revision ? byID.GetValueOrDefault(id) : null;
}
