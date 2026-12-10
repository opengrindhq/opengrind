using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Ctrl+K command palette: searches questions, companies, lists, and stories.
public sealed class SearchBox : Grid
{
    private readonly AppModel app;
    private readonly SearchBoxModel model;
    private readonly PromptedField field;
    private readonly Border box;
    private readonly StackPanel stack = new();
    private readonly ScrollViewer scroller = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };
    private readonly StackPanel rowsPanel = new() { Margin = new Thickness(0, 0, 0, 8) };
    private readonly Dictionary<string, SearchRow> liveRows = [];
    private readonly Rectangle results = Hairline.Make();
    private readonly Grid emptyNote = new() { Height = 54, Margin = new Thickness(20, 0, 20, 0) };
    private readonly Grid footer = new() { Height = 38 };
    private readonly StackPanel moveHint;
    private readonly TextBlock footerWords;
    private readonly Rectangle footerRule = Hairline.Make();
    private double top = 104;
    private double listMax = 400;
    private List<object> items = [];
    private string shown = "";

    public SearchBox(AppModel app, SearchBoxModel model)
    {
        this.app = app;
        this.model = model;

        var dim = new Border { Background = new SolidColorBrush(Color.FromArgb(148, 8, 8, 8)) };
        dim.PointerPressed += (_, _) => app.CloseSearch();
        Children.Add(dim);

        var glass = Ui.Image("magnifyingglass", 15, Palette.Label3);
        glass.FontWeight = FontWeight.Medium;
        field = new PromptedField("Search", "Search", well: false) { VerticalAlignment = VerticalAlignment.Center };
        field.Box.FontSize = 18;
        field.Box.FontFamily = Typefaces.Ui(18);
        field.Box.LetterSpacing = Font.Tracking(-0.18, 18);
        AutomationProperties.SetName(field.Box, "Search questions, companies, lists and your stories");
        var esc = new KeyHint("esc") { VerticalAlignment = VerticalAlignment.Center };
        var fieldRow = new Grid { ColumnSpacing = 12, Height = 54, Margin = new Thickness(18, 0, 18, 0) };
        fieldRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        fieldRow.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        fieldRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        SetColumn(field, 1);
        SetColumn(esc, 2);
        fieldRow.Children.Add(glass);
        fieldRow.Children.Add(field);
        fieldRow.Children.Add(esc);

        scroller.Content = rowsPanel;
        var emptyWords = Ui.Text("Nothing matches. Try other words.", 13, Palette.Label3);
        emptyWords.VerticalAlignment = VerticalAlignment.Center;
        emptyNote.Children.Add(emptyWords);

        footerWords = Ui.Text("Searches questions, companies, lists and your stories", 12, Palette.Label3);
        footerWords.TextTrimming = TextTrimming.CharacterEllipsis;
        footerWords.VerticalAlignment = VerticalAlignment.Center;
        footerWords.Margin = new Thickness(18, 0, 18, 0);
        var up = new KeyHint("↑");
        var down = new KeyHint("↓");
        var move = Ui.Text("move", 12, Palette.Label3);
        move.Margin = new Thickness(2, 0, 0, 0);
        moveHint = Ui.Row(6, up, down, move);
        moveHint.HorizontalAlignment = HorizontalAlignment.Right;
        moveHint.VerticalAlignment = VerticalAlignment.Center;
        moveHint.Margin = new Thickness(0, 0, 18, 0);
        footerRule.VerticalAlignment = VerticalAlignment.Top;
        footer.Children.Add(footerRule);
        footer.Children.Add(footerWords);
        footer.Children.Add(moveHint);

        stack.Children.Add(fieldRow);
        stack.Children.Add(results);
        stack.Children.Add(emptyNote);
        stack.Children.Add(scroller);
        stack.Children.Add(footer);
        box = new Border
        {
            Background = Palette.Menu,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(14),
            Child = stack,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Top,
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 40, OffsetY = 28, Color = Color.FromArgb(153, 0, 0, 0) }),
        };
        AutomationProperties.SetName(box, "Search");
        Children.Add(box);

        field.Box.TextChanged += (_, _) =>
        {
            var text = field.Box.Text ?? "";
            if (model.Text != text) model.Text = text;
        };
        AddHandler(InputElement.KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape)
            {
                e.Handled = true;
                app.CloseSearch();
            }
        }, RoutingStrategies.Tunnel);
        field.Box.AddHandler(InputElement.KeyDownEvent, (_, e) => OnBoxKey(e), RoutingStrategies.Tunnel);
        field.Box.GotFocus += (_, _) => model.FieldIsNowLive();
        void OnModelChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            var name = e.PropertyName;
            void Handle()
            {
                switch (name)
                {
                    case nameof(SearchBoxModel.Text):
                        if ((field.Box.Text ?? "") != model.Text) field.Box.Text = model.Text;
                        break;
                    case nameof(SearchBoxModel.Groups):
                    case nameof(SearchBoxModel.IsEmptyResult):
                        Rebuild();
                        break;
                    case nameof(SearchBoxModel.SelectedID):
                        Paint();
                        break;
                }
            }
            if (Dispatcher.UIThread.CheckAccess()) Handle();
            else Dispatcher.UIThread.Post(Handle);
        }
        SizeChanged += (_, e) => Fit(e.NewSize);
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= OnModelChanged;
            model.PropertyChanged += OnModelChanged;
            field.Box.Text = model.Text;
            field.Box.CaretIndex = model.Text.Length;
            Dispatcher.UIThread.Post(() => field.Box.Focus());
            Rebuild();
        };
        DetachedFromVisualTree += (_, _) => model.PropertyChanged -= OnModelChanged;
        Rebuild();
    }

    private void Fit(Size size)
    {
        top = size.Height < 800 ? 64 : 104;
        listMax = Math.Max(120, size.Height - top - 54 - 38 - 40);
        box.Width = Math.Min(640, Math.Max(260, size.Width - 48));
        box.Margin = new Thickness(0, top, 0, 0);
        scroller.MaxHeight = listMax;
    }

    private void Rebuild()
    {
        items = [];
        foreach (var group in model.Groups)
        {
            items.Add(group.Title);
            items.AddRange(group.Hits);
        }
        var hasRows = model.Groups.Count > 0;
        emptyNote.IsVisible = model.IsEmptyResult;
        results.IsVisible = hasRows || model.IsEmptyResult;
        scroller.IsVisible = hasRows;
        footer.IsVisible = model.ShowsFooter;
        footerWords.IsVisible = model.Query.Length == 0;
        moveHint.IsVisible = model.CanMove;
        var signature = string.Join("|", items.Select(i => i is SearchHit h ? h.Id : "#" + i));
        if (signature != shown)
        {
            shown = signature;
            rowsPanel.Children.Clear();
            liveRows.Clear();
            foreach (var item in items)
            {
                if (item is string title)
                {
                    rowsPanel.Children.Add(new SectionLabel(title) { Margin = new Thickness(20, 12, 20, 5) });
                }
                else if (item is SearchHit hit)
                {
                    var captured = hit;
                    var row = new SearchRow(captured, model.Query, captured.Id == model.SelectedID,
                        pt => model.PointerMoved((pt.X, pt.Y), captured.Id),
                        () => app.Open(captured));
                    liveRows[captured.Id] = row;
                    rowsPanel.Children.Add(row);
                }
            }
            scroller.Offset = new Vector(0, 0);
        }
        Paint();
    }

    private void Paint()
    {
        foreach (var (id, row) in liveRows) row.Selected = id == model.SelectedID;
        if (model.SelectedID is { } selected && liveRows.TryGetValue(selected, out var target))
            Dispatcher.UIThread.Post(() => target.BringIntoView());
    }

    private void OnBoxKey(KeyEventArgs e)
    {
        var control = e.KeyModifiers.HasFlag(KeyModifiers.Control);
        var name = e.Key switch
        {
            Key.Up => "Up",
            Key.Down => "Down",
            Key.Enter => "Enter",
            Key.Escape => "Escape",
            Key.Left => "Left",
            Key.Right => "Right",
            Key.Back => "Back",
            Key.Delete => "Delete",
            _ => e.Key.ToString(),
        };
        switch (SearchKey.Of(name, control))
        {
            case SearchKey.Up: model.Move(-1); break;
            case SearchKey.Down: model.Move(1); break;
            case SearchKey.Open:
                if (model.Selected is { } hit) app.Open(hit);
                break;
            case SearchKey.Practice:
                if (model.Selected is { } practice) app.PracticeHit(practice);
                break;
            case SearchKey.Close: app.CloseSearch(); break;
            case SearchKey.Leave:
                app.CloseSearch();
                return;
            default: return;
        }
        e.Handled = true;
    }
}

