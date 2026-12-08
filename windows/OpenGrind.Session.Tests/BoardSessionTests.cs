using System.Text;
using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session.Tests;

/// Whiteboard in a session.
public class BoardSessionTests
{
    /// A board picture with a real PNG header, so the estimate can read its size.
    private static BoardSnapshot BoardPicture(byte seed, int width = 600, int height = 450, int elements = 4)
    {
        static byte[] Be(int v) => [.. new[] { 24, 16, 8, 0 }.Select(s => (byte)((v >> s) & 0xFF))];
        byte[] header = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, .. Be(13), .. "IHDR"u8.ToArray(), .. Be(width), .. Be(height)];
        return new BoardSnapshot([.. header, 8, 6, 0, 0, 0, seed], width, height, elements);
    }

    private static List<byte[]> Images(ChatRequest r) =>
        r.Messages.SelectMany(m => m.Content).OfType<ContentBlock.Image>().Select(i => i.Data).ToList();

    /// Talker, thinker and report from one scripted model that can see pictures, or can't.
    internal static (InterviewSession Session, ScriptedChatModel Scripted) Session(string root, bool seesImages = true)
    {
        var usage = new Usage(inputTokens: 1000, outputTokens: 100);
        var scripted = new ScriptedChatModel(
            new ScriptedChatModel.Script.ByPurpose(new()
            {
                [ChatRequest.PurposeType.Talker] = new[] { InterviewSessionTests.Intro, InterviewSessionTests.Answer }
                    .Select(t => new ScriptedChatModel.Response(t, usage: usage)).ToList(),
                [ChatRequest.PurposeType.Thinker] = [new ScriptedChatModel.Response(Fixtures.NotebookJSON(), usage: usage)],
                [ChatRequest.PurposeType.Report] = [new ScriptedChatModel.Response(Fixtures.ReportJSON, usage: usage)],
            }),
            exhaustion: ScriptedChatModel.Exhaustion.RepeatLast, seesImages: seesImages);
        var models = new ChatModels(scripted, scripted, scripted);
        var setup = new InterviewSetup(Fixtures.Dossier(), CodeLanguage.Python, 45, mode: IOMode.Text);
        return (InterviewSessionTests.Session(setup, models, root), scripted);
    }

    [Fact]
    public async Task TheBoardIsSavedShownToTheTalkerAndGivenToTheReport()
    {
        using var temp = new TemporaryDirectory();
        var (session, scripted) = Session(temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var directory = session.State.Directory ?? throw new InvalidOperationException("no directory");

        var picture = BoardPicture(1);
        var scene = """{"type":"excalidraw","elements":[{"id":"a"}]}""";
        await session.BoardActivity();
        await session.BoardChanged(picture, scene);
        var folder = new SessionDirectory(directory);
        Assert.Equal(scene, File.ReadAllText(folder.BoardSceneURL, Encoding.UTF8));
        Assert.Equal(picture.Png, File.ReadAllBytes(folder.BoardImageURL));
        Assert.Single(scripted.Requests, r => r.Purpose == ChatRequest.PurposeType.Talker); // the picture starts no turn

        await session.Send("Here's my tree.");
        await InterviewSessionTests.WaitForTranscript(session, 2, Speaker.Interviewer);
        var talker = scripted.Requests.Last(r => r.Purpose == ChatRequest.PurposeType.Talker);
        Assert.Equal([picture.Png], Images(talker));

        var result = await session.End();
        Assert.Equivalent(Fixtures.Checked(null, result.Directory), result.Report, strict: true);
        var report = scripted.Requests.Last(r => r.Purpose == ChatRequest.PurposeType.Report);
        Assert.Equal([picture.Png], Images(report)); // the report sees the final board
        Assert.Contains("## Whiteboard", report.Messages[0].Text);

        // report-input.json has the facts; loading it reads the picture back from board.png.
        var json = File.ReadAllText(folder.ReportInputURL, Encoding.UTF8);
        Assert.True(json.Contains("\"elementCount\" : 4") && !json.Contains(Convert.ToBase64String(picture.Png)));
        var saved = new SessionStore(temp.Url).Load(folder.Id);
        Assert.Equal(picture.Png, saved.ReportInput?.Board?.Png);
        var events = saved.Events();
        Assert.Contains(events, e => e.Kind is SessionEvent.KindType.BoardChanged { Width: 600, Height: 450, ElementCount: 4 } changed
            && changed.Hash == picture.Hash);
    }

    [Fact]
    public async Task AClearedBoardLeavesNoPicture()
    {
        using var temp = new TemporaryDirectory();
        var (session, _) = Session(temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var folder = new SessionDirectory(session.State.Directory ?? throw new InvalidOperationException("no directory"));
        await session.BoardChanged(BoardPicture(1), "{}");
        await session.BoardChanged(new BoardSnapshot([], 0, 0, 0), """{"elements":[]}""");
        Assert.False(File.Exists(folder.BoardImageURL));
        Assert.Equal("""{"elements":[]}""", File.ReadAllText(folder.BoardSceneURL, Encoding.UTF8));
        var result = await session.End(generateReport: false);
        Assert.Null(new SessionStore(temp.Url).Load(result.Directory!.Id).ReportInput?.Board);
    }

    /// History's Write Report sends the picture from board.png to a report model that sees,
    /// and only the words to one that doesn't.
    [Fact]
    public async Task AReportWrittenLaterGetsThePictureOnlyIfItsModelSeesIt()
    {
        using var temp = new TemporaryDirectory();
        var (session, _) = Session(temp.Url);
        await session.Start();
        await InterviewSessionTests.WaitForTranscript(session, 1, Speaker.Interviewer);
        var picture = BoardPicture(2);
        await session.BoardChanged(picture, "{}");
        var id = (await session.End(generateReport: false)).Directory!.Id;
        var store = new SessionStore(temp.Url);
        var generator = new OpenGrindSettings().ReportGenerator();

        var seeing = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence([new ScriptedChatModel.Response(Fixtures.ReportJSON)]), seesImages: true);
        _ = await store.WriteReport(id, generator, seeing);
        Assert.Equal([picture.Png], Images(seeing.Requests[0]));

        var blind = new ScriptedChatModel(new ScriptedChatModel.Script.Sequence([new ScriptedChatModel.Response(Fixtures.ReportJSON)]));
        _ = await store.WriteReport(id, generator, blind);
        var request = blind.Requests[0];
        Assert.True(Images(request).Count == 0 && request.Messages[0].Text.Contains("you can't see it"));
    }

    [Fact]
    public void TheReportEstimateCountsThePicture()
    {
        var input = ReportEstimateTests.Input();
        input.Board = new BoardPicture(BoardPicture(1, width: 900, height: 706), 300);
        var generator = new OpenGrindSettings().ReportGenerator();
        var request = generator.Request(input);
        // About width × height / 750: 900 × 706 is 848 tokens.
        Assert.Equal(848, ReportCostEstimator.PromptTokens(request) - ReportCostEstimator.PromptTokens(request.ReplacingImages("")));

        var settings = new OpenGrindSettings();
        var opus = ReportCostEstimator.Estimate(input, settings);
        Assert.NotNull(opus);
        Assert.Equal(ReportCostEstimator.PromptTokens(input, generator, images: true), opus.InputTokens);
        settings.Models.Report = new RoleModel("qwen3:4b", Effort.High, ModelProvider.Ollama);
        var local = ReportCostEstimator.Estimate(input, settings);
        Assert.NotNull(local);
        Assert.Equal(ReportCostEstimator.PromptTokens(input, settings.ReportGenerator(), images: false), local.InputTokens);
        Assert.True(local.InputTokens < opus.InputTokens - 800, "a model that can't see it isn't sent it");
    }

    [Fact]
    public void TheCatalogsCloudModelsSeePicturesAndTheRestDont()
    {
        foreach (var model in ModelCatalog.Models)
        {
            var sees = ModelCatalog.AcceptsImages(model.Provider, model.Model);
            Assert.True(sees == (model.Provider is ModelProvider.Anthropic or ModelProvider.Gemini or ModelProvider.OpenAI), model.Id);
        }
        Assert.False(ModelCatalog.AcceptsImages(ModelProvider.Anthropic, "claude-unknown"));
    }
}
