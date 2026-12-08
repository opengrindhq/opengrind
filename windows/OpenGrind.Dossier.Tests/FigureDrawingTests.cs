using System.Globalization;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// The data kinds drawn from an example, and the figure a question gets when it has none. Every drawing must pass the sanitiser untouched and use only themed classes.
public class FigureDrawingTests
{
    // MARK: - Helpers

    internal static CatalogQuestion.Test Test(string args, string expected = "null", string id = "example-1") =>
        new() { Id = id, Args = JSONValue.Parse(args), Expected = JSONValue.Parse(expected) };

    internal static CatalogSignature Function(List<(string, string)> @params, string returns = "int") =>
        new() { Kind = "function", Name = "solve", Params = @params.Select(p => new CatalogParam { Name = p.Item1, Type = p.Item2 }).ToList(), Returns = returns };

    internal static CatalogQuestion.Figure Figure(string kind, string? value = null, bool? directed = null, List<CatalogQuestion.Figure.Mark>? marks = null) =>
        new()
        {
            Id = $"example-1-{kind}", Kind = kind, Caption = "Example 1.", Alt = "An example drawn from its data.",
            Svg = null, Test = "example-1", Height = null, Value = value, Directed = directed, Marks = marks ?? [],
        };

    /// The figure passes the allowlist as written and every class is one the statement themes.
    internal static string Clean(string? svg)
    {
        Assert.NotNull(svg);
        var result = FigureSanitizer.Sanitize(svg);
        Assert.True(result.Problems.Count == 0, string.Join("\n", result.Problems));
        Assert.True(result.StyleProblems.Count == 0, string.Join("\n", result.StyleProblems));
        Assert.NotNull(result.Clean);
        return svg;
    }

    internal static int Count(string needle, string text) => text.Split(needle).Length - 1;

    internal static string List(IEnumerable<int> values) => "[" + string.Join(", ", values) + "]";

    /// A level-order list of a full tree of `count` nodes.
    internal static string FullTree(int count) => List(Enumerable.Range(1, count));

    internal static List<double> Numbers(string svg, string attribute, string element) =>
        svg.Split($"<{element} ").Skip(1).Select(piece =>
        {
            var at = piece.IndexOf($"{attribute}=\"", StringComparison.Ordinal);
            if (at < 0) return (double?)null;
            var rest = piece[(at + attribute.Length + 2)..];
            var text = new string(rest.TakeWhile(c => c != '"').ToArray());
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : (double?)null;
        }).OfType<double>().ToList();

    internal static readonly CatalogSignature TreeSignature = Function([("root", "tree<int>")]);

    private static string Compose(FigureDrawing.Drawing? drawing) =>
        drawing is null ? null! : FigureDrawing.Compose([new FigureDrawing.Part(null, drawing)]);

    private static string Between(string text, string open) =>
        text.Split(open).Skip(1).First().Split("</g>").First();

    // MARK: - Default figure: trees

    /// a tree parameter gets a tree, captioned and described from Example 1
    [Fact]
    public void DefaultTree()
    {
        var example = Test("""{"root": [3, 9, 20, null, null, 15, 7]}""");
        var made = FigureDrawing.DefaultFigure(TreeSignature, [example]);
        Assert.NotNull(made);
        Assert.Equal("tree", made.Value.Kind);
        Assert.Equal("example-1-tree", made.Value.Figure.Id);
        Assert.Equal("Example 1: root = [3, 9, 20, null, null, 15, 7]", made.Value.Figure.Caption);
        Assert.StartsWith("Binary nodes joined from the top, root being the root, 3.", made.Value.Figure.Alt);
        Assert.Contains("3 has children 9 and 20.", made.Value.Figure.Alt);
        Assert.Contains("20 has children 15 and 7.", made.Value.Figure.Alt);
        Assert.True(made.Value.Figure.Alt.Length >= 20);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.Equal(5, Count("<circle", svg));
        Assert.Equal(4, Count("<line", svg));
        Assert.Contains(">15</text>", svg);
    }

