using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;
using Windows.Foundation;

namespace OpenGrind.App;

/// The interview feed: one column of posts, newest first, grouped by week and then by month. It starts on your companies (the goal's and the
/// pinned ones) when there are any, and narrows by the kind of round and the level. A post opens its own page, where its rounds' notes are.
public sealed partial class FeedView : UserControl
{
    private readonly AppModel app;
    private FeedFilter filter;

    private readonly ContentPresenter root = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter chipsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentPresenter postsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private bool builtList;

    /// The column's width at most: a card's questions and tip read in one glance.
    public const double ColumnWidth = 760;

    public FeedView(AppModel app)
    {
        this.app = app;
        // Coming back to the feed finds the narrowing it was left on.
        filter = new FeedFilter
        {
            Scope = FeedScopeWords.Parse(app.Memo("scope")) ?? (app.YourCompanies.Count == 0 ? FeedFilter.ScopeKind.All : FeedFilter.ScopeKind.Yours),
            Kind = FeedKindWords.Parse(app.Memo("kind")),
            Level = app.Memo("level"),
        };
        Content = root;
        IsTabStop = false;
        Build();
        WhileShown.Attach(this, app, Changed);
    }

    private HashSet<string> Yours => app.YourCompanies;
    private List<Experience> InScope => filter.InScope(app.Feed, Yours, app.SavedFeed);
    private List<Experience> Posts => filter.Posts(app.Feed, Yours, app.SavedFeed);

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AppModel.CatalogRevision):
                Build();
                break;
            case nameof(AppModel.Progress):
                if (app.Feed.Count == 0 == builtList) Build(); else Render();
                break;
        }
    }

    /// The page: the empty feed's note, or the column of posts.
    private void Build()
    {
        if (app.Feed.Count == 0)
        {
            builtList = false;
            var share = ShareUi.Button("Share your interview", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium, () => app.Show(AppModel.Section.Share));
            var header = Header();
            header.Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 0);
            var note = new EmptyNote("waveform.path.ecg", "No interviews shared yet",
                "The feed shows interviews people share here: the rounds, and the questions in each. Yours could be the first.", share);
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(2, GridUnitType.Star) });
            Grid.SetRow(note, 2);
            grid.Children.Add(header);
            grid.Children.Add(note);
            root.Content = grid;
            return;
        }
        builtList = true;
        chipsHost.Margin = new Thickness(0, 14, 0, 0);
        var column = new StackPanel { MaxWidth = ColumnWidth, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.Add(Header());
        column.Children.Add(chipsHost);
        column.Children.Add(postsHost);
        var pad = new Grid { Padding = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 36) };
        pad.Children.Add(column);
        pad.SizeChanged += (_, e) => column.Width = Math.Max(0, Math.Min(ColumnWidth, e.NewSize.Width - 2 * Metrics.PageMargin));
        var scroller = new ScrollViewer { Content = pad, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled };
        scroller.Keeps(app, "scrollY.feed");
        root.Content = scroller;
        Render();
    }

    private FrameworkElement Header()
    {
        var title = new ScreenTitle("Interviews") { HorizontalAlignment = HorizontalAlignment.Left };
        var label = OpenGrindButton.Label("plus", "Share yours", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        var share = new OpenGrindButton(label, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium) { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
        share.Click += (_, _) => app.Show(AppModel.Section.Share);
        TopRow.Register(share);
        CaptionArea.KeepClear(share);
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(share, 1);
        row.Children.Add(title);
        row.Children.Add(share);
        return row;
    }

    /// The narrowing changed: the memo follows, and the page draws again.
    private void SetFilter(FeedFilter to)
    {
        var scopeChanged = to.Scope != filter.Scope;
        filter = to;
        if (scopeChanged) filter = filter.KeepOnlyWhatIsIn(InScope);
        app.SetMemo("scope", filter.Scope.Raw());
        app.SetMemo("kind", filter.Kind?.Raw());
        app.SetMemo("level", filter.Level);
        Render();
    }

    private void Render()
    {
        if (!builtList) return;
        chipsHost.Content = Chips();
        var posts = Posts;
        if (posts.Count == 0)
        {
            var note = NoteFor(InScope);
            note.Margin = new Thickness(0, 24, 0, 0);
            postsHost.Content = note;
            return;
        }
        var stack = new StackPanel { Spacing = 8, Margin = new Thickness(0, 6, 0, 0) };
        foreach (var group in FeedFilter.Groups(posts))
        {
            stack.Children.Add(new SectionLabel(group.Title) { Margin = new Thickness(0, 14, 0, 2) });
            foreach (var post in group.Posts)
            {
                var id = post.Id;
                stack.Children.Add(new FeedCard(app, post, open: () => app.Open(new AppModel.Route.Experience(id))));
            }
        }
        postsHost.Content = stack;
    }

    private FrameworkElement Chips()
    {
        var row = new WrappingRow(6);
        foreach (var scope in new[] { FeedFilter.ScopeKind.Yours, FeedFilter.ScopeKind.All })
            row.Children.Add(new ShareChip(scope.Title(), filter.Scope == scope, () => SetFilter(filter with { Scope = scope })));
        foreach (var kind in FeedFilter.Kinds)
            row.Children.Add(new ShareChip(kind.Title(), filter.Kind == kind, () => SetFilter(filter with { Kind = filter.Kind == kind ? null : kind })));
        row.Children.Add(LevelMenu());
        var saved = filter.Scope == FeedFilter.ScopeKind.Saved;
        row.Children.Add(new ShareChip(FeedFilter.ScopeKind.Saved.Title(), saved,
            () => SetFilter(filter with { Scope = saved ? (Yours.Count == 0 ? FeedFilter.ScopeKind.All : FeedFilter.ScopeKind.Yours) : FeedFilter.ScopeKind.Saved }),
            saved ? "bookmark.fill" : "bookmark"));
        return row;
    }

    private FrameworkElement LevelMenu()
    {
        var levels = FeedFilter.Levels(InScope);
        List<DropdownItem> items = [new DropdownItem(null, "Any level"), .. levels.Select(l => new DropdownItem(l, l))];
        var on = filter.Level is not null;
        var color = on ? Palette.AccentText : Palette.Label2;
        var words = Ui.Text(filter.Level ?? "Any level", 12.5, color, on ? FontWeights.SemiBold : FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.MaxLines = 1;
        var chevron = Ui.Image("chevron.down", 8.5, color);
        chevron.FontWeight = FontWeights.Bold;
        var face = new Border
        {
            Height = 28, Padding = new Thickness(12, 0, 12, 0), CornerRadius = new CornerRadius(14), Child = Ui.Row(5, words, chevron),
            Background = on ? Palette.AccentTint : new SolidColorBrush(Microsoft.UI.Colors.Transparent), BorderBrush = on ? Palette.AccentRing : Palette.Line2,
            BorderThickness = new Thickness(1),
        };
        return new Dropdown("Feed level", items, filter.Level, picked => SetFilter(filter with { Level = picked as string }), listWidth: 160,
            filterable: levels.Count > 10, face: face, chrome: false);
    }

    /// Why this view has no posts, and the way out.
    private FrameworkElement NoteFor(List<Experience> inScope)
    {
        FrameworkElement Show(string icon, string title, string message, string button, Action action) =>
            new EmptyNote(icon, title, message, ShareUi.Button(button, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular, action));
        void ShowAll() => SetFilter(filter with { Scope = FeedFilter.ScopeKind.All });
        if (filter.Scope == FeedFilter.ScopeKind.Saved && inScope.Count == 0)
            return Show("bookmark", "Nothing saved yet", "Save a post from its page and it waits here.", "Show all posts", ShowAll);
        if (filter.Scope == FeedFilter.ScopeKind.Yours && Yours.Count == 0)
            return Show("pin", "No companies of yours yet", "Set a goal for a company, or pin one from its page, and its interviews gather here.", "Show all posts", ShowAll);
        if (inScope.Count == 0)
            return Show("pin", "Nothing from your companies yet", "Their interviews show here as people share them.", "Show all posts", ShowAll);
        return Show("line.3.horizontal.decrease", "No posts match", "Nothing in this view has that kind of round or level.", "Clear filters",
            () => SetFilter(filter with { Kind = null, Level = null }));
    }
}

public sealed partial class AppModel
{
    /// The companies the feed starts on: the goal's, then the pinned ones.
    public HashSet<string> YourCompanies =>
        [.. progress.PinnedCompanies.Concat(progress.Goal?.Company is { Length: > 0 } goal ? [goal] : Array.Empty<string>())];
}

/// A post in the feed: the company and level, how long ago; then the questions asked, "1 new" for ones the catalog doesn't have yet, and the number
/// of rounds.
public sealed partial class FeedRow : UserControl
{
    /// The hover's reach past the text on each side.
    public const double Inset = 12;

    /// `time` is "now" for the share page's preview. `showsCompany` is off on a company's own page, where every row would repeat its name.
    public FeedRow(AppModel app, Experience experience, bool selected = false, string? time = null, bool showsCompany = true, Action? action = null)
    {
        var face = new Border { Padding = new Thickness(Inset, 11, Inset, 11), CornerRadius = new CornerRadius(10), Child = new FeedRowContent(app, experience, time, showsCompany) };
        var ring = new Border { CornerRadius = new CornerRadius(10), BorderBrush = Palette.AccentRing, BorderThickness = new Thickness(1), IsHitTestVisible = false, Visibility = selected ? Visibility.Visible : Visibility.Collapsed };
        var layers = new Grid();
        layers.Children.Add(face);
        layers.Children.Add(ring);
        var button = new PlainButton { Content = layers };
        var hovering = false;
        Hover.Track(button, (h, _) => { hovering = h; RowBackground.Paint(face, selected, hovering); });
        button.Click += (_, _) => action?.Invoke();
        RowBackground.Paint(face, selected, false);
        // RowBackground outlines a selected row; the feed's own ring replaces it.
        face.BorderBrush = null;
        face.BorderThickness = new Thickness(0);
        Content = button;
        IsTabStop = false;
        if (selected) AutomationProperties.SetItemStatus(button, "Selected");
    }
}

/// The two lines of a feed row, without the row's button and background.
public sealed partial class FeedRowContent : UserControl
{
    private readonly AppModel app;
    private readonly Experience experience;
    private readonly bool wraps;
    private readonly ContentPresenter summaryHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private List<FrameworkElement> fits = [];

    /// `wraps`: the questions may take two lines: the share page's narrow preview, where one line shows barely a name.
    public FeedRowContent(AppModel app, Experience experience, string? time = null, bool showsCompany = true, bool wraps = false)
    {
        this.app = app;
        this.experience = experience;
        this.wraps = wraps;
        var first = new Grid { ColumnSpacing = 10 };
        var left = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        if (showsCompany)
        {
            var name = app.CompanyName(experience.Company);
            left.Children.Add(new CompanyTile(name, 26));
            var company = Ui.Text(name, 13, Palette.Label, FontWeights.SemiBold);
            company.MaxLines = 1;
            company.TextTrimming = TextTrimming.CharacterEllipsis;
            company.VerticalAlignment = VerticalAlignment.Center;
            company.Help(name);
            left.Children.Add(company);
            if (experience.Rank() is { } rank)
            {
                var words = Ui.Text(rank, 12, Palette.Label3);
                words.MaxLines = 1;
                words.TextTrimming = TextTrimming.CharacterEllipsis;
                words.VerticalAlignment = VerticalAlignment.Center;
                words.Help(rank);
                left.Children.Add(words);
            }
        }
        else
        {
            var rank = experience.Rank() ?? "Interview";
            var words = Ui.Text(rank, 13, Palette.Label, FontWeights.SemiBold);
            words.MaxLines = 1;
            words.VerticalAlignment = VerticalAlignment.Center;
            words.Help(rank);
            left.Children.Add(words);
        }
        first.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        first.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        left.VerticalAlignment = VerticalAlignment.Center;
        first.Children.Add(left);
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        if (app.IsMine(experience.Id)) right.Children.Add(new Tag("Yours"));
        var ago = Ui.Text(time ?? Ago.Day(experience.PostedAt), 11.5, Palette.Label3);
        ago.Help(Format.DateTime(experience.PostedAt));
        right.Children.Add(ago);
        Grid.SetColumn(right, 1);
        first.Children.Add(right);

        summaryHost.Margin = new Thickness(showsCompany ? 36 : 0, 0, 0, 0);
        var column = new StackPanel { Spacing = 5 };
        column.Children.Add(first);
        column.Children.Add(summaryHost);
        Content = column;
        IsTabStop = false;
        Summary();
        if (!wraps) summaryHost.SizeChanged += (_, e) => Fit(e.NewSize.Width);
    }

    private static Run Dot() => new() { Text = "  ·  ", Foreground = Palette.Glyph3 };
    private static Run Part(string text, Brush color) => new() { Text = text, Foreground = color };

    /// The questions, whole names only while they fit, then how many more, then just how many; "1 new" and the round count always show.
    private void Summary()
    {
        var titles = QuestionTitles();
        var added = experience.NewQuestionCount();
        if (wraps)
        {
            // A narrow preview gives each question its own line, so no dot is left at the end of one or at the start of the next.
            var stack = new StackPanel { Spacing = 1 };
            var shown = titles.Take(3).ToList();
            foreach (var title in shown) stack.Children.Add(Line(title, Palette.Label2, title));
            if (titles.Count > shown.Count) stack.Children.Add(Line($"and {titles.Count - shown.Count} more", Palette.Label3, null));
            var tail = new TextBlock { MaxLines = 1 };
            Font.Ui(tail, 12);
            if (added > 0) { tail.Inlines.Add(Part($"{added} new", Palette.AccentText)); tail.Inlines.Add(Dot()); }
            tail.Inlines.Add(Part(experience.RoundCountText(), Palette.Label3));
            if (added > 0) tail.Help(NewHelp(added));
            stack.Children.Add(tail);
            summaryHost.Content = stack;
            return;
        }
        // Every name, then one fewer each time, then the count, so no name is cut. A post's lone round name, which is short, is the only one
        // that can give up its end.
        fits = [];
        foreach (var shown in NamesShown(titles.Count))
        {
            var block = new TextBlock { MaxLines = 1 };
            Font.Ui(block, 12);
            if (titles.Count > 0)
            {
                for (var i = 0; i < shown; i++)
                {
                    if (i > 0) block.Inlines.Add(Dot());
                    block.Inlines.Add(Part(titles[i], Palette.Label2));
                }
            }
            if (titles.Count > shown) { block.Inlines.Add(Dot()); block.Inlines.Add(Part($"and {titles.Count - shown} more", Palette.Label3)); }
            NewAndRounds(block, added, afterSomething: titles.Count > 0);
            if (shown == 1) block.TextTrimming = TextTrimming.CharacterEllipsis;
            block.Help(string.Join(", ", titles));
            fits.Add(block);
        }
        if (CountInsteadOfNames(titles, experience.QuestionIDs) is { } countWords)
        {
            var block = new TextBlock { MaxLines = 1 };
            Font.Ui(block, 12);
            block.Inlines.Add(Part(countWords, Palette.Label2));
            NewAndRounds(block, added, afterSomething: true);
            block.Help(string.Join(", ", titles));
            fits.Add(block);
        }
        summaryHost.Content = fits[0];
    }

    private static TextBlock Line(string text, Brush color, string? help)
    {
        var block = Ui.Text(text, 12, color);
        block.MaxLines = 1;
        block.TextTrimming = TextTrimming.CharacterEllipsis;
        if (help is not null) block.Help(help);
        return block;
    }

    private void NewAndRounds(TextBlock block, int added, bool afterSomething)
    {
        if (added > 0)
        {
            if (afterSomething) block.Inlines.Add(Dot());
            block.Inlines.Add(Part($"{added} new", Palette.AccentText));
        }
        block.Inlines.Add(Dot());
        block.Inlines.Add(Part(experience.RoundCountText(), Palette.Label3));
    }

    /// The first of the tries that fits the line.
    private void Fit(double width)
    {
        if (fits.Count == 0 || width <= 0) return;
        foreach (var candidate in fits)
        {
            candidate.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            if (candidate.DesiredSize.Width <= width) { if (!ReferenceEquals(summaryHost.Content, candidate)) summaryHost.Content = candidate; return; }
        }
        summaryHost.Content = fits[^1];
    }

    /// What the row says when not even one whole name fits. A post with no questions of its own shows a round's name, which isn't a question
    /// to count.
    public static string? CountInsteadOfNames(List<string> titles, List<string> questionIDs) =>
        titles.Count == 0 || questionIDs.Count == 0 ? null : Format.Count(titles.Count, "question");

    /// What "1 new" means, on the word itself.
    public static string NewHelp(int count) => count == 1 ? "1 question here isn't in Explore yet" : $"{count} questions here aren't in Explore yet";

    /// How many names each try at the one line shows, most first. Always one try, even with no names.
    public static List<int> NamesShown(int count) => [.. Enumerable.Range(0, Math.Max(count, 1)).Select(i => Math.Max(count, 1) - i)];

    /// The question names, each once; a post with none of its own says what its first round was.
    private List<string> QuestionTitles()
    {
        var titles = new List<string>();
        foreach (var id in experience.QuestionIDs)
        {
            var title = app.Entry(id)?.Title ?? app.CompanyName(id);
            if (!titles.Contains(title)) titles.Add(title);
        }
        if (titles.Count == 0 && experience.NewQuestionCount() == 0) titles.Add(experience.Rounds.Count > 0 ? RoundWords.Title(experience.Rounds[0]) : "Interview");
        return titles;
    }
}
