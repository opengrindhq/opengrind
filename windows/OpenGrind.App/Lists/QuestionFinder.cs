#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Session;
#endif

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
}

#if !OG_PURE
/// Finds questions and adds them to a list of yours without leaving it. With nothing typed it offers what was asked lately in the list's
/// own rounds. Alone on an empty list's page it is larger and has no box around it.
public sealed partial class QuestionFinderView : UserControl
{
    private readonly AppModel app;
    private readonly string listID;
    private readonly bool isAlone;
    private readonly Func<IEnumerable<string>> rounds;
    private readonly PromptedField prompt = new("Find a question to add", "Find a question to add", well: false);
    private readonly TextBlock heading = Ui.Text("", 11, Palette.Label3, FontWeights.SemiBold);
    private readonly StackPanel rows = new();
    private List<Line> lines = [];
    private List<CatalogRepository.ExploreRow> found = [];
    private readonly DispatcherTimer typed = new() { Interval = TimeSpan.FromMilliseconds(120) };

    /// `rounds` are the ids of the rounds the list has questions of. `before` is the finder on the empty page the list had a moment ago: what
    /// was typed and found there stays. `close` is what Esc does.
    public QuestionFinderView(AppModel app, string listID, bool isAlone, Func<IEnumerable<string>> rounds, Action close, QuestionFinderView? before = null)
    {
        this.app = app;
        this.listID = listID;
        this.isAlone = isAlone;
        this.rounds = rounds;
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
        if (before is not null) prompt.Box.Text = before.prompt.Box.Text;
        // A fast typist asks once for a word, not once for each letter.
        typed.Tick += (_, _) => { typed.Stop(); Find(); };
        prompt.Box.TextChanged += (_, _) => { typed.Stop(); if (prompt.Box.Text.Trim() != asked) typed.Start(); };
        Unloaded += (_, _) => typed.Stop();
        prompt.Box.KeyDown += (_, e) =>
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
        (asked, found) = (before.asked, before.found);
        ShowFound();
    }

    /// The words the rows are for.
    private string asked = "";

    public void Clear() => prompt.Box.Text = "";

    public void TakeKeyboard() => prompt.Box.Focus(FocusState.Programmatic);

    private HashSet<string> Held => [.. app.List(listID)?.Items.Select(i => i.Id) ?? []];

    /// Read when the words change, never when a question is added: its row stays and says so.
    private void Find()
    {
        var search = asked = prompt.Box.Text.Trim();
        var count = isAlone ? 8 : 5;
        found = [];
        if (app.Repo is { } repo)
            found = search.Length > 0
                ? repo.Explore(new CatalogRepository.ExploreQuery { Search = search, EveryCategory = true, Sort = CatalogRepository.ExploreQuery.SortType.Relevance, Limit = count })
                : Lately(repo, count);
        ShowFound();
    }

    private void ShowFound()
    {
        heading.Text = (asked.Length == 0 ? "Asked lately" : found.Count == 0 ? "No question matches" : "").ToUpperInvariant();
        heading.Visibility = heading.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        rows.Children.Clear();
        lines = [.. found.Select((row, i) => new Line(app, row, i == 0, () => { TakeKeyboard(); app.AddToMyList(listID, row.Id); }))];
        foreach (var line in lines)
        {
            line.Fit(ActualWidth);
            rows.Children.Add(line);
        }
        ShowAdded();
    }

    /// Of the list's own rounds, or of yours while it has none.
    private List<CatalogRepository.ExploreRow> Lately(CatalogRepository repo, int count)
    {
        var file = HomeFile.Shared;
        var held = Held;
        var own = rounds().Select(file.RoundOf).OfType<HomeFile.Round>().ToList();
        List<string> Offers(IEnumerable<HomeFile.Round> of) => QuestionFinder.Taking(count,
            [.. of.Where(r => r.Shows == HomeFile.ShowsType.Lately).Select(r => repo.LeadIDs(r).Where(id => !held.Contains(id)).Take(count).ToList())]);
        var ids = Offers(own);
        return repo.RowsOf(ids.Count > 0 ? ids : Offers(file.TabsFor(app.Settings.Preparing)));
    }

    /// The questions already in the list say so.
    public void ShowAdded()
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

        public Line(AppModel app, CatalogRepository.ExploreRow row, bool isFirst, Action put)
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
            add.Click += (_, _) => put();
            var tick = Ui.Image("checkmark", 11, Palette.Positive);
            tick.FontWeight = FontWeights.Bold;
            added = Ui.Row(6, tick, Words("Added", 13, Palette.Positive, FontWeights.SemiBold));
            added.HorizontalAlignment = HorizontalAlignment.Right;
            added.VerticalAlignment = VerticalAlignment.Center;
            added.Margin = new Thickness(0, 0, 4, 0);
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

    public EmptyOwnList(AppModel app, string id)
    {
        IsTabStop = false;
        MaxWidth = 860;
        var line = Ui.Text("Your list. Add a few questions to start it, or use Add to list on any question.", 14, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        line.LineHeight = 19;
        line.Margin = new Thickness(0, 4, 0, 0);
        QuestionFinderView? find = null;
        Finder = find = new QuestionFinderView(app, id, isAlone: true, () => [], () => find!.Clear()) { Margin = new Thickness(0, 22, 0, 0) };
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
        Finder.ShowAdded();
    }
}
#endif
