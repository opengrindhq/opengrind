// The whole of ExploreTable.swift. The AppKit table becomes a scroll viewer over a canvas of rows made as they come near the screen and used
// again as they leave it; a row is a canvas of text and shapes, so a scroll creates nothing it doesn't recycle.
using System.Globalization;
using Microsoft.UI.Input;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.System;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A stretch of the table's width, from `Lower` to `Upper`.
public readonly record struct Span(double Lower, double Upper)
{
    public double Width => Upper - Lower;
}

/// Where Explore's columns sit at a width. The table's rows and the header above them both lay out from this, so they always line up.
///
/// The table reaches the panel's right edge, and its rows stop short of it: the last `Trailing` points are the scroll bar's lane, clear of
/// any row, so the bar can be grabbed without lighting or opening a question.
public sealed record ExploreLayout(double Width, ExploreLayout.KindType Kind = ExploreLayout.KindType.Questions, bool MixesSubjects = false, ExploreLayout.WideType? Wide = null)
{
    /// Code, queries and designs are solved and have a difficulty. Stories are written, so their rows show the topic and where you stand.
    /// Cards are marked, and the column beside them names their subject, so they show the difficulty and the mark; a list that mixes
    /// subjects, which no lit row names, shows each card's subject too (`MixesSubjects`).
    public enum KindType { Questions, Stories, Cards }

    public static KindType KindOf(string category) => category switch
    {
        "behavioural" => KindType.Stories,
        "fundamentals" => KindType.Cards,
        _ => KindType.Questions,
    };

    /// What a row can add as it widens.
    public enum Extra { Topic, Asked, Trend }

    /// A subject's extras, most useful first. A field is offered only where most of its subject's rows have a value (note of
    /// 11 Nov): SQL has almost no reports, so it gets only the topic, and a story's row shows its topic already. Build has six topics and
    /// nearly every question has all three formats, so neither would tell one row from the next.
    public sealed class WideType : IEquatable<WideType>
    {
        public List<Extra> Extras { get; }

        public WideType(List<Extra>? extras = null) => Extras = extras ?? [];

        public bool Equals(WideType? other) => other is not null && Extras.SequenceEqual(other.Extras);
        public override bool Equals(object? obj) => Equals(obj as WideType);
        public override int GetHashCode() => Extras.Count;
    }

    public static WideType WideOf(string category) => new(category switch
    {
        "dsa" => [Extra.Topic, Extra.Asked, Extra.Trend],
        "system-design" => [Extra.Topic, Extra.Asked],
        "build" => [Extra.Asked],
        "sql" => [Extra.Topic],
        "behavioural" => [Extra.Asked],
        "fundamentals" => [Extra.Topic, Extra.Asked],
        _ => [],
    });

    private WideType Extras => Wide ?? new WideType();

    /// The row widths at which a row takes its first, second and third extra.
    public static readonly double[] ExtraSteps = [1_040, 1_340, 1_640];
    public const double AskedWidth = 150;
    public const double TrendWidth = 84;

    public bool Shows(Extra extra)
    {
        var index = Extras.Extras.IndexOf(extra);
        return index >= 0 && index < ExtraSteps.Length && Width >= ExtraSteps[index];
    }

    /// Any extra is drawn, so the companies keep their base width and the rest goes to the extras and the name.
    private bool ShowsExtras => Extras.Extras.Count > 0 && Width >= ExtraSteps[0];

    public const double Inset = 16;
    /// From the row's content to the table's right edge, the scroll bar's lane included; the page's other rules end as far from the panel's edge.
    public const double Trailing = Metrics.PageMargin;
    /// The scroll bar's lane at the right edge, where rows neither light up nor take clicks.
    public const double Lane = 16;
    public const double Gap = 16;
    public const double RowHeight = 44;

    /// The tallest whole number of rows that fits.
    public static double WholeRows(double height) => Math.Max(RowHeight, Math.Floor(height / RowHeight) * RowHeight);

    /// The least left under the last row, so its rule never sits on the page's edge.
    public const double FootRoom = 10;

    /// How tall the table is in the room under the column titles.
    public static double TableHeight(double room) => WholeRows(room - FootRoom);

    public const double SubjectColumnGap = 36;
    /// The least a table keeps beside the column of subjects while a card is open. Below that the column gives way.
    public const double LeastTableBesideCard = 440;

    /// How wide the column of subjects is. Measured on the page as if no card were open, so opening one doesn't change it.
    public static double SubjectColumnWidth(double content, KindType kind)
    {
        var share = kind == KindType.Cards ? 0.2 : 0.16;
        return Math.Min(280, Math.Max(kind == KindType.Cards ? 210 : 200, content * share));
    }

    /// Whether the column stays beside the table. `main` is the width the page has beside a card, which hiding the column doesn't change, so
    /// this can't flip back and forth.
    public static bool SubjectColumnFits(double main, double column, bool cardOpen) =>
        !cardOpen || main - 2 * Metrics.PageMargin - column - SubjectColumnGap >= LeastTableBesideCard;

    public bool ShowsCompanies => Kind == KindType.Questions && Width >= 560;
    public bool ShowsLastAsked => Kind == KindType.Questions && Width >= 720;
    public bool ShowsTopic => Kind == KindType.Stories && Width >= 520;
    /// Narrower than this the card's name would be too short to read; the open card's eyebrow still names its subject.
    public bool ShowsSubject => Kind == KindType.Cards && MixesSubjects && Width >= 560;

    /// Between a card's columns. A pill and a mark are short, so the room they don't use goes to the name, as drawn.
    private double ColumnGap => Kind == KindType.Cards ? 12 : Gap;

    /// What a row's tooltip says: the texts drawn too wide for their column, whole. Null when none is cut.
    public static string? Tooltip(List<(string Text, double Width, Span Room)> columns)
    {
        var cut = columns.Where(c => c.Width > c.Room.Width).Select(c => c.Text).ToList();
        return cut.Count == 0 ? null : string.Join("\n", cut);
    }

