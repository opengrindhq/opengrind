using System.Globalization;
using System.Xml.Linq;
using Windows.Foundation;
using Windows.UI;

namespace OpenGrind.App;

// The drawings' engine, without a window: it reads the design's SVG and keyframes, gives every element its style from the design's class
// rules, and says what any property is at any moment. The shapes (`HomeArtView`) are built from this.

/// A colour the drawings use, from the design's own tokens. They aren't `Palette`'s: the design's dark accent is lighter than the app's. The accent tokens are Indigo's as drawn; `Color` moves them to the colour theme's accent.
public enum HomeArtToken { Ink1, Ink2, Ink3, Ink4, Acc, Kw, Panel }

public static class HomeArtTokens
{
    /// sRGB red, green, blue and alpha, light then dark.
    public static (double[] Light, double[] Dark) Rgba(this HomeArtToken token) => token switch
    {
        HomeArtToken.Ink1 => ([20, 24, 52, 0.07], [255, 255, 255, 0.08]),
        HomeArtToken.Ink2 => ([20, 24, 52, 0.15], [255, 255, 255, 0.15]),
        HomeArtToken.Ink3 => ([20, 24, 52, 0.28], [255, 255, 255, 0.30]),
        HomeArtToken.Ink4 => ([20, 24, 52, 0.46], [255, 255, 255, 0.50]),
        HomeArtToken.Acc => ([0x51, 0x46, 0xF5, 1], [0x74, 0x68, 0xFF, 1]),
        HomeArtToken.Kw => ([81, 70, 245, 0.55], [116, 104, 255, 0.68]),
        _ => ([0xFF, 0xFF, 0xFF, 1], [0x13, 0x14, 0x19, 1]),
    };

    public static Color Color(this HomeArtToken token, bool dark, ColorTheme theme)
    {
        var c = dark ? token.Rgba().Dark : token.Rgba().Light;
        var drawn = Windows.UI.Color.FromArgb((byte)Math.Round(c[3] * 255), (byte)c[0], (byte)c[1], (byte)c[2]);
        if (token is not (HomeArtToken.Acc or HomeArtToken.Kw)) return drawn;
        // Drawn round Indigo's accent (#5146F5 light, #5B4FFF dark).
        return ThemeShift.Of(drawn, Palette.Hex(dark ? 0x5B4FFFu : 0x5146F5u), theme.ToneSet(dark).Accent.Color);
    }
}

/// How a property moves between two keyframes.
public enum HomeArtTiming
{
    /// CSS's ease-in-out, cubic-bezier(.42, 0, .58, 1).
    EaseInOut,
    Linear,
    /// steps(1, end): holds each keyframe's value until the next.
    Hold,
}

/// What the design's class rules give an element. Every field is optional so rules merge in the order the design writes them, a later one winning.
public sealed record HomeArtStyle
{
    public abstract record Paint
    {
        public sealed record None : Paint;
        public sealed record Token(HomeArtToken Value) : Paint;
    }

    public Paint? Fill { get; init; }
    public Paint? Stroke { get; init; }
    public double? StrokeWidth { get; init; }
    public bool? RoundCap { get; init; }
    public bool? RoundJoin { get; init; }
    public double? Opacity { get; init; }
    /// The dash's length, out of the path's length of 100. The gap after it is longer than the path, so one dash shows at most.
    public double? Dash { get; init; }
    public double? DashOffset { get; init; }
    public Point? Translate { get; init; }
    public string? Animation { get; init; }
    public HomeArtTiming? Timing { get; init; }
    /// transform-box: fill-box with its origin at the centre, so a scale is about the element's own middle.
    public bool? FillBox { get; init; }

    public HomeArtStyle Merged(HomeArtStyle later) => new()
    {
        Fill = later.Fill ?? Fill, Stroke = later.Stroke ?? Stroke, StrokeWidth = later.StrokeWidth ?? StrokeWidth, RoundCap = later.RoundCap ?? RoundCap,
        RoundJoin = later.RoundJoin ?? RoundJoin, Opacity = later.Opacity ?? Opacity, Dash = later.Dash ?? Dash, DashOffset = later.DashOffset ?? DashOffset,
        Translate = later.Translate ?? Translate, Animation = later.Animation ?? Animation, Timing = later.Timing ?? Timing, FillBox = later.FillBox ?? FillBox,
    };

