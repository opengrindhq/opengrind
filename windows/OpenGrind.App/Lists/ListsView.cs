using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Windows.Foundation;
#endif

namespace OpenGrind.App;

/// The Lists page: a card for each list that is yours or that we pick for your rounds, then every curated list by round, one line each.
public sealed partial class ListsView
{
    /// What the cards are, in the order they stand. `cards` is all of them, shown or behind See all.
    public static string Line(IReadOnlyList<HomeFile.Card> cards)
    {
        var picks = cards.Any(c => c.Kind == HomeFile.CardKind.Pick);
        var yours = cards.Any(c => c.Kind is not (HomeFile.CardKind.Pick or HomeFile.CardKind.Goal));
        if (cards.Any(c => c.Kind == HomeFile.CardKind.Goal))
            return !picks ? "Your goal first, then pinned lists, then lists you made" : yours ? "Your goal first, then your lists and our picks" : "Your goal first, then our picks for your rounds";
        if (!yours) return "One list for each of your rounds";
        return picks ? "Your lists first, then our picks for your rounds" : "Pinned lists first, then lists you made";
    }

    /// How many cards stand side by side.
    public static int CardColumns(double width) => width < 720 ? 2 : 3;

    /// A card's squares: small for a long list, larger for a short one, and never more than five lines.
    public static SquareGrid CardGrid(int count) => new(count <= 50 ? 13 : 9, 3, 5);
}

