using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A stretch of the table's width, from `Lower` to `Upper`.
public readonly record struct Span(double Lower, double Upper)
{
    public double Width => Upper - Lower;
}

/// Where Explore's columns sit at a width. The table's rows and the header above them both lay out from this, so they always line up.
public sealed record ExploreLayout(double Width, ExploreLayout.KindType Kind = ExploreLayout.KindType.Questions, bool MixesSubjects = false, ExploreLayout.WideType? Wide = null)
{
    public enum KindType { Questions, Stories, Cards }

    public static KindType KindOf(string category) => category switch
    {
        "behavioural" => KindType.Stories,
        "fundamentals" => KindType.Cards,
        _ => KindType.Questions,
    };

    public enum Extra { Topic, Asked, Trend }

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

    public static readonly double[] ExtraSteps = [1_040, 1_340, 1_640];
    public const double AskedWidth = 150;
    public const double TrendWidth = 84;
    public const double Inset = 16;
    public const double Trailing = Metrics.PageMargin;
    public const double Lane = 16;
    public const double Gap = 16;
    public const double RowHeight = 44;
    public const double FootRoom = 10;
    public const double SubjectColumnGap = 36;
    public const double LeastTableBesideCard = 440;
    public const double ContentInset = 10;

    public bool Shows(Extra extra)
    {
        var index = Extras.Extras.IndexOf(extra);
        return index >= 0 && index < ExtraSteps.Length && Width >= ExtraSteps[index];
    }

    private bool ShowsExtras => Extras.Extras.Count > 0 && Width >= ExtraSteps[0];

    public static double WholeRows(double height) => Math.Max(RowHeight, Math.Floor(height / RowHeight) * RowHeight);
    public static double TableHeight(double room) => WholeRows(room - FootRoom);

    public static double SubjectColumnWidth(double content, KindType kind)
    {
        var share = kind == KindType.Cards ? 0.2 : 0.16;
        return Math.Min(280, Math.Max(kind == KindType.Cards ? 210 : 200, content * share));
    }

    public static bool SubjectColumnFits(double main, double column, bool cardOpen) =>
        !cardOpen || main - 2 * Metrics.PageMargin - column - SubjectColumnGap >= LeastTableBesideCard;

    public bool ShowsCompanies => Kind == KindType.Questions && Width >= 560;
    public bool ShowsLastAsked => Kind == KindType.Questions && Width >= 720;
    public bool ShowsTopic => Kind == KindType.Stories && Width >= 520;
    public bool ShowsSubject => Kind == KindType.Cards && MixesSubjects && Width >= 560;
    private double ColumnGap => Kind == KindType.Cards ? 12 : Gap;

    public static string? Tooltip(List<(string Text, double Width, Span Room)> columns)
    {
        var cut = columns.Where(c => c.Width > c.Room.Width).Select(c => c.Text).ToList();
        return cut.Count == 0 ? null : string.Join("\n", cut);
    }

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

    public Span Highlight => new(Inset, Width - Trailing);
    public Span Status => new(Inset + ContentInset, Inset + ContentInset + 16);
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

    public Span Trend
    {
        get
        {
            var anchor = Companies.Lower;
            return Shows(Extra.Trend) ? new(anchor - Gap - TrendWidth, anchor - Gap) : new(anchor, anchor);
        }
    }

    public Span Asked
    {
        get
        {
            var anchor = Kind == KindType.Questions ? Trend.Lower : Progress.Lower;
            return Shows(Extra.Asked) ? new(anchor - ColumnGap - AskedWidth, anchor - ColumnGap) : new(anchor, anchor);
        }
    }

    public Span Level
    {
        get
        {
            var end = Kind == KindType.Cards ? Asked.Lower - ColumnGap : ShowsCompanies ? Asked.Lower - Gap : End;
            return new(end - (Kind == KindType.Cards ? 76 : 96), end);
        }
    }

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

    public Span Progress => new(End - (Kind == KindType.Cards ? 90 : 104), End);

