using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A project room's Search view and Go to file: what was typed, the toggles, what was found, and whether the palette is up.
public sealed class ProjectFinder : Observable
{
    public enum ColumnType { Files, Search, Changes }

    private ColumnType column = ColumnType.Files;
    private string? diffPath;
    private string? revertAsked;
    private string? revertProblem;
    private ProjectSearch.Results results = new();
    private int focusRequest;
    private string? usagesOf;
    private int queryRequest;
    private bool quickOpenShown;

    public ColumnType Column { get => column; set => Set(ref column, value); }
    public bool ShowsSearch { get => Column == ColumnType.Search; set => Column = value ? ColumnType.Search : ColumnType.Files; }
    public string? DiffPath { get => diffPath; set => Set(ref diffPath, value); }
    public string? RevertAsked { get => revertAsked; set => Set(ref revertAsked, value); }
    public string? RevertProblem { get => revertProblem; set => Set(ref revertProblem, value); }
    public string Query { get; set; } = "";
    public ProjectSearch.Options Options { get; set; } = new();
    public ProjectSearch.Results Results { get => results; private set => Set(ref results, value); }
    public HashSet<string> Folded { get; } = [];
    public string? Opened { get; set; }
    public int FocusRequest { get => focusRequest; set => Set(ref focusRequest, value); }
    public string? UsagesOf { get => usagesOf; private set => Set(ref usagesOf, value); }
    public int QueryRequest { get => queryRequest; set => Set(ref queryRequest, value); }
    public bool QuickOpenShown { get => quickOpenShown; set => Set(ref quickOpenShown, value); }
    public string QuickQuery { get; set; } = "";
    public int QuickSelection { get; set; }

    public const double SearchWidth = 272;
    private int searchID;

    public async Task Search(Dictionary<string, string> files)
    {
        if (UsagesOf is not null) return;
        searchID += 1;
        var id = searchID;
        var query = Query;
        var options = Options;
        var found = await Task.Run(() => ProjectSearch.Run(query, options, files));
        if (id == searchID) Results = found;
    }

    public void ShowUsages(string name, ProjectSearch.Results found)
    {
        searchID += 1;
        Folded.Clear();
        Opened = null;
        UsagesOf = name;
        Results = found;
    }

    public void CloseUsages()
    {
        if (UsagesOf is null) return;
        UsagesOf = null;
        Results = new ProjectSearch.Results();
    }

    public List<string> QuickList(BuildFiles files)
    {
        var all = files.Project.Files.Keys.Order(StringComparer.Ordinal).ToList();
        var open = files.OpenFiles.Where(files.Project.Files.ContainsKey).ToList();
        return QuickOpen.Rank(QuickQuery, [.. open, .. all.Where(p => !open.Contains(p))]);
    }
}

/// The column's switch: Files, Search or Changes, as an editor's side bar has them.
public static class ProjectColumnSwitch
{
    public static Control Make(ProjectFinder finder, Action changed)
    {
        var files = new IconButton("doc.on.doc", "Files", () => { finder.Column = ProjectFinder.ColumnType.Files; changed(); }, help: "Files",
            isOn: finder.Column == ProjectFinder.ColumnType.Files, size: 24, iconSize: 11.5);
        var search = new IconButton("magnifyingglass", "Search", () =>
        {
            finder.ShowsSearch = true;
            finder.FocusRequest += 1;
            changed();
        }, help: "Search in files (Ctrl+Shift+F)", isOn: finder.Column == ProjectFinder.ColumnType.Search, size: 24, iconSize: 11.5);
        var changes = new IconButton("plusminus", "Changes", () => { finder.Column = ProjectFinder.ColumnType.Changes; changed(); },
            help: "Your changes since the start", isOn: finder.Column == ProjectFinder.ColumnType.Changes, size: 24, iconSize: 11.5);
        var row = Ui.Row(2, files, search, changes);
        row.VerticalAlignment = VerticalAlignment.Center;
        return row;
    }
}

