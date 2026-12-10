using Avalonia.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the right-click menu on an Explore row offers.
public sealed partial class ExploreModel
{
    public ContextMenu? MenuFor(CatalogRepository.ExploreRow row)
    {
        if (app is null) return null;
        var menu = new ContextMenu();
        foreach (var item in QuestionContextMenu.Items(app.QuestionMenu(row.Id, CatalogEntry.Of(row), () => Open(row, toggles: false))))
            menu.Items.Add(item);
        return menu;
    }
}
