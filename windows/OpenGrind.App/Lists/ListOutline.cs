using System.Text.Json;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// A list's questions as a tree of sections, built from the placements in order.
public static class ListOutline
{
    public sealed class Node(string id, string name, int depth)
    {
        public string Id { get; } = id;
        public string Name { get; } = name;
        public int Depth { get; set; } = depth;
        public List<Node> Children { get; set; } = [];
        public List<ListPlacement> Items { get; set; } = [];
        /// On the root: a section that isn't drawn, because its name is already on screen. What was in it keeps its ids, so its folds carry over.
        public string? Skipped { get; set; }
        public List<ListPlacement> AllItems => [.. Items, .. Children.SelectMany(c => c.AllItems)];

        /// This section one level up, with its sections.
        public Node Raised() => new(Id, Name, Depth - 1) { Children = [.. Children.Select(c => c.Raised())], Items = Items };
    }

    /// `under`: the name already on screen above these questions. A sole top-level section of that name would only repeat it.
    public static Node Tree(IEnumerable<ListPlacement> placements, string? under = null)
    {
        var root = new Node("", "", 0);
        static void Insert(ListPlacement placement, Node node, int level)
        {
            if (level >= placement.Groups.Count) { node.Items.Add(placement); return; }
            var name = placement.Groups[level];
            var childID = node.Id + "/" + name;
            var child = node.Children.FirstOrDefault(c => c.Id == childID);
            if (child is null) node.Children.Add(child = new Node(childID, name, level + 1));
            Insert(placement, child, level + 1);
        }
        foreach (var placement in placements) Insert(placement, root, 0);
        if (under is not null && root.Items.Count == 0 && root.Children.Count == 1 && string.Equals(root.Children[0].Name, under, StringComparison.OrdinalIgnoreCase))
        {
            var sole = root.Children[0];
            return new Node("", "", 0) { Children = [.. sole.Children.Select(c => c.Raised())], Items = sole.Items, Skipped = sole.Id };
        }
        return root;
    }

    /// One line of a list on the page: a section's row or a question. A flat run of these is what lets the page make only the lines in view.
    public abstract record Content;
    public sealed record SectionContent(Node Node, bool Open) : Content;
    public sealed record QuestionContent(ListPlacement Placement, Node? Section, bool EndsRun) : Content;

    public sealed class Line(Content content)
    {
        public Content Content { get; } = content;

        public string Id => Content switch
        {
            SectionContent s => "section:" + s.Node.Id,
            QuestionContent q => QuestionID(q.Placement.Item.Id, q.Placement.Groups),
            _ => "",
        };

        /// A question is known by its section too: a list may hold one question in two sections.
        public static string QuestionID(string id, List<string> groups) => "question:" + string.Join("/", groups) + ":" + id;
    }

    /// What is drawn on one line of the page: a section, or as many of one section's questions as the page has columns for.
    public sealed class Row(List<Line> lines)
    {
        public List<Line> Lines { get; } = lines;
        public string Id => Lines[0].Id;

        /// The last line of a section's questions, which leaves a little room under it.
        public bool EndsRun => Lines.LastOrDefault()?.Content is QuestionContent { EndsRun: true };

        public bool Holds(string line) => Lines.Any(l => l.Id == line);
    }

    /// The lines laid out `columns` to a row. Questions share a row only with others of their own section, and those outside any section with
    /// each other.
    public static List<Row> Rows(List<Line> lines, int columns)
    {
        // A question's section, "" outside any; null for a section's own line, which shares with nothing.
        static string? SectionOf(Line line) => line.Content is QuestionContent q ? q.Section?.Id ?? "" : null;
        var rows = new List<Row>();
        foreach (var line in lines)
        {
            if (rows.Count > 0 && rows[^1].Lines.Count < columns && SectionOf(line) is { } own && SectionOf(rows[^1].Lines[0]) is { } theirs && own == theirs)
                rows[^1].Lines.Add(line);
            else
                rows.Add(new Row([line]));
        }
        return rows;
    }

