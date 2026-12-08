using System.Runtime.CompilerServices;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// A failing test's values are written and sized by their type from the signature, within a budget; a call sequence shows the
/// first call whose result differs.
public class CaseTextTests
{
    static ProblemDossier Dossier((string, ValueType)[] @params, ValueType? returns = null)
    {
        var d = Fixtures.Dossier;
        d.Signature = new Signature.Function(new FunctionSignature("f", @params.Select(p => new Param(p.Item1, p.Item2)).ToList(), returns ?? new ValueType.Int()));
        return d;
    }

    static CaseResult Failing(List<JSONValue> args, JSONValue? expected = null, JSONValue? actual = null, string id = "t", bool noActual = false) =>
        new(id, passed: false, visible: false, args: args, expected: expected ?? 1, actual: noActual ? null : actual ?? 2,
            outcome: CaseResult.OutcomeType.Wrong);

    static JSONValue Ints(int n) => new JSONValue.Array(Enumerable.Range(0, n).Select(i => (JSONValue)i).ToList());
    static JSONValue L(params JSONValue[] items) => new JSONValue.Array(items.ToList());
    static readonly ValueType Int = new ValueType.Int();
    static ValueType ListOf(ValueType t) => new ValueType.List(t);

    [Fact]
    public void SmallIsWhole()
    {
        var r = new CaseText(Dossier([("nums", ListOf(Int)), ("k", Int)])).Render(Failing([L(3, 1, 2), 2]));
        Assert.Equal("nums = [3, 1, 2], k = 2", r.Input);
        Assert.True(r.Expected == "1" && r.Got == "2" && r.Size == 4);
    }

    [Fact]
    public void LargeIsCut()
    {
        var text = new CaseText(Dossier([("nums", ListOf(Int))]));
        var r = text.Render(Failing([Ints(50_000)], id: "huge"));
        Assert.StartsWith("nums = 50000 items: [0, 1, 2", r.Input);
        Assert.True(r.Input.Contains("more …") && r.Input.Contains("49999]"));
        Assert.EndsWith("(full input: test huge)", r.Input);
        Assert.True(r.Input.Length <= CaseText.InputBudget + 40);
        var lists = new CaseText(Dossier([("nums", ListOf(Int))], returns: ListOf(Int)));
        var big = lists.Render(Failing([1], expected: Ints(9_000), actual: Ints(8_000)));
        Assert.True(big.Expected.Length <= CaseText.ValueBudget + 20 && big.Got.Length <= CaseText.ValueBudget + 20);
        Assert.StartsWith("9000 items:", big.Expected);
    }

    [Fact]
    public void SizeGrows()
    {
        var text = new CaseText(Dossier([("nums", ListOf(Int))]));
        var sizes = new[] { 1, 10, 100, 1_000 }.Select(n => text.Render(Failing([Ints(n)])).Size).ToArray();
        Assert.Equal([1, 10, 100, 1_000], sizes);
        // A short list of long lists is not small.
        var lists = new CaseText(Dossier([("rows", ListOf(ListOf(Int)))]));
        Assert.True(lists.Render(Failing([L(Ints(500), Ints(500))])).Size > lists.Render(Failing([L(L(1), L(2), L(3))])).Size);
    }

    [Fact]
    public void ListsOfLists()
    {
        var text = new CaseText(Dossier([("pairs", ListOf(ListOf(Int)))]));
        var pairs = new JSONValue.Array(Enumerable.Range(0, 400).Select(i => L(i, i + 1)).ToList());
        var rect = text.Render(Failing([pairs])).Input;
        Assert.StartsWith("pairs = 400 lists, each of 2 values: [[0, 1], [1, 2]", rect);
        var ragged = new JSONValue.Array(Enumerable.Range(0, 300).Select(i => Ints(i % 4 + 1)).ToList());
        Assert.StartsWith("pairs = 300 lists, 750 values in all: ", text.Render(Failing([ragged])).Input);
        foreach (var input in new[] { rect, text.Render(Failing([ragged])).Input })
            Assert.True(!input.ToLowerInvariant().Contains("grid") && !input.Contains('×'));
    }

