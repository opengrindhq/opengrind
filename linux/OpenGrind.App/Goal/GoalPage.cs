using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The goal's own page: what the goal's list route draws. The goal's list, drawn by the list's own page so it folds, filters and
/// opens as it does anywhere, with the goal's heading where a list has its header. Nothing is ranked or marked as next.
public sealed class GoalPage : UserControl
{
    private readonly AppModel app;
    private readonly LocalProgress.GoalType goal;
    private WorkKind? kind;

    private readonly ContentControl headerRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public const string KindMemo = "goalKind";

    /// Registered by Task 7 (`ListDetailView`) to render the full interactive list below `GoalHeading`.
    internal static Func<AppModel, string, LocalProgress.GoalType, WorkKind?, string, Action<WorkKind?>, Control>? MakeGoalListView { get; set; }

    public GoalPage(AppModel app, LocalProgress.GoalType goal)
    {
        this.app = app;
        this.goal = goal;
        kind = RawEnum.Parse<WorkKind>(app.Memo(KindMemo));
        Focusable = false;

        var layout = new Grid();
        layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        layout.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        layout.Children.Add(headerRow);
        Grid.SetRow(body, 1);
        layout.Children.Add(body);
        Content = layout;

        Build();
        app.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision)) Build();
    }

    private WorkKind? Chosen => GoalHeading.Tiled(app.GoalTally) is { } tally && kind is { } k && tally.Kinds.Any(t => t.Kind == k) ? k : null;

    private void Build()
    {
        headerRow.Content = new PageHeader(app, null, Ui.Row(10, Actions()));
        if (app.GoalList is { } list)
        {
            if (MakeGoalListView is { } make)
            {
                body.Content = make(app, list.Id, goal, Chosen, app.GoalName(goal), Choose);
                return;
            }
            var fallback = new StackPanel();
            fallback.Children.Add(new Border
            {
                Margin = new Thickness(Metrics.PageMargin, GoalHeading.Top, Metrics.PageMargin, GoalHeading.Bottom),
                Child = new GoalHeading(app, goal, Chosen, Choose),
            });
            body.Content = new ScrollViewer
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = fallback,
            };
            return;
        }
        var column = new StackPanel();
        column.Children.Add(new Border
        {
            Margin = new Thickness(Metrics.PageMargin, GoalHeading.Top, Metrics.PageMargin, GoalHeading.Bottom),
            Child = new GoalHeading(app, goal, null),
        });
        if (app.GoalNeedsAList)
        {
            column.Children.Add(new Border
            {
                Margin = new Thickness(Metrics.PageMargin, 12, Metrics.PageMargin, 0),
                Child = ChooseAList(),
            });
        }
        body.Content = column;
    }

    private void Choose(WorkKind? chosen)
    {
        kind = chosen;
        app.SetMemo(KindMemo, chosen is { } k ? RawEnum.Of(k) : null);
        Build();
    }

    private Control[] Actions()
    {
        var clear = new OpenGrindButton(OpenGrindButton.Words("Clear goal", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            IsEnabled = !app.ProgressIsReadOnly,
        };
        clear.Click += (_, _) => app.AskToClearGoal();
        TopRow.Register(clear);

        var change = new OpenGrindButton(OpenGrindButton.Words("Change goal", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            IsEnabled = !app.ProgressIsReadOnly,
        };
        change.Click += (_, _) => app.ListSheet = new ListSheet.SetGoal(goal.List);
        TopRow.Register(change);

        var actions = new List<Control> { clear, change };
        if (app.GoalList is { } list) actions.Add(new ListMoreMenu(app, list));
        return [.. actions];
    }

    private Control ChooseAList()
    {
        var column = Ui.Column(6, Ui.Text("Choose a list for this goal", 15, Palette.Label, FontWeight.SemiBold));
        if (goal.List is { } id && app.List(id) is null)
            column.Children.Add(Ui.Text("The list for this goal is gone.", 13, Palette.Warning));
        var note = Ui.Text("A goal is one list: a curated list or one you made. Its questions and your progress show here.", 13, Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        note.MaxWidth = 520;
        note.HorizontalAlignment = HorizontalAlignment.Left;
        column.Children.Add(note);
        var choose = new OpenGrindButton(OpenGrindButton.Words("Choose a list", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 10, 0, 0),
            IsEnabled = !app.ProgressIsReadOnly,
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
/// than one.
public sealed class GoalHeading : UserControl
{
    private readonly AppModel app;
    private readonly LocalProgress.GoalType goal;
    private readonly WorkKind? chosen;
    private readonly Action<WorkKind?> choose;
    private readonly WorkTally? tiled;
    private readonly Grid tiles = new() { Margin = new Thickness(0, 16, 0, 0) };
    private int? builtColumns;
    private bool? builtCompact;

    public const double Top = 6;
    public const double Bottom = 12;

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
        Focusable = false;
    }

    private Control Header(WorkTally? tally)
    {
        var name = app.GoalName(goal);
        var listName = app.GoalList is { } list ? app.ShortName(list) : null;
        var label = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        label.Children.Add(new SectionLabel("Your goal", Palette.AccentText));
        if (listName is not null && listName != name)
        {
            var words = Ui.Text(listName, 12, Palette.Label3);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Help(listName);
            label.Children.Add(words);
        }
        var title = new TextBlock { Text = name, Foreground = Palette.Label, MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis };
        Font.Display(title, 26, FontWeight.Bold);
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
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(words2);
        if (tally is { Total: > 0 })
        {
            var progress = new ProgressSummary(tally.Done, tally.Total) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(progress, 1);
            row.Children.Add(progress);
        }
        return row;
    }

    private Control CompanyLink(string company)
    {
        var name = app.CompanyName(company);
        var words = HomeProgress.CompanyLink(null, name);
        var label = Ui.Text(words, 12.5, Palette.Label2);
        label.MaxLines = 1;
        label.TextTrimming = TextTrimming.CharacterEllipsis;
        var chevron = Ui.Image("chevron.right", 9, Palette.Label2);
        chevron.FontWeight = FontWeight.Bold;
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

    private void BuildTiles(double width)
    {
        if (tiled is null || width <= 0) return;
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
        for (var c = 0; c < columns; c++) tiles.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        for (var r = 0; r < (count + columns - 1) / columns; r++) tiles.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        void Place(Control tile, int index)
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
public sealed class ListMoreMenu : UserControl
{
    public ListMoreMenu(AppModel app, ListView list)
    {
        var menu = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedRight };
        MenuItem Item(string text, Action action)
        {
            var item = new MenuItem { Header = text, IsEnabled = !app.ProgressIsReadOnly };
            item.Click += (_, _) => action();
            return item;
        }
        menu.Items.Add(Item("Duplicate…", () => app.ListSheet = new ListSheet.Duplicate(list.Id)));
        menu.Items.Add(Item("Combine with other lists…", () => app.ListSheet = new ListSheet.Combine(With: list.Id)));
        if (list.IsMine)
        {
            menu.Items.Add(Item("Add more lists…", () => app.ListSheet = new ListSheet.AddTo(list.Id)));
            menu.Items.Add(new Separator());
            menu.Items.Add(Item("Rename…", () => app.ListSheet = new ListSheet.Rename(list.Id)));
            menu.Items.Add(Item("Delete…", async () =>
            {
                if (app.SheetHost is not { } host) return;
                var confirmed = await AccountSheets.ConfirmDialog(
                    host,
                    $"Delete \u201c{list.Name}\u201d?",
                    "Your progress on its questions stays.",
                    "Delete",
                    "Cancel",
                    primaryIsDefault: false);
                if (confirmed) app.DeleteMyList(list.Id);
            }));
        }
        var glyph = Ui.Image("ellipsis", 12, Palette.Label2);
        glyph.FontWeight = FontWeight.Bold;
        var button = new PlainButton
        {
            Content = new Border { Width = 26, Height = 26, Child = glyph },
            Flyout = menu,
            Width = 26,
            Height = 26,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Help("More");
        TopRow.Register(button);
        AutomationProperties.SetName(button, "More");
        Content = button;
        Focusable = false;
    }
}

/// One kind of work in the goal: how many are done and a thin bar. Compact, the count goes under the name.
public sealed class KindTile : PlainButton
{
    public KindTile(string title, (int Done, int Total)? count, bool selected, bool compact, Action choose)
    {
        var done = count?.Done ?? 0;
        var total = count?.Total ?? 0;
        Control Short()
        {
            var name = Ui.Text(title, 13, Palette.Label, FontWeight.SemiBold);
            name.MaxLines = 1;
            var amount = Ui.Text("", 12.5, Palette.Label2);
            amount.Inlines?.Add(new Run($"{done:N0}") { FontWeight = Typefaces.Weight(FontWeight.SemiBold), Foreground = Palette.Label });
            amount.Inlines?.Add(new Run($" of {total:N0}"));
            amount.Margin = new Thickness(0, 2, 0, 0);
            return Ui.Column(0, name, amount);
        }
        Control Long()
        {
            var name = Ui.Text(title, 14, Palette.Label, FontWeight.SemiBold);
            name.MaxLines = 1;
            name.VerticalAlignment = VerticalAlignment.Bottom;
            var number = Ui.Text($"{done:N0}", 20, Palette.Label, FontWeight.Bold);
            number.LetterSpacing = Font.Tracking(-0.4, 20);
            number.VerticalAlignment = VerticalAlignment.Bottom;
            var of = Ui.Text($" of {total:N0}", 13, Palette.Label2);
            of.VerticalAlignment = VerticalAlignment.Bottom;
            of.Margin = new Thickness(0, 0, 0, 2);
            var amount = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom };
            amount.Children.Add(number);
            amount.Children.Add(of);
            var line = new Grid { ColumnSpacing = 8 };
            line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            line.Children.Add(name);
            Grid.SetColumn(amount, 1);
            line.Children.Add(amount);
            return line;
        }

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
        var host = new Grid { Margin = new Thickness(compact ? 12 : 14, 11, compact ? 12 : 14, 12) };
        host.Children.Add(face);
        if (count is null)
        {
            var only = Ui.Text(title, compact ? 13 : 14, Palette.Label, FontWeight.SemiBold);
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
