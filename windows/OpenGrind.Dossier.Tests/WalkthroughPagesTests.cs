using System.Runtime.CompilerServices;
using OpenGrind.Core;

namespace OpenGrind.Dossier.Tests;

/// A walkthrough's outline on real catalog pages (`shared/fixtures/dossier/walkthrough/`, built pages with their hidden tests and
/// most of the board taken out): a three-approach ladder with recorded runs, a class question with no run, a SQL question, and two
/// Build questions (their chapters and figures taken out too), opened as a Learn session opens them.
/// What each reads is recorded by the Mac's test (`walkthrough-decoded.json`, `OPENGRIND_RECORD_WALK_DECODED=1 swift test
/// --filter WalkthroughPagesTests`); this test reads the same pages into the same record.
public class WalkthroughPagesTests
{
    private static string Folder([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", "..", "shared", "fixtures", "dossier"));

    private static readonly string[] Pages = ["arranging-coins", "design-a-leaderboard", "sql-active-businesses", "lld-parking-lot", "lld-vending-machine"];

    /// A page's dossier and its board, as the room opens them.
    private static (ProblemDossier Dossier, BoardData? Board) Open(string id)
    {
        var data = File.ReadAllBytes(Path.Combine(Folder(), "walkthrough", $"{id}.json"));
        var page = CatalogQuestion.Decode(data).Dossier();
        // A Build question opens in Learn as its implementation round.
        var dossier = page.Build is not null ? page.ForBuildRound(BuildFormat.Implementation)! : page;
        var board = JSONValue.Parse(data)["board"]?["facts"] is { } facts ? new BoardData(facts) : null;
        return (dossier, board);
    }

    /// What a walkthrough reads from a page, as plain JSON: its outline, the best approach's languages and whether it has an editorial.
    private static JSONValue Summary(string id)
    {
        var (d, board) = Open(id);
        var outline = LessonOutline.Of(d, board);
        var best = d.SolutionLadder.LastOrDefault(s => s.Optimal) ?? d.SolutionLadder.LastOrDefault();
        return new Dictionary<string, JSONValue>
        {
            ["id"] = id,
            ["titles"] = (outline?.Steps ?? []).Select(s => (JSONValue)s.Title).ToList(),
            ["materials"] = (outline?.Steps ?? []).Select(s => s.Material is { } m ? (JSONValue)m : JSONValue.NullValue).ToList(),
            ["codeStep"] = outline?.CodeStep is { } step ? (JSONValue)step : JSONValue.NullValue,
            ["languages"] = (best?.ReferenceCode?.Keys.AsEnumerable() ?? []).Order(StringComparer.Ordinal).Select(k => (JSONValue)k).ToList(),
            ["editorial"] = d.Editorial is not null,
        };
    }

    [Fact]
    public void RealPagesReadIntoTheirOutlines()
    {
        JSONValue got = Pages.Select(Summary).ToList();
        Assert.Equal(JSONValue.Parse(File.ReadAllBytes(Path.Combine(Folder(), "walkthrough-decoded.json"))), got);
    }

    [Fact]
    public void AThreeApproachLadderIsWatchedRunningAndAClassQuestionHasNoRun()
    {
        var (coins, coinsBoard) = Open("arranging-coins");
        var titles = LessonOutline.Of(coins, coinsBoard)!.Steps.Select(s => s.Title).ToList();
        Assert.Contains("Watch it run", titles);   // the board holds a recorded run of the best approach
        Assert.True(titles[0] == "The idea on a small example" && titles[^1] == "Recap" && titles.Contains("The code"));
        var wrong = LessonOutline.Of(coins, coinsBoard)!.Steps.Where(s => s.Title.EndsWith("wrong idea", StringComparison.Ordinal)).ToList();
        Assert.Equal(["exact-fit-trap", "two-coins-trap"], coins.WrongApproaches.Select(w => w.Test));   // the page names the test each fails
        // The page keeps no hidden test and no run of them: the step has the counterexample's words alone.
        Assert.True(wrong.Count == 2 && wrong.All(s => !s.Goal.Contains("Recorded", StringComparison.Ordinal)
                                                       && s.Material?.StartsWith("the wrong approach [", StringComparison.Ordinal) == true));
        var (board, boardFacts) = Open("design-a-leaderboard");
        Assert.DoesNotContain("Watch it run", LessonOutline.Of(board, boardFacts)!.Steps.Select(s => s.Title));   // a class question has no recorded run
        var (sql, sqlBoard) = Open("sql-active-businesses");
        Assert.True(LessonOutline.Of(sql, sqlBoard)!.Steps.Any(s => s.Title == "The query") && sql.Editorial is null);
        Assert.True(LessonOutline.Solution(sql, CodeLanguage.Sql) is not null && LessonOutline.Solution(coins, CodeLanguage.Java) is not null);
    }

    [Fact]
    public void ASavedDossierDropsTheCodeByLanguageAndTheEditorial()
    {
        var (coins, _) = Open("arranging-coins");
        Assert.True(coins.Editorial is not null && coins.SolutionLadder.Any(s => s.ReferenceCode is not null));
        var saved = coins.SavedForHistory;
        Assert.True(saved.Editorial is null && saved.SolutionLadder.All(s => s.ReferenceCode is null));
        // An older dossier, saved before these fields, still decodes.
        Assert.Equal(coins.SolutionLadder.Count, DossierJSON.DecodeDossier(DossierJSON.Encode(saved)).SolutionLadder.Count);
    }

    [Fact]
    public void ABuildLessonIsTheBigPictureItsWrittenStepsThenTheProjectThenARecap()
    {
        foreach (var id in new[] { "lld-parking-lot", "lld-vending-machine" })
        {
            var (d, board) = Open(id);
            var outline = LessonOutline.Of(d, board)!;
            var lesson = d.Teaching!.Lesson;
            Assert.True(outline.Steps.Count == lesson.Count + 3 && lesson.Count is >= 6 and <= 11);
            // the classes' map first
            Assert.True(outline.Steps[0].Title == "The big picture" && outline.Steps[0].Figures.SequenceEqual(["classes-map:all"]));
            // The steps' class diagrams, shown on the map; the recap on the map too.
            static string OnTheMap(string name) => name == "classes" || name.StartsWith("classes:") ? "classes-map" + name["classes".Length..] : name;
            for (var i = 0; i < lesson.Count; i++) Assert.Equal((lesson[i].Figures ?? []).Select(OnTheMap), outline.Steps[i + 1].Figures);
            Assert.Equal(["classes-map"], outline.Steps[^1].Figures);
            Assert.True(outline.CodeStep == lesson.Count + 1 && outline.Steps.TakeLast(2).Select(s => s.Title).SequenceEqual(["The code", "Recap"]));
            // The reference project in both languages, each with the entry file the tests load.
            var python = LessonOutline.SolutionProject(d, CodeLanguage.Python)!;
            var java = LessonOutline.SolutionProject(d, CodeLanguage.Java)!;
            Assert.True(python.Files.Count > 1 && python.Files.ContainsKey(python.Entry) && java.Files.ContainsKey(java.Entry));
            Assert.Equal(CodeLanguage.Python, LessonOutline.SolutionProject(d, CodeLanguage.JavaScript)?.Language);
            // Every stage open from the start in a walkthrough.
            var config = new InterviewConfig(d, CodeLanguage.Python, purpose: SessionPurpose.Learn, board: board) { TeachingStyle = TeachingStyle.Walkthrough };
            Assert.Equal(d.Build?.Stages[^1].Id, config.OpeningBuildStage);
        }
    }
}