    public Span Subject
    {
        get
        {
            var end = Level.Lower - ColumnGap;
            return ShowsSubject ? new(end - Math.Min(200, Math.Max(120, Width * 0.2)), end) : new(end, end);
        }
    }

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

public sealed record ExploreGrid(double Width, ExploreLayout.KindType Kind = ExploreLayout.KindType.Questions, bool MixesSubjects = false, ExploreLayout.WideType? Wide = null)
{
    public int Columns => 1;
    public ExploreLayout Cell => new(Width, Kind, MixesSubjects, Wide);
    public double Origin(int column) => 0;
    public int Column(double x) => 0;
}

/// The virtualized table in Explore: realizes only visible rows (+/- 2), recycles row views, and caches blocks of 100 rows near the viewport.
public sealed class ExploreTableController
{
    public const int Block = 100;

    public ExploreTableView View { get; }
    public Func<List<long>, List<CatalogRepository.ExploreRow>> Load { get; set; } = _ => [];
    public Action<CatalogRepository.ExploreRow> Open { get; set; } = _ => { };
    public Func<CatalogRepository.ExploreRow, ContextMenu?> MenuForRow { get; set; } = _ => null;
    public Action<double> WidthChanged { get; set; } = _ => { };

    private Panel? host;

    public void AttachTo(Panel panel)
    {
        if (host is not null && !ReferenceEquals(host, panel)) host.Children.Remove(View);
        host = panel;
        if (!panel.Children.Contains(View)) panel.Children.Add(View);
    }

    public List<long> Ids { get; private set; } = [];
    public long? Current { get; private set; }
    private readonly Dictionary<int, Dictionary<long, CatalogRepository.ExploreRow>> blocks = [];
    private Dictionary<int, Dictionary<long, CatalogRepository.ExploreRow>> shortBlocks = [];
    private ExploreGrid grid = new(600);
    private const int PerLine = 1;
    private readonly Dictionary<int, ExploreRowView> live = [];
    private readonly Stack<ExploreRowView> pool = new();
    private int hovered = -1;
    private int selected = -1;

    private ExploreLayout.KindType kind = ExploreLayout.KindType.Questions;
    public ExploreLayout.KindType Kind
    {
        get => kind;
        set { if (kind == value) return; kind = value; Relayout(grid with { Kind = kind }); }
    }

    private bool mixesSubjects;
    public bool MixesSubjects
    {
        get => mixesSubjects;
        set { if (mixesSubjects == value) return; mixesSubjects = value; Relayout(grid with { MixesSubjects = value }); }
    }

    private ExploreLayout.WideType wide = new();
    public ExploreLayout.WideType Wide
    {
        get => wide;
        set { if (wide.Equals(value)) return; wide = value; Relayout(grid with { Wide = value }); }
    }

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
            Dispatcher.UIThread.Post(() => WidthChanged(width));
        };
        View.FocusChanged += RedrawRows;
        View.HoverMoved += SetHovered;
        View.Clicked += RowClicked;
        View.ContextAsked += ShowMenu;
        View.KeyPressed += Key;
        View.AttachedToVisualTree += (_, _) =>
        {
            Palette.Changed -= RedrawRows;
            Palette.Changed += RedrawRows;
            RedrawRows();
        };
        View.DetachedFromVisualTree += (_, _) => Palette.Changed -= RedrawRows;
    }

    public void Show(List<long> ids, bool resetScroll)
    {
        long? anchor = resetScroll ? null : TopRow() is { } top && top < Ids.Count ? Ids[top] : null;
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

    public double ScrollTop
    {
        get => View.Offset;
        set => View.ScrollToOffset(value);
    }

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

    private int Lines => (Ids.Count + PerLine - 1) / PerLine;

    private void RecycleAll()
    {
        foreach (var view in live.Values) { View.Remove(view); pool.Push(view); }
        live.Clear();
    }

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
            if (live.TryGetValue(line, out var existing))
            {
                existing.Configure(RowsOfLine(line), grid, HoveredOn(line), CurrentOn(line), SelectedOn(line), View.HasFocus, line == Lines - 1);
                continue;
            }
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
        foreach (var (line, view) in live)
            view.Configure(RowsOfLine(line), grid, HoveredOn(line), CurrentOn(line), SelectedOn(line), View.HasFocus, line == Lines - 1);
    }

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

    private void SetHovered(int index)
    {
        if (index == hovered) return;
        hovered = index;
        RedrawRows();
        View.SetHand(index >= 0);
    }

    private void RowClicked(int index, bool secondClick)
    {
        View.Focus();
        if (index < 0 || index >= Ids.Count) return;
        Select(index);
        if (secondClick || Row(index) is not { } row) return;
        Open(row);
    }

    private void ShowMenu(int index, Point point)
    {
        if (Row(index) is not { } row) return;
        if (Current is null) Select(index);
        if (MenuForRow(row) is { } menu)
        {
            menu.Placement = PlacementMode.Pointer;
            menu.Open(View);
        }
    }

    private void OpenSelected()
    {
        if (SelectedIndex is not { } index || Row(index) is not { } row) return;
        Open(row);
    }

    private bool Key(Key key)
    {
        switch (key)
        {
            case Avalonia.Input.Key.Enter: OpenSelected(); return true;
            case Avalonia.Input.Key.Up: Step(-1); return true;
            case Avalonia.Input.Key.Down: Step(1); return true;
            case Avalonia.Input.Key.PageUp: Step(-Math.Max(1, (int)(View.ViewportHeight / ExploreLayout.RowHeight))); return true;
            case Avalonia.Input.Key.PageDown: Step(Math.Max(1, (int)(View.ViewportHeight / ExploreLayout.RowHeight))); return true;
            case Avalonia.Input.Key.Home: Jump(0); return true;
            case Avalonia.Input.Key.End: Jump(Ids.Count - 1); return true;
            default: return false;
        }
    }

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

