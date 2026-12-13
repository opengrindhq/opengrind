// Ported in part: the drawing is kept as the Mac keeps it, but there is no whiteboard on Windows yet, so nothing is drawn: the room shows the
// question and its solution beside the board's placeholder.
using System.Text;
using System.Text.Json.Nodes;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// System Design's listing as the build publishes it: what its question page and practice room read.
public sealed class SystemDesignModel : Observable
{
    private SystemDesignIndex? index;
    public SystemDesignIndex? Index
    {
        get => index;
        private set => Set(ref index, value);
    }

    public int Total => Index?.Questions.Count ?? 0;

    public async Task Load(CatalogRepository? repo)
    {
        Index = repo is null ? null : await Task.Run(repo.ReadSystemDesignIndex);
    }

    public SystemDesignListing? Listing(string id) => Index?.Questions.FirstOrDefault(q => q.Id == id);
    /// The catalog's name for a track, which an interviewer's prompt reads.
    public string TrackName(string id) => Index?.TrackName(id) ?? id;
    /// A track as the screens say it.
    public string ShownTrackName(string id) => CatalogRepository.ShownTrackName(id, TrackName(id));
    public string CategoryName(SystemDesignListing q) => Index?.CategoryName(q.Track, q.Category) ?? q.Category;
}

/// One open question in System Design practice: the statement, the board and, once the person opens it, the solution. Nothing is graded,
/// nothing is timed and no model is called. The drawing is kept on this PC between visits.
public sealed partial class SystemDesignPractice : Observable
{
    public abstract record ContentType
    {
        private ContentType() { }
        public sealed record Loading : ContentType;
        public sealed record Ready(SystemDesignQuestion Question) : ContentType;
        public sealed record Failed(string Message) : ContentType;
    }

    public SystemDesignListing Listing { get; }
    /// The catalog's name for the question's track, which the help session's notes carry (`InterviewDossier`).
    public string? TrackName { get; }
    private ContentType content = new ContentType.Loading();
    public ContentType Content { get => content; private set => Set(ref content, value); }
    public BoardController Board { get; }
    private bool solutionOpen;
    /// The solution is being read, over the room; until it is first opened nothing of it is on screen.
    public bool SolutionOpen
    {
        get => solutionOpen;
        set
        {
            if (!Set(ref solutionOpen, value)) return;
            // When the page first showed it: help, asked for later, is told it was seen.
            if (value && SolutionOpenedAt is null) SolutionOpenedAt = OpenSeconds;
        }
    }
    /// Seconds into this visit when the solution was first opened; null while it hasn't been.
    public double? SolutionOpenedAt { get; private set; }
    /// Where the solution is being read, kept while the room is open.
    public SolutionPlace SolutionPlace { get; } = new();
    private ExpandedFigure? expanded;
    /// The diagram opened to fill the window.
    public ExpandedFigure? Expanded { get => expanded; set => Set(ref expanded, value); }
    private DesignFinish? finished;
    /// Finish practice: this visit's time on the board and whether the solution was opened by then. Reading it afterwards, from the card's
    /// Compare, doesn't change what was kept. Nothing of it is stored: the page makes no attempt.
    public DesignFinish? Finished { get => finished; private set => Set(ref finished, value); }
    private bool showsFinish;
    /// The finished card is over the board; Compare and a click on the faded board put it away, and Finished brings it back.
    public bool ShowsFinish { get => showsFinish; set => Set(ref showsFinish, value); }
    /// The card is on screen: up, and not under a diagram opened to fill the window. The room shows the board column while it is up.
    public bool FinishCardUp => ShowsFinish && Expanded is null;
    /// The card has drawn its moment once.
    public bool FinishDrawn { get; set; }
    private BoardSnapshot? finishPicture;
    /// A picture of the drawing as Finish found it, shown faded under the card while the board itself steps aside.
    public BoardSnapshot? FinishPicture { get => finishPicture; private set => Set(ref finishPicture, value); }