public sealed class SearchRow : PlainButton
{
    private readonly Border face;
    private readonly TextBlock icon;
    private readonly StackPanel keys;
    private readonly Control rest;
    private bool selected;

    public SearchHit Hit { get; }

    public SearchRow(SearchHit hit, string query, bool isSelected, Action<Point> pointerMoved, Action action)
    {
        Hit = hit;
        selected = isSelected;
        icon = Ui.Image(hit.Kind.SystemImage, 13, Palette.Label3);
        icon.Width = 16;
        var name = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1, VerticalAlignment = VerticalAlignment.Center };
        Font.Ui(name, 13, FontWeight.Medium);
        Marked(name, hit.Title, query, Palette.Label);
        name.Help(hit.Title);
        var title = Ui.Row(6, name);
        if (hit.KnownAs is { } known)
        {
            var words = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1, Foreground = Palette.Label3, Margin = new Thickness(2, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            Font.Ui(words, 13);
            words.Inlines?.Add(new Run("known as "));
            Marked(words, known, query, Palette.Label3, append: true);
            title.Children.Add(words);
        }
        title.VerticalAlignment = VerticalAlignment.Center;

        var open = Ui.Text(hit.Kind == SearchHit.KindType.More ? "Show" : "Open", 12, Palette.Label3);
        open.VerticalAlignment = VerticalAlignment.Center;
        keys = Ui.Row(6, open, new KeyHint(KeyHint.Windows("↩")) { VerticalAlignment = VerticalAlignment.Center });
        if (hit.CanPractice)
        {
            var practice = Ui.Text("Practice", 12, Palette.Label3);
            practice.Margin = new Thickness(6, 0, 0, 0);
            practice.VerticalAlignment = VerticalAlignment.Center;
            keys.Children.Add(practice);
            keys.Children.Add(new KeyHint(KeyHint.Windows("⌘↩")) { VerticalAlignment = VerticalAlignment.Center });
        }
        keys.HorizontalAlignment = HorizontalAlignment.Right;
        keys.VerticalAlignment = VerticalAlignment.Center;

        var detail = Ui.Row(8);
        if (hit.Detail is { } words2)
        {
            var text = Ui.Text(words2, 12, Palette.Label3);
            text.VerticalAlignment = VerticalAlignment.Center;
            detail.Children.Add(text);
        }
        if (hit.Kind == SearchHit.KindType.Question)
        {
            var slot = new Grid { Width = Metrics.DifficultyColumn, Height = 20 };
            if (hit.Difficulty is { } difficulty) slot.Children.Add(new DifficultyPill(difficulty));
            detail.Children.Add(slot);
        }
        detail.HorizontalAlignment = HorizontalAlignment.Right;
        detail.VerticalAlignment = VerticalAlignment.Center;
        rest = detail;

        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(title, 1);
        Grid.SetColumn(keys, 2);
        Grid.SetColumn(detail, 2);
        row.Children.Add(icon);
        row.Children.Add(title);
        row.Children.Add(keys);
        row.Children.Add(detail);
        face = new Border { Height = 38, CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 0, 12, 0), Child = row, Background = Brushes.Transparent, Margin = new Thickness(8, 0, 8, 0) };
        Content = face;
        Click += (_, _) => action();
        PointerMoved += (_, e) => pointerMoved(e.GetPosition(null));
        AutomationProperties.SetName(this, hit.Target is SearchHit.TargetType.More more ? $"See all {more.Group}"
            : string.Join(", ", new[] { hit.Title, hit.KnownAs is { } k ? $"known as {k}" : null, hit.Detail }.OfType<string>()));
        Paint();
    }

    public bool Selected
    {
        get => selected;
        set { if (selected == value) return; selected = value; Paint(); }
    }

    private void Paint()
    {
        icon.Foreground = selected ? Palette.AccentText : Palette.Label3;
        face.Background = selected ? Palette.AccentTint : Brushes.Transparent;
        keys.IsVisible = selected;
        rest.IsVisible = !selected;
    }

    private static void Marked(TextBlock block, string text, string query, IBrush plain, bool append = false)
    {
        if (!append) block.Inlines?.Clear();
        var at = 0;
        foreach (var (start, length) in SearchBoxModel.Marks(text, query))
        {
            if (start > at) block.Inlines?.Add(new Run(text[at..start]) { Foreground = plain });
            block.Inlines?.Add(new Run(text.Substring(start, length)) { Foreground = Palette.AccentText, FontWeight = Typefaces.Weight(FontWeight.Bold) });
            at = start + length;
        }
        if (at < text.Length) block.Inlines?.Add(new Run(text[at..]) { Foreground = plain });
    }
}
