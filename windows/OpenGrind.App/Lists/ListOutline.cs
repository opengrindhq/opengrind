using OpenGrind.Session;

namespace OpenGrind.App;

/// An open list's questions under their headings, built from the placements in order.
public static class ListOutline
{
    /// A heading and its questions; a null title is a list with no headings.
    public sealed record Section(string? Title, List<Row> Rows);

    /// A question under a heading. `Topic` is the narrower heading the list has for it; null when the question's own topic says it.
    public sealed record Row(string Id, string? Topic);

    /// What questions with no heading go under when the rest of the list has some.
    public const string Unnamed = "Other questions";

    /// Headings of one name are one section, where the first of them stands. A leading heading that only names the round is dropped where the
    /// page already says it: on a tab for that round (`hasTabs`), and on a list that holds nothing else.
    public static List<Section> Sections(IReadOnlyList<ListPlacement> placements, bool hasTabs = false, HomeFile? file = null)
    {
        file ??= HomeFile.Shared;
        var isOneGroup = placements.Select(p => p.Groups.FirstOrDefault()).Distinct().Count() < 2;
        var sections = new List<Section>();
        var loose = new Section(null, []);
        foreach (var placement in placements)
        {
            var trail = placement.Groups;
            if (trail.Count > 0 && (hasTabs || isOneGroup) && NamesARound(trail[0], file)) trail = trail[1..];
            var section = loose;
            if (trail.Count > 0)
            {
                var title = file.PresentName(trail[0]);
                section = sections.FirstOrDefault(s => string.Equals(s.Title, title, StringComparison.OrdinalIgnoreCase));
                if (section is null) sections.Add(section = new Section(title, []));
            }
            if (section.Rows.Any(r => r.Id == placement.Item.Id)) continue;
            section.Rows.Add(new Row(placement.Item.Id, trail.Count > 1 ? trail[1] : null));
        }
        if (loose.Rows.Count == 0) return sections;
        return sections.Count == 0 ? [loose] : [.. sections, new Section(Unnamed, loose.Rows)];
    }

    private static bool NamesARound(string heading, HomeFile file)
    {
        var name = file.PresentName(heading);
        return file.Names.Any(n => n.Name == name) || file.Rounds.Any(r => r.Name == name);
    }

    /// Each question's place in the list, from 1, when it has no heading at all; nothing otherwise. Counted over the whole list, so a card
    /// opened from it counts the same whatever a filter or a tab hides.
    public static Dictionary<string, int> Numbers(IReadOnlyList<ListPlacement> list)
    {
        var places = new Dictionary<string, int>();
        if (list.Any(p => p.Groups.Count > 0)) return places;
        for (var i = 0; i < list.Count; i++) places.TryAdd(list[i].Item.Id, i + 1);
        return places;
    }

    /// The questions, top to bottom, each once.
    public static List<string> Ids(IEnumerable<Section> sections) => [.. sections.SelectMany(s => s.Rows).Select(r => r.Id).Distinct()];
}

/// How an open list shares its page. Pure, so it is tested without a window.
public sealed record ListPageLayout
{
    /// The count and the topics beside the questions; 0 when there is no room for them.
    public double Side { get; }
    public double Gap { get; }
    /// The questions' own width.
    public double Column { get; }
    /// The topic's name on the map.
    public double TopicName { get; }
    public double TopicWidth { get; }
    public double CompanyWidth { get; }
    /// The page is too narrow for the side column, so its count is a line under the name.
    public bool ShowsTotals { get; }
    private readonly bool isMine;

    /// How many words the tools have room for: all; "Add", the assessment's clock alone and "Random"; or the glyphs alone.
    public enum ToolsType { Whole, Short, Glyphs }

    /// `page` is the page's width inside its margins, and `room` what an open card's panel leaves of it. The count never comes under the
    /// name because a card opened: that would move every row under the pointer. `isMine`: a list of yours has Add questions and a cross on
    /// each row. `showsCompanies`: a list of only stories and cards has no company to name, and its topics are long.
    public ListPageLayout(double page, double room, bool isMine, bool showsCompanies = true)
    {
        this.isMine = isMine;
        var isWide = room >= 1000;
        Side = isWide ? 300 : room >= 780 ? 248 : 0;
        Gap = Side == 0 ? 0 : isWide ? 40 : 32;
        Column = Math.Max(0, room - Side - Gap);
        TopicName = isWide ? 164 : 122;
        ShowsTotals = page < 780;
        var hasRoom = Column >= 480;
        if (showsCompanies)
        {
            TopicWidth = !isWide ? 0 : isMine ? 150 : 156;
            CompanyWidth = !hasRoom ? 0 : !isWide ? 150 : isMine ? 176 : 180;
        }
        else TopicWidth = !hasRoom ? 0 : isWide ? 230 : 180;
    }

    /// `more` is the width of the chips only some lists have.
    public ToolsType Tools(double more = 0)
    {
        var width = Column - more;
        return width >= (isMine ? 660 : 490) ? ToolsType.Whole : width >= 410 ? ToolsType.Short : ToolsType.Glyphs;
    }
}