    /// What the page draws, top to bottom: the questions outside any section, then each section with something to show, and inside an open one
    /// its questions and then its own sections.
    public static List<Line> Lines(Node root, Func<ListPlacement, bool> isVisible, Func<Node, bool> isOpen)
    {
        List<Line> Questions(Node node, Node? section)
        {
            var shown = node.Items.Where(isVisible).ToList();
            return [.. shown.Select((placement, i) => new Line(new QuestionContent(placement, section, i == shown.Count - 1)))];
        }
        List<Line> Section(Node node)
        {
            if (!node.AllItems.Any(isVisible)) return [];
            var open = isOpen(node);
            var head = new Line(new SectionContent(node, open));
            return open ? [head, .. Questions(node, node), .. node.Children.SelectMany(Section)] : [head];
        }
        return [.. Questions(root, null), .. root.Children.SelectMany(Section)];
    }

    /// Each question's place in `list`, from 1, when it has no section at all; nothing otherwise. Counted over the whole list,
    /// before any filter or Goal page tile, so a number stays with its question whatever hides the rows above it.
    public static Dictionary<string, int> Numbers(List<ListPlacement> list)
    {
        var output = new Dictionary<string, int>();
        if (HasSections(list)) return output;
        for (var i = 0; i < list.Count; i++) output.TryAdd(list[i].Item.Id, i + 1);
        return output;
    }

    /// Whether any of a list's questions sits in a section. Asked of the whole list, never of what a tile shows.
    public static bool HasSections(List<ListPlacement> placements) => placements.Any(p => p.Groups.Count > 0);

    /// A list with questions and no section has nothing to fold: folds kept from when it had sections are forgotten. An empty
    /// list, such as one whose catalog isn't read yet, says nothing about its sections, so its folds stay.
    public static bool ForgetsFolds(ListFolding folding, List<ListPlacement> placements) =>
        placements.Count > 0 && !HasSections(placements) && !folding.IsClear;

    /// The ids of the sections a question sits inside.
    public static HashSet<string> Path(List<string> groups)
    {
        var output = new HashSet<string>();
        var id = "";
        foreach (var name in groups)
        {
            id += "/" + name;
            output.Add(id);
        }
        return output;
    }
}

/// Which sections the person folded or opened. Only a difference from the section's default is stored, so a section nobody has touched keeps
/// following the rule.
public sealed class ListFolds
{
    public HashSet<string> Opened { get; set; } = [];
    public HashSet<string> Closed { get; set; } = [];

    public bool IsOpen(string id, bool fallback)
    {
        if (Closed.Contains(id)) return false;
        if (Opened.Contains(id)) return true;
        return fallback;
    }

    public void Set(string id, bool open, bool fallback)
    {
        Opened.Remove(id);
        Closed.Remove(id);
        if (open == fallback) return;
        if (open) Opened.Add(id); else Closed.Add(id);
    }

    public bool IsEmpty => Opened.Count == 0 && Closed.Count == 0;

    public ListFolds Copy() => new() { Opened = [.. Opened], Closed = [.. Closed] };

    public bool Same(ListFolds other) => Opened.SetEquals(other.Opened) && Closed.SetEquals(other.Closed);
}

/// How a list is folded on screen. A click is remembered, as a difference from the rule. Collapse all and Expand all are not: they last until
/// you leave the list, and they forget the clicks, so it opens around the next question again next time.
public sealed class ListFolding(ListFolds remembered, bool? all)
{
    public ListFolds Remembered { get; set; } = remembered;
    /// Whether Expand all (true) or Collapse all (false) was pressed. Until then each section follows the rule.
    public bool? All { get; set; } = all;

    /// Nothing remembered and no Expand all or Collapse all: a list with no sections has no use for more.
    public bool IsClear => Remembered.IsEmpty && All is null;

    /// `holdsCard`: the card in the panel is in this section. Its row must be on screen, whatever was folded.
    public bool IsOpen(string id, bool rule, bool holdsCard = false) => holdsCard || Remembered.IsOpen(id, All ?? rule);