    /// A row's tooltip: every text it draws in a column of its own, whole, if that column cut it.
    public string? TooltipFor(string title, string companies, string subject, string topic, string lead = "")
    {
        var columns = new List<(string Text, double Width, Span Room)> { (title, ExploreDrawing.Width(title, ExploreDrawing.TitleFont), Title) };
        void Add(string text, bool shown, Span room)
        {
            if (!shown || text.Length == 0) return;
            columns.Add((text, ExploreDrawing.Width(text, ExploreDrawing.BodyFont), room));
        }
        Add(subject, ShowsSubject, Subject);
        Add(topic, ShowsTopic, Topic);
        Add(companies, ShowsCompanies, Companies);
        Add(lead, Kind != KindType.Stories && Shows(Extra.Topic), Lead);
        return Tooltip(columns);
    }

    /// A comma list cut to the names that fit whole, so none ends in the middle of a word. The first stays even if it alone is too wide.
    /// Every row that names companies writes them this way.
    public static string WholeNames(string list, double room, Func<string, double> width)
    {
        if (width(list) <= room) return list;
        var names = list.Split(", ");
        for (var count = names.Length - 1; count > 0; count--)
        {
            var shorter = string.Join(", ", names.Take(count));
            if (width(shorter) <= room) return shorter;
        }
        return names[0];
    }

    /// How far a row's content sits inside its lit background and its rule, as on a list's page.
    public const double ContentInset = 10;
    /// The row's lit background: the same span as its rule, so it never reaches past it (as a list's row).
    public Span Highlight => new(Inset, Width - Trailing);
    public Span Status => new(Inset + ContentInset, Inset + ContentInset + 16);
    /// Where a row's content stops.
    private double End => Width - Trailing - ContentInset;
    private double RowWidth => Width - Inset - Trailing - 2 * ContentInset;
    public Span LastAsked => ShowsLastAsked ? new(End - 104, End) : new(End, End);

    public Span Companies
    {
        get
        {
            var end = ShowsLastAsked ? LastAsked.Lower - Gap : End;
            var baseWidth = Math.Min(260, Math.Max(150, Width * 0.22));
            var span = ShowsExtras ? baseWidth : TableColumns.Companies(baseWidth, RowWidth);
            return ShowsCompanies ? new(end - span, end) : new(end, end);
        }
    }

    /// Questions: the last 12 months' reports as marks, before the companies.
    public Span Trend
    {
        get
        {
            var anchor = Companies.Lower;
            return Shows(Extra.Trend) ? new(anchor - Gap - TrendWidth, anchor - Gap) : new(anchor, anchor);
        }
    }

    /// Times asked in the last 12 months and by how many companies: before the trend on a question, before your story or mark on the others.
    public Span Asked
    {
        get
        {
            var anchor = Kind == KindType.Questions ? Trend.Lower : Progress.Lower;
            return Shows(Extra.Asked) ? new(anchor - ColumnGap - AskedWidth, anchor - ColumnGap) : new(anchor, anchor);
        }
    }

    /// A card's span holds its widest pill, "Medium", with a little air: what was left over sat empty beside a cut name.
    public Span Level
    {
        get
        {
            var end = Kind == KindType.Cards ? Asked.Lower - ColumnGap : ShowsCompanies ? Asked.Lower - Gap : End;
            return new(end - (Kind == KindType.Cards ? 76 : 96), end);
        }
    }

    /// Beside the name: the topic. Stories have a topic column of their own.
    public Span Lead
    {
        get
        {
            var anchor = Kind == KindType.Cards && ShowsSubject ? Subject.Lower : Level.Lower;
            var shown = Kind != KindType.Stories && Shows(Extra.Topic);
            var span = Math.Min(240, Math.Max(160, Width * 0.12));
            return shown ? new(anchor - ColumnGap - span, anchor - ColumnGap) : new(anchor, anchor);
        }
    }

    /// Stories and cards: your story or your mark. A mark is at most "Didn't know".
    public Span Progress => new(End - (Kind == KindType.Cards ? 90 : 104), End);

    /// Cards on a list that mixes subjects: the subject each belongs to.
    public Span Subject
    {
        get
        {
            var end = Level.Lower - ColumnGap;
            return ShowsSubject ? new(end - Math.Min(200, Math.Max(120, Width * 0.2)), end) : new(end, end);
        }
    }

    /// Stories: the question's topic.
    public Span Topic
    {
        get
        {
            var end = Asked.Lower - Gap;
            var span = TableColumns.Companies(Math.Min(280, Math.Max(150, Width * 0.26)), RowWidth);
            return ShowsTopic ? new(end - span, end) : new(end, end);
        }
    }

    public Span Title
    {
        get
        {
            var end = Kind == KindType.Stories ? (ShowsTopic ? Topic.Lower : Progress.Lower) : Lead.Lower;
            return new(Status.Upper + 14, Math.Max(Status.Upper + 60, end - ColumnGap));
        }
    }
}

/// Explore's questions down the table, one to a line, across the page's whole width. A wider row shows more about each question
/// (`ExploreLayout.WideType`); past its last extra the name takes the rest. The table still works in lines of
/// `Columns` questions, which is always one.
public sealed record ExploreGrid(double Width, ExploreLayout.KindType Kind = ExploreLayout.KindType.Questions, bool MixesSubjects = false, ExploreLayout.WideType? Wide = null)
{
    public int Columns => 1;
    public ExploreLayout Cell => new(Width, Kind, MixesSubjects, Wide);
    public double Origin(int column) => 0;
    public int Column(double x) => 0;
}

/// The table in the page. The controller and its views outlive the page's own view of them, so coming back to Explore finds the list where
/// it was left.
public sealed class ExploreTableController
{
    public const int Block = 100;

    /// The element the page lays out.
    public ExploreTableView View { get; }
    public Func<List<long>, List<CatalogRepository.ExploreRow>> Load { get; set; } = _ => [];
    public Action<CatalogRepository.ExploreRow> Open { get; set; } = _ => { };
    /// The right-click menu for a row.
    public Func<CatalogRepository.ExploreRow, MenuFlyout?> MenuForRow { get; set; } = _ => null;
    public Action<double> WidthChanged { get; set; } = _ => { };

    private Panel? host;