    private readonly string drawingFile;
    private string? saveProblem;
    /// Why the drawing could not be kept the last time it was tried, for the board's warning; null while saving works (and again as soon as a
    /// save does).
    public string? SaveProblem { get => saveProblem; private set => Set(ref saveProblem, value); }
    private bool isHelpOn;
    /// Help when stuck: a help room is on screen over this page, which waits under it. The page makes no attempt, so what comes
    /// back is the drawing, and the sessions kept are only for the teacher to read next time.
    public bool IsHelpOn { get => isHelpOn; set => Set(ref isHelpOn, value); }
    private readonly List<string> helpSessions = [];
    public List<string> HelpSessions => helpSessions;
    /// A picture of the board taken as help was asked for, which the models see from the start.
    private BoardSnapshot? handoverPicture;
    /// When this visit began, and the time: the clock `HelpSeed`'s seconds are on. Tests replace the time.
    public DateTimeOffset OpenedAt { get; }
    public Func<DateTimeOffset> Now { get; set; } = () => DateTimeOffset.Now;
    private double OpenSeconds => (Now() - OpenedAt).TotalSeconds;
    /// The pages already written, so dragging a column doesn't write them again.
    private readonly Dictionary<string, string> pages = [];

    public SystemDesignPractice(SystemDesignListing listing, string root, string? trackName = null, bool? appIsDark = null)
    {
        Listing = listing;
        TrackName = trackName;
        OpenedAt = DateTimeOffset.Now;
        drawingFile = System.IO.Path.Combine(root, "system-design", $"{listing.Id}.excalidraw");
        var dark = appIsDark ?? Palette.IsDark;
        string? scene = null;
        try { scene = File.ReadAllText(drawingFile, Encoding.UTF8); } catch { }
        Board = new BoardController(new BoardConfiguration { Scene = scene, AppIsDark = dark, Hint = BoardHint.SystemDesign });
        Board.OnEvent = e =>
        {
            // The board has been still for two seconds: keep what is drawn.
            if (e is BoardController.Event.Snapshot snapshot && snapshot.Scene.Length > 0) _ = KeepDrawing(snapshot.Scene);
        };
    }

    public SystemDesignQuestion? Question => Content is ContentType.Ready ready ? ready.Question : null;

    public string Cached(string key, Func<string> make)
    {
        if (pages.TryGetValue(key, out var cached)) return cached;
        var made = make();
        pages[key] = made;
        return made;
    }

    /// The solution, if this question has one. Questions without one show nothing about it.
    public SystemDesignChapterHTML? Chapter => Question?.Chapter;

    /// A story question's checkpoints, shown under the finished card; none for any other question.
    public List<SystemDesignStory.PracticeType.Checkpoint> Checkpoints => Question?.Story?.Practice?.Checkpoints ?? [];
    /// What this visit ticked and the hints it opened. Kept while the room is open, never saved.
    public DesignChecks Checks { get; } = new();
    /// Ask Sam was asked from the checkpoints: the help that starts next checks the board against them.
    public bool CheckRequested { get; set; }

    /// The title a step is read under, for a checkpoint's Read link: the story's step, without its number.
    public string? StepTitle(string id) =>
        Question?.Story?.Steps.FirstOrDefault(s => s.Id == id) is { } step ? SystemDesignStory.PlainTitle(step.Title) : null;

    /// A checkpoint's Read: the solution opens at the step that teaches it, and the card steps aside.
    public void Read(string step)
    {
        ShowsFinish = false;
        if (Chapter is null && Question?.Story is null) return;
        SolutionPlace.Section = step;
        SolutionOpen = true;
    }

    public async Task Load(CatalogRepository? repo)
    {
        try
        {
            var id = Listing.Id;
            if (repo is null) throw new ProblemLibraryError.NotFound(id);
            Show(await Task.Run(() => repo.SystemDesignQuestionFor(id)));
        }
        catch (Exception error)
        {
            Content = new ContentType.Failed(error.Message);
        }
    }

    /// The question as loaded; a test hands it over without the catalog.
    public void Show(SystemDesignQuestion question) => Content = new ContentType.Ready(question);

    /// Finish practice, and Finished bringing the card back: the time on the board and the picture are taken again each time, so drawing on
    /// after the card was put away shows. Whether the solution was opened stays as the first Finish found it: reading it from the card's
    /// Compare doesn't count. The drawing is kept now too.
    public async Task Finish()
    {
        Finished = new DesignFinish(OpenSeconds, Finished?.SolutionOpened ?? SolutionOpenedAt is not null);
        ShowsFinish = true;
        if (Board.HasDrawn && await Board.CurrentScene() is { Length: > 0 } scene)
        {
            FinishPicture = await Board.CurrentSnapshot();
            await KeepDrawing(scene);
        }
    }

    /// Compare with the solution, from the card: the solution opens over the room and the card steps aside.
    public void Compare()
    {
        ShowsFinish = false;
        if (Chapter is null) return;
        SolutionOpen = true;
    }

