using static OpenGrind.Core.Tests.EngineGuardTests;
using static OpenGrind.Core.Tests.EngineTestHelpers;

namespace OpenGrind.Core.Tests;

/// A walkthrough lesson: the teacher carries on by itself after the beat, holds when asked, follows the step tag only when
/// a line is heard, and ends at the recap.
internal static partial class Fixtures
{
    public static ProblemDossier WalkDossier
    {
        get
        {
            var d = DesignDossier;
            d.Teaching = new TeachingNotes(intuition: "", lesson:
            [
                new("What must it do?", "Names the reads and the writes.", ["flow:start"]),
                new("Where does a read go?", "Follows a read to the store"),
                new("What breaks first?", "Finds the hot key."),
            ]);
            return d;
        }
    }

    /// The Build fixture with what a Build walkthrough needs: a written lesson and a reference project in Python.
    public static ProblemDossier BuildWalkDossier
    {
        get
        {
            var d = BuildDossier(BuildFormat.Implementation);
            d.Teaching = new TeachingNotes(intuition: "", lesson:
            [
                new("What does the shelf remember between calls?", "Names the books and where each is.", ["classes:base"]),
                new("Where does the rule for lending live?", "Gives lending a class of its own."),
            ]);
            d.Build!.Reference = new Dictionary<string, Dictionary<string, string>>
            {
                ["python"] = new()
                {
                    ["solution.py"] = "from shelf import Shelf\n\nclass Solution:\n    def __init__(self):\n        self.shelf = Shelf()\n",
                    ["shelf.py"] = "class Shelf:\n    def __init__(self):\n        self.books = {}\n",
                },
            };
            return d;
        }
    }
}

public class WalkthroughTests
{
    private const string Intro = "Hi, I'm Sam. I'll walk you through this one, and you can stop me any time. It's on your screen now.";

    private static Harness MakeHarness(
        IOMode mode = IOMode.Voice, FakeSpeechOutput.Mode outputMode = FakeSpeechOutput.Mode.AutoComplete, SessionPurpose purpose = SessionPurpose.Learn,
        TeachingStyle? style = TeachingStyle.Walkthrough, ProblemDossier? dossier = null, EngineSettings? settings = null,
        Func<ChatRequest, ScriptedChatModel.Reply>? talkerFallback = null) =>
        new(mode: mode, outputMode: outputMode, settings: settings, talkerFallback: talkerFallback, purpose: purpose,
            dossier: dossier ?? Fixtures.WalkDossier, teachingStyle: style);

    /// Starts the lesson with its opening and these replies queued behind it, and waits until the opening was heard.
    private static async Task Begin(Harness h, params string[] replies)
    {
        h.Talker.Enqueue(Intro);
        foreach (var reply in replies) h.Talker.Enqueue(reply);
        await h.Engine.Start();
        if (h.Output is { } output && h.OutputMode == FakeSpeechOutput.Mode.Manual)
        {
            await Fakes.Eventually("opening fed", () => output.Lines.Count == 1 && output.Lines[0].FeedFinished);
            output.Complete(output.Lines[0].Id);
        }
        await Fakes.Eventually("opening heard", async () => await h.Phase() == Phase.Clarify);
    }

    private static async Task<LessonProgress?> Lesson(Harness h) => (await h.Snapshot()).Lesson;

    private static List<int> Steps(Harness h) =>
        h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.LessonStep>().Select(s => s.Number).ToList();

    private static async Task<bool> Walking(Harness h) => await h.Read(e => e.Walking);

    // MARK: The outline

    [Fact]
    public void TheOutlineIsTheQuestionTheDesignLessonThenARecap()
    {
        var outline = LessonOutline.Of(Fixtures.WalkDossier);
        Assert.NotNull(outline);
        Assert.Equal(["The question", "What must it do?", "Where does a read go?", "What breaks first?", "Recap"], outline.Steps.Select(s => s.Title));
        Assert.True(outline.Steps[^1].IsRecap && outline.Steps.SkipLast(1).All(s => !s.IsRecap));
        Assert.Equal(["flow:start"], outline.Steps[1].Figures);
        Assert.True(outline.QuestionStep == 0 && outline.OpeningStep == null && !outline.OpensOnTheWhole, "no map, no big picture");
        Assert.Null(LessonOutline.Of(Fixtures.DesignDossier));   // no lesson written, no outline
        Assert.Null(LessonOutline.Of(Fixtures.BuildDossier(BuildFormat.Implementation)));   // no Build lesson written, no outline
        Assert.Equal("[STEP 4]", LessonOutline.Tag(4));
    }

    [Fact]
    public void ADesignLessonWithTheMapOpensOnTheBigPicture()
    {
        var d = Fixtures.WalkDossier;
        d.Teaching!.Lesson[0].Figures = ["diagram:start"];
        var outline = LessonOutline.Of(d)!;
        Assert.Equal(["The question", "The big picture", "What must it do?", "Where does a read go?", "What breaks first?", "Recap"],
                     outline.Steps.Select(s => s.Title));
        Assert.True(outline.QuestionStep == 0 && outline.OpeningStep == 1 && outline.OpensOnTheWhole, "the big picture after the question");
        // The map as far as the first step names it, built on in place; the recap ends on the whole map.
        Assert.True(outline.Steps[1].Figures.SequenceEqual(["diagram:start"]) && outline.Steps[1].Ask.StartsWith("The big picture:", StringComparison.Ordinal));
        Assert.StartsWith("The map's first parts are on the board", outline.Steps[1].Goal, StringComparison.Ordinal);
        Assert.True(outline.Steps[^1].Figures.SequenceEqual(["diagram:all"]) && outline.MapPart(outline.Steps.Count - 1) == "diagram:all");
        // The teacher's prompt numbers the same steps, so a [STEP n] means one step to both.
        var prompt = DossierRenderer.TeachingNotes(d.Teaching, walks: true);
        Assert.True(prompt.Contains("1. Question: The question: who uses the system", StringComparison.Ordinal)
                    && prompt.Contains("2. Question: The big picture: what are the parts of the whole system", StringComparison.Ordinal)
                    && prompt.Contains("   Figures: diagram:start\n3. Question: What must it do?", StringComparison.Ordinal)
                    && prompt.Contains("6. Question: Recap", StringComparison.Ordinal));
        Assert.Equal("What must it do?", LessonOutline.Of(Fixtures.WalkDossier)?.Steps[1].Title);   // no map, no opening on it
        // A lesson whose first step names the map with no group opens on all of it, as before.
        d.Teaching!.Lesson[0].Figures = ["diagram"];
        var whole = LessonOutline.Of(d)!;
        Assert.True(whole.Steps[1].Figures.SequenceEqual(["diagram:all"]));
        Assert.StartsWith("The whole map is on the board", whole.Steps[1].Goal, StringComparison.Ordinal);
    }

    private static BoardData Menu(params string[] ids) =>
        new(new JSONValue.Object(new Dictionary<string, JSONValue>
        {
            ["figures"] = new JSONValue.Array(ids.Select(id => (JSONValue)new JSONValue.Object(new Dictionary<string, JSONValue> { ["id"] = new JSONValue.String(id) })).ToList()),
        }));

    [Fact]
    public void TheQuestionShowsTheQuestionsPictureElseTheLoadChartElseNothing()
    {
        var d = MapDossier;
        LessonOutline.Step First(BoardData? board) => LessonOutline.Of(d, board)!.Steps[0];
        var withQuestion = First(Menu("diagram", "load", "question"));
        Assert.True(withQuestion.Title == "The question" && withQuestion.Figures.SequenceEqual(["question"]) && !withQuestion.IsRecap);
        Assert.Contains("No part of the design is named yet", withQuestion.Goal, StringComparison.Ordinal);
        Assert.Equal(["load"], First(Menu("diagram", "load")).Figures);   // no question picture: the chart of its numbers
        Assert.Empty(First(Menu("diagram")).Figures);   // neither: notes only
        Assert.Empty(First(null).Figures);   // no board: notes only
        // The prompt lists the same question step with the same figure, numbered 1, and as many steps as the engine.
        var menu = DossierRenderer.MenuFigures(Menu("diagram", "load"));
        var prompt = DossierRenderer.TeachingNotes(d.Teaching!, walks: true, menu: menu);
        Assert.True(prompt.Contains("1. Question: The question: who uses the system", StringComparison.Ordinal)
                    && prompt.Contains("   Figures: load\n2. Question: The big picture:", StringComparison.Ordinal));
        var numbered = prompt.Split('\n').Count(line => System.Text.RegularExpressions.Regex.IsMatch(line, @"^\d+\. Question: "));
        Assert.Equal(LessonOutline.Of(d, Menu("diagram", "load"))!.Steps.Count, numbered);
    }

    [Fact]
    public void OnlyADesignLessonExplainsTheQuestionFirst()
    {
        var coding = LessonOutline.Of(Fixtures.Dossier)!;
        Assert.True(coding.QuestionStep == null && coding.OpeningStep == 0 && coding.Steps[0].Title == "The idea on a small example");
        var sql = LessonOutline.Of(Fixtures.SqlWalkDossier)!;
        Assert.True(sql.QuestionStep == null && sql.OpeningStep == 0);
        var build = LessonOutline.Of(Fixtures.BuildWalkDossier, Menu("classes", "classes-map"))!;
        Assert.True(build.QuestionStep == null && build.OpeningStep == 0 && build.Steps[0].Title == "The big picture");
        Assert.DoesNotContain(build.Steps.Concat(coding.Steps), s => s.Title == "The question");
    }

    /// A design lesson whose map's groups come in its steps, on a board whose menu has the map.
    private static ProblemDossier MapDossier
    {
        get
        {
            var d = Fixtures.WalkDossier;
            d.Teaching!.Lesson[0].Figures = ["diagram:start"];
            d.Teaching.Lesson[2].Figures = ["load", "diagram:cache"];
            return d;
        }
    }

    private static BoardData MapBoard
    {
        get
        {
            var json = new Dictionary<string, JSONValue>(CuesPromptTests.Board.Facts.ObjectValue!)
            {
                ["figures"] = JSONValue.Parse("""[{"id": "diagram", "parts": ["app", "store", "cache"], "groups": ["start", "cache"]}]"""),
            };
            return new BoardData(new JSONValue.Object(json));
        }
    }

    [Fact]
    public void EachStepNamesItsPartOfTheMap()
    {
        var outline = LessonOutline.Of(MapDossier)!;
        // the question and the opening have none, a step with no group of its own has none, the recap the whole map
        Assert.Equal([null, null, "diagram:start", null, "diagram:cache", "diagram:all"], Enumerable.Range(0, 6).Select(outline.MapPart));
        Assert.Null(LessonOutline.Of(Fixtures.WalkDossier)!.MapPart(2));   // no map, no part
    }