    /// Puts the table in a page's panel, out of the panel of the page that held it before: an element has one parent.
    public void AttachTo(Panel panel)
    {
        if (host is not null && !ReferenceEquals(host, panel)) host.Children.Remove(View);
        host = panel;
        if (!panel.Children.Contains(View)) panel.Children.Add(View);
    }

    public List<long> Ids { get; private set; } = [];
    /// The row whose card is open beside the table, lit even when the table doesn't have the keyboard.
    public long? Current { get; private set; }
    private readonly Dictionary<int, Dictionary<long, CatalogRepository.ExploreRow>> blocks = [];
    /// Blocks that came back short (a read failed, or rows went in a sync): shown as they are and read again after the next scroll.
    private Dictionary<int, Dictionary<long, CatalogRepository.ExploreRow>> shortBlocks = [];
    private ExploreGrid grid = new(600);
    private const int PerLine = 1;
    private readonly Dictionary<int, ExploreRowView> live = [];
    private readonly Stack<ExploreRowView> pool = new();
    private int hovered = -1;
    private int selected = -1;
    private DateTime lastOpened = DateTime.MinValue;

    private ExploreLayout.KindType kind = ExploreLayout.KindType.Questions;
    /// The columns the rows draw: a category's kind (`ExploreModel.Kind`).
    public ExploreLayout.KindType Kind
    {
        get => kind;
        set { if (kind == value) return; kind = value; Relayout(grid with { Kind = kind }); }
    }

    private bool mixesSubjects;
    /// The list mixes subjects, so a card's row says its own (`ExploreModel.MixesSubjects`).
    public bool MixesSubjects
    {
        get => mixesSubjects;
        set { if (mixesSubjects == value) return; mixesSubjects = value; Relayout(grid with { MixesSubjects = value }); }
    }

    private ExploreLayout.WideType wide = new();
    /// What the subject's rows add as they widen (`ExploreModel.Category`).
    public ExploreLayout.WideType Wide
    {
        get => wide;
        set { if (wide.Equals(value)) return; wide = value; Relayout(grid with { Wide = value }); }
    }

    /// Blocks read since the list last changed, for the memory check.
    public int BlocksRead { get; private set; }
    public int BlocksHeld => blocks.Count;

    public ExploreTableController()
    {
        View = new ExploreTableView(this);
        View.Scrolled += () => { Realize(); KeepBlocksNearTheScreen(); };
        View.Resized += width =>
        {
            if (Math.Abs(width - grid.Width) <= 0.5) return;
            Relayout(grid with { Width = width });
            View.DispatcherQueue.TryEnqueue(() => WidthChanged(width));
        };
        View.FocusChanged += RedrawRows;
        View.HoverMoved += SetHovered;
        View.Clicked += (index, secondClick) => RowClicked(index, secondClick);
        View.ContextAsked += (index, point) => ShowMenu(index, point);
        View.KeyPressed += Key;
        Palette.Changed += RedrawRows;
    }

    /// A new list. Unless `resetScroll`, the row at the top stays at the top if it is still in it.
    public void Show(List<long> ids, bool resetScroll)
    {
        long? anchor = resetScroll ? null : TopRow() is { } top && top < Ids.Count ? Ids[top] : null;
        // The selection follows its question, not its place, so Enter still opens what was selected.
        long? keep = selected >= 0 && selected < Ids.Count ? Ids[selected] : null;
        Ids = ids;
        blocks.Clear();
        shortBlocks = [];
        BlocksRead = 0;
        View.SetRows(ids.Count);
        selected = -1;
        if (keep is { } id && ids.IndexOf(id) is var at and >= 0) selected = at;
        if (anchor is { } a && ids.IndexOf(a) is var place and >= 0) View.ScrollToOffset(place / PerLine * ExploreLayout.RowHeight);
        else if (resetScroll) View.ScrollToOffset(0);
        hovered = -1;
        RecycleAll();
        Realize();
    }

    /// How far down the list is, kept with a place on the trail.
    public double ScrollTop
    {
        get => View.Offset;
        set => View.ScrollToOffset(value);
    }

    /// The row of the card open in the panel: lit, selected and kept in sight as the card steps.
    public void SetCurrent(long? rid)
    {
        if (rid == Current) return;
        Current = rid;
        RedrawRows();
        if (rid is not { } id) return;
        var index = Ids.IndexOf(id);
        if (index < 0) return;
        Select(index);
        View.ScrollRowIntoView(index / PerLine);
    }

    /// The question the keyboard is on.
    private int? SelectedIndex => selected >= 0 && Ids.Count > 0 ? Math.Min(selected, Ids.Count - 1) : null;

    private void Select(int index)
    {
        selected = index;
        RedrawRows();
    }

    public CatalogRepository.ExploreRow? Row(int index)
    {
        if (index < 0 || index >= Ids.Count) return null;
        var block = index / Block;
        if (!blocks.ContainsKey(block) && !shortBlocks.ContainsKey(block))
        {
            var start = block * Block;
            var slice = Ids.GetRange(start, Math.Min(Ids.Count, start + Block) - start);
            var read = new Dictionary<long, CatalogRepository.ExploreRow>();
            var loaded = Load(slice);
            foreach (var row in loaded) read.TryAdd(row.Rid, row);
            BlocksRead += 1;
            if (read.Count == slice.Count) blocks[block] = read; else shortBlocks[block] = read;
        }
        var rid = Ids[index];
        if (blocks.TryGetValue(block, out var whole) && whole.TryGetValue(rid, out var found)) return found;
        return shortBlocks.TryGetValue(block, out var partial) && partial.TryGetValue(rid, out var some) ? some : null;
    }

    private int? TopRow()
    {
        var first = (int)Math.Floor(View.Offset / ExploreLayout.RowHeight) * PerLine;
        return Ids.Count > 0 && first >= 0 && first < Ids.Count ? first : null;
    }

    // Rows on screen

    private int Lines => (Ids.Count + PerLine - 1) / PerLine;

    private void RecycleAll()
    {
        foreach (var view in live.Values) { View.Remove(view); pool.Push(view); }
        live.Clear();
    }

