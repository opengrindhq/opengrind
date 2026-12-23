// Ported in part: every block of the rail. Missing: laying the blocks across a wide rail, so they stand in one column, as they do at the
// rail's own width. Under OG_PURE (OpenGrind.App.Tests) only the order of the lists and Add to list's rows are compiled.
#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
#endif
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

#if !OG_PURE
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
#endif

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

/// One of your lists in Add to list, and whether it has the question.
public sealed record AddToListRow(string Id, string Name, bool Has)
{
    /// Your lists newest first, as the Lists page has them.
    public static List<AddToListRow> Of(IReadOnlyList<CatalogLists.List> mine, string question) =>
        [.. mine.Reverse().Select(list => new AddToListRow(list.Id, list.Name, list.AllItems.Any(i => i.Id == question)))];
}

#if !OG_PURE
/// The lists a question is in, the ones that matter most first, and under them a way to add it to yours.
public sealed partial class QuestionListsSection : UserControl
{
    private readonly AppModel app;
    private readonly string question;
    private List<(ListView List, string? Group)> lists = [];
    private List<(ListView List, string? Group)> shortList = [];
    private readonly StackPanel rows = new() { Spacing = 3 };
    private bool showsAllLists;

    public QuestionListsSection(AppModel app, CatalogEntry entry)
    {
        this.app = app;
        question = entry.Id;
        // The rows change under the open card as its lists are ticked, and the button stays: with it the card would go.
        Content = Ui.Column(8, new SectionLabel("In lists"), rows, new AddToListMenu(app, entry.Id) { Margin = new Thickness(0, 4, 0, 0), HorizontalAlignment = HorizontalAlignment.Left });
        IsTabStop = false;
        WhileShown.Attach(this, app, (_, e) => { if (e.PropertyName is nameof(AppModel.Progress) or nameof(AppModel.CatalogRevision)) Read(); });
        Read();
    }

    private void Read()
    {
        var evidence = app.QuestionEvidenceFor(question);
        var (progress, goal) = (app.Progress, app.Progress.Goal);
        lists = QuestionListOrder.Ranked(app.Lists(containing: question), [.. progress.PinnedLists, .. new[] { goal?.List }.OfType<string>()],
            [.. progress.PinnedCompanies, .. new[] { goal?.Company }.OfType<string>()], company => evidence?.Companies.GetValueOrDefault(company)?.N ?? 0);
        shortList = QuestionListOrder.ShortListOf(lists);
        Build();
    }

