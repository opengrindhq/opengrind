using Avalonia.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A stretch of the Explore table's width, from `Lower` to `Upper`.
public readonly record struct Span(double Lower, double Upper)
{
    public double Width => Upper - Lower;
}

/// Column layout for Explore's virtualized table, matching macOS and Windows pixel-for-pixel.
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

/// Controller for Explore's virtualized table (visual canvas implemented in Task 6 `ExploreTable.cs`).
public sealed partial class ExploreTableController
{
    public const int Block = 100;

    public Func<List<long>, List<CatalogRepository.ExploreRow>> Load { get; set; } = _ => [];
    public Action<CatalogRepository.ExploreRow> Open { get; set; } = _ => { };
    public Func<CatalogRepository.ExploreRow, ContextMenu?> MenuForRow { get; set; } = _ => null;
    public Action<double> WidthChanged { get; set; } = _ => { };

    public List<long> Ids { get; private set; } = [];
    public long? Current { get; private set; }
    public ExploreLayout.KindType Kind { get; set; } = ExploreLayout.KindType.Questions;
    public bool MixesSubjects { get; set; }
    public ExploreLayout.WideType Wide { get; set; } = new();
    public double ScrollTop { get; set; }

    partial void OnShown(bool resetScroll);
    partial void OnCurrentChanged();

    public void Show(List<long> ids, bool resetScroll)
    {
        Ids = ids;
        if (resetScroll) ScrollTop = 0;
        OnShown(resetScroll);
    }

    public void SetCurrent(long? rid)
    {
        if (Current == rid) return;
        Current = rid;
        OnCurrentChanged();
    }
}

public sealed partial class ExploreModel
{
    /// Context menu builder (expanded with full question actions in Task 6 `ExploreMenu.cs`).
    private ContextMenu? MenuFor(CatalogRepository.ExploreRow row)
    {
        _ = row;
        return null;
    }
}
