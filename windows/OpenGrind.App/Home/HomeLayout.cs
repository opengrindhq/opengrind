// Ported in part: all of HomeLayout and HomeProgress.
namespace OpenGrind.App;

/// The numbers and words Home and the Goal page work out. Pure.
public static class HomeProgress
{
    public static double Fraction(int done, int total) => total <= 0 ? 0 : Math.Min(1, (double)done / total);

    /// One kind of work has nothing to compare: its tile would be the header's number again.
    public static bool ShowsKindTiles(OpenGrind.Session.WorkTally tally) => tally.Kinds.Count > 1;

    /// What a card says about how far along you are. Nothing until something is done.
    public static string? DoneWords(int done) => done > 0 ? $"{done:N0} done" : null;

    /// The quiet link beside the goal's name: "Software engineer at Amazon", or the company alone when the goal has no role.
    public static string CompanyLink(string? role, string company)
    {
        var trimmed = role?.Trim() ?? "";
        return trimmed.Length == 0 ? company : $"{trimmed} at {company}";
    }

    /// How many tiles go side by side in a row `width` wide: all of them whenever they fit; short of that, two even rows.
    public static int TileColumns(int tiles, double width, double minimum = 104, double spacing = 10)
    {
        var fit = Math.Max(1, (int)((width + spacing) / (minimum + spacing)));
        return fit >= tiles ? tiles : Math.Max(1, Math.Min(fit, (tiles + 1) / 2));
    }

    /// Tiles too narrow for a name and a count on one line. They take the same decision together, so a row keeps one height.
    public static bool TilesAreCompact(int tiles, double width, double spacing = 10) =>
        TilesAreCompactInColumns(TileColumns(tiles, width, spacing: spacing), width, spacing);

    public static bool TilesAreCompactInColumns(int columns, double width, double spacing = 10)
    {
        var count = Math.Max(1, columns);
        return (width - spacing * (count - 1)) / count < 190;
    }
}

/// How Home fills the page. Pure.
public static class HomeLayout
{
    public const double Gap = 14;
    /// The least height the short lists' tiles share: a small tile keeps its words and a drawing. Past it the page scrolls.
    public const double TilesFloor = 300;
    /// The most: on a very tall window the drawings would look blown up.
    public const double TilesCeiling = 760;
    /// The page width from which the first list is one tall tile beside the others.
    public const double FeaturedWidth = 960;
    /// The page width from which an even grid has three columns rather than two.
    public const double ThreeColumns = 760;
    /// The page width from which the company band is one row.
    public const double WideCompanyBand = 1180;

    /// Beside the tall first tile, how many tiles go on the top row and the bottom one: two over three for six, three over three for seven
    ///. Null for any other number, which gets an even grid.
    public static (int Top, int Bottom)? FeaturedRows(int tiles)
    {
        if (tiles is not (6 or 7)) return null;
        var top = (tiles - 1) / 2;
        return (top, tiles - 1 - top);
    }

    /// Columns of the even grid. From `ThreeColumns` up the tiles fit two rows; narrower, two columns.
    public static int GridColumns(int tiles, double width) => width >= ThreeColumns ? Math.Max(3, (tiles + 1) / 2) : 2;

    /// The tiles take what the page leaves, in whole points, between the floor and the ceiling.
    public static double TilesHeight(double page, double above, double below)
    {
        var left = page - Metrics.PageTop - Metrics.PageMargin - above - below - 14;
        return Math.Min(TilesCeiling, Math.Max(TilesFloor, Math.Floor(left)));
    }
}
