using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;
using Windows.Foundation;

namespace OpenGrind.App;

/// Home, for someone with no goal yet: questions to pick from. A tab for each round they are preparing for, ten of its questions, its
/// short lists beside them, and a way to look up a company. With a goal there is no Home: the goal's tile takes its place in the sidebar.
public sealed partial class HomeScreen : UserControl
{
    private readonly AppModel app;
    /// Read when Home appears, when another tab is chosen and when the catalog changes, never on a plain redraw.
    private HomeData data = new();
    private List<HomeFile.Round> rounds = [];
    private HomeFile.Round round;
    private HomeLayout layout = new(1000);

    private readonly ContentPresenter notices = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly RoundTabs tabs;
    private readonly OpenGrindButton random = new(RandomLabel.Make("Random question", OpenGrindButton.Size.Page), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Page);
    private readonly HomeColumns body;
    private readonly StackPanel questions = new() { Spacing = 8 };
    private readonly StackPanel shortLists = new() { Spacing = 8 };
    private readonly ContentPresenter alsoHere = new() { Margin = new Thickness(0, 26, 0, 0) };
    private List<HomeQuestionRow> rows = [];

    public HomeScreen(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        rounds = HomeFile.Shared.TabsFor(app.Settings.Preparing);
        round = Chosen();
        random.Click += (_, _) => app.OpenRandomQuestion(round);
        random.Help("Any question of this round you haven't done");
        AutomationProperties.SetName(random, "Random question");
        tabs = new RoundTabs(Choose, random) { Margin = new Thickness(0, 16, 0, 0) };
        body = new HomeColumns(questions, shortLists, new InterviewComing(app)) { Margin = new Thickness(0, 26, 0, 0) };
        var page = Ui.Column(0, new ScreenTitle("Pick a question"), new PreparingLine(app) { Margin = new Thickness(0, 4, 0, 0) }, notices, tabs, body, alsoHere);
        page.Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, Metrics.PageMargin);
        page.SizeChanged += (_, e) => Fit(e.NewSize.Width);
        var scroller = new ScrollViewer
        {
            Content = page, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        scroller.Keeps(app, "scrollY.home");
        Content = scroller;
        WhileShown.Attach(this, app, Changed);
        ShowTabs();
        Read();
    }

