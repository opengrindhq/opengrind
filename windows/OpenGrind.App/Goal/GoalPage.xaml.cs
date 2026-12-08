// Ported in part: the whole page. Left out: the role's name in the company link (the company's ladder isn't on Windows yet, so the link is the
// company alone), and the link's tab, role and level (the company's page takes none yet).
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The goal's own page: what the goal's list route draws. The goal's list, drawn by the list's own page so it folds, filters and
/// opens as it does anywhere, with the goal's heading where a list has its header. Nothing is ranked or marked as next.
public sealed partial class GoalPage : UserControl
{
    private readonly AppModel app;
    private readonly LocalProgress.GoalType goal;
    /// The kind chosen; null is All. Kept for the visit, like a list's filters.
    private WorkKind? kind;

    public const string KindMemo = "goalKind";

    public GoalPage(AppModel app, LocalProgress.GoalType goal)
    {
        this.app = app;
        this.goal = goal;
        kind = RawEnum.Parse<WorkKind>(app.Memo(KindMemo));
        InitializeComponent();
        Build();
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        // The list's page draws itself again for a change of progress; the heading and the actions are this page's.
        if (e.PropertyName is nameof(AppModel.CatalogRevision)) Build();
    }

    /// A kind the list no longer has is All, and with no tiles there is nothing on screen to undo one left from an older goal.
    private WorkKind? Chosen => GoalHeading.Tiled(app.GoalTally) is { } tally && kind is { } k && tally.Kinds.Any(t => t.Kind == k) ? k : null;

    private void Build()
    {
        HeaderRow.Content = new PageHeader(app, null, Ui.Row(10, Actions()));
        if (app.GoalList is { } list)
        {
            Body.Content = new ListDetailView(app, list.Id, new ListDetailView.AsGoal(goal, Chosen, app.GoalName(goal), Choose));
            return;
        }
        var column = new StackPanel();
        column.Children.Add(new Grid { Margin = new Thickness(Metrics.PageMargin, GoalHeading.Top, Metrics.PageMargin, GoalHeading.Bottom), Children = { new GoalHeading(app, goal, null) } });
        // While the catalog opens the list simply isn't here yet: nothing says it's gone.
        if (app.GoalNeedsAList) column.Children.Add(new Grid { Margin = new Thickness(Metrics.PageMargin, 12, Metrics.PageMargin, 0), Children = { ChooseAList() } });
        Body.Content = column;
    }

    private void Choose(WorkKind? chosen)
    {
        kind = chosen;
        app.SetMemo(KindMemo, chosen is { } k ? RawEnum.Of(k) : null);
        Build();
    }

    // Top row