    /// Makes the rows in and near the visible stretch, and gives back the ones that left it.
    public void Realize()
    {
        if (Ids.Count == 0) { RecycleAll(); return; }
        var height = View.ViewportHeight > 0 ? View.ViewportHeight : 800;
        var first = Math.Max(0, (int)Math.Floor(View.Offset / ExploreLayout.RowHeight) - 2);
        var last = Math.Min(Lines - 1, (int)Math.Ceiling((View.Offset + height) / ExploreLayout.RowHeight) + 2);
        foreach (var line in live.Keys.Where(l => l < first || l > last).ToList())
        {
            var gone = live[line];
            live.Remove(line);
            View.Remove(gone);
            pool.Push(gone);
        }
        for (var line = first; line <= last; line++)
        {
            if (live.TryGetValue(line, out var existing)) { existing.Configure(RowsOfLine(line), grid, HoveredOn(line), CurrentOn(line), SelectedOn(line), View.HasFocus, line == Lines - 1); continue; }
            var view = pool.Count > 0 ? pool.Pop() : new ExploreRowView();
            live[line] = view;
            View.Place(view, line * ExploreLayout.RowHeight);
            view.Configure(RowsOfLine(line), grid, HoveredOn(line), CurrentOn(line), SelectedOn(line), View.HasFocus, line == Lines - 1);
        }
    }

    private List<CatalogRepository.ExploreRow?> RowsOfLine(int line)
    {
        var first = line * PerLine;
        return [.. Enumerable.Range(first, Math.Min(PerLine, Ids.Count - first)).Select(Row)];
    }

    private int? HoveredOn(int line) => hovered >= line * PerLine && hovered < (line + 1) * PerLine ? hovered - line * PerLine : null;

    private int? CurrentOn(int line)
    {
        var first = line * PerLine;
        if (Current is not { } current || first >= Ids.Count) return null;
        var at = Ids.IndexOf(current);
        return at >= first && at < first + PerLine ? at - first : null;
    }

    private int? SelectedOn(int line) => selected >= line * PerLine && selected < (line + 1) * PerLine ? selected - line * PerLine : null;

    public void RedrawRows()
    {
        foreach (var (line, view) in live) view.Configure(RowsOfLine(line), grid, HoveredOn(line), CurrentOn(line), SelectedOn(line), View.HasFocus, line == Lines - 1);
    }

    /// Keeps the blocks within two of the rows on screen and drops the rest.
    private void KeepBlocksNearTheScreen()
    {
        if (live.Count == 0) return;
        KeepBlocks(live.Keys.Min() * PerLine, (live.Keys.Max() + 1) * PerLine);
    }

    public void KeepBlocks(int lower, int upper)
    {
        int low = lower / Block - 2, high = upper / Block + 2;
        foreach (var block in blocks.Keys.Where(b => b < low || b > high).ToList()) blocks.Remove(block);
        shortBlocks = [];
    }

    private void Relayout(ExploreGrid next)
    {
        grid = next;
        View.SetContentWidth(next.Width);
        foreach (var view in live.Values) view.Place(next);
        RedrawRows();
    }

    // Pointer and keys

    /// The question under the pointer (by its place in the list), or -1.
    private void SetHovered(int index)
    {
        if (index == hovered) return;
        hovered = index;
        RedrawRows();
        View.SetHand(index >= 0);
    }

    /// With no double action, the table sends its action for every click of a double-click.
    private void RowClicked(int index, bool secondClick)
    {
        View.Focus(FocusState.Pointer);
        if (index < 0 || index >= Ids.Count) return;
        Select(index);
        if (secondClick || Row(index) is not { } row) return;
        Open(row);
    }

    /// Right-click on a row: it is selected and offered its own menu. While a card is open only that card's row is lit, so the selection stays on it.
    private void ShowMenu(int index, Point point)
    {
        if (Row(index) is not { } row) return;
        if (Current is null) Select(index);
        if (MenuForRow(row) is { } menu) menu.ShowAt(View, new FlyoutShowOptions { Position = point });
    }

    private void OpenSelected()
    {
        if (SelectedIndex is not { } index || Row(index) is not { } row) return;
        Open(row);
    }

    private bool Key(VirtualKey key)
    {
        switch (key)
        {
            case VirtualKey.Enter:
                OpenSelected();
                return true;
            case VirtualKey.Up: Step(-1); return true;
            case VirtualKey.Down: Step(1); return true;
            case VirtualKey.PageUp: Step(-(int)(View.ViewportHeight / ExploreLayout.RowHeight)); return true;
            case VirtualKey.PageDown: Step((int)(View.ViewportHeight / ExploreLayout.RowHeight)); return true;
            case VirtualKey.Home: Jump(0); return true;
            case VirtualKey.End: Jump(Ids.Count - 1); return true;
            default: return false;
        }
    }

    /// Up and down along the questions.
    private void Step(int offset)
    {
        if (Ids.Count == 0) return;
        var index = selected >= 0 ? Math.Max(0, Math.Min(Ids.Count - 1, selected + offset)) : 0;
        Jump(index);
    }

    private void Jump(int index)
    {
        if (Ids.Count == 0) return;
        Select(Math.Max(0, Math.Min(Ids.Count - 1, index)));
        View.ScrollRowIntoView(selected / PerLine);
    }
}

/// The element behind the table: a scroll viewer over a canvas as tall as the whole list, and the pointer and keys it takes.
public sealed partial class ExploreTableView : UserControl
{
    private readonly ScrollViewer scroll = new()
    {
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        HorizontalScrollMode = ScrollMode.Disabled, IsTabStop = false, VerticalScrollMode = ScrollMode.Auto,
    };
    // At the top: a list shorter than the view would otherwise sit in its middle.
    private readonly ExploreCanvas canvas = new() { VerticalAlignment = VerticalAlignment.Top };
    private readonly ExploreTableController controller;

    public event Action? Scrolled;
    public event Action<double>? Resized;
    public event Action? FocusChanged;
    public event Action<int>? HoverMoved;
    public event Action<int, bool>? Clicked;
    public event Action<int, Point>? ContextAsked;
    public event Func<VirtualKey, bool>? KeyPressed;

    private int rows;
    public bool HasFocus { get; private set; }
    private DateTime lastClick = DateTime.MinValue;
    private int lastClickRow = -1;