    private HomeFile.Round Chosen() => rounds.FirstOrDefault(r => r.Id == app.Memo("round")) ?? rounds[0];

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AppModel.CatalogRevision) or nameof(AppModel.CatalogWait):
                Read();
                break;
            case nameof(AppModel.Settings):
                // What you prepare for changed under the page: its tabs follow each click.
                var now = HomeFile.Shared.TabsFor(app.Settings.Preparing);
                if (now.Select(r => r.Id).SequenceEqual(rounds.Select(r => r.Id))) return;
                var before = round.Id;
                rounds = now;
                round = Chosen();
                ShowTabs();
                ShowAlsoHere();
                if (round.Id != before) Read();
                break;
            case nameof(AppModel.Progress):
                // A post of yours sent or checked since, or a question marked elsewhere: the notices, the ticks and the rings follow it.
                var pending = HomeData.PendingPosts(app);
                if (!pending.SequenceEqual(data.Pending))
                {
                    data = data with { Pending = pending };
                    ShowNotices();
                }
                foreach (var row in rows) row.ShowStatus();
                ShowLists();
                break;
        }
    }

    private void Choose(string id)
    {
        if (id == round.Id) return;
        app.SetMemo("round", id);
        round = Chosen();
        ShowTabs();
        Read();
    }

    private void Read()
    {
        data = HomeData.Read(app, round);
        random.IsEnabled = data.Rows.Count > 0;
        ShowNotices();
        ShowQuestions();
        ShowLists();
        ShowAlsoHere();
    }

    private void ShowTabs() => tabs.Show([.. rounds.Select(r => new RoundTab(r.Id, r.Name))], round.Id);

    private void ShowAlsoHere()
    {
        var others = HomeFile.Shared.AlsoHereBesides(rounds);
        alsoHere.Content = others.Count == 0 ? null : new AlsoHere(others, app.Explore);
    }

    /// The columns for the page's width, and the companies' room on each row.
    private void Fit(double width)
    {
        var now = new HomeLayout(width);
        if (now == layout) return;
        layout = now;
        body.Set(layout);
        foreach (var row in questions.Children.OfType<StackPanel>().SelectMany(p => p.Children))
        {
            if (row is HomeQuestionRow question) question.CompanyWidth = layout.CompanyWidth;
            else if (row is HomeRowPlaceholder coming) coming.CompanyWidth = layout.CompanyWidth;
        }
    }

    // Ten questions

    private void ShowQuestions()
    {
        questions.Children.Clear();
        rows = [];
        HomeLink? all = null;
        if (data.IsRead && data.Total > data.Rows.Count)
        {
            all = new HomeLink($"See all {data.Total:N0}", () => app.Explore(round));
            AutomationProperties.SetName(all, $"See all {data.Total:N0} {HomeFile.InSentence(round.Name)} questions");
        }
        questions.Children.Add(new HomeHeading(round.Heading, data.IsRead ? round.Line : "Getting the questions ready", all));
        if (data.IsRead && data.Rows.Count == 0)
        {
            questions.Children.Add(NoQuestionsYet.Make());
            return;
        }
        // The rows that are coming are as many and as tall as those that come, so the lists and the line under them never move.
        var column = new StackPanel { Margin = new Thickness(-HomeQuestionRow.Inset, 0, -HomeQuestionRow.Inset, 0) };
        if (data.IsRead)
        {
            foreach (var row in data.Rows)
            {
                var made = new HomeQuestionRow(app, row, layout.CompanyWidth, isFirst: rows.Count == 0);
                rows.Add(made);
                column.Children.Add(made);
            }
        }
        else
        {
            for (var i = 0; i < 10; i++) column.Children.Add(new HomeRowPlaceholder(i, layout.CompanyWidth));
        }
        questions.Children.Add(column);
    }

    // Beside them

    private void ShowLists()
    {
        shortLists.Children.Clear();
        shortLists.Children.Add(new HomeHeading("Short lists", trailing: data.IsRead ? new HomeLink("All lists", () => app.Show(AppModel.Section.Lists)) : null));
        var column = new StackPanel { Margin = new Thickness(-10, 0, -10, 0) };
        foreach (var id in round.Lists)
        {
            if (!data.IsRead) column.Children.Add(ListRingPlaceholder.Make());
            else if (app.List(id) is { } list) column.Children.Add(new ListRingRow(app, list));
        }
        shortLists.Children.Add(column);
    }

    /// A post of yours that others can't see yet: said at the top of Home.
    private void ShowNotices()
    {
        notices.Visibility = data.Pending.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        if (data.Pending.Count == 0) { notices.Content = null; return; }
        var column = new StackPanel { Spacing = 8, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var post in data.Pending)
        {
            var open = new OpenGrindButton(OpenGrindButton.Words("Open the feed", size: OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            open.Click += (_, _) => app.Show(AppModel.Section.Feed);
            column.Children.Add(new NoticeBar(NoticeBar.ToneKind.Quiet, post.Text, open));
        }
        notices.Content = column;
    }
}

/// How Home's columns share the page. Pure, so it is tested without a window.
public sealed record HomeLayout
{
    /// The lists and the company box go under the questions, side by side: beside them the questions' names would be cut.
    public bool IsStacked { get; }
    public double Rail { get; }
    public double Gap { get; }
    /// The room for the companies on a question's row. The name has the rest.
    public double CompanyWidth { get; }

    public HomeLayout(double width)
    {
        IsStacked = width < 960;
        var isWide = width > 1500;
        Rail = isWide ? 340 : 328;
        Gap = isWide ? 84 : 56;
        var row = IsStacked ? width : width - Rail - Gap;
        CompanyWidth = isWide ? 330 : Math.Min(236, Math.Round(row * 0.34));
    }
}

/// The questions, the short lists and the company box: the last two beside the questions, or under them side by side. The three stay in
/// this panel whatever the width, since a view here can't move to another container.
public sealed partial class HomeColumns : Panel
{
    private const double RailGap = 34, StackedGap = 40;
    private readonly FrameworkElement questions, lists, interview;
    private HomeLayout layout = new(1000);

    public HomeColumns(FrameworkElement questions, FrameworkElement lists, FrameworkElement interview)
    {
        (this.questions, this.lists, this.interview) = (questions, lists, interview);
        Children.Add(questions);
        Children.Add(lists);
        Children.Add(interview);
    }

    public void Set(HomeLayout layout)
    {
        this.layout = layout;
        InvalidateMeasure();
    }

    private (double Questions, double Side) Widths(double width) =>
        layout.IsStacked ? (width, Math.Max(0, (width - StackedGap) / 2)) : (Math.Max(0, width - layout.Rail - layout.Gap), layout.Rail);

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : 1000;
        var (wide, side) = Widths(width);
        questions.Measure(new Size(wide, double.PositiveInfinity));
        lists.Measure(new Size(side, double.PositiveInfinity));
        interview.Measure(new Size(side, double.PositiveInfinity));
        var (q, l, i) = (questions.DesiredSize.Height, lists.DesiredSize.Height, interview.DesiredSize.Height);
        return new Size(width, layout.IsStacked ? q + RailGap + Math.Max(l, i) : Math.Max(q, l + RailGap + i));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (wide, side) = Widths(finalSize.Width);
        var (q, l, i) = (questions.DesiredSize.Height, lists.DesiredSize.Height, interview.DesiredSize.Height);
        questions.Arrange(new Rect(0, 0, wide, q));
        if (layout.IsStacked)
        {
            lists.Arrange(new Rect(0, q + RailGap, side, l));
            interview.Arrange(new Rect(side + StackedGap, q + RailGap, side, i));
        }
        else
        {
            lists.Arrange(new Rect(finalSize.Width - side, 0, side, l));
            interview.Arrange(new Rect(finalSize.Width - side, l + RailGap, side, i));
        }
        return finalSize;
    }
}