/// ScrollViewer + Canvas hosting recycled ExploreRowViews with pointer, right-click, and keyboard input.
public sealed class ExploreTableView : UserControl
{
    private readonly ScrollViewer scroll = new()
    {
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
    };
    private readonly ExploreCanvas canvas = new() { VerticalAlignment = VerticalAlignment.Top };
    private readonly ExploreTableController controller;

    public event Action? Scrolled;
    public event Action<double>? Resized;
    public event Action? FocusChanged;
    public event Action<int>? HoverMoved;
    public event Action<int, bool>? Clicked;
    public event Action<int, Point>? ContextAsked;
    public event Func<Key, bool>? KeyPressed;

    private int rows;
    public bool HasFocus { get; private set; }
    private DateTime lastClick = DateTime.MinValue;
    private int lastClickRow = -1;

    public ExploreTableView(ExploreTableController controller)
    {
        this.controller = controller;
        Focusable = true;
        AutomationProperties.SetName(this, "Questions");
        scroll.Content = canvas;
        Content = scroll;

        scroll.ScrollChanged += (_, _) => Scrolled?.Invoke();
        SizeChanged += (_, e) =>
        {
            canvas.Width = e.NewSize.Width;
            Resized?.Invoke(e.NewSize.Width);
            controller.Realize();
        };
        canvas.PointerMoved += (_, e) => HoverMoved?.Invoke(RowAt(e.GetPosition(canvas)));
        canvas.PointerExited += (_, _) => HoverMoved?.Invoke(-1);
        canvas.PointerPressed += (_, e) =>
        {
            var props = e.GetCurrentPoint(canvas).Properties;
            if (props.IsRightButtonPressed)
            {
                var index = RowAt(e.GetPosition(canvas));
                if (index >= 0) ContextAsked?.Invoke(index, e.GetPosition(this));
                e.Handled = true;
            }
        };
        canvas.PointerReleased += (_, e) =>
        {
            if (e.InitialPressMouseButton != MouseButton.Left) return;
            var index = RowAt(e.GetPosition(canvas));
            if (index < 0) return;
            var now = DateTime.UtcNow;
            var second = index == lastClickRow && (now - lastClick).TotalMilliseconds < 500;
            lastClick = second ? DateTime.MinValue : now;
            lastClickRow = index;
            Clicked?.Invoke(index, second);
        };
        GotFocus += (_, _) => { HasFocus = true; FocusChanged?.Invoke(); };
        LostFocus += (_, _) => { HasFocus = false; FocusChanged?.Invoke(); };
        KeyDown += (_, e) => { if (KeyPressed?.Invoke(e.Key) == true) e.Handled = true; };
        AttachedToVisualTree += (_, _) => controller.Realize();
    }

    public double Offset => scroll.Offset.Y;
    public double ViewportHeight => scroll.Viewport.Height;

    public void SetRows(int count)
    {
        rows = count;
        canvas.Height = count * ExploreLayout.RowHeight;
    }

    public void SetContentWidth(double width) => canvas.Width = width;

    public void ScrollToOffset(double offset) => scroll.Offset = new Vector(scroll.Offset.X, Math.Max(0, offset));