    public ExploreTableView(ExploreTableController controller)
    {
        this.controller = controller;
        IsTabStop = true;
        UseSystemFocusVisuals = false;
        AutomationProperties.SetName(this, "Questions");
        scroll.Content = canvas;
        Content = scroll;
        scroll.ViewChanged += (_, _) => Scrolled?.Invoke();
        SizeChanged += (_, e) =>
        {
            canvas.Width = e.NewSize.Width;
            Resized?.Invoke(e.NewSize.Width);
            controller.Realize();
        };
        canvas.PointerMoved += (_, e) => HoverMoved?.Invoke(RowAt(e.GetCurrentPoint(canvas).Position));
        canvas.PointerExited += (_, _) => HoverMoved?.Invoke(-1);
        canvas.PointerReleased += (_, e) =>
        {
            if (e.GetCurrentPoint(canvas).Properties.PointerUpdateKind != PointerUpdateKind.LeftButtonReleased) return;
            var index = RowAt(e.GetCurrentPoint(canvas).Position);
            if (index < 0) return;
            var now = DateTime.UtcNow;
            var second = index == lastClickRow && (now - lastClick).TotalMilliseconds < 500;
            lastClick = second ? DateTime.MinValue : now;
            lastClickRow = index;
            Clicked?.Invoke(index, second);
        };
        canvas.RightTapped += (_, e) =>
        {
            var point = e.GetPosition(canvas);
            var index = RowAt(point);
            if (index >= 0) ContextAsked?.Invoke(index, e.GetPosition(this));
            e.Handled = true;
        };
        GotFocus += (_, _) => { HasFocus = true; FocusChanged?.Invoke(); };
        LostFocus += (_, _) => { HasFocus = false; FocusChanged?.Invoke(); };
        KeyDown += (_, e) => { if (KeyPressed?.Invoke(e.Key) == true) e.Handled = true; };
        Loaded += (_, _) => controller.Realize();
    }

    public double Offset => scroll.VerticalOffset;
    public double ViewportHeight => scroll.ViewportHeight;

    public void SetRows(int count)
    {
        rows = count;
        canvas.Height = count * ExploreLayout.RowHeight;
    }

    public void SetContentWidth(double width) => canvas.Width = width;

    public void ScrollToOffset(double offset) => scroll.ChangeView(null, offset, null, true);

    /// No further than it takes: a row already in sight stays where it is.
    public void ScrollRowIntoView(int line)
    {
        var top = line * ExploreLayout.RowHeight;
        var bottom = top + ExploreLayout.RowHeight;
        if (top < scroll.VerticalOffset) scroll.ChangeView(null, top, null, true);
        else if (bottom > scroll.VerticalOffset + scroll.ViewportHeight) scroll.ChangeView(null, bottom - scroll.ViewportHeight, null, true);
    }

    public void Place(ExploreRowView row, double top)
    {
        Canvas.SetTop(row, top);
        Canvas.SetLeft(row, 0);
        if (!canvas.Children.Contains(row)) canvas.Children.Add(row);
    }

    public void Remove(ExploreRowView row) => canvas.Children.Remove(row);

    public void SetHand(bool hand) => canvas.SetHand(hand);

    /// The scroll bar's lane takes no clicks and lights no row.
    private int RowAt(Point point)
    {
        if (point.X > canvas.ActualWidth - ExploreLayout.Lane || point.Y < 0) return -1;
        var index = (int)Math.Floor(point.Y / ExploreLayout.RowHeight);
        return index >= 0 && index < rows ? index : -1;
    }
}

/// The canvas the rows sit on: the one element that sets the pointing hand.
public sealed partial class ExploreCanvas : Canvas
{
    public ExploreCanvas()
    {
        // Pointer events reach an element only where it has a fill.
        Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
    }

    public void SetHand(bool hand) =>
        ProtectedCursor = hand ? InputSystemCursor.Create(InputSystemCursorShape.Hand) : InputSystemCursor.Create(InputSystemCursorShape.Arrow);
}

/// A line of the table: one question. The views are made once for a line and used again as it scrolls.
public sealed partial class ExploreRowView : Canvas
{
    private ExploreGrid grid = new(600);
    private CatalogRepository.ExploreRow? row;
    private ExploreLayout layout = new(600);
    private bool hovered, isCurrent, isSelected, tableHasFocus, isLast;

    private readonly Border lit = new() { CornerRadius = new CornerRadius(7), IsHitTestVisible = false };
    private readonly Rectangle rule = new() { Height = 1, Fill = Palette.Line, IsHitTestVisible = false };
    private readonly Canvas status = new() { Width = 16, Height = 16, IsHitTestVisible = false };
    private readonly TextBlock title = ExploreDrawing.Text(ExploreDrawing.TitleFont, Palette.Label);
    private readonly TextBlock companies = ExploreDrawing.Text(ExploreDrawing.BodyFont, Palette.Label2);
    private readonly TextBlock lastAsked = ExploreDrawing.Text(ExploreDrawing.BodyFont, Palette.Label2);
    private readonly TextBlock lead = ExploreDrawing.Text(ExploreDrawing.BodyFont, Palette.Label2);
    private readonly TextBlock askedText = ExploreDrawing.Text(ExploreDrawing.BodyFont, Palette.Label2);
    private readonly TextBlock topic = ExploreDrawing.Text(ExploreDrawing.BodyFont, Palette.Label2);
    private readonly TextBlock subject = ExploreDrawing.Text(ExploreDrawing.BodyFont, Palette.Label2);
    private readonly TextBlock progress = ExploreDrawing.Text(ExploreDrawing.BodyFont, Palette.Label2);
    private readonly Border pill = new() { Height = 20, CornerRadius = new CornerRadius(10), IsHitTestVisible = false };
    private readonly TextBlock pillText = ExploreDrawing.Text(ExploreDrawing.PillFont, Palette.Label);
    private readonly Canvas trend = new() { IsHitTestVisible = false };
    private string drawnStatus = "";
    private string drawnTrend = "";

