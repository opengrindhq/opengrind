using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace OpenGrind.App;

/// Companies: pinned companies in a card of their own, then every company with questions in one column.
public sealed class CompaniesView : UserControl
{
    private readonly AppModel app;
    private HashSet<string> shownPins;
    private readonly ScreenTitle title = new("Companies");
    private readonly ChoiceTrack track;
    private readonly FilterMenu order;
    private readonly SearchWell search;
    private readonly StackPanel cards = new() { Spacing = 18 };

    public CompaniesView(AppModel app)
    {
        this.app = app;
        shownPins = [.. app.Progress.PinnedCompanies];

        track = ChoiceTrack.Make(CompanyBrowse.Shows, Choices.Show, show => app.ChooseCompanies(c => c with { Show = show }), s => s.Title(),
            help: option => option == CompanyBrowse.Show.Pinned && app.Progress.PinnedCompanies.Count == 0 ? "Nothing pinned yet" : null, compact: true);
        order = new FilterMenu("Order", Choices.OrderTitle, OrderChoices, showsTitle: false, marksChoice: false,
            sizedFor: ["Best match", .. CompanyBrowse.Orders.Select(o => o.Title())]);
        search = new SearchWell(app, Choices.Search, text => app.ChooseCompanies(c => c.Type(text)), "Search companies", "Search companies (Ctrl+F)") { Width = 260 };

        var controls = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Top };
        controls.Children.Add(track);
        controls.Children.Add(order);
        controls.Children.Add(search);
        TopRow.Register(track);
        CaptionArea.KeepClear(controls);
        var header = new Grid { Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 18), ColumnSpacing = 16 };
        header.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        header.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        title.VerticalAlignment = VerticalAlignment.Top;
        header.Children.Add(title);
        Grid.SetColumn(controls, 1);
        header.Children.Add(controls);

        cards.Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 26);
        var scroller = new ScrollViewer
        {
            Content = cards,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        scroller.Keeps(app, "scrollY.companies");

        var page = new Grid();
        page.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        page.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        Grid.SetRow(scroller, 1);
        page.Children.Add(header);
        page.Children.Add(scroller);
        Content = page;
        Focusable = false;

        KeyDown += (_, e) =>
        {
            if (e.Key == Key.F && e.KeyModifiers == KeyModifiers.Control) { search.TakeFocus(); e.Handled = true; }
        };

        app.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
        ShowCards();
    }

    private CompanyBrowse.Choices Choices => app.CompaniesChoices;

    private IReadOnlyList<FilterMenu.Choice> OrderChoices()
    {
        var items = new List<FilterMenu.Choice>();
        if (Choices.Query.Length > 0) items.Add(new FilterMenu.Choice("Best match", Choices.SortsByBestMatch, () => app.ChooseCompanies(c => c.PickBestMatch())));
        foreach (var choice in CompanyBrowse.Orders)
            items.Add(new FilterMenu.Choice(choice.Title(), !Choices.SortsByBestMatch && Choices.Order == choice, () => app.ChooseCompanies(c => c.Pick(choice))));
        return items;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AppModel.CompaniesChoices):
                track.Select(Choices.Show);
                order.Value = Choices.OrderTitle;
                search.Text = Choices.Search;
                shownPins = [.. app.Progress.PinnedCompanies];
                ShowCards();
                break;
            case nameof(AppModel.CompaniesArrivals):
                shownPins = [.. app.Progress.PinnedCompanies];
                break;
            case nameof(AppModel.CatalogRevision):
            case nameof(AppModel.Progress):
                ShowCards();
                break;
        }
    }

    public static (string SystemImage, string Title, string Message)? EmptyNoteFor(CompanyBrowse.Show show, string query, bool nothingPinned)
    {
        if (show == CompanyBrowse.Show.Pinned && (nothingPinned || query.Length == 0))
            return ("pin", "Nothing pinned yet", "Pin a company with the pin on its row. It waits here and in the sidebar.");
        if (query.Length == 0) return null;
        return ("magnifyingglass", show == CompanyBrowse.Show.Pinned ? $"No pinned company matches \u201c{query}\u201d" : $"No company matches \u201c{query}\u201d", "Try another name.");
    }

    public static string CountLabel(int count) => Format.Count(count, "company", "companies");

    private void ShowCards()
    {
        title.Subtitle = Format.Count(app.CompaniesWithQuestions.Count, "company", "companies");
        cards.Children.Clear();
        if (app.AllCompanyEntries.Count == 0)
        {
            cards.Children.Add(new EmptyNote("building.2", "No companies yet", "They appear here once the questions have downloaded."));
            return;
        }
        var matches = app.CompanyMatches(Choices.Query);
        var page = CompanyBrowse.MakePage(app.Companies(Choices.Order), app.AllCompanyEntries, shownPins, Choices, matches);
        if (page.Pinned.Count > 0) cards.Children.Add(new CompanyCard(app, "Pinned", page.Pinned));
        if (page.All.Count > 0) cards.Children.Add(new CompanyCard(app, "All companies", page.All));
        if (page.Pinned.Count == 0 && page.All.Count == 0 && EmptyNoteFor(Choices.Show, Choices.Query, app.Progress.PinnedCompanies.Count == 0) is { } note)
            cards.Children.Add(new EmptyNote(note.SystemImage, note.Title, note.Message));
    }
}