#if !OG_PURE
public sealed partial class ListsView : UserControl
{
    private const string AllCardsMemo = "allCards", FoldedMemo = "alsoOpen";
    private readonly AppModel app;
    /// Read when the page appears and when what it is made from changes, never on a plain redraw.
    private ListsPageData data;
    private readonly ContentPresenter heading = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 24, 0, 0) };
    private readonly EqualRows cards = new(14, 14) { Margin = new Thickness(0, 12, 0, 0) };
    private readonly StackPanel groups = new() { Margin = new Thickness(0, 26, 0, 0) };
    private readonly StackPanel page;
    private readonly ScrollViewer scroller;
    private readonly OpenGrindButton make = new(PlusLabel.Make("New list"), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Page);

    public ListsView(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        make.HorizontalAlignment = HorizontalAlignment.Right;
        make.VerticalAlignment = VerticalAlignment.Center;
        make.Click += (_, _) => app.ListSheet = new ListSheet.Combine();
        AutomationProperties.SetName(make, "New list");
        TopRow.Register(make);
        CaptionArea.KeepClear(make);
        var top = new Grid();
        top.Children.Add(new ScreenTitle("Lists"));
        top.Children.Add(make);
        page = Ui.Column(0, top, new PreparingLine(app) { Margin = new Thickness(0, 4, 0, 0) }, heading, cards, groups);
        page.Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, Metrics.PageMargin);
        page.SizeChanged += (_, e) => cards.Columns = CardColumns(e.NewSize.Width);
        scroller = new ScrollViewer
        {
            Content = page, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        scroller.Keeps(app, "scrollY.lists");
        Content = scroller;
        var preparing = app.Settings.Preparing;
        data = ListsPageData.Read(app);
        WhileShown.Attach(this, app, (_, e) =>
        {
            if (e.PropertyName == nameof(AppModel.Settings) && app.Settings.Preparing.Equals(preparing)) return;
            if (e.PropertyName is not (nameof(AppModel.CatalogRevision) or nameof(AppModel.Settings) or nameof(AppModel.Progress))) return;
            preparing = app.Settings.Preparing;
            if (e.PropertyName != nameof(AppModel.Progress)) data = ListsPageData.Read(app);
            Show();
        });
        // Going back from a list that is deleted makes this page a moment before the list goes, and nothing is heard until the page shows.
        Loaded += (_, _) => { if (!ReferenceEquals(shown, app.Progress)) Show(); };
        Show();
    }

    /// Your lists, pins and marks as the page last drew them.
    private LocalProgress? shown;

    private void Show()
    {
        shown = app.Progress;
        make.IsEnabled = !app.ProgressIsReadOnly;
        ShowCards();
        ShowGroups();
    }

    // Cards

    /// The cards, from lists that are there: a goal, a pin or a pick can name one that has gone.
    private List<HomeFile.Card> Shelf() =>
        HomeFile.Shelf(app.GoalList?.Id, [.. app.Progress.PinnedLists.Where(id => app.List(id) is not null)], [.. app.Progress.MyLists.Select(l => l.Id)], data.Picks);

    private void ShowCards()
    {
        var shelf = Shelf();
        var showsAll = app.Memo(AllCardsMemo) == "1";
        HomeLink? all = null;
        if (shelf.Count > HomeFile.CardsShown)
            all = new HomeLink(showsAll ? "Show fewer" : $"See all {shelf.Count:N0}", () => { app.SetMemo(AllCardsMemo, showsAll ? null : "1"); ShowCards(); });
        heading.Content = shelf.Count == 0 ? null : new HomeHeading("For you", Line(shelf), all);
        heading.Visibility = cards.Visibility = shelf.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        cards.Children.Clear();
        foreach (var card in showsAll ? shelf : shelf.Take(HomeFile.CardsShown))
            if (app.List(card.Id) is { } list) cards.Children.Add(new ListCard(app, list, card.Kind, data.Rounds));
    }

    // Every list

    private void ShowGroups()
    {
        groups.Children.Clear();
        foreach (var group in data.Open) groups.Children.Add(Group(group));
        if (data.Folded.Count == 0) return;
        // The groups that stay folded, and the lists of the one that was asked for, under the line that opens it.
        var open = data.Folded.FirstOrDefault(g => g.Rounds.FirstOrDefault() == app.Memo(FoldedMemo));
        var rounds = data.Folded.Select(g => g.Rounds.FirstOrDefault() is { } id ? HomeFile.Shared.RoundOf(id) : null).OfType<HomeFile.Round>().ToList();
        var also = Ui.Column(10, new AlsoHere(rounds, round =>
        {
            app.SetMemo(FoldedMemo, round.Id == open?.Rounds.FirstOrDefault() ? null : round.Id);
            ShowGroups();
            // They open at the page's end, under the window's edge: the page goes down to them.
            if (app.Memo(FoldedMemo) is not null) DispatcherQueue.TryEnqueue(ShowEnd);
        }, open?.Rounds.FirstOrDefault()));
        also.Margin = new Thickness(0, 18, 0, 0);
        if (open is not null)
        {
            var rows = Rows(open.Lists);
            rows.Margin = new Thickness(-8, 0, -8, 0);
            also.Children.Add(rows);
        }
        groups.Children.Add(Hairline.Make());
        groups.Children.Add(also);
    }

    /// Scrolls to the page's end, or to the last group's top where it is taller than the window. Its rows are laid out first: until then the
    /// page still ends where it did.
    private void ShowEnd()
    {
        if (groups.Children.LastOrDefault() is not FrameworkElement last) return;
        scroller.UpdateLayout();
        var top = last.TransformToVisual(page).TransformPoint(default).Y;
        scroller.ChangeView(null, Math.Min(scroller.ScrollableHeight, top), null);
    }

    private Grid Group(HomeFile.Group group)
    {
        var name = Ui.Text(group.Name, 14, Palette.Label, FontWeights.SemiBold);
        name.CharacterSpacing = Font.Tracking(-0.2, 14);
        name.TextWrapping = TextWrapping.Wrap;
        name.MaxLines = 2;
        name.LineHeight = 19;
        name.Margin = new Thickness(0, 15, 4, 0);
        AutomationProperties.SetHeadingLevel(name, AutomationHeadingLevel.Level2);
        var body = new Grid { Margin = new Thickness(0, 7, 0, 6) };
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(146) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var rows = Rows(group.Lists);
        Grid.SetColumn(rows, 1);
        body.Children.Add(name);
        body.Children.Add(rows);
        var line = Hairline.Make();
        line.VerticalAlignment = VerticalAlignment.Top;
        var all = new Grid();
        all.Children.Add(line);
        all.Children.Add(body);
        return all;
    }

    private AdaptiveGrid Rows(List<string> lists)
    {
        var rows = new AdaptiveGrid(212, 4, 0);
        foreach (var list in lists.Select(app.List).OfType<ListView>())
        {
            var row = new ListRingRow(app, list, inset: 8, gap: 12, marks: true);
            row.ContextFlyout = ListActions.Menu(app, list);
            rows.Children.Add(row);
        }
        return rows;
    }
}

/// A page button's words after a plus in the accent.
public static class PlusLabel
{
    public static StackPanel Make(string title)
    {
        var plus = Ui.Image("plus", 11.5, Palette.AccentText);
        plus.FontWeight = FontWeights.Bold;
        return Ui.Row(7, plus, OpenGrindButton.Words(title, size: OpenGrindButton.Size.Page));
    }
}

