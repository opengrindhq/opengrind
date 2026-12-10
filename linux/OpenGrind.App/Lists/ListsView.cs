using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The lists page: your lists, then the curated ones under their category headings.
public sealed class ListsView : UserControl
{
    private readonly AppModel app;
    private readonly ListFoldMemory memory;
    private ListFolds folds;
    private readonly StackPanel page = new() { Spacing = 22, Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 26) };

    public ListsView(AppModel app)
    {
        this.app = app;
        memory = ListFoldMemory.Gallery(app.Defaults);
        folds = memory.Load();
        Focusable = false;

        var scroller = new ScrollViewer
        {
            Content = page,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        scroller.Keeps(app, "scrollY.lists");
        Content = scroller;

        Build();
        app.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Progress)) Build();
    }

    private void Build()
    {
        page.Children.Clear();
        var categories = app.Repo?.Categories() ?? [];
        var groups = ListsGallery.Groups(app.AllLists, categories, app.Category);

        var title = new ScreenTitle("Lists");
        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        header.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        header.Children.Add(title);
        var newList = NewListButton();
        Grid.SetColumn(newList, 1);
        header.Children.Add(newList);
        page.Children.Add(header);

        if (!groups.Any(g => g.Group is ListGroup.MineGroup))
        {
            var none = Ui.Column(6, new SectionLabel(ListsGallery.Title(ListGroup.Mine, categories)), Ui.Text("None yet. Make one with New list.", 12.5, Palette.Label3));
            none.Margin = new Thickness(ListHeadingRow.TextInset, 0, 0, 0);
            page.Children.Add(none);
        }
        foreach (var section in groups) page.Children.Add(Section(section, ListsGallery.Title(section.Group, categories)));
    }

    private PlainButton NewListButton()
    {
        var plus = Ui.Image("plus", 11, Palette.Label);
        plus.FontWeight = FontWeight.Bold;
        var words = Ui.Text("New list", 12.5, Palette.Label, FontWeight.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 28,
            Padding = new Thickness(12, 0, 12, 0),
            CornerRadius = new CornerRadius(8),
            Background = Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = Ui.Row(6, plus, words),
        };
        var button = new PlainButton
        {
            Content = face,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 8, 0, 0),
            IsEnabled = !app.ProgressIsReadOnly,
        };
        button.Click += (_, _) => app.ListSheet = new ListSheet.Combine();
        AutomationProperties.SetName(button, "New list");
        Hover.Track(button, (hovering, _) => face.Background = hovering ? Palette.Raised2 : Palette.Raised);
        TopRow.Register(button);
        CaptionArea.KeepClear(button);
        return button;
    }

    private StackPanel Section(ListSection section, string title)
    {
        var fallback = ListsGallery.StartsOpen(section.Group);
        var open = folds.IsOpen(section.Group.Memo, fallback);
        var column = Ui.Column(10, new ListHeadingRow(title, section.Lists.Count, open, () =>
        {
            folds.Set(section.Group.Memo, !open, fallback);
            memory.Save(folds);
            Build();
        }));
        if (open)
        {
            var grid = new AdaptiveGrid(ShelfSize.MinimumWidth, ShelfSize.Gap, ShelfSize.Gap);
            foreach (var list in section.Lists) grid.Children.Add(new ListCard(app, list, ListsGallery.ShownName(list.Name, section.Group, title)));
            column.Children.Add(grid);
        }
        return column;
    }
}

/// A heading of the gallery, which folds what is under it.
public sealed class ListHeadingRow : PlainButton
{
    private const double ChevronWidth = 10;
    private const double Gap = 7;
    public const double TextInset = ChevronWidth + Gap;

    public ListHeadingRow(string title, int count, bool open, Action toggle)
    {
        var chevron = Ui.Image("chevron.right", 9, Palette.Label3);
        chevron.FontWeight = FontWeight.Bold;
        chevron.Width = ChevronWidth;
        chevron.RenderTransformOrigin = RelativePoint.Center;
        chevron.RenderTransform = new RotateTransform(open ? 90 : 0);
        var label = new SectionLabel(title) { VerticalAlignment = VerticalAlignment.Center };
        var amount = Ui.Text(Format.Count(count, "list"), 11.5, Palette.Label3);
        amount.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(Gap, chevron, label, amount);
        row.Height = 18;
        Content = row;
        HorizontalAlignment = HorizontalAlignment.Left;
        Click += (_, _) => toggle();
        AutomationProperties.SetName(this, $"{(open ? "Collapse" : "Expand")} {title}, {Format.Count(count, "list")}");
        Hover.Track(this, (hovering, _) => label.Tint = hovering ? Palette.Label2 : Palette.Label3);
    }
}

