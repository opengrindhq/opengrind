using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace OpenGrind.Core.Tests;

/// The board engine's one switch and its new types: with no board data a config is byte for byte what it was.
public class BoardConfigTests
{
    private static string Digest(InterviewConfig config)
    {
        // `JSONEncoder` with sorted keys, which escapes a slash as \/.
        var text = JSONValue.SortedCompactText(config, CoreJson.Default.InterviewConfig).Replace("/", "\\/", StringComparison.Ordinal);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    private static JSONValue Facts => new JSONValue.Object(new Dictionary<string, JSONValue>
    {
        ["kind"] = JSONValue.NullValue,
        ["has"] = new JSONValue.Object(new Dictionary<string, JSONValue> { ["tests"] = new JSONValue.Bool(false) }),
    });

    [Fact]
    public void NoBoardEncodesAsBefore()
    {
        // Digests of these two configs' encodings taken before InterviewConfig had a board field.
        Assert.Equal("adfc2f44873735e022fc0191c4e1db76544091575aeeae18f361a7ee21138b8c", Digest(new InterviewConfig(Fixtures.Dossier)));
        Assert.Equal("1cf6c4314344dfdd30f2fc2b402fb7af3d976277e34b615f43f04e41a992593f",
            Digest(new InterviewConfig(Fixtures.Dossier, strictness: Strictness.Demanding, purpose: SessionPurpose.Learn)));
        Assert.False(new InterviewConfig(Fixtures.Dossier).UsesCues);
    }

    [Fact]
    public void BoardRoundTrips()
    {
        var board = new BoardData(Facts, figures: [new JSONValue.Object(new Dictionary<string, JSONValue> { ["format"] = 1, ["id"] = "f" })]);
        var config = new InterviewConfig(Fixtures.Dossier, board: board);
        Assert.True(config.UsesCues);
        var data = JsonSerializer.SerializeToUtf8Bytes(config, CoreJson.Default.InterviewConfig);
        var back = JsonSerializer.Deserialize(data, CoreJson.Default.InterviewConfig)!;
        Assert.Equivalent(board, back.Board, strict: true);
        // The dossier holds itself (`SavedForHistory`) and so no structural walk ends; the encodings are the equality.
        Assert.Equal(JSONValue.SortedCompactText(config, CoreJson.Default.InterviewConfig), JSONValue.SortedCompactText(back, CoreJson.Default.InterviewConfig));
        var stored = JSONValue.Parse(data)["board"]!;
        Assert.Equal(1, stored["format"]?.IntValue);
        Assert.Null(stored["values"]);
    }

    [Fact]
    public void NewerBoardDataIsRefused()
    {
        const string json = """{"format": 2, "facts": {}}""";
        Assert.ThrowsAny<JsonException>(() => JsonSerializer.Deserialize(json, CoreJson.Default.BoardData));
    }

    [Fact]
    public void ClientInfoIsTheBundledCopy()
    {
        var client = ClientInfo.Current;
        Assert.True(client.Client >= 1);
        Assert.NotEmpty(client.Verbs);
        var cues = JSONValue.Parse(BoardFormats.Data("cues"));
        var verbs = cues["verbs"]!.ObjectValue!;
        Assert.True(client.Verbs.ToHashSet().IsSubsetOf(verbs.Keys));
        foreach (var name in new[] { "figure", "sheet" }) Assert.NotNull(BoardFormats.Url(name));
    }

    [Fact]
    public void CuesTravelAsADrawing()
    {
        var tag = new CueTag("""[BOARD show f; callout p "a \x5bword\x5d"]""", [
            new Cue("show", "show f", new Dictionary<string, JSONValue> { ["figure"] = "f" }),
            new Cue("callout", @"callout p ""a \x5bword\x5d"""),
        ]);
        BoardDrawing drawing = new BoardDrawing.CuesCase(tag);
        Assert.Equal(tag.Text, drawing.Tag);
        Assert.Equal(tag.Cues, drawing.Cues);
        Assert.Equal(["a [word]"], tag.Cues.SelectMany(c => BoardDrawing.QuotedWords(c.Text)));
    }

    [Fact]
    public void ARequestCarriesItsOp()
    {
        var tag = new CueTag("[BOARD add]", [new Cue("add", "add")]);
        var data = JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("r1", new BoardRequest.OpType.CueCase(3, tag)), CoreJson.Default.BoardRequest);
        var written = JSONValue.Parse(data);
        Assert.Equal(1, written["v"]?.IntValue);
        Assert.Equal("cue", written["op"]?.StringValue);
        Assert.Equal(3, written["seq"]?.IntValue);
        Assert.Null(written["post"]);
        const string response = """{"v": 1, "id": "r1", "ok": false, "error": {"code": "not-open", "hint": "open first"}}""";
        var read = JsonSerializer.Deserialize(response, CoreJson.Default.BoardResponse)!;
        Assert.Equal(BoardCallError.CodeType.NotOpen, read.Error?.Code);
    }

    [Fact]
    public void ALessonsCueCarriesItsHeading()
    {
        var tag = new CueTag("[BOARD note \"30 TB\"]", [new Cue("note", "note \"30 TB\"")]);
        var with = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("r1", new BoardRequest.OpType.CueCase(3, tag, "How big is it?")), CoreJson.Default.BoardRequest));
        Assert.Equal("How big is it?", with["heading"]?.StringValue);
        var without = JSONValue.Parse(JsonSerializer.SerializeToUtf8Bytes(new BoardRequest("r1", new BoardRequest.OpType.CueCase(3, tag)), CoreJson.Default.BoardRequest));
        Assert.Null(without["heading"]);
        var lesson = new LessonProgress(["The big picture", "How big is it?"], 1, false);
        Assert.Equal("How big is it?", BoardRequest.NoteHeading(lesson, "Idea"));
        Assert.Equal("Idea", BoardRequest.NoteHeading(null, "Idea"));
        Assert.Null(BoardRequest.NoteHeading(new LessonProgress(["A"], null, false), null));
    }

    /// A Socratic lesson's notes go under the stage its room's track shows, never the engine's code-round phase names.
    [Fact]
    public void ASocraticLessonsHeadingIsTheTracksStage()
    {
        foreach (var phase in new[] { Phase.Approach, Phase.Coding })
        {
            Assert.Equal(DesignStage.Of(phase).Title(DesignRound.Hld), Fixtures.DesignDossier.LearnStage(phase));
            Assert.Equal(DesignStage.Of(phase).Title(DesignRound.Ml), Fixtures.MlDossier.LearnStage(phase));
            Assert.Equal(phase.Name(SessionFormat.Build), Fixtures.BuildDossier().LearnStage(phase));
            Assert.Equal(LearnStage.Of(phase).Title, Fixtures.Dossier.LearnStage(phase));
            foreach (var problem in new[] { Fixtures.DesignDossier, Fixtures.MlDossier, Fixtures.BuildDossier(), Fixtures.Dossier })
            {
                Assert.True(problem.LearnStage(phase) != phase.DisplayName, $"{problem.Id} {phase}");
            }
        }
    }
}
