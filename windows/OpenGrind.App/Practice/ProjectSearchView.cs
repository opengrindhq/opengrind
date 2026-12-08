// Ported whole: a project room's Search view and Go to file.
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// A project room's Search view and Go to file: what was typed, the toggles, what was found, and whether the palette is up. It lives as long
/// as the room, so switching the tree's column to Files and back keeps the search.
public sealed class ProjectFinder : Observable
{
    /// What the tree's column shows: the files, Search, or the files changed since the room started.
    public enum ColumnType { Files, Search, Changes }

    private ColumnType column = ColumnType.Files;
    private string? diffPath;
    private string? revertAsked;
    private ProjectSearch.Results results = new();
    private int focusRequest;
    private string? usagesOf;
    private int queryRequest;
    private bool quickOpenShown;

    public ColumnType Column { get => column; set => Set(ref column, value); }
    /// The tree's column shows Search, not the files.
    public bool ShowsSearch { get => Column == ColumnType.Search; set => Column = value ? ColumnType.Search : ColumnType.Files; }
    /// The file whose changes are on screen over the editor, opened from the Changes list or the tree.
    public string? DiffPath { get => diffPath; set => Set(ref diffPath, value); }
    /// The file whose Revert waits for the person's yes.
    public string? RevertAsked { get => revertAsked; set => Set(ref revertAsked, value); }
    /// Why the last Revert couldn't be done, for the room to say.
    private string? revertProblem;
    public string? RevertProblem { get => revertProblem; set => Set(ref revertProblem, value); }
    public string Query { get; set; } = "";
    public ProjectSearch.Options Options { get; set; } = new();
    public ProjectSearch.Results Results { get => results; private set => Set(ref results, value); }
    /// Files folded in the results.
    public HashSet<string> Folded { get; } = [];
    /// The result last opened, "path:line", marked in the list.
    public string? Opened { get; set; }
    /// Goes up to put the keyboard in the search field (Ctrl+Shift+F).
    public int FocusRequest { get => focusRequest; set => Set(ref focusRequest, value); }
    /// The name whose uses the column lists in place of a search (Find usages); null while it searches.
    public string? UsagesOf { get => usagesOf; private set => Set(ref usagesOf, value); }
    /// Goes up when the query or the options were set from outside the Search view (an assistant's lookup), so a view already built shows them.
    public int QueryRequest { get => queryRequest; set => Set(ref queryRequest, value); }
    /// Go to file (Ctrl+P).
    public bool QuickOpenShown { get => quickOpenShown; set => Set(ref quickOpenShown, value); }
    public string QuickQuery { get; set; } = "";
    public int QuickSelection { get; set; }

    /// The Search view's column: wider than the tree, for the lines.
    public const double SearchWidth = 272;

    /// The newest search asked for; an older one that ends later is dropped.
    private int searchID;

    /// Searches `files` off the window's thread, so a pattern that backtracks for its whole budget never stops the window; only the newest
    /// search's results are kept.
    public async Task Search(Dictionary<string, string> files)
    {
        // Find usages' list stays until it is closed: an edit somewhere doesn't swap it for the search.
        if (UsagesOf is not null) return;
        searchID += 1;
        int id = searchID;
        string query = Query;
        var options = Options;
        var found = await Task.Run(() => ProjectSearch.Run(query, options, files));
        if (id == searchID) Results = found;
    }

    /// Find usages: the column lists the uses of `name`, grouped by file as a search's hits are.
    public void ShowUsages(string name, ProjectSearch.Results found)
    {
        searchID += 1;
        Folded.Clear();
        Opened = null;
        UsagesOf = name;
        Results = found;
    }

    /// Back to the search, as it was typed.
    public void CloseUsages()
    {
        if (UsagesOf is null) return;
        UsagesOf = null;
        Results = new ProjectSearch.Results();
    }