    public void ScrollRowIntoView(int line)
    {
        var top = line * ExploreLayout.RowHeight;
        var bottom = top + ExploreLayout.RowHeight;
        if (top < scroll.Offset.Y) scroll.Offset = new Vector(scroll.Offset.X, top);
        else if (bottom > scroll.Offset.Y + scroll.Viewport.Height) scroll.Offset = new Vector(scroll.Offset.X, Math.Max(0, bottom - scroll.Viewport.Height));
    }

    public void Place(ExploreRowView row, double top)
    {
        Canvas.SetTop(row, top);
        Canvas.SetLeft(row, 0);
        if (!canvas.Children.Contains(row)) canvas.Children.Add(row);
    }

    public void Remove(ExploreRowView row) => canvas.Children.Remove(row);

    public void SetHand(bool hand) => canvas.SetHand(hand);

    private int RowAt(Point point)
    {
        if (point.X > canvas.Bounds.Width - ExploreLayout.Lane || point.Y < 0) return -1;
        var index = (int)Math.Floor(point.Y / ExploreLayout.RowHeight);
        return index >= 0 && index < rows ? index : -1;
    }
}

public sealed class ExploreCanvas : Canvas
{
    private static readonly Cursor HandCursor = new(StandardCursorType.Hand);
    private static readonly Cursor ArrowCursor = new(StandardCursorType.Arrow);

    public ExploreCanvas()
    {
        Background = Brushes.Transparent;
    }

    public void SetHand(bool hand) => Cursor = hand ? HandCursor : ArrowCursor;
}

/// One recycled line of the Explore table.
public sealed class ExploreRowView : Canvas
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
        foreach (var child in new Control[] { lit, rule, status, title, pill, companies, lastAsked, lead, askedText, topic, subject, progress, trend })
            Children.Add(child);
    }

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
        SetLeft(lit, highlight.Lower);
        SetTop(lit, 2);
        lit.Width = Math.Max(0, highlight.Width);
        lit.Height = ExploreLayout.RowHeight - 4;
        lit.Background = isCurrent || (isSelected && tableHasFocus) ? Palette.AccentTint : hovered ? Palette.Hover : null;

        SetLeft(rule, ExploreLayout.Inset);
        SetTop(rule, ExploreLayout.RowHeight - 1);
        rule.Width = Math.Max(0, layout.Width - ExploreLayout.Inset - ExploreLayout.Trailing);
        rule.IsVisible = !isLast;

        foreach (var element in new Control[] { status, title, pill, companies, lastAsked, lead, askedText, topic, subject, progress, trend })
            element.IsVisible = row is not null;

        if (row is not { } r)
        {
            ToolTip.SetTip(this, null);
            AutomationProperties.SetName(this, "");
            return;
        }

        var mid = ExploreLayout.RowHeight / 2;
        var statusCenterX = layout.Status.Lower + 8;
        SetLeft(status, statusCenterX - 8);
        SetTop(status, mid - 8);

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
                ExploreDrawing.Put(progress, r.CardMark is { } m ? m.Title : "", layout.Progress, mid);
                progress.Foreground = ExploreDrawing.Ink(r.CardMark);
                ExploreDrawing.Put(title, r.Title, layout.Title, mid);
                if (layout.ShowsSubject) ExploreDrawing.Put(subject, r.TrackName, layout.Subject, mid);
                var subjectSaid = layout.MixesSubjects && r.TrackName.Length > 0 ? r.TrackName : null;
                spoken = [r.Title, subjectSaid, ExploreText.Level(r.Level), r.TopicName.Length == 0 ? null : r.TopicName, r.CardMark is { } mark ? $"marked {mark.Title.ToLowerInvariant()}" : "not seen yet"];
                break;
        }

        if (layout.Kind != ExploreLayout.KindType.Stories && layout.Shows(ExploreLayout.Extra.Topic)) ExploreDrawing.Put(lead, r.TopicName, layout.Lead, mid);
        if (layout.Shows(ExploreLayout.Extra.Asked)) ExploreDrawing.Put(askedText, askedWords, layout.Asked, mid);
        if (layout.Shows(ExploreLayout.Extra.Trend) && layout.Kind == ExploreLayout.KindType.Questions)
        {
            var counts = ExploreText.LastTwelve(r.Months);
            var key = string.Join(",", counts) + layout.Trend.Lower.ToString("F0", CultureInfo.InvariantCulture);
            if (key != drawnTrend) { ExploreDrawing.Trend(trend, counts); drawnTrend = key; }
            SetLeft(trend, layout.Trend.Lower);
            SetTop(trend, 0);
            trend.IsVisible = true;
        }

        AutomationProperties.SetName(this, string.Join(", ", spoken.OfType<string>()));
        ToolTip.SetTip(this, layout.TooltipFor(r.Title, companiesText, r.TrackName, r.TopicName, r.TopicName));
    }

    private void HideAll()
    {
        foreach (var element in new Control[] { pill, companies, lastAsked, lead, askedText, topic, subject, progress, trend })
            element.IsVisible = false;
    }

    private void DrawStatus(string key, Func<Control> make)
    {
        if (key == drawnStatus && status.Children.Count > 0) return;
        status.Children.Clear();
        status.Children.Add(make());
        drawnStatus = key;
    }

    private void DrawPill(int level, double x, double mid)
    {
        pillText.Text = ExploreText.Level(level);
        pillText.Foreground = Palette.LevelInk(level);
        pill.Background = Palette.LevelFill(level);
        SetLeft(pill, x);
        SetTop(pill, mid - 10);
        pill.IsVisible = true;
    }
}

