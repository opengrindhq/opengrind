namespace OpenGrind.App;

/// The numbers and words the lists' and companies' pages work out. Pure.
public static class HomeProgress
{
    public static double Fraction(int done, int total) => total <= 0 ? 0 : Math.Min(1, (double)done / total);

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

/// How Home's columns share the page. Pure, so it is tested without a window.
public sealed record HomeLayout
{
    /// The lists and the company box go under the questions, side by side: beside them the questions' names would be cut.
    public bool IsStacked { get; }
    public double Rail { get; }
    public double Gap { get; }
    /// The room for the companies on a question's row. The name has the rest.
    public double CompanyWidth { get; }

    public HomeLayout(double width)
    {
        IsStacked = width < 960;
        var isWide = width > 1500;
        Rail = isWide ? 340 : 328;
        Gap = isWide ? 84 : 56;
        var row = IsStacked ? width : width - Rail - Gap;
        CompanyWidth = isWide ? 330 : Math.Min(236, Math.Round(row * 0.34));
    }
}