    /// Saves the drawing and lets the board go. The file is written before this returns, so opening the question again straight away finds it.
    public async Task Close()
    {
        if (Board.HasDrawn && await Board.CurrentScene() is { Length: > 0 } scene) await KeepDrawing(scene);
        Board.TearDown();
    }

    /// Keeps the drawing now, as it is, and says so on the board when it can't be kept: the person would otherwise find the drawing gone at
    /// the next visit.
    public async Task KeepDrawing(string scene)
    {
        var file = drawingFile;
        SaveProblem = await Task.Run(() => DrawingFile.Save(scene, file));
    }
}

public sealed partial class AppModel
{
    /// Opens a question in System Design practice, over the library.
    public void OpenSystemDesign(string id)
    {
        if (!CanStartSomethingNew || SystemDesign.Listing(id) is not { } listing) return;
        var opened = new SystemDesignPractice(listing, Paths.Root, SystemDesign.TrackName(listing.Track));
        SystemDesignPractice = opened;
        _ = Load();
        async Task Load()
        {
            await PagesReady();
            await opened.Load(Repo);
        }
    }

    /// The start sheet for Learn or Interview on a question that has them, over the page it was asked from; the question's page
    /// goes under the room at Start. Its board starts empty: the practice drawing is kept, but an interview's board is that interview's work.
    public async void StartSystemDesignSession(string id, SessionKind kind)
    {
        if (SystemDesign.Listing(id) is not { HasRooms: true } listing) return;
        await CloseSystemDesign();
        if (!CanStartSomethingNew) return;
        ReplaceSetup(new SetupModel(this, listing.CatalogEntry, isRandom: false, designLevel: listing.Difficulty, kind: kind));
    }

    /// Finish practice in a system design room: the card of what this visit did. Nothing is saved to History; the drawing is kept.
    public async Task FinishSystemDesign()
    {
        if (SystemDesignPractice is not { } practice || HoldsRoomActions) return;
        await practice.Finish();
    }

    /// The finished card: the time on the board, the solution opened or not, the list's count and its next question when the page was
    /// opened from a list, and the topic. Only what this visit kept; this page has no hints and makes no attempt.
    public SolveCard? DesignCard(SystemDesignPractice practice)
    {
        if (practice.Finished is not { } finished) return null;
        var id = practice.Listing.Id;
        SolveListProgress? progress = null;
        if (Path.Count >= 2 && Path[^2] is Route.List list && List(list.Id) is { } view)
            progress = SolveMoment.ListProgress(ShortName(view), Tally(view));
        var step = DesignStep(id);
        return new SolveCard(
            "Practice finished", SolveMoment.DesignFacts(finished), progress,
            SolveMoment.TopicLine((Entry(id)?.Topics ?? []).Select(TopicName)),
            step?.Next is { } next ? $"Next in {step.ListName}: {next.Title}" : null,
            practice.Chapter is not null, step?.BackLabel ?? "Finish", step is not null,
            step is not null ? "Leave the board. Your drawing is kept." : "Leave the board. Your drawing is kept, and nothing is graded.",
            "Open the solution beside your board");
    }

    /// The step on from a design question opened from a list or a round; null for one opened on its own.
    private PracticeStep? DesignStep(string id)
    {
        var deck = Deck(id);
        if (deck.Ids.Count <= 1 || deck.Title is null) return null;
        return PracticeStepAfter(id, deck, SystemDesignPractice?.Listing.Title ?? id);
    }

    /// The card's Next: the room closes and the next question opens, as its own board when it is one.
    public async void DesignGoNext()
    {
        if (SystemDesignPractice is not { } practice || DesignStep(practice.Listing.Id)?.Next is not { } next) return;
        await CloseSystemDesign();
        StepDeck(next.Id);
        if (SystemDesign.Listing(next.Id) is not null && Path.Count > 0 && Path[^1] == new Route.SystemDesignQuestion(next.Id)) OpenSystemDesign(next.Id);
    }

    /// The checkpoints' Ask Sam: the card steps aside and help starts as Ask Sam starts it, told to check the board against them.
    public void AskToCheck(SystemDesignPractice practice)
    {
        if (!OffersHelp(practice) || practice.Checkpoints.Count == 0) return;
        practice.CheckRequested = true;
        practice.ShowsFinish = false;
        AskForHelp(practice);
    }

