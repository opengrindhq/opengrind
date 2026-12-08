using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

/// The real starters, rendered for every language: the starter is never the candidate's code, and
/// a line typed into it is exactly one of theirs. Nothing in `OwnCode` knows these languages.
public class StarterOwnCodeTests
{
    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    private static readonly List<(string Name, Signature Signature)> signatures =
    [
        ("function", Fixtures.Function("two_sum", [("nums", "list<int>"), ("target", "int")], returns: "list<int>")),
        ("linked list", Fixtures.Function("reverse_list", [("head", "ListNode")], returns: "ListNode")),
        ("tree", Fixtures.Function("max_depth", [("root", "TreeNode")], returns: "int")),
        ("design", new Signature.Design(new DesignSignature(
            "KthLargest", [new Param("k", new ValueType.Int()), new Param("nums", new ValueType.List(new ValueType.Int()))],
            [new("add", [new Param("val", new ValueType.Int())], new ValueType.Int())]))),
    ];

    /// Each starter counts nothing, and one typed line counts one.
    [Theory]
    [MemberData(nameof(Languages))]
    public void EveryLanguage(CodeLanguage language)
    {
        foreach (var (name, signature) in signatures)
        {
            var starter = LocalCodeRunner.StarterCode(Fixtures.MakeDossier(name, signature), language);
            Assert.False(starter.Length == 0, name);
            var reindented = string.Join("\n", starter.Split('\n').Select(line => "\t" + line.Trim(' ', '\t'))) + "\n\n";
            Assert.True(OwnCode.Count(reindented, starter) == 0, $"{name} in {language}, indented anew");
            Assert.True(OwnCode.Lines(starter + "\n    candidate_line_1\n", starter).SequenceEqual(["candidate_line_1"]), $"{name} in {language}");
        }
    }

    /// A SQL question's starter counts nothing, and a typed line counts one.
    [Fact]
    public void Sql()
    {
        var dossier = Fixtures.MakeDossier("q", Fixtures.Function("query", [], returns: "void"));
        dossier.Sql = new SQLTask("CREATE TABLE t (a INTEGER);", ["a"], ordered: false);
        var starter = LocalCodeRunner.StarterCode(dossier, CodeLanguage.Sql);
        Assert.Equal(1, OwnCode.Count(starter + "\nSELECT a FROM t;\n", starter));
    }
}