    /// What the element shows when nothing moves: its CSS base values, which the design set as each drawing's finished frame.
    public double BaseOpacity => Opacity ?? 1;
}

/// The design's class rules, hand-copied in its order.
public static class HomeArtRules
{
    private static HomeArtStyle Fill(HomeArtToken token, double? opacity = null) => new() { Fill = new HomeArtStyle.Paint.Token(token), Opacity = opacity };

    private static HomeArtStyle Line(HomeArtToken token, double width, bool cap, bool join, HomeArtStyle.Paint? fill = null) => new()
    {
        Fill = fill ?? new HomeArtStyle.Paint.None(), Stroke = new HomeArtStyle.Paint.Token(token), StrokeWidth = width, RoundCap = cap ? true : null, RoundJoin = join ? true : null,
    };

    private static HomeArtStyle Moves(string name, double? opacity = null, Point? translate = null) => new() { Opacity = opacity, Translate = translate, Animation = name };

    public static readonly List<(string Name, HomeArtStyle Style)> All = Make();

    private static List<(string, HomeArtStyle)> Make()
    {
        var rules = new List<(string, HomeArtStyle)>
        {
            ("f1", Fill(HomeArtToken.Ink1)), ("f2", Fill(HomeArtToken.Ink2)), ("f3", Fill(HomeArtToken.Ink3)), ("f4", Fill(HomeArtToken.Ink4)),
            ("s2", Line(HomeArtToken.Ink2, 1, cap: true, join: false)),
            ("s3", Line(HomeArtToken.Ink3, 1.5, cap: true, join: true)),
            ("o3", Line(HomeArtToken.Ink3, 1.5, cap: false, join: true, fill: new HomeArtStyle.Paint.Token(HomeArtToken.Panel))),
            ("o3f", Line(HomeArtToken.Ink3, 1.25, cap: false, join: true, fill: new HomeArtStyle.Paint.Token(HomeArtToken.Ink1))),
            ("ac", Fill(HomeArtToken.Acc)), ("acp", Fill(HomeArtToken.Acc, 0.86)),
            ("acs", Line(HomeArtToken.Acc, 2, cap: true, join: true)),
            ("kw", Fill(HomeArtToken.Kw)),
            ("ge", Line(HomeArtToken.Ink2, 1.5, cap: true, join: false)),
            ("pt", Fill(HomeArtToken.Ink3)), ("ha", Fill(HomeArtToken.Acc, 0.14)), ("dt", Fill(HomeArtToken.Acc)),
        };
        var comet = Line(HomeArtToken.Acc, 3, cap: true, join: true) with { Dash = 9, DashOffset = 9, Animation = "comet", Timing = HomeArtTiming.Linear };
        var trail = Line(HomeArtToken.Acc, 1.75, cap: true, join: true) with { Opacity = 0.55, Animation = "trail" };
        rules.AddRange([("comet", comet), ("trail", trail), ("tw", Moves("tw"))]);
        rules.AddRange([("tok", Moves("tok", 1)), ("car", Moves("car", 0)), ("carL", Moves("carL", 1))]);
        var wire = Line(HomeArtToken.Acc, 2, cap: true, join: false) with { Dash = 18, DashOffset = 18, Timing = HomeArtTiming.Linear };
        var wC = Moves("sdC") with { DashOffset = -40 };
        rules.AddRange([("wire", wire), ("wC", wC), ("wA1", Moves("sdA1")), ("wB1", Moves("sdB1")), ("wA2", Moves("sdA2")), ("wB2", Moves("sdB2"))]);
        rules.AddRange([("glowA", Moves("glA", 1)), ("glowB", Moves("glB", 0)), ("glowD", Moves("glD", 0))]);
        for (var i = 0; i <= 5; i++) rules.Add(($"r{i}", Moves($"sq{i}", 0.3)));
        rules.AddRange([("mv1", Moves("mv1", translate: new Point(0, 84))), ("mv3", Moves("mv3", translate: new Point(0, 70))), ("mv4", Moves("mv4", translate: new Point(0, 70)))]);
        rules.AddRange([("ptr", Moves("ptr", 0) with { Timing = HomeArtTiming.Hold }), ("spL", Moves("spL", 1)), ("spR", Moves("spR", 0)),
            ("voice", Moves("voice", translate: new Point(-16, 0)))]);
        rules.Add(("vb", Moves("vb") with { FillBox = true }));
        for (var i = 0; i <= 3; i++) rules.Add(($"L{i}", Moves($"fl{i}", 0.35)));
        rules.Add(("L4", Moves("fl4", 1)));
        rules.AddRange([("ft", Fill(HomeArtToken.Acc, 0.28)), ("fl", Fill(HomeArtToken.Acc, 0.62)), ("fr", Fill(HomeArtToken.Acc, 0.44))]);
        // Codebase's drawing: each part comes in once and stays until the loop ends, so the still frame shows them all.
        foreach (var name in new[] { "sel", "bub", "spk", "fix", "tick" }) rules.Add((name, Moves(name, 1)));
        rules.Add(("tk", Line(HomeArtToken.Panel, 2.5, cap: true, join: true)));
        return rules;
    }

