// Ported in part: the whole of SearchBox.swift. Missing: `WindowReporter` (the box opens on the one library window) and `KeyboardTaker` (the
// field takes the keyboard when the box is drawn, on the same turn).
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.UI.Xaml.Documents;
using Windows.Foundation;
using Windows.System;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The sidebar's way into search: a quiet field-like row with its keycap.
public sealed partial class SidebarSearchRow : PlainButton
{
    public SidebarSearchRow(Action action)
    {
        var glass = Ui.Image("magnifyingglass", 12.5, Palette.Label3);
        glass.Width = 16;
        var words = Ui.Text("Search", 13, Palette.Label3, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var keys = new KeyHint(KeyHint.Windows("⌘K")) { VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(words, 1);
        Grid.SetColumn(keys, 2);
        row.Children.Add(glass);
        row.Children.Add(words);
        row.Children.Add(keys);
        var face = new Border { Height = 32, CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 0, 8, 0), Background = Palette.Fill2, Child = row };
        Content = face;
        Click += (_, _) => action();
        this.Help("Search everything (Ctrl+K)");
        AutomationProperties.SetName(this, "Search, Control K");
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering ? Palette.Fill : Palette.Fill2;
            glass.Foreground = words.Foreground = hovering ? Palette.Label2 : Palette.Label3;
        });
    }
}