    /// The card's quiet button: back to the list, or out of the room to where it was opened from.
    public async void DesignCardQuiet()
    {
        if (SystemDesignPractice is not { } practice) return;
        if (DesignStep(practice.Listing.Id) is not null)
        {
            await CloseSystemDesign();
            Back();
        }
        else
        {
            BackFromRoom();
        }
    }

    public async Task CloseSystemDesign()
    {
        if (SystemDesignPractice is not { } practice) return;
        await practice.Close();
        if (SystemDesignPractice == practice) SystemDesignPractice = null;
    }
}

public static class SystemDesignListingEntry
{
    extension(SystemDesignListing listing)
    {
        /// The question as a setup's catalog entry: Learn, Interview and help open on it, for the catalog database may not list it.
        public CatalogEntry CatalogEntry => new(listing.Id, listing.Title, listing.Difficulty.CommonLevel, [], modes: [SessionKind.Learn, SessionKind.Interview], domain: "system-design");
    }
}

// MARK: - Help

/// Ask Sam on a system design page, where Learn is offered (`HasRooms`: a written solution and a dossier). The page makes no attempt: help
/// takes the drawing across and gives it back, and the session it keeps is for the teacher to read next time.
public sealed partial class SystemDesignPractice : IHelpedAttempt
{
    public string HelpQuestionID => Listing.Id;
    public bool HelpIsRandom => false;
    /// Nothing is written or run on this page: the language is Learn's default, and unused.
    public CodeLanguage HelpLanguage => CodeLanguage.Python;
    public SystemDesignListing? HelpDesign => Listing;

    /// Learn's own dossier for the question, read from the question as loaded; null on a question with no room, so no button.
    public ProblemDossier? HelpDossier => Listing.HasRooms ? Question?.InterviewDossier(TrackName) : null;

    public bool AcceptsHelp => !IsHelpOn && HelpDossier is not null;

    /// Whether anything is drawn: the page's own count of what it was told, or the scene it was opened on or last gave.
    public bool HasDrawing => Board.ElementCount > 0 || DrawnElements(Board.LatestScene) > 0;

    /// The drawing as help starts from it: whether there is one, and how long the page has been open. The solution counts as shown when this
    /// visit opened it. A fresh picture of the board is taken now, for the models to see.
    public async Task<HelpSeed> HelpSeed(List<HelpSeed.EarlierHelp> earlier, List<HelpSeed.PastAttempt> past)
    {
        await Board.CurrentScene();
        var drawn = HasDrawing;
        handoverPicture = drawn ? await Board.CurrentSnapshot() : null;
        var seed = new HelpSeed("", solutionShownAt: SolutionOpenedAt, openSeconds: OpenSeconds, earlier: earlier, past: past, drawn: drawn);
        if (CheckRequested && Checkpoints.Count > 0) seed.Checkpoints = DesignChecks.HelpLines(Checkpoints);
        CheckRequested = false;
        return seed;
    }

    /// The drawing and its picture: the room's board opens on them, and a page with nothing drawn hands across nothing.
    public HelpHandover HelpHandover =>
        new(boardScene: HasDrawing ? Board.LatestScene : null, boardPicture: HasDrawing ? handoverPicture ?? Board.LastSnapshot : null);

    public void HelpJoined(HelpLink link) => IsHelpOn = true;

    /// This page has no hints and no runs, and the solution can't be opened from the help room: nothing to tell it.
    public void HintGiven(int level) { }
    public void HelpRun(string code, RunResult result) { }

    /// The room has gone: the page is as it was, with whatever was drawn in the room, kept as it is drawn here.
    public async Task HelpEnded(HelpHandback back)
    {
        IsHelpOn = false;
        if (back.BoardScene is { Length: > 0 } scene)
        {
            Board.Adopt(scene);
            await KeepDrawing(scene);
        }
    }

    public void HelpSessionSaved(string? id)
    {
        if (id is not null && !helpSessions.Contains(id)) helpSessions.Add(id);
    }

    /// How many things a scene holds that were not deleted; 0 for a scene that can't be read.
    public static int DrawnElements(string? scene)
    {
        if (scene is null) return 0;
        try
        {
            if (JsonNode.Parse(scene) is not JsonObject root || root["elements"] is not JsonArray elements) return 0;
            return elements.Count(e => e is JsonObject o && !(o["isDeleted"] is JsonValue v && v.TryGetValue<bool>(out var gone) && gone));
        }
        catch { return 0; }
    }
}
