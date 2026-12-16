// Ported in part: every block of the rail. Missing: laying the blocks across a wide rail (PageMasonry isn't on Windows yet, so they stand
// in one column, as they do at the rail's own width), and pinned lists, companies and the goal, which rank lists first once progress is
// on Windows.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Beside the tabs: your status (and a mark you set by hand), the lists it's in and a way to add it to yours, the variants companies
/// asked, and related questions.
public sealed partial class QuestionSidePanel : UserControl
{
    private readonly AppModel app;
    private readonly CatalogEntry entry;
    /// What the status says, under its heading: filled again when a mark or History changes, with the menu above it left as it is.
    private readonly StackPanel statusRows = Ui.Column(8);

    public QuestionSidePanel(AppModel app, CatalogEntry entry, List<Sighting>? sightings)
    {
        this.app = app;
        this.entry = entry;
        var column = Ui.Column(32, StatusSection(), new QuestionListsSection(app, entry));
        var variants = Variants(sightings);
        if (variants.Count > 0) column.Children.Add(VariantsSection(variants));
        var related = Related();
        if (related.Count > 0) column.Children.Add(RelatedSection(related));
        Content = column;
        IsTabStop = false;
        Loaded += (_, _) => { app.PropertyChanged -= Changed; app.PropertyChanged += Changed; };
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.StatusRevision)) ShowStatus();
    }

    // Status

    private UIElement StatusSection()
    {
        ShowStatus();
        return Ui.Column(8, new RailHeading("Your status", entry.IsPlayable ? MarkMenu() : null), statusRows);
    }

    private void ShowStatus()
    {
        var status = app.Status(entry.Id);
        statusRows.Children.Clear();
        var title = Ui.Text(entry.IsPlayable ? status.Title : "Can't be practiced yet", 13, Palette.Label, FontWeights.SemiBold);
        title.VerticalAlignment = VerticalAlignment.Center;
        statusRows.Children.Add(Ui.Row(8, StatusGlyph.Make(status, !entry.IsPlayable), title));
        if (StatusDetail is { } detail)
        {
            var words = Ui.Text(detail, 11.5, Palette.Label3);
            words.TextWrapping = TextWrapping.Wrap;
            statusRows.Children.Add(words);
        }
    }

    /// "2 attempts · 3 days ago". With no attempts there is nothing more to say than the status, except that an unmarked question may have
    /// no write-up.
    private string? StatusDetail
    {
        get
        {
            var attempts = QuestionAttempts.Rows(app.History, entry.Id);
            if (attempts.FirstOrDefault() is { } last) return $"{attempts.Count} attempt{(attempts.Count == 1 ? "" : "s")} · {Ago.Day(last.Date)}";
            return entry.IsPlayable || app.HasMark(entry.Id) ? null : "No write-up yet.";
        }
    }

    private UIElement MarkMenu()
    {
        List<DropdownItem> Items()
        {
            var items = new[] { QuestionStatus.None, QuestionStatus.Attempted, QuestionStatus.SolvedWithHelp, QuestionStatus.Solved }
                .Select(s => new DropdownItem(s.ToString(), s.Title)).ToList();
            if (app.HasMark(entry.Id))
            {
                items.Add(new DropdownItem("clear", "Clear my mark", Group: "clear", Subtitle: "Back to what History says", SystemImage: "arrow.uturn.backward"));
            }
            return items;
        }
        var menu = new Dropdown("Mark as", Items, null, choice =>
            app.SetMark(Enum.TryParse<QuestionStatus>(choice as string, out var status) ? status : null, entry.Id),
            onOpen: null, listWidth: 200, filterable: false, face: new MenuFace("Mark"), chrome: false);
        menu.Help("Set your status by hand");
        return menu;
    }

    // Variants

    /// Distinct variants across every sighting, most asked first. None while the sightings load, and the section only shows with one, so
    /// it doesn't flash in and out.
    public static List<(string Text, int Count)> Variants(List<Sighting>? sightings)
    {
        var counts = new Dictionary<string, (string Text, int Count)>();
        foreach (var sighting in sightings ?? [])
        {
            if (sighting.Variant?.Trim() is not { Length: > 0 } raw) continue;
            var key = raw.ToLowerInvariant();
            var shown = counts.TryGetValue(key, out var found) ? found : (char.ToUpperInvariant(raw[0]) + raw[1..], 0);
            counts[key] = (shown.Item1, shown.Item2 + 1);
        }
        return [.. counts.Values.OrderByDescending(v => v.Count).ThenBy(v => v.Text, StringComparer.Ordinal)];
    }

    private static UIElement VariantsSection(List<(string Text, int Count)> variants)
    {
        var column = Ui.Column(8, new SectionLabel("Variants asked"));
        foreach (var variant in variants)
        {
            var words = Ui.Text(variant.Text, 12.5, Palette.Label);
            words.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(words);
        }
        return column;
    }

    // Related

    private List<(CatalogEntry Entry, string Relation)> Related() =>
        [.. entry.Related.Select(item => (app.Entry(item.Id), item.Relation.Replace("-", " "))).Where(p => p.Item1 is not null).Select(p => (p.Item1!, p.Item2))];

    private UIElement RelatedSection(List<(CatalogEntry Entry, string Relation)> related)
    {
        var column = Ui.Column(8, new SectionLabel("Related"));
        foreach (var item in related)
        {
            var title = Ui.Text(item.Entry.Title, 12.5, Palette.AccentText);
            var relation = Ui.Text(item.Relation, 11, Palette.Label3);
            column.Children.Add(new SideLink(() => app.OpenQuestion(item.Entry.Id), Ui.Column(1, title, relation)));
        }
        return column;
    }
}