    public ExploreRowView()
    {
        Height = ExploreLayout.RowHeight;
        pillText.VerticalAlignment = VerticalAlignment.Center;
        pill.Child = pillText;
        pill.Padding = new Thickness(8, 0, 8, 0);
        foreach (var child in new UIElement[] { lit, rule, status, title, pill, companies, lastAsked, lead, askedText, topic, subject, progress, trend }) Children.Add(child);
    }

    /// What the line shows, and in which state: under the pointer, its card open, selected with the keyboard on the table.
    public void Configure(List<CatalogRepository.ExploreRow?> rows, ExploreGrid grid, int? hoveredCell, int? currentCell, int? selectedCell, bool tableHasFocus, bool isLast)
    {
        this.grid = grid;
        layout = grid.Cell;
        row = rows.Count > 0 ? rows[0] : null;
        hovered = hoveredCell == 0;
        isCurrent = currentCell == 0;
        isSelected = selectedCell == 0;
        this.tableHasFocus = tableHasFocus;
        this.isLast = isLast;
        Draw();
    }

    /// The table changed width: the same questions in their new places.
    public void Place(ExploreGrid next)
    {
        grid = next;
        layout = next.Cell;
        Draw();
    }

    private void Draw()
    {
        Width = layout.Width;
        var highlight = layout.Highlight;
        Canvas.SetLeft(lit, highlight.Lower);
        Canvas.SetTop(lit, 2);
        lit.Width = Math.Max(0, highlight.Width);
        lit.Height = ExploreLayout.RowHeight - 4;
        lit.Background = isCurrent || (isSelected && tableHasFocus) ? Palette.AccentTint : hovered ? Palette.Hover : null;
        Canvas.SetLeft(rule, ExploreLayout.Inset);
        Canvas.SetTop(rule, ExploreLayout.RowHeight - 1);
        rule.Width = Math.Max(0, layout.Width - ExploreLayout.Inset - ExploreLayout.Trailing);
        rule.Visibility = isLast ? Visibility.Collapsed : Visibility.Visible;
        foreach (var element in new FrameworkElement[] { status, title, pill, companies, lastAsked, lead, askedText, topic, subject, progress, trend })
        {
            element.Visibility = row is null ? Visibility.Collapsed : Visibility.Visible;
        }
        if (row is not { } r)
        {
            ToolTipService.SetToolTip(this, null);
            AutomationProperties.SetName(this, "");
            return;
        }
        var mid = ExploreLayout.RowHeight / 2;
        var statusCenterX = layout.Status.Lower + 8;
        Canvas.SetLeft(status, statusCenterX - 8);
        Canvas.SetTop(status, mid - 8);

        var asked = ExploreText.Month(r.LastOn);
        var askedWords = ExploreText.Asked(r.Asked12, r.Companies12);
        var companiesText = r.Companies;
        var spoken = new List<string?>();
        HideAll();
        switch (layout.Kind)
        {
            case ExploreLayout.KindType.Questions:
                DrawStatus(r.Status.ToString(), () => ExploreDrawing.Status(r.Status));
                ExploreDrawing.Put(title, r.Title, layout.Title, mid);
                title.Foreground = Palette.Label;
                DrawPill(r.Level, layout.Level.Lower, mid);
                if (layout.ShowsCompanies)
                {
                    var room = layout.Companies.Width;
                    ExploreDrawing.Put(companies, ExploreLayout.WholeNames(companiesText, room, t => ExploreDrawing.Width(t, ExploreDrawing.BodyFont)), layout.Companies, mid);
                }
                if (layout.ShowsLastAsked) ExploreDrawing.Put(lastAsked, asked ?? "", layout.LastAsked, mid);
                spoken = [r.Title, ExploreText.Level(r.Level), ExploreText.StatusWord(r.Status), companiesText.Length == 0 ? null : $"asked at {companiesText}", asked is null ? null : $"last asked {asked.ToLowerInvariant()}"];
                break;
            case ExploreLayout.KindType.Stories:
                DrawStatus(r.HasStory ? "solved" : "none", () => ExploreDrawing.Status(r.HasStory ? QuestionStatus.Solved : QuestionStatus.None));
                ExploreDrawing.Put(progress, r.HasStory ? "Written" : "Not written", layout.Progress, mid);
                progress.Foreground = r.HasStory ? Palette.Positive : Palette.Label3;
                ExploreDrawing.Put(title, r.Title, layout.Title, mid);
                if (layout.ShowsTopic) ExploreDrawing.Put(topic, r.TopicName, layout.Topic, mid);
                spoken = [r.Title, r.TopicName.Length == 0 ? null : r.TopicName, r.HasStory ? "story written" : "no story yet"];
                break;
            default:
                DrawStatus("card" + r.CardMark, () => ExploreDrawing.Card(r.CardMark));
                DrawPill(r.Level, layout.Level.Lower, mid);
                // Only a mark is written: a card not marked yet leaves the column empty, rather than "Not seen" down every row.
                ExploreDrawing.Put(progress, r.CardMark is { } m ? m.Title : "", layout.Progress, mid);
                progress.Foreground = ExploreDrawing.Ink(r.CardMark);
                ExploreDrawing.Put(title, r.Title, layout.Title, mid);
                if (layout.ShowsSubject) ExploreDrawing.Put(subject, r.TrackName, layout.Subject, mid);
                var subjectSaid = layout.MixesSubjects && r.TrackName.Length > 0 ? r.TrackName : null;
                spoken = [r.Title, subjectSaid, ExploreText.Level(r.Level), r.TopicName.Length == 0 ? null : r.TopicName, r.CardMark is { } mark ? $"marked {mark.Title.ToLowerInvariant()}" : "not seen yet"];
                break;
        }
        // What a wide row adds, each where its subject offers it and the width allows.
        if (layout.Kind != ExploreLayout.KindType.Stories && layout.Shows(ExploreLayout.Extra.Topic)) ExploreDrawing.Put(lead, r.TopicName, layout.Lead, mid);
        if (layout.Shows(ExploreLayout.Extra.Asked)) ExploreDrawing.Put(askedText, askedWords, layout.Asked, mid);
        if (layout.Shows(ExploreLayout.Extra.Trend) && layout.Kind == ExploreLayout.KindType.Questions)
        {
            var counts = ExploreText.LastTwelve(r.Months);
            var key = string.Join(",", counts) + layout.Trend.Lower.ToString("F0", CultureInfo.InvariantCulture);
            if (key != drawnTrend) { ExploreDrawing.Trend(trend, counts); drawnTrend = key; }
            Canvas.SetLeft(trend, layout.Trend.Lower);
            Canvas.SetTop(trend, 0);
            trend.Visibility = Visibility.Visible;
        }
        AutomationProperties.SetName(this, string.Join(", ", spoken.OfType<string>()));
        ToolTipService.SetToolTip(this, layout.TooltipFor(r.Title, companiesText, r.TrackName, r.TopicName, r.TopicName));
    }