public static class ShelfSize
{
    public const double MinimumWidth = 220;
    public const double Gap = 12;
    public const double ListHeight = 100;
}

/// A list's card on the Lists page.
public sealed class ShelfCard : PlainButton
{
    private readonly Border face;

    public ShelfCard(int total, int done, Action open, Control top)
    {
        var count = Ui.Text(Format.Count(total, "question"), 12, Palette.Label2);
        var bottom = new Grid();
        bottom.Children.Add(count);
        if (HomeProgress.DoneWords(done) is { } words)
        {
            var doneText = Ui.Text(words, 12, Palette.Label3, mono: false);
            doneText.HorizontalAlignment = HorizontalAlignment.Right;
            bottom.Children.Add(doneText);
        }
        var bar = new FillBar(Math.Max(0.02, HomeProgress.Fraction(done, total)), 3) { Opacity = done > 0 ? 1 : 0 };
        var column = new Grid { RowSpacing = 6 };
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Grid.SetRow(bottom, 2);
        Grid.SetRow(bar, 3);
        column.Children.Add(top);
        column.Children.Add(bottom);
        column.Children.Add(bar);
        face = new Border
        {
            Padding = new Thickness(14, 12, 14, 12),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = column,
        };
        Content = face;
        Click += (_, _) => open();
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Raised2 : Palette.Raised);
    }
}

public sealed class ListCard : UserControl
{
    public ListCard(AppModel app, ListView list, string shownName)
    {
        var tally = app.Tally(list);
        var isGoal = app.Progress.Goal?.List == list.Id;
        var name = Ui.Text(shownName, 15, Palette.Label, FontWeight.Bold);
        name.LetterSpacing = Font.Tracking(-0.2, 15);
        name.MaxLines = 2;
        name.TextWrapping = TextWrapping.Wrap;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.Help(list.Name);
        var top = new Grid { ColumnSpacing = 6 };
        top.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        top.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        top.Children.Add(name);
        if (isGoal || app.IsPinnedList(list.Id))
        {
            var mark = Ui.Image(isGoal ? "flag.fill" : "pin.fill", 9.5, isGoal ? Palette.AccentText : Palette.Label3);
            mark.Margin = new Thickness(0, 3, 0, 0);
            mark.VerticalAlignment = VerticalAlignment.Top;
            mark.Help(isGoal ? "Your goal" : "Pinned to the sidebar");
            Grid.SetColumn(mark, 1);
            top.Children.Add(mark);
        }
        var card = new ShelfCard(tally.Total, tally.Done, () => app.Open(new AppModel.Route.List(list.Id)), top) { Height = ShelfSize.ListHeight };
        AutomationProperties.SetName(card, isGoal ? $"{list.Name}, your goal" : list.Name);
        card.ContextMenu = Menu(app, list, isGoal);
        Content = card;
        Focusable = false;
    }

    private static ContextMenu Menu(AppModel app, ListView list, bool isGoal)
    {
        var menu = new ContextMenu();
        MenuItem Item(string text, Action action, bool needsSaving = false)
        {
            var item = new MenuItem { Header = text, IsEnabled = !needsSaving || !app.ProgressIsReadOnly };
            item.Click += (_, _) => action();
            return item;
        }
        menu.Items.Add(Item("Open", () => app.Open(new AppModel.Route.List(list.Id))));
        if (!isGoal) menu.Items.Add(Item(app.IsPinnedList(list.Id) ? "Unpin from sidebar" : "Pin to sidebar", () => app.TogglePinnedList(list.Id)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Item("Duplicate…", () => app.ListSheet = new ListSheet.Duplicate(list.Id), true));
        menu.Items.Add(Item("Combine with other lists…", () => app.ListSheet = new ListSheet.Combine(With: list.Id), true));
        if (!isGoal && app.CanBeGoal(list))
        {
            menu.Items.Add(new Separator());
            menu.Items.Add(Item("Make this my goal", () => app.ListSheet = new ListSheet.SetGoal(list.Id), true));
        }
        if (list.IsMine)
        {
            menu.Items.Add(new Separator());
            menu.Items.Add(Item("Rename…", () => app.ListSheet = new ListSheet.Rename(list.Id), true));
            menu.Items.Add(Item("Delete…", () => { if (app.SheetHost is { } host) _ = DeleteListDialog.Show(app, list.Id, list.Name, host); }, true));
        }
        return menu;
    }
}
