// Ported in part: the catalog.db reader. Missing: the command line's reader from the catalog folder (`ProblemLibrary.boardData`), which
// the Windows app doesn't have: it reads its questions from catalog.db.
using System.Text;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session.Tests;

/// The two readers of a page's `board` key: the app's, from catalog.db, and the command line's, from the catalog
/// folder. Both decode format 1 alone and skip every other key, read nothing newer, and give no board for a question the user
/// keeps their own copy of. The pages are made up, in neutral words.
public class BoardDataReaderTests
{
    private static JSONValue Obj(params (string Key, JSONValue Value)[] pairs) => new JSONValue.Object(pairs.ToDictionary(p => p.Key, p => p.Value));

    internal static readonly JSONValue Board = Obj(
        ("format", 1), ("facts", Obj(("kind", "function"), ("has", Obj(("tests", true))))), ("figures", new List<JSONValue> { Obj(("id", "f-a")) }),
        ("values", Obj(("estimates", Obj(("e-a", 1))))));

    /// Every page by id: one with a board and other keys, one with a board of a later format, one with none, and one whose
    /// board has facts alone.
    internal static readonly Dictionary<string, JSONValue> Pages = new()
    {
        ["q-a"] = Obj(("id", "q-a"), ("title", "A"), ("statement", "words"), ("board", Board), ("later", Obj(("key", true)))),
        ["q-b"] = Obj(("id", "q-b"), ("board", Obj(("format", BoardData.Format + 1), ("facts", Obj()), ("unknown", 1)))),
        ["q-c"] = Obj(("id", "q-c"), ("title", "C")),
        ["q-d"] = Obj(("id", "q-d"), ("board", Obj(("format", 1), ("facts", Obj(("kind", JSONValue.NullValue)))))),
    };

    private static byte[] Json(JSONValue value) => Encoding.UTF8.GetBytes(value.CompactText);

    /// A catalog.db holding the pages.
    internal static CatalogRepository Make(TemporaryDirectory temp)
    {
        var config = new CatalogConfig(temp.Url, new ServerConfig("x.invalid", null, [], null), CatalogSchema.Bundled(), ShardRules.Bundled(), null);
        var file = new CatalogFile(config);
        file.MakeEmpty();
        using (var db = new SQLiteDatabase(config.File))
        {
            db.Execute($"INSERT INTO category VALUES ('c', 'C', 'code', 1, {Pages.Count})");
            db.Execute($"INSERT INTO track VALUES ('t', 'c', 'T', 1, {Pages.Count})");
            db.Execute("INSERT INTO topic VALUES ('t/p', 't', 'P')");
            var rid = 0;
            foreach (var (id, page) in Pages.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                rid += 1;
                db.Execute($"""
                    INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                      VALUES ({rid}, '{id}', 'c', 't', 't/p', '{id}', '', '', 1, 'code', 'verified', 7)
                    """);
                db.Execute("INSERT INTO question_page VALUES (?, ?)", [new SQLValue.Int(rid), new SQLValue.Blob(Json(page))]);
            }
        }
        return new CatalogRepository(file, null);
    }

    internal static readonly BoardData Want = new(
        Obj(("kind", "function"), ("has", Obj(("tests", true)))), [Obj(("id", "f-a"))], Obj(("estimates", Obj(("e-a", 1)))));

    /// Swift's `==` on board data: every part by what it holds.
    private static bool Same(BoardData? a, BoardData? b) =>
        a is null || b is null
            ? a is null && b is null
            : a.Facts.Equals(b.Facts) && a.Figures.SequenceEqual(b.Figures) && a.Values.Equals(b.Values) && a.Runs.SequenceEqual(b.Runs);

    [Fact]
    public void BothReadersDecodeTheBoardAloneAndNothingNewer()
    {
        using var temp = new TemporaryDirectory("opengrind-board-data");
        var repo = Make(temp);
        var readers = new List<(string Name, Func<string, BoardData?> Read)> { ("catalog.db", id => repo.BoardData(id)) };
        foreach (var (name, read) in readers)
        {
            Assert.True(Same(read("q-a"), Want), name);
            Assert.True(read("q-b") is null, $"{name}: a later format is not read");
            Assert.True(read("q-c") is null, $"{name}: a page with no board");
            Assert.True(Same(read("q-d"), new BoardData(Obj(("kind", JSONValue.NullValue)))), $"{name}: facts alone");
            Assert.True(read("q-z") is null, $"{name}: no such question");
        }
    }
}
