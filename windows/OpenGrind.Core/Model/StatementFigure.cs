using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Xml;

namespace OpenGrind.Core;

/// A diagram shown with the statement: the input and what the question asks, drawn as SVG. Never the technique, the data
/// structure or the answer.
///
/// The SVG is themed by the app, not by the figure: it names classes (`bar`, `water`, …) and uses `currentColor`, and the
/// statement's renderer colours them for the current appearance. `FigureSanitizer` decides what may be in it; the renderer draws
/// only what the sanitiser writes back out.
[JsonConverter(typeof(Coding))]
public sealed record StatementFigure
{
    /// A short slug, unique within the dossier.
    public string Id { get; set; }
    /// One `<svg>` element with a `viewBox`.
    public string Svg { get; set; }
    /// One line under the figure, shown to the candidate.
    public string Caption { get; set; }
    /// What the figure shows, for screen readers and for the interviewer's prompt.
    public string Alt { get; set; }
    /// Drawn by the catalog's build in the board's own engine and look (a coding question's figures.yaml), so it is shown as built,
    /// letters as outlines it defines once, rather than through the sanitiser, which keeps hand-written SVG to the figure classes.
    /// Set only where a catalog question becomes a dossier: never read from a dossier's JSON.
    public bool Drawn { get; set; }
    /// A drawn figure that steps: a run's figure at every step of the run, or a figure's reveal groups (svg `data-stages`).
    public int? Steps { get; set; }
    /// A run's figure opens at the run's start ("start"); a figure in stages at its last stage, as drawn.
    public string? Opens { get; set; }

    public StatementFigure(string id, string svg, string caption, string alt, bool drawn = false, int? steps = null, string? opens = null)
    {
        Id = id;
        Svg = svg;
        Caption = caption;
        Alt = alt;
        Drawn = drawn;
        Steps = steps;
        Opens = opens;
    }

    /// Lenient: a figure written by hand without a caption or alt text still loads (the invariants then say what is missing).
    public sealed class Coding : JsonConverter<StatementFigure>
    {
        public override StatementFigure Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new JsonException("Expected a figure object.");
            return new StatementFigure(
                id: SwiftEnum.Optional<string>(root, "id", options) ?? "",
                svg: SwiftEnum.Get<string>(root, "svg", options),
                caption: SwiftEnum.Optional<string>(root, "caption", options) ?? "",
                alt: SwiftEnum.Optional<string>(root, "alt", options) ?? "");
        }

        public override void Write(Utf8JsonWriter writer, StatementFigure value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("id", value.Id);
            writer.WriteString("svg", value.Svg);
            writer.WriteString("caption", value.Caption);
            writer.WriteString("alt", value.Alt);
            writer.WriteEndObject();
        }
    }
}

public sealed partial record ProblemDossier
{
    /// The statement's figures; none for dossiers written before figures existed.
    [JsonIgnore] public List<StatementFigure> StatementFigures => Figures ?? [];
}

/// The allowlist a figure's SVG must pass, and the clean copy of it that is drawn.
///
/// The SVG is parsed as XML and written back out element by element: only allowed elements and attributes survive, with values
/// of the expected shape, so even a figure that fails the check can't put a script, an event handler, an external reference or
/// a style rule on the page. The dossier invariants turn the problems into issues; the renderer draws `Clean`.
public static partial class FigureSanitizer
{
    /// Bigger than any hand-drawn figure needs (the bundled ones are 2–5 KB).
    public const int MaxBytes = 24_000;
    public const int MaxElements = 600;

    public static readonly HashSet<string> AllowedElements =
    [
        "svg", "g", "rect", "circle", "ellipse", "line", "polyline", "polygon", "path", "text", "tspan",
        "title", "desc", "defs", "marker",
    ];

    /// Classes the renderer themes for both appearances. Anything else would draw in the SVG default (black), invisible on the
    /// dark panel.
    public static readonly HashSet<string> ThemedClasses =
    [
        "bar", "ground", "water", "accent", "accent2", "line", "dot", "muted", "grid", "axis", "surface",
        "token", "target", "label", "label2", "label3", "mono", "small", "strong", "faint",
    ];