    /// a tree is laid out with its nodes apart and children below their parent
    [Fact]
    public void TreeLayout()
    {
        var svg = Clean(Compose(FigureDrawing.Tree(JSONValue.Parse(FullTree(31)), [])));
        List<double> xs = Numbers(svg, "cx", "circle"), ys = Numbers(svg, "cy", "circle");
        var r = Numbers(svg, "r", "circle").First();
        Assert.Equal(31, xs.Count);
        for (var i = 0; i < xs.Count; i++)
        {
            Assert.True(xs[i] - r >= 0 && xs[i] + r <= 400, $"node {i} leaves the canvas");
            for (var j = i + 1; j < xs.Count; j++)
            {
                if (ys[i] == ys[j]) Assert.True(Math.Abs(xs[i] - xs[j]) >= 2 * r, $"nodes {i} and {j} overlap");
            }
        }
        // The root is the highest, its children one level down on either side.
        Assert.True(ys[0] < ys[1] && ys[1] == ys[2] && xs[1] < xs[0] && xs[0] < xs[2]);
    }

    /// too many nodes or levels to read is no figure
    [Fact]
    public void TreeTooBig()
    {
        Assert.NotNull(FigureDrawing.Tree(JSONValue.Parse(FullTree(31)), []));
        Assert.Null(FigureDrawing.Tree(JSONValue.Parse(FullTree(32)), []));
        // A chain eight deep: [1, null, 2, null, 3, …]
        var chain = "[1" + string.Concat(Enumerable.Repeat(", null, 2", 7)) + "]";
        Assert.Null(FigureDrawing.Tree(JSONValue.Parse(chain), []));
        Assert.Null(FigureDrawing.Tree(JSONValue.Parse("[]"), []));
        Assert.Null(FigureDrawing.Tree(JSONValue.Parse("[null, 1]"), []));
        Assert.Null(FigureDrawing.Tree(JSONValue.Parse("\"original[4]\""), []));
    }

    /// a caption too long to read says how big the example is instead
    [Fact]
    public void LongCaption()
    {
        var big = List(Enumerable.Range(1, 25).Select(i => 1_000_000 + i));
        var example = Test($$"""{"root": {{big}}}""");
        // 25 seven-digit nodes don't fit at a readable size; with short ones the figure is drawn and the caption shortened.
        Assert.Null(FigureDrawing.DefaultFigure(TreeSignature, [example]));
        var medium = List(Enumerable.Range(10, 25));
        var made = FigureDrawing.DefaultFigure(TreeSignature, [Test($$"""{"root": {{medium}}}""")]);
        Assert.NotNull(made);
        Assert.Equal("Example 1: root, 25 nodes", made.Value.Figure.Caption);
    }

    // MARK: - Default figure: linked lists