    [Fact]
    public async Task TheBoardLightsTheStepsPartAsItOpensAndTheLineNamesIt()
    {
        var h = new Harness(mode: IOMode.Voice, purpose: SessionPurpose.Learn, dossier: MapDossier, board: MapBoard, teachingStyle: TeachingStyle.Walkthrough);
        await Begin(h, "[STEP 3] Reads come first. They go to the app.", "[STEP 5] Now the cache. It keeps hot keys.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        List<string> Lit() => h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.InterviewerDrew>()
            .Select(d => d.Tag).Where(t => t.Contains("show diagram", StringComparison.Ordinal)).ToList();
        Assert.Equal(["[BOARD show diagram:start]"], Lit());
        Assert.Contains(" Its part of the map: diagram:start. The app lights it as the step opens, so don't show it again;",
                        await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(4.75);   // a show went up: the longer beat
        await h.SpokenLine(3);
        Assert.Equal(["[BOARD show diagram:start]", "[BOARD show diagram:cache]"], Lit());
        var plain = new Harness(mode: IOMode.Voice, purpose: SessionPurpose.Learn, dossier: MapDossier, board: CuesPromptTests.Board, teachingStyle: TeachingStyle.Walkthrough);
        await Begin(plain, "[STEP 3] Reads come first. They go to the app.");
        await plain.Advance(3.25);
        await plain.SpokenLine(2);
        Assert.DoesNotContain("part of the map", await plain.Read(e => e.LessonLine()), StringComparison.Ordinal);   // a menu with no map
        Assert.DoesNotContain(plain.Sink.Events, e => e.Kind is SessionEvent.KindType.InterviewerDrew d && d.Tag.Contains("diagram", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AStepWithNoPartOfItsOwnLightsNothing()
    {
        var h = new Harness(mode: IOMode.Voice, purpose: SessionPurpose.Learn, dossier: MapDossier, board: MapBoard, teachingStyle: TeachingStyle.Walkthrough);
        await Begin(h, "[STEP 3] Reads come first. They go to the app.", "[STEP 4] Where does a read go? To the store.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await h.Advance(4.75);
        await h.SpokenLine(3);
        var lit = h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.InterviewerDrew>().Select(d => d.Tag)
            .Where(t => t.Contains("diagram", StringComparison.Ordinal)).ToList();
        Assert.Equal(["[BOARD show diagram:start]"], lit);   // step 4 names no group: nothing lit for it
        Assert.DoesNotContain("part of the map", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheTeachersOwnShowOfThePartGoesAlone()
    {
        var h = new Harness(mode: IOMode.Voice, purpose: SessionPurpose.Learn, dossier: MapDossier, board: MapBoard, teachingStyle: TeachingStyle.Walkthrough);
        await Begin(h, "[STEP 3] [BOARD show diagram:start] Reads come first. They go to the app.",
                    "[STEP 5] Now the cache. [BOARD show diagram:start] It keeps hot keys.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        List<string> Shows() => h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.CuesRead>().Select(c => c.Tag)
            .Where(t => t.Contains("diagram", StringComparison.Ordinal)).ToList();
        Assert.Equal(["[BOARD show diagram:start]"], Shows());   // one show, the teacher's
        Assert.Contains(GuardNotes(h), n => n.Contains("the teacher lights the step's part of the map itself: diagram:start", StringComparison.Ordinal));
        Assert.DoesNotContain(GuardNotes(h), n => n.Contains("again", StringComparison.Ordinal));
        await h.Advance(4.75);
        await h.SpokenLine(3);
        // another part first in the sentence: the step's own goes before it
        Assert.Equal(["[BOARD show diagram:start]", "[BOARD show diagram:cache]", "[BOARD show diagram:start]"], Shows());
        Assert.True(InterviewEngine.FirstCueShows("BOARD add diagram:cache; point diagram:cache", "diagram:cache"));
        Assert.False(InterviewEngine.FirstCueShows("BOARD point diagram:cache", "diagram:cache"));
        Assert.False(InterviewEngine.FirstCueShows("BOARD show diagram:start", "diagram:cache"));
    }

    [Fact]
    public async Task TheOpeningHasTwiceAStepsShareOfTime()
    {
        var settings = new EngineSettings();
        settings.Silence.WalkStepTarget = 2;
        var h = MakeHarness(dossier: MapDossier, settings: settings, talkerFallback: _ => ScriptedChatModel.Reply.Text("It has two parts."));
        Assert.Equal([1.0, 4, 2, 2, 2, 2], await h.Read(e => e.StepShares(LessonOutline.Of(MapDossier)!)));   // the question half a step, the opening twice
        await Begin(h, "[STEP 2] Here is the whole system.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await h.Advance(0.5);
        // past one step's share, within its own
        Assert.Contains("on this step, on plan.", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(5);
        Assert.Contains("behind the plan.", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
    }

    [Fact]
    public void ACodingLessonOpensOnTheIdeaOnASmallExample()
    {
        var outline = LessonOutline.Of(Fixtures.Dossier, RunsBoard)!;
        var first = outline.Steps[0];
        Assert.True(first.Title == "The idea on a small example" && !first.IsCode && !first.IsRecap);
        Assert.Contains("the one idea that gets it, seen working there: Look up the partner value instead of scanning "
                        + "for it. Slower ways, and the code, come after.", first.Goal, StringComparison.Ordinal);
        Assert.Equal("the question's example [ex1], or a smaller one when it is too big to work by hand", first.Material);
        Assert.Null(LessonOutline.Of(Fixtures.Dossier)!.Steps[0].Material);   // no board, no example named
    }

    [Fact]
    public async Task ASocraticLessonsRepliesAreCutAsAStretchIs()
    {
        var socratic = MakeHarness(style: TeachingStyle.Socratic);
        Assert.Equal(4, await socratic.Read(e => e.Settings.OutputFilter.MaxSentences));
        Assert.Equal(60, await socratic.Read(e => e.Settings.OutputFilter.MaxWords));
        Assert.True(await socratic.Read(e => e.Settings.OutputFilter.KeepsClosingQuestion));
        Assert.False(await MakeHarness().Read(e => e.Settings.OutputFilter.KeepsClosingQuestion));   // a walkthrough's stretch ends on no question
        var learning = new EngineSettings();
        learning.AdaptForLearning();
        var help = MakeHarness(purpose: SessionPurpose.Help, style: null, settings: learning);
        Assert.Equal(8, await help.Read(e => e.Settings.OutputFilter.MaxSentences));   // help keeps the learning caps
    }

    [Fact]
    public async Task OnlyAWalkthroughLessonWalksNeverHelpOrSocratic()
    {
        Assert.True(await Walking(MakeHarness()));
        Assert.False(await Walking(MakeHarness(style: TeachingStyle.Socratic)));
        Assert.False(await Walking(MakeHarness(style: null)));
        Assert.False(await Walking(MakeHarness(purpose: SessionPurpose.Help)));
        Assert.False(await Walking(MakeHarness(dossier: Fixtures.DesignDossier)));   // no outline: Socratic
    }

    [Fact]
    public async Task TheTeacherOpensAsATutorWithTheSecondMentorOff()
    {
        var h = MakeHarness();
        await Begin(h);
        var opening = StateText(h.TalkerRequests[0]);
        Assert.True(opening.Contains("walk them through it step by step", StringComparison.Ordinal)
            && opening.Contains("don't ask them anything", StringComparison.Ordinal));
        Assert.Contains("Lesson: 5 steps, none started yet. Next: step 1, \"The question: who uses the system and for what, what must it do, and which numbers shape it?\", opened with [STEP 1].", opening, StringComparison.Ordinal);
        Assert.False(await h.Read(e => e.Settings.ThinkerSchedule.Enabled));
        Assert.Equal(StockLines.Walkthrough.IntroFallback, await h.Read(e => e.Settings.Lines.IntroFallback));
    }

    // MARK: Carrying on

    [Fact]
    public async Task TheTeacherCarriesOnAfterTheBeatAskingEarly()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] First, what it must do. It takes reads and writes.");
        await h.SpokenLine(1);
        await Fakes.Eventually("asked at the line's end", () => h.Talker.RequestCount == 2);
        Assert.True(await h.Read(e => e.Run?.IsEarlyCarryOn) == true);
        Assert.Contains("Carry on the lesson from where it stopped", StateText(h.TalkerRequests[1]), StringComparison.Ordinal);
        await h.Advance(2.75);
        Assert.True(h.Output!.Lines.Count == 1, "held until the beat passes");
        await h.Advance(0.5);
        Assert.Contains("First, what it must do", await h.SpokenLine(2), StringComparison.Ordinal);
        Assert.Equal(0, (await Lesson(h))?.Current);
        Assert.Equal([1], Steps(h));
        Assert.True(await h.Phase() == Phase.Approach, "the stage follows the step");
        Assert.Contains(h.ReplyRecords, r => r.Trigger == "carryOn" && r.Step == 1);
    }

    [Fact]
    public async Task TheBeatFollowsTheLessonSpeedChangedLive()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] First, what it must do.", "[STEP 2] Now a read goes to the cache.");
        // 2×, chosen in the room after the lesson started: 3 s becomes 1.5 s.
        await h.Engine.SetLessonSpeed(2);
        await h.SpokenLine(1);
        await h.Advance(1.25);
        Assert.True(h.Output!.Lines.Count == 1, "held until the shorter beat passes");
        await h.Advance(0.5);
        Assert.Contains("First, what it must do", await h.SpokenLine(2), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AFastLessonsBeatStopsAtTheFloorAndAQuestionKeepsItsThinkingTime()
    {
        var settings = new EngineSettings();
        settings.Silence.WalkCheckInEvery = 1;
        settings.Silence.LessonSpeed = 4;
        var h = MakeHarness(settings: settings);
        await Begin(h, "[STEP 1] That covers the reads. Any questions so far?", "[STEP 2] Now a read goes to the cache.",
            "[STEP 2] And a write goes to the store.");
        // The opening's beat: 3 s / 4 is 0.75 s, held at the 1 s floor.
        await h.Advance(0.75);
        Assert.True(h.Output!.Lines.Count == 1, "never under the floor");
        await h.Advance(0.5);
        await h.SpokenLine(2);
        // After a question the beat is the learner's thinking time, 5 s whatever the speed.
        await h.Advance(4.5);
        Assert.True(h.Output!.Lines.Count == 2, "a question's beat isn't scaled");
        await h.Advance(0.75);
        Assert.Contains("a reed goes to the cache", await h.SpokenLine(3), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheBeatIsLongerAfterACheckIn()
    {
        var settings = new EngineSettings();
        settings.Silence.WalkCheckInEvery = 1;
        var h = MakeHarness(settings: settings);
        await Begin(h, "[STEP 1] That covers the reads. Any questions so far?", "[STEP 2] Now a read goes to the cache.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await h.Advance(2);
        Assert.True(h.Output!.Lines.Count == 2, "silence after a check-in waits longer");
        await h.Advance(3.25);
        Assert.Contains("a reed goes to the cache", await h.SpokenLine(3), StringComparison.Ordinal);
        Assert.Equal(1, (await Lesson(h))?.Current);
    }

    [Fact]
    public async Task TheBeatIsLongerAfterALineThatPutAFigureUp()
    {
        var board = new Harness(mode: IOMode.Voice, purpose: SessionPurpose.Learn, dossier: Fixtures.WalkDossier, board: CuesPromptTests.Board,
                                teachingStyle: TeachingStyle.Walkthrough);
        await Begin(board, "[STEP 1] Here is the whole thing. [BOARD show f-a] It has two parts.", "[STEP 2] Now the reads.");
        await board.Advance(3.25);
        await board.SpokenLine(2);
        Assert.Contains(board.Sink.Events, e => e.Kind is SessionEvent.KindType.InterviewerDrew d && d.Tag.Contains("show f-a", StringComparison.Ordinal));
        await board.Advance(3.25);
        Assert.True(board.Output!.Lines.Count == 2, "a figure went up: the beat is 1.5 s longer");
        await board.Advance(1.5);
        await board.SpokenLine(3);
        await board.Advance(3.25);
        Assert.False(await board.Read(e => e.Walk?.LastLineShowedFigure), "a line with no figure: the plain beat again");
    }

    [Fact]
    public async Task NothingCarriesOnWhileTheyWriteAReply()
    {
        var h = MakeHarness(mode: IOMode.TextInVoiceOut,
            talkerFallback: _ => ScriptedChatModel.Reply.Text("[STEP 1] Reads come first. They go to the cache."));
        await Begin(h);
        await h.SpokenLine(1);
        await h.Engine.DraftActivity();
        await h.Advance(4);
        Assert.True(h.Output!.Lines.Count == 1);
        await h.Advance(2.5);
        await h.SpokenLine(2);
    }

    [Fact]
    public async Task NothingCarriesOnWhilePausedAndResumeGoesOn()
    {
        var h = MakeHarness(talkerFallback: _ => ScriptedChatModel.Reply.Text("[STEP 1] Reads come first. They go to the cache."));
        await Begin(h);
        await h.SpokenLine(1);
        await h.Engine.Pause();
        Assert.True(await h.Read(e => e.Run) is null, "the early ask goes with the pause");
        await h.Advance(10);
        Assert.True(h.Output!.Lines.Count == 1);
        await h.Engine.Resume();
        await h.Advance(3.5);
        await h.SpokenLine(2);
    }

    [Fact]
    public async Task AWaitHoldsTheLessonUntilGoOn()
    {
        var h = MakeHarness();
        await Begin(h, "[WAIT]", "[STEP 1] Reads come first.");
        await h.Advance(3.5);
        Assert.True((await Lesson(h))?.WaitingForGoOn == true);
        var asked = h.Talker.RequestCount;
        await h.Advance(10);
        Assert.True(h.Talker.RequestCount == asked && h.Output!.Lines.Count == 1, "held: nothing asked");
        await h.Engine.GoOn();
        Assert.Contains("Reeds come first", await h.SpokenLine(2), StringComparison.Ordinal);
        Assert.True((await Lesson(h))?.WaitingForGoOn == false);
    }

    [Fact]
    public async Task HoldOnGetsAnOkayAndThenNothingUntilTheyAreBack()
    {
        var h = MakeHarness(mode: IOMode.TextInVoiceOut);
        await Begin(h, "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 3);
        h.Talker.Enqueue("Sure, take your time.");
        await h.Engine.CandidateTyped("Hold on, let me think about that.");
        await h.SpokenLine(3);
        var asked = h.Talker.RequestCount;
        await h.Advance(20);
        Assert.True(h.Talker.RequestCount == asked, "held after the okay");
        Assert.True((await Lesson(h))?.WaitingForGoOn == true);
        h.Talker.Enqueue("Right. [STEP 2] Now a read goes to the cache.");
        await h.Engine.GoOn();
        await h.SpokenLine(4);
    }

    [Fact]
    public async Task WhenTheWordsAreReadOnlyGoOnCarriesOn()
    {
        var h = MakeHarness(mode: IOMode.Text);
        h.Talker.Enqueue(Intro, "[STEP 1] Reads come first.");
        await h.Engine.Start();
        await Fakes.Eventually("opening shown", async () => await h.Phase() == Phase.Clarify);
        await h.Advance(300, step: 5);
        Assert.True(h.Talker.RequestCount == 1, "no carry-on and no silence nudge");
        Assert.True((await Lesson(h))?.WaitingForGoOn == true);
        await h.Engine.GoOn();
        await Fakes.Eventually("the stretch is shown", async () => (await Lesson(h))?.Current == 0);
        await h.Advance(10);
        Assert.True(h.Talker.RequestCount == 2, "it waits for Go on after each stretch");
    }

    // MARK: Interrupting

    [Fact]
    public async Task WordsInTheGapDropTheEarlyAsk()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first.", "A shard is one slice of the data.");
        await h.SpokenLine(1);
        await Fakes.Eventually("asked early", async () => await h.Read(e => e.Run?.IsEarlyCarryOn) == true);
        await h.Say("Wait, what is a shard here?", score: 0.95, speakingFor: 1);
        await h.Advance(2);
        Assert.Equal("A shard is one slice of the data.", await h.SpokenLine(2));
        Assert.DoesNotContain(h.Output!.Lines, l => l.Text.Contains("Reads come first", StringComparison.Ordinal));
        Assert.Contains(h.ReplyRecords, r => r.Trigger == "candidateTurn");
    }

    [Fact]
    public async Task ASoundWithNoWordsKeepsTheEarlyAsk()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first.");
        await h.SpokenLine(1);
        await Fakes.Eventually("asked early", async () => await h.Read(e => e.Run?.IsEarlyCarryOn) == true);
        var input = h.Input!;
        input.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        await Fakes.Eventually("turn", async () => await h.Read(e => e.Turn) is not null);
        await h.Advance(0.5);
        input.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        input.Send(new SpeechInputEvent.TurnScore(0.95, h.Clock.Now));
        input.Send(new SpeechInputEvent.Transcript("", h.Clock.Now - 0.5, h.Clock.Now));
        await h.Advance(1);
        await Fakes.Eventually("the turn ended", async () => await h.Read(e => e.Turn) is null);
        await h.Advance(2);
        // The queue held one stretch, taken by the early ask: had it been dropped, the ask again would have had nothing.
        Assert.Contains("Reeds come first", await h.SpokenLine(2), StringComparison.Ordinal);
        Assert.DoesNotContain(h.ReplyRecords, r => r.Trigger == "candidateTurn");
    }

    [Fact]
    public async Task AGotItInTheGapIsListeningNotATurn()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first.");
        await h.SpokenLine(1);
        await h.Say("Got it.", score: 0.95, speakingFor: 0.5);
        await h.Advance(4);
        Assert.Contains("Reeds come first", await h.SpokenLine(2), StringComparison.Ordinal);
        Assert.True(h.Talker.RequestCount == 2 || h.Talker.RequestCount == 3, "no reply to the okay itself");
        Assert.DoesNotContain(h.ReplyRecords, r => r.Trigger == "candidateTurn");
    }

    [Fact]
    public async Task AnOkayWhileTheAnswerIsWrittenStillGetsTheAnswer()
    {
        var h = MakeHarness(talkerFallback: r => ScriptedChatModel.Reply.Text(
            StateText(r).Contains("Carry on the lesson", StringComparison.Ordinal) ? "[WAIT]" : "A cache saves the trip to the store."));
        var gate = new Gate();
        await Begin(h, "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 3);
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("A cache saves the trip.", gate: gate));
        await h.Say("Why a cache here?", score: 0.95, speakingFor: 1);
        await h.Advance(1.5);
        await Fakes.Eventually("the answer is being written",
            async () => await h.Read(e => e.Run is { } r && r.Trigger == RunTrigger.CandidateTurn && !r.Speculative));
        await h.Say("Okay.", score: 0.95, speakingFor: 0.5);
        await h.Advance(2);
        Assert.Contains("A cache saves the trip to the store", await h.SpokenLine(3), StringComparison.Ordinal);   // answered, not stalled
    }

    [Fact]
    public async Task APickCancelledByACoughIsAskedAgain()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 3);
        h.Talker.Enqueue(ScriptedChatModel.Reply.Text("[STEP 3] Let's go to the hot key.", gate: new Gate()));
        h.Talker.Enqueue("[STEP 3] Going to what breaks first: the hot key.");
        await h.Engine.PickStep(3);
        var input = h.Input!;
        input.Send(new SpeechInputEvent.SpeechStarted(h.Clock.Now));
        await Fakes.Eventually("turn", async () => await h.Read(e => e.Turn) is not null);
        Assert.Null(await h.Read(e => e.Run));   // the cough cancelled the pick's request
        await h.Advance(0.5);
        input.Send(new SpeechInputEvent.Paused(h.Clock.Now));
        input.Send(new SpeechInputEvent.TurnScore(0.95, h.Clock.Now));
        input.Send(new SpeechInputEvent.Transcript("", h.Clock.Now - 0.5, h.Clock.Now));
        await h.Advance(1);
        Assert.Contains("the hot key", await h.SpokenLine(3), StringComparison.Ordinal);
        Assert.Equal(2, h.Talker.Requests.Count(r => StateText(r).Contains("They picked step 3", StringComparison.Ordinal)));
        await Fakes.Eventually("there", async () => (await Lesson(h))?.Current == 2);
        Assert.Null(await h.Read(e => e.Walk?.PickedPending));
    }

    [Fact]
    public async Task ALongStretchIsCutAtASentenceAndTheNextGoesOnFromWhatWasHeard()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first. They go to the cache. The cache holds the hot keys. A miss goes to the "
            + "store. The store is slow. That is the cost of a miss. So we warm the cache.");
        await h.Advance(3.25);
        var line = await h.SpokenLine(2);
        Assert.EndsWith("A miss goes to the store.", line, StringComparison.Ordinal);   // four sentences, ending where one did
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount >= 3);
        var history = string.Join("\n", h.TalkerRequests[2].Messages.Select(m => m.Text));
        Assert.True(history.Contains("A miss goes to the store.", StringComparison.Ordinal) && !history.Contains("The store is slow.", StringComparison.Ordinal));
    }

    // MARK: The step

    [Fact]
    public async Task TheCursorMovesOnlyWhenTheLineWasHeard()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await Begin(h, "[STEP 1] Reads come first.", "[STEP 2] A read goes to the cache. It is fast.",
            "[STEP 2] A read goes to the cache. It is fast.");
        var output = h.Output!;
        await h.Advance(3.25);
        await Fakes.Eventually("stretch one fed", () => output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        Assert.Equal(0, (await Lesson(h))?.Current);   // the list follows the line as it sounds
        Assert.Null(await h.Read(e => e.Walk?.Current));   // not heard yet
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually("heard", async () => (await Lesson(h))?.Current == 0);

        // Cut before a word of it was heard: the learner stays on the step they heard.
        await h.Advance(3.25);
        await Fakes.Eventually("stretch two fed", () => output.Lines.Count == 3 && output.Lines[2].FeedFinished);
        await h.Engine.Pause();
        await Fakes.Eventually("line closed", async () => await h.Read(e => e.Utterance) is null);
        Assert.Equal(0, (await Lesson(h))?.Current);

        // Cut after some of it was heard: the step moves.
        await h.Engine.Resume();
        await h.Advance(3.25);
        await Fakes.Eventually("stretch two again", () => output.Lines.Count == 4 && output.Lines[3].FeedFinished);
        output.Start(output.Lines[3].Id);
        output.Progress(output.Lines[3].Id, heard: "A read goes to the cache.");
        await Fakes.Eventually("progress seen", async () => await h.Read(e => e.Utterance?.HeardSpoken.Length > 0) == true);
        await h.Engine.Pause();
        await Fakes.Eventually("moved", async () => (await Lesson(h))?.Current == 1);
        Assert.Equal([1, 2], Steps(h));
    }

    [Fact]
    public async Task TheListFollowsTheLinePlayingAndTheStepIsLoggedAsItStarts()
    {
        var h = MakeHarness(outputMode: FakeSpeechOutput.Mode.Manual);
        await Begin(h, "[STEP 1] Reads come first. They go to the cache.");
        var output = h.Output!;
        output.HoldStarts();
        await h.Advance(3.25);
        await Fakes.Eventually("stretch one fed", () => output.Lines.Count == 2 && output.Lines[1].FeedFinished);
        Assert.Null((await Lesson(h))?.Current);   // not sounding yet
        Assert.Empty(Steps(h));
        output.Start(output.Lines[1].Id);
        await Fakes.Eventually("the list follows the line", async () => (await Lesson(h))?.Current == 0);
        Assert.Null(await h.Read(e => e.Walk?.Current));   // the teacher's cursor waits for heard words
        Assert.Equal([1], Steps(h));
        output.Complete(output.Lines[1].Id);
        await Fakes.Eventually("heard", async () => await h.Read(e => e.Walk?.Current) == 0);
        Assert.Equal([1], Steps(h));   // logged once
    }

    [Fact]
    public async Task ABareStepTagToATypedQuestionAsksAgainInsteadOfHolding()
    {
        var h = MakeHarness(mode: IOMode.TextInVoiceOut);
        await Begin(h, "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 3);
        h.Talker.Enqueue("[STEP 2]", "[STEP 2] A read goes to the cache first.");
        await h.Engine.CandidateTyped("And the reads?");
        await h.Advance(3);
        await Fakes.Eventually("asked again", () => h.Talker.Requests.Any(r => StateText(r).Contains("Your last reply was only a step tag", StringComparison.Ordinal)));
        Assert.False((await Lesson(h))?.WaitingForGoOn);
        Assert.Contains("A reed goes to the cache", await h.SpokenLine(3), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABareStepTagAsksAgainForWords()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1]", "[STEP 1] Reads come first. They go to the cache.");
        await h.Advance(3.25);
        await Fakes.Eventually("asked again", () => h.Talker.RequestCount >= 3);
        Assert.Contains("Your last reply was only a step tag", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        await h.Advance(0.5);
        Assert.Contains("Reeds come first", await h.SpokenLine(2), StringComparison.Ordinal);
        Assert.Equal(0, (await Lesson(h))?.Current);
    }

    [Fact]
    public async Task EmptyCarryOnsTwiceInARowHoldTheLesson()
    {
        var h = MakeHarness(talkerFallback: _ => ScriptedChatModel.Reply.Text("[STEP 1]"));
        await Begin(h);
        await h.Advance(7);
        // The second empty reply comes back off the engine's scheduler: wait for the hold rather than race it.
        await Fakes.Eventually("held", async () => (await Lesson(h))?.WaitingForGoOn == true);
        var asked = h.Talker.RequestCount;
        Assert.True(asked == 3, "the opening, then one ask and one ask again");
        await h.Advance(10);
        Assert.True(h.Talker.RequestCount == asked);
    }

    [Fact]
    public async Task AStepOutOfRangeIsIgnoredAndTheTeacherIsTold()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 9] Reads come first.", "[STEP 1] Right, the first step. Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        Assert.Null((await Lesson(h))?.Current);
        await h.Advance(3.25);
        await h.SpokenLine(3);
        Assert.Contains("Your tag [STEP 9] named no step of this lesson", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        Assert.Equal(0, (await Lesson(h))?.Current);
    }

    [Fact]
    public async Task TheTeacherIsToldOfABadTagUntilAReplyAskedWithItIsHeard()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 9] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 3);
        Assert.Contains("named no step", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        // Their question drops that request unheard: the answer's request tells it again.
        h.Talker.Enqueue("A shard is one slice of the data.", "[STEP 1] Right, the first step.");
        await h.Say("Wait, what is a shard here?", score: 0.95, speakingFor: 1);
        await h.Advance(2);
        await h.SpokenLine(3);
        var answer = h.Talker.Requests.Last(r => !StateText(r).Contains("Carry on the lesson", StringComparison.Ordinal));
        Assert.Contains("named no step", StateText(answer), StringComparison.Ordinal);
        Assert.Null(await h.Read(e => e.Walk?.OutOfRange));   // told and heard
    }

    [Fact]
    public async Task PickingAStepGoesThere()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first. They go to the cache.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 3);
        var asked = h.Talker.RequestCount;
        await h.Engine.PickStep(9);
        Assert.True(h.Talker.RequestCount == asked, "no such step");
        h.Talker.Enqueue("[STEP 3] Let's go to what breaks first. The hot key.");
        await h.Engine.PickStep(3);
        await Fakes.Eventually("asked", () => h.Talker.Requests.Any(r => StateText(r).Contains("They picked step 3", StringComparison.Ordinal)));
        await Fakes.Eventually("there", async () => (await Lesson(h))?.Current == 2);
        Assert.Contains("[STEP 3]", StateText(h.Talker.Requests.Last(r => StateText(r).Contains("They picked step 3", StringComparison.Ordinal))), StringComparison.Ordinal);
    }

    // MARK: Ending

    [Fact]
    public void TheLessonsVerdicts()
    {
        var guards = new PhaseGuards(new PhaseGuardSettings());
        static PhaseFacts Facts(bool recap = false, bool stop = false) =>
            new(phase: Phase.Approach, elapsed: 600, total: 2700, phaseStartedAt: 0, plan: TimePlan.Standard45,
                timeLimits: new TimeLimitSettings(), askedToStop: stop, untimed: true, designing: true, walking: true, atRecap: recap);
        foreach (var tag in new[] { ControlTag.ToCoding, ControlTag.ToTesting, ControlTag.ToFollowUps, ControlTag.ToWrapUp })
        {
            Assert.Equal(new PhaseVerdict.Refuse(PhaseGuards.WalkMovesBySteps), guards.Verdict(tag, Facts(recap: true)));
        }
        Assert.Equal(new PhaseVerdict.Refuse(PhaseGuards.LessonNotOver), guards.Verdict(ControlTag.End, Facts()));
        Assert.Equal(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(recap: true)));
        Assert.Equal(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(stop: true)));
        Assert.Null(guards.Note(Facts()));   // no "Not yet:" lines
    }

    [Fact]
    public void ALearnersGoodbyeEndsTheLessonButNotAnInterview()
    {
        var guards = new PhaseGuards(new PhaseGuardSettings());
        foreach (var said in new[] { "Thanks, Sam. Bye for now.", "I think I need to stop here.", "Okay, see you next time!", "Goodbye.",
                      "We ran out of time, so thanks.", "Let's leave the viral video as the one to pick up next time.",
                      "We're almost out of time, so I'll stop there.", "Is there anything I should write down before we finish?", "Thanks, I'm fine to wrap up now, I'm running low on time." })
        {
            Assert.True(guards.SaysGoodbye(said), said);
        }
        foreach (var said in new[] { "I need to stop and think about the copies.", "What does bye mean in the protocol?", "Where should the loop stop here?" })
        {
            Assert.False(guards.SaysGoodbye(said), said);
        }
        static PhaseFacts Facts(bool walking) =>
            new(phase: Phase.Approach, elapsed: 600, total: 2700, phaseStartedAt: 0, plan: TimePlan.Standard45,
                timeLimits: new TimeLimitSettings(), saidGoodbye: true, untimed: true, designing: true, walking: walking);
        Assert.Equal(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(walking: true)));
        Assert.NotEqual(new PhaseVerdict.Accept(), guards.Verdict(ControlTag.End, Facts(walking: false)));   // an interview's [END] doesn't take a goodbye
        Assert.Contains("don't ask them where to go next", PhaseGuards.LessonNotOver);
    }