    public sealed record Result
    {
        /// The SVG written back out with only what is allowed; null when it couldn't be read at all (not XML, not one `<svg>`
        /// root).
        public string? Clean { get; set; }
        /// What was removed or is wrong, in words for an issue list. Empty means the figure passed as written.
        public List<string> Problems { get; set; }
        /// Every piece of text a person can see or hear: `<text>`, `<tspan>`, `<title>`, `<desc>` and `aria-label`.
        public List<string> Text { get; set; }
        /// Themed-class problems: legal, but the figure won't look right in one appearance.
        public List<string> StyleProblems { get; set; }

        public Result(string? clean, List<string> problems, List<string> text, List<string> styleProblems)
        {
            Clean = clean; Problems = problems; Text = text; StyleProblems = styleProblems;
        }
    }

    public static Result Sanitize(string svg)
    {
        var problems = new List<string>();
        var bytes = Encoding.UTF8.GetByteCount(svg);
        if (bytes > MaxBytes) problems.Add($"is {bytes / 1000} KB; figures are capped at {MaxBytes / 1000} KB");
        var lowered = svg.ToLowerInvariant();
        if (lowered.Contains("<!doctype") || lowered.Contains("<!entity"))
            return new Result(null, [.. problems, "declares a DOCTYPE or entities"], [], []);
        var (root, error) = Read(svg);
        if (error is not null || root is null)
            return new Result(null, [.. problems, error ?? "is empty"], [], []);
        if (root.Name != "svg")
            return new Result(null, [.. problems, $"the root element is <{root.Name}>, not <svg>"], [], []);
        var state = new Writer();
        var clean = state.Write(root, isRoot: true);
        problems.AddRange(state.Problems);
        if (!root.Attributes.Any(a => a.Name == "viewBox")) problems.Add("the <svg> has no viewBox, so it can't scale to the column");
        return new Result(clean, Unique(problems), state.Text, Unique(state.StyleProblems));
    }

    // MARK: - Reading

    internal sealed class Node(string name, List<(string Name, string Value)> attributes)
    {
        public string Name { get; } = name;
        public List<(string Name, string Value)> Attributes { get; } = attributes;
        public List<Child> Children { get; } = [];
    }

    internal abstract record Child
    {
        private Child() { }
        public sealed record Element(Node Value) : Child;
        public sealed record Text(string Value) : Child;
    }

