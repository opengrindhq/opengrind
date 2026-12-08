namespace OpenGrind.Core;

/// How a value of a signature type is read, sized and cut when it is shown to a model: the code side of the shared type table,
/// `formats/types.json`. The names and size kinds are that table's; a type it doesn't list falls back to plain text, as the
/// table's `unknown` row says.
///
/// Mirrored by hand, not read from the file at run time: the table is new and still being edited. Two places differ on purpose
/// for now: `Hidden` types are shown here as their stored state (the table says a board never shows them, but the second
/// interviewer and the report need the failing input), and a `list<list<T>>` is a list of lists, never a grid, because the table
/// keeps `grid<T>` for a type that says so and the catalog has none yet. Lengths count characters, as Swift's do.
public abstract record ValueShape
{
    private ValueShape() { }

    /// int, long, double, bool, char: size `one`.
    public sealed record Scalar(string Name) : ValueShape;
    /// string: size `characters`.
    public sealed record Text : ValueShape;
    /// list<T>: size `items`.
    public sealed record List(ValueShape Value) : ValueShape;
    /// A structure of linked objects (tree<T>, linked<T>, graph, narytree …): size `nodes`.
    public sealed record Nodes(string Name, Reading Stored) : ValueShape;
    /// State behind an object the question provides (mountain, reader …): its row name and class.
    public sealed record Hidden(string Name, string ClassName) : ValueShape;
    /// void: size `none`.
    public sealed record None : ValueShape;
    /// A SQL test's expected or returned table, `{columns, rows}`: size `rows`.
    public sealed record Answer : ValueShape;
    /// Not in the table: shown as its stored JSON, cut by characters.
    public sealed record Plain(string Name) : ValueShape;

    /// The table's `stored` readings that this side reads (raw values `level-order`, `in-order`, `records`, `nested`).
    public enum Reading { LevelOrder, InOrder, Records, Nested }

    /// The table's size kinds.
    public enum SizeType { One, Characters, Items, Nodes, Rows, Calls, None }

    /// Swift's `ValueShape(type)`.
    public static ValueShape Of(ValueType type) => type switch
    {
        ValueType.Int or ValueType.Long or ValueType.Double or ValueType.Bool or ValueType.Char => new Scalar(type.Description),
        ValueType.String => new Text(),
        ValueType.Void => new None(),
        ValueType.List l => new List(Of(l.Value)),
        ValueType.ListNode => new Nodes("linked<T>", Reading.InOrder),
        ValueType.TreeNode => new Nodes("tree<T>", Reading.LevelOrder),
        ValueType.Kind k => k.Value switch
        {
            ValueType.KindType.Graph or ValueType.KindType.Narytree or ValueType.KindType.Randomlist or ValueType.KindType.Multilevel
                or ValueType.KindType.Employee => new Nodes(RawEnum.Of(k.Value), Reading.Records),
            ValueType.KindType.Nexttree or ValueType.KindType.Treelist => new Nodes(RawEnum.Of(k.Value), Reading.LevelOrder),
            ValueType.KindType.Dlist => new Nodes(RawEnum.Of(k.Value), Reading.InOrder),
            ValueType.KindType.Quadtree or ValueType.KindType.Nested => new Nodes(RawEnum.Of(k.Value), Reading.Nested),
            _ => new Hidden(RawEnum.Of(k.Value), ClassName: k.Value.ClassName),
        },
        _ => throw new ArgumentOutOfRangeException(nameof(type)),
    };

    /// The type's row name in `formats/types.json`.
    public string TypeName => this switch
    {
        Scalar s => s.Name,
        Text => "string",
        List => "list<T>",
        Nodes n => n.Name,
        Hidden h => h.Name,
        None => "void",
        Answer => "answer",
        Plain p => p.Name,
        _ => throw new InvalidOperationException(),
    };

    public SizeType Size => this switch
    {
        Scalar => SizeType.One,
        Text => SizeType.Characters,
        List => SizeType.Items,
        Nodes => SizeType.Nodes,
        Hidden or Plain => SizeType.Characters,
        None => SizeType.None,
        Answer => SizeType.Rows,
        _ => throw new InvalidOperationException(),
    };

