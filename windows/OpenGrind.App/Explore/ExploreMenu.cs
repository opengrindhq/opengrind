// Ported in full. The Mac's ActionItem and submenu helpers are AppKit's: WinUI's MenuFlyoutItem and MenuFlyoutSubItem are those, and
// `QuestionContextMenu.Items` draws a question's menu items as they do.
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the right-click menu on an Explore row offers.
public sealed partial class ExploreModel
{
    public MenuFlyout? MenuFor(CatalogRepository.ExploreRow row)
    {
        if (app is null) return null;
        var menu = new MenuFlyout();
        foreach (var item in QuestionContextMenu.Items(app.QuestionMenu(row.Id, CatalogEntry.Of(row), () => Open(row, toggles: false)))) menu.Items.Add(item);
        return menu;
    }
}