    /// Beside Back, right to left as on other pages: the list's own More menu, Change goal, Clear goal. No Pin: the sidebar shows the goal as its tile.
    private FrameworkElement[] Actions()
    {
        var clear = new OpenGrindButton(OpenGrindButton.Words("Clear goal", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Left, IsEnabled = !app.ProgressIsReadOnly,
        };
        clear.Click += (_, _) => app.AskToClearGoal();
        TopRow.Register(clear);
        var change = new OpenGrindButton(OpenGrindButton.Words("Change goal", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Left, IsEnabled = !app.ProgressIsReadOnly,
        };
        change.Click += (_, _) => app.ListSheet = new ListSheet.SetGoal(goal.List);
        TopRow.Register(change);
        var actions = new List<FrameworkElement> { clear, change };
        if (app.GoalList is { } list) actions.Add(new ListMoreMenu(app, list));
        return [.. actions];
    }

    // Without a list

    /// A goal whose list is gone: a calm way to choose another.
    private FrameworkElement ChooseAList()
    {
        var column = Ui.Column(6, Ui.Text("Choose a list for this goal", 15, Palette.Label, FontWeights.SemiBold));
        if (goal.List is { } id && app.List(id) is null)
            column.Children.Add(Ui.Text("The list for this goal is gone.", 13, Palette.Warning));
        var note = Ui.Text("A goal is one list: a curated list or one you made. Its questions and your progress show here.", 13, Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        note.MaxWidth = 520;
        note.HorizontalAlignment = HorizontalAlignment.Left;
        column.Children.Add(note);
        var choose = new OpenGrindButton(OpenGrindButton.Words("Choose a list", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 0), IsEnabled = !app.ProgressIsReadOnly,
        };
        choose.Click += (_, _) => app.AskForGoalList();
        column.Children.Add(choose);
        var card = Card.Make(column, 22, 12);
        card.MaxWidth = 640;
        card.HorizontalAlignment = HorizontalAlignment.Left;
        return card;
    }
}

/// The top of the Goal page: the goal's name, company and days left, how far along it is, and a tile for each kind of work when there is more
/// than one. The goal's list draws it where a list's own page has its header, above the filter bar. Its own view, so a hover or a tile redraws it
/// and not the rows.
public sealed partial class GoalHeading : UserControl
{
    private readonly AppModel app;
    private readonly LocalProgress.GoalType goal;
    /// The tile chosen; null is All.
    private readonly WorkKind? chosen;
    private readonly Action<WorkKind?> choose;
    private readonly WorkTally? tiled;
    private readonly Grid tiles = new() { Margin = new Thickness(0, 16, 0, 0) };
    private int? builtColumns;
    private bool? builtCompact;

    /// Its room above and below, the same with a list and without one.
    public const double Top = 6;
    public const double Bottom = 12;

    /// The tally to draw tiles for: none for one kind of work, whose tile would be the header's number again.
    public static WorkTally? Tiled(WorkTally? tally) => tally is not null && HomeProgress.ShowsKindTiles(tally) ? tally : null;

    public GoalHeading(AppModel app, LocalProgress.GoalType goal, WorkKind? chosen, Action<WorkKind?>? choose = null)
    {
        this.app = app;
        this.goal = goal;
        this.chosen = chosen;
        this.choose = choose ?? (_ => { });
        var tally = app.GoalTally;
        tiled = Tiled(tally);
        var column = new StackPanel();
        column.Children.Add(Header(tally));
        if (tiled is not null)
        {
            column.Children.Add(tiles);
            SizeChanged += (_, e) => BuildTiles(e.NewSize.Width);
        }
        Content = column;
        IsTabStop = false;
    }

    /// The name has a line to itself, so a long one gives up its end and nothing else moves. How far along has its own place.
    private FrameworkElement Header(WorkTally? tally)
    {
        var name = app.GoalName(goal);
        var listName = app.GoalList is { } list ? app.ShortName(list) : null;
        var label = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        label.Children.Add(new SectionLabel("Your goal", Palette.AccentText));
        // What the goal is worked through, when its own name doesn't say.
        if (listName is not null && listName != name)
        {
            var words = Ui.Text(listName, 12, Palette.Label3);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Help(listName);
            label.Children.Add(words);
        }
        var title = new TextBlock { Text = name, Foreground = Palette.Label, MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis };
        Font.Display(title, 26, FontWeights.Bold);
        title.Help(name);
        var words2 = Ui.Column(6, label, title);
        if (goal.Company is not null || goal.Date is not null)
        {
            var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 14 };
            if (goal.Company is { } company) line.Children.Add(CompanyLink(company));
            if (goal.Date is { } date) line.Children.Add(Ui.Text(GoalDays.Left(date), 13, Palette.Label2));
            words2.Children.Add(line);
        }
        words2.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 20 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(words2);
        if (tally is { Total: > 0 })
        {
            var progress = new ProgressSummary(tally.Done, tally.Total) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(progress, 1);
            row.Children.Add(progress);
        }
        return row;
    }

    /// Opens the goal's company. A goal with no company has none.
    private FrameworkElement CompanyLink(string company)
    {
        var name = app.CompanyName(company);
        var words = HomeProgress.CompanyLink(null, name);
        var label = Ui.Text(words, 12.5, Palette.Label2);
        label.MaxLines = 1;
        label.TextTrimming = TextTrimming.CharacterEllipsis;
        var chevron = Ui.Image("chevron.right", 9, Palette.Label2);
        chevron.FontWeight = FontWeights.Bold;
        var button = new PlainButton { Content = Ui.Row(4, label, chevron), HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => app.OpenCompany(company);
        button.Help($"Open {name}");
        AutomationProperties.SetName(button, words);
        Hover.Track(button, (hovering, _) =>
        {
            label.Foreground = hovering ? Palette.AccentText : Palette.Label2;
            chevron.Foreground = hovering ? Palette.AccentText : Palette.Label2;
        });
        return button;
    }

    /// As many to a row as the page has room for, and the short shape where a tile is narrow.
    private void BuildTiles(double width)
    {
        if (tiled is null) return;
        var count = tiled.Kinds.Count + 1;
        var columns = HomeProgress.TileColumns(count, width);
        var compact = HomeProgress.TilesAreCompactInColumns(columns, width);
        if (builtColumns == columns && builtCompact == compact) return;
        (builtColumns, builtCompact) = (columns, compact);
        tiles.Children.Clear();
        tiles.RowDefinitions.Clear();
        tiles.ColumnDefinitions.Clear();
        tiles.ColumnSpacing = 10;
        tiles.RowSpacing = 10;
        for (var c = 0; c < columns; c++) tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var r = 0; r < (count + columns - 1) / columns; r++) tiles.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        void Place(FrameworkElement tile, int index)
        {
            Grid.SetRow(tile, index / columns);
            Grid.SetColumn(tile, index % columns);
            tiles.Children.Add(tile);
        }
        Place(new KindTile("All", null, chosen is null, compact, () => choose(null)), 0);
        for (var i = 0; i < tiled.Kinds.Count; i++)
        {
            var part = tiled.Kinds[i];
            Place(new KindTile(part.Kind.Title(), (part.Done, part.Total), chosen == part.Kind, compact, () => choose(part.Kind)), i + 1);
        }
    }
}

/// A list's More menu, the same on its own page and on the Goal page, so the two can't drift.
public sealed partial class ListMoreMenu : UserControl
{
    public ListMoreMenu(AppModel app, ListView list)
    {
        var menu = new MenuFlyout();
        MenuFlyoutItem Item(string text, Action action)
        {
            var item = new MenuFlyoutItem { Text = text, IsEnabled = !app.ProgressIsReadOnly };
            item.Click += (_, _) => action();
            return item;
        }
        menu.Items.Add(Item("Duplicate…", () => app.ListSheet = new ListSheet.Duplicate(list.Id)));
        menu.Items.Add(Item("Combine with other lists…", () => app.ListSheet = new ListSheet.Combine(With: list.Id)));
        if (list.IsMine)
        {
            menu.Items.Add(Item("Add more lists…", () => app.ListSheet = new ListSheet.AddTo(list.Id)));
            menu.Items.Add(new MenuFlyoutSeparator());
            menu.Items.Add(Item("Rename…", () => app.ListSheet = new ListSheet.Rename(list.Id)));
            menu.Items.Add(Item("Delete…", () => { if (XamlRoot is { } root) _ = DeleteListDialog.Show(app, list.Id, list.Name, root); }));
        }
        var glyph = Ui.Image("ellipsis", 12, Palette.Label2);
        glyph.FontWeight = FontWeights.Bold;
        var button = new PlainButton { Content = new Border { Width = 26, Height = 26, Child = glyph }, Flyout = menu, Width = 26, Height = 26 };
        button.Help("More");
        TopRow.Register(button);
        AutomationProperties.SetName(button, "More");
        Content = button;
        IsTabStop = false;
    }
}

/// One kind of work in the goal: how many are done and a thin bar. Compact, the count goes under the name. All has no count, because the header
/// just above it has that number: it is only the way back from a filter, the same size as the others.
public sealed partial class KindTile : PlainButton
{
    public KindTile(string title, (int Done, int Total)? count, bool selected, bool compact, Action choose)
    {
        var done = count?.Done ?? 0;
        var total = count?.Total ?? 0;
        FrameworkElement Short()
        {
            var name = Ui.Text(title, 13, Palette.Label, FontWeights.SemiBold);
            name.MaxLines = 1;
            var amount = Ui.Text("", 12.5, Palette.Label2);
            amount.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = $"{done:N0}", FontWeight = Typefaces.Weight(FontWeights.SemiBold), Foreground = Palette.Label });
            amount.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = $" of {total:N0}" });
            amount.Margin = new Thickness(0, 2, 0, 0);
            return Ui.Column(0, name, amount);
        }
        FrameworkElement Long()
        {
            var name = Ui.Text(title, 14, Palette.Label, FontWeights.SemiBold);
            name.MaxLines = 1;
            name.VerticalAlignment = VerticalAlignment.Bottom;
            var number = Ui.Text($"{done:N0}", 20, Palette.Label, FontWeights.Bold);
            number.CharacterSpacing = Font.Tracking(-0.4, 20);
            number.VerticalAlignment = VerticalAlignment.Bottom;
            var of = Ui.Text($" of {total:N0}", 13, Palette.Label2);
            of.VerticalAlignment = VerticalAlignment.Bottom;
            of.Margin = new Thickness(0, 0, 0, 2);
            var amount = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom };
            amount.Children.Add(number);
            amount.Children.Add(of);
            var line = new Grid { ColumnSpacing = 8 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.Children.Add(name);
            Grid.SetColumn(amount, 1);
            line.Children.Add(amount);
            return line;
        }
        // Both shapes take the taller one's height, so a tile changing shape beside an open card moves nothing under it.
        var shape = new Grid();
        var taller = Long();
        taller.Opacity = 0;
        taller.IsHitTestVisible = false;
        var shorter = Short();
        shorter.Opacity = 0;
        shorter.IsHitTestVisible = false;
        if (compact) { shape.Children.Add(taller); shape.Children.Add(Short()); } else { shape.Children.Add(shorter); shape.Children.Add(Long()); }
        var bar = new Grid { Height = 3, Margin = new Thickness(0, 8, 0, 0) };
        bar.Children.Add(new Border { CornerRadius = new CornerRadius(1.5), Background = Palette.FillStrong });
        var fill = new Border { CornerRadius = new CornerRadius(1.5), Background = Palette.AccentColor, HorizontalAlignment = HorizontalAlignment.Left };
        bar.Children.Add(fill);
        bar.SizeChanged += (_, e) => fill.Width = e.NewSize.Width * HomeProgress.Fraction(done, total);
        var face = Ui.Column(0, shape, bar);
        if (count is null) shape.Opacity = 0;
        var host = new Grid { Padding = new Thickness(compact ? 12 : 14, 11, compact ? 12 : 14, 12) };
        host.Children.Add(face);
        if (count is null)
        {
            var only = Ui.Text(title, compact ? 13 : 14, Palette.Label, FontWeights.SemiBold);
            only.VerticalAlignment = VerticalAlignment.Top;
            only.HorizontalAlignment = HorizontalAlignment.Left;
            host.Children.Add(only);
        }
        var border = new Border { CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1), Child = host };
        Content = border;
        Click += (_, _) => choose();
        AutomationProperties.SetName(this, count is { } c ? $"{title}, {c.Done} of {c.Total} done" : title);
        var hovering = false;
        void Paint()
        {
            border.Background = selected ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised;
            border.BorderBrush = selected ? Palette.AccentRing : Palette.Line;
        }
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }
}
