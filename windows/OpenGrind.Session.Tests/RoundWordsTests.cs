using System.Runtime.CompilerServices;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

/// A round goes to the API as a stage and the taxonomy's round kind, comes back the same, and shows as an older screen's word, which must agree
/// with `older_words` in catalog/round-words.yaml.
public class RoundWordsTests
{
    private static (JSONValue Sent, Experience.Round Back) RoundTrip(Experience.Round round)
    {
        var experience = new Experience(-1, "amazon", DateTimeOffset.FromUnixTimeSeconds(1_790_000_000), "month", DateTimeOffset.UtcNow, [round]);
        const string clientID = "00000000-0000-4000-8000-000000000000";
        var body = PostBody.Body(experience, clientID) ?? throw new InvalidOperationException("no body");
        var sent = JSONValue.Parse(body)["rounds"] is JSONValue.Array { Value: [var first, ..] } ? first : throw new InvalidOperationException("no rounds");
        var back = PostBody.ExperienceFromBody(body, null, clientID)?.Rounds.FirstOrDefault() ?? throw new InvalidOperationException("no round back");
        return (sent, back);
    }

    [Fact]
    public void APickedRoundGoesAsItsStageAndKindAndComesBack()
    {
        var (sent, back) = RoundTrip(new Experience.Round(1, "other", stage: "loop", category: "build"));
        Assert.True(sent["stage"]?.StringValue == "loop" && sent["kind"]?.StringValue == "lld");
        Assert.True(back.Stage == "loop" && back.Category == "build" && back.Kind == "other");

        var (oa, oaBack) = RoundTrip(new Experience.Round(1, "online-assessment", stage: "oa", category: "dsa"));
        Assert.True(oa["stage"]?.StringValue == "oa" && oa["kind"]?.StringValue == "dsa");
        Assert.True(oaBack.Kind == "online-assessment" && oaBack.Category == "dsa");

        var (none, _) = RoundTrip(new Experience.Round(1, "other", stage: "team-match", category: null));
        Assert.True(none["stage"]?.StringValue == "team-match" && none["kind"]?.StringValue == "other");
    }

    [Fact]
    public void AnOlderRoundStillGoesByItsWord()
    {
        var (sent, back) = RoundTrip(new Experience.Round(1, "system-design"));
        Assert.True(sent["stage"]?.StringValue == "loop" && sent["kind"]?.StringValue == "system-design");
        Assert.True(back.Stage == "loop" && back.Category == "system-design");
        var draft = new ShareDraft.DraftRound { Stage = null, Category = null, Kind = "phone" };
        Assert.True(draft.RoundStage == "phone" && draft.RoundCategory == "dsa", "an older draft reads its one word");
    }

    [Fact]
    public void EveryCategoryHasAKindAndBack()
    {
        foreach (var category in new[] { "dsa", "build", "system-design", "sql", "behavioural", "fundamentals" })
            Assert.Equal(category, RoundWords.CategoryForKind(RoundWords.KindForCategory(category)));
        Assert.Equal("other", RoundWords.KindForCategory("debug-review"));
        Assert.Equal("other", RoundWords.KindForCategory(null));
        Assert.Equal("build", RoundWords.CategoryForKind("machine-coding"));
        Assert.Equal("build", RoundWords.CategoryForKind("implementation"));
    }

    private static Experience.Round Round(string kind, string? stage, string? category) => new(1, kind, stage: stage, category: category);

    [Fact]
    public void ARoundSaysItsStageAndCategory()
    {
        // The word alone would say Other.
        Assert.Equal("The loop · SQL", RoundWords.Title(Round("other", "loop", "sql")));
        Assert.Equal("Take-home project · Low-level design", RoundWords.Title(Round("other", "take-home", "build")));
        Assert.Equal("Team match", RoundWords.Title(Round("other", "team-match", null)));
        // An older round reads its one word.
        Assert.Equal("The loop · Coding", RoundWords.Title(Round("coding", null, null)));
        Assert.Equal("Phone screen · Coding", RoundWords.Title(Round("phone", null, null)));
        Assert.Equal("SQL", RoundWords.Shape(Round("other", "loop", "sql")));
        Assert.Equal("Interview", RoundWords.Shape(Round("other", "loop", null)));
        Assert.Equal("Online assessment", RoundWords.Shape(Round("online-assessment", "oa", "dsa")));
    }

    private static string Repo([CallerFilePath] string file = "") => System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(file)!, "../.."));

    /// `Categories` are the taxonomy's, read from the file itself, under the app's own names. A name the taxonomy has and the app doesn't
    /// is one of the older ones, so a section of a list of yours that has it is still known.
    [Fact]
    public void TheCategoriesAreTheTaxonomys()
    {
        var lines = File.ReadAllLines(System.IO.Path.Combine(Repo(), "catalog/taxonomy.yaml"));
        var found = new List<(string Id, string Name)>();
        for (var index = 0; index < lines.Length; index++)
        {
            if (!lines[index].StartsWith("  - id: ", StringComparison.Ordinal)) continue;
            var name = lines[index + 1].Replace("    name: ", "").Trim('"', ' ');
            found.Add((lines[index]["  - id: ".Length..], name));
        }
        Assert.Equal(RoundWords.Categories.Select(c => c.Id).Order(), found.Select(f => f.Id).Order());
        foreach (var (id, name) in found) Assert.Equal(RoundWords.NameOfCategory(id), HomeFile.Shared.PresentName(name));
    }

    /// `ImportWord` is `older_words` in catalog/round-words.yaml, read from the file itself.
    [Fact]
    public void TheImportWordsAreTheCatalogs()
    {
        var text = File.ReadAllLines(System.IO.Path.Combine(Repo(), "catalog/round-words.yaml"));
        Dictionary<string, string> Map(string key)
        {
            var line = text.First(l => l.Trim().StartsWith(key + ": {", StringComparison.Ordinal));
            var inner = line[(line.IndexOf('{') + 1)..line.IndexOf('}')];
            return inner.Split(',').Select(pair => pair.Split(':').Select(p => p.Trim()).ToArray()).ToDictionary(p => p[0], p => p[1]);
        }
        var kinds = Map("kinds");
        var stages = Map("stages");
        Assert.True(kinds.Count >= 9);
        foreach (var (kind, word) in kinds) Assert.Equal(word, RoundWords.ImportWord("loop", kind));
        foreach (var (stage, word) in stages) Assert.Equal(word, RoundWords.ImportWord(stage, "dsa"));
    }
}