    [Fact]
    public async Task AnEarlyEndIsAskedAgainAndTheRecapEndsTheLesson()
    {
        var h = MakeHarness();
        await Begin(h, "[END] Thanks, that's all.", "[STEP 1] Sorry, on we go. Reads come first.",
            "[STEP 5] To sum up, reads go to the cache and the hot key breaks first. Good work today. [END]");
        await h.Advance(3.25);
        await Fakes.Eventually("asked again", () => h.Talker.RequestCount >= 3);
        Assert.Contains("the lesson isn't over", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        await h.Advance(0.5);
        await h.SpokenLine(2);
        Assert.False(await h.Read(e => e.Ended));
        await h.Advance(3.25);
        await h.SpokenLine(3);
        await Fakes.Eventually("ended at the recap", async () => await h.Read(e => e.Ended));
        Assert.Equal(EndReason.Completed, await h.Read(e => e.EndedBecause));
        Assert.Equal([1, 5], Steps(h));
    }

    [Fact]
    public async Task AMoveTagIsRefusedInAWalkthrough()
    {
        var h = MakeHarness();
        await Begin(h, "[TO_DESIGN] Let's draw it.", "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await Fakes.Eventually("asked again", () => h.Talker.RequestCount >= 3);
        Assert.Contains("a walkthrough moves by its steps", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        await h.Advance(0.5);
        Assert.Contains("Reeds come first", await h.SpokenLine(2), StringComparison.Ordinal);
    }

    // MARK: What the teacher reads

    [Fact]
    public async Task TheLessonLineSaysWhereTheLessonIsAndWhatComesNext()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 2] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        var line = await h.Read(e => e.LessonLine());
        Assert.NotNull(line);
        Assert.StartsWith("Lesson: step 2 of 5, \"What must it do?\". Its goal: Names the reads and the writes. "
            + "Its figures: flow:start. Pace: 0:0", line, StringComparison.Ordinal);
        Assert.EndsWith(" on this step, on plan. No check-in on this step: don't ask whether they have questions. "
            + "Next: step 3, \"Where does a read go?\", opened with [STEP 3].", line, StringComparison.Ordinal);
        Assert.EndsWith(".", OutputFilter.FallbackLine(Phase.Approach, walking: true), StringComparison.Ordinal);   // a walkthrough's stock line asks nothing
        Assert.DoesNotContain("?", StockLines.Walkthrough.IntroFallback, StringComparison.Ordinal);
    }

    // MARK: A DSA or SQL walkthrough: the outline built by code, the code step's shown solution, and Your turn.

    private static readonly BoardData RunsBoard = new(JSONValue.Parse("""
        {"example": {"id": "ex1"}, "runs": [
            {"solution": "adjacent", "test": "ex1", "steps": 3, "wrong": true},
            {"solution": "set", "test": "zero-k", "steps": 2},
            {"solution": "set", "test": "ex1", "steps": 3}]}
        """));

    [Fact]
    public void ACodingOutlineIsBuiltFromTheLadderSlowestFirst()
    {
        var outline = LessonOutline.Of(Fixtures.Dossier);
        Assert.NotNull(outline);
        Assert.Equal(["The idea on a small example", "All pairs", "Seen set", "A tempting wrong idea", "The code", "Cost and edge cases",
                      "A variant", "Recap"],
                     outline.Steps.Select(s => s.Title));
        Assert.True(outline.CodeStep == 4 && outline.Steps[4].IsCode && outline.Steps[^1].IsRecap);
        Assert.True(outline.Steps[2].Ask.Contains("key insight") && outline.Steps[1].Ask.Contains("too slow"));
        Assert.Equal("the wrong approach [adjacent]", outline.Steps[3].Material);
        Assert.StartsWith("class Solution", LessonOutline.Solution(Fixtures.CodingWalkDossier, CodeLanguage.Java), StringComparison.Ordinal);
        Assert.Null(LessonOutline.Solution(Fixtures.Dossier, CodeLanguage.Cpp));   // no C++ in the fixture
    }

    [Fact]
    public void ARecordedRunOfTheBestApproachIsWatchedOnTheExample()
    {
        var outline = LessonOutline.Of(Fixtures.Dossier, RunsBoard);
        Assert.NotNull(outline);
        Assert.Equal("Watch it run", outline.Steps[3].Title);
        Assert.Equal("the recorded run of [set] on [ex1]", outline.Steps[3].Material);   // the example's run, not a wrong one
    }

    [Fact]
    public void AWrongIdeaGetsItsRecordedCaseAndRunSoNoNumberIsWorkedOut()
    {
        var d = Fixtures.Dossier;
        d.WrongApproaches[0].Test = "ex1";
        var board = new BoardData(RunsBoard.Facts, runs: [JSONValue.Parse("""
            {"solution": "adjacent", "test": "ex1", "args": {"k": 2, "nums": [1, 5, 3]}, "expected": true,
             "trace": {"format": 1, "solution": "adjacent", "test": "ex1", "frames": [], "result": false}}
            """)]);
        var step = LessonOutline.Of(d, board)!.Steps[4];
        Assert.Equal("A tempting wrong idea", step.Title);
        Assert.Equal("the wrong approach [adjacent] and the recorded run of [adjacent] on [ex1]", step.Material);
        Assert.EndsWith("The case that breaks it: one, five, three with k equal to two. Recorded on that case "
            + "(nums = [1,5,3], k = 2): the right answer is true, and this idea returns false.", step.Goal, StringComparison.Ordinal);
    }

    [Fact]
    public void AWrongIdeaWithNoRecordedRunStillGetsItsTestsInputAndAnswer()
    {
        var d = Fixtures.Dossier;
        d.WrongApproaches[0].Test = "ex1";
        var step = LessonOutline.Of(d)!.Steps[3];
        Assert.Equal("the wrong approach [adjacent]", step.Material);   // no run to point at
        // What the idea returns is said only from a recorded run.
        Assert.EndsWith("with k equal to two. Recorded on that case (nums = [1,5,3], k = 2): the right answer is true.", step.Goal, StringComparison.Ordinal);
        d.Tests[0].Args = [JSONValue.Parse("[" + string.Join(",", Enumerable.Range(0, 200)) + "]"), JSONValue.Parse("2")];
        Assert.EndsWith("with k equal to two", LessonOutline.Of(d)!.Steps[3].Goal, StringComparison.Ordinal);   // too long to say: left out
        Assert.EndsWith("with k equal to two", LessonOutline.Of(Fixtures.Dossier)!.Steps[3].Goal, StringComparison.Ordinal);   // a dossier saved before has no test
    }

    /// An every-pair run on [3, 7, 2], stepped by the outer loop, as the recorder writes it: one step is wall `left` against
    /// every later wall.
    private static readonly BoardData PairsRunBoard = new(JSONValue.Parse("""
        {"example": {"id": "ex1"}, "runs": [{"solution": "brute", "test": "ex1", "steps": 3}, {"solution": "set", "test": "ex1", "steps": 3}]}
        """), runs: [JSONValue.Parse("""
        {"solution": "brute", "test": "ex1", "walk": {"steps": "loop", "loop": 0},
         "trace": {"format": 1, "solution": "brute", "test": "ex1", "result": 4, "frames": [
            {"line": 2, "enter": {"fn": "pairs", "text": "pairs([3, 7, 2])", "args": [["heights", {"$": "o1"}]]},
             "new": {"o1": {"kind": "list", "items": [3, 7, 2]}}, "set": {"best": 0}},
            {"line": 3, "set": {"n": 3}},
            {"line": 4, "loop": 0, "set": {"left": 0}},
            {"line": 5, "loop": 0, "of": 1, "set": {"right": 1}},
            {"line": 6, "set": {"best": 3}},
            {"line": 5, "loop": 1, "of": 1, "set": {"right": 2}},
            {"line": 6, "set": {"best": 4, "o1[0]": 9}},
            {"line": 4, "loop": 1, "set": {"left": 1}},
            {"line": 5, "loop": 0, "of": 1, "set": {"right": 2}},
            {"line": 6, "set": {"best": 4}},
            {"line": 4, "loop": 2, "set": {"left": 2}},
            {"line": 7, "exit": 4}]}}
        """)]);

    /// Tally's test as the Python recorder writes it (jobs/verify/test_recorder.py's Tally): a step is a call the test makes.
    private static readonly BoardData TallyRunBoard = new(JSONValue.Parse("""
        {"example": {"id": "ex1"}, "runs": [{"solution": "keep", "test": "ex1", "steps": 4}]}
        """), runs: [JSONValue.Parse("""
        {"solution": "keep", "test": "ex1", "walk": {"steps": "call"},
         "trace": {"format": 1, "solution": "keep", "test": "ex1", "entry": "Tally", "result": [null, null, null, 7], "frames": [
            {"line": 3, "enter": {"fn": "__init__", "text": "Tally()", "args": [["self", {"$": "o1"}]]},
             "new": {"o1": {"kind": "object", "type": "Tally", "fields": {}}, "o2": {"kind": "list", "items": []}}, "set": {"o1.seen": {"$": "o2"}}},
            {"line": 4, "set": {"o1.count": 0}, "exit": null},
            {"line": 7, "enter": {"fn": "add", "text": "add(2)", "args": [["self", {"$": "o1"}], ["x", 2]]}, "set": {"o2[0]": 2}, "read": ["x"]},
            {"line": 8, "set": {"o1.count": 1}, "exit": null},
            {"line": 7, "enter": {"fn": "add", "text": "add(5)", "args": [["self", {"$": "o1"}], ["x", 5]]}, "set": {"o2[1]": 5}, "read": ["x"]},
            {"line": 8, "set": {"o1.count": 2}, "exit": null},
            {"line": 11, "enter": {"fn": "total", "text": "total()", "args": [["self", {"$": "o1"}]]}, "set": {"s": 0}},
            {"line": 12, "loop": 0, "set": {"x": 2}, "read": ["o1.seen"]},
            {"line": 13, "set": {"s": 2}, "read": ["x"]},
            {"line": 12, "loop": 1, "set": {"x": 5}, "read": ["o1.seen"]},
            {"line": 13, "set": {"s": 7}, "read": ["x"]},
            {"line": 12, "read": ["o1.seen"]},
            {"line": 14, "read": ["s"], "exit": 7}]}}
        """)]);

    [Fact]
    public void AClassRunIsGivenACallTheTestMakesAStep()
    {
        var text = LessonOutline.RunSteps("keep", "ex1", TallyRunBoard);
        Assert.Equal("One step is one call the test makes. Step 1: calls Tally(), self.count 0. Step 2: calls add(2), self.seen[0] 2, "
            + "self.count 1. Step 3: calls add(5), self.seen[1] 5, self.count 2. Step 4: calls total(), x 5, s 7, total returns 7. "
            + "The calls return [null,null,null,7].", text);
    }

    [Fact]
    public void ARunIsGivenStepByStepWithWhatOneStepCovers()
    {
        var text = LessonOutline.RunSteps("brute", "ex1", PairsRunBoard);
        Assert.Equal("One step is one pass of the loop that sets left, with every pass of the loop inside it. Before step 1: "
            + "best 0, n 3. Step 1: left 0, right 2, best 4, heights[0] 9. Step 2: left 1, right 2, best 4. Step 3: left 2. "
            + "It returns 4.", text);
        var miscounted = PairsRunBoard with { Facts = JSONValue.Parse("""{"runs": [{"solution": "brute", "test": "ex1", "steps": 2}]}""") };
        Assert.Null(LessonOutline.RunSteps("brute", "ex1", miscounted));   // never numbers that may be wrong
        Assert.Null(LessonOutline.RunSteps("set", "ex1", PairsRunBoard));   // no stored run
    }

    [Fact]
    public void EachApproachSaysHowMuchToShowAndItsCost()
    {
        var outline = LessonOutline.Of(Fixtures.Dossier, PairsRunBoard)!;
        var slow = outline.Steps[1];
        var best = outline.Steps[2];
        Assert.Equal("the ladder's [brute] and its recorded run on [ex1]", slow.Material);
        Assert.StartsWith("One step is one pass of the loop that sets left", slow.Run, StringComparison.Ordinal);
        Assert.Equal("Try everything. Run it on the example: two or three steps, then step end and its answer. Its time "
            + "O(n^2) and space O(1): say each in plain words, then as written (\"... written O(n^2)\"), never in words alone; "
            + "the note \"O(n^2) time, O(1) space\".", slow.Goal);
        Assert.True(best.Goal.Contains("call it by its short name", StringComparison.Ordinal)
                    && !best.Goal.Contains("Look up the partner", StringComparison.Ordinal));   // the idea was said in full in the opening
        Assert.True(best.Goal.Contains("Work only its first two moves by hand", StringComparison.Ordinal)
                    && best.Goal.Contains("never the reason again", StringComparison.Ordinal));   // Watch it run passes them and takes it to the end
        Assert.Contains("add only what the small example could not show", best.Goal, StringComparison.Ordinal);   // the reason where the method needs it
        var watch = outline.Steps[3];
        Assert.True(watch.Title == "Watch it run" && watch.Run is null);   // listed, but no stored run to spell out
        Assert.True(watch.Goal.Contains("Its first two moves were worked by hand in that step: say so in one short line (\"the first two "
                + "moves we did by hand\")", StringComparison.Ordinal)
            && watch.Goal.Contains("`step 2` and no words of their own, then narrate from step 3", StringComparison.Ordinal));   // passed in one line, the run goes on from the next
        var cost = outline.Steps.First(s => s.Title == "Cost and edge cases");
        Assert.StartsWith("Time O(n) and space O(n), each in plain words then as written, against All pairs, O(n^2) "
            + "time and O(1) space. The reason for its time", cost.Goal, StringComparison.Ordinal);
        Assert.EndsWith("each tied to the idea by its short name, never its reason again.", cost.Goal, StringComparison.Ordinal);
        Assert.Equal("Sort externally, then two pointers. When an approach the lesson already taught answers it, say so in one line, "
            + "naming it, and add only what is new: never derive it again. It is the lesson's one follow-up: never say more follow.",
            outline.Steps.First(s => s.Title == "A variant").Goal);
        Assert.EndsWith("by its short name, never its reason again.", outline.Steps.First(s => s.Title == "The code").Goal, StringComparison.Ordinal);
        var recap = outline.Steps[^1];
        Assert.True(recap.IsRecap);
        Assert.Equal("Names the pattern, the key insight in full once more, the trap to avoid, each approach's time and space as "
            + "written (All pairs, O(n^2) time and O(1) space; Seen set, O(n) time and O(n) space), and the one idea to keep.", recap.Goal);   // each approach's cost, from the ladder
        var hand = LessonOutline.Of(Fixtures.Dossier)!;
        Assert.True(hand.Steps[1].Goal.Contains("Work two or three of its moves by hand", StringComparison.Ordinal) && hand.Steps[1].Run is null);
    }

    private static BoardData RunOfSetWith(int? steps) =>
        PairsRunBoard with { Facts = JSONValue.Parse("{\"example\": {\"id\": \"ex1\"}, \"runs\": [{\"solution\": \"set\", \"test\": \"ex1\""
            + (steps is { } n ? $", \"steps\": {n}" : "") + "}]}") };

    [Fact]
    public void TheMovesWorkedByHandAreAsManyAsTheRunCanSpare()
    {
        Assert.Equal(2, LessonOutline.HandMoves("set", "ex1", RunOfSetWith(5)));
        Assert.Equal(1, LessonOutline.HandMoves("set", "ex1", RunOfSetWith(2)));
        Assert.Equal(0, LessonOutline.HandMoves("set", "ex1", RunOfSetWith(1)));
        Assert.Equal(2, LessonOutline.HandMoves("set", "ex1", RunOfSetWith(null)));   // unknown: two
        var one = LessonOutline.Of(Fixtures.Dossier, RunOfSetWith(2))!;
        Assert.True(one.Steps[2].Goal.Contains("Work only its first move by hand", StringComparison.Ordinal)
                    && one.Steps[3].Goal.Contains("Its first move was worked by hand", StringComparison.Ordinal));
        var none = LessonOutline.Of(Fixtures.Dossier, RunOfSetWith(1))!;
        Assert.True(none.Steps[2].Goal.Contains("Leave its run to the next step.", StringComparison.Ordinal)
                    && !none.Steps[3].Goal.Contains("by hand", StringComparison.Ordinal));
    }

    [Fact]
    public void AWrongIdeaWithARunGoesStraightToIt()
    {
        var d = Fixtures.Dossier;
        d.WrongApproaches[0].Test = "ex1";
        var step = LessonOutline.Of(d, RunsBoard)!.Steps[4];
        Assert.StartsWith(LessonOutline.StraightToTheRun + "Misses pairs", step.Goal, StringComparison.Ordinal);
        var byHand = LessonOutline.Of(d)!.Steps[3];
        Assert.StartsWith("Misses pairs", byHand.Goal, StringComparison.Ordinal);   // no run: worked by hand
    }

    [Fact]
    public void AStepsRunIsInTheLessonList()
    {
        var text = DossierRenderer.LessonText(LessonOutline.Of(Fixtures.Dossier, PairsRunBoard)!);
        Assert.Contains("   Teaches: the ladder's [brute] and its recorded run on [ex1]\n   Its run: One step is one pass", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABoardMovedByTheTeachersOwnCuesIsToldAsNoMistake()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first.", "A shard is one slice of the data.");
        await h.SpokenLine(1);
        await Fakes.Eventually("asked early", async () => await h.Read(e => e.Run?.IsEarlyCarryOn) == true);
        var ours = Fixtures.BoardPicture(1);
        ours.ByCandidate = false;
        await h.Engine.BoardChanged(ours);
        await h.Advance(4);
        await Fakes.Eventually("asked again, told why", () => h.TalkerRequests.Any(r =>
            StateText(r).Contains("the board moved by the cues of your own last reply", StringComparison.Ordinal)));
    }

    [Fact]
    public void NoWrongIdeaMeansNoTrapStepAndTheLadderIsAtMostFour()
    {
        var d = Fixtures.Dossier;
        d.WrongApproaches = [];
        d.FollowUps = [];
        var b = d.SolutionLadder[0];
        d.SolutionLadder = [.. Enumerable.Range(1, 5).Select(i => b with { Id = $"slow{i}", Name = $"Slow {i}" }), d.SolutionLadder[1]];
        var outline = LessonOutline.Of(d);
        Assert.NotNull(outline);
        Assert.Equal(["The idea on a small example", "Slow 1", "Slow 4", "Slow 5", "Seen set", "The code", "Cost and edge cases", "Recap"],
                     outline.Steps.Select(s => s.Title));
    }

    [Fact]
    public void ASQLOutlineEndsOnTheQueryAndItsNulls()
    {
        var outline = LessonOutline.Of(Fixtures.SqlWalkDossier);
        Assert.NotNull(outline);
        Assert.Equal(["The idea on a small example", "A subquery per row", "Group and filter", "A tempting wrong idea", "The query",
                      "NULLs, ties and empty groups", "Recap"], outline.Steps.Select(s => s.Title));
        Assert.Contains("seen on a few rows", outline.Steps[0].Ask, StringComparison.Ordinal);
        Assert.Null(LessonOutline.Of(Fixtures.SqlDossier));   // no ladder, no outline
    }

    [Fact]
    public async Task TheCodeIsInTheLessonLineOnlyWhenNextOrOnScreen()
    {
        var h = MakeHarness(dossier: Fixtures.CodingWalkDossier);
        await Begin(h, "[STEP 2] All pairs checks every pair.", "[STEP 4] A tempting idea is to sort.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await h.Advance(3.25);
        await h.SpokenLine(3);
        Assert.DoesNotContain("Next is the code", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);   // two steps away: no code
        await Fakes.Eventually("asked again", () => h.Talker.RequestCount == 4);
        var state = StateText(h.TalkerRequests[3]);
        Assert.True(state.Contains("Next is the code") && state.Contains("seen = set()"));
        Assert.Equal(4, (await Lesson(h))?.CodeStep);
    }

    private static bool NoCodeSnapshot(Harness h) => !h.Sink.Events.Any(e => e.Kind is SessionEvent.KindType.Code);

    [Fact]
    public async Task TheShownSolutionIsNotTheirsAndCannotRun()
    {
        var h = MakeHarness(dossier: Fixtures.CodingWalkDossier);
        await Begin(h);
        Assert.Contains("seen = set()", await h.Engine.SolutionCode(CodeLanguage.Python), StringComparison.Ordinal);
        await h.Engine.ShowSolution(CodeLanguage.Python);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    seen = set()\n");
        Assert.True(await h.Read(e => e.Code) == "" && NoCodeSnapshot(h));
        Assert.Null(await h.Engine.RunTests());
        Assert.Empty(h.Runner.RunTestCounts);   // Run is refused
        Assert.Equal(CodeLanguage.Python, (await Lesson(h))?.CodeShown);
        await h.Engine.LanguageChanged(CodeLanguage.Java, "class Solution {}", "");
        Assert.Equal(CodeLanguage.Java, (await Lesson(h))?.CodeShown);   // a switch shows the solution in the new language
        Assert.True(await h.Read(e => e.Code) == "" && NoCodeSnapshot(h));
    }

    [Fact]
    public async Task YourTurnHandsOverAndTheLessonBecomesTodays()
    {
        var h = MakeHarness(dossier: Fixtures.CodingWalkDossier);
        await Begin(h, "[STEP 5] Now the code, on your screen.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await h.Engine.ShowSolution(CodeLanguage.Python);
        h.Talker.Enqueue("It's yours now. I'll stay out of the way.");
        await h.Engine.YourTurn();
        Assert.Equal(Phase.Coding, await h.Phase());
        var progress = await Lesson(h);
        Assert.True(progress?.YourTurn == true && progress.CodeShown is null);
        Assert.False(await Walking(h));
        Assert.True(await h.Read(e => e.Settings.ThinkerSchedule.Enabled));
        await Fakes.Eventually("handed over", () => h.Talker.Requests.Any(r => StateText(r).Contains("They chose to write it themselves")));
        await h.Advance(3);
        Assert.True(h.Thinker.RequestCount >= 1);   // the thinker starts
        Assert.Contains("Now the code, on your screen", string.Concat(h.Thinker.Requests[0].Messages.Select(m => m.Text)), StringComparison.Ordinal);
        await h.Engine.CodeChanged("def has_pair_with_gap(nums, k):\n    return False\n");
        Assert.Contains("return False", await h.Read(e => e.Code), StringComparison.Ordinal);   // their code counts now
        var asked = h.Talker.RequestCount;
        await h.Advance(10);
        Assert.Equal(asked, h.Talker.RequestCount);   // nothing carries on by itself
        Assert.Contains("Lesson: your turn.", StateText(h.TalkerRequests[^1]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheTeachersYourTurnTagHandsOverToo()
    {
        var h = MakeHarness(dossier: Fixtures.CodingWalkDossier);
        await Begin(h, "[YOUR_TURN] Sure, it's yours. The starter code is back.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        Assert.True((await Lesson(h))?.YourTurn);
        Assert.Equal(Phase.Coding, await h.Phase());
        var design = MakeHarness();
        await Begin(design, "[YOUR_TURN] Sure.");
        await design.Advance(3.25);
        await design.SpokenLine(2);
        Assert.False((await Lesson(design))?.YourTurn);   // a design lesson has no code to hand over
    }

    [Fact]
    public void TheYourTurnTagParses()
    {
        var p = new TalkerReplyParser();
        var output = p.Feed("[YOUR_TURN] It's yours.").Concat(p.Finish()).ToList();
        Assert.Equal(new TalkerReplyParser.Output.Tag(ControlTag.YourTurn), output[0]);
        Assert.Equal(ControlTag.YourTurn, ControlTag.Loose("your turn"));
        Assert.Null(ControlTag.YourTurn.TargetPhase);
    }

    [Fact]
    public async Task AStepThatRunsLongIsToldToFinish()
    {
        var settings = new EngineSettings();
        settings.Silence.WalkStepTarget = 2;
        var h = MakeHarness(settings: settings, talkerFallback: _ => ScriptedChatModel.Reply.Text("They go to the cache."));
        await Begin(h, "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        Assert.Contains("on this step, on plan.", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(5);
        var behind = await h.Read(e => e.LessonLine());
        Assert.Contains("behind the plan. Take this step to its end with one stretch fewer", behind, StringComparison.Ordinal);
        Assert.Contains("keep every new word's meaning and every number's working", behind, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ALessonWellBehindKeepsEveryRemainingStepShort()
    {
        var settings = new EngineSettings();
        settings.Silence.WalkStepTarget = 2;
        settings.Silence.WalkCheckInEvery = 1;
        var h = MakeHarness(settings: settings);
        await Begin(h, "[STEP 1] Reads come first. Any questions so far?", "[STEP 2] Now a read goes to the cache.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        Assert.DoesNotContain("well behind", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(5.25);
        await h.SpokenLine(3);
        var line = await h.Read(e => e.LessonLine());
        Assert.Contains("on this step, well behind the plan as a whole. From here, teach each step's main idea", line, StringComparison.Ordinal);
        Assert.Contains("at most one stretch a step; never cut an explanation short, skip a word's meaning", line, StringComparison.Ordinal);
        Assert.Contains("They may ask as much as they like", line, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ACheckInIsAllowedOnlyEverySoManySteps()
    {
        var settings = new EngineSettings();
        settings.Silence.WalkCheckInEvery = 2;
        var h = MakeHarness(settings: settings);
        await Begin(h, "[STEP 1] Reads come first. Any questions so far?", "[STEP 2] Now a read goes to the cache.",
            "[STEP 3] The hot key breaks first. Any questions so far?", "Recap.");
        await h.Advance(3.25);
        Assert.Equal("Reeds come first.", await h.SpokenLine(2)); // never on the first step: the check-in isn't said
        Assert.Contains("No check-in on this step", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(3.25);
        await h.SpokenLine(3);
        Assert.Contains("You may end this step's last stretch with a plain", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(3.25);
        Assert.EndsWith("Any questions so far?", await h.SpokenLine(4), StringComparison.Ordinal); // two steps on, the check-in is said
        Assert.Contains("No check-in on this step", await h.Read(e => e.LessonLine()), StringComparison.Ordinal); // once a step
    }

    // MARK: Short answers and closing questions

    [Fact]
    public async Task AShortTurnGetsAShortAnswerAndAStepItOpensTheFullStretch()
    {
        var h = MakeHarness(mode: IOMode.TextInVoiceOut);
        await Begin(h, "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 3);
        h.Talker.Enqueue("Yes. The cache answers it first. Then the store. And the store is slow.");
        await h.Engine.CandidateTyped("So a read hits the cache, right?");
        await h.Advance(1);
        Assert.Equal("Yes. The cache answers it first. Then the store.", await h.SpokenLine(3)); // three sentences to a short turn
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 5);
        h.Talker.Enqueue("Not quite. The cache answers it first. Then the store. And the store is slow.");
        await h.Engine.CandidateTyped("I thought every single read went straight to the store and never anywhere else first?");
        await h.Advance(1);
        Assert.EndsWith("And the store is slow.", await h.SpokenLine(4), StringComparison.Ordinal); // a longer turn: the stretch's caps
        await Fakes.Eventually("the next stretch asked", () => h.Talker.RequestCount == 7);
        h.Talker.Enqueue("[STEP 2] Sure. A read goes to the cache. It is fast. It is near.");
        await h.Engine.CandidateTyped("Skip ahead, please.");
        await h.Advance(1);
        Assert.EndsWith("It is near.", await h.SpokenLine(5), StringComparison.Ordinal); // a reply that opens a step is the lesson
    }

    [Fact]
    public async Task AStretchNeverEndsOnAQuestionOfItsOwn()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 1] Reads come first. [BOARD note reads] So where does a read go next?",
            "Where does a read go? To the cache.", "Which part breaks first?");
        await h.Advance(3.25);
        Assert.Equal("Reeds come first.", await h.SpokenLine(2)); // the next step's question previewed isn't said
        Assert.Contains(GuardNotes(h), n => n.Contains("a stretch ended on a question and it wasn't said", StringComparison.Ordinal));
        Assert.Contains(GuardNotes(h), n => n.Contains("dropped a board tag", StringComparison.Ordinal) && n.Contains("note reads", StringComparison.Ordinal));
        await h.Advance(3.25);
        Assert.Equal("Where does a reed go? To the cache.", await h.SpokenLine(3)); // a question it answers is said
        await h.Advance(3.25);
        Assert.Equal("Which part breaks first?", await h.SpokenLine(4)); // a reply that is only a question is said
    }

    [Fact]
    public async Task AHeardRecapIsNotSaidAgainOnlyItsQuestion()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 5] To sum up, reads go to the cache. The hot key breaks first. Keep the cache warm.",
            "Anything you'd like to go over again?", "[END] Thanks, see you next time.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        Assert.Contains("They have heard the recap: don't say it again.", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(3.25);
        Assert.Contains("They have heard the recap, so don't say it again. Ask once", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        Assert.DoesNotContain("Carry on the lesson", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        await h.SpokenLine(3);
        await h.Advance(5.25);
        Assert.Contains("they said nothing. Close now", StateText(h.TalkerRequests[3]), StringComparison.Ordinal);
        await h.SpokenLine(4);
        await Fakes.Eventually("ended", async () => await h.Read(e => e.Ended));
    }

    [Fact]
    public async Task AMapRecapIsHeardOnlyOnceItsStretchesAre()
    {
        var d = Fixtures.WalkDossier;
        d.Teaching!.Lesson[0].Figures = ["diagram:start"];
        var h = MakeHarness(dossier: d);
        await Begin(h, "[STEP 6] We started with one table, and each number broke it.", "Reads went to the cache first.",
            "The hot key broke next, so it got copies.", "Anything you'd like to go over again?");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        Assert.Contains("The whole map is on the board. Walk it once", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(3.25);
        await h.SpokenLine(3);
        Assert.Contains("The whole map is on the board. Walk it once", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(3.25);
        await h.SpokenLine(4);
        Assert.Contains("They have heard the recap: don't say it again.", await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheRecapRunsLongSoItsQuestionIsNotCut()
    {
        var h = MakeHarness();
        var recap = "[STEP 5] To sum up, reads go to the cache first. The hot key is what breaks first under load. "
            + "Keep the cache warm before the peak. A miss costs a trip to the store, which is slow. "
            + "Anything you'd like to go over again?";
        await Begin(h, recap);
        await h.Advance(3.25);
        Assert.EndsWith("Anything you'd like to go over again?", await h.SpokenLine(2), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheRecapAsksOnceThenSilenceClosesTheLesson()
    {
        var h = MakeHarness();
        await Begin(h, "[STEP 5] To sum up, reads go to the cache and the hot key breaks first. Anything to go over again?",
            "[END] Thanks, see you next time.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        Assert.Contains("the recap, the last step. You have asked whether there's anything to go over again.",
            await h.Read(e => e.LessonLine()), StringComparison.Ordinal);
        await h.Advance(5.25);
        Assert.Contains("they said nothing. Close now", StateText(h.TalkerRequests[2]), StringComparison.Ordinal);
        await h.SpokenLine(3);
        await Fakes.Eventually("ended", async () => await h.Read(e => e.Ended));
        Assert.Equal(EndReason.Completed, await h.Read(e => e.EndedBecause));
    }

    // MARK: Build

    [Fact]
    public void ABuildLessonOpensOnTheClassesMapWhenTheBoardHasIt()
    {
        var board = new BoardData(JSONValue.Parse("""{"figures": [{"id": "classes"}, {"id": "classes-map"}]}"""));
        var whole = Fixtures.BuildWalkDossier;
        whole.Teaching!.Lesson[0].Figures = ["move"];
        whole.Teaching!.Lesson[1].Figures = ["classes:base"];
        var outline = LessonOutline.Of(whole, board)!;
        Assert.True(outline.Steps[0].Title == "The big picture" && outline.Steps[0].Figures.SequenceEqual(["classes-map:all"]));
        Assert.StartsWith("The map of the classes is on the board, each a box with no members yet.", outline.Steps[0].Goal, StringComparison.Ordinal);
        var noMap = LessonOutline.Of(whole, new BoardData(JSONValue.Parse("""{"figures": [{"id": "classes"}]}""")))!;
        Assert.Equal(["classes:all"], noMap.Steps[0].Figures);   // no map on the menu: the whole class picture
    }

    [Fact]
    public void ABuildLessonWhoseFirstStepNamesAGroupOpensTheMapOnlyThatFar()
    {
        var board = new BoardData(JSONValue.Parse("""{"figures": [{"id": "classes"}, {"id": "classes-map"}]}"""));
        var outline = LessonOutline.Of(Fixtures.BuildWalkDossier, board)!;
        // the first step names classes:base, so the opening shows the map that far and the rest comes a class at a time
        Assert.True(outline.Steps[0].Title == "The big picture" && outline.Steps[0].Figures.SequenceEqual(["classes-map:base"]));
        Assert.True(outline.Steps[0].Goal.StartsWith("The map's first classes are on the board", StringComparison.Ordinal) && outline.MapPart(0) is null);
        var noMap = LessonOutline.Of(Fixtures.BuildWalkDossier, new BoardData(JSONValue.Parse("""{"figures": [{"id": "classes"}]}""")))!;
        Assert.Equal(["classes:base"], noMap.Steps[0].Figures);
        var all = Fixtures.BuildWalkDossier;
        all.Teaching!.Lesson[0].Figures = ["classes:all"];
        Assert.Equal(["classes-map:all"], LessonOutline.Of(all, board)!.Steps[0].Figures);   // naming the whole names no group
    }

    [Fact]
    public void ABuildLessonsStepsShowTheClassPictureOnTheMapAndEndOnIt()
    {
        var board = new BoardData(JSONValue.Parse("""{"figures": [{"id": "classes"}, {"id": "classes-map"}]}"""));
        var outline = LessonOutline.Of(Fixtures.BuildWalkDossier, board)!;
        Assert.Equal(["classes-map:base"], outline.Steps[1].Figures);   // a stage of the class picture is its change on the map
        Assert.Equal("classes-map:base", outline.MapPart(1));
        Assert.Equal(["classes-map"], outline.Steps[^1].Figures);   // the recap brings the map back whole
        Assert.Equal("classes-map", outline.MapPart(outline.Steps.Count - 1));
        var noMap = LessonOutline.Of(Fixtures.BuildWalkDossier)!;
        Assert.True(noMap.Steps[1].Figures.SequenceEqual(["classes:base"]) && noMap.MapPart(1) is null && noMap.Steps[^1].Figures.Count == 0);
        Assert.True(LessonOutline.OnTheMap("classes") == "classes-map" && LessonOutline.OnTheMap("classes-map:all") == "classes-map:all"
                    && LessonOutline.OnTheMap("move") == "move");
    }

    [Fact]
    public void ABuildOutlineIsItsLessonThenTheProjectThenARecap()
    {
        var outline = LessonOutline.Of(Fixtures.BuildWalkDossier)!;
        Assert.Equal(["The big picture", "What does the shelf remember between calls?", "Where does the rule for lending live?", "The code",
                      "Recap"], outline.Steps.Select(s => s.Title));
        Assert.True(outline.CodeStep == 3 && outline.Steps[3].Material == "the reference project, on screen");
        Assert.True(outline.Steps[0].Figures.SequenceEqual(["classes:base"]) && outline.Steps[1].Figures.SequenceEqual(["classes:base"]));
        Assert.True(outline.Steps[^1].IsRecap);
        var noPicture = Fixtures.BuildWalkDossier;
        noPicture.Teaching!.Lesson[0].Figures = null;
        // no class picture in the lesson, no opening on it
        Assert.Equal("What does the shelf remember between calls?", LessonOutline.Of(noPicture)?.Steps[0].Title);
        var noProject = Fixtures.BuildWalkDossier;
        noProject.Build!.Reference = [];
        Assert.Null(LessonOutline.Of(noProject));   // no reference project, no code step: Socratic
        // The project as one text, in Python for a language the reference doesn't come in.
        var project = LessonOutline.Solution(Fixtures.BuildWalkDossier, CodeLanguage.Cpp)!;
        Assert.True(project.StartsWith("=== solution.py ===", StringComparison.Ordinal) && project.Contains("=== shelf.py ===", StringComparison.Ordinal));
        Assert.Null(LessonOutline.SolutionProject(Fixtures.BuildWalkDossier, CodeLanguage.Java));   // no Java in the fixture
    }

    [Fact]
    public async Task ABuildWalkthroughOpensEveryStageFromTheStart()
    {
        var h = MakeHarness(dossier: Fixtures.BuildWalkDossier);
        Assert.True(await Walking(h));
        Assert.Equal("lend", await h.Read(e => e.BuildStage));   // every stage is open
        var socratic = new InterviewConfig(Fixtures.BuildDossier(BuildFormat.Implementation), CodeLanguage.Python, purpose: SessionPurpose.Learn);
        Assert.Equal("fill", socratic.OpeningBuildStage);   // a Socratic lesson without an outline opens on the first stage
        socratic.TeachingStyle = TeachingStyle.Walkthrough;
        Assert.Equal("fill", socratic.OpeningBuildStage);   // and so does a walkthrough without one
        socratic.Dossier = Fixtures.BuildWalkDossier;
        Assert.Equal("lend", socratic.OpeningBuildStage);
        socratic.TeachingStyle = TeachingStyle.Socratic;
        Assert.Equal("lend", socratic.OpeningBuildStage);   // a stepped Socratic lesson opens every stage too
        // No run opens a stage, so no stage-opened directive and no event.
        await h.Engine.OpenNextBuildStageForTest(Fixtures.AllPassRun);
        Assert.Equal("lend", await h.Read(e => e.BuildStage));
        Assert.DoesNotContain(await h.Read(e => e.PendingDirectives.ToList()), d => d is Directive.StageOpened);
        await Begin(h);
        Assert.Contains("Open on their screen: stage 3 of 3, Lend", StateText(h.TalkerRequests[0]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABuildWalkthroughsStageFollowsItsStepsNotTheirCode()
    {
        var h = MakeHarness(dossier: Fixtures.BuildWalkDossier);
        await Begin(h);
        await h.Engine.CodeChanged(string.Join("\n", Enumerable.Range(1, 20).Select(i => $"x{i} = {i}")));
        await h.Engine.CheckBuildPhasesForTest();
        Assert.Equal(Phase.Clarify, await h.Phase());   // code of theirs before Your turn doesn't move a walkthrough to the build
    }

    [Fact]
    public async Task TheReferenceProjectIsNotTheirsAndCannotRun()
    {
        var h = MakeHarness(dossier: Fixtures.BuildWalkDossier);
        await Begin(h, "[STEP 3] Lending is its own rule.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("asked again", () => h.Talker.RequestCount == 3);
        var next = StateText(h.TalkerRequests[2]);
        Assert.True(next.Contains("Next is the code") && next.Contains("=== shelf.py ===") && next.Contains("(Python 3)"));
        Assert.Contains("self.books = {}", await h.Engine.SolutionCode(CodeLanguage.Python), StringComparison.Ordinal);
        await h.Engine.ShowSolution(CodeLanguage.Python);
        await h.Engine.CodeChanged("=== solution.py ===\nclass Solution:\n    pass\n=== shelf.py ===\nclass Shelf:\n    pass\n");
        Assert.True(await h.Read(e => e.Code) == "" && NoCodeSnapshot(h));
        Assert.Null(await h.Engine.RunTests());
        Assert.Empty(h.Runner.RunTestCounts);   // Run is refused
        Assert.Equal(CodeLanguage.Python, (await Lesson(h))?.CodeShown);
    }

    [Fact]
    public async Task YourTurnInABuildLessonHandsOverToTheBuild()
    {
        var h = MakeHarness(dossier: Fixtures.BuildWalkDossier);
        await Begin(h, "[STEP 4] Now the code, on your screen.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await h.Engine.ShowSolution(CodeLanguage.Python);
        h.Talker.Enqueue("It's yours now. I'll stay out of the way.");
        await h.Engine.YourTurn();
        Assert.Equal(Phase.Coding, await h.Phase());
        Assert.False(await Walking(h));
        Assert.True(await h.Read(e => e.Settings.ThinkerSchedule.Enabled));
        Assert.Null((await Lesson(h))?.CodeShown);
        await h.Engine.CodeChanged("=== solution.py ===\nclass Solution:\n    pass\n");
        Assert.Contains("class Solution", await h.Read(e => e.Code), StringComparison.Ordinal);   // their project counts now
        Assert.Equal("lend", await h.Read(e => e.BuildStage));   // a run still covers every stage
    }

    // MARK: The notes fallback

    private static Harness Noted(string answer = "3 parts × 2 = 6") =>
        new(mode: IOMode.Voice, talkerFallback: r => ScriptedChatModel.Reply.Text(r.Purpose == ChatRequest.PurposeType.LessonNote ? answer : "[WAIT]"),
            purpose: SessionPurpose.Learn, dossier: Fixtures.WalkDossier, board: CuesPromptTests.Board, teachingStyle: TeachingStyle.Walkthrough,
            lessonNotes: true);

    private static List<SessionEvent.KindType.LessonNote> Notes(Harness h) =>
        h.Sink.Events.Select(e => e.Kind).OfType<SessionEvent.KindType.LessonNote>().ToList();

    private const string Stretch = "[STEP 2] The store keeps every cart, and each cart has three parts. With two copies of each, "
        + "that makes six parts in all.";

    [Fact]
    public async Task AStretchWithNoNoteGetsOneWrittenForIt()
    {
        var h = Noted();
        await Begin(h, Stretch);
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the fallback wrote", () => Notes(h).Any(n => n.By == "fallback"));
        Assert.Equal([2], Notes(h).Select(n => n.Step));
        Assert.Equal("3 parts × 2 = 6", Notes(h)[0].Text);
        await Fakes.Eventually("drawn", () => h.Sink.Events.Any(e => e.Kind is SessionEvent.KindType.InterviewerDrew d
                                                                    && d.Tag == "[BOARD note \"3 parts × 2 = 6\"]"));
        var asked = h.Talker.Requests.First(r => r.Purpose == ChatRequest.PurposeType.LessonNote);
        Assert.True(asked.Model == new EngineSettings().TalkerModel && asked.Effort == Effort.Low && asked.Thinking == ThinkingMode.Disabled);
        Assert.True(StateText(asked).Contains("The lesson step: What must it do?", StringComparison.Ordinal)
                    && StateText(asked).Contains("each cart has three parts", StringComparison.Ordinal));
        Assert.Contains(h.Sink.Events, e => e.Kind is SessionEvent.KindType.ModelCall { Purpose: ChatRequest.PurposeType.LessonNote });
        var report = await h.Engine.ReportInput();
        Assert.Equivalent(new List<LessonNotes> { new(2, "What must it do?", ["3 parts × 2 = 6"]) }, report.LessonNotes, strict: true);
    }

    [Fact]
    public async Task AStretchThatWroteItsNoteAsksNothing()
    {
        var h = Noted();
        await Begin(h, "[STEP 1] Reads come first, before anything else happens. [BOARD note \"cache: a fast copy\"] "
                       + "They go straight to the cache.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("logged", () => Notes(h).Count > 0);
        Assert.True(Notes(h)[0].By == "teacher" && Notes(h)[0].Text == "cache: a fast copy");
        Assert.DoesNotContain(h.Talker.Requests, r => r.Purpose == ChatRequest.PurposeType.LessonNote);
    }

    /// A stretch of the code walk names its lines with `[CODE …]`: they reach the room as the voice gets there, and the code is its note, so
    /// nothing is written for it.
    [Fact]
    public async Task AStretchThatPointsAtTheCodeAsksNothing()
    {
        var h = Noted();
        await Begin(h, "[STEP 1] The loop walks every cart once and counts its three parts. [CODE solution.py:4-9] "
                       + "Each pass adds two copies of each part.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("pointed at", () => h.Read(e => e.InterviewerDrawings.Any(d =>
            d.Drawing is BoardDrawing.CodeCase { Lines: { Path: "solution.py", First: 4, Last: 9 } })));
        Assert.DoesNotContain(h.Talker.Requests, r => r.Purpose == ChatRequest.PurposeType.LessonNote);
        Assert.False(h.Sink.Events.Any(e => e.Kind is SessionEvent.KindType.InterviewerDrew), "no drawing on the board");
    }

    [Fact]
    public async Task NothingWorthWritingWritesNothing()
    {
        var h = Noted("none");
        await Begin(h, Stretch, "[STEP 1] Reads come first.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("logged", () => Notes(h).Count > 0);
        Assert.Equal("none", Notes(h)[0].By);
        Assert.DoesNotContain(h.Sink.Events, e => e.Kind is SessionEvent.KindType.InterviewerDrew d && d.Tag.Contains("note", StringComparison.Ordinal));
        await h.Advance(3.25);
        await h.SpokenLine(3);
        await h.Advance(1);
        Assert.True(Notes(h).Count == 1, "a stretch too short to explain anything writes nothing");
    }

    [Fact]
    public void TheFallbacksAnswerIsReadAsOneLine()
    {
        Assert.Equal("replica = a full copy on another machine", InterviewEngine.NoteLine("\"replica = a full copy on another machine.\""));
        Assert.Equal("each data centre: 30 TB", InterviewEngine.NoteLine("- each data centre: 30 TB\nmore"));
        Assert.True(InterviewEngine.NoteLine("none") is null && InterviewEngine.NoteLine("None.") is null);
        Assert.Null(InterviewEngine.NoteLine("yes"));   // one word is no line
        Assert.Null(InterviewEngine.NoteLine(string.Concat(Enumerable.Repeat("word ", 13))));   // too long for the column
        Assert.Null(InterviewEngine.NoteLine("The list changes only when an operator adds or removes a node"));   // over 60 characters
        Assert.True(InterviewEngine.SaysNone(" None.\n") && !InterviewEngine.SaysNone("none of the nodes"));
        // the line in its tag, the reasoning before it left
        Assert.Equal("replica = a full copy", InterviewEngine.NoteLine("Under 8 words, about the copies.\n<note>replica = a full copy</note>"));
        // no tag: the last line that reads as a note
        Assert.Equal("2 of 3 copies = saved", InterviewEngine.NoteLine("The point is the two copies, so a sum.\nFinal answer:\n2 of 3 copies = saved"));
        Assert.Null(InterviewEngine.NoteLine("〔Final answer〕"));   // a final-answer mark is no line
        Assert.True(InterviewEngine.SaysNone("Nothing new here.\n<note>none</note>") && InterviewEngine.NoteLine("<note>none</note>") is null);
        Assert.Null(InterviewEngine.NoteLine("Need sum with working, ≤8 words, ≤60 chars"));   // a line about the rules
        Assert.True(InterviewEngine.NoteLine("8 words: cache = fast copy") is null && InterviewEngine.NoteLine("2 copies = safe save") is not null);
    }

    [Fact]
    public async Task ALineTheColumnHoldsIsNotWrittenAgainAndTheStepsLinesAreShown()
    {
        var h = Noted();
        await Begin(h, Stretch, Stretch.Replace("[STEP 2] ", "", StringComparison.Ordinal) + " So six in all.");
        await h.Advance(3.25);
        await h.SpokenLine(2);
        await Fakes.Eventually("the first written", () => Notes(h).Any(n => n.By == "fallback"));
        await h.Advance(3.25);
        await h.SpokenLine(3);
        await Fakes.Eventually("the second answered", () => Notes(h).Count == 2);
        Assert.Equal(["fallback", "repeat"], Notes(h).Select(n => n.By));
        var asks = h.Talker.Requests.Where(r => r.Purpose == ChatRequest.PurposeType.LessonNote).ToList();
        Assert.True(asks.Count == 2 && StateText(asks[1]).EndsWith("The lines already written in this step, oldest first:\n- 3 parts × 2 = 6", StringComparison.Ordinal));
        Assert.Single(await h.Read(e => e.LessonNoteLines));
    }

    /// As the page's column keeps a line (`formats/figure.json` engine.column): one the step's group holds already, or the line just
    /// before, case, spacing and closing marks aside, is not kept again for the summary.
    [Fact]
    public async Task ARepeatedNoteIsKeptOnceForTheSummary()
    {
        var h = Noted();
        static BoardDrawing Note(string w) =>
            new BoardDrawing.CuesCase(new CueTag($"[BOARD note \"{w}\"]", [new Cue("note", $"note \"{w}\"", new Dictionary<string, JSONValue> { ["words"] = w })]));
        foreach (var w in new[] { "Cache = fast copy.", "cache  = fast copy", "other line", "CACHE = fast copy!", "other line" })
            await h.Read(e => { e.CollectLessonNotes(Note(w)); return 0; });
        Assert.Equal(["Cache = fast copy.", "other line"], await h.Read(e => e.LessonNoteLines.Select(l => l.Text).ToList()));
        Assert.Equal("a b", InterviewEngine.SameNote(" A  b. "));
    }

    [Fact]
    public void TheSummaryIsGivenTheNotesByStep()
    {
        var part = LearnSummaryGenerator.NotesPart([
            new LessonNotes(1, "The big picture", ["cache = a fast copy nearby"]),
            new LessonNotes(2, "Sizing", ["10 billion × 3 KB = 30 TB", "each data centre: 30 TB"]),
        ]);
        Assert.StartsWith("\n# The board's notes column\n", part, StringComparison.Ordinal);
        Assert.EndsWith("Step 1: The big picture\n- cache = a fast copy nearby\n\nStep 2: Sizing\n- 10 billion × 3 KB = 30 TB\n"
                        + "- each data centre: 30 TB", part, StringComparison.Ordinal);
        Assert.EndsWith("\n\n- a / b", LearnSummaryGenerator.NotesPart([new LessonNotes(null, null, ["a / b"])]), StringComparison.Ordinal);
        Assert.True(LearnSummaryGenerator.NotesPart(null) == "" && LearnSummaryGenerator.NotesPart([]) == "");
    }
}