/// A rail block's heading and its control, at the far end of an ordinary rail. A wide block doesn't take the control away from its heading.
public sealed partial class RailHeading : Grid
{
    public const double LongestGap = 160;

    public RailHeading(string title, UIElement? control)
    {
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MaxWidth = LongestGap, MinWidth = 8 });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var label = new SectionLabel(title) { VerticalAlignment = VerticalAlignment.Center };
        Children.Add(label);
        if (control is FrameworkElement c)
        {
            c.VerticalAlignment = VerticalAlignment.Center;
            SetColumn(c, 2);
            Children.Add(c);
        }
    }
}

/// How much of a long list shows before a button for the rest: `short`, but a row or two over that shows whole, since a button would take
/// the room of what it hides.
public static class ShortList
{
    public static int Count(int total, int @short) => total <= @short + 2 ? total : @short;
}

/// The lists a question is in, the ones that matter most first: the ones you pinned or work from and your own, then the lists of companies
/// you pinned, then the most specific. Of hand-made lists that is the shortest; of company lists, the company that asked this question
/// most, since a short list at a company nobody asks about says little. A question can be in thirty or more.
public static class QuestionListOrder
{
    /// How many show before "Show all".
    public const int ShortCount = 5;

    public static List<(ListView List, string? Group)> Ranked(List<(ListView List, string? Group)> lists, HashSet<string> first, HashSet<string> companies,
        Func<string, int> timesAsked)
    {
        string? Company(ListView list) => list.List.RuleValue?.Company ?? PlanCompany(list.Id);
        int Tier(ListView list)
        {
            if (first.Contains(list.Id) || list.IsMine) return 0;
            if (Company(list) is not { } company) return 2;
            return companies.Contains(company) ? 1 : 3;
        }
        int Asked(ListView list) => Company(list) is { } company ? timesAsked(company) : 0;
        return [.. lists
            .OrderBy(item => Tier(item.List))
            .ThenByDescending(item => Asked(item.List))
            .ThenBy(item => item.List.Items.Count)
            .ThenBy(item => item.List.Name, StringComparer.CurrentCultureIgnoreCase)];
    }

    public static List<(ListView List, string? Group)> ShortListOf(List<(ListView List, string? Group)> ranked) =>
        [.. ranked.Take(ShortList.Count(ranked.Count, ShortCount))];

    /// The company in a Loop plan's id (`AppModel.planCompany` on the Mac).
    public static string? PlanCompany(string id)
    {
        if (!id.StartsWith("plan-", StringComparison.Ordinal)) return null;
        var company = id[5..].Split("--")[0];
        return company.Length == 0 ? null : company;
    }
}

/// The lists a question is in, the ones that matter most first, and a way to add it to yours.
public sealed partial class QuestionListsSection : UserControl
{
    private readonly AppModel app;
    private readonly List<(ListView List, string? Group)> lists;
    private readonly List<(ListView List, string? Group)> shortList;
    private readonly StackPanel rows = new();
    private bool showsAllLists;

    public QuestionListsSection(AppModel app, CatalogEntry entry)
    {
        this.app = app;
        var evidence = app.QuestionEvidenceFor(entry.Id);
        // Pinned lists and companies, and the goal, aren't on Windows yet.
        lists = QuestionListOrder.Ranked(app.Lists(containing: entry.Id), [], [], company => evidence?.Companies.GetValueOrDefault(company)?.N ?? 0);
        shortList = QuestionListOrder.ShortListOf(lists);
        var column = Ui.Column(8, new RailHeading("In lists", new AddToListMenu(app, entry.Id)));
        if (lists.Count == 0) column.Children.Add(Ui.Text("Not in a list yet.", 12.5, Palette.Label3));
        column.Children.Add(rows);
        Content = column;
        IsTabStop = false;
        Build();
    }