    public void Set(string id, bool open, bool rule) => Remembered.Set(id, open, All ?? rule);

    public void FoldAll(bool open)
    {
        Remembered = new ListFolds();
        All = open;
    }

    public bool AllOpen(IEnumerable<string> ids, Func<string, bool> rule, Func<string, bool>? holdsCard = null) =>
        ids.All(id => IsOpen(id, rule(id), holdsCard?.Invoke(id) ?? false));
}

/// Where folds are kept: a preference of this PC, remembered across launches (`settings.json`).
public sealed class ListFoldMemory(string key, LocalDefaults settings)
{
    public string Key { get; } = key;

    public static ListFoldMemory List(string id, LocalDefaults settings) => new("lists.folds." + id, settings);
    public static ListFoldMemory Gallery(LocalDefaults settings) => new("lists.galleryFolds", settings);

    public ListFolds Load()
    {
        var folds = new ListFolds();
        if (settings.Get(Key) is not { } text) return folds;
        try
        {
            using var document = JsonDocument.Parse(text);
            foreach (var id in document.RootElement.GetProperty("opened").EnumerateArray()) if (id.GetString() is { } s) folds.Opened.Add(s);
            foreach (var id in document.RootElement.GetProperty("closed").EnumerateArray()) if (id.GetString() is { } s) folds.Closed.Add(s);
        }
        catch { return new ListFolds(); }
        return folds;
    }

    public void Save(ListFolds folds)
    {
        if (folds.IsEmpty) { Forget(); return; }
        using var stream = new MemoryStream();
        using (var json = new Utf8JsonWriter(stream))
        {
            json.WriteStartObject();
            json.WriteStartArray("opened");
            foreach (var id in folds.Opened.Order(StringComparer.Ordinal)) json.WriteStringValue(id);
            json.WriteEndArray();
            json.WriteStartArray("closed");
            foreach (var id in folds.Closed.Order(StringComparer.Ordinal)) json.WriteStringValue(id);
            json.WriteEndArray();
            json.WriteEndObject();
        }
        settings.Set(Key, System.Text.Encoding.UTF8.GetString(stream.ToArray()));
    }

    public void Forget() => settings.Set(Key, null);
}

#if !OG_PURE
/// A section's row: a chevron, its name and how much of it is done.
public sealed partial class ListSectionRow : PlainButton
{
    public ListSectionRow(string name, int solved, int total, bool open, bool top, Action toggle)
    {
        var done = total > 0 && solved == total;
        var chevron = Ui.Image("chevron.right", 10, Palette.Label3);
        chevron.FontWeight = FontWeights.Bold;
        chevron.Width = 12;
        chevron.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
        chevron.RenderTransform = new RotateTransform { Angle = open ? 90 : 0 };
        var title = Ui.Text(name, top ? 13.5 : 13, done ? Palette.Label3 : Palette.Label, top ? FontWeights.Bold : FontWeights.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        var count = Ui.Text($"{solved:N0} of {total:N0}", 11, done ? Palette.Positive : Palette.Label3, mono: true);
        count.VerticalAlignment = VerticalAlignment.Center;
        var bar = new FillBar(total == 0 ? 0 : (double)solved / total, 3) { Width = 90, VerticalAlignment = VerticalAlignment.Center };
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(title, 1);
        Grid.SetColumn(count, 2);
        Grid.SetColumn(bar, 3);
        row.Children.Add(chevron);
        row.Children.Add(title);
        row.Children.Add(count);
        row.Children.Add(bar);
        var face = new Border { Height = top ? 38 : 34, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(7), Child = row, Background = top ? Palette.Raised : null };
        Content = face;
        Click += (_, _) => toggle();
        AutomationProperties.SetName(this, $"{(open ? "Collapse" : "Expand")} {name}");
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Raised2 : top ? Palette.Raised : null);
    }
}
#endif
