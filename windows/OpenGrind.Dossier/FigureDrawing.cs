using System.Globalization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// The data kinds of `figures.yaml` drawn as SVG, in the figure classes the statement themes (`FigureSanitizer.ThemedClasses`),
/// and the default figure a question gets when it has none.
///
/// Every drawing is laid out on a 400-wide canvas, as the hand-drawn ones are, so the page
/// scales all of them alike: labels are 12 to 14 units, which is about 11 to 16 points at the
/// column widths the statement pane has. A drawing that would need smaller text returns null
/// instead of an unreadable picture.
internal static class FigureDrawing
{
    // MARK: - Entry points

    /// The SVG for one data figure of a question, or null when its kind isn't drawn here, the
    /// parameter it names isn't there, or the example is too big to read at this size.
    internal static string? Svg(CatalogQuestion.Figure figure, CatalogSignature? signature, List<CatalogQuestion.Test> examples)
    {
        if (examples.FirstOrDefault(t => t.Id == figure.Test) is not { } test) return null;
        var marks = figure.Marks ?? [];
        if (figure.Kind == "calls")
        {
            return Calls(signature, test, limit: 14) is { } calls ? Compose([new Part(null, calls)]) : null;
        }
        if (RawEnum.Parse<Kind>(figure.Kind) is not { } kind
            || Resolve(kind, figure.Value, signature, test, marks, figure.Directed ?? false, limit: 16) is not { } drawing)
            return null;
        return Compose([new Part(null, drawing)]);
    }

    /// One figure drawn from Example 1 and the signature alone, for a question with no
    /// `figures.yaml`. No marks, and no words but the data's: the caption names the example and
    /// its values, the alt text says what is drawn.
    ///
    /// Only the shapes the signature states outright are drawn: a tree, a linked list, a grid
    /// (`grid<…>`), a plain list of values or a string, and the calls of a class. A bare
    /// `list<list<int>>` may be edges, intervals or a matrix, and the signature doesn't say, so
    /// it gets nothing. A lone number gets nothing either. A list or string is drawn only from
    /// `defaultSequenceSize` values: a shorter one is as clear in the example's text as in boxes.
    ///
    /// How many values a plain list, or characters a string, a default figure draws. Under five the
    /// example's own text already shows it at a glance; over 24 it needs two rows of cells too small
    /// to be worth more than the text.
    internal static readonly Range DefaultSequenceSize = 5..25;

    private static bool InDefaultSequenceSize(int size) => size >= DefaultSequenceSize.Start.Value && size < DefaultSequenceSize.End.Value;

    internal static (string Kind, StatementFigure Figure)? DefaultFigure(CatalogSignature? signature, List<CatalogQuestion.Test> examples)
    {
        if (signature is null || examples.FirstOrDefault() is not { } test) return null;
        var id = test.Id;
        if (signature.Kind == "class")
        {
            if (Calls(signature, test, limit: 10) is not { } drawing) return null;
            var svg = Compose([new Part(null, drawing)]);
            return ("calls", new StatementFigure(
                $"{id}-calls", svg,
                $"Example 1: the calls made to {signature.Name} and what each returns.",
                CallsAlt(signature, test)));
        }
        var parts = new List<Part>();
        var captions = new List<string>();
        var alts = new List<string>();
        var kinds = new List<Kind>();
        foreach (var param in signature.Params ?? [])
        {
            if (parts.Count >= 2) continue;
            if (param.Passed == false || Kind.Stated(param.Type) is not { } kind || test.Args[param.Name] is not { } value) continue;
            if ((kind == Kind.Array || kind == Kind.String) && !InDefaultSequenceSize(SequenceSize(value))) continue;
            if (Render(kind, value, null, [], false, 12, null) is not { } drawing) continue;
            parts.Add(new Part(param.Name, drawing));
            captions.Add(Caption(param.Name, value, kind));
            alts.Add(Describe(param.Name, value, kind));
            kinds.Add(kind);
        }
        if (parts.Count == 0) return null;
        var first = kinds[0];
        // One drawing needs no label; two do, to tell which is which.
        if (parts.Count == 1) parts[0].Name = null;
        var composed = Compose(parts);
        var kindName = kinds.Count == 1 ? RawEnum.Of(first) : string.Join("+", kinds.Select(k => RawEnum.Of(k)));
        return (kindName, new StatementFigure(
            $"{id}-{RawEnum.Of(first)}", composed, "Example 1: " + string.Join(", ", captions),
            string.Join(" ", alts)));
    }

    // MARK: - Kinds

    internal enum Kind { Array, Grid, Tree, Linked, String, Graph, Intervals }

    internal sealed record Drawing(string Body, double Height, bool Arrow = false);

    internal sealed record Part(string? Name, Drawing Drawing)
    {
        public string? Name { get; set; } = Name;
    }

    /// The drawing of the parameter a figure names, or of the first one the signature's types allow.
    private static Drawing? Resolve(Kind kind, string? name, CatalogSignature? signature, CatalogQuestion.Test test,
                                    List<CatalogQuestion.Figure.Mark> marks, bool directed, int limit)
    {
        List<string> candidates;
        if (name is not null) candidates = [name];
        else if (signature is not null) candidates = (signature.Params ?? []).Where(p => kind.Accepts(p.Type)).Select(p => p.Name).ToList();
        else candidates = test.Args.ObjectValue?.Keys.Order(StringComparer.Ordinal).ToList() ?? [];
        foreach (var candidate in candidates)
        {
            if (test.Args[candidate] is not { } value) continue;
            var expected = kind == Kind.Grid && ReturnsGrid(signature) ? test.Expected : null;
            if (Render(kind, value, expected, marks, directed, limit, candidate) is { } drawn) return drawn;
        }
        return null;
    }

    private static bool ReturnsGrid(CatalogSignature? signature)
    {
        if (signature?.Returns is not { } returns) return false;
        return returns.StartsWith("grid<", StringComparison.Ordinal) || returns.StartsWith("list<list<", StringComparison.Ordinal);
    }