    private void Build()
    {
        rows.Children.Clear();
        if (lists.Count == 0) rows.Children.Add(Ui.Text("Not in a list yet.", 13, Palette.Label3));
        foreach (var item in showsAllLists ? lists : shortList)
        {
            var name = Ui.Text(app.ShortName(item.List), 13, Palette.Label);
            name.MaxLines = 1;
            name.TextTrimming = TextTrimming.CharacterEllipsis;
            // The section it is under there is for who asks: in the rail it would double every row.
            name.Help(item.Group is { } group ? $"{item.List.Name}, under {group}" : item.List.Name);
            var id = item.List.Id;
            var link = new SideLink(() => app.Open(new AppModel.Route.List(id)), name);
            AutomationProperties.SetName(link, item.List.Name);
            rows.Children.Add(link);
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

/// "Add to list ⌄": a card with your lists, ticked where they have the question, and a new one. A tick adds or removes at once and the card
/// stays, so a question goes on several lists in one visit.
public sealed partial class AddToListMenu : UserControl
{
    /// Eight lists and half of the next, which says there are more.
    private const double LongestList = 34 * 8.5;

    private readonly AppModel app;
    private readonly string question;
    private readonly Action<bool>? opened;
    private readonly PlainButton button = new() { HorizontalAlignment = HorizontalAlignment.Left };
    private readonly Border? face;
    private readonly Dictionary<string, CheckLine> lines = [];
    private CardPopover? card;
    private bool hovering;

    /// `compact` is the quiet face for a row of small controls. `opened` says when the card comes and goes, for a page with keys of its own.
    public AddToListMenu(AppModel app, string question, bool compact = false, Action<bool>? opened = null)
    {
        this.app = app;
        this.question = question;
        this.opened = opened;
        if (compact) button.Content = new MenuFace("Add to list");
        else
        {
            var words = Ui.Text("Add to list", 13, Palette.Label, FontWeights.SemiBold);
            words.VerticalAlignment = VerticalAlignment.Center;
            var chevron = Ui.Image("chevron.down", 9.5, Palette.AccentText);
            chevron.FontWeight = FontWeights.Bold;
            face = new Border { Height = 30, Padding = new Thickness(13, 0, 13, 0), CornerRadius = new CornerRadius(9), BorderThickness = new Thickness(1), Child = Ui.Row(7, words, chevron) };
            button.Content = face;
            Hover.Track(button, (over, _) => { hovering = over; Paint(); });
        }
        AutomationProperties.SetName(button, "Add to list");
        button.Click += (_, _) => Toggle();
        Content = button;
        IsTabStop = false;
        WhileShown.Attach(this, app, (_, e) => { if (e.PropertyName == nameof(AppModel.Progress)) Show(); });
        Show();
        Paint();
    }

    private void Toggle()
    {
        if (card is { IsOpen: true }) { card.Close(); return; }
        card = CardPopover.Open(button, Body(), face is null ? CardPopover.Edge.Trailing : CardPopover.Edge.Leading, closed: () => { opened?.Invoke(false); Paint(); });
        if (card is null) return;
        opened?.Invoke(true);
        Paint();
    }

    private StackPanel Body()
    {
        lines.Clear();
        var body = new StackPanel { Width = 232, Padding = new Thickness(6, 8, 6, 8) };
        var mine = new StackPanel();
        foreach (var row in AddToListRow.Of(app.MyLists, question))
        {
            var line = SheetCheck.Make(row.Name, row.Has, () => Flip(row.Id));
            lines[row.Id] = line;
            mine.Children.Add(line);
        }
        if (lines.Count != 0)
        {
            body.Children.Add(new ScrollViewer { Content = mine, MaxHeight = LongestList, HorizontalScrollMode = ScrollMode.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
            var rule = Hairline.Make();
            rule.Margin = new Thickness(12, 6, 12, 6);
            body.Children.Add(rule);
        }
        body.Children.Add(NewList());
        body.KeyDown += (_, e) =>
        {
            var step = e.Key switch { Windows.System.VirtualKey.Down => 1, Windows.System.VirtualKey.Up => -1, _ => 0 };
            if (step == 0) return;
            List<PlainButton> choices = [.. mine.Children.OfType<PlainButton>(), .. body.Children.OfType<PlainButton>()];
            var at = choices.FindIndex(c => c.FocusState != FocusState.Unfocused);
            choices[Math.Clamp(at < 0 ? 0 : at + step, 0, choices.Count - 1)].Focus(FocusState.Keyboard);
            e.Handled = true;
        };
        return body;
    }

    private PlainButton NewList()
    {
        var plus = Ui.Image("plus", 12, Palette.AccentText);
        plus.FontWeight = FontWeights.SemiBold;
        var words = Ui.Text("New list…", 13.5, Palette.AccentText, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Border { Height = 34, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(8), Background = Sheet.Clear, Child = Ui.Row(10, plus, words) };
        var line = new PlainButton { Content = row };
        line.Click += (_, _) =>
        {
            card?.Close();
            app.ListSheet = new ListSheet.NewList(question);
        };
        Hover.Track(line, (over, _) => row.Background = over ? Palette.Fill : Sheet.Clear);
        AutomationProperties.SetName(line, "New list…");
        return line;
    }

    private void Flip(string list)
    {
        if (app.ProgressIsReadOnly || app.MyLists.FirstOrDefault(l => l.Id == list) is not { } now) return;
        if (now.AllItems.Any(i => i.Id == question)) app.RemoveFromMyList(list, question); else app.AddToMyList(list, question);
    }

    /// The ticks as your lists stand, and off while a list can't be saved.
    private void Show()
    {
        button.IsEnabled = !app.ProgressIsReadOnly;
        button.Opacity = button.IsEnabled ? 1 : 0.45;
        if (card is not { IsOpen: true }) return;
        foreach (var row in AddToListRow.Of(app.MyLists, question)) if (lines.TryGetValue(row.Id, out var line) && line.IsOn != row.Has) line.IsOn = row.Has;
    }

    private void Paint()
    {
        if (face is null) return;
        var isOpen = card is { IsOpen: true };
        face.Background = isOpen || hovering ? Palette.Raised2 : Palette.Raised;
        face.BorderBrush = isOpen ? Palette.AccentRing : Palette.Line2;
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
#endif