    /// Swift reads with Foundation's `XMLParser`; this is the same walk with `XmlReader`: namespaces not processed (names as
    /// written), no DTD, attributes sorted by name, text kept as it comes.
    private static (Node? Root, string? Error) Read(string svg)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, IgnoreComments = true };
        Node? root = null;
        var stack = new Stack<Node>();
        var count = 0;
        try
        {
            using var reader = XmlReader.Create(new StringReader(svg), settings);
            while (reader.Read())
            {
                switch (reader.NodeType)
                {
                    case XmlNodeType.Element:
                        count += 1;
                        if (count > MaxElements) return (null, $"has more than {MaxElements} elements");
                        var attributes = new List<(string Name, string Value)>();
                        if (reader.MoveToFirstAttribute())
                        {
                            do attributes.Add((reader.Name, reader.Value)); while (reader.MoveToNextAttribute());
                            reader.MoveToElement();
                        }
                        // The attributes' order is lost by the Swift parser; sorting keeps the output stable between runs.
                        attributes.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
                        var node = new Node(reader.Name, attributes);
                        if (stack.TryPeek(out var parent)) parent.Children.Add(new Child.Element(node));
                        else root ??= node;
                        if (!reader.IsEmptyElement) stack.Push(node);
                        break;
                    case XmlNodeType.EndElement:
                        stack.Pop();
                        break;
                    case XmlNodeType.Text or XmlNodeType.CDATA or XmlNodeType.Whitespace or XmlNodeType.SignificantWhitespace:
                        if (stack.TryPeek(out var holder)) holder.Children.Add(new Child.Text(reader.Value));
                        break;
                    case XmlNodeType.ProcessingInstruction:
                        return (null, $"contains a processing instruction (<?{reader.Name} …?>)");
                    case XmlNodeType.EntityReference:
                        return (null, "declares an entity");
                }
            }
        }
        catch (XmlException error)
        {
            return (null, $"isn't well-formed XML ({error.Message})");
        }
        return (root, null);
    }

    // MARK: - Writing

    private sealed class Writer
    {
        public List<string> Problems { get; } = [];
        public List<string> StyleProblems { get; } = [];
        public List<string> Text { get; } = [];

        public string Write(Node node, bool isRoot = false)
        {
            if (!AllowedElements.Contains(node.Name) || (!isRoot && node.Name == "svg"))
            {
                Problems.Add(Problem(node.Name));
                return "";
            }
            var @out = new StringBuilder("<" + node.Name);
            if (isRoot) @out.Append(" xmlns=\"http://www.w3.org/2000/svg\"");
            foreach (var (name, value) in node.Attributes)
            {
                if (name == "xmlns") continue;
                if (AttributeProblem(name, value, node.Name) is { } why)
                {
                    Problems.Add(why);
                    continue;
                }
                if (name == "class")
                {
                    foreach (var token in value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(t => !ThemedClasses.Contains(t)))
                        StyleProblems.Add($"class \"{token}\" isn't one the app themes");
                }
                if (name == "aria-label") Text.Add(value);
                @out.Append($" {name}=\"{Escape(value, attribute: true)}\"");
            }
            @out.Append('>');
            var holdsText = node.Name is "text" or "tspan" or "title" or "desc";
            foreach (var child in node.Children)
            {
                switch (child)
                {
                    case Child.Element element:
                        @out.Append(Write(element.Value));
                        break;
                    case Child.Text text:
                        if (holdsText)
                        {
                            var trimmed = text.Value.Trim();
                            if (trimmed.Length > 0) Text.Add(trimmed);
                            @out.Append(Escape(text.Value, attribute: false));
                        }
                        else if (text.Value.Trim().Length > 0)
                        {
                            Problems.Add($"has text outside <text> in <{node.Name}>; removed");
                        }
                        break;
                }
            }
            return @out.Append($"</{node.Name}>").ToString();
        }

        private static string Problem(string name) => name.ToLowerInvariant() switch
        {
            "script" => "contains <script>; removed",
            "foreignobject" => "contains <foreignObject>; removed",
            "style" => "contains a <style> element; removed (use the themed classes)",
            "image" or "use" or "a" or "iframe" or "object" or "embed" => $"contains <{name}>, which can load or link to something else; removed",
            "svg" => "nests an <svg>; removed",
            _ => $"contains <{name}>, which isn't on the allowlist; removed",
        };
    }

    // MARK: - Attributes

    [GeneratedRegex(@"\A[A-Za-z][A-Za-z0-9_-]{0,40}\z")] private static partial Regex IdPattern();
    [GeneratedRegex(@"\A[a-z][a-z0-9-]*( [a-z][a-z0-9-]*)*\z")] private static partial Regex ClassPattern();
    [GeneratedRegex(@"\A[MmLlHhVvCcSsQqTtAaZz0-9.,eE+\- \n]*\z")] private static partial Regex PathPattern();
    [GeneratedRegex(@"\A((translate|scale|rotate)\([-0-9., ]*\)\s*)*\z")] private static partial Regex TransformPattern();
    [GeneratedRegex(@"\Aurl\(#[A-Za-z][A-Za-z0-9_-]*\)\z")] private static partial Regex MarkerPattern();
    [GeneratedRegex(@"\A(none|x(Min|Mid|Max)Y(Min|Mid|Max))( (meet|slice))?\z")] private static partial Regex AspectPattern();
    [GeneratedRegex(@"\A[-+]?(\d+\.?\d*|\.\d+)([eE][-+]?\d+)?%?\z")] private static partial Regex NumberPattern();

    /// Why an attribute isn't allowed, or null when it may stay.
    internal static string? AttributeProblem(string name, string value, string element)
    {
        var lowered = name.ToLowerInvariant();
        if (lowered.StartsWith("on", StringComparison.Ordinal)) return $"has an event handler ({name}); removed";
        if (lowered == "style") return "has a style attribute; removed (use the themed classes)";
        if (lowered.Contains("href")) return $"has a link ({name}); removed";
        var v = value.Trim(' ', '\t');
        bool ok;
        switch (name)
        {
            case "id":
                ok = IdPattern().IsMatch(v);
                break;
            case "class":
                ok = ClassPattern().IsMatch(v);
                break;
            case "x" or "y" or "x1" or "y1" or "x2" or "y2" or "cx" or "cy" or "r" or "rx" or "ry" or "width" or "height" or "dx" or "dy"
                or "stroke-width" or "opacity" or "fill-opacity" or "stroke-opacity" or "font-size" or "letter-spacing"
                or "markerWidth" or "markerHeight" or "refX" or "refY" or "pathLength":
                ok = IsNumberList(v, name is "x" or "y" or "dx" or "dy" ? 64 : 1);
                break;
            case "viewBox":
                ok = IsNumberList(v, 4) && v.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries).Length == 4;
                break;
            case "points" or "stroke-dasharray":
                ok = IsNumberList(v, 2_000);
                break;
            case "d":
                ok = PathPattern().IsMatch(v);
                break;
            case "transform":
                ok = TransformPattern().IsMatch(v);
                break;
            case "fill" or "stroke":
                if (v.StartsWith('#') || v.ToLowerInvariant().StartsWith("rgb", StringComparison.Ordinal)
                    || v.ToLowerInvariant().StartsWith("hsl", StringComparison.Ordinal))
                {
                    return $"sets a fixed colour ({name}=\"{v}\"), which won't follow the appearance; removed (use a themed class or currentColor)";
                }
                ok = v is "none" or "currentColor" or "transparent";
                break;
            case "marker-start" or "marker-mid" or "marker-end":
                ok = MarkerPattern().IsMatch(v) || v == "none";
                break;
            case "text-anchor":
                ok = v is "start" or "middle" or "end";
                break;
            case "dominant-baseline":
                ok = v is "auto" or "middle" or "central" or "hanging" or "alphabetic" or "text-top" or "text-bottom";
                break;
            case "font-weight":
                ok = v is "normal" or "bold" or "500" or "600" or "700";
                break;
            case "stroke-linecap":
                ok = v is "butt" or "round" or "square";
                break;
            case "stroke-linejoin":
                ok = v is "miter" or "round" or "bevel";
                break;
            case "orient":
                ok = v is "auto" or "auto-start-reverse" || IsNumberList(v, 1);
                break;
            case "markerUnits":
                ok = v is "strokeWidth" or "userSpaceOnUse";
                break;
            case "preserveAspectRatio":
                ok = AspectPattern().IsMatch(v);
                break;
            case "role":
                ok = v is "img" or "presentation";
                break;
            case "aria-label" or "aria-hidden":
                ok = !v.Contains('<');
                break;
            case "vector-effect":
                ok = v == "non-scaling-stroke";
                break;
            default:
                return $"has an attribute that isn't on the allowlist ({name}); removed";
        }
        return ok ? null : $"has an unexpected value for {name} on <{element}>; removed";
    }

    private static bool IsNumberList(string text, int max)
    {
        var parts = text.Split([' ', ',', '\n'], StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || parts.Length > max) return false;
        return parts.All(p => NumberPattern().IsMatch(p));
    }

    internal static string Escape(string text, bool attribute)
    {
        var @out = text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        if (attribute) @out = @out.Replace("\"", "&quot;");
        return @out;
    }

    private static List<string> Unique(List<string> items)
    {
        var seen = new HashSet<string>();
        return items.Where(seen.Add).ToList();
    }
}