    /// An element's style: every rule naming one of its classes, in the design's order.
    public static HomeArtStyle Style(IReadOnlyCollection<string> classes) =>
        All.Aggregate(new HomeArtStyle(), (style, rule) => classes.Contains(rule.Name) ? style.Merged(rule.Style) : style);
}

// Elements

/// An outline in the drawing's space: figures of straight lines and cubic curves. Arcs, rounded rectangles and ellipses come as curves.
public sealed class HomeArtOutline
{
    public sealed record Segment(Point? Control1, Point? Control2, Point End);
    public sealed record Figure(Point Start, List<Segment> Segments, bool Closed);
    public List<Figure> Figures { get; } = [];

    private Figure? Current => Figures.Count > 0 ? Figures[^1] : null;

    public void Move(Point to) => Figures.Add(new Figure(to, [], false));
    public void Line(Point to) { if (Current is null) Move(to); else Current.Segments.Add(new Segment(null, null, to)); }
    public void Curve(Point c1, Point c2, Point to) { if (Current is null) Move(to); else Current.Segments.Add(new Segment(c1, c2, to)); }
    public void Close() { if (Current is { } f) Figures[^1] = f with { Closed = true }; }

    /// The outline's bounding box (control points included, which is enough for the shapes here).
    public Rect Bounds
    {
        get
        {
            var points = Figures.SelectMany(f => new[] { f.Start }.Concat(f.Segments.SelectMany(s => new[] { s.Control1, s.Control2, (Point?)s.End }).OfType<Point>())).ToList();
            if (points.Count == 0) return new Rect();
            double x0 = points.Min(p => p.X), y0 = points.Min(p => p.Y), x1 = points.Max(p => p.X), y1 = points.Max(p => p.Y);
            return new Rect(x0, y0, x1 - x0, y1 - y0);
        }
    }

    /// The outline's length, curves measured in small straight steps: what `pathLength="100"` stands for.
    public double Length
    {
        get
        {
            double length = 0;
            foreach (var figure in Figures)
            {
                var at = figure.Start;
                foreach (var s in figure.Segments)
                {
                    if (s.Control1 is { } c1 && s.Control2 is { } c2)
                    {
                        var previous = at;
                        for (var i = 1; i <= 24; i++)
                        {
                            var t = i / 24.0;
                            var u = 1 - t;
                            var p = new Point(u * u * u * at.X + 3 * u * u * t * c1.X + 3 * u * t * t * c2.X + t * t * t * s.End.X,
                                              u * u * u * at.Y + 3 * u * u * t * c1.Y + 3 * u * t * t * c2.Y + t * t * t * s.End.Y);
                            length += Distance(previous, p);
                            previous = p;
                        }
                    }
                    else length += Distance(at, s.End);
                    at = s.End;
                }
                if (figure.Closed) length += Distance(at, figure.Start);
            }
            return length;
        }
    }