/// A question on Home: whether you've done it, its name, who asks it and how hard it is. The whole row opens it.
public sealed partial class HomeQuestionRow : PlainButton
{
    public const double Inset = 12;
    private readonly AppModel app;
    private readonly CatalogRepository.ExploreRow row;
    private readonly ContentPresenter glyph = new() { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly TextBlock title;
    private readonly TextBlock companies;
    private readonly ColumnDefinition companyColumn = new();
    private (QuestionStatus Status, bool Done)? shown;

    public HomeQuestionRow(AppModel app, CatalogRepository.ExploreRow row, double companyWidth, bool isFirst)
    {
        this.app = app;
        this.row = row;
        title = Ui.Text(row.Title, 14.5, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.17, 14.5);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        companies = Ui.Text("", 13, Palette.Label2);
        companies.MaxLines = 1;
        companies.VerticalAlignment = VerticalAlignment.Center;
        var pill = new DifficultyPill(row.Level) { VerticalAlignment = VerticalAlignment.Center };
        var line = new Grid { ColumnSpacing = 14, Padding = new Thickness(Inset, 0, Inset, 0) };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(companyColumn);
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
        Grid.SetColumn(title, 1);
        Grid.SetColumn(companies, 2);
        Grid.SetColumn(pill, 3);
        line.Children.Add(glyph);
        line.Children.Add(title);
        line.Children.Add(companies);
        line.Children.Add(pill);
        var rule = Hairline.Make();
        rule.VerticalAlignment = VerticalAlignment.Top;
        rule.Margin = new Thickness(46, 0, Inset, 0);
        rule.Visibility = isFirst ? Visibility.Collapsed : Visibility.Visible;
        var face = new Border { CornerRadius = new CornerRadius(10), Child = line };
        var stack = new Grid { Height = 52 };
        stack.Children.Add(face);
        stack.Children.Add(rule);
        Content = stack;
        Click += (_, _) => app.OpenQuestion(row.Id);
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering ? Palette.Raised : null;
            rule.Opacity = hovering ? 0 : 1;
        });
        CompanyWidth = companyWidth;
        ShowStatus();
    }

    /// As many whole names as there is room for: none is cut in the middle.
    public double CompanyWidth
    {
        set
        {
            companyColumn.Width = new GridLength(value);
            companies.Text = ExploreLayout.WholeNames(row.Companies, value, t => DropdownMetrics.TextWidth(t, 13));
        }
    }

    public void ShowStatus()
    {
        var done = app.IsDone(row.Id);
        var status = app.Status(row.Id);
        if (done && !status.IsSolved) status = QuestionStatus.Solved;
        if (shown == (status, done)) return;
        shown = (status, done);
        glyph.Content = StatusGlyph.Make(status, reported: false, size: 18);
        title.Foreground = done ? Palette.Label3 : Palette.Label;
        title.FontWeight = Typefaces.Weight(done ? FontWeights.Medium : FontWeights.SemiBold);
        AutomationProperties.SetName(this, string.Join(", ", new[] { row.Title, status.Title, ExploreText.Level(row.Level), row.Companies.Length == 0 ? "" : $"asked at {row.Companies}" }.Where(t => t.Length > 0)));
    }
}