    [Fact]
    public void Structures()
    {
        var tree = new CaseText(Dossier([("root", new ValueType.TreeNode())]));
        var small = L(4, 2, 7, 1, 3, JSONValue.NullValue, 9);
        Assert.Equal("root = [4, 2, 7, 1, 3, null, 9]", tree.Render(Failing([small])).Input);
        Assert.Equal(6, tree.Render(Failing([small])).Size);  // nodes, not nulls
        var cut = tree.Render(Failing([Ints(200)])).Input;
        Assert.StartsWith("root = a tree of 200 nodes, depth 8, stored in order: [0, 1", cut);

        var list = new CaseText(Dossier([("head", new ValueType.ListNode())]));
        Assert.StartsWith("head = a linked list of 1000 nodes", list.Render(Failing([Ints(1_000)])).Input);

        var graph = new CaseText(Dossier([("node", new ValueType.Kind(ValueType.KindType.Graph))]));
        var records = new JSONValue.Array(Enumerable.Range(0, 200).Select(i => L(i, L((i + 1) % 200))).ToList());
        Assert.StartsWith("node = a graph of 200 nodes, 200 links", graph.Render(Failing([records])).Input);
    }

    [Fact]
    public void SqlTables()
    {
        var d = Fixtures.SqlDossier;
        d.Tests = [];
        var text = new CaseText(d);
        var rows = new JSONValue.Array(Enumerable.Range(0, 50).Select(i => L(i, $"name {i}")).ToList());
        JSONValue expected = new Dictionary<string, JSONValue> { ["columns"] = L("id", "name"), ["rows"] = rows };
        JSONValue small = new Dictionary<string, JSONValue> { ["columns"] = L("id", "name"), ["rows"] = L(L(1, "a")) };
        JSONValue dataset = string.Join("\n", Enumerable.Range(0, 40).Select(i => $"INSERT INTO t VALUES ({i});"));
        var r = text.Render(Failing([dataset], expected: expected, actual: small));
        Assert.StartsWith("dataset = 40 lines, ", r.Input);
        Assert.StartsWith("columns id, name; 50 rows: [[0, \"name 0\"], [1, \"name 1\"]", r.Expected);
        Assert.True(r.Expected.Contains("more …") && r.Expected.EndsWith("[49, \"name 49\"]]"));
        Assert.Equal("{\"columns\":[\"id\",\"name\"],\"rows\":[[1,\"a\"]]}", r.Got);
    }

    static readonly DesignSignature Shelf = new(
        "Shelf", [new Param("size", Int)],
        [new DesignSignature.Method("put", [new Param("book", Int)], new ValueType.Bool()),
         new DesignSignature.Method("take", [], Int)]);

    static List<JSONValue> Calls(int n)
    {
        var ops = new List<JSONValue> { "Shelf" }.Concat(Enumerable.Range(1, n - 1).Select(i => (JSONValue)(i % 2 == 1 ? "put" : "take"))).ToList();
        var args = new List<JSONValue> { L(3) }.Concat(Enumerable.Range(1, n - 1).Select(i => i % 2 == 1 ? L(i) : L())).ToList();
        return [new JSONValue.Array(ops), new JSONValue.Array(args)];
    }

    [Fact]
    public void CallSequence()
    {
        var d = Fixtures.Dossier;
        d.Signature = new Signature.Design(Shelf);
        var text = new CaseText(d);
        var expected = L(JSONValue.NullValue, true, 1, true, 3, true);
        var actual = L(JSONValue.NullValue, true, 1, true, 4, true);
        var r = text.Render(Failing(Calls(6), expected: expected, actual: actual));
        Assert.StartsWith("6 calls; call 5: take(), after Shelf(3), put(1), take(), put(3)", r.Input);
        Assert.True(r.Expected == "3" && r.Got == "4" && r.Size == 5);

        // Stopped early: the step where its results end, with the error.
        var early = Failing(Calls(6), expected: expected, actual: L(JSONValue.NullValue, true));
        early.Error = "IndexError";
        var e = text.Render(early);
        Assert.True(e.Input.StartsWith("6 calls; call 3: take()") && e.Got == "no result: IndexError" && e.Size == 3);

        // No result at all.
        var none = Failing(Calls(6), expected: expected, noActual: true);
        none.Error = "Timed out";
        var n = text.Render(none);
        Assert.True(n.Input.StartsWith("6 calls; stopped before any result: Timed out. First call: Shelf(3)") && n.Size == 6);

        // Nothing differs (a compare that isn't exact): the last call.
        var same = text.Render(Failing(Calls(6), expected: expected, actual: expected));
        Assert.True(same.Input.StartsWith("6 calls; call 6: put(5)") && same.Size == 6);

        // A long sequence stays in budget and names its test.
        var longExpected = new JSONValue.Array([JSONValue.NullValue, .. Enumerable.Repeat((JSONValue)1, 2_999)]);
        var longActual = new JSONValue.Array([JSONValue.NullValue, .. Enumerable.Repeat((JSONValue)1, 2_000), 2]);
        var @long = text.Render(Failing(Calls(3_000), expected: longExpected, actual: longActual, id: "ops"));
        Assert.True(@long.Size == 2_002 && @long.Input.Length <= CaseText.InputBudget + 80 && @long.Input.EndsWith("(full input: test ops)"));
    }

