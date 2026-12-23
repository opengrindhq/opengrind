using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Find a question and put it in a list of yours, without leaving the list. With nothing typed it offers what was asked lately in the
/// list's own rounds. Alone on an empty list's page it is larger and has no box around it.
public sealed partial class AddQuestions : UserControl
{
    private readonly AppModel app;
    private readonly string listID;
    private readonly bool isAlone;
    private readonly Func<IEnumerable<string>> rounds;
    private readonly PromptedField prompt = new("Find a question to add", "Find a question to add", well: false);
    private readonly TextBlock heading = Ui.Text("", 11, Palette.Label3, FontWeights.SemiBold);
    private readonly StackPanel rows = new();
    private List<Line> lines = [];

    /// `rounds` are the ids of the rounds the list has questions of, the largest first.
    public AddQuestions(AppModel app, string listID, bool isAlone, Func<IEnumerable<string>> rounds)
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
        prompt.Box.TextChanged += (_, _) => Find();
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
        Find();
    }

    public void TakeKeyboard() => prompt.Box.Focus(FocusState.Programmatic);

    /// What is typed. The box beside a list that was empty a moment ago starts with what its page had.
    public string Search
    {
        get => prompt.Box.Text;
        set => prompt.Box.Text = value;
    }

    private HashSet<string> Held => [.. app.List(listID)?.Items.Select(i => i.Id) ?? []];

    private void Find()
    {
        var search = prompt.Box.Text.Trim();
        var count = isAlone ? 8 : 5;
        List<CatalogRepository.ExploreRow> found = [];
        if (app.Repo is { } repo)
            found = search.Length > 0
                ? repo.Explore(new CatalogRepository.ExploreQuery { Search = search, EveryCategory = true, Sort = CatalogRepository.ExploreQuery.SortType.Relevance, Limit = count })
                : Lately(repo, count);
        heading.Text = (search.Length == 0 ? "Asked lately" : found.Count == 0 ? "No question matches" : "").ToUpperInvariant();
        heading.Visibility = heading.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        rows.Children.Clear();
        lines = [.. found.Select((row, i) => new Line(app, row, i == 0, () => app.AddToMyList(listID, row.Id)))];
        foreach (var line in lines)
        {
            line.Fit(ActualWidth);
            rows.Children.Add(line);
        }
        ShowAdded();
    }

    private List<CatalogRepository.ExploreRow> Lately(CatalogRepository repo, int count)
    {
        var file = HomeFile.Shared;
        var held = Held;
        var ids = new List<string>();
        foreach (var round in rounds().Select(file.RoundOf).OfType<HomeFile.Round>().Concat(file.TabsFor(app.Settings.Preparing)).DistinctBy(r => r.Id))
        {
            ids.AddRange(repo.LeadIDs(round).Where(id => !held.Contains(id) && !ids.Contains(id)).Take(count - ids.Count));
            if (ids.Count >= count) break;
        }
        return repo.RowsOf(ids);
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
            var title = Words(row.Title, 14, Palette.Label, FontWeights.SemiBold);
            title.CharacterSpacing = Font.Tracking(-0.17, 14);
            names = Words("", 13, Palette.Label2);
            var pill = new DifficultyPill(row.Level) { VerticalAlignment = VerticalAlignment.Center };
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