/// Row rendering primitives and text width measurement.
public static class ExploreDrawing
{
    public sealed record RowFont(double Size, FontWeight Weight);

    public static readonly RowFont TitleFont = new(13.5, FontWeight.Medium);
    public static readonly RowFont BodyFont = new(13, FontWeight.Normal);
    public static readonly RowFont PillFont = new(12, FontWeight.SemiBold);

    private static TextBlock? measurer;

    public static double Width(string text, RowFont font)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        measurer ??= new TextBlock { TextWrapping = TextWrapping.NoWrap };
        measurer.FontFamily = Typefaces.Ui(font.Size);
        measurer.FontSize = font.Size;
        measurer.FontWeight = Typefaces.Weight(font.Weight);
        measurer.Text = text;
        measurer.Measure(Size.Infinity);
        return measurer.DesiredSize.Width;
    }

    public static TextBlock Text(RowFont font, IBrush color)
    {
        var block = new TextBlock
        {
            Foreground = color,
            TextTrimming = TextTrimming.CharacterEllipsis,
            TextWrapping = TextWrapping.NoWrap,
            IsHitTestVisible = false,
        };
        Font.Ui(block, font.Size, font.Weight);
        return block;
    }

    public static void Put(TextBlock block, string text, Span span, double mid)
    {
        if (span.Width <= 4) { block.IsVisible = false; return; }
        block.Text = text;
        block.Width = span.Width;
        Canvas.SetLeft(block, span.Lower);
        Canvas.SetTop(block, mid - Math.Round(block.FontSize * 1.19) / 2);
        block.IsVisible = true;
    }

    public static void Trend(Canvas canvas, List<int> counts)
    {
        canvas.Children.Clear();
        if (counts.Count != 12) return;
        const double bar = 5, gap = 2, tall = 16;
        var mid = ExploreLayout.RowHeight / 2;
        var peak = Math.Max(1, counts.Max());
        var baseline = mid + tall / 2;

        var hairline = new Rectangle { Width = 12 * bar + 11 * gap, Height = 1, Fill = Palette.Line2 };
        Canvas.SetLeft(hairline, 0);
        Canvas.SetTop(hairline, baseline);
        canvas.Children.Add(hairline);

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
                    Width = bar - 1,
                    Height = shown - 1,
                    RadiusX = 1,
                    RadiusY = 1,
                    Stroke = Palette.Label3,
                    StrokeThickness = 1,
                    StrokeDashArray = new AvaloniaList<double> { 1.5, 1 },
                };
                Canvas.SetLeft(outline, x + 0.5);
                Canvas.SetTop(outline, baseline - shown + 0.5);
                canvas.Children.Add(outline);
            }
            else if (height > 0)
            {
                var rect = new Rectangle { Width = bar, Height = height, RadiusX = 1, RadiusY = 1, Fill = Palette.AccentColor };
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, baseline - height);
                canvas.Children.Add(rect);
            }
        }
    }

    public static Control Card(CardMark? mark) => mark switch
    {
        CardMark.Knew => Status(QuestionStatus.Solved),
        CardMark.Partly => Status(QuestionStatus.Attempted),
        CardMark.Not => NotKnownGlyph(),
        _ => Status(QuestionStatus.None),
    };

    private static Canvas NotKnownGlyph()
    {
        var grid = new Canvas { Width = 16, Height = 16 };
        var ring = new Ellipse { Width = 14.5, Height = 14.5, Stroke = Palette.Negative, StrokeThickness = 1.5 };
        Canvas.SetLeft(ring, 0.75);
        Canvas.SetTop(ring, 0.75);
        var dot = new Ellipse { Width = 6, Height = 6, Fill = Palette.Negative };
        Canvas.SetLeft(dot, 5);
        Canvas.SetTop(dot, 5);
        grid.Children.Add(ring);
        grid.Children.Add(dot);
        return grid;
    }

    public static IBrush Ink(CardMark? mark) => mark switch
    {
        null => Palette.Label3,
        CardMark.Knew => Palette.Positive,
        CardMark.Partly => Palette.Warning,
        _ => Palette.Negative,
    };

    public static Control Status(QuestionStatus status)
    {
        var grid = new Canvas { Width = 16, Height = 16 };
        switch (status)
        {
            case QuestionStatus.None:
                var empty = new Ellipse { Width = 14.5, Height = 14.5, Stroke = Palette.Glyph3, StrokeThickness = 1.5 };
                Canvas.SetLeft(empty, 0.75);
                Canvas.SetTop(empty, 0.75);
                grid.Children.Add(empty);
                break;
            case QuestionStatus.Attempted:
                var ring = new Ellipse { Width = 14.5, Height = 14.5, Stroke = Palette.Warning, StrokeThickness = 1.5 };
                Canvas.SetLeft(ring, 0.75);
                Canvas.SetTop(ring, 0.75);
                grid.Children.Add(ring);
                var half = new StreamGeometry();
                using (var ctx = half.Open())
                {
                    ctx.BeginFigure(new Point(8, 0), isFilled: true);
                    ctx.ArcTo(new Point(8, 16), new Size(8, 8), 0, isLargeArc: false, SweepDirection.CounterClockwise);
                    ctx.EndFigure(true);
                }
                grid.Children.Add(new Avalonia.Controls.Shapes.Path { Fill = Palette.Warning, Data = half });
                break;
            default:
                grid.Children.Add(new Ellipse { Width = 16, Height = 16, Fill = Palette.Positive, Opacity = status == QuestionStatus.Solved ? 1 : 0.7 });
                grid.Children.Add(new Polyline
                {
                    Points = [new Point(4.4, 8.2), new Point(7.1, 11), new Point(11.9, 5.3)],
                    Stroke = Palette.Panel,
                    StrokeThickness = 1.7,
                    StrokeLineCap = PenLineCap.Round,
                    StrokeJoin = PenLineJoin.Round,
                });
                break;
        }
        return grid;
    }
}