    static readonly List<ValueType> EveryType = MakeEveryType();

    static List<ValueType> MakeEveryType()
    {
        var @base = new List<ValueType>
        {
            new ValueType.Int(), new ValueType.Long(), new ValueType.Double(), new ValueType.Bool(), new ValueType.String(),
            new ValueType.Char(), new ValueType.Void(), new ValueType.ListNode(), new ValueType.TreeNode(),
        };
        @base.AddRange(Enum.GetValues<ValueType.KindType>().Select(k => new ValueType.Kind(k)));
        return [.. @base, .. @base.Select(ListOf), ListOf(ListOf(Int)), ListOf(ListOf(new ValueType.String()))];
    }

    [Fact]
    public void EveryTypeHasARow()
    {
        foreach (var type in EveryType)
        {
            var shape = ValueShape.Of(type);
            Assert.False(shape is ValueShape.Plain, $"{type} falls back to plain");
            var big = new JSONValue.Array(Enumerable.Range(0, 3_000).Select(i => L(i, L(i + 1))).ToList());
            Assert.True(shape.Render(big, 160).Length <= 160, $"{type}");
            Assert.True(shape.Measure(big) >= 0);
        }
    }

    /// Values that test every way a budget can be broken: one huge item, a huge nested item, a wide row, a mid-sized list just
    /// under the budget in compact form, long text, deep nesting.
    static List<JSONValue> HardValues(int budget)
    {
        var star = new JSONValue.Array([L(1, new JSONValue.Array(Enumerable.Range(2, 2999).Select(i => (JSONValue)i).ToList())),
            .. Enumerable.Range(2, 39).Select(i => L(i, L(1)))]);
        var nested = L(Ints(3_000), 1, L(2, L(3, Ints(2_000))));
        JSONValue wideRow = new Dictionary<string, JSONValue> { ["columns"] = L("a"), ["rows"] = L(L(new string('w', 5_000))) };
        // Compact form just under the budget: the spaced form is about half as long again.
        var justUnder = new JSONValue.Array(Enumerable.Range(0, Math.Max(0, budget / 2 - 1)).Select(i => (JSONValue)(i % 10)).ToList());
        JSONValue deep = 1;
        for (var k = 0; k < 30; k++) deep = L(deep, deep.Equals((JSONValue)1) ? 2 : 3);
        return [star, nested, wideRow, justUnder, deep, string.Concat(Enumerable.Repeat("x ", 3_000)), Ints(9_999)];
    }