    /// a linked list parameter gets a row of nodes ending in null
    [Fact]
    public void DefaultLinked()
    {
        var sig = Function([("head", "linked<int>")]);
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"head": [1, 2, 4]}""")]);
        Assert.NotNull(made);
        Assert.Equal("linked", made.Value.Kind);
        Assert.Equal("Example 1: head = [1, 2, 4]", made.Value.Figure.Caption);
        Assert.Contains("A chain of 3 nodes, head, holding 1, 2, 4 from first to last", made.Value.Figure.Alt);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.Equal(3, Count("<rect", svg));
        Assert.Equal(3, Count("marker-end", svg));
        Assert.Contains(">null</text>", svg);
        Assert.DoesNotContain("<path d=\"M", svg);  // a short list stays on one row
    }

    /// a longer list wraps to a second row, a much longer one isn't drawn
    [Fact]
    public void LinkedWraps()
    {
        var wrapped = Clean(Compose(FigureDrawing.Linked(JSONValue.Parse(FullTree(12)), [])));
        Assert.Contains("<path d=\"M", wrapped);
        Assert.Equal(12, Count("<rect", wrapped));
        Assert.Null(FigureDrawing.Linked(JSONValue.Parse(FullTree(19)), []));
        // A list that links back into itself isn't a plain list.
        Assert.Null(FigureDrawing.Linked(JSONValue.Parse("""{"values": [3, 2], "tailTo": "head[1]"}"""), []));
        var sig = Function([("head", "linked<int>")]);
        Assert.Null(FigureDrawing.DefaultFigure(sig, [Test("""{"head": {"values": [3, 2], "tailTo": "head[1]"}}""")]));
    }

    /// two lists are drawn one above the other, each named
    [Fact]
    public void TwoParameters()
    {
        var sig = Function([("l1", "linked<int>"), ("l2", "linked<int>")], returns: "linked<int>");
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"l1": [1, 2], "l2": [3]}""")]);
        Assert.NotNull(made);
        Assert.Equal("Example 1: l1 = [1, 2], l2 = [3]", made.Value.Figure.Caption);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.True(svg.Contains(">l1</text>", StringComparison.Ordinal) && svg.Contains(">l2</text>", StringComparison.Ordinal));
        Assert.Contains("translate(", svg);
        Assert.Equal(1, Count("<marker", svg));
        var single = FigureDrawing.DefaultFigure(Function([("head", "linked<int>")]), [Test("""{"head": [1]}""")]);
        Assert.NotNull(single);
        Assert.DoesNotContain(">head</text>", single.Value.Figure.Svg);  // a lone drawing needs no label
    }

    // MARK: - Default figure: grids

    /// a grid parameter gets a grid of cells
    [Fact]
    public void DefaultGrid()
    {
        var sig = Function([("grid", "grid<int>"), ("k", "int")], returns: "grid<int>");
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"grid": [[1, 2], [3, 4]], "k": 1}""")]);
        Assert.NotNull(made);
        Assert.Equal("grid", made.Value.Kind);
        Assert.Equal("Example 1: grid = [[1, 2], [3, 4]]", made.Value.Figure.Caption);
        Assert.Equal("A grid, grid, of 2 rows and 2 columns. Row 1: 1, 2. Row 2: 3, 4.", made.Value.Figure.Alt);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.Equal(4, Count("<rect", svg));
        Assert.DoesNotContain("answer", svg);  // the default shows the input only
    }

    /// letters in a grid are drawn too
    [Fact]
    public void CharGrid()
    {
        var sig = Function([("board", "grid<char>")], returns: "bool");
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"board": [["X", "O"], ["O", "X"]]}""")]);
        Assert.NotNull(made);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.True(svg.Contains(">X</text>", StringComparison.Ordinal) && svg.Contains(">O</text>", StringComparison.Ordinal));
    }

    /// a grid up to 12 by 12 is drawn, a bigger one isn't, and it stays small as a file
    [Fact]
    public void GridSize()
    {
        static string Square(int n, int value) => "[" + string.Join(", ", Enumerable.Repeat(List(Enumerable.Repeat(value, n)), n)) + "]";
        var sig = Function([("grid", "grid<int>")]);
        var largest = FigureDrawing.DefaultFigure(sig, [Test($$"""{"grid": {{Square(12, 99)}}}""")]);
        Assert.NotNull(largest);
        var svg = Clean(largest.Value.Figure.Svg);
        Assert.True(Encoding.UTF8.GetByteCount(svg) < FigureSanitizer.MaxBytes * 3 / 4);
        Assert.Equal("Example 1: grid, 12 rows of 12", largest.Value.Figure.Caption);
        Assert.Null(FigureDrawing.DefaultFigure(sig, [Test($$"""{"grid": {{Square(13, 1)}}}""")]));
        // Three digits in twelve columns would need text smaller than the figure allows.
        Assert.Null(FigureDrawing.DefaultFigure(sig, [Test($$"""{"grid": {{Square(12, 1234)}}}""")]));
    }

    // MARK: - Default figure: what gets none

    /// a bare list of lists, a lone number, a grid of words or a list of trees gets no default
    [Fact]
    public void AmbiguousGetsNothing()
    {
        var example = Test("""{"a": [[1, 2], [3, 4]], "n": 5, "k": 2.5, "ok": true}""");
        foreach (var (name, type) in new[]
        {
            ("a", "list<list<int>>"), ("a", "grid<string>"), ("a", "list<tree<int>>"), ("a", "narytree"),
            ("n", "int"), ("n", "long"), ("k", "double"), ("ok", "bool"),
        })
        {
            Assert.True(FigureDrawing.DefaultFigure(Function([(name, type)]), [example]) is null, type);
        }
        Assert.Null(FigureDrawing.DefaultFigure(null, [example]));
        Assert.Null(FigureDrawing.DefaultFigure(TreeSignature, []));
    }

    // MARK: - Default figure: plain lists and strings

    /// a plain list of five or more values is drawn as cells with their positions
    [Fact]
    public void DefaultArray()
    {
        var sig = Function([("nums", "list<int>"), ("k", "int")]);
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"nums": [4, 1, 3, 0, 1, 5], "k": 2}""")]);
        Assert.NotNull(made);
        Assert.Equal("array", made.Value.Kind);
        Assert.Equal("example-1-array", made.Value.Figure.Id);
        Assert.Equal("Example 1: nums = [4, 1, 3, 0, 1, 5]", made.Value.Figure.Caption);
        Assert.Equal("A row of 6 values, nums, numbered from 0 to 5: 4, 1, 3, 0, 1, 5.", made.Value.Figure.Alt);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.Equal(6, Count("<rect", svg));
        Assert.Contains(">5</text>", svg);
        Assert.DoesNotContain(">k</text>", svg);  // a lone number is not drawn
        Assert.DoesNotContain("<g class=\"target\"><rect", svg);  // no marks on a default
    }

    /// the line between a list worth drawing and one the example already shows is five values, and 24 at the top
    [Fact]
    public void ArrayLimits()
    {
        var sig = Function([("nums", "list<int>")]);
        (string Kind, StatementFigure Figure)? Made(int n) =>
            FigureDrawing.DefaultFigure(sig, [Test($$"""{"nums": {{List(Enumerable.Range(0, n))}}}""")]);
        Assert.Null(Made(0));
        Assert.Null(Made(4));
        Assert.NotNull(Made(5));
        Assert.NotNull(Made(24));
        Assert.Null(Made(25));
        Assert.Equal(5..25, FigureDrawing.DefaultSequenceSize);
    }

    /// a long list says how big it is in the caption; words get wider cells; words too wide are not drawn
    [Fact]
    public void ArrayCaptionAndWords()
    {
        var sig = Function([("nums", "list<int>")]);
        var big = List(Enumerable.Range(1, 24).Select(i => 1000 + i));
        var made = FigureDrawing.DefaultFigure(sig, [Test($$"""{"nums": {{big}}}""")]);
        Assert.NotNull(made);
        Assert.Equal("Example 1: nums, 24 values", made.Value.Figure.Caption);
        var words = Function([("words", "list<string>")]);
        var some = FigureDrawing.DefaultFigure(words, [Test("""{"words": ["ab", "abab", "ba", "aba", "xyzzy"]}""")]);
        Assert.NotNull(some);
        Assert.Equal("Example 1: words = [\"ab\", \"abab\", \"ba\", \"aba\", \"xyzzy\"]", some.Value.Figure.Caption);
        Clean(some.Value.Figure.Svg);
        var @long = """{"words": ["internationalization", "localization", "accessibility", "documentation", "configuration"]}""";
        Assert.Null(FigureDrawing.DefaultFigure(words, [Test(@long)]));
        foreach (var type in new[] { "list<char>", "list<bool>", "list<double>", "list<long>" })
        {
            var value = type == "list<char>" ? """["a", "b", "c", "d", "e"]""" : type == "list<bool>" ? "[true, false, true, true, false]" : "[1.5, 2, 3.25, 4, 5]";
            Assert.True(FigureDrawing.DefaultFigure(Function([("xs", type)]), [Test($$"""{"xs": {{value}}}""")]) is not null, type);
        }
    }

    /// a string of five to 24 characters is drawn character by character
    [Fact]
    public void DefaultString()
    {
        var sig = Function([("s", "string")], returns: "bool");
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"s": "abcabcbb"}""")]);
        Assert.NotNull(made);
        Assert.Equal("string", made.Value.Kind);
        Assert.Equal("Example 1: s = \"abcabcbb\"", made.Value.Figure.Caption);
        Assert.Equal("A string, s, of 8 characters: \"abcabcbb\".", made.Value.Figure.Alt);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.Equal(8, Count("<rect", svg));
        bool Drawn(string text) => FigureDrawing.DefaultFigure(sig, [Test($$"""{"s": "{{text}}"}""")]) is not null;
        Assert.False(Drawn("abcd"));
        Assert.True(Drawn("abcde"));
        Assert.True(Drawn(new string('a', 24)));
        Assert.False(Drawn(new string('a', 25)));
        Assert.False(Drawn(""));
    }

    /// two plain lists share one figure, each named; a number beside them isn't drawn; a third list isn't either
    [Fact]
    public void TwoSequences()
    {
        var sig = Function([("nums1", "list<int>"), ("nums2", "list<int>"), ("k", "int")]);
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"nums1": [1, 2, 3, 4, 5], "nums2": [6, 7, 8, 9, 10], "k": 3}""")]);
        Assert.NotNull(made);
        Assert.Equal("array+array", made.Value.Kind);
        Assert.Equal("Example 1: nums1 = [1, 2, 3, 4, 5], nums2 = [6, 7, 8, 9, 10]", made.Value.Figure.Caption);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.True(svg.Contains(">nums1</text>", StringComparison.Ordinal) && svg.Contains(">nums2</text>", StringComparison.Ordinal));
        Assert.Equal(10, Count("<rect", svg));
        var three = Function([("a", "list<int>"), ("b", "list<int>"), ("c", "list<int>")]);
        var one = FigureDrawing.DefaultFigure(three, [Test("""{"a": [1,2,3,4,5], "b": [1,2,3,4,5], "c": [1,2,3,4,5]}""")]);
        Assert.NotNull(one);
        Assert.Equal(10, Count("<rect", one.Value.Figure.Svg));
        // A list too short to draw is skipped, and the string beside it is drawn on its own.
        var mixed = Function([("nums", "list<int>"), ("s", "string")]);
        var only = FigureDrawing.DefaultFigure(mixed, [Test("""{"nums": [1, 2], "s": "hello"}""")]);
        Assert.NotNull(only);
        Assert.Equal("string", only.Value.Kind);
        Assert.DoesNotContain(">s</text>", only.Value.Figure.Svg);  // a lone drawing needs no label
    }

    /// a tree and a list in one signature: the first two that can be drawn, in the signature's order
    [Fact]
    public void StructuredAndSequence()
    {
        var sig = Function([("root", "tree<int>"), ("path", "list<int>")]);
        var made = FigureDrawing.DefaultFigure(sig, [Test("""{"root": [1, 2, 3], "path": [1, 2, 3, 4, 5]}""")]);
        Assert.NotNull(made);
        Assert.Equal("tree+array", made.Value.Kind);
        Assert.Equal("Example 1: root = [1, 2, 3], path = [1, 2, 3, 4, 5]", made.Value.Figure.Caption);
    }

    // MARK: - Default figure: classes

    internal static readonly CatalogSignature Kth = new() { Kind = "class", Name = "KthLargest" };

    /// a class gets its calls with what each returned
    [Fact]
    public void DefaultCalls()
    {
        var example = Test(
            """{"calls": ["KthLargest", "add", "add", "add"], "inputs": [[3, [4, 5, 8, 2]], [3], [5], [10]]}""",
            expected: "[null, 4, 5, 5]");
        var made = FigureDrawing.DefaultFigure(Kth, [example]);
        Assert.NotNull(made);
        Assert.Equal("calls", made.Value.Kind);
        Assert.Equal("Example 1: the calls made to KthLargest and what each returns.", made.Value.Figure.Caption);
        Assert.Equal("The calls made to KthLargest, one after another. First, KthLargest(3, [4, 5, 8, 2]). add(3) returns 4. add(5) returns 5. add(10) returns 5.", made.Value.Figure.Alt);
        var svg = Clean(made.Value.Figure.Svg);
        Assert.Contains(">KthLargest(3, [4, 5, 8, 2])</text>", svg);
        Assert.Contains(">add(3)</text>", svg);
        Assert.Equal(4, Count("<rect", svg));
    }

    /// a call that returns nothing shows no result, and too many calls aren't drawn
    [Fact]
    public void CallsLimits()
    {
        var some = Test("""{"calls": ["Stack", "push", "pop"], "inputs": [[], [1], []]}""", expected: "[null, null, 1]");
        var drawing = FigureDrawing.Calls(Kth, some, limit: 10);
        Assert.NotNull(drawing);
        var svg = Clean(Compose(drawing));
        Assert.Equal(1, Count("→", svg));
        var many = Test(
            $$"""{"calls": ["C"{{string.Concat(Enumerable.Repeat(", \"m\"", 10))}}], "inputs": [[]{{string.Concat(Enumerable.Repeat(", []", 10))}}]}""",
            expected: "[null" + string.Concat(Enumerable.Repeat(", 1", 10)) + "]");
        Assert.Null(FigureDrawing.Calls(Kth, many, limit: 10));
        Assert.NotNull(FigureDrawing.Calls(Kth, many, limit: 14));
        var wide = Test($$"""{"calls": ["C", "m"], "inputs": [[], [{{List(Enumerable.Range(1, 40))}}]]}""", expected: "[null, 1]");
        Assert.Null(FigureDrawing.Calls(Kth, wide, limit: 10));
    }

    // MARK: - Explicit figures

    internal static readonly CatalogSignature Shift = Function([("grid", "list<list<int>>"), ("k", "int")], returns: "list<list<int>>");

    /// a grid figure with no value draws the first grid and the answer beside it
    [Fact]
    public void ExplicitGrid()
    {
        var example = Test("""{"grid": [[1, 2], [3, 4]], "k": 1}""", expected: "[[4, 1], [2, 3]]");
        var svg = Clean(FigureDrawing.Svg(Figure("grid"), Shift, [example]));
        Assert.Equal(8, Count("<rect", svg));
        Assert.True(svg.Contains(">answer</text>", StringComparison.Ordinal) && svg.Contains(">grid</text>", StringComparison.Ordinal));
        Assert.Contains("marker-end", svg);
        Assert.Contains(">4</text>", svg);
    }

    /// a grid's marks: cells, rows and the cells of a path
    [Fact]
    public void GridMarks()
    {
        var example = Test("""{"grid": [[1, 2, 3], [4, 5, 6]], "k": 1}""", expected: "[[6, 1, 2], [3, 4, 5]]");
        List<CatalogQuestion.Figure.Mark> marks =
        [
            new("cell", at: [0, 1]),
            new("range", from: 1, to: 1),
            new("path", at: [0, 0, 0, 1, 1, 1]),
        ];
        var svg = Clean(FigureDrawing.Svg(Figure("grid", value: "grid", marks: marks), Shift, [example]));
        var target = Between(svg, "<g class=\"target\">");
        // Cell [0, 1], row 1, and the path [0, 0], [0, 1], [1, 1] make five cells.
        Assert.Equal(5, Count("<rect", target));
    }

    /// a figure that names a missing test or parameter draws nothing
    [Fact]
    public void Missing()
    {
        var example = Test("""{"grid": [[1]], "k": 1}""");
        Assert.Null(FigureDrawing.Svg(Figure("grid", value: "nope"), Shift, [example]));
        var other = Figure("grid") with { Test = "example-9" };
        Assert.Null(FigureDrawing.Svg(other, Shift, [example]));
        Assert.Null(FigureDrawing.Svg(Figure("hologram"), Shift, [example]));
    }

    /// an array with a marked range and a label
    [Fact]
    public void ArrayMarks()
    {
        var example = Test("""{"nums": [4, 1, 3, 0, 1, 5]}""");
        var sig = Function([("nums", "list<int>")]);
        List<CatalogQuestion.Figure.Mark> marks = [new("range", from: 1, to: 3, label: "this part"), new("cell", at: [5])];
        var svg = Clean(FigureDrawing.Svg(Figure("array", marks: marks), sig, [example]));
        var target = Between(svg, "<g class=\"target\">");
        Assert.Equal(4, Count("<rect", target));
        Assert.Contains(">this part</text>", svg);
        Assert.Contains(">5</text>", svg);
        var tooLong = Test($$"""{"nums": {{List(Enumerable.Range(0, 37))}}}""");
        Assert.Null(FigureDrawing.Svg(Figure("array"), sig, [tooLong]));
    }

    /// a long array wraps to rows with their positions underneath
    [Fact]
    public void ArrayWraps()
    {
        var example = Test($$"""{"nums": {{List(Enumerable.Range(1, 30))}}}""");
        var svg = Clean(FigureDrawing.Svg(Figure("array"), Function([("nums", "list<int>")]), [example]));
        Assert.Equal(30, Count("<rect", svg));
        Assert.Contains(">29</text>", svg);
    }

    /// a string is drawn character by character, a space as a visible mark
    [Fact]
    public void StringFigure()
    {
        var example = Test("""{"s": "ab c"}""");
        var svg = Clean(FigureDrawing.Svg(Figure("string", marks: [new("range", from: 0, to: 1)]), Function([("s", "string")]), [example]));
        Assert.Equal(4, Count("<rect", svg));
        Assert.Contains(">␣</text>", svg);
        Assert.Null(FigureDrawing.String(JSONValue.Parse("\"\""), []));
        Assert.Null(FigureDrawing.String(new JSONValue.String(new string('a', 37)), []));
    }

    /// intervals are bars on a shared line, in the order given
    [Fact]
    public void IntervalsFigure()
    {
        var example = Test("""{"intervals": [[1, 3], [2, 6], [8, 10], [5, 5]]}""");
        var sig = Function([("intervals", "list<list<int>>")]);
        var marked = Clean(FigureDrawing.Svg(Figure("intervals", marks: [new("cell", at: [1])]), sig, [example]));
        Assert.Contains("<g class=\"target\"><rect", marked);
        var svg = Clean(FigureDrawing.Svg(Figure("intervals"), sig, [example]));
        Assert.Equal(3, Count("<rect", svg));
        Assert.Equal(1, Count("<circle", svg));  // a point interval is a dot
        Assert.Contains(">[8, 10]</text>", svg);
        var xs = Numbers(svg, "x", "rect");
        Assert.True(xs[0] < xs[1] && xs[1] < xs[2]);
        Assert.Null(FigureDrawing.Intervals(JSONValue.Parse("[[4, 2]]"), []));
        Assert.Null(FigureDrawing.Intervals(JSONValue.Parse("[[1, 2, 3]]"), []));
        Assert.Null(FigureDrawing.Intervals(JSONValue.Parse("[]"), []));
    }

    /// a graph from pairs: undirected lines, or arrows when it says directed
    [Fact]
    public void GraphFigure()
    {
        var example = Test("""{"edges": [[0, 1], [1, 2], [2, 0]], "n": 3}""");
        var sig = Function([("edges", "list<list<int>>"), ("n", "int")]);
        var plain = Clean(FigureDrawing.Svg(Figure("graph"), sig, [example]));
        Assert.Equal(3, Count("<circle", plain));
        Assert.Equal(3, Count("<line", plain));
        Assert.DoesNotContain("marker-end", plain);
        var arrows = Clean(FigureDrawing.Svg(Figure("graph", value: "edges", directed: true), sig, [example]));
        Assert.Equal(3, Count("marker-end", arrows));
        List<CatalogQuestion.Figure.Mark> marks = [new("path", at: [0, 1, 2]), new("node", at: [2])];
        var lit = Clean(FigureDrawing.Svg(Figure("graph", marks: marks), sig, [example]));
        var picked = Between(lit, "<g class=\"line\">");
        Assert.Equal(2, Count("<line", picked));
    }

    /// the provided graph's node list is drawn with its values, each link once
    [Fact]
    public void ProvidedGraph()
    {
        var example = Test("""{"node": [[5, [1, 2]], [6, [0, 2]], [7, [0, 1]]]}""");
        var svg = Clean(FigureDrawing.Svg(Figure("graph"), Function([("node", "graph")]), [example]));
        Assert.True(Count("<circle", svg) == 3 && Count("<line", svg) == 3);
        Assert.True(svg.Contains(">5</text>", StringComparison.Ordinal) && svg.Contains(">7</text>", StringComparison.Ordinal));
        Assert.Null(FigureDrawing.Graph(JSONValue.Parse("[[0, 1], [2, 3], [4, 5], [6, 7], [8, 9], [10, 11], [12, 13]]"), [], directed: false));
        Assert.Null(FigureDrawing.Graph(JSONValue.Parse("""[["a", "b"]]"""), [], directed: false));
    }

    /// a tree's marks: nodes and a path from the root
    [Fact]
    public void TreeMarks()
    {
        var example = Test("""{"root": [3, 9, 20, null, null, 15, 7]}""");
        List<CatalogQuestion.Figure.Mark> marks = [new("path", at: [0, 2, 6]), new("node", at: [1])];
        var svg = Clean(FigureDrawing.Svg(Figure("tree", marks: marks), TreeSignature, [example]));
        var picked = Between(svg, "<g class=\"line\">");
        Assert.Equal(2, Count("<line", picked));
        var lit = Between(svg, "<g class=\"target\">");
        Assert.Equal(4, Count("<circle", lit));  // the path's three nodes and the marked one
    }

    /// calls as an explicit figure
    [Fact]
    public void ExplicitCalls()
    {
        var example = Test("""{"calls": ["C", "go"], "inputs": [[], [2]]}""", expected: "[null, 7]");
        var svg = Clean(FigureDrawing.Svg(Figure("calls"), Kth, [example]));
        Assert.True(svg.Contains(">go(2)</text>", StringComparison.Ordinal) && svg.Contains(">7</text>", StringComparison.Ordinal));
    }

    /// columns still go through the original drawing
    [Fact]
    public void ColumnsStillDrawn()
    {
        var example = Test("""{"height": [4, 1, 3]}""");
        var columns = Figure("columns") with { Height = "height" };
        var svg = Clean(CatalogQuestion.Drawn(columns, Function([("height", "list<int>")]), [example]));
        Assert.Contains("class=\"bar\"", svg);
    }

    // MARK: - Through the dossier

    internal static CatalogQuestion Question(string parameter = "values", string figures = "[]", string neverReveal = "[]")
    {
        var json = CatalogFixtures.QuestionJSON("add-up", "Add Up")
            .Replace("""{"name": "a", "type": "int"}""", $$"""{"name": "{{parameter}}", "type": "linked<int>"}""", StringComparison.Ordinal)
            .Replace("\"a\": 2", $"\"{parameter}\": [1, 2]", StringComparison.Ordinal)
            .Replace("\"a\": -4", $"\"{parameter}\": [4]", StringComparison.Ordinal)
            .Replace("\"figures\": []", $"\"figures\": {figures}", StringComparison.Ordinal)
            .Replace("\"neverReveal\": []", $"\"neverReveal\": {neverReveal}", StringComparison.Ordinal);
        return CatalogQuestion.Decode(Encoding.UTF8.GetBytes(json));
    }

    /// a question with no figures.yaml gets the default; one with a figures.yaml doesn't
    [Fact]
    public void DossierGetsDefault()
    {
        var dossier = Question().Dossier();
        var figure = dossier.Figures!.First();
        Assert.Single(dossier.Figures!);
        Assert.Equal("example-1-linked", figure.Id);
        Assert.Equal("Example 1: values = [1, 2]", figure.Caption);
        Assert.Empty(DossierInvariants.Check(dossier).Where(i => i.Severity == VerificationReport.Severity.Error && i.Subject == figure.Id));

        var own = """[{"id": "mine", "kind": "svg", "svg": "<svg viewBox=\"0 0 10 10\"><rect class=\"bar\" x=\"1\" y=\"1\" width=\"4\" height=\"4\"/></svg>", "caption": "Mine.", "alt": "A single square drawn by hand."}]""";
        var drawn = Question(figures: own).Dossier();
        Assert.Equal(["mine"], drawn.Figures!.Select(f => f.Id).ToList());
    }

    /// a default whose words are a technique word or a neverReveal phrase is left out
    [Fact]
    public void DossierDropsRevealingDefault()
    {
        // "stack" names a data structure; this statement never says it.
        Assert.True(Question(parameter: "stack").Dossier().Figures?.Count is null or 0);
        Assert.True(Question(parameter: "head", neverReveal: """["head"]""").Dossier().Figures?.Count is null or 0);
        Assert.Equal(1, Question(parameter: "head").Dossier().Figures?.Count);
        // The interviewer's filter holds back a locked phrase wherever it would be said, a figure's alt text included.
        Assert.True(Question(parameter: "head", neverReveal: """["chain of"]""").Dossier().Figures?.Count is null or 0);
    }

    internal static CatalogQuestion ListQuestion(string parameter, string values = "[1, 2, 3, 4, 5]", string neverReveal = "[]")
    {
        var json = CatalogFixtures.QuestionJSON("add-up", "Add Up")
            .Replace("""{"name": "a", "type": "int"}""", $$"""{"name": "{{parameter}}", "type": "list<int>"}""", StringComparison.Ordinal)
            .Replace("\"a\": 2", $"\"{parameter}\": {values}", StringComparison.Ordinal)
            .Replace("\"a\": -4", $"\"{parameter}\": [4]", StringComparison.Ordinal)
            .Replace("\"neverReveal\": []", $"\"neverReveal\": {neverReveal}", StringComparison.Ordinal);
        return CatalogQuestion.Decode(Encoding.UTF8.GetBytes(json));
    }

    /// a plain list reaches the dossier, unless a word in the figure is one the figure may not say
    [Fact]
    public void DossierList()
    {
        var figure = ListQuestion("values").Dossier().Figures!.First();
        Assert.Equal("example-1-array", figure.Id);
        Assert.Equal("Example 1: values = [1, 2, 3, 4, 5]", figure.Caption);
        Assert.True(ListQuestion("sorted_values").Dossier().Figures?.Count is null or 0, "a technique word in the name");
        Assert.True(ListQuestion("values", neverReveal: """["numbered from"]""").Dossier().Figures?.Count is null or 0);
        Assert.True(ListQuestion("values", values: "[1, 2, 3]").Dossier().Figures?.Count is null or 0, "too short to be worth a figure");
    }

    /// an example the figure can't draw leaves the dossier without one
    [Fact]
    public void DossierWithoutDrawable()
    {
        var json = CatalogFixtures.QuestionJSON("add-up", "Add Up");
        var dossier = CatalogQuestion.Decode(Encoding.UTF8.GetBytes(json)).Dossier();
        Assert.True(dossier.Figures?.Count is null or 0);
    }
}