    private void HideAll()
    {
        foreach (var element in new FrameworkElement[] { pill, companies, lastAsked, lead, askedText, topic, subject, progress, trend }) element.Visibility = Visibility.Collapsed;
    }

    private void DrawStatus(string key, Func<FrameworkElement> make)
    {
        if (key == drawnStatus && status.Children.Count > 0) return;
        status.Children.Clear();
        status.Children.Add(make());
        drawnStatus = key;
    }

    private void DrawPill(int level, double x, double mid)
    {
        var (ink, fill) = (Palette.LevelInk(level), Palette.LevelFill(level));
        var word = ExploreText.Level(level);
        pillText.Text = word;
        pillText.Foreground = ink;
        pill.Background = fill;
        Canvas.SetLeft(pill, x);
        Canvas.SetTop(pill, mid - 10);
        pill.Visibility = Visibility.Visible;
    }
}

/// The pieces a row draws, with their fonts made once.
public static class ExploreDrawing
{
    public sealed record RowFont(double Size, Windows.UI.Text.FontWeight Weight);

    public static readonly RowFont TitleFont = new(13.5, FontWeights.Medium);
    public static readonly RowFont BodyFont = new(13, FontWeights.Normal);
    public static readonly RowFont PillFont = new(12, FontWeights.SemiBold);

    private static TextBlock? measurer;

    public static double Width(string text, RowFont font)
    {
        measurer ??= new TextBlock { TextWrapping = TextWrapping.NoWrap };
        measurer.FontFamily = Typefaces.Ui(font.Size);
        measurer.FontSize = font.Size;
        measurer.FontWeight = Typefaces.Weight(font.Weight);
        measurer.Text = text;
        measurer.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return measurer.DesiredSize.Width;
    }

    /// A text of a row: one line, cut with an ellipsis where its column ends.
    public static TextBlock Text(RowFont font, Brush color)
    {
        var block = new TextBlock { Foreground = color, TextTrimming = TextTrimming.CharacterEllipsis, TextWrapping = TextWrapping.NoWrap, IsHitTestVisible = false, TextLineBounds = TextLineBounds.Full };
        Font.Ui(block, font.Size, font.Weight);
        return block;
    }

    /// Puts a text in its span, centred on `mid`.
    public static void Put(TextBlock block, string text, Span span, double mid)
    {
        if (span.Width <= 4) { block.Visibility = Visibility.Collapsed; return; }
        block.Text = text;
        block.Width = span.Width;
        Canvas.SetLeft(block, span.Lower);
        Canvas.SetTop(block, mid - Math.Round(block.FontSize * 1.19) / 2);
        block.Visibility = Visibility.Visible;
    }

    /// The last 12 months' reports as bars against the row's own busiest month, on a hairline. The current month is dashed: it is still being
    /// counted.
    public static void Trend(Canvas canvas, List<int> counts)
    {
        canvas.Children.Clear();
        if (counts.Count != 12) return;
        const double bar = 5, gap = 2, tall = 16;
        var mid = ExploreLayout.RowHeight / 2;
        var peak = Math.Max(1, counts.Max());
        var baseline = mid + tall / 2;
        canvas.Children.Add(new Rectangle { Width = 12 * bar + 11 * gap, Height = 1, Fill = Palette.Line2, Margin = new Thickness(0, baseline, 0, 0) });
        for (var index = 0; index < counts.Count; index++)
        {
            var x = index * (bar + gap);
            var count = counts[index];
            var height = count > 0 ? Math.Max(2, tall * count / peak) : 0;
            if (index == counts.Count - 1)
            {
                var shown = Math.Max(height, 4);
                var outline = new Rectangle
                {
                    Width = bar - 1, Height = shown - 1, RadiusX = 1, RadiusY = 1, Stroke = Palette.Label3, StrokeThickness = 1,
                    StrokeDashArray = [1.5, 1], Margin = new Thickness(x + 0.5, baseline - shown + 0.5, 0, 0),
                };
                canvas.Children.Add(outline);
            }
            else if (height > 0)
            {
                canvas.Children.Add(new Rectangle { Width = bar, Height = height, RadiusX = 1, RadiusY = 1, Fill = Palette.AccentColor, Margin = new Thickness(x, baseline - height, 0, 0) });
            }
        }
    }

    /// Not seen: a ring. Didn't know: a red ring with a dot. Partly: half filled. Knew it: a filled disc with a tick.
    public static FrameworkElement Card(CardMark? mark)
    {
        switch (mark)
        {
            case CardMark.Knew: return Status(QuestionStatus.Solved);
            case CardMark.Partly: return Status(QuestionStatus.Attempted);
            case CardMark.Not:
                var grid = new Canvas { Width = 16, Height = 16 };
                grid.Children.Add(new Ellipse { Width = 14.5, Height = 14.5, Stroke = Palette.Negative, StrokeThickness = 1.5, Margin = new Thickness(0.75) });
                grid.Children.Add(new Ellipse { Width = 6, Height = 6, Fill = Palette.Negative, Margin = new Thickness(5) });
                return grid;
            default: return Status(QuestionStatus.None);
        }
    }

    /// A card mark's word in its colour; not seen is quiet.
    public static Brush Ink(CardMark? mark) => mark switch
    {
        null => Palette.Label3,
        CardMark.Knew => Palette.Positive,
        CardMark.Partly => Palette.Warning,
        _ => Palette.Negative,
    };