    [Fact]
    public void BudgetsHold()
    {
        var shapes = EveryType.Select(ValueShape.Of).Concat([new ValueShape.Answer(), new ValueShape.Plain("unknown")]).ToList();
        foreach (var budget in new[] { 1, 8, 24, 40, 160, 400 })
        {
            foreach (var value in HardValues(budget))
            {
                foreach (var shape in shapes)
                {
                    var shown = shape.Render(value, budget);
                    Assert.True(shown.Length <= budget, $"{shape} at {budget}: {shown.Length}");
                }
            }
        }
        // A list just under the budget in compact form, as an answer and as an input.
        var text = new CaseText(Dossier([("nums", ListOf(Int))], returns: ListOf(Int)));
        var answer = new JSONValue.Array(Enumerable.Range(0, 50).Select(i => (JSONValue)(10 + i)).ToList());
        Assert.True(answer.CompactText.Length <= CaseText.ValueBudget);
        var r = text.Render(Failing([new JSONValue.Array(Enumerable.Range(0, 190).Select(i => (JSONValue)(i % 10)).ToList())], expected: answer, actual: answer));
        Assert.True(r.Expected.Length <= CaseText.ValueBudget && r.Got.Length <= CaseText.ValueBudget, $"{r.Expected.Length}");
        Assert.True(r.Input.Length <= CaseText.InputBudget + " (full input: test t)".Length, $"{r.Input.Length}");
        // A graph with one node joined to every other, and a long parameter name with many arguments.
        var graph = new CaseText(Dossier([("node", new ValueType.Kind(ValueType.KindType.Graph))], returns: new ValueType.Kind(ValueType.KindType.Graph)));
        var star = HardValues(0)[0];
        var g = graph.Render(Failing([star], expected: star, actual: star));
        Assert.True(g.Input.Length <= CaseText.InputBudget + 40 && g.Expected.Length <= CaseText.ValueBudget && g.Got.Length <= CaseText.ValueBudget);
        var longName = new string('n', 60);
        var many = new CaseText(Dossier(Enumerable.Range(0, 12).Select(i => ($"{longName}{i}", ListOf(Int))).ToArray()));
        var m = many.Render(Failing(Enumerable.Range(0, 12).Select(_ => Ints(500)).ToList()));
        Assert.True(m.Input.Length <= CaseText.InputBudget + 40);
    }

    [Fact]
    public void NumbersAreWhole()
    {
        JSONValue big = 1_700_000_000_123_456_789L;
        Assert.Equal("1700000000123456789", new ValueShape.Scalar("long").Render(big, 4));
        Assert.Equal(((JSONValue)0.30000000000000004).CompactText, new ValueShape.Scalar("double").Render(0.30000000000000004, 3));
        var d = Fixtures.Dossier;
        d.Signature = new Signature.Design(new DesignSignature(
            "Log", [],
            [new DesignSignature.Method("record", [new Param("t", new ValueType.Long()), new Param("v", new ValueType.Double()), new Param("w", Int)], new ValueType.Void()),
             new DesignSignature.Method("average", [], new ValueType.Double())]));
        var ops = L("Log", "record", "record", "average");
        var args = L(L(), L(1_700_000_000_123_456_789L, 0.30000000000000004, 7), L(1_700_000_000_123_456_790L, 2.5, 8), L());
        var r = new CaseText(d).Render(Failing([ops, args], expected: L(JSONValue.NullValue, JSONValue.NullValue, JSONValue.NullValue, 1.5),
            actual: L(JSONValue.NullValue, JSONValue.NullValue, JSONValue.NullValue, 2.5)));
        Assert.True(r.Input.Contains("1700000000123456789") && r.Input.Contains("1700000000123456790"), r.Input);
        Assert.Contains(((JSONValue)0.30000000000000004).CompactText, r.Input);
    }

    static string TypesTable([CallerFilePath] string here = "") =>
        Path.Combine(Path.GetDirectoryName(here)!, "..", "..", "formats", "types.json");

    /// The code side mirrors the shared table's names; this fails when the two drift apart.
    [Fact]
    public void NamesMatchTheSharedTable()
    {
        Assert.SkipUnless(File.Exists(TypesTable()), "formats/types.json isn't here");
        using var table = JsonDocument.Parse(File.ReadAllBytes(TypesTable()));
        var rows = table.RootElement.GetProperty("types").EnumerateObject().Select(p => p.Name).ToHashSet();
        if (table.RootElement.TryGetProperty("tests", out var tests))
            rows.UnionWith(tests.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Object).Select(p => p.Name));
        Assert.True(rows.Count > 20);
        foreach (var type in EveryType)
        {
            var name = ValueShape.Of(type).TypeName;
            Assert.True(rows.Contains(name), $"{type} reads as {name}, which the table has no row for");
        }
        Assert.Contains(new ValueShape.Answer().TypeName, rows);
    }

    [Fact]
    public void UnknownIsPlain()
    {
        var text = new CaseText(Dossier([("a", Int)]));
        var r = text.Render(Failing([1, new Dictionary<string, JSONValue> { ["x"] = 1 }]));
        Assert.Equal("a = 1, {\"x\":1}", r.Input);
        Assert.Equal("[0, 1, 2, 3, 4]", CaseText.Plain.Render(Failing([Ints(5)])).Input);
        Assert.Equal(50, new ValueShape.Plain("x").Render(Ints(1_000), 50).Length);
    }
}