    /// Go to file's list: with nothing typed, the open files first, then the rest by path.
    public List<string> QuickList(BuildFiles files)
    {
        var all = files.Project.Files.Keys.Order(StringComparer.Ordinal).ToList();
        var open = files.OpenFiles.Where(files.Project.Files.ContainsKey).ToList();
        return QuickOpen.Rank(QuickQuery, [.. open, .. all.Where(p => !open.Contains(p))]);
    }
}

#if !OG_PURE
/// The column's switch: Files, Search or Changes, as an editor's side bar has them.
public static class ProjectColumnSwitch
{
    public static FrameworkElement Make(ProjectFinder finder, Action changed)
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

/// Search across the project's files: the query with its three toggles, a line of counts, and the hits grouped by file. A click opens the file
/// at the line with the hit selected.
public sealed partial class ProjectSearchPanel : UserControl
{
    private readonly PracticeModel model;
    private readonly ProjectFinder finder;
    private readonly PromptedField field = new("Search", "Search", well: false);
    private readonly StackPanel summary = new() { Spacing = 3, Margin = new Thickness(12, 7, 12, 5) };
    private readonly StackPanel list = new() { Spacing = 1, Padding = new Thickness(5, 0, 5, 8) };
    private readonly Microsoft.UI.Dispatching.DispatcherQueueTimer debounce;
    private readonly List<Action> paintToggles = [];
    private readonly FieldChrome chrome;
    private readonly Grid usagesHeader;
    private readonly TextBlock usagesTitle = new() { TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1 };

    public ProjectSearchPanel(PracticeModel model, ProjectFinder finder, Action changed)
    {
        this.model = model;
        this.finder = finder;
        var head = new Grid { Height = 34, Padding = new Thickness(6, 0, 4, 0), ColumnSpacing = 6 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.Children.Add(ProjectColumnSwitch.Make(finder, changed));
        var label = new SectionLabel("Search") { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(label, 1);
        head.Children.Add(label);

        field.Box.Text = finder.Query;
        field.Box.FontSize = 12.5;
        field.Box.TextChanged += (_, _) =>
        {
            finder.Query = field.Box.Text;
            Soon();
        };
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key == VirtualKey.Enter) { e.Handled = true; _ = Search(); }
            else if (e.Key == VirtualKey.Escape && field.Box.Text.Length > 0) { e.Handled = true; field.Box.Text = ""; }
        };
        var inField = new Grid { ColumnSpacing = 4 };
        inField.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        inField.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
        // Find usages' title in the field's place: the name, and a way back to the search.
        usagesHeader = new Grid { Height = 30, Margin = new Thickness(14, 8, 8, 0), ColumnSpacing = 4 };
        usagesHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        usagesHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        usagesTitle.VerticalAlignment = VerticalAlignment.Center;
        usagesHeader.Children.Add(usagesTitle);
        var close = new IconButton("xmark", "Back to search", () =>
        {
            finder.CloseUsages();
            finder.FocusRequest += 1;
        }, help: "Back to the search", size: 22, iconSize: 10);
        close.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(close, 1);
        usagesHeader.Children.Add(close);
        Grid.SetRow(usagesHeader, 2);

        var grid = new Grid { Background = Palette.Panel };
        foreach (var height in new[] { GridLength.Auto, GridLength.Auto, GridLength.Auto, GridLength.Auto, new GridLength(1, GridUnitType.Star) })
            grid.RowDefinitions.Add(new RowDefinition { Height = height });
        grid.Children.Add(head);
        var line = Hairline.Make();
        Grid.SetRow(line, 1);
        grid.Children.Add(line);
        Grid.SetRow(chrome, 2);
        grid.Children.Add(chrome);
        grid.Children.Add(usagesHeader);
        Grid.SetRow(summary, 3);
        grid.Children.Add(summary);
        var scroller = new ScrollViewer { Content = list };
        Grid.SetRow(scroller, 4);
        grid.Children.Add(scroller);
        Content = grid;
        IsTabStop = false;

        // Typing, a toggle, or an edit in the files searches again, a moment after the last change.
        debounce = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread().CreateTimer();
        debounce.Interval = TimeSpan.FromMilliseconds(120);
        debounce.IsRepeating = false;
        debounce.Tick += (_, _) => _ = Search();
        // The panel is kept while the column shows the files, so it listens only while it is on screen.
        Loaded += (_, _) =>
        {
            finder.PropertyChanged -= FinderChanged;
            finder.PropertyChanged += FinderChanged;
            Reflect();
            Draw();
            if (finder.FocusRequest > 0) TakeFocus();
        };
        Unloaded += (_, _) => { finder.PropertyChanged -= FinderChanged; debounce.Stop(); };
    }

