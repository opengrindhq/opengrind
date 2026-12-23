#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
#endif
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the finder on a list of yours offers. Pure, so it is tested without a window.
public static class QuestionFinder
{
    /// One from each list in turn, none twice, so the first doesn't take every row.
    public static List<string> Taking(int count, IReadOnlyList<List<string>> lists)
    {
        var ids = new List<string>();
        for (var place = 0; place < lists.Select(l => l.Count).DefaultIfEmpty().Max(); place++)
            foreach (var list in lists)
                if (place < list.Count && !ids.Contains(list[place])) ids.Add(list[place]);
        return [.. ids.Take(count)];
    }

    public const string Lately = "Asked lately";

    /// One round's own: what its tab on Home opens with (`lead`), then any other of its questions (`all`).
    public static (string Heading, List<string> Ids) More(HomeFile.Round round, IReadOnlySet<string> held, int count, Func<IEnumerable<string>> lead, Func<IEnumerable<string>> all)
    {
        List<string> Open(IEnumerable<string> ids) => [.. ids.Where(id => !held.Contains(id)).Take(count)];
        var first = round.Shows == HomeFile.ShowsType.None ? [] : Open(lead());
        return first.Count == 0 ? ($"More in {HomeFile.InSentence(round.Name)}", Open(all())) : (round.Heading, first);
    }
}

#if !OG_PURE
/// Finds questions and adds them to a list of yours without leaving it. With nothing typed it offers more of the tab the page is on, or
/// what was asked lately in the list's own rounds. Alone on an empty list's page it is larger and has no box around it.
public sealed partial class QuestionFinderView : UserControl
{
    private readonly AppModel app;
    private readonly string listID;
    private readonly bool isAlone;
    private readonly Func<string?> round;
    private readonly Action<string> add, show;
    private readonly PromptedField prompt = new("Find a question to add", "Find a question to add", well: false);
    private readonly TextBlock heading = Ui.Text("", 11, Palette.Label3, FontWeights.SemiBold);
    private readonly StackPanel rows = new();
    private List<Line> lines = [];
    private List<CatalogRepository.ExploreRow> found = [];
    private readonly DispatcherTimer typed = new() { Interval = TimeSpan.FromMilliseconds(120) };

    /// `round` is the tab the page is on; null on a list with none. `show` goes to the row of a question that is in the list. `before` is the
    /// finder on the page the list had a moment ago: what was typed and found there stays. `close` is what Esc does.
    public QuestionFinderView(AppModel app, string listID, bool isAlone, Func<string?> round, Action<string> add, Action<string> show, Action close, QuestionFinderView? before = null)
    {
        this.app = app;
        this.listID = listID;
        this.isAlone = isAlone;
        this.round = round;
        this.add = add;
        this.show = show;
        IsTabStop = false;
        var inner = new Grid { ColumnSpacing = 8 };
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(prompt, 1);
        inner.Children.Add(Ui.Image("magnifyingglass", 12, Palette.Label3));
        inner.Children.Add(prompt);
        if (isAlone)
        {
            prompt.Box.FontSize = 14;
            prompt.Box.FontFamily = Typefaces.Ui(14);
        }
        if (before is not null)
        {
            prompt.Box.Text = before.prompt.Box.Text;
            // Typing goes on after the words.
            prompt.Box.SelectionStart = prompt.Box.Text.Length;
        }
        // A fast typist asks once for a word, not once for each letter.
        typed.Tick += (_, _) => { typed.Stop(); Find(); };
        prompt.Box.TextChanged += (_, _) => { typed.Stop(); if (Words != asked.Words) typed.Start(); };
        Unloaded += (_, _) => typed.Stop();
        KeyDown += (_, e) =>
        {
            if (e.Key != Windows.System.VirtualKey.Escape) return;
            e.Handled = true;
            close();
        };
        heading.CharacterSpacing = Font.Tracking(0.66, 11);
        heading.LineHeight = 15;
        heading.Margin = new Thickness(0, 18, 0, 0);
        rows.Margin = new Thickness(0, 4, 0, 0);
        var column = Ui.Column(0, new FieldChrome(inner, isAlone ? 42 : 38, onPage: true), heading, rows);
        Content = isAlone ? column : new Border
        {
            Child = column, Padding = new Thickness(16, 14, 16, 8), CornerRadius = new CornerRadius(14), Background = Palette.Raised, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
        };
        SizeChanged += (_, e) => { foreach (var line in lines) line.Fit(e.NewSize.Width); };
        if (before is null) { Find(); return; }
        (asked, found, title) = (before.asked, before.found, before.title);
        ShowFound();
    }

    /// What the rows are for: the words, and with none the tab. What the words find is from every round.
    private (string Words, string? Round, int Catalog) asked = ("", null, -1);
    /// What the rows are while nothing is typed, such as "Asked lately"; null for what the words found.
    private string? title;