    /// How big a value is, to find the smallest failing input: what the table's size counts, and for a list of lists or objects
    /// its inner values too, so a short list of long lists is not taken for a small input.
    public int Measure(JSONValue value)
    {
        switch (this)
        {
            case Scalar: return 1;
            case Text: return value.StringValue is { } s ? Characters.Count(s) : Leaves(value);
            case List list:
                if (value.ArrayValue is not { } items) return Leaves(value);
                if (list.Value is Scalar) return items.Count;
                return items.Count + items.Sum(list.Value.Measure);
            case Nodes nodes:
                if (value.ArrayValue is not { } stored) return value is JSONValue.Null ? 0 : 1;
                return nodes.Stored switch
                {
                    Reading.Nested => Leaves(value),
                    _ => stored.Count(v => v is not JSONValue.Null),
                };
            case Hidden or Plain: return Leaves(value);
            case None: return 0;
            case Answer: return value.ObjectValue?.GetValueOrDefault("rows")?.ArrayValue?.Count ?? Leaves(value);
            default: throw new InvalidOperationException();
        }
    }

    /// The scalar values in a JSON value.
    internal static int Leaves(JSONValue value) => value switch
    {
        JSONValue.Array a => a.Value.Sum(Leaves),
        JSONValue.Object o => o.Value.Values.Sum(Leaves),
        JSONValue.Null => 0,
        _ => 1,
    };

    /// The value as text within `budget` characters. A small value shows every scalar; a large one says how big it is and shows
    /// its start (and a list its end), as the table's cut rules say. Every item shown inside a large value gets a share of the
    /// budget, and the whole is held to the budget at the end, so one huge item can't blow it. A number or a truth value is
    /// never cut: a shortened number reads as a different, valid one.
    public string Render(JSONValue value, int budget)
    {
        budget = Math.Max(1, budget);
        if (IsAtom(value)) return value.CompactText;
        var shown = this is Text ? value.CompactText : Spaced(value);
        if (Characters.Count(shown) <= budget) return shown;
        return Fit(CutForm(value, budget), budget);
    }

    /// The shortened form of a value too big for its budget, before the final fit.
    private string CutForm(JSONValue value, int budget)
    {
        var whole = value.CompactText;
        switch (this)
        {
            case Scalar or None: return Cut(whole, budget);
            case Text:
            {
                if (value.StringValue is not { } s) return Cut(whole, budget);
                var lines = s.Split('\n');
                var count = Characters.Count(s);
                if (lines.Length > 1)
                {
                    var head = $"{lines.Length} lines, {count} characters: ";
                    return head + Cut(new JSONValue.String(string.Join("\n", lines.Take(3))).CompactText,
                        Math.Max(20, budget - Characters.Count(head)));
                }
                return $"{count} characters: " + Cut(whole, Math.Max(20, budget - 20));
            }
            case List list:
            {
                if (value.ArrayValue is not { } items) return Cut(whole, budget);
                var head = $"{items.Count} items";
                if (list.Value is List)
                {
                    var lengths = items.Select(i => i.ArrayValue?.Count).OfType<int>().ToList();
                    if (lengths.Count == items.Count)
                    {
                        head = lengths.Distinct().Count() == 1
                            ? $"{items.Count} lists, each of {lengths.FirstOrDefault()} values"
                            : $"{items.Count} lists, {lengths.Sum()} values in all";
                    }
                }
                head += ": ";
                var inner = list.Value;
                return head + Ends(items, Math.Max(30, budget - Characters.Count(head)), v => inner.Render(v, Math.Max(24, budget / 6)));
            }
            case Nodes nodes:
            {
                if (value.ArrayValue is not { } items) return Cut(whole, budget);
                var count = Measure(value);
                var head = $"{Noun(nodes.Name)} of {count} nodes";
                if (nodes.Stored == Reading.LevelOrder) head += $", depth {Depth(items)}";
                if (nodes.Stored == Reading.Records)
                {
                    var links = items.Sum(item => item.ArrayValue?.Skip(1)
                        .Sum(link => link.ArrayValue?.Count ?? (link is JSONValue.Null ? 0 : 1)) ?? 0);
                    head += $", {links} links";
                }
                head += ", stored in order: ";
                return head + Ends(items, Math.Max(30, budget - Characters.Count(head)), v => Brief(v, Math.Max(24, budget / 6)));
            }
            case Hidden hidden:
            {
                var head = $"{hidden.ClassName} over ";
                return head + Cut(whole, Math.Max(20, budget - Characters.Count(head)));
            }
            case Answer:
            {
                if (value.ObjectValue is not { } o || o.GetValueOrDefault("rows")?.ArrayValue is not { } rows) return Cut(whole, budget);
                var columns = string.Join(", ", (o.GetValueOrDefault("columns")?.ArrayValue ?? []).Select(c => c.StringValue).OfType<string>());
                var head = $"columns {columns}; {rows.Count} rows: ";
                return head + Ends(rows, Math.Max(30, budget - Characters.Count(head)), v => Brief(v, Math.Max(24, budget / 4)));
            }
            case Plain:
                return Cut(whole, budget);
            default:
                throw new InvalidOperationException();
        }
    }