/// Ctrl+K: a box at the top centre over the library, finding questions, companies, lists and your stories. Enter opens the row, Ctrl+Enter
/// starts Practice. The field's preview of keys reads the moving keys, so they reach the box before the page's own shortcuts.
public sealed partial class SearchBox : Grid
{
    private readonly AppModel app;
    private readonly SearchBoxModel model;
    private readonly PromptedField field;
    private readonly Border box;
    private readonly StackPanel stack = new();
    private readonly ScrollViewer scroller = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, IsTabStop = false, HorizontalScrollMode = ScrollMode.Disabled };
    private readonly ItemsRepeater repeater = new() { Layout = new StackLayout { Orientation = Orientation.Vertical } };
    private readonly RowFactory factory;
    private readonly Rectangle results = Hairline.Make();
    private readonly Grid emptyNote = new() { Height = 54, Padding = new Thickness(20, 0, 20, 0) };
    private readonly Grid footer = new() { Height = 38, Padding = new Thickness(18, 0, 18, 0) };
    private readonly StackPanel moveHint;
    private readonly TextBlock footerWords;
    private readonly Rectangle footerRule = Hairline.Make();
    private readonly Grid shadowHost = new() { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top };
    private double top = 104;
    private double listMax = 400;
    private List<object> items = [];
    private string shown = "";

    public SearchBox(AppModel app, SearchBoxModel model)
    {
        this.app = app;
        this.model = model;
        // The dim over the library: a click on it closes the box.
        var dim = new Border { Background = new SolidColorBrush(Windows.UI.Color.FromArgb(148, 8, 8, 8)) };
        dim.PointerPressed += (_, _) => app.CloseSearch();
        Children.Add(dim);

        var glass = Ui.Image("magnifyingglass", 15, Palette.Label3);
        glass.FontWeight = FontWeights.Medium;
        field = new PromptedField("Search", "Search", well: false) { VerticalAlignment = VerticalAlignment.Center };
        field.Box.FontSize = 18;
        field.Box.FontFamily = Typefaces.Ui(18);
        field.Box.CharacterSpacing = Font.Tracking(-0.18, 18);
        AutomationProperties.SetName(field.Box, "Search questions, companies, lists and your stories");
        var esc = new KeyHint("esc") { VerticalAlignment = VerticalAlignment.Center };
        var fieldRow = new Grid { ColumnSpacing = 12, Height = 54, Padding = new Thickness(18, 0, 18, 0) };
        fieldRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        fieldRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        fieldRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        SetColumn(field, 1);
        SetColumn(esc, 2);
        fieldRow.Children.Add(glass);
        fieldRow.Children.Add(field);
        fieldRow.Children.Add(esc);

        factory = new RowFactory(this);
        repeater.ItemsSource = items;
        repeater.ItemTemplate = factory;
        var listHolder = new Grid { Padding = new Thickness(0, 0, 0, 8) };
        listHolder.Children.Add(repeater);
        scroller.Content = listHolder;
        var emptyWords = Ui.Text("Nothing matches. Try other words.", 13, Palette.Label3);
        emptyWords.VerticalAlignment = VerticalAlignment.Center;
        emptyNote.Children.Add(emptyWords);

        footerWords = Ui.Text("Searches questions, companies, lists and your stories", 12, Palette.Label3);
        footerWords.TextTrimming = TextTrimming.CharacterEllipsis;
        footerWords.VerticalAlignment = VerticalAlignment.Center;
        var up = new KeyHint("↑");
        var down = new KeyHint("↓");
        var move = Ui.Text("move", 12, Palette.Label3);
        move.Margin = new Thickness(2, 0, 0, 0);
        moveHint = Ui.Row(6, up, down, move);
        moveHint.HorizontalAlignment = HorizontalAlignment.Right;
        moveHint.VerticalAlignment = VerticalAlignment.Center;
        footer.Children.Add(footerWords);
        footer.Children.Add(moveHint);
        footerRule.VerticalAlignment = VerticalAlignment.Top;
        // The rule runs the box's whole width, outside the footer's own margins.
        footerRule.Margin = new Thickness(-18, 0, -18, 0);
        footer.Children.Add(footerRule);

        stack.Children.Add(fieldRow);
        stack.Children.Add(results);
        stack.Children.Add(emptyNote);
        stack.Children.Add(scroller);
        stack.Children.Add(footer);
        box = new Border
        {
            Background = Palette.Menu, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(14), Child = stack,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top,
        };
        AutomationProperties.SetName(box, "Search");
        Children.Add(box);
        // The box's soft drop, drawn by the compositor under a shape of its size.
        var shadowShape = new Rectangle { RadiusX = 14, RadiusY = 14, Fill = Palette.Menu };
        shadowHost.Children.Add(shadowShape);
        Children.Insert(1, shadowHost);
        Motion.Shadow(shadowHost, shadowShape, () => Palette.WithAlpha(Windows.UI.Color.FromArgb(255, 0, 0, 0), 0.6), 40, 28);
        box.SizeChanged += (_, e) =>
        {
            shadowHost.Width = e.NewSize.Width;
            shadowHost.Height = e.NewSize.Height;
        };

        field.Box.TextChanged += (_, _) => { if (model.Text != field.Box.Text) model.Text = field.Box.Text; };
        field.Box.PreviewKeyDown += (_, e) => Key(e);
        field.Box.GotFocus += (_, _) => model.FieldIsNowLive();
        model.PropertyChanged += (_, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(SearchBoxModel.Groups): case nameof(SearchBoxModel.IsEmptyResult): Rebuild(); break;
                case nameof(SearchBoxModel.SelectedID): Paint(); break;
            }
        };
        SizeChanged += (_, e) => Fit(e.NewSize);
        Loaded += (_, _) =>
        {
            field.Box.Text = model.Text;
            field.Box.SelectionStart = field.Box.Text.Length;
            field.Box.Focus(FocusState.Programmatic);
            Rebuild();
        };
        Rebuild();
    }

    private void Fit(Size size)
    {
        top = size.Height < 800 ? 64 : 104;
        listMax = Math.Max(120, size.Height - top - 54 - 38 - 40);
        box.Width = Math.Min(640, size.Width - 48);
        box.Margin = shadowHost.Margin = new Thickness(0, top, 0, 0);
        scroller.MaxHeight = listMax;
    }

    /// The groups' rows as one list: a label for each group, then its hits.
    private void Rebuild()
    {
        items = [];
        foreach (var group in model.Groups)
        {
            items.Add(group.Title);
            items.AddRange(group.Hits);
        }
        var hasRows = model.Groups.Count > 0;
        emptyNote.Visibility = model.IsEmptyResult ? Visibility.Visible : Visibility.Collapsed;
        results.Visibility = hasRows || model.IsEmptyResult ? Visibility.Visible : Visibility.Collapsed;
        scroller.Visibility = hasRows ? Visibility.Visible : Visibility.Collapsed;
        footer.Visibility = model.ShowsFooter ? Visibility.Visible : Visibility.Collapsed;
        footerWords.Visibility = model.Query.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        moveHint.Visibility = model.CanMove ? Visibility.Visible : Visibility.Collapsed;
        var signature = string.Join("|", items.Select(i => i is SearchHit h ? h.Id : "#" + i));
        if (signature != shown)
        {
            shown = signature;
            factory.Forget();
            repeater.ItemsSource = items;
            scroller.ChangeView(null, 0, null, true);
        }
        Paint();
    }

    /// The selected row lit, and kept in sight.
    private void Paint()
    {
        factory.Paint(model.SelectedID);
        if (model.SelectedID is { } id)
        {
            var index = items.FindIndex(i => i is SearchHit h && h.Id == id);
            if (index >= 0) DispatcherQueue.TryEnqueue(() => repeater.GetOrCreateElement(index).StartBringIntoView(new BringIntoViewOptions { AnimationDesired = false }));
        }
    }

    // Keys

    /// What a key does: the box took it, or the field keeps it. An input method composing text keeps Enter and the arrows (the field's own
    /// composition handles them before this).
    private void Key(KeyRoutedEventArgs e)
    {
        var control = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);
        var name = e.Key switch
        {
            VirtualKey.Up => "Up", VirtualKey.Down => "Down", VirtualKey.Enter => "Enter", VirtualKey.Escape => "Escape",
            VirtualKey.Left => "Left", VirtualKey.Right => "Right", VirtualKey.Back => "Back", VirtualKey.Delete => "Delete",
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

    /// Makes the box's rows as the list brings them near the screen, and keeps the ones on screen to light and dim.
    private sealed partial class RowFactory(SearchBox owner) : IElementFactory
    {
        private readonly Dictionary<string, SearchRow> live = [];

        public void Forget() => live.Clear();

        public void Paint(string? selectedID)
        {
            foreach (var (id, row) in live) row.Selected = id == selectedID;
        }

        public UIElement GetElement(ElementFactoryGetArgs args)
        {
            if (args.Data is string title)
            {
                var label = new SectionLabel(title) { Margin = new Thickness(20, 12, 20, 5) };
                return label;
            }
            var hit = (SearchHit)args.Data;
            var row = new SearchRow(hit, owner.model.Query, hit.Id == owner.model.SelectedID, point => owner.model.PointerMoved((point.X, point.Y), hit.Id), () => owner.app.Open(hit));
            live[hit.Id] = row;
            return row;
        }

        public void RecycleElement(ElementFactoryRecycleArgs args)
        {
            if (args.Element is SearchRow row) live.Remove(row.Hit.Id);
        }
    }
}