/// Search across the project's files: the query with its three toggles, a line of counts, and the hits grouped by file.
public sealed class ProjectSearchPanel : UserControl
{
    private readonly PracticeModel model;
    private readonly ProjectFinder finder;
    private readonly PromptedField field = new("Search", "Search", well: false);
    private readonly StackPanel summary = new() { Spacing = 3, Margin = new Thickness(12, 7, 12, 5) };
    private readonly StackPanel list = new() { Spacing = 1 };
    private readonly DispatcherTimer debounce;
    private readonly List<Action> paintToggles = [];
    private readonly FieldChrome chrome;
    private readonly Grid usagesHeader;
    private readonly TextBlock usagesTitle = new() { TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1 };

    public ProjectSearchPanel(PracticeModel model, ProjectFinder finder, Action changed)
    {
        this.model = model;
        this.finder = finder;
        var headGrid = new Grid { Height = 34, ColumnSpacing = 6 };
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        headGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        headGrid.Children.Add(ProjectColumnSwitch.Make(finder, changed));
        var label = new SectionLabel("Search") { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(label, 1);
        headGrid.Children.Add(label);
        var head = new Border { Padding = new Thickness(6, 0, 4, 0), Child = headGrid };

        field.Box.Text = finder.Query;
        field.Box.FontSize = 12.5;
        field.Box.TextChanged += (_, _) =>
        {
            finder.Query = field.Box.Text ?? "";
            Soon();
        };
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) { e.Handled = true; _ = Search(); }
            else if (e.Key == Key.Escape && (field.Box.Text?.Length ?? 0) > 0) { e.Handled = true; field.Box.Text = ""; }
        };
        var inField = new Grid { ColumnSpacing = 4 };
        inField.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        inField.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inField.Children.Add(field);
        var toggles = Ui.Row(0,
            Toggle("Aa", "Match case", () => finder.Options.MatchCase, on => finder.Options = finder.Options with { MatchCase = on }),
            Toggle("ab", "Match whole word", () => finder.Options.WholeWord, on => finder.Options = finder.Options with { WholeWord = on }, underline: true),
            Toggle(".*", "Use regular expression", () => finder.Options.Regex, on => finder.Options = finder.Options with { Regex = on }));
        toggles.VerticalAlignment = VerticalAlignment.Center;
        toggles.Margin = new Thickness(0, 0, -5, 0);
        Grid.SetColumn(toggles, 1);
        inField.Children.Add(toggles);
        chrome = new FieldChrome(inField, height: 30) { Margin = new Thickness(8, 8, 8, 0) };

        usagesHeader = new Grid { Height = 30, Margin = new Thickness(14, 8, 8, 0), ColumnSpacing = 4 };
        usagesHeader.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        usagesHeader.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        usagesTitle.VerticalAlignment = VerticalAlignment.Center;
        usagesHeader.Children.Add(usagesTitle);
        var close = new IconButton("xmark", "Back to search", () =>
        {
            finder.CloseUsages();
            finder.FocusRequest += 1;
        }, help: "Back to the search", size: 22, iconSize: 10)
        {
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(close, 1);
        usagesHeader.Children.Add(close);
        Grid.SetRow(usagesHeader, 2);

        var grid = new Grid { Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.Children.Add(head);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        Grid.SetRow(chrome, 2);
        grid.Children.Add(chrome);
        grid.Children.Add(usagesHeader);
        Grid.SetRow(summary, 3);
        grid.Children.Add(summary);
        var scroller = new ScrollViewer { Content = new Border { Padding = new Thickness(5, 0, 5, 8), Child = list } };
        Grid.SetRow(scroller, 4);
        grid.Children.Add(scroller);
        Content = grid;
        Focusable = false;

        debounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };
        debounce.Tick += (_, _) => { debounce.Stop(); _ = Search(); };

        AttachedToVisualTree += (_, _) =>
        {
            finder.PropertyChanged -= FinderChanged;
            finder.PropertyChanged += FinderChanged;
            Reflect();
            Draw();
            if (finder.FocusRequest > 0) TakeFocus();
        };
        DetachedFromVisualTree += (_, _) => { finder.PropertyChanged -= FinderChanged; debounce.Stop(); };
        Reflect();
        Draw();
    }