public sealed class CompanyCard : UserControl
{
    public CompanyCard(AppModel app, string title, List<CompanyBrowse.Entry> entries)
    {
        var label = new SectionLabel(title);
        var count = Ui.Text(CompaniesView.CountLabel(entries.Count), 11.5, Palette.Label3);
        count.VerticalAlignment = VerticalAlignment.Center;
        var heading = Ui.Row(8, label, count);
        heading.Margin = new Thickness(2, 0, 2, 0);
        AutomationProperties.SetName(heading, $"{title}, {count.Text}");
        var rows = new RowGrid(entries.Count, i => new CompanyRow(app, entries[i]), RowRule.Between(14), maxColumns: 1, rowHeight: CompanyRow.RowHeight);
        var box = new Border
        {
            Padding = new Thickness(4),
            Background = Palette.Card,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            Child = rows,
        };
        Content = Ui.Column(8, heading, box);
        Focusable = false;
    }
}

public sealed class CompanyRow : UserControl
{
    public const double RowHeight = 52;

    private readonly Border face;
    private readonly PlainButton pin;
    private readonly TextBlock glyph;
    private readonly bool pinned;
    private bool hovering;

    public CompanyRow(AppModel app, CompanyBrowse.Entry entry)
    {
        pinned = app.IsPinned(entry.Id);
        var name = Ui.Text(entry.Name, 14, Palette.Label, FontWeight.SemiBold);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;
        name.Help(entry.Name);
        var questions = Ui.Text(entry.Questions > 0 ? Format.Count(entry.Questions, "question") : "No questions yet", 13, entry.Questions > 0 ? Palette.Label2 : Palette.Label3);
        questions.VerticalAlignment = VerticalAlignment.Center;
        glyph = Ui.Image(pinned ? "pin.fill" : "pin", 13, Palette.Glyph3);
        pin = new PlainButton { Content = glyph, Width = 28, Height = 28, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        pin.Click += (_, _) => app.TogglePin(entry.Id);
        pin.Lift();
        var pinText = pinned ? $"Unpin {entry.Name}" : $"Pin {entry.Name}";
        pin.Help(pinText);
        AutomationProperties.SetName(pin, pinText);

        var row = new Grid { ColumnSpacing = 14, VerticalAlignment = VerticalAlignment.Center };
        foreach (var width in new[] { GridLength.Auto, new GridLength(1, GridUnitType.Star), GridLength.Auto, GridLength.Auto })
            row.ColumnDefinitions.Add(new ColumnDefinition(width));
        var tile = new CompanyTile(entry.Name, 32);
        Grid.SetColumn(name, 1);
        Grid.SetColumn(questions, 2);
        Grid.SetColumn(pin, 3);
        row.Children.Add(tile);
        row.Children.Add(name);
        row.Children.Add(questions);
        row.Children.Add(pin);

        face = new Border { Height = RowHeight, Padding = new Thickness(12, 0, 10, 0), CornerRadius = new CornerRadius(10), Child = row };
        var hit = new Border { Background = Brushes.Transparent, Child = face };
        Content = hit;
        Focusable = true;
        Hover.Track(hit, (h, _) => { hovering = h; Paint(); });
        hit.PointerPressed += (_, e) =>
        {
            if (!e.GetCurrentPoint(hit).Properties.IsLeftButtonPressed) return;
            if (e.Source is Visual source && IsInside(source, pin)) return;
            app.OpenCompany(entry.Id);
        };
        KeyDown += (_, e) =>
        {
            if (e.Key is Key.Enter or Key.Space) { app.OpenCompany(entry.Id); e.Handled = true; }
        };
        var menu = new ContextMenu();
        var open = new MenuItem { Header = "Open" };
        open.Click += (_, _) => app.OpenCompany(entry.Id);
        var toggle = new MenuItem { Header = pinned ? "Unpin" : "Pin" };
        toggle.Click += (_, _) => app.TogglePin(entry.Id);
        menu.Items.Add(open);
        menu.Items.Add(toggle);
        ContextMenu = menu;
        AutomationProperties.SetName(this, $"{entry.Name}, {questions.Text}");
        Paint();
    }

    private static bool IsInside(Visual source, Visual container)
    {
        for (Visual? at = source; at is not null; at = at.GetVisualParent())
            if (ReferenceEquals(at, container)) return true;
        return false;
    }

    private void Paint()
    {
        RowBackground.Paint(face, false, hovering);
        glyph.Foreground = pinned ? Palette.AccentText : hovering ? Palette.Label2 : Palette.Glyph3;
    }
}