    private void Build()
    {
        rows.Children.Clear();
        foreach (var item in showsAllLists ? lists : shortList)
        {
            var name = Ui.Text(app.ShortName(item.List), 12.5, Palette.Label);
            name.MaxLines = 1;
            name.TextTrimming = TextTrimming.CharacterEllipsis;
            name.Help(item.List.Name);
            var label = Ui.Column(1, name);
            if (item.Group is { } group)
            {
                var words = Ui.Text(group, 11, Palette.Label3);
                words.MaxLines = 1;
                words.TextTrimming = TextTrimming.CharacterEllipsis;
                words.Help(group);
                label.Children.Add(words);
            }
            var id = item.List.Id;
            rows.Children.Add(new SideLink(() => app.Open(new AppModel.Route.List(id)), label));
        }
        if (shortList.Count < lists.Count)
        {
            var more = new PlainButton
            {
                Content = Ui.Text(showsAllLists ? "Show fewer" : $"Show all {lists.Count}", 12, Palette.AccentText, FontWeights.Medium),
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 5, 0, 0),
            };
            more.Click += (_, _) =>
            {
                showsAllLists = !showsAllLists;
                Build();
            };
            rows.Children.Add(more);
        }
    }
}

/// "Add to list ⌄": puts a question on one of your lists, or on a new one.
public sealed partial class AddToListMenu : UserControl
{
    public AddToListMenu(AppModel app, string id)
    {
        var items = app.MyLists.Select(list =>
        {
            var has = list.AllItems.Any(i => i.Id == id);
            return new DropdownItem(list.Id, list.Name, IsEnabled: !has, Subtitle: has ? "Added" : null);
        }).ToList();
        items.Add(new DropdownItem("new", "New list…", Group: "new", SystemImage: "plus"));
        var face = new MenuFace("Add to list");
        var menu = new Dropdown("Add to list", items, null, choice =>
        {
            if (choice is "new") Log.Notice($"New list for {id}: your lists aren't on Windows yet");
            else if (choice is string list) app.AddToMyList(list, id);
        }, listWidth: 200, filterable: false, face: face, chrome: false)
        {
            // A list can't be saved while progress is read-only.
            IsEnabled = !app.ProgressIsReadOnly,
        };
        // Greyed as the Mac's is while progress is read-only, which it always is until progress is on Windows.
        face.Opacity = menu.IsEnabled ? 1 : 0.45;
        Content = menu;
        IsTabStop = false;
    }
}

/// A quiet text face for a dropdown in a side panel.
public sealed partial class MenuFace : UserControl
{
    public MenuFace(string text)
    {
        var words = Ui.Text(text, 11.5, Palette.Label2, FontWeights.Medium);
        var chevron = Ui.Image("chevron.down", 8.5, Palette.Label2);
        chevron.FontWeight = FontWeights.Bold;
        words.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border { Height = 20, Padding = new Thickness(6, 0, 6, 0), CornerRadius = new CornerRadius(5), Child = Ui.Row(3, words, chevron) };
        Content = face;
        Hover.Track(this, (hovering, _) =>
        {
            var lit = hovering && IsEnabled;
            words.Foreground = chevron.Foreground = lit ? Palette.AccentText : Palette.Label2;
            face.Background = lit ? Palette.Fill : null;
        });
        IsTabStop = false;
    }
}

/// A row in the side panel that opens something: full width, a faint fill on hover.
public sealed partial class SideLink : PlainButton
{
    public SideLink(Action action, UIElement label)
    {
        var chevron = Ui.Image("chevron.right", 9, Palette.Label3);
        chevron.FontWeight = FontWeights.SemiBold;
        chevron.Opacity = 0;
        var row = new Grid { ColumnSpacing = 4 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(label);
        Grid.SetColumn(chevron, 1);
        row.Children.Add(chevron);
        var face = new Border { Padding = new Thickness(6, 4, 6, 4), CornerRadius = new CornerRadius(6), Child = row };
        Content = face;
        // Out into the rail's margin, so the words line up with the headings.
        Margin = new Thickness(-6, 0, -6, 0);
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Click += (_, _) => action();
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering ? Palette.Fill2 : null;
            chevron.Opacity = hovering ? 1 : 0;
        });
    }
}