    private void FinderChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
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

    /// The field and the toggles show what the finder holds: it may have been set while this view was away.
    private void Reflect()
    {
        if (field.Box.Text != finder.Query) field.Box.Text = finder.Query;
        foreach (var paint in paintToggles) paint();
    }

    /// The files changed: search again, a moment after the last change.
    public void FilesChanged() { if (IsLoaded && finder.ShowsSearch && finder.Query.Length > 0) Soon(); }

    private void Soon()
    {
        debounce.Stop();
        debounce.Start();
    }

    private async Task Search() => await model.SearchProject();

    private void TakeFocus() => DispatcherQueue.TryEnqueue(() =>
    {
        field.Box.Focus(FocusState.Programmatic);
        field.Box.SelectAll();
    });

    private FrameworkElement Toggle(string glyph, string label, Func<bool> isOn, Action<bool> set, bool underline = false)
    {
        var text = new TextBlock { FontFamily = Typefaces.Mono, FontSize = 11, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var run = new Run { Text = glyph };
        if (underline) text.Inlines.Add(new Underline { Inlines = { run } }); else text.Inlines.Add(run);
        var face = new Border { Width = 22, Height = 20, CornerRadius = new CornerRadius(5), BorderThickness = new Thickness(1), Child = text };
        void Paint()
        {
            var on = isOn();
            text.Foreground = on ? Palette.AccentText : Palette.Label3;
            face.Background = on ? Palette.AccentTint : new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            face.BorderBrush = on ? Palette.AccentStroke : new SolidColorBrush(Microsoft.UI.Colors.Transparent);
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

    /// The counts, and the hits grouped by file.
    private void Draw()
    {
        var results = finder.Results;
        summary.Children.Clear();
        var usages = finder.UsagesOf;
        chrome.Visibility = usages is null ? Visibility.Visible : Visibility.Collapsed;
        usagesHeader.Visibility = usages is null ? Visibility.Collapsed : Visibility.Visible;
        if (usages is not null)
        {
            usagesTitle.Inlines.Clear();
            usagesTitle.Inlines.Add(new Run { Text = "Usages of ", FontSize = 12.5, Foreground = Palette.Label2 });
            usagesTitle.Inlines.Add(new Run { Text = usages, FontFamily = Typefaces.Mono, FontSize = 12.5, FontWeight = FontWeights.SemiBold, Foreground = Palette.Label });
            summary.Children.Add(Ui.Text(results.UsageSummary, 11.5, Palette.Label2, FontWeights.Medium));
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
            summary.Children.Add(Ui.Text(results.Summary, 11.5, results.Problem is null ? Palette.Label2 : Palette.Negative, FontWeights.Medium));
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

    private FrameworkElement FileRow(ProjectSearch.FileMatches file)
    {
        var folded = finder.Folded.Contains(file.Path);
        var chevron = Ui.Image(folded ? "chevron.right" : "chevron.down", 8.5, Palette.Glyph3);
        chevron.FontWeight = FontWeights.SemiBold;
        chevron.Width = 12;
        chevron.TextAlignment = TextAlignment.Center;
        var name = Ui.Text(file.Name, 12, Palette.Label, FontWeights.Medium, mono: true);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        // The folder only where a few of its letters fit beside the name.
        var folder = Ui.Text(file.Folder, 11, Palette.Label3);
        folder.MaxLines = 1;
        folder.TextTrimming = TextTrimming.CharacterEllipsis;
        folder.FlowDirection = FlowDirection.RightToLeft;
        folder.TextAlignment = TextAlignment.Left;
        var count = Ui.Text(file.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), 10.5, Palette.Label2, FontWeights.Medium, mono: true);
        count.HorizontalAlignment = HorizontalAlignment.Center;
        var badge = new Border { MinWidth = 18, MinHeight = 16, Padding = new Thickness(5, 0, 5, 0), CornerRadius = new CornerRadius(8), Background = Palette.FillStrong, Child = count, VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { Height = 24, Padding = new Thickness(5, 0, 4, 0), ColumnSpacing = 5, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foreach (var part in new FrameworkElement[] { chevron, name, folder }) part.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(chevron);
        Grid.SetColumn(name, 1);
        row.Children.Add(name);
        Grid.SetColumn(folder, 2);
        row.Children.Add(folder);
        Grid.SetColumn(badge, 3);
        row.Children.Add(badge);
        row.SizeChanged += (_, _) => folder.Visibility = row.ActualWidth - name.ActualWidth - 80 >= 44 ? Visibility.Visible : Visibility.Collapsed;
        row.Tapped += (_, _) =>
        {
            if (!finder.Folded.Remove(file.Path)) finder.Folded.Add(file.Path);
            Draw();
        };
        ToolTipService.SetToolTip(row, file.Path);
        AutomationProperties.SetName(row, $"{file.Path}, {file.Count} {(file.Count == 1 ? "result" : "results")}");
        return row;
    }

    private FrameworkElement MatchRow(string path, ProjectSearch.Match match)
    {
        var key = $"{path}:{match.Line}";
        var selected = finder.Opened == key;
        var number = Ui.Text(match.Line.ToString(System.Globalization.CultureInfo.InvariantCulture), 10.5, Palette.Label3, mono: true);
        number.MinWidth = 26;
        number.TextAlignment = TextAlignment.Right;
        number.VerticalAlignment = VerticalAlignment.Center;
        var text = new TextBlock { FontFamily = Typefaces.Mono, FontSize = 11.5, Foreground = Palette.Label2, MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
        Emphasise(text, match);
        var line = new Grid { Height = 22, Padding = new Thickness(6, 0, 4, 0), ColumnSpacing = 6 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.Children.Add(number);
        Grid.SetColumn(text, 1);
        line.Children.Add(text);
        var back = new Border { CornerRadius = new CornerRadius(5), Child = line, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        RowBackground.Paint(back, selected, false);
        Hover.Track(back, (hovering, _) => RowBackground.Paint(back, finder.Opened == key, hovering));
        back.Tapped += (_, _) =>
        {
            finder.Opened = key;
            model.OpenMatch(path, match);
            Draw();
        };
        ToolTipService.SetToolTip(back, $"{path}, line {match.Line}");
        AutomationProperties.SetName(back, $"Line {match.Line}: {match.Preview}");
        return back;
    }

    /// The line with each hit in the strongest text colour on the accent's tint.
    internal static void Emphasise(TextBlock text, ProjectSearch.Match match)
    {
        var preview = match.Preview;
        var at = 0;
        foreach (var span in match.Spans)
        {
            int from = Math.Max(at, Math.Min(span.Start, preview.Length)), to = Math.Min(span.Start + span.Length, preview.Length);
            if (from > at) text.Inlines.Add(new Run { Text = preview[at..from] });
            if (to <= from) continue;
            text.Inlines.Add(new Run { Text = preview[from..to], Foreground = Palette.Label });
            text.TextHighlighters.Add(new TextHighlighter { Background = Palette.AccentTint, Ranges = { new TextRange { StartIndex = from, Length = to - from } } });
            at = to;
        }
        if (at < preview.Length) text.Inlines.Add(new Run { Text = preview[at..] });
    }
}

/// Go to file: a small palette over the code. Typing ranks the project's paths; Up and Down choose, Enter opens, Escape closes.
public sealed partial class QuickOpenPalette : UserControl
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
            finder.QuickQuery = field.Box.Text;
            finder.QuickSelection = 0;
            Draw();
        };
        field.Box.KeyDown += (_, e) =>
        {
            switch (e.Key)
            {
                case VirtualKey.Down: finder.QuickSelection = Math.Min(Selection + 1, Math.Max(list.Count - 1, 0)); Draw(); e.Handled = true; break;
                case VirtualKey.Up: finder.QuickSelection = Math.Max(Selection - 1, 0); Draw(); e.Handled = true; break;
                case VirtualKey.Enter: Open(Selection); e.Handled = true; break;
                case VirtualKey.Escape: model.CloseQuickOpen(); e.Handled = true; break;
            }
        };
        var glass = Ui.Image("magnifyingglass", 11.5, Palette.Label3);
        glass.VerticalAlignment = VerticalAlignment.Center;
        var esc = new KeyHint("Esc") { VerticalAlignment = VerticalAlignment.Center };
        var inField = new Grid { ColumnSpacing = 7 };
        inField.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inField.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        inField.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inField.Children.Add(glass);
        Grid.SetColumn(field, 1);
        inField.Children.Add(field);
        Grid.SetColumn(esc, 2);
        inField.Children.Add(esc);
        scroller = new ScrollViewer { Content = rows, MaxHeight = 31 * 10 };
        var column = Ui.Column(6, new FieldChrome(inField, height: 30), scroller);
        Content = new Border
        {
            Width = 520, Padding = new Thickness(8), CornerRadius = new CornerRadius(10), Background = Palette.Menu, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = column, Shadow = new ThemeShadow(), Translation = new System.Numerics.Vector3(0, 0, 24),
        };
        AutomationProperties.SetName(this, "Go to file");
        Loaded += (_, _) =>
        {
            Draw();
            field.Box.Focus(FocusState.Programmatic);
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
        if (rows.Children[Selection] is FrameworkElement chosen) chosen.StartBringIntoView(new BringIntoViewOptions { AnimationDesired = false });
    }

    private void Open(int index)
    {
        if (index < 0 || index >= list.Count) return;
        model.CloseQuickOpen();
        model.ShowFile(list[index]);
    }

    private FrameworkElement Row(string path, bool highlighted, int index, BuildFiles files)
    {
        var parts = path.Split('/');
        var icon = Ui.Image("doc", 10.5, Palette.Glyph3);
        icon.Width = 12;
        var name = Ui.Text(parts[^1], 12, Palette.Label, FontWeights.Medium, mono: true);
        name.MaxLines = 1;
        var folder = Ui.Text(string.Join("/", parts[..^1]), 11.5, Palette.Label3);
        folder.MaxLines = 1;
        folder.TextTrimming = TextTrimming.CharacterEllipsis;
        var open = Ui.Text(files.OpenFiles.Contains(path) && finder.QuickQuery.Length == 0 ? "open" : "", 10.5, Palette.Label3);
        var line = new Grid { Height = 30, Padding = new Thickness(10, 0, 10, 0), ColumnSpacing = 8 };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foreach (var (part, at) in new (FrameworkElement, int)[] { (icon, 0), (name, 1), (folder, 2), (open, 3) })
        {
            part.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(part, at);
            line.Children.Add(part);
        }
        var transparent = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        var back = new Border { CornerRadius = new CornerRadius(7), Child = line, Background = highlighted ? Palette.AccentTint : transparent };
        Hover.Track(back, (hovering, _) => back.Background = highlighted ? Palette.AccentTint : hovering ? Palette.Fill : transparent);
        back.Tapped += (_, _) => Open(index);
        ToolTipService.SetToolTip(back, path);
        AutomationProperties.SetName(back, path);
        return back;
    }
}
#endif