    private static Drawing? Render(Kind kind, JSONValue value, JSONValue? answer, List<CatalogQuestion.Figure.Mark> marks, bool directed,
                                   int limit, string? label) => kind switch
    {
        Kind.Tree => Tree(value, marks),
        Kind.Linked => Linked(value, marks),
        Kind.Grid => Grid(value, answer, label, marks, limit),
        Kind.Array => Array(value, marks),
        Kind.String => String(value, marks),
        Kind.Intervals => Intervals(value, marks),
        Kind.Graph => Graph(value, marks, directed),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    // MARK: - Words for the caption and the alt text

    /// How many values a list, or characters a string, holds; 0 for anything else.
    private static int SequenceSize(JSONValue value) => value.ArrayValue?.Count ?? (value.StringValue is { } s ? Characters.Count(s) : 0);

    private static string Caption(string name, JSONValue value, Kind kind)
    {
        var text = CatalogQuestion.Render(value);
        if (Characters.Count(text) <= 90) return $"{name} = {text}";
        switch (kind)
        {
            case Kind.Tree: return $"{name}, {TreeNodes(value)?.Count ?? 0} nodes";
            case Kind.Linked: return $"{name}, {value.ArrayValue?.Count ?? 0} nodes";
            case Kind.Grid: return $"{name}, {value.ArrayValue?.Count ?? 0} rows of {value.ArrayValue?.FirstOrDefault()?.ArrayValue?.Count ?? 0}";
            case Kind.Array: return $"{name}, {value.ArrayValue?.Count ?? 0} values";
            case Kind.String: return $"{name}, {(value.StringValue is { } s ? Characters.Count(s) : 0)} characters";
            default: return name;
        }
    }

    private static string Describe(string name, JSONValue value, Kind kind)
    {
        switch (kind)
        {
            case Kind.Tree:
            {
                if (TreeNodes(value) is not { } nodes) return "";
                var @out = $"Binary nodes joined from the top, {name} being the root, {nodes[0].Label}.";
                foreach (var node in nodes.Where(n => n.Left is not null || n.Right is not null))
                {
                    if (node.Left is { } l && node.Right is { } r) @out += $" {node.Label} has children {l.Label} and {r.Label}.";
                    else if (node.Left is { } l2) @out += $" {node.Label} has the left child {l2.Label}.";
                    else if (node.Right is { } r2) @out += $" {node.Label} has the right child {r2.Label}.";
                }
                return @out + " The other nodes have no children.";
            }
            case Kind.Linked:
            {
                var labels = (value.ArrayValue ?? []).Select(ScalarText).OfType<string>().ToList();
                return $"A chain of {labels.Count} nodes, {name}, holding {string.Join(", ", labels)} from first to last, each pointing to the next and the last to nothing.";
            }
            case Kind.Grid:
            {
                var rows = (value.ArrayValue ?? []).Select(r => (r.ArrayValue ?? []).Select(ScalarText).OfType<string>().ToList()).ToList();
                var firstCount = rows.Count > 0 ? rows[0].Count : (int?)null;
                var @out = $"A grid, {name}, of {rows.Count} {(rows.Count == 1 ? "row" : "rows")} and {firstCount ?? 0} {(firstCount == 1 ? "column" : "columns")}.";
                for (var i = 0; i < rows.Count; i++) @out += $" Row {i + 1}: {string.Join(", ", rows[i])}.";
                return @out;
            }
            case Kind.Array:
            {
                var labels = (value.ArrayValue ?? []).Select(ScalarText).OfType<string>().ToList();
                return $"A row of {labels.Count} values, {name}, numbered from 0 to {labels.Count - 1}: {string.Join(", ", labels)}.";
            }
            case Kind.String:
            {
                var text = value.StringValue ?? "";
                return $"A string, {name}, of {Characters.Count(text)} characters: {CatalogQuestion.Render(value)}.";
            }
            default:
                return $"{name}: {CatalogQuestion.Render(value)}.";
        }
    }

    private static string CallsAlt(CatalogSignature signature, CatalogQuestion.Test test)
    {
        var rows = CallRows(signature, test) ?? [];
        var lines = rows.Select((row, i) =>
            i == 0 ? $"First, {row.Call}." : $"{row.Call}" + (row.Result is { } result ? $" returns {result}." : "."));
        return $"The calls made to {signature.Name}, one after another. " + string.Join(" ", lines);
    }

    // MARK: - Canvas

    internal const double Width = 400.0;

    internal static string F(double v)
    {
        var s = SwiftFormat.Fixed1(v);
        if (s.EndsWith(".0", StringComparison.Ordinal))
        {
            var t = s[..^2];
            return t == "-0" ? "0" : t;
        }
        return s;
    }

    internal static string Escaped(string text) => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    /// Mono text is 0.6 em wide per character, which is how a label's room is worked out.
    internal static double TextWidth(int chars, double size) => chars * 0.6 * size;

    internal static string Compose(List<Part> parts)
    {
        var body = "";
        var y = 0.0;
        foreach (var part in parts)
        {
            if (part.Name is { } name)
            {
                body += $"<text class=\"mono small label3\" x=\"20\" y=\"{F(y + 16)}\">{Escaped(name)}</text>";
                y += 22;
            }
            body += y == 0 ? part.Drawing.Body : $"<g transform=\"translate(0 {F(y)})\">{part.Drawing.Body}</g>";
            y += part.Drawing.Height;
        }
        var defs = parts.Any(p => p.Drawing.Arrow)
            ? "<defs><marker id=\"arrow\" viewBox=\"0 0 10 10\" refX=\"8\" refY=\"5\" markerWidth=\"7\" markerHeight=\"7\" orient=\"auto\"><path class=\"label3\" d=\"M 0 1 L 9 5 L 0 9 z\"/></marker></defs>"
            : "";
        return $"<svg viewBox=\"0 0 {F(Width)} {F(y)}\">{defs}{body}</svg>";
    }

    /// A value as it reads in a cell or a node; null for lists and objects, which aren't drawn there.
    internal static string? ScalarText(JSONValue value) => value switch
    {
        JSONValue.Null => "null",
        JSONValue.Bool b => b.Value ? "true" : "false",
        JSONValue.Int i => i.Value.ToString(CultureInfo.InvariantCulture),
        JSONValue.Double d => Math.Round(d.Value, MidpointRounding.AwayFromZero) == d.Value && Math.Abs(d.Value) < 1e15
            ? ((long)d.Value).ToString(CultureInfo.InvariantCulture)
            : SwiftDouble.Description(d.Value),
        JSONValue.String s => s.Value.Length == 0 ? "\"\"" : (s.Value == " " ? "␣" : s.Value),
        _ => null,
    };

    /// The largest text size, of 14, 13 and 12, at which the longest label fits in `room`.
    internal static double? FontSize(int chars, double room)
    {
        foreach (var size in new[] { 14.0, 13.0, 12.0 })
            if (TextWidth(chars, size) <= room) return size;
        return null;
    }

    private static string FontAttr(double size) => size == 14 ? "" : $" font-size=\"{F(size)}\"";

    // MARK: - Tree

    internal sealed class TreeNodeBox(string label, int source)
    {
        public string Label { get; } = label;
        public int Source { get; } = source;
        public TreeNodeBox? Left { get; set; }
        public TreeNodeBox? Right { get; set; }
        public double Offset { get; set; } = 0.0;
        public double X { get; set; } = 0.0;
        public int Depth { get; set; } = 0;
    }

    /// The nodes of a level-order list (`[3, 9, 20, null, null, 15, 7]`), root first, in the order
    /// they appear; null when the list is empty, starts with null or holds something that isn't a value.
    internal static List<TreeNodeBox>? TreeNodes(JSONValue value)
    {
        if (value.ArrayValue is not { Count: > 0 } items) return null;
        var failed = false;
        TreeNodeBox? Make(int i)
        {
            if (i >= items.Count || items[i] is JSONValue.Null) return null;
            if (ScalarText(items[i]) is not { } label) { failed = true; return null; }
            return new TreeNodeBox(label, i);
        }
        if (Make(0) is not { } root) return null;
        var all = new List<TreeNodeBox> { root };
        var queue = new List<TreeNodeBox> { root };
        var head = 0;
        var index = 1;
        while (head < queue.Count && index < items.Count)
        {
            var parent = queue[head];
            head++;
            if (Make(index) is { } l) { parent.Left = l; queue.Add(l); all.Add(l); }
            index++;
            if (Make(index) is { } r) { parent.Right = r; queue.Add(r); all.Add(r); }
            index++;
        }
        return failed ? null : all;
    }

    private readonly record struct Extent(double Lo, double Hi);

    /// Lays `node`'s subtree out with its root at 0 and returns how far it reaches to each side at
    /// every level below. Siblings are one unit apart at the least; a parent sits halfway between
    /// its children, and a lone child hangs half a unit to its side.
    private static List<Extent> Place(TreeNodeBox node)
    {
        if (node.Left is null && node.Right is null) return [new Extent(0, 0)];
        if (node.Left is { } onlyLeft && node.Right is null)
        {
            onlyLeft.Offset = -0.5;
            return [new Extent(0, 0), .. Place(onlyLeft).Select(e => new Extent(e.Lo - 0.5, e.Hi - 0.5))];
        }
        if (node.Left is null && node.Right is { } onlyRight)
        {
            onlyRight.Offset = 0.5;
            return [new Extent(0, 0), .. Place(onlyRight).Select(e => new Extent(e.Lo + 0.5, e.Hi + 0.5))];
        }
        var (l, r) = (node.Left!, node.Right!);
        List<Extent> lc = Place(l), rc = Place(r);
        var gap = 1.0;
        for (var k = 0; k < Math.Min(lc.Count, rc.Count); k++) gap = Math.Max(gap, lc[k].Hi - rc[k].Lo + 1);
        l.Offset = -gap / 2;
        r.Offset = gap / 2;
        var result = new List<Extent> { new(0, 0) };
        for (var k = 0; k < Math.Max(lc.Count, rc.Count); k++)
        {
            double lo = double.PositiveInfinity, hi = double.NegativeInfinity;
            if (k < lc.Count) { lo = Math.Min(lo, lc[k].Lo - gap / 2); hi = Math.Max(hi, lc[k].Hi - gap / 2); }
            if (k < rc.Count) { lo = Math.Min(lo, rc[k].Lo + gap / 2); hi = Math.Max(hi, rc[k].Hi + gap / 2); }
            result.Add(new Extent(lo, hi));
        }
        return result;
    }

    internal const int MaxTreeNodes = 31;
    internal const int MaxTreeLevels = 7;

    internal static Drawing? Tree(JSONValue value, List<CatalogQuestion.Figure.Mark> marks)
    {
        if (TreeNodes(value) is not { } nodes || nodes.Count > MaxTreeNodes) return null;
        var reach = Place(nodes[0]);
        if (reach.Count > MaxTreeLevels) return null;
        var stack = new List<TreeNodeBox> { nodes[0] };
        while (stack.Count > 0)
        {
            var node = stack[^1];
            stack.RemoveAt(stack.Count - 1);
            foreach (var child in new[] { node.Left, node.Right }.OfType<TreeNodeBox>())
            {
                child.X = node.X + child.Offset;
                child.Depth = node.Depth + 1;
                stack.Add(child);
            }
        }
        double minX = nodes.Min(n => n.X), maxX = nodes.Max(n => n.X);
        var units = maxX - minX;
        var chars = nodes.Max(n => Characters.Count(n.Label));
        // The biggest text at which the nodes, at least a node and a hair apart, still fit across the
        // canvas: `rMax` is the widest a node can be when the widest level has them side by side.
        var rMax = Math.Min(17, (Width - 8 - 3 * units) / (2 * (units + 1)));
        double? found = null;
        foreach (var candidate in new[] { 14.0, 13.0, 12.0 })
        {
            if (TextWidth(chars, candidate) / 2 + 3.5 <= rMax && 10.5 <= rMax) { found = candidate; break; }
        }
        if (found is not { } size) return null;
        var r = Math.Max(10.5, Math.Min(rMax, 17));
        var pad = r + 4;
        var unit = units == 0 ? 0 : Math.Min(52, (Width - 2 * pad) / units);
        var rowGap = 2 * r + 16;
        double Px(TreeNodeBox node) => Width / 2 + (node.X - (minX + maxX) / 2) * unit;
        double Py(TreeNodeBox node) => 10 + r + node.Depth * rowGap;

        var markedNodes = marks.Where(m => m.Type == "node" || m.Type == "cell").SelectMany(m => m.At ?? []).ToHashSet();
        var pathEdges = new HashSet<(int, int)>();
        foreach (var mark in marks.Where(m => m.Type == "path"))
        {
            var at = mark.At ?? [];
            for (var i = 0; i + 1 < at.Count; i++) pathEdges.Add((at[i], at[i + 1]));
        }
        foreach (var mark in marks.Where(m => m.Type == "edge"))
        {
            if (mark.From is { } a && mark.To is { } b) pathEdges.Add((a, b));
        }
        var pathNodes = marks.Where(m => m.Type == "path").SelectMany(m => m.At ?? []).ToHashSet();

        string plain = "", picked = "", discs = "", lit = "", texts = "";
        foreach (var node in nodes)
        {
            foreach (var child in new[] { node.Left, node.Right }.OfType<TreeNodeBox>())
            {
                double dx = Px(child) - Px(node), dy = Py(child) - Py(node);
                var length = Math.Sqrt(dx * dx + dy * dy);
                double ux = dx / length, uy = dy / length;
                var line = $"<line x1=\"{F(Px(node) + ux * r)}\" y1=\"{F(Py(node) + uy * r)}\" x2=\"{F(Px(child) - ux * r)}\" y2=\"{F(Py(child) - uy * r)}\"/>";
                if (pathEdges.Contains((node.Source, child.Source)) || pathEdges.Contains((child.Source, node.Source))) picked += line; else plain += line;
            }
            var disc = $"<circle cx=\"{F(Px(node))}\" cy=\"{F(Py(node))}\" r=\"{F(r)}\"/>";
            if (markedNodes.Contains(node.Source) || pathNodes.Contains(node.Source)) lit += disc; else discs += disc;
            texts += $"<text class=\"label\" x=\"{F(Px(node))}\" y=\"{F(Py(node) + size * 0.35)}\">{Escaped(node.Label)}</text>";
        }
        double rows = reach.Count;
        var body = $"<g class=\"axis\">{plain}</g><g class=\"line\">{picked}</g><g class=\"token\">{discs}</g><g class=\"target\">{lit}</g>"
            + $"<g class=\"mono\" text-anchor=\"middle\"{FontAttr(size)}>{texts}</g>";
        return new Drawing(body, 20 + 2 * r + (rows - 1) * rowGap);
    }

    // MARK: - Linked list

    internal static Drawing? Linked(JSONValue value, List<CatalogQuestion.Figure.Mark> marks)
    {
        if (value.ArrayValue is not { Count: > 0 and <= 18 } items) return null;
        var labels = items.Select(ScalarText).OfType<string>().ToList();
        if (labels.Count != items.Count) return null;
        var perRow = (int)Math.Ceiling(labels.Count / (double)((labels.Count + 5) / 6));
        var rows = (labels.Count + perRow - 1) / perRow;
        var chars = labels.Max(Characters.Count);
        if (FontSize(chars, 40) is not { } size) return null;
        double boxW = Math.Max(32, TextWidth(chars, size) + 14), boxH = 30.0, gap = 20.0, margin = 28.0;
        var longest = perRow * boxW + (perRow - 1) * gap + gap + 26;
        if (!(longest <= Width - 2 * margin + 16)) return null;
        var rowGap = 54.0;
        var lit = marks.Where(m => m.Type == "node" || m.Type == "cell" || m.Type == "path").SelectMany(m => m.At ?? [])
            .Concat(marks.Where(m => m.Type == "range").SelectMany(RangeIndices)).ToHashSet();
        string cells = "", picked = "", arrows = "", texts = "";
        for (var i = 0; i < labels.Count; i++)
        {
            var label = labels[i];
            int row = i / perRow, col = i % perRow;
            double x = margin + col * (boxW + gap), y = 10 + row * rowGap;
            var rect = $"<rect x=\"{F(x)}\" y=\"{F(y)}\" width=\"{F(boxW)}\" height=\"{F(boxH)}\" rx=\"7\"/>";
            if (lit.Contains(i)) picked += rect; else cells += rect;
            texts += $"<text class=\"label\" x=\"{F(x + boxW / 2)}\" y=\"{F(y + boxH / 2 + size * 0.35)}\">{Escaped(label)}</text>";
            var cy = y + boxH / 2;
            var last = i == labels.Count - 1;
            if (col < perRow - 1 && !last)
            {
                arrows += $"<line x1=\"{F(x + boxW + 2)}\" y1=\"{F(cy)}\" x2=\"{F(x + boxW + gap - 1)}\" y2=\"{F(cy)}\" marker-end=\"url(#arrow)\"/>";
            }
            else if (last)
            {
                arrows += $"<line x1=\"{F(x + boxW + 2)}\" y1=\"{F(cy)}\" x2=\"{F(x + boxW + gap - 1)}\" y2=\"{F(cy)}\" marker-end=\"url(#arrow)\"/>";
                texts += $"<text class=\"small label3\" x=\"{F(x + boxW + gap + 4)}\" y=\"{F(cy + 4.5)}\" text-anchor=\"start\">null</text>";
            }
            else
            {
                // The row is full: go round the end of it and down to the start of the next.
                double right = x + boxW, left = margin;
                var mid = y + boxH + (rowGap - boxH) / 2;
                arrows += $"<path d=\"M {F(right + 2)} {F(cy)} L {F(right + 12)} {F(cy)} L {F(right + 12)} {F(mid)} L {F(left - 14)} {F(mid)} L {F(left - 14)} {F(cy + rowGap)} L {F(left - 2)} {F(cy + rowGap)}\" marker-end=\"url(#arrow)\"/>";
            }
        }
        var body = $"<g class=\"surface\">{cells}</g><g class=\"target\">{picked}</g><g class=\"axis\">{arrows}</g>"
            + $"<g class=\"mono\" text-anchor=\"middle\"{FontAttr(size)}>{texts}</g>";
        return new Drawing(body, 20 + (rows - 1) * rowGap + boxH, Arrow: true);
    }

    /// The positions a range mark covers: none when it is backwards or longer than 64.
    private static IEnumerable<int> RangeIndices(CatalogQuestion.Figure.Mark m)
    {
        if (m.From is not { } a || m.To is not { } b || a > b || b - a >= 64) return [];
        return Enumerable.Range(a, b - a + 1);
    }

    // MARK: - Array and string

    internal static Drawing? Array(JSONValue value, List<CatalogQuestion.Figure.Mark> marks)
    {
        if (value.ArrayValue is not { Count: > 0 and <= 36 } items) return null;
        var labels = items.Select(ScalarText).OfType<string>().ToList();
        if (labels.Count != items.Count) return null;
        // Wide labels (words) get wider cells and fewer to a row.
        var longest = labels.Max(Characters.Count);
        var need = TextWidth(longest, 12) + (longest > 3 ? 14 : 6);
        var perRow = Math.Min(12, labels.Count);
        while (perRow > 1 && (Width - 24) / perRow < need) perRow--;
        return Cells(labels, perRow, Math.Max(44, Math.Min(96, need)), marks);
    }

    internal static Drawing? String(JSONValue value, List<CatalogQuestion.Figure.Mark> marks)
    {
        if (value.StringValue is not { Length: > 0 } text || Characters.Count(text) > 36) return null;
        return Cells(Characters.Of(text).Select(c => ScalarText(new JSONValue.String(c)) ?? "?").ToList(), 18, 32, marks);
    }

    /// A row of cells (wrapped when long), each with its position under it.
    private static Drawing? Cells(List<string> labels, int wanted, double widest, List<CatalogQuestion.Figure.Mark> marks)
    {
        var perRow = Math.Min(wanted, labels.Count);
        var rows = (labels.Count + perRow - 1) / perRow;
        if (rows > 4) return null;
        var w = Math.Min(widest, (Width - 24) / perRow);
        var chars = labels.Max(Characters.Count);
        if (FontSize(chars, w - 6) is not { } size) return null;
        double h = 32.0, rowGap = 64.0;
        var named = marks.Any(m => m.Label is not null && m.Type == "range");
        var top = named ? 28.0 : 10.0;
        var left = (Width - w * perRow) / 2;
        var lit = marks.Where(m => m.Type == "cell" || m.Type == "node").SelectMany(m => m.At ?? [])
            .Concat(marks.Where(m => m.Type == "range" || m.Type == "span").SelectMany(RangeIndices)).ToHashSet();
        string plain = "", picked = "", texts = "", indices = "", notes = "";
        for (var i = 0; i < labels.Count; i++)
        {
            var label = labels[i];
            double x = left + (i % perRow) * w, y = top + (i / perRow) * rowGap;
            var rect = $"<rect x=\"{F(x + 1)}\" y=\"{F(y)}\" width=\"{F(w - 2)}\" height=\"{F(h)}\" rx=\"5\"/>";
            if (lit.Contains(i)) picked += rect; else plain += rect;
            texts += $"<text class=\"label\" x=\"{F(x + w / 2)}\" y=\"{F(y + h / 2 + size * 0.35)}\">{Escaped(label)}</text>";
            indices += $"<text class=\"label3\" x=\"{F(x + w / 2)}\" y=\"{F(y + h + 15)}\">{i}</text>";
        }
        foreach (var mark in marks.Where(m => m.Type == "range"))
        {
            if (mark.Label is not { } text || mark.From is not { } a || mark.To is not { } b || a > b || b >= labels.Count) continue;
            var first = a / perRow;
            var x0 = left + (a % perRow) * w;
            var x1 = b / perRow == first ? left + (b % perRow + 1) * w : left + perRow * w;
            notes += $"<text class=\"small strong label\" x=\"{F((x0 + x1) / 2)}\" y=\"{F(top + first * rowGap - 8)}\">{Escaped(text)}</text>";
        }
        var body = $"<g class=\"surface\">{plain}</g><g class=\"target\">{picked}</g>"
            + $"<g class=\"mono\" text-anchor=\"middle\"{FontAttr(size)}>{texts}</g>"
            + $"<g class=\"mono small\" text-anchor=\"middle\">{indices}</g>{notes}";
        return new Drawing(body, top + (rows - 1) * rowGap + h + 24);
    }

    // MARK: - Grid

    internal static Drawing? Grid(JSONValue value, JSONValue? answer, string? label, List<CatalogQuestion.Figure.Mark> marks, int limit)
    {
        if (LabelRows(value, limit) is not { } rows) return null;
        var @out = answer is null ? null : LabelRows(answer, limit);
        var columns = rows.Max(r => r.Count);
        var outColumns = @out?.Max(r => r.Count) ?? 0;
        var chars = rows.Concat(@out ?? []).SelectMany(r => r).Max(Characters.Count);
        // The answer sits beside the input when both fit at a size the numbers can be read in.
        var both = @out is not null && (columns + outColumns) * 24 + 56 <= Width - 24;
        var cell = Math.Floor(Math.Min(40, both ? (Width - 24 - 56) / (columns + outColumns) : (Width - 24) / columns));
        if (FontSize(chars, cell - 6) is not { } size || !(cell >= 22)) return null;
        var inner = both ? 56.0 : 0.0;
        var total = columns * cell + (both ? inner + outColumns * cell : 0);
        var left = Math.Floor((Width - total) / 2);
        var titled = both;
        var top = titled ? 26.0 : 10.0;

        // A path is the cells it passes through, written as row, column pairs.
        var litCells = new HashSet<(int, int)>();
        foreach (var m in marks.Where(m => m.Type == "cell"))
            if (m.At is { Count: 2 } pair) litCells.Add((pair[0], pair[1]));
        foreach (var m in marks.Where(m => m.Type == "path"))
        {
            var at = m.At ?? [];
            for (var i = 0; i < at.Count - 1; i += 2) litCells.Add((at[i], at[i + 1]));
        }
        var litRows = marks.Where(m => m.Type == "range").SelectMany(m =>
            m.From is { } a && m.To is { } b && a <= b && b < 1_000 ? Enumerable.Range(a, b - a + 1) : []).ToHashSet();
        (string Plain, string Lit, string Text) Drawn(List<List<string>> grid, double x0, bool marked)
        {
            string plain = "", lit = "", text = "";
            for (var r = 0; r < grid.Count; r++)
            {
                for (var c = 0; c < grid[r].Count; c++)
                {
                    double x = x0 + c * cell, y = top + r * cell;
                    var rect = $"<rect x=\"{F(x + 1)}\" y=\"{F(y + 1)}\" width=\"{F(cell - 2)}\" height=\"{F(cell - 2)}\" rx=\"4\"/>";
                    if (marked && (litCells.Contains((r, c)) || litRows.Contains(r))) lit += rect; else plain += rect;
                    text += $"<text class=\"label\" x=\"{F(x + cell / 2)}\" y=\"{F(y + cell / 2 + size * 0.35)}\">{Escaped(grid[r][c])}</text>";
                }
            }
            return (plain, lit, text);
        }
        var a = Drawn(rows, left, marked: true);
        string plainAll = a.Plain, litAll = a.Lit, texts = a.Text;
        var extras = "";
        if (both && @out is not null)
        {
            var outLeft = left + columns * cell + inner;
            var b = Drawn(@out, outLeft, marked: false);
            plainAll += b.Plain;
            texts += b.Text;
            var midY = top + Math.Max(rows.Count, @out.Count) * cell / 2;
            extras += $"<line class=\"axis\" x1=\"{F(left + columns * cell + 12)}\" y1=\"{F(midY)}\" x2=\"{F(outLeft - 10)}\" y2=\"{F(midY)}\" marker-end=\"url(#arrow)\"/>";
            extras += $"<text class=\"mono small label3\" x=\"{F(left)}\" y=\"16\">{Escaped(label ?? "input")}</text>";
            extras += $"<text class=\"mono small label3\" x=\"{F(outLeft)}\" y=\"16\">answer</text>";
        }
        var body = $"<g class=\"surface\">{plainAll}</g><g class=\"target\">{litAll}</g>{extras}"
            + $"<g class=\"mono\" text-anchor=\"middle\"{FontAttr(size)}>{texts}</g>";
        var height = top + Math.Max(rows.Count, @out?.Count ?? 0) * cell + 12;
        return new Drawing(body, height, Arrow: both);
    }

    /// A grid's cells as text; null when it is empty, too big (`limit` a side) or has something that isn't a value.
    private static List<List<string>>? LabelRows(JSONValue value, int limit)
    {
        if (value.ArrayValue is not { Count: > 0 } rows || rows.Count > limit) return null;
        var @out = new List<List<string>>();
        foreach (var row in rows)
        {
            if (row.ArrayValue is not { Count: > 0 } cells || cells.Count > limit) return null;
            var labels = cells.Select(ScalarText).OfType<string>().ToList();
            if (labels.Count != cells.Count) return null;
            @out.Add(labels);
        }
        return @out;
    }

    // MARK: - Intervals

    internal static Drawing? Intervals(JSONValue value, List<CatalogQuestion.Figure.Mark> marks)
    {
        if (value.ArrayValue is not { Count: > 0 and <= 12 } items) return null;
        var spans = new List<(double Low, double High, string Label)>();
        foreach (var item in items)
        {
            if (item.ArrayValue is not { Count: 2 } pair || pair[0].DoubleValue is not { } a || pair[1].DoubleValue is not { } b || !(a <= b)) return null;
            spans.Add((a, b, $"[{ScalarText(pair[0]) ?? ""}, {ScalarText(pair[1]) ?? ""}]"));
        }
        double low = spans.Min(s => s.Low), high = spans.Max(s => s.High);
        var span = Math.Max(high - low, 1);
        var chars = spans.Max(s => Characters.Count(s.Label));
        var size = 13.0;
        var labelWidth = TextWidth(chars, size) + 8;
        double x0 = 20 + labelWidth, x1 = Width - 24;
        if (!(x1 - x0 >= 140)) return null;
        double X(double v) => x0 + (v - low) / span * (x1 - x0);
        var lit = marks.Where(m => m.Type == "cell" || m.Type == "node").SelectMany(m => m.At ?? [])
            .Concat(marks.Where(m => m.Type == "range").SelectMany(RangeIndices)).ToHashSet();
        double rowH = 26.0, top = 10.0;
        string plain = "", picked = "", points = "", texts = "";
        for (var i = 0; i < spans.Count; i++)
        {
            var s = spans[i];
            var y = top + i * rowH;
            if (s.Low == s.High)
            {
                points += $"<circle cx=\"{F(X(s.Low))}\" cy=\"{F(y + 9)}\" r=\"4.5\"/>";
            }
            else
            {
                var bar = $"<rect x=\"{F(X(s.Low))}\" y=\"{F(y + 3)}\" width=\"{F(Math.Max(X(s.High) - X(s.Low), 3))}\" height=\"12\" rx=\"4\"/>";
                if (lit.Contains(i)) picked += bar; else plain += bar;
            }
            texts += $"<text class=\"label2\" x=\"20\" y=\"{F(y + 14)}\" text-anchor=\"start\">{Escaped(s.Label)}</text>";
        }
        var axisY = top + spans.Count * rowH + 4;
        var ends = $"<text class=\"label3\" x=\"{F(x0)}\" y=\"{F(axisY + 18)}\">{Escaped(ScalarText(new JSONValue.Double(low)) ?? "")}</text>"
            + $"<text class=\"label3\" x=\"{F(x1)}\" y=\"{F(axisY + 18)}\" text-anchor=\"end\">{Escaped(ScalarText(new JSONValue.Double(high)) ?? "")}</text>";
        var body = $"<g class=\"bar\">{plain}</g><g class=\"target\">{picked}</g><g class=\"dot\">{points}</g>"
            + $"<line class=\"ground\" x1=\"{F(x0 - 6)}\" y1=\"{F(axisY)}\" x2=\"{F(x1 + 6)}\" y2=\"{F(axisY)}\"/>"
            + $"<g class=\"mono\" font-size=\"13\">{texts}<g class=\"small\" font-size=\"11.5\">{ends}</g></g>";
        return new Drawing(body, axisY + 26);
    }

    // MARK: - Graph

    internal static Drawing? Graph(JSONValue value, List<CatalogQuestion.Figure.Mark> marks, bool directed)
    {
        if (value.ArrayValue is not { Count: > 0 and <= 40 } items) return null;
        var ids = new List<long>();            // the labels, in the order they are placed
        var edges = new List<(int, int)>();    // positions in `ids`
        int Position(long id)
        {
            var i = ids.IndexOf(id);
            if (i >= 0) return i;
            ids.Add(id);
            return ids.Count - 1;
        }
        var isDirected = directed;
        if (items.All(i => i.ArrayValue is { Count: 2 } p && p.All(v => v.IntValue is not null)))
        {
            // Pairs [u, v].
            var pairs = items.Select(item => (A: item.ArrayValue![0].IntValue!.Value, B: item.ArrayValue![1].IntValue!.Value)).ToList();
            foreach (var id in pairs.SelectMany(p => new[] { p.A, p.B }).ToHashSet().Order()) Position(id);
            edges = pairs.Where(p => p.A != p.B).Select(p => (Position(p.A), Position(p.B))).ToList();
        }
        else if (items.All(item =>
        {
            if (item.ArrayValue is not { Count: 2 } p || p[0].IntValue is null || p[1].ArrayValue is not { } n) return false;
            return n.All(v => v.IntValue is not null);
        }))
        {
            // The provided graph: [value, [positions of the neighbours]].
            foreach (var item in items) Position(item.ArrayValue![0].IntValue ?? 0);
            for (var i = 0; i < items.Count; i++)
            {
                foreach (var n in items[i].ArrayValue![1].ArrayValue ?? [])
                {
                    if (n.IntValue is not { } big) return null;
                    var j = (int)big;
                    if (!(j >= 0 && j < items.Count && j != i)) return null;
                    edges.Add((i, j));
                }
            }
            var set = edges.ToHashSet();
            isDirected = !edges.All(e => set.Contains((e.Item2, e.Item1)));
            if (!isDirected) edges = edges.Where(e => e.Item1 < e.Item2).ToList();
        }
        else
        {
            return null;
        }
        var count = ids.Count;
        if (!(count >= 1 && count <= 12)) return null;
        var labels = ids.Select(i => i.ToString(CultureInfo.InvariantCulture)).ToList();
        var chars = labels.Max(Characters.Count);
        if (FontSize(chars, 26) is not { } size) return null;
        var r = Math.Max(15, TextWidth(chars, size) / 2 + 6);

        var rx = count == 1 ? 0.0 : (count == 2 ? 80.0 : Math.Min(150, 60 + 12 * (double)count));
        var ry = count <= 2 ? 0.0 : (count <= 4 ? 52.0 : Math.Min(100, 36 + 9 * (double)count));
        double cx = Width / 2, cy = 12 + ry + r;
        (double, double) Point(int i)
        {
            if (count == 1) return (cx, cy);
            if (count == 2) return (cx + (i == 0 ? -rx : rx), cy);
            var angle = -Math.PI / 2 + 2 * Math.PI * i / count;
            return (cx + rx * Math.Cos(angle), cy + ry * Math.Sin(angle));
        }
        var pathPairs = new HashSet<(long, long)>();
        foreach (var m in marks.Where(m => m.Type == "path"))
        {
            var at = (m.At ?? []).Select(v => (long)v).ToList();
            for (var i = 0; i + 1 < at.Count; i++) pathPairs.Add((at[i], at[i + 1]));
        }
        foreach (var m in marks.Where(m => m.Type == "edge"))
            if (m.From is { } a && m.To is { } b) pathPairs.Add((a, b));
        var litNodes = marks.Where(m => m.Type == "node" || m.Type == "cell" || m.Type == "path").SelectMany(m => m.At ?? []).Select(v => (long)v).ToHashSet();
        bool Lit(int a, int b) => pathPairs.Contains((ids[a], ids[b])) || (!isDirected && pathPairs.Contains((ids[b], ids[a])));
        string plain = "", picked = "", discs = "", on = "", texts = "";
        foreach (var (a, b) in edges)
        {
            var ((x1, y1), (x2, y2)) = (Point(a), Point(b));
            double dx = x2 - x1, dy = y2 - y1;
            var length = Math.Max(Math.Sqrt(dx * dx + dy * dy), 1);
            double ux = dx / length, uy = dy / length;
            var end = isDirected ? r + 3 : r;
            var line = $"<line x1=\"{F(x1 + ux * r)}\" y1=\"{F(y1 + uy * r)}\" x2=\"{F(x2 - ux * end)}\" y2=\"{F(y2 - uy * end)}\""
                + (isDirected ? " marker-end=\"url(#arrow)\"" : "") + "/>";
            if (Lit(a, b)) picked += line; else plain += line;
        }
        for (var i = 0; i < labels.Count; i++)
        {
            var (x, y) = Point(i);
            var disc = $"<circle cx=\"{F(x)}\" cy=\"{F(y)}\" r=\"{F(r)}\"/>";
            if (litNodes.Contains(ids[i])) on += disc; else discs += disc;
            texts += $"<text class=\"label\" x=\"{F(x)}\" y=\"{F(y + size * 0.35)}\">{Escaped(labels[i])}</text>";
        }
        var body = $"<g class=\"axis\">{plain}</g><g class=\"line\">{picked}</g><g class=\"token\">{discs}</g><g class=\"target\">{on}</g>"
            + $"<g class=\"mono\" text-anchor=\"middle\"{FontAttr(size)}>{texts}</g>";
        return new Drawing(body, cy + ry + r + 14, Arrow: isDirected);
    }

    // MARK: - Calls

    internal sealed record CallRow(string Call, string? Result);

    /// The first row builds the object; each next one is a call and what it returned (nothing for null).
    internal static List<CallRow>? CallRows(CatalogSignature? signature, CatalogQuestion.Test test)
    {
        if (test.Args["calls"]?.ArrayValue is not { } names || test.Args["inputs"]?.ArrayValue is not { } inputs || names.Count != inputs.Count || names.Count == 0)
            return null;
        var results = test.Expected.ArrayValue ?? [];
        var rows = new List<CallRow>();
        for (var i = 0; i < names.Count; i++)
        {
            if (names[i].StringValue is not { } method) return null;
            var arguments = string.Join(", ", (inputs[i].ArrayValue ?? []).Select(CatalogQuestion.Render));
            var result = i < results.Count && results[i] is not JSONValue.Null ? CatalogQuestion.Render(results[i]) : null;
            rows.Add(new CallRow($"{method}({arguments})", i == 0 ? null : result));
        }
        return rows;
    }

    internal static Drawing? Calls(CatalogSignature? signature, CatalogQuestion.Test test, int limit)
    {
        if (CallRows(signature, test) is not { } rows || rows.Count > limit) return null;
        var size = 13.0;
        double rowH = 28.0, rowGap = 5.0, x0 = 16.0, x1 = Width - 16;
        // A call and its result must share a row without touching.
        foreach (var row in rows)
        {
            var used = TextWidth(Characters.Count(row.Call), size) + (row.Result is { } r ? TextWidth(Characters.Count(r) + 2, size) + 30 : 0);
            if (!(used <= x1 - x0 - 24)) return null;
        }
        string plates = "", texts = "", arrows = "";
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var y = 10 + i * (rowH + rowGap);
            plates += $"<rect x=\"{F(x0)}\" y=\"{F(y)}\" width=\"{F(x1 - x0)}\" height=\"{F(rowH)}\" rx=\"7\"/>";
            texts += $"<text class=\"label\" x=\"{F(x0 + 12)}\" y=\"{F(y + rowH / 2 + size * 0.35)}\" text-anchor=\"start\">{Escaped(row.Call)}</text>";
            if (row.Result is { } result)
            {
                var end = x1 - 12;
                texts += $"<text class=\"strong accent\" x=\"{F(end)}\" y=\"{F(y + rowH / 2 + size * 0.35)}\" text-anchor=\"end\">{Escaped(result)}</text>";
                arrows += $"<text class=\"label3\" x=\"{F(end - TextWidth(Characters.Count(result), size) - 8)}\" y=\"{F(y + rowH / 2 + size * 0.35)}\" text-anchor=\"end\">→</text>";
            }
        }
        var body = $"<g class=\"surface\">{plates}</g><g class=\"mono\" font-size=\"13\">{texts}{arrows}</g>";
        return new Drawing(body, 20 + rows.Count * (rowH + rowGap) - rowGap);
    }
}

