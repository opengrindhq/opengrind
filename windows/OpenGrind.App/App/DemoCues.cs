using OpenGrind.Core;

namespace OpenGrind.App;

/// The board cues the demo's scripted voices write, made at run time from the session's own board data: the
/// worked line of each verb on the session sheet the real voice would be given, so a cue names this question's inputs, figures
/// and example and is one the reader keeps in this room. The demo runs on any catalog question, so nothing here names one. A
/// question with no board data, or a verb its room has no worked line for, gets no cue, and the line is spoken as it is.
public sealed record DemoCues
{
    /// The session sheet's worked line of each verb the room lists, without the tag around it.
    public Dictionary<string, string> Lines { get; init; }
    /// The ids on the question's menu of prepared figures, in order (`facts.figures`).
    public List<string> Figures { get; init; }

    /// No board data: every cue is empty. A new value each time: a record is a reference, and Swift's `static let` a value.
    public static DemoCues None => new(lines: [], figures: []);

    public DemoCues(Dictionary<string, string> lines, List<string> figures)
    {
        Lines = lines;
        Figures = figures;
    }

    /// The cues of a session of `dossier` on `board`: the same sheet `TalkerPrompt.CuesSheet` renders for its room and policy.
    public DemoCues(BoardData? board, bool learn, ProblemDossier dossier) : this(Parts(board, learn, dossier)) { }

    private DemoCues((Dictionary<string, string> Lines, List<string> Figures) parts) : this(parts.Lines, parts.Figures) { }

    private static (Dictionary<string, string> Lines, List<string> Figures) Parts(BoardData? board, bool learn, ProblemDossier dossier)
    {
        if (board is null) return ([], []);
        var config = new InterviewConfig(dossier, purpose: learn ? SessionPurpose.Learn : SessionPurpose.Interview, board: board);
        var sheet = TalkerPrompt.CuesSheet(new SheetFacts(board.Facts), CueRights.Room(config.Purpose), config.DrawingPolicy);
        return (
            sheet.WorkedLines,
            (board.Facts["figures"]?.ArrayValue ?? []).Select(figure => figure["id"]?.StringValue).OfType<string>().ToList());
    }

    /// The worked cue of the first of these verbs the sheet has one for; null when it has none.
    public string? Line(params string[] verbs) =>
        verbs.Select(verb => Lines.GetValueOrDefault(verb)).FirstOrDefault(line => line is not null);

    /// `show` of a stored figure: the first is the figure the sheet's own worked lines (point, highlight, callout, arrow) name,
    /// so they land on a figure that is on the board; the next ones are the rest of the menu, in its order.
    public string? Show(int index = 0)
    {
        if (!Lines.TryGetValue("show", out var worked)) return null;
        if (index == 0) return worked;
        var first = worked.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
        var others = Figures.Where(figure => figure != first).ToList();
        return index - 1 >= 0 && index - 1 < others.Count ? $"show {others[index - 1]}" : null;
    }

    /// A one-line note, in the words given: the sheet's worked note names no question, so these don't either.
    public string? Note(string words) => Lines.ContainsKey("note") ? $"note \"{words}\"" : null;

    /// One tag of the cues that exist, in order, with a space after it so it sits before the words it lands on; nothing when
    /// none exists.
    public string Tag(params string?[] cues)
    {
        var kept = cues.OfType<string>().ToList();
        return kept.Count == 0 ? "" : $"[BOARD {string.Join("; ", kept)}] ";
    }

    /// Whether the room has any cue at all.
    public bool IsEmpty => Lines.Count == 0;
}
