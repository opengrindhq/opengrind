using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public static class ProjectChangesViewExtensions
{
    extension(ProjectChanges.File.StatusType status)
    {
        public string Letter => status switch
        {
            ProjectChanges.File.StatusType.Changed => "M",
            ProjectChanges.File.StatusType.Added => "A",
            _ => "D",
        };

        public string Word => status switch
        {
            ProjectChanges.File.StatusType.Changed => "changed",
            ProjectChanges.File.StatusType.Added => "new",
            _ => "deleted",
        };

        public IBrush Ink => status switch
        {
            ProjectChanges.File.StatusType.Changed => Palette.Warning,
            ProjectChanges.File.StatusType.Added => Palette.Positive,
            _ => Palette.Negative,
        };
    }
}

/// What Revert asks before it acts, by what happened to the file.
public sealed record RevertQuestion
{
    public string Path { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public string Action { get; set; }

    public RevertQuestion(string path, ProjectChanges.File.StatusType status)
    {
        Path = path;
        var name = path.Split('/')[^1];
        (Title, Message, Action) = status switch
        {
            ProjectChanges.File.StatusType.Changed =>
                ($"Revert {name}?", "Your changes to it go, and it reads as it started. Ctrl+Z in the file brings them back.", "Revert"),
            ProjectChanges.File.StatusType.Added =>
                ($"Delete {name}?", "It wasn't there at the start, so it is deleted and your edits in it are lost. A renamed file counts as new under its new name. This can't be undone.", "Delete"),
            _ => ($"Bring back {name}?", "It comes back as it started.", "Bring Back"),
        };
    }
}

/// The tree's column on Changes: every file changed, added or deleted since the room started, with the lines it adds and removes.
public sealed class ProjectChangesPanel : UserControl
{
    private readonly PracticeModel model;
    private readonly ProjectFinder finder;
    private readonly ContentPresenter count = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public ProjectChangesPanel(PracticeModel model, ProjectFinder finder, Action changed)
    {
        this.model = model;
        this.finder = finder;
        var headGrid = new Grid { Height = 34, ColumnSpacing = 6 };
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        headGrid.Children.Add(ProjectColumnSwitch.Make(finder, changed));
        var label = new SectionLabel("Changes") { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(label, 1);
        headGrid.Children.Add(label);
        Grid.SetColumn(count, 2);
        headGrid.Children.Add(count);
        var head = new Border { Padding = new Thickness(6, 0, 4, 0), Child = headGrid };

        var grid = new Grid { Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.Children.Add(head);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        Grid.SetRow(body, 2);
        grid.Children.Add(body);
        Content = grid;
        Focusable = false;
        Draw();
    }

    public void Draw()
    {
        var changes = model.ProjectChanges;
        if (changes is null || changes.Files.Count == 0)
        {
            count.Content = null;
            var words = Ui.Text("Nothing changed yet. Files you edit, add or delete show here, each with what changed in it.", 11.5, Palette.Label3);
            words.TextWrapping = TextWrapping.Wrap;
            words.Margin = new Thickness(12);
            body.Content = words;
            return;
        }
        var number = Ui.Text(changes.Files.Count.ToString(CultureInfo.InvariantCulture), 10.5, Palette.Label2, FontWeight.Medium, mono: true);
        number.HorizontalAlignment = HorizontalAlignment.Center;
        count.Content = new Border
        {
            MinWidth = 18,
            MinHeight = 16,
            Padding = new Thickness(5, 0, 5, 0),
            CornerRadius = new CornerRadius(8),
            Background = Palette.FillStrong,
            Child = number,
            Margin = new Thickness(0, 0, 6, 0),
        };
        var files = changes.Files.Count == 1 ? "1 file" : $"{changes.Files.Count} files";
        var summary = Ui.Text($"{files} since the start: +{changes.Added} −{changes.Removed} lines", 11.5, Palette.Label3);
        summary.Margin = new Thickness(12, 8, 12, 5);
        var list = new StackPanel { Spacing = 1 };
        foreach (var file in changes.Files) list.Children.Add(Row(file));
        var column = new Grid();
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        column.Children.Add(summary);
        var scroller = new ScrollViewer { Content = new Border { Padding = new Thickness(5, 0, 5, 8), Child = list } };
        Grid.SetRow(scroller, 1);
        column.Children.Add(scroller);
        body.Content = column;
    }

    private Control Row(ProjectChanges.File file)
    {
        var selected = finder.DiffPath == file.Path;
        var canRevert = model.CanRevert(file.Path);
        var parts = file.Path.Split('/');
        var letter = Ui.Text(file.Status.Letter, 10.5, file.Status.Ink, FontWeight.SemiBold, mono: true);
        letter.Width = 12;
        letter.TextAlignment = TextAlignment.Center;
        var removed = file.Status == ProjectChanges.File.StatusType.Removed;
        var name = Ui.Text(parts[^1], 12, removed ? Palette.Label3 : Palette.Label, selected ? FontWeight.Medium : FontWeight.Normal, mono: true);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        if (removed) name.TextDecorations = TextDecorations.Strikethrough;
        var folder = Ui.Text(string.Join("/", parts[..^1]), 11, Palette.Label3);
        folder.MaxLines = 1;
        folder.TextTrimming = TextTrimming.CharacterEllipsis;
        var counts = Ui.Row(4);
        if (file.Added > 0) counts.Children.Add(Ui.Text($"+{file.Added}", 10.5, Palette.Positive, FontWeight.Medium, mono: true));
        if (file.Removed > 0) counts.Children.Add(Ui.Text($"−{file.Removed}", 10.5, Palette.Negative, FontWeight.Medium, mono: true));
        var added = file.Status == ProjectChanges.File.StatusType.Added;
        var revert = RowButton(added ? "trash" : "arrow.uturn.backward", added ? $"Delete {parts[^1]}" : $"Revert {parts[^1]}", () => model.AskRevert(file.Path));
        revert.IsVisible = false;
        var row = new Grid { Height = 24, ColumnSpacing = 6 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var cells = new Control[] { letter, name, folder, revert, counts };
        for (var i = 0; i < cells.Length; i++)
        {
            cells[i].VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(cells[i], i);
            row.Children.Add(cells[i]);
        }
        var back = new Border { CornerRadius = new CornerRadius(5), Padding = new Thickness(5, 0, 6, 0), Child = row, Background = Brushes.Transparent };
        back.SizeChanged += (_, _) => folder.IsVisible = back.Bounds.Width - name.Bounds.Width - 110 >= 40;
        RowBackground.Paint(back, selected, false);
        Hover.Track(back, (hovering, _) =>
        {
            RowBackground.Paint(back, selected, hovering);
            revert.IsVisible = hovering && canRevert;
        });
        back.Tapped += (_, e) =>
        {
            if (e.Handled) return;
            model.OpenDiff(file.Path);
        };
        var menu = new ContextMenu();
        menu.Items.Add(Item("Show Changes", () => model.OpenDiff(file.Path)));
        if (canRevert) menu.Items.Add(Item(added ? "Delete File…" : "Revert File…", () => model.AskRevert(file.Path)));
        back.ContextMenu = menu;
        back.Help($"{file.Path}, {file.Status.Word}");
        AutomationProperties.SetName(back, $"{file.Path}, {file.Status.Word}, {file.Added} added, {file.Removed} removed");
        return back;
    }

    private static MenuItem Item(string title, Action action)
    {
        var item = new MenuItem { Header = title };
        item.Click += (_, _) => action();
        return item;
    }

    private static Control RowButton(string systemImage, string label, Action action)
    {
        var glyph = Ui.Image(systemImage, 10, Palette.Label3);
        glyph.HorizontalAlignment = HorizontalAlignment.Center;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var button = new PlainButton { Content = new Grid { Width = 18, Height = 18, Children = { glyph } }, Width = 18, Height = 18 };
        button.Click += (_, _) => action();
        button.Tapped += (_, e) => e.Handled = true;
        button.Help(label);
        AutomationProperties.SetName(button, label);
        return button;
    }
}