internal static class FigureDrawingExtensions
{
    extension(FigureDrawing.Kind)
    {
        /// The kind a signature type states outright, or null when it doesn't say.
        public static FigureDrawing.Kind? Stated(string type)
        {
            var t = CatalogQuestion.TrimSpaces(type);
            if (t.StartsWith("tree<", StringComparison.Ordinal)) return FigureDrawing.Kind.Tree;
            if (t.StartsWith("linked<", StringComparison.Ordinal)) return FigureDrawing.Kind.Linked;
            if (t == "grid<int>" || t == "grid<char>" || t == "grid<long>") return FigureDrawing.Kind.Grid;
            if (t == "graph") return FigureDrawing.Kind.Graph;
            if (t == "string") return FigureDrawing.Kind.String;
            if (t is "list<int>" or "list<long>" or "list<double>" or "list<string>" or "list<char>" or "list<bool>") return FigureDrawing.Kind.Array;
            return null;
        }
    }

    extension(FigureDrawing.Kind kind)
    {
        /// Whether a parameter of this signature type could be what an author of this kind means
        /// when the figure doesn't name one.
        public bool Accepts(string type)
        {
            var t = CatalogQuestion.TrimSpaces(type);
            return kind switch
            {
                FigureDrawing.Kind.Tree => t.StartsWith("tree<", StringComparison.Ordinal),
                FigureDrawing.Kind.Linked => t.StartsWith("linked<", StringComparison.Ordinal),
                FigureDrawing.Kind.Grid => t.StartsWith("grid<", StringComparison.Ordinal) || t.StartsWith("list<list<", StringComparison.Ordinal),
                FigureDrawing.Kind.Graph => t == "graph" || t.StartsWith("list<list<", StringComparison.Ordinal),
                FigureDrawing.Kind.Intervals => t.StartsWith("list<list<", StringComparison.Ordinal),
                FigureDrawing.Kind.String => t == "string",
                FigureDrawing.Kind.Array => t.StartsWith("list<", StringComparison.Ordinal) && !t.StartsWith("list<list<", StringComparison.Ordinal),
                _ => false,
            };
        }
    }
}