/// What the Lists page is made from, read once.
public sealed record ListsPageData(Dictionary<string, string> Rounds, List<string> Picks, List<HomeFile.Group> Open, List<HomeFile.Group> Folded)
{
    /// `Rounds` is each question's round, for what a list of yours says it holds.
    public static ListsPageData Read(AppModel app)
    {
        var file = HomeFile.Shared;
        var tabs = file.TabsFor(app.Settings.Preparing);
        var curated = app.AllLists.Where(l => !l.IsMine).ToList();
        var byId = curated.GroupBy(l => l.Id).ToDictionary(g => g.Key, g => g.First());
        var (open, folded) = file.GroupsOf([.. curated.Select(l => (l.Id, app.Category(l)))], tabs, (list, other) =>
            byId.TryGetValue(list, out var a) && byId.TryGetValue(other, out var b) && a.Items.Select(i => i.Id).ToHashSet().SetEquals(b.Items.Select(i => i.Id)));
        return new ListsPageData(app.RoundsOfCatalog, [.. HomeFile.PicksFor(tabs).Where(byId.ContainsKey)], open, folded);
    }
}

/// Views in columns of one width, those of a row as tall as its tallest.
public sealed partial class EqualRows(double spacing, double rowSpacing) : Panel
{
    private int columns = 3;

    public int Columns
    {
        set
        {
            if (value == columns) return;
            columns = value;
            InvalidateMeasure();
        }
    }

    private double Column(double width) => Math.Max(0, (width - spacing * (columns - 1)) / columns);

    private List<double> Heights()
    {
        var heights = new List<double>();
        for (var i = 0; i < Children.Count; i++)
        {
            if (i % columns == 0) heights.Add(0);
            heights[^1] = Math.Max(heights[^1], Children[i].DesiredSize.Height);
        }
        return heights;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsFinite(availableSize.Width) ? availableSize.Width : 900;
        foreach (var child in Children) child.Measure(new Size(Column(width), double.PositiveInfinity));
        var heights = Heights();
        return new Size(width, heights.Sum() + rowSpacing * Math.Max(0, heights.Count - 1));
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (column, heights, y) = (Column(finalSize.Width), Heights(), 0.0);
        for (var i = 0; i < Children.Count; i++)
        {
            if (i > 0 && i % columns == 0) y += heights[i / columns - 1] + rowSpacing;
            Children[i].Arrange(new Rect(i % columns * (column + spacing), y, column, heights[i / columns]));
        }
        return finalSize;
    }
}