/// A bar where words are coming.
internal static class PlaceholderBar
{
    public static Border Make(double width, double height) => new()
    {
        Width = width, Height = height, CornerRadius = new CornerRadius(height / 2), Background = Palette.Raised2, HorizontalAlignment = HorizontalAlignment.Left,
        VerticalAlignment = VerticalAlignment.Center,
    };
}

/// A row that is coming, the size of the one it stands for.
internal sealed partial class HomeRowPlaceholder : Grid
{
    private static readonly double[] names = [140, 86, 72, 132, 150, 118, 296, 104, 156, 146];
    private readonly ColumnDefinition companyColumn = new();
    private readonly Border companies;
    private readonly double wanted;

    public HomeRowPlaceholder(int index, double companyWidth)
    {
        Height = 52;
        wanted = 150 + index * 23 % 60;
        var line = new Grid { ColumnSpacing = 14, Padding = new Thickness(HomeQuestionRow.Inset, 0, HomeQuestionRow.Inset, 0) };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(companyColumn);
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
        var name = PlaceholderBar.Make(names[index % names.Length], 11);
        companies = PlaceholderBar.Make(wanted, 11);
        var pill = PlaceholderBar.Make(56, 20);
        SetColumn(name, 1);
        SetColumn(companies, 2);
        SetColumn(pill, 3);
        line.Children.Add(new Ellipse { Width = 18, Height = 18, Stroke = Palette.Glyph3, StrokeThickness = 1.5, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Left });
        line.Children.Add(name);
        line.Children.Add(companies);
        line.Children.Add(pill);
        Children.Add(line);
        if (index > 0)
        {
            var rule = Hairline.Make();
            rule.VerticalAlignment = VerticalAlignment.Top;
            rule.Margin = new Thickness(46, 0, HomeQuestionRow.Inset, 0);
            Children.Add(rule);
        }
        AutomationProperties.SetAccessibilityView(this, AccessibilityView.Raw);
        CompanyWidth = companyWidth;
    }

    public double CompanyWidth
    {
        set
        {
            companyColumn.Width = new GridLength(value);
            companies.Width = Math.Min(value, wanted);
        }
    }
}