public sealed partial class SearchRow : PlainButton
{
    private readonly Border face;
    private readonly TextBlock icon;
    private readonly StackPanel keys;
    private readonly FrameworkElement rest;
    private bool selected;
    public SearchHit Hit { get; }

    public SearchRow(SearchHit hit, string query, bool isSelected, Action<Point> pointerMoved, Action action)
    {
        Hit = hit;
        selected = isSelected;
        icon = Ui.Image(hit.Kind.SystemImage, 13, Palette.Label3);
        icon.Width = 16;
        var name = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1, VerticalAlignment = VerticalAlignment.Center };
        Font.Ui(name, 13, FontWeights.Medium);
        Marked(name, hit.Title, query, FontWeights.Medium, Palette.Label);
        name.Help(hit.Title);
        var title = Ui.Row(6, name);
        if (hit.KnownAs is { } known)
        {
            var words = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1, Foreground = Palette.Label3, Margin = new Thickness(2, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            Font.Ui(words, 13);
            words.Inlines.Add(new Run { Text = "known as " });
            Marked(words, known, query, FontWeights.Normal, Palette.Label3, append: true);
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
            // A slot of one width, with or without a pill, so the category words hold a column.
            var slot = new Grid { Width = Metrics.DifficultyColumn, Height = 20 };
            if (hit.Difficulty is { } difficulty) slot.Children.Add(new DifficultyPill(difficulty));
            detail.Children.Add(slot);
        }
        detail.HorizontalAlignment = HorizontalAlignment.Right;
        detail.VerticalAlignment = VerticalAlignment.Center;
        rest = detail;

        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(title, 1);
        Grid.SetColumn(keys, 2);
        Grid.SetColumn(detail, 2);
        row.Children.Add(icon);
        row.Children.Add(title);
        row.Children.Add(keys);
        row.Children.Add(detail);
        face = new Border { Height = 38, CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 0, 12, 0), Child = row, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent), Margin = new Thickness(8, 0, 8, 0) };
        Content = face;
        Click += (_, _) => action();
        // The pointer moved over this row: it selects, as in a menu, so only one row is ever lit.
        PointerMoved += (_, e) => pointerMoved(e.GetCurrentPoint(null).Position);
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
        face.Background = selected ? Palette.AccentTint : new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        keys.Visibility = selected ? Visibility.Visible : Visibility.Collapsed;
        rest.Visibility = selected ? Visibility.Collapsed : Visibility.Visible;
    }

    /// The text with the typed words in the accent and bold, where they start a word.
    private static void Marked(TextBlock block, string text, string query, Windows.UI.Text.FontWeight weight, Brush plain, bool append = false)
    {
        if (!append) block.Inlines.Clear();
        var at = 0;
        foreach (var (start, length) in SearchBoxModel.Marks(text, query))
        {
            if (start > at) block.Inlines.Add(new Run { Text = text[at..start], Foreground = plain });
            block.Inlines.Add(new Run { Text = text.Substring(start, length), Foreground = Palette.AccentText, FontWeight = Typefaces.Weight(FontWeights.Bold) });
            at = start + length;
        }
        if (at < text.Length) block.Inlines.Add(new Run { Text = text[at..], Foreground = plain });
    }
}