/// Words Explore shows for its values.
public static class ExploreText
{
    public const string WithLessons = "Learn & Interview";

    public static string OpenOneAtRandom(ExploreLayout.KindType kind) => kind switch
    {
        ExploreLayout.KindType.Questions => "Open a question",
        ExploreLayout.KindType.Stories => "Open a story",
        _ => "Open a card",
    };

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

    public static string LevelFilter(int level) => level >= 3 ? "Hard and expert" : Level(level);

    public static string Level(int level) => level switch
    {
        1 => "Easy",
        2 => "Medium",
        3 => "Hard",
        _ => "Expert",
    };

    public static string StatusWord(QuestionStatus status) => status switch
    {
        QuestionStatus.None => "not started",
        QuestionStatus.Attempted => "tried",
        QuestionStatus.SolvedWithHelp => "solved with help",
        _ => "solved",
    };

    public static string Asked(int times, int companies)
    {
        if (times <= 0) return "—";
        return companies > 0 ? $"{times}× · {companies} {(companies == 1 ? "company" : "companies")}" : $"{times}×";
    }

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

    public static string? Month(string? text, DateTimeOffset? now = null)
    {
        if (text is null || text.Length < 7 || !int.TryParse(text.AsSpan(0, 4), out var year) || !int.TryParse(text.AsSpan(5, 2), out var month)) return null;
        var today = now ?? DateTimeOffset.Now;
        return Ago.Months((today.Year - year) * 12 + (today.Month - month));
    }
}