    /// Not started: a ring. Tried: half filled. Solved: a filled disc with a tick. The square is `StatusGlyph`'s size, so a ring is the same
    /// here as on a list or a company's page.
    public static FrameworkElement Status(QuestionStatus status)
    {
        var grid = new Canvas { Width = 16, Height = 16 };
        switch (status)
        {
            case QuestionStatus.None:
                grid.Children.Add(new Ellipse { Width = 14.5, Height = 14.5, Stroke = Palette.Glyph3, StrokeThickness = 1.5, Margin = new Thickness(0.75) });
                break;
            case QuestionStatus.Attempted:
                grid.Children.Add(new Ellipse { Width = 14.5, Height = 14.5, Stroke = Palette.Warning, StrokeThickness = 1.5, Margin = new Thickness(0.75) });
                // Filled on the left, as the Mac's table draws it.
                var half = new PathFigure { StartPoint = new Point(8, 0), IsClosed = true };
                half.Segments.Add(new ArcSegment { Point = new Point(8, 16), Size = new Size(8, 8), SweepDirection = SweepDirection.Counterclockwise });
                grid.Children.Add(new Microsoft.UI.Xaml.Shapes.Path { Fill = Palette.Warning, Data = new PathGeometry { Figures = { half } } });
                break;
            default:
                grid.Children.Add(new Ellipse { Width = 16, Height = 16, Fill = Palette.Positive, Opacity = status == QuestionStatus.Solved ? 1 : 0.7 });
                grid.Children.Add(new Polyline
                {
                    Points = [new Point(4.4, 8.2), new Point(7.1, 11), new Point(11.9, 5.3)], Stroke = Palette.Panel, StrokeThickness = 1.7,
                    StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
                });
                break;
        }
        return grid;
    }
}

/// Words Explore shows for its values.
public static class ExploreText
{
    /// The Includes filter's one choice (Explore and a list): questions that open Learn and Interview.
    public const string WithLessons = "Learn & Interview";

    /// Random's one choice where a list has no rooms to choose between.
    public static string OpenOneAtRandom(ExploreLayout.KindType kind) => kind switch
    {
        ExploreLayout.KindType.Questions => "Open a question",
        ExploreLayout.KindType.Stories => "Open a story",
        _ => "Open a card",
    };

    /// The status filter's choices for a kind of question, Any first.
    public static List<CatalogRepository.ExploreQuery.StatusType> StatusFilters(ExploreLayout.KindType kind) => kind switch
    {
        ExploreLayout.KindType.Questions =>
        [
            new CatalogRepository.ExploreQuery.StatusType.Any(), new CatalogRepository.ExploreQuery.StatusType.NotSolved(),
            new CatalogRepository.ExploreQuery.StatusType.Solved(), new CatalogRepository.ExploreQuery.StatusType.Attempted(),
            new CatalogRepository.ExploreQuery.StatusType.NotStarted(),
        ],
        ExploreLayout.KindType.Stories =>
        [
            new CatalogRepository.ExploreQuery.StatusType.Any(), new CatalogRepository.ExploreQuery.StatusType.NoStory(),
            new CatalogRepository.ExploreQuery.StatusType.StoryWritten(),
        ],
        _ =>
        [
            new CatalogRepository.ExploreQuery.StatusType.Any(), new CatalogRepository.ExploreQuery.StatusType.Unmarked(),
            new CatalogRepository.ExploreQuery.StatusType.Marked(CardMark.Not), new CatalogRepository.ExploreQuery.StatusType.Marked(CardMark.Partly),
            new CatalogRepository.ExploreQuery.StatusType.Marked(CardMark.Knew),
        ],
    };

    public static string StatusFilter(CatalogRepository.ExploreQuery.StatusType status) => status switch
    {
        CatalogRepository.ExploreQuery.StatusType.Any => "Any",
        CatalogRepository.ExploreQuery.StatusType.NotSolved => "Not done",
        CatalogRepository.ExploreQuery.StatusType.Solved => "Solved",
        CatalogRepository.ExploreQuery.StatusType.Attempted => "Tried",
        CatalogRepository.ExploreQuery.StatusType.NotStarted => "Not started",
        CatalogRepository.ExploreQuery.StatusType.StoryWritten => "Written",
        CatalogRepository.ExploreQuery.StatusType.NoStory => "Not written",
        CatalogRepository.ExploreQuery.StatusType.Marked m => m.Mark.Title,
        _ => "Not seen",
    };

    /// The Difficulty filter's words for a level: hard takes in expert, and says so.
    public static string LevelFilter(int level) => level >= 3 ? "Hard and expert" : Level(level);

    public static string Level(int level) => level switch
    {
        1 => "Easy",
        2 => "Medium",
        3 => "Hard",
        _ => "Expert",
    };

    /// A status in words, for what a screen reader says.
    public static string StatusWord(QuestionStatus status) => status switch
    {
        QuestionStatus.None => "not started",
        QuestionStatus.Attempted => "tried",
        QuestionStatus.SolvedWithHelp => "solved with help",
        _ => "solved",
    };

    /// "146× · 67 companies": the last 12 months. A dash when it wasn't asked in them.
    public static string Asked(int times, int companies)
    {
        if (times <= 0) return "—";
        return companies > 0 ? $"{times}× · {companies} {(companies == 1 ? "company" : "companies")}" : $"{times}×";
    }

    /// The last 12 months' report counts, oldest first, from `q_stats.months` (`YYYY-MM:n,…`).
    public static List<int> LastTwelve(string months, DateTimeOffset? now = null)
    {
        var counts = new Dictionary<string, int>();
        foreach (var part in months.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split(':');
            if (pair.Length == 2 && int.TryParse(pair[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var count)) counts[pair[0]] = count;
        }
        return [.. EvidenceDate.RecentMonths(12, now).Select(m => counts.GetValueOrDefault(m))];
    }

    /// A report month, in the app's one way of saying how long ago.
    public static string? Month(string? text, DateTimeOffset? now = null)
    {
        if (text is null || text.Length < 7 || !int.TryParse(text.AsSpan(0, 4), out var year) || !int.TryParse(text.AsSpan(5, 2), out var month)) return null;
        var today = now ?? DateTimeOffset.Now;
        return Ago.Months((today.Year - year) * 12 + (today.Month - month));
    }
}
