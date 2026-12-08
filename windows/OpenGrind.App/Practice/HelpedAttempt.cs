using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The one seam help joins through: the place a person asks for help, whether it makes an attempt (a coding or
/// Build practice room) or not (a system design page, a card, a story). It says what the session runs on, what the teacher starts
/// from, what the help room takes over while help is on, and takes it all back when help leaves.
///
/// The app does the rest the same way for every place: Ask Sam calls `AppModel.AskForHelp`, the sheet is `HelpStartSheet` over
/// a `SetupModel` made for help, Start puts Learn's room over the place (`AppModel.EnterHelp`), and Turn off help, Back or the
/// failure card's Back puts it back (`AppModel.TurnOffHelp`).
public interface IHelpedAttempt
{
    /// The question, by its catalog id.
    string HelpQuestionID { get; }
    bool HelpIsRandom { get; }
    /// The dossier the help session runs on, already in the round help teaches (a Build question's format); null when this
    /// question has nothing for a teacher to work from, so no Ask Sam.
    ProblemDossier? HelpDossier { get; }
    CodeLanguage HelpLanguage { get; }
    /// A system design page's question, which the setup reads for its level and its catalog entry; null in every other place.
    SystemDesignListing? HelpDesign => null;
    /// The help sessions this attempt has kept so far, which the next one continues before History has them. A card or a story keeps
    /// none itself: its help sessions are found in History by question.
    List<string> HelpSessions => [];
    /// Help may start here now: nothing finished, and help not on already.
    bool AcceptsHelp { get; }
    /// The work as it stands, for the teacher to join from, with what History has of the question (`earlier`, `past`).
    Task<HelpSeed> HelpSeed(List<HelpSeed.EarlierHelp> earlier, List<HelpSeed.PastAttempt> past);
    /// What the help room takes over while help is on, read as Start is pressed. A part left null is the room's own.
    HelpHandover HelpHandover { get; }
    /// Help joined: from now until `HelpEnded`, what is done here (a hint opened, the solution shown) is told through `link`.
    void HelpJoined(HelpLink link);
    /// The teacher gave hint `level`: the place's own hints move on to it. Not told back.
    void HintGiven(int level);
    /// A run made in the help room, which counts as the attempt's own.
    void HelpRun(string code, RunResult result);
    /// Help has left: the work comes back as the room leaves it.
    Task HelpEnded(HelpHandback back);
    /// The help session just ended was saved as `id` (null if it wasn't): an attempt lists it, and counts as with help.
    void HelpSessionSaved(string? id);
}

/// What a help room takes over from the place it joined, and gives back (`HelpHandback`). The editor goes across whole, so undo
/// and the cursor come along; the board goes as its drawing, which the help room's own board opens with and the models see.
public sealed record HelpHandover
{
    /// The editor page, with every file open.
    public EditorController? Editor { get; set; }
    /// Every language's draft.
    public EditorDrafts? Drafts { get; set; }
    /// The code on screen as last reported, the bundle of a Build project.
    public string? Code { get; set; }
    /// A Build project: its files, tabs and the file on screen.
    public BuildFiles? BuildFiles { get; set; }
    /// The problem panel as the place shows it: its hints, its solution, a Build room's stages.
    public IStatementSource? Statement { get; set; }
    /// The drawing, and the last picture of it.
    public string? BoardScene { get; set; }
    public BoardSnapshot? BoardPicture { get; set; }
    /// The pane the place had on screen.
    public PanelPane? Pane { get; set; }
    /// The place's own clock, seconds into the attempt: a language switch in the help room is stamped on it.
    public Func<double>? Clock { get; set; }
    /// A card or a story: what the help room shows in place of the editor.
    public TalkPlace? Talk { get; set; }

    public HelpHandover(
        EditorController? editor = null, EditorDrafts? drafts = null, string? code = null, BuildFiles? buildFiles = null, IStatementSource? statement = null,
        string? boardScene = null, BoardSnapshot? boardPicture = null, PanelPane? pane = null, Func<double>? clock = null, TalkPlace? talk = null)
    {
        Editor = editor; Drafts = drafts; Code = code; BuildFiles = buildFiles; Statement = statement;
        BoardScene = boardScene; BoardPicture = boardPicture; Pane = pane; Clock = clock; Talk = talk;
    }
}

/// What a help room gives back as it leaves.
public sealed record HelpHandback
{
    public EditorDrafts? Drafts { get; set; }
    public string? Code { get; set; }
    public BuildFiles? BuildFiles { get; set; }
    /// The drawing, when anything was drawn in the help room (the teacher's drawings included).
    public string? BoardScene { get; set; }

    public HelpHandback(EditorDrafts? drafts = null, string? code = null, BuildFiles? buildFiles = null, string? boardScene = null)
    {
        Drafts = drafts; Code = code; BuildFiles = buildFiles; BoardScene = boardScene;
    }
}

/// What the place tells a help session while it is on: the hints the person opens and the solution shown. Set by the app when
/// help joins and cleared when it leaves, so the place on its own has nothing that reaches a model.
public sealed record HelpLink(Action<int> HintShown, Action SolutionShown);
