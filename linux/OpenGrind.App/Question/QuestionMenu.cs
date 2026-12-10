using Avalonia.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One thing the right-click menu on a question offers. The rules are written once; every list's rows draw them.
public abstract record QuestionMenuItem
{
    public sealed record Command(string Name, Action Run, bool Checked = false, bool Enabled = true, bool Destructive = false) : QuestionMenuItem
    {
        public override string? Title => Name;
    }

    public sealed record Submenu(string Name, List<QuestionMenuItem> Items) : QuestionMenuItem
    {
        public override string? Title => Name;
    }

    public sealed record Separator : QuestionMenuItem;

    public virtual string? Title => null;
}

public sealed partial class AppModel
{
    /// Only what can be done for that question. `beforeSession` runs before a session starts, so a row can say which list it is worked
    /// from. `onRemove` is how a list of yours takes the question out.
    public List<QuestionMenuItem> QuestionMenu(string id, CatalogEntry entry, Action open, Action? beforeSession = null, Action? onRemove = null)
    {
        var items = new List<QuestionMenuItem> { new QuestionMenuItem.Command("Open", open) };
        var work = WorkKindOf(id);

        List<(string, SessionKind)> sessions = work is WorkKind.Fundamentals or WorkKind.Behavioural
            ? []
            : [("Learn", SessionKind.Learn), ("Practice", SessionKind.Practice), ("Interview", SessionKind.Interview)];
        var offered = sessions.Where(s => entry.Supports(s.Item2)).ToList();
        if (offered.Count > 0)
        {
            items.Add(new QuestionMenuItem.Separator());
            foreach (var (title, kind) in offered)
            {
                items.Add(new QuestionMenuItem.Command(title, () =>
                {
                    beforeSession?.Invoke();
                    StartSession(id, kind);
                }, Enabled: CanStartSomethingNew));
            }
        }

        var marks = entry.IsPlayable && work is WorkKind.Coding or WorkKind.Sql;
        var lists = !ProgressIsReadOnly;
        if (marks || lists) items.Add(new QuestionMenuItem.Separator());
        if (marks)
        {
            var statuses = new[] { QuestionStatus.None, QuestionStatus.Attempted, QuestionStatus.SolvedWithHelp, QuestionStatus.Solved }
                .Select(status => (QuestionMenuItem)new QuestionMenuItem.Command(status.Title, () => SetMark(status, id), Checked: HasMark(id) && Status(id) == status))
                .ToList();
            if (HasMark(id))
            {
                statuses.Add(new QuestionMenuItem.Separator());
                statuses.Add(new QuestionMenuItem.Command("Clear my mark", () => SetMark(null, id)));
            }
            items.Add(new QuestionMenuItem.Submenu("Mark as", statuses));
        }
        if (lists)
        {
            var mine = MyLists.Select(list =>
            {
                var has = list.AllItems.Any(i => i.Id == id);
                return (QuestionMenuItem)new QuestionMenuItem.Command(list.Name, () => AddToMyList(list.Id, id), Checked: has, Enabled: !has);
            }).ToList();
            if (mine.Count > 0) mine.Add(new QuestionMenuItem.Separator());
            mine.Add(new QuestionMenuItem.Command("New list…", () => ListSheet = new ListSheet.NewList(id)));
            items.Add(new QuestionMenuItem.Submenu("Add to list", mine));
        }
        if (onRemove is not null)
        {
            items.Add(new QuestionMenuItem.Separator());
            items.Add(new QuestionMenuItem.Command("Remove from list", onRemove, Destructive: true));
        }
        return items;
    }
}

/// The right-click menu of a question in a row. Its items are only worked out when the menu opens, which matters on a list of hundreds of rows.
public static class QuestionContextMenu
{
    public static ContextMenu? Make(AppModel app, string id, Action open, Action? beforeSession = null, Action? onRemove = null)
    {
        if (app.Entry(id) is not { } entry) return null;
        var menu = new ContextMenu();
        menu.Opening += (_, _) =>
        {
            menu.Items.Clear();
            foreach (var item in Items(app.QuestionMenu(id, entry, open, beforeSession, onRemove))) menu.Items.Add(item);
        };
        return menu;
    }

    public static IEnumerable<Control> Items(List<QuestionMenuItem> items)
    {
        foreach (var item in items)
        {
            switch (item)
            {
                case QuestionMenuItem.Separator:
                    yield return new Separator();
                    break;
                case QuestionMenuItem.Submenu submenu:
                    var sub = new MenuItem { Header = submenu.Title };
                    foreach (var inner in Items(submenu.Items)) sub.Items.Add(inner);
                    yield return sub;
                    break;
                case QuestionMenuItem.Command action when action.Checked:
                    var checkedItem = new MenuItem
                    {
                        Header = action.Title,
                        Icon = Ui.Image("checkmark", 11, Palette.AccentText),
                        IsEnabled = action.Enabled,
                    };
                    checkedItem.Click += (_, _) => action.Run();
                    yield return checkedItem;
                    break;
                case QuestionMenuItem.Command action:
                    var plain = new MenuItem { Header = action.Title, IsEnabled = action.Enabled };
                    if (action.Destructive) plain.Foreground = Palette.Negative;
                    plain.Click += (_, _) => action.Run();
                    yield return plain;
                    break;
            }
        }
    }
}
