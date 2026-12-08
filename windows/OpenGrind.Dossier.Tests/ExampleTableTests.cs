using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

public class ExampleTableTests
{
    private static JSONValue Grid(List<List<JSONValue>> rows) => new JSONValue.Array(rows.Select(r => (JSONValue)new JSONValue.Array(r)).ToList());

    private static JSONValue Ints(int[][] rows) => Grid(rows.Select(r => r.Select(n => (JSONValue)n).ToList()).ToList());

    private static List<JSONValue> Row(string s) => System.Globalization.StringInfo.GetTextElementEnumerator(s) is var e
        ? Elements(e).Select(c => (JSONValue)c).ToList()
        : [];

    private static List<string> Elements(System.Globalization.TextElementEnumerator e)
    {
        var list = new List<string>();
        while (e.MoveNext()) list.Add(e.GetTextElement());
        return list;
    }

    [Fact]
    public void ShortTablesStayOnOneLine() => Assert.Null(ExampleTable.TableOf(Ints([[1, 2], [3, 4]])));

    [Fact]
    public void PlainListsAreNotTables() =>
        Assert.Null(ExampleTable.TableOf(new JSONValue.Array(Enumerable.Range(0, 30).Select(i => (JSONValue)i).ToList())));

    [Fact]
    public void WideNumberTablesGetARowToALineWithColumnsLinedUp()
    {
        var table = ExampleTable.TableOf(Ints([[1, 200, 3, 4, 5, 6, 7, 8, 9], [10, 2, 30, 4, 5, 6, 7, 8, 9]]));
        Assert.True(table?.Bracketed);
        Assert.Equal(["[ 1, 200,  3, 4, 5, 6, 7, 8, 9],", "[10,   2, 30, 4, 5, 6, 7, 8, 9]"], table!.Rows);
    }

    [Fact]
    public void RaggedTablesKeepEachRowAsItIs()
    {
        var table = ExampleTable.TableOf(Ints([[1, 2, 3, 4, 5, 6, 7, 8, 9, 10], [11, 12, 13, 14, 15, 16, 17]]));
        Assert.Equal(["[1, 2, 3, 4, 5, 6, 7, 8, 9, 10],", "[11, 12, 13, 14, 15, 16, 17]"], table!.Rows);
    }

    [Fact]
    public void BoardsOfCharactersReadAsBoards()
    {
        var table = ExampleTable.TableOf(Grid([Row("53..7...."), Row(".6.195...")]));
        Assert.Equal(["5 3 . . 7 . . . .", ". 6 . 1 9 5 . . ."], table!.Rows);
        Assert.False(table.Bracketed);
    }

    [Fact]
    public void ABoardWithAQuoteKeepsItsQuotes() =>
        Assert.True(ExampleTable.TableOf(Grid([Row("\"3..7...."), Row(".6.195...")]))?.Bracketed);

    [Fact]
    public void LabelledAndUnlabelledForms()
    {
        var table = new ExampleTable.Table(["[1, 2],", "[3, 4]"], Bracketed: true);
        Assert.Equal("g = [\n  [1, 2],\n  [3, 4]\n]", ExampleTable.Labelled("g", "x", table));
        Assert.Equal("[\n  [1, 2],\n  [3, 4]\n]", ExampleTable.Unlabelled(table));
        var board = new ExampleTable.Table(["a b", "c d"], Bracketed: false);
        Assert.Equal("board =\n  a b\n  c d", ExampleTable.Labelled("board", "x", board));
        Assert.Equal("k = 3", ExampleTable.Labelled("k", "3", null));
    }
}