    // MARK: - Pieces

    /// The first items and the last within the budget, with how many are left out between them.
    internal static string Ends(List<JSONValue> items, int budget, Func<JSONValue, string> show)
    {
        var front = new List<string>();
        var back = new List<string>();
        var used = 4;
        int i = 0, j = items.Count - 1;
        while (i <= j)
        {
            var s = show(items[i]);
            var sCount = Characters.Count(s);
            if (!(used + sCount + 2 <= budget * 2 / 3 || front.Count == 0)) break;
            front.Add(s); used += sCount + 2; i += 1;
            if (i <= j)
            {
                var t = show(items[j]);
                var tCount = Characters.Count(t);
                if (!(used + tCount + 2 <= budget - 20)) break;
                back.Insert(0, t); used += tCount + 2; j -= 1;
            }
        }
        var left = j - i + 1;
        var middle = left > 0 ? new List<string> { $"… {left} more …" } : [];
        return "[" + string.Join(", ", front.Concat(middle).Concat(back)) + "]";
    }

    internal static string Cut(string text, int budget) =>
        Characters.Count(text) <= budget ? text : Characters.Prefix(text, Math.Max(0, budget - 1)) + "…";

    /// The final hold to the budget, marked where it cuts.
    internal static string Fit(string text, int budget) => Cut(text, Math.Max(1, budget));

    /// A number, a truth value or null: shown whole, never cut.
    internal static bool IsAtom(JSONValue value) => value is JSONValue.Int or JSONValue.Double or JSONValue.Bool or JSONValue.Null;

    /// Any stored value with no type to read it by (an item of a record, a nested item, a row), within a budget: whole if it
    /// fits, else a list's ends, each item with a share of the budget.
    internal static string Brief(JSONValue value, int budget)
    {
        budget = Math.Max(1, budget);
        if (IsAtom(value)) return value.CompactText;
        var whole = Spaced(value);
        if (Characters.Count(whole) <= budget) return whole;
        if (value.ArrayValue is not { } items) return Cut(whole, budget);
        var head = $"{items.Count} items: ";
        var inner = budget;
        return Fit(head + Ends(items, Math.Max(12, budget - Characters.Count(head)), v => Brief(v, Math.Max(8, inner / 4))), budget);
    }

    /// Compact JSON with a space after each comma, as a person writes a list.
    internal static string Spaced(JSONValue value) => value switch
    {
        JSONValue.Array a => "[" + string.Join(", ", a.Value.Select(Spaced)) + "]",
        _ => value.CompactText,
    };

    internal static string Noun(string typeName) => typeName switch
    {
        "tree<T>" => "a tree",
        "linked<T>" => "a linked list",
        _ => $"a {typeName}",
    };

    /// The depth of a tree stored in level order with nulls for missing children.
    internal static int Depth(List<JSONValue> items)
    {
        if (items.Count == 0 || items[0] is JSONValue.Null) return 0;
        var depth = 1;
        var level = 1;  // real nodes on this level
        var i = 1;
        while (i < items.Count)
        {
            var slots = level * 2;
            var real = items.Skip(i).Take(Math.Min(items.Count, i + slots) - i).Count(v => v is not JSONValue.Null);
            i += slots;
            if (real == 0) break;
            depth += 1;
            level = real;
        }
        return depth;
    }
}