    private static double Distance(Point a, Point b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
}

/// One element of a drawing, in the drawing's own space.
public sealed record HomeArtNode
{
    public abstract record ShapeKind
    {
        public sealed record Group : ShapeKind;
        public sealed record PathData(string D) : ShapeKind;
        public sealed record RectShape(Rect Rect, double Rx, double Ry) : ShapeKind;
        public sealed record EllipseShape(Point Center, double Rx, double Ry) : ShapeKind;
    }

    public required ShapeKind Shape { get; init; }
    public required List<string> Classes { get; init; }
    /// animation-delay, in seconds. A negative one starts the motion part of the way through.
    public double Delay { get; init; }
    public List<HomeArtNode> Children { get; init; } = [];

    public HomeArtStyle Style => HomeArtRules.Style(Classes);

    /// The element's outline in the drawing's space. Null for a group.
    public HomeArtOutline? Outline => Shape switch
    {
        ShapeKind.PathData p => HomeArtPath.Parse(p.D),
        // As SVG does: a radius is at most half a side.
        ShapeKind.RectShape r => HomeArtPath.RoundedRect(r.Rect, Math.Min(r.Rx, r.Rect.Width / 2), Math.Min(r.Ry, r.Rect.Height / 2)),
        ShapeKind.EllipseShape e => HomeArtPath.Ellipse(e.Center, e.Rx, e.Ry),
        _ => null,
    };

    /// Every element under this one, this one first.
    public IEnumerable<HomeArtNode> All => new[] { this }.Concat(Children.SelectMany(c => c.All));
}

/// A drawing: its space and its elements in drawing order.
public sealed record HomeArtScene((double Width, double Height) ViewBox, List<HomeArtNode> Nodes)
{
    public IEnumerable<HomeArtNode> All => Nodes.SelectMany(n => n.All);

    private static readonly Dictionary<HomeArtKind, HomeArtScene> cache = [];

    /// Each drawing, read once per launch.
    public static HomeArtScene Of(HomeArtKind kind)
    {
        if (!cache.TryGetValue(kind, out var scene)) cache[kind] = scene = Parse(HomeArtScenes.Svg(kind));
        return scene;
    }

    /// Reads the design's SVG. It is well formed (every element is closed), so the XML reader takes it as it is.
    public static HomeArtScene Parse(string svg)
    {
        var root = XElement.Parse(svg);
        var box = (root.Attribute("viewBox")?.Value ?? "").Split(' ').Select(s => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0).ToArray();
        var viewBox = box.Length == 4 ? (box[2], box[3]) : (320.0, 150.0);
        return new HomeArtScene(viewBox, [.. root.Elements().Select(Node).OfType<HomeArtNode>()]);
    }