/// A list at the top of the page: whose it is, its name, what it holds and how far along it is. The whole card opens it.
public sealed partial class ListCard : PlainButton
{
    /// `rounds` is each question's round.
    public ListCard(AppModel app, ListView list, HomeFile.CardKind kind, IReadOnlyDictionary<string, string> rounds)
    {
        var tally = app.Tally(list);
        var marks = app.Squares(list);
        var isGoal = kind == HomeFile.CardKind.Goal;
        var goal = isGoal ? app.Progress.Goal : null;
        var name = goal is null ? app.ShortName(list) : app.GoalName(goal);
        var daysLeft = goal?.Date is { } date ? GoalDays.Left(date) : null;
        var whose = list.IsMine ? "Your list" : app.RoundWords(list, rounds);
        var line = !list.IsMine ? HomeFile.Shared.Lists.GetValueOrDefault(list.Id)?.Card ?? list.List.Description
            : app.RoundWords(list, rounds) is { Length: > 0 } words ? words : "Nothing in it yet";

        var title = Ui.Text(name, 19, Palette.Label, new Windows.UI.Text.FontWeight(650));
        title.CharacterSpacing = Font.Tracking(-0.49, 19);
        title.LineHeight = 24;
        title.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        title.Margin = new Thickness(0, 3, 0, 0);
        var about = Ui.Text(line, 13, Palette.Label2);
        about.LineHeight = 16;
        about.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        about.Margin = new Thickness(0, 2, 0, 0);
        foreach (var text in new[] { title, about })
        {
            text.TextWrapping = TextWrapping.Wrap;
            text.MaxLines = 2;
            text.TextTrimming = TextTrimming.CharacterEllipsis;
        }
        var squares = new ListSquares(marks, ListsView.CardGrid(marks.Count)) { Margin = new Thickness(0, 16, 0, 0), VerticalAlignment = VerticalAlignment.Bottom };
        var foot = new Grid { Height = 15, Margin = new Thickness(0, 13, 0, 0) };
        var count = Ui.Text(Format.Count(tally.Total, "question"), 12.5, Palette.Label2);
        Typography.SetNumeralAlignment(count, FontNumeralAlignment.Tabular);
        foot.Children.Add(count);
        if (HomeProgress.DoneWords(tally.Done) is { } done)
        {
            var got = Ui.Text(done, 12.5, Palette.Positive, FontWeights.SemiBold);
            Typography.SetNumeralAlignment(got, FontNumeralAlignment.Tabular);
            got.HorizontalAlignment = HorizontalAlignment.Right;
            foot.Children.Add(got);
        }
        var column = new Grid();
        UIElement[] parts = [Heading(kind, whose, daysLeft), title, about, squares, foot];
        for (var i = 0; i < parts.Length; i++)
        {
            column.RowDefinitions.Add(new RowDefinition { Height = i == 3 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
            Grid.SetRow((FrameworkElement)parts[i], i);
            column.Children.Add(parts[i]);
        }

        var face = new Border
        {
            MinHeight = 168, Padding = new Thickness(18, 16, 18, 15), CornerRadius = new CornerRadius(14), Background = isGoal ? Palette.AccentTint : null,
            BorderBrush = isGoal ? Palette.AccentRing : Palette.Line2, BorderThickness = new Thickness(1), Child = column,
        };
        var ring = new Border { CornerRadius = new CornerRadius(17), Margin = new Thickness(-3), BorderBrush = Palette.AccentTint, BorderThickness = new Thickness(3), Opacity = 0 };
        Motion.Ease(ring, TimeSpan.FromMilliseconds(120));
        var layers = new Grid();
        layers.Children.Add(ring);
        layers.Children.Add(new Border { CornerRadius = new CornerRadius(14), Background = isGoal ? Palette.Panel : Palette.Card });
        layers.Children.Add(face);
        Content = layers;
        Click += (_, _) => app.Open(new AppModel.Route.List(list.Id));
        ContextFlyout = ListActions.Menu(app, list);
        Hover.Track(this, (hovering, _) =>
        {
            ring.Opacity = hovering ? 1 : 0;
            face.BorderBrush = isGoal || hovering ? Palette.AccentRing : Palette.Line2;
        });
        var mark = kind switch
        {
            HomeFile.CardKind.Goal => daysLeft is null ? "Your goal" : $"Your goal, {daysLeft}",
            HomeFile.CardKind.Pinned => "Pinned, " + whose,
            _ => whose,
        };
        AutomationProperties.SetName(this, string.Join(". ", new[] { name, mark, line, count.Text, HomeProgress.DoneWords(tally.Done) }.Where(w => !string.IsNullOrEmpty(w))));
    }

    private static Grid Heading(HomeFile.CardKind kind, string whose, string? daysLeft)
    {
        var isGoal = kind == HomeFile.CardKind.Goal;
        var words = Ui.Text(isGoal ? "Your goal" : whose, 12.5, isGoal ? Palette.AccentText : Palette.Label2, isGoal ? FontWeights.SemiBold : FontWeights.Medium);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { Height = 17 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (isGoal || kind == HomeFile.CardKind.Pinned)
        {
            var mark = Ui.Image(isGoal ? "flag.fill" : "pin.fill", 10.5, isGoal ? Palette.AccentText : Palette.Label3);
            mark.VerticalAlignment = VerticalAlignment.Center;
            mark.Margin = new Thickness(0, 0, 6, 0);
            row.Children.Add(mark);
        }
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        if (daysLeft is not null)
        {
            var left = Ui.Text(daysLeft, 12.5, Palette.Label2, FontWeights.Medium);
            Typography.SetNumeralAlignment(left, FontNumeralAlignment.Tabular);
            left.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(left, 2);
            row.Children.Add(left);
        }
        return row;
    }
}

/// A list's right-click menu on the Lists page: what its row in the sidebar offers.
public static class ListActions
{
    public static MenuFlyout Menu(AppModel app, ListView list)
    {
        var menu = new MenuFlyout();
        // Made as it opens: whether it is the goal or pinned may have changed since the page was drawn.
        menu.Opening += (_, _) =>
        {
            menu.Items.Clear();
            void Add(string text, Action action, bool saves = true)
            {
                var item = new MenuFlyoutItem { Text = text, IsEnabled = !saves || !app.ProgressIsReadOnly };
                item.Click += (_, _) => action();
                menu.Items.Add(item);
            }
            if (app.Progress.Goal is { } goal && goal.List == list.Id) GoalActions.Add(menu, app, goal);
            else
            {
                Add("Open", () => app.Open(new AppModel.Route.List(list.Id)), saves: false);
                Add(app.IsPinnedList(list.Id) ? "Unpin" : "Pin to the sidebar", () => app.TogglePinnedList(list.Id));
            }
            if (!list.IsMine) return;
            menu.Items.Add(new MenuFlyoutSeparator());
            Add("Rename…", () => app.ListSheet = new ListSheet.Rename(list.Id));
        };
        return menu;
    }
}
#endif