internal static class ListRingPlaceholder
{
    public static Grid Make()
    {
        var row = new Grid { Height = 51, ColumnSpacing = 13, Padding = new Thickness(10, 0, 10, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var ring = new Grid { Width = 34, Height = 34 };
        ListRing.Add(ring, 34, 2.6, ListRing.Track, 0);
        var words = Ui.Column(8, PlaceholderBar.Make(112, 11), PlaceholderBar.Make(146, 9));
        words.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(words, 1);
        row.Children.Add(ring);
        row.Children.Add(words);
        AutomationProperties.SetAccessibilityView(row, AccessibilityView.Raw);
        return row;
    }
}

/// A part's heading, one line beside it, and at the end of the row where it leads.
public sealed partial class HomeHeading : UserControl
{
    public HomeHeading(string title, string? line = null, FrameworkElement? trailing = null)
    {
        IsTabStop = false;
        var heading = Ui.Text(title, 17, Palette.Label, FontWeights.SemiBold);
        heading.CharacterSpacing = Font.Tracking(-0.37, 17);
        heading.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetHeadingLevel(heading, AutomationHeadingLevel.Level2);
        var row = new Grid { Height = 24, ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(heading);
        if (line is not null)
        {
            var words = Ui.Text(line, 13, Palette.Label2);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            // On the heading's baseline.
            words.Margin = new Thickness(0, 3, 0, 0);
            Grid.SetColumn(words, 1);
            row.Children.Add(words);
        }
        if (trailing is not null)
        {
            trailing.VerticalAlignment = VerticalAlignment.Center;
            trailing.Margin = new Thickness(0, 3, 0, 0);
            Grid.SetColumn(trailing, 2);
            row.Children.Add(trailing);
        }
        Content = row;
    }
}

/// A few words that lead somewhere.
public sealed partial class HomeLink : PlainButton
{
    public HomeLink(string title, Action action)
    {
        var words = Ui.Text(title, 13, Palette.AccentText, FontWeights.Medium);
        Microsoft.UI.Xaml.Documents.Typography.SetNumeralAlignment(words, FontNumeralAlignment.Tabular);
        Content = words;
        HorizontalAlignment = HorizontalAlignment.Left;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (hovering, pressed) => words.Opacity = pressed ? 0.6 : hovering ? 0.85 : 1);
    }
}

/// A Random button's words: the crossed arrows in the accent, then what it picks.
public static class RandomLabel
{
    public static StackPanel Make(string title, OpenGrindButton.Size size = OpenGrindButton.Size.Regular) =>
        Ui.Row(7, Ui.Image("shuffle", 12, Palette.AccentText), OpenGrindButton.Words(title, size: size));
}

/// A page's last line: the kinds of round it has no place for, in quiet words. `open` is the one shown under the line, on Lists.
public sealed partial class AlsoHere : UserControl
{
    public AlsoHere(IReadOnlyList<HomeFile.Round> rounds, Action<HomeFile.Round> choose, string? open = null)
    {
        IsTabStop = false;
        var row = new StackPanel { Orientation = Orientation.Horizontal };
        var lead = Ui.Text("Also here", 13, Palette.Label3);
        lead.Margin = new Thickness(0, 0, 12, 0);
        row.Children.Add(lead);
        foreach (var round in rounds)
        {
            if (row.Children.Count > 1)
            {
                var dot = Ui.Text("·", 13, Palette.Glyph3);
                dot.Margin = new Thickness(9, 0, 9, 0);
                AutomationProperties.SetAccessibilityView(dot, AccessibilityView.Raw);
                row.Children.Add(dot);
            }
            var isOn = round.Id == open;
            var words = Ui.Text(round.Name, 13, isOn ? Palette.Label : Palette.Label2, FontWeights.Medium);
            var word = new PlainButton { Content = words, HorizontalAlignment = HorizontalAlignment.Left };
            word.Click += (_, _) => choose(round);
            Hover.Track(word, (hovering, _) => words.Foreground = isOn || hovering ? Palette.Label : Palette.Label2);
            AutomationProperties.SetName(word, round.Name);
            if (isOn) AutomationProperties.SetItemStatus(word, "Selected");
            row.Children.Add(word);
        }
        Content = row;
    }
}

/// What a tab of Home shows, read once.
public sealed record HomeData
{
    public List<CatalogRepository.ExploreRow> Rows { get; init; } = [];
    /// How many questions the round has.
    public int Total { get; init; }
    /// Read with the catalog open, so no rows means the catalog has none, not that it isn't here yet.
    public bool IsRead { get; init; }
    public List<PendingPost> Pending { get; init; } = [];

    /// A post of yours that others can't see yet, and why. Two about one company read the same, so each is known by its post.
    public sealed record PendingPost(int Id, string Text);

    public static HomeData Read(AppModel app, HomeFile.Round round)
    {
        var data = new HomeData { Pending = PendingPosts(app) };
        if (app.CatalogWait is not null) return data;
        if (app.Repo is not { } repo) return data with { IsRead = true };
        return data with { IsRead = true, Rows = repo.HomeRows(round, app.WorkFacts.Done), Total = repo.QuestionCountOf(round) };
    }

    /// Up to two posts of yours that are being checked or haven't gone yet.
    public static List<PendingPost> PendingPosts(AppModel app) =>
    [
        .. app.Progress.MyPosts.Where(p => p.Status is "held" or "unsent").Take(2).Select(post =>
        {
            var company = app.CompanyName(post.Experience.Company);
            return new PendingPost(post.Experience.Id, post.Status == "held"
                ? $"Your post about {company} is being checked. Only you can see it until then."
                : $"Your post about {company} is saved on this PC and sends when OpenGrind can be reached.");
        }),
    ];
}