    private static HomeArtNode? Node(XElement element)
    {
        double N(string key) => double.TryParse(element.Attribute(key)?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0;
        double? O(string key) => double.TryParse(element.Attribute(key)?.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
        HomeArtNode.ShapeKind? shape = element.Name.LocalName switch
        {
            "g" => new HomeArtNode.ShapeKind.Group(),
            "path" => new HomeArtNode.ShapeKind.PathData(element.Attribute("d")?.Value ?? ""),
            "rect" => new HomeArtNode.ShapeKind.RectShape(new Rect(N("x"), N("y"), N("width"), N("height")), O("rx") ?? O("ry") ?? 0, O("ry") ?? O("rx") ?? 0),
            "circle" => new HomeArtNode.ShapeKind.EllipseShape(new Point(N("cx"), N("cy")), N("r"), N("r")),
            "ellipse" => new HomeArtNode.ShapeKind.EllipseShape(new Point(N("cx"), N("cy")), N("rx"), N("ry")),
            _ => null,
        };
        if (shape is null) return null;
        return new HomeArtNode
        {
            Shape = shape,
            Classes = [.. (element.Attribute("class")?.Value ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries)],
            Delay = Delay(element.Attribute("style")?.Value),
            Children = [.. element.Elements().Select(Node).OfType<HomeArtNode>()],
        };
    }

    /// "animation-delay:.48s", the only style the design writes on an element.
    private static double Delay(string? style)
    {
        const string key = "animation-delay:";
        var at = style?.IndexOf(key, StringComparison.Ordinal) ?? -1;
        if (style is null || at < 0) return 0;
        var value = style[(at + key.Length)..].Trim().TrimEnd(';', ' ', 's');
        return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0;
    }
}

// Paths

/// SVG path data: M L H V C A Z, absolute and relative.
public static class HomeArtPath
{
    public static HomeArtOutline Parse(string d)
    {
        var path = new HomeArtOutline();
        var tokens = new Tokens(d);
        Point current = default, start = default;
        var command = 'M';
        while (tokens.Next() is { } next)
        {
            if (next.Command is { } c)
            {
                command = c;
                if (c is 'Z' or 'z') { path.Close(); current = start; continue; }
            }
            else tokens.PushBack(next);
            var relative = char.IsLower(command);
            var origin = relative ? current : default;
            double Number() => tokens.Number() ?? 0;
            Point P() { var x = Number(); var y = Number(); return new Point(origin.X + x, origin.Y + y); }
            switch (char.ToUpperInvariant(command))
            {
                case 'M':
                    current = P(); start = current;
                    path.Move(current);
                    command = relative ? 'l' : 'L';     // what follows a move's first pair is a line
                    break;
                case 'L': current = P(); path.Line(current); break;
                case 'H': current = new Point((relative ? current.X : 0) + Number(), current.Y); path.Line(current); break;
                case 'V': current = new Point(current.X, (relative ? current.Y : 0) + Number()); path.Line(current); break;
                case 'C':
                    var c1 = P(); var c2 = P(); var end = P();
                    path.Curve(c1, c2, end);
                    current = end;
                    break;
                case 'A':
                    double rx = Number(), ry = Number(), rotation = Number();
                    bool large = Number() != 0, sweep = Number() != 0;
                    var to = P();
                    Arc(path, current, to, rx, ry, rotation * Math.PI / 180, large, sweep);
                    current = to;
                    break;
                default: return path;
            }
        }
        return path;
    }

    public static HomeArtOutline RoundedRect(Rect r, double rx, double ry)
    {
        var path = new HomeArtOutline();
        if (rx <= 0 || ry <= 0)
        {
            path.Move(new Point(r.X, r.Y));
            path.Line(new Point(r.X + r.Width, r.Y));
            path.Line(new Point(r.X + r.Width, r.Y + r.Height));
            path.Line(new Point(r.X, r.Y + r.Height));
            path.Close();
            return path;
        }
        double x0 = r.X, y0 = r.Y, x1 = r.X + r.Width, y1 = r.Y + r.Height;
        path.Move(new Point(x0 + rx, y0));
        path.Line(new Point(x1 - rx, y0));
        Arc(path, new Point(x1 - rx, y0), new Point(x1, y0 + ry), rx, ry, 0, false, true);
        path.Line(new Point(x1, y1 - ry));
        Arc(path, new Point(x1, y1 - ry), new Point(x1 - rx, y1), rx, ry, 0, false, true);
        path.Line(new Point(x0 + rx, y1));
        Arc(path, new Point(x0 + rx, y1), new Point(x0, y1 - ry), rx, ry, 0, false, true);
        path.Line(new Point(x0, y0 + ry));
        Arc(path, new Point(x0, y0 + ry), new Point(x0 + rx, y0), rx, ry, 0, false, true);
        path.Close();
        return path;
    }

    public static HomeArtOutline Ellipse(Point c, double rx, double ry)
    {
        var path = new HomeArtOutline();
        path.Move(new Point(c.X + rx, c.Y));
        Arc(path, new Point(c.X + rx, c.Y), new Point(c.X - rx, c.Y), rx, ry, 0, false, true);
        Arc(path, new Point(c.X - rx, c.Y), new Point(c.X + rx, c.Y), rx, ry, 0, false, true);
        path.Close();
        return path;
    }

    /// An SVG arc, from its end points to its centre (SVG 1.1, F.6.5), then as Bézier quarters.
    public static void Arc(HomeArtOutline path, Point p0, Point p1, double rx, double ry, double phi, bool large, bool sweep)
    {
        rx = Math.Abs(rx); ry = Math.Abs(ry);
        if (rx <= 0 || ry <= 0 || p0 == p1) { path.Line(p1); return; }
        double cosPhi = Math.Cos(phi), sinPhi = Math.Sin(phi);
        double dx = (p0.X - p1.X) / 2, dy = (p0.Y - p1.Y) / 2;
        double x1 = cosPhi * dx + sinPhi * dy, y1 = -sinPhi * dx + cosPhi * dy;
        var lambda = x1 * x1 / (rx * rx) + y1 * y1 / (ry * ry);
        if (lambda > 1) { rx *= Math.Sqrt(lambda); ry *= Math.Sqrt(lambda); }
        var num = rx * rx * ry * ry - rx * rx * y1 * y1 - ry * ry * x1 * x1;
        var den = rx * rx * y1 * y1 + ry * ry * x1 * x1;
        var factor = Math.Sqrt(Math.Max(0, num / den));
        if (large == sweep) factor = -factor;
        double cx1 = factor * rx * y1 / ry, cy1 = -factor * ry * x1 / rx;
        var center = new Point(cosPhi * cx1 - sinPhi * cy1 + (p0.X + p1.X) / 2, sinPhi * cx1 + cosPhi * cy1 + (p0.Y + p1.Y) / 2);
        static double Angle(double ux, double uy, double vx, double vy) => Math.Atan2(ux * vy - uy * vx, ux * vx + uy * vy);
        var theta1 = Angle(1, 0, (x1 - cx1) / rx, (y1 - cy1) / ry);
        var delta = Angle((x1 - cx1) / rx, (y1 - cy1) / ry, (-x1 - cx1) / rx, (-y1 - cy1) / ry);
        if (!sweep && delta > 0) delta -= 2 * Math.PI; else if (sweep && delta < 0) delta += 2 * Math.PI;
        var pieces = Math.Max(1, (int)Math.Ceiling(Math.Abs(delta) / (Math.PI / 2) - 1e-9));
        var step = delta / pieces;
        var k = 4.0 / 3.0 * Math.Tan(step / 4);
        Point On(double t) { double x = rx * Math.Cos(t), y = ry * Math.Sin(t); return new Point(center.X + cosPhi * x - sinPhi * y, center.Y + sinPhi * x + cosPhi * y); }
        Point Tangent(double t) { double x = -rx * Math.Sin(t), y = ry * Math.Cos(t); return new Point(cosPhi * x - sinPhi * y, sinPhi * x + cosPhi * y); }
        var at = theta1;
        for (var i = 0; i < pieces; i++)
        {
            var a = On(at);
            var b = i == pieces - 1 ? p1 : On(at + step);
            var ta = Tangent(at);
            var tb = Tangent(at + step);
            path.Curve(new Point(a.X + k * ta.X, a.Y + k * ta.Y), new Point(b.X - k * tb.X, b.Y - k * tb.Y), b);
            at += step;
        }
    }

    private sealed class Tokens(string text)
    {
        public sealed record Token(char? Command, double Value);
        private int index;
        private Token? held;

        public void PushBack(Token token) => held = token;

        public double? Number()
        {
            if (Next() is not { } token) return null;
            if (token.Command is null) return token.Value;
            held = token;
            return null;
        }

        public Token? Next()
        {
            if (held is { } h) { held = null; return h; }
            while (index < text.Length && (text[index] == ' ' || text[index] == ',' || text[index] == '\n' || text[index] == '\r')) index++;
            if (index >= text.Length) return null;
            var c = text[index];
            if (char.IsLetter(c) && c != 'e' && c != 'E') { index++; return new Token(c, 0); }
            var start = index;
            var seenDot = false;
            if (c is '-' or '+') index++;
            while (index < text.Length)
            {
                var d = text[index];
                if (char.IsAsciiDigit(d)) { index++; continue; }
                if (d == '.' && !seenDot) { seenDot = true; index++; continue; }
                if (d is 'e' or 'E')
                {
                    index++;
                    if (index < text.Length && text[index] is '-' or '+') index++;
                    continue;
                }
                break;
            }
            return new Token(null, double.TryParse(text.AsSpan(start, index - start), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0);
        }
    }
}

// Motion

/// What a motion moves. A transform is read as its three parts, which is exact here: each motion changes one of them.
public enum HomeArtProperty { Opacity, TranslateX, TranslateY, ScaleY, DashOffset }

/// One motion: for each property it names, its keyframes in order. A property's keyframes are only those that name it, as in CSS.
public sealed record HomeArtMotion(string Name, Dictionary<HomeArtProperty, List<(double Time, double Value)>> Tracks)
{
    public const double Duration = 8;

    private static Dictionary<string, HomeArtMotion>? all;

    /// Every motion, read once per launch.
    public static Dictionary<string, HomeArtMotion> All => all ??= Parse(HomeArtScenes.Keyframes);

    /// The keyframes the design writes: selectors of percentages, and opacity, transform (none, translateX, translateY, scaleY) and
    /// stroke-dashoffset.
    public static Dictionary<string, HomeArtMotion> Parse(string css)
    {
        var motions = new Dictionary<string, HomeArtMotion>();
        var rest = css;
        int at;
        while ((at = rest.IndexOf("@keyframes ", StringComparison.Ordinal)) >= 0)
        {
            rest = rest[(at + 11)..];
            var open = rest.IndexOf('{');
            if (open < 0) break;
            var name = rest[..open].Trim();
            rest = rest[(open + 1)..];
            var tracks = new Dictionary<HomeArtProperty, List<(double, double)>>();
            while (rest.TrimStart() is { Length: > 0 } trimmed && trimmed[0] != '}')
            {
                int blockOpen = rest.IndexOf('{'), blockClose = rest.IndexOf('}');
                if (blockOpen < 0 || blockClose < 0) break;
                var times = rest[..blockOpen].Split(',').Select(t => t.Trim().TrimEnd('%'))
                    .Select(t => double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v / 100 : (double?)null).OfType<double>().ToList();
                foreach (var declaration in rest[(blockOpen + 1)..blockClose].Split(';'))
                {
                    var parts = declaration.Split(':', 2).Select(p => p.Trim()).ToArray();
                    if (parts.Length != 2) continue;
                    foreach (var (property, value) in Values(parts[0], parts[1]))
                    {
                        if (!tracks.TryGetValue(property, out var keys)) tracks[property] = keys = [];
                        foreach (var time in times) keys.Add((time, value));
                    }
                }
                rest = rest[(blockClose + 1)..];
            }
            var close = rest.IndexOf('}');
            if (close >= 0) rest = rest[(close + 1)..];
            foreach (var keys in tracks.Values) keys.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            motions[name] = new HomeArtMotion(name, tracks);
        }
        return motions;
    }

    private static List<(HomeArtProperty, double)> Values(string property, string value)
    {
        static double? D(string s) => double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : null;
        switch (property)
        {
            case "opacity": return D(value) is { } o ? [(HomeArtProperty.Opacity, o)] : [];
            case "stroke-dashoffset": return D(value) is { } d ? [(HomeArtProperty.DashOffset, d)] : [];
            case "transform":
                double x = 0, y = 0, sy = 1;
                double? Argument(string prefix) => value.StartsWith(prefix + "(", StringComparison.Ordinal)
                    ? D(value[(prefix.Length + 1)..].Replace("px", "").Replace(")", "")) : null;
                if (Argument("translateX") is { } ax) x = ax;
                else if (Argument("translateY") is { } ay) y = ay;
                else if (Argument("scaleY") is { } asy) sy = asy;
                return [(HomeArtProperty.TranslateX, x), (HomeArtProperty.TranslateY, y), (HomeArtProperty.ScaleY, sy)];
            default: return [];
        }
    }

    /// A property's keyframes with its base value at 0% and 100% where the design leaves them out, as CSS does.
    public List<(double Time, double Value)> Keys(HomeArtProperty property, double baseValue)
    {
        if (!Tracks.TryGetValue(property, out var found) || found.Count == 0) return [];
        var keys = new List<(double Time, double Value)>(found);
        if (keys[0].Time > 0) keys.Insert(0, (0, baseValue));
        if (keys[^1].Time < 1) keys.Add((1, baseValue));
        return keys;
    }

    /// The value at `time` seconds after the drawings started, for an element with `delay`: before a positive delay the first keyframe
    /// holds (fill-mode both), and a negative one starts the motion part of the way through.
    public static double Value(List<(double Time, double Value)> keys, HomeArtTiming timing, double time, double delay)
    {
        if (keys.Count == 0) return 0;
        var local = time - delay;
        if (local < 0) return keys[0].Value;
        var phase = local % Duration / Duration;
        var upper = keys.FindIndex(k => k.Time > phase);
        if (upper < 0) return keys[^1].Value;
        if (upper == 0) return keys[0].Value;
        var (a, b) = (keys[upper - 1], keys[upper]);
        var progress = (phase - a.Time) / (b.Time - a.Time);
        return a.Value + (b.Value - a.Value) * Eased(progress, timing);
    }

    public static double Eased(double progress, HomeArtTiming timing) => timing switch
    {
        HomeArtTiming.Linear => progress,
        HomeArtTiming.Hold => 0,
        _ => CubicBezier(progress, 0.42, 0, 0.58, 1),
    };

    /// CSS's cubic-bezier: the curve's y where its x is `x`.
    public static double CubicBezier(double x, double x1, double y1, double x2, double y2)
    {
        static double Coordinate(double t, double p1, double p2) => 3 * (1 - t) * (1 - t) * t * p1 + 3 * (1 - t) * t * t * p2 + t * t * t;
        double low = 0, high = 1, t = x;
        for (var i = 0; i < 40; i++)
        {
            var value = Coordinate(t, x1, x2);
            if (Math.Abs(value - x) < 1e-7) break;
            if (value < x) low = t; else high = t;
            t = (low + high) / 2;
        }
        return Coordinate(t, y1, y2);
    }
}

/// What an element shows at a moment, from its style and its motion.
public sealed record HomeArtFrame(double Opacity, Point Translate, double ScaleY, double? DashOffset)
{
    /// The finished frame: every base value.
    public static HomeArtFrame Still(HomeArtStyle style) => new(style.BaseOpacity, style.Translate ?? default, 1, style.Dash is null ? null : style.DashOffset ?? 0);

    /// The frame at `time` seconds after the drawings started.
    public static HomeArtFrame At(double time, HomeArtNode node)
    {
        var style = node.Style;
        var frame = Still(style);
        if (style.Animation is not { } name || !HomeArtMotion.All.TryGetValue(name, out var motion)) return frame;
        var timing = style.Timing ?? HomeArtTiming.EaseInOut;
        double? V(HomeArtProperty property, double baseValue)
        {
            var keys = motion.Keys(property, baseValue);
            return keys.Count == 0 ? null : HomeArtMotion.Value(keys, timing, time, node.Delay);
        }
        return frame with
        {
            Opacity = V(HomeArtProperty.Opacity, frame.Opacity) ?? frame.Opacity,
            Translate = new Point(V(HomeArtProperty.TranslateX, frame.Translate.X) ?? frame.Translate.X, V(HomeArtProperty.TranslateY, frame.Translate.Y) ?? frame.Translate.Y),
            ScaleY = V(HomeArtProperty.ScaleY, 1) ?? 1,
            DashOffset = style.Dash is null ? null : V(HomeArtProperty.DashOffset, style.DashOffset ?? 0) ?? frame.DashOffset,
        };
    }
}