    private string Words => prompt.Box.Text.Trim();
    public bool HasWords => Words.Length > 0;
    private (string Words, string? Round, int Catalog) Wanted => (Words, HasWords ? null : round(), app.CatalogRevision);

    public void Clear() => prompt.Box.Text = "";

    public void TakeKeyboard() => prompt.Box.Focus(FocusState.Programmatic);

    private HashSet<string> Held => [.. app.List(listID)?.Items.Select(i => i.Id) ?? []];

    /// Read when the words, the tab or the catalog change, never when a question is added: its row stays and says so.
    private void Find()
    {
        asked = Wanted;
        var count = isAlone ? 8 : 5;
        (title, found) = app.Repo is not { } repo ? (null, [])
            : HasWords ? (null, repo.Explore(new CatalogRepository.ExploreQuery { Search = asked.Words, EveryCategory = true, Sort = CatalogRepository.ExploreQuery.SortType.Relevance, Limit = count }))
            : Offers(repo, count);
        ShowFound();
    }

    /// The page went to another tab, or the catalog changed.
    public void Follow()
    {
        // Words still being typed ask for themselves.
        if (Words == asked.Words && asked != Wanted) Find(); else ShowAdded();
    }

    /// A question added took the page to its tab: the rows stay, the one just added among them.
    public void Stands()
    {
        if (asked.Words.Length == 0) asked.Round = round();
        ShowAdded();
    }

    private void ShowFound()
    {
        var says = title is null == (found.Count == 0) ? title ?? "No question matches" : "";
        heading.Text = says.ToUpperInvariant();
        heading.Visibility = says.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        rows.Children.Clear();
        lines = [.. found.Select((row, i) => new Line(app, row, i == 0, () => { TakeKeyboard(); add(row.Id); }, () => show(row.Id)))];
        foreach (var line in lines)
        {
            line.Fit(ActualWidth);
            rows.Children.Add(line);
        }
        ShowAdded();
    }

    /// Of the tab on screen, or of the list's own rounds, or of yours while it has none.
    private (string? Title, List<CatalogRepository.ExploreRow> Rows) Offers(CatalogRepository repo, int count)
    {
        var file = HomeFile.Shared;
        var held = Held;
        var of = round() is { } tab ? [tab] : RoundTally.Of(app.List(listID)?.Items.Select(i => i.Id) ?? [], q => app.RoundsOfCatalog.GetValueOrDefault(q), _ => false).Select(t => t.Round);
        var own = of.Select(file.RoundOf).OfType<HomeFile.Round>().ToList();
        if (own.Count == 1)
        {
            var (name, more) = QuestionFinder.More(own[0], held, count, () => repo.LeadIDs(own[0]), () => repo.AllIDs(own[0]));
            return (name, repo.RowsOf(more));
        }
        List<string> Lately(IEnumerable<HomeFile.Round> rounds) => QuestionFinder.Taking(count,
            [.. rounds.Where(r => r.Shows == HomeFile.ShowsType.Lately).Select(r => repo.LeadIDs(r).Where(id => !held.Contains(id)).Take(count).ToList())]);
        var ids = Lately(own);
        return (QuestionFinder.Lately, repo.RowsOf(ids.Count > 0 ? ids : Lately(file.TabsFor(app.Settings.Preparing))));
    }

    /// The questions already in the list say so.
    private void ShowAdded()
    {
        var held = Held;
        foreach (var line in lines) line.IsAdded = held.Contains(line.Id);
    }

    /// A question that could go in: its name, what it is about, who asks it, how hard it is, and Add.
    private sealed partial class Line : Grid
    {
        private readonly ColumnDefinition topic = new(), companies = new();
        private readonly TextBlock names;
        private readonly string companyNames;
        private readonly OpenGrindButton add;
        private readonly FrameworkElement added;

        public string Id { get; }

