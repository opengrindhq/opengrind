using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

// Dossier files.
public class DossierJSONTests
{
    public static TheoryData<string> Dossiers => ["closestPair", "tally"];

    private static ProblemDossier Named(string name) => name == "closestPair" ? Fixtures.ClosestPair : Fixtures.Tally;

    /// encoding round-trips
    [Theory, MemberData(nameof(Dossiers))]
    public void RoundTrip(string name)
    {
        var dossier = Named(name);
        Same.As(dossier, DossierJSON.DecodeDossier(DossierJSON.Encode(dossier)));
    }

    /// a draft round-trips
    [Fact]
    public void DraftRoundTrip() =>
        Same.As(Fixtures.ClosestPairDraft, DossierJSON.DecodeDraft(DossierJSON.Encode(Fixtures.ClosestPairDraft)));

    /// output is identical from run to run
    [Fact]
    public void Deterministic()
    {
        var first = DossierJSON.Encode(Fixtures.ClosestPair);
        for (var i = 0; i < 5; i++) Assert.Equal(first, DossierJSON.Encode(Fixtures.ClosestPair));
    }

    /// keys follow the model's declaration order, not the alphabet
    [Fact]
    public void KeyOrder()
    {
        var text = Encoding.UTF8.GetString(DossierJSON.Encode(Fixtures.ClosestPair));
        int Position(string key)
        {
            var at = text.IndexOf($"\"{key}\":", StringComparison.Ordinal);
            Assert.True(at >= 0, key);
            return at;
        }
        Assert.StartsWith("{\n  \"id\": \"closest-pair-sum\",\n  \"schemaVersion\": 1,\n  \"title\":", text);
        Assert.True(Position("statement") < Position("examples"));
        Assert.True(Position("solutionLadder") < Position("wrongApproaches"));
        Assert.True(Position("tests") < Position("timePlan"));
        Assert.True(Position("kind") < Position("function"));
        // Inside the time plan, followUps comes after testing.
        var plan = text.IndexOf("\"timePlan\": {", StringComparison.Ordinal) + "\"timePlan\": {".Length;
        var planText = text[plan..];
        var testing = planText.IndexOf("\"testing\"", StringComparison.Ordinal);
        var followUps = planText.IndexOf("\"followUps\"", StringComparison.Ordinal);
        Assert.True(testing >= 0 && followUps >= 0);
        Assert.True(testing < followUps);
    }

    /// every key the model writes has a place in the key order
    [Fact]
    public void EveryKeyIsOrdered()
    {
        var dossier = Fixtures.ClosestPair with { Examples = Fixtures.ClosestPair.Examples.Select(e => e with { }).ToList() };
        dossier.Compare = new CompareMode.Custom("def check(args, expected, actual):\n    return True");
        dossier.Examples[0].Explanation = "Because.";
        if (dossier.Signature is Signature.Function { Value: var function })
            dossier.Signature = new Signature.Function(function with { InPlaceArgument = 0 });
        var draft = Fixtures.ClosestPairDraft with { };
        draft.Dossier = dossier;
        draft.LargeTests = [new LargeTestSpec("big", "", "def generate(): ...")];
        var @float = Fixtures.Tally with { Compare = new CompareMode.Float(1e-6) };

        static HashSet<string> Keys(JSONValue value) => value switch
        {
            JSONValue.Object o => [.. o.Value.Keys, .. o.Value.Values.SelectMany(Keys)],
            JSONValue.Array a => [.. a.Value.SelectMany(Keys)],
            _ => [],
        };
        var all = new HashSet<string>();
        foreach (var text in new[] { DossierJSON.Compact(draft), DossierJSON.Compact(@float) }) all.UnionWith(Keys(JSONValue.Parse(text)));
        Assert.True(all.Contains("inPlaceArgument") && all.Contains("className"));
        Assert.Equal<string>([], all.Except(DossierJSON.KeyOrder.Keys).Order(StringComparer.Ordinal).ToList());
    }

    /// an older file with a site link and company tags still decodes
    [Fact]
    public void OlderKeysIgnored()
    {
        var text = Encoding.UTF8.GetString(DossierJSON.Encode(Fixtures.ClosestPair));
        var closing = text.LastIndexOf('}');
        var older = text[..closing].Trim() + """
            ,
              "source": {"site": "elsewhere", "number": 1, "slug": "two-sum", "title": "Two Sum", "url": "https://example.com/two-sum/"},
              "companies": [{"company": "google", "recency": "thirty-days", "frequency": 12.5}]
            }
            """;
        Same.As(Fixtures.ClosestPair, DossierJSON.DecodeDossier(Encoding.UTF8.GetBytes(older)));
    }

    /// arrays without objects stay on one line
    [Fact]
    public void InlineArrays()
    {
        var text = Encoding.UTF8.GetString(DossierJSON.Encode(Fixtures.ClosestPair));
        Assert.Contains("\"args\": [[2, 7, 11, 15], 20],", text);
        Assert.Contains("\"neverReveal\": [\"two pointers\", \"sort the array first\"],", text);
        var tally = Encoding.UTF8.GetString(DossierJSON.Encode(Fixtures.Tally));
        Assert.Contains("\"args\": [[\"Tally\", \"add\", \"add\", \"count\"], [[], [5], [5], [5]]],", tally);
        Assert.Contains("\"expected\": [null, null, null, 2],", tally);
    }

    /// strings with quotes, escapes, braces and non-ASCII survive
    [Fact]
    public void AwkwardStrings()
    {
        var dossier = Fixtures.ClosestPair with
        {
            Statement = "Say \"hi\" {not json} [nor this], a\\b, tab\there, naïve – ✓\nnext line",
            InterviewerNotes = "}",
        };
        var decoded = DossierJSON.DecodeDossier(DossierJSON.Encode(dossier));
        Assert.Equal(dossier.Statement, decoded.Statement);
        Assert.Equal("}", decoded.InterviewerNotes);
    }
}