    private void FinderChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ProjectFinder.Results)) Draw();
        else if (e.PropertyName == nameof(ProjectFinder.UsagesOf))
        {
            Draw();
            if (finder.UsagesOf is null) Soon();
        }
        else if (e.PropertyName == nameof(ProjectFinder.FocusRequest)) TakeFocus();
        else if (e.PropertyName == nameof(ProjectFinder.QueryRequest)) Reflect();
    }

    private void Reflect()
    {
        if ((field.Box.Text ?? "") != finder.Query) field.Box.Text = finder.Query;
        foreach (var paint in paintToggles) paint();
    }

    public void FilesChanged() { if (this.IsAttachedToVisualTree() && finder.ShowsSearch && finder.Query.Length > 0) Soon(); }

    private void Soon()
    {
        debounce.Stop();
        debounce.Start();
    }

    private async Task Search() => await model.SearchProject();

    private void TakeFocus() => Dispatcher.UIThread.Post(() =>
    {
        field.Box.Focus();
        field.Box.SelectAll();
    });

    private Control Toggle(string glyph, string label, Func<bool> isOn, Action<bool> set, bool underline = false)
    {
        var text = new TextBlock
        {
            Text = glyph,
            FontFamily = Typefaces.Mono,
            FontSize = 11,
            FontWeight = FontWeight.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            TextDecorations = underline ? TextDecorations.Underline : null,
        };
        var face = new Border { Width = 22, Height = 20, CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1), Child = text };
        void Paint()
        {
            var on = isOn();
            text.Foreground = on ? Palette.AccentText : Palette.Label3;
            face.Background = on ? Palette.AccentTint : Brushes.Transparent;
            face.BorderBrush = on ? Palette.AccentStroke : Brushes.Transparent;
        }
        Paint();
        paintToggles.Add(Paint);
        var button = new PlainButton { Content = face };
        button.Click += (_, _) =>
        {
            set(!isOn());
            Paint();
            Soon();
        };
        button.Help(label);
        AutomationProperties.SetName(button, label);
        return button;
    }

    private void Draw()
    {
        var results = finder.Results;
        summary.Children.Clear();
        var usages = finder.UsagesOf;
        chrome.IsVisible = usages is null;
        usagesHeader.IsVisible = usages is not null;
        if (usages is not null)
        {
            usagesTitle.Inlines?.Clear();
            usagesTitle.Inlines?.Add(new Run("Usages of ") { FontSize = 12.5, Foreground = Palette.Label2 });
            usagesTitle.Inlines?.Add(new Run(usages) { FontFamily = Typefaces.Mono, FontSize = 12.5, FontWeight = FontWeight.SemiBold, Foreground = Palette.Label });
            summary.Children.Add(Ui.Text(results.UsageSummary, 11.5, Palette.Label2, FontWeight.Medium));
            if (results.CappedNote is { } capped)
            {
                var words = Ui.Text(capped, 11, Palette.Label3);
                words.TextWrapping = TextWrapping.Wrap;
                summary.Children.Add(words);
            }
        }
        else if (finder.Query.Length == 0)
        {
            var hint = Ui.Text("Every file in the project, your edits and the tests included.", 11.5, Palette.Label3);
            hint.TextWrapping = TextWrapping.Wrap;
            summary.Children.Add(hint);
        }
        else
        {
            summary.Children.Add(Ui.Text(results.Summary, 11.5, results.Problem is null ? Palette.Label2 : Palette.Negative, FontWeight.Medium));
            if (results.CappedNote is { } note)
            {
                var words = Ui.Text(note, 11, Palette.Label3);
                words.TextWrapping = TextWrapping.Wrap;
                summary.Children.Add(words);
            }
        }
        list.Children.Clear();
        if (finder.Query.Length == 0 && usages is null) return;
        foreach (var file in results.Files)
        {
            list.Children.Add(FileRow(file));
            if (finder.Folded.Contains(file.Path)) continue;
            foreach (var match in file.Matches) list.Children.Add(MatchRow(file.Path, match));
        }
    }

    private Control FileRow(ProjectSearch.FileMatches file)
    {
        var folded = finder.Folded.Contains(file.Path);
        var chevron = Ui.Image(folded ? "chevron.right" : "chevron.down", 8.5, Palette.Glyph3);
        chevron.FontWeight = FontWeight.SemiBold;
        chevron.Width = 12;
        chevron.TextAlignment = TextAlignment.Center;
        var name = Ui.Text(file.Name, 12, Palette.Label, FontWeight.Medium, mono: true);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        var folder = Ui.Text(file.Folder, 11, Palette.Label3);
        folder.MaxLines = 1;
        folder.TextTrimming = TextTrimming.CharacterEllipsis;
        var count = Ui.Text(file.Count.ToString(CultureInfo.InvariantCulture), 10.5, Palette.Label2, FontWeight.Medium, mono: true);
        count.HorizontalAlignment = HorizontalAlignment.Center;
        var badge = new Border { MinWidth = 18, MinHeight = 16, Padding = new Thickness(5, 0, 5, 0), CornerRadius = new CornerRadius(8), Background = Palette.FillStrong, Child = count, VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { Height = 24, ColumnSpacing = 5, Background = Brushes.Transparent };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        foreach (var part in new Control[] { chevron, name, folder }) part.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(chevron);
        Grid.SetColumn(name, 1);
        row.Children.Add(name);
        Grid.SetColumn(folder, 2);
        row.Children.Add(folder);
        Grid.SetColumn(badge, 3);
        row.Children.Add(badge);
        var wrap = new Border { Padding = new Thickness(5, 0, 4, 0), Background = Brushes.Transparent, Child = row };
        wrap.SizeChanged += (_, _) => folder.IsVisible = wrap.Bounds.Width - name.Bounds.Width - 80 >= 44;
        wrap.Tapped += (_, _) =>
        {
            if (!finder.Folded.Remove(file.Path)) finder.Folded.Add(file.Path);
            Draw();
        };
        wrap.Help(file.Path);
        AutomationProperties.SetName(wrap, $"{file.Path}, {file.Count} {(file.Count == 1 ? "result" : "results")}");
        return wrap;
    }

    private Control MatchRow(string path, ProjectSearch.Match match)
    {
        var key = $"{path}:{match.Line}";
        var selected = finder.Opened == key;
        var number = Ui.Text(match.Line.ToString(CultureInfo.InvariantCulture), 10.5, Palette.Label3, mono: true);
        number.MinWidth = 26;
        number.TextAlignment = TextAlignment.Right;
        number.VerticalAlignment = VerticalAlignment.Center;
        var text = new TextBlock { FontFamily = Typefaces.Mono, FontSize = 11.5, Foreground = Palette.Label2, MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
        Emphasise(text, match);
        var line = new Grid { Height = 22, ColumnSpacing = 6 };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.Children.Add(number);
        Grid.SetColumn(text, 1);
        line.Children.Add(text);
        var back = new Border { CornerRadius = new CornerRadius(5), Padding = new Thickness(6, 0, 4, 0), Child = line, Background = Brushes.Transparent };
        RowBackground.Paint(back, selected, false);
        Hover.Track(back, (hovering, _) => RowBackground.Paint(back, finder.Opened == key, hovering));
        back.Tapped += (_, _) =>
        {
            finder.Opened = key;
            model.OpenMatch(path, match);
            Draw();
        };
        back.Help($"{path}, line {match.Line}");
        AutomationProperties.SetName(back, $"Line {match.Line}: {match.Preview}");
        return back;
    }

    internal static void Emphasise(TextBlock text, ProjectSearch.Match match)
    {
        var preview = match.Preview;
        var at = 0;
        foreach (var span in match.Spans)
        {
            int from = Math.Max(at, Math.Min(span.Start, preview.Length)), to = Math.Min(span.Start + span.Length, preview.Length);
            if (from > at) text.Inlines?.Add(new Run(preview[at..from]));
            if (to <= from) continue;
            text.Inlines?.Add(new Run(preview[from..to]) { Foreground = Palette.Label, Background = Palette.AccentTint });
            at = to;
        }
        if (at < preview.Length) text.Inlines?.Add(new Run(preview[at..]));
    }
}

/// Go to file: a small palette over the code. Typing ranks the project's paths; Up and Down choose, Enter opens, Escape closes.
public sealed class QuickOpenPalette : UserControl
{
    private readonly PracticeModel model;
    private readonly ProjectFinder finder;
    private readonly PromptedField field = new("Go to file", "Go to file: type part of its name", well: false);
    private readonly StackPanel rows = new() { Spacing = 1 };
    private readonly ScrollViewer scroller;
    private List<string> list = [];

    public QuickOpenPalette(PracticeModel model, ProjectFinder finder)
    {
        this.model = model;
        this.finder = finder;
        field.Box.Text = finder.QuickQuery;
        field.Box.TextChanged += (_, _) =>
        {
            finder.QuickQuery = field.Box.Text ?? "";
            finder.QuickSelection = 0;
            Draw();
        };
        field.Box.KeyDown += (_, e) =>
        {
            switch (e.Key)
            {
                case Key.Down: finder.QuickSelection = Math.Min(Selection + 1, Math.Max(list.Count - 1, 0)); Draw(); e.Handled = true; break;
                case Key.Up: finder.QuickSelection = Math.Max(Selection - 1, 0); Draw(); e.Handled = true; break;
                case Key.Enter: Open(Selection); e.Handled = true; break;
                case Key.Escape: model.CloseQuickOpen(); e.Handled = true; break;
            }
        };
        var glass = Ui.Image("magnifyingglass", 11.5, Palette.Label3);
        glass.VerticalAlignment = VerticalAlignment.Center;
        var esc = new KeyHint("Esc") { VerticalAlignment = VerticalAlignment.Center };
        var inField = new Grid { ColumnSpacing = 7 };
        inField.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inField.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        inField.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inField.Children.Add(glass);
        Grid.SetColumn(field, 1);
        inField.Children.Add(field);
        Grid.SetColumn(esc, 2);
        inField.Children.Add(esc);
        scroller = new ScrollViewer { Content = rows, MaxHeight = 31 * 10 };
        var column = Ui.Column(6, new FieldChrome(inField, height: 30), scroller);
        Content = new Border
        {
            Width = 520,
            Padding = new Thickness(8),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Menu,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 24, OffsetY = 8, Color = Palette.PanelShadow.Color }),
            Child = column,
        };
        AutomationProperties.SetName(this, "Go to file");
        Draw();
        AttachedToVisualTree += (_, _) =>
        {
            Draw();
            field.Box.Focus();
        };
    }

    private int Selection => Math.Min(finder.QuickSelection, Math.Max(list.Count - 1, 0));

    private void Draw()
    {
        if (model.ProjectFiles is not { } files) return;
        list = finder.QuickList(files);
        rows.Children.Clear();
        if (list.Count == 0)
        {
            rows.Children.Add(new Border { Padding = new Thickness(10, 8, 10, 8), Child = Ui.Text("No file's name has those letters in that order.", 12, Palette.Label3) });
            return;
        }
        for (var i = 0; i < list.Count; i++) rows.Children.Add(Row(list[i], i == Selection, i, files));
        if (rows.Children[Selection] is Control chosen) chosen.BringIntoView();
    }

    private void Open(int index)
    {
        if (index < 0 || index >= list.Count) return;
        model.CloseQuickOpen();
        model.ShowFile(list[index]);
    }

    private Control Row(string path, bool highlighted, int index, BuildFiles files)
    {
        var parts = path.Split('/');
        var icon = Ui.Image("doc", 10.5, Palette.Glyph3);
        icon.Width = 12;
        var name = Ui.Text(parts[^1], 12, Palette.Label, FontWeight.Medium, mono: true);
        name.MaxLines = 1;
        var folder = Ui.Text(string.Join("/", parts[..^1]), 11.5, Palette.Label3);
        folder.MaxLines = 1;
        folder.TextTrimming = TextTrimming.CharacterEllipsis;
        var open = Ui.Text(files.OpenFiles.Contains(path) && finder.QuickQuery.Length == 0 ? "open" : "", 10.5, Palette.Label3);
        var line = new Grid { Height = 30, ColumnSpacing = 8 };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        foreach (var (part, at) in new (Control, int)[] { (icon, 0), (name, 1), (folder, 2), (open, 3) })
        {
            part.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(part, at);
            line.Children.Add(part);
        }
        var back = new Border { CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 0, 10, 0), Child = line, Background = highlighted ? Palette.AccentTint : Brushes.Transparent };
        Hover.Track(back, (hovering, _) => back.Background = highlighted ? Palette.AccentTint : hovering ? Palette.Fill : Brushes.Transparent);
        back.Tapped += (_, _) => Open(index);
        back.Help(path);
        AutomationProperties.SetName(back, path);
        return back;
    }
}