        public Line(AppModel app, CatalogRepository.ExploreRow row, bool isFirst, Action put, Action show)
        {
            Id = row.Id;
            Height = 48;
            companyNames = row.Companies;
            ColumnSpacing = 14;
            foreach (var width in new[] { new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }, topic, companies, new ColumnDefinition { Width = new GridLength(70) }, new ColumnDefinition { Width = new GridLength(76) } })
                ColumnDefinitions.Add(width);
            TextBlock Words(string text, double size, Microsoft.UI.Xaml.Media.Brush ink, Windows.UI.Text.FontWeight? weight = null)
            {
                var words = Ui.Text(text, size, ink, weight);
                words.MaxLines = 1;
                words.TextTrimming = TextTrimming.CharacterEllipsis;
                words.VerticalAlignment = VerticalAlignment.Center;
                return words;
            }
            var title = Words(row.Title, 14.5, Palette.Label, FontWeights.SemiBold);
            title.CharacterSpacing = Font.Tracking(-0.17, 14.5);
            names = Words("", 13, Palette.Label2);
            // A story or a card shows no difficulty.
            FrameworkElement pill = ListDetailView.RowShowsDifficulty(app.WorkKindOf(row.Id)) ? new DifficultyPill(row.Level) { VerticalAlignment = VerticalAlignment.Center } : new Border();
            var plus = Ui.Image("plus", 10, Palette.AccentText);
            plus.FontWeight = FontWeights.Bold;
            add = new OpenGrindButton(Ui.Row(7, plus, OpenGrindButton.Words("Add", size: OpenGrindButton.Size.Regular)), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular, inset: 11)
            {
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, IsEnabled = !app.ProgressIsReadOnly,
            };
            AutomationProperties.SetName(add, $"Add {row.Title}");
            // Added comes up under the pointer: the second click of a double one is noted here and does nothing there, the box's keyboard included.
            add.Click += (_, _) => { RowClick.IsSecond(); put(); };
            var tick = Ui.Image("checkmark", 11, Palette.Positive);
            tick.FontWeight = FontWeights.Bold;
            var saysAdded = Ui.Row(6, tick, Words("Added", 13, Palette.Positive, FontWeights.SemiBold));
            var toRow = new PlainButton
            {
                Content = saysAdded, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 4, 0),
                AllowFocusOnInteraction = false,
            };
            toRow.Click += (_, _) => RowClick.OnFirst(show);
            toRow.Help("Show it in the list");
            Hover.Track(toRow, (hovering, pressed) => saysAdded.Opacity = pressed ? 0.6 : hovering ? 0.85 : 1);
            AutomationProperties.SetName(toRow, $"{row.Title} added");
            added = toRow;
            FrameworkElement[] cells = [title, Words(row.TopicName, 13, Palette.Label2), names, pill, add];
            for (var i = 0; i < cells.Length; i++)
            {
                SetColumn(cells[i], i);
                Children.Add(cells[i]);
            }
            SetColumn(added, 4);
            Children.Add(added);
            if (isFirst) return;
            var rule = Hairline.Make();
            rule.VerticalAlignment = VerticalAlignment.Top;
            SetColumnSpan(rule, 5);
            Children.Add(rule);
        }

        /// The topic goes first when there is little room, then the companies.
        public void Fit(double width)
        {
            var company = width is > 0 and < 460 ? 0 : 180;
            topic.Width = new GridLength(width is > 0 and < 640 ? 0 : 170);
            companies.Width = new GridLength(company);
            names.Text = company == 0 ? "" : ExploreLayout.WholeNames(companyNames, company, t => DropdownMetrics.TextWidth(t, 13));
        }

        public bool IsAdded
        {
            set
            {
                // The keyboard stays in the box: a button that goes away with it would send it to the page's first control.
                add.Visibility = value ? Visibility.Collapsed : Visibility.Visible;
                added.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
            }
        }
    }
}

/// A list of yours with nothing in it yet: a box to find its first questions, and a way to bring in a whole list.
public sealed partial class EmptyOwnList : UserControl
{
    private readonly TextBlock name = ListDetailView.Title("");
    private readonly ContentPresenter about = new() { Margin = new Thickness(0, 4, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Left };

    public QuestionFinderView Finder { get; }

    /// `before` is the finder the list had while it held questions.
    public EmptyOwnList(AppModel app, string id, QuestionFinderView? before = null)
    {
        IsTabStop = false;
        MaxWidth = 860;
        var line = Ui.Text("Your list. Add a few questions to start it, or use Add to list on any question.", 14, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        line.LineHeight = 19;
        line.Margin = new Thickness(0, 4, 0, 0);
        QuestionFinderView? find = null;
        Finder = find = new QuestionFinderView(app, id, isAlone: true, () => null, q => app.AddToMyList(id, q), _ => { }, () => find!.Clear(), before) { Margin = new Thickness(0, 22, 0, 0) };
        find.Loaded += (_, _) => find.TakeKeyboard();
        var bring = new HomeLink("bring in a whole list", () => app.ListSheet = new ListSheet.AddTo(id)) { IsEnabled = !app.ProgressIsReadOnly };
        var also = Ui.Row(12, Ui.Text("Or", 13, Palette.Label3), bring);
        also.Margin = new Thickness(0, 26, 0, 0);
        Content = Ui.Column(0, name, about, line, find, also);
        Margin = new Thickness(0, 2, 0, 0);
    }

    /// `goal` is the line about the interview, when the list is the goal's.
    public void Update(string title, UIElement? goal)
    {
        name.Text = title;
        about.Content = goal;
        about.Visibility = goal is null ? Visibility.Collapsed : Visibility.Visible;
        Finder.Follow();
    }
}
#endif
