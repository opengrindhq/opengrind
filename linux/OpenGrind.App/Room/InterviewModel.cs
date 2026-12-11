using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One row of the room's transcript: a line, or the start of a phase.
public abstract record TranscriptItem
{
    private TranscriptItem() { }

    public sealed record Line(TranscriptEntry Entry) : TranscriptItem;
    public sealed record PhaseStart(Phase Phase, double At) : TranscriptItem;

    public string Id => this switch
    {
        Line line => line.Entry.Id.ToString().ToUpperInvariant(),
        PhaseStart phase => $"phase-{RawEnum.Of(phase.Phase)}",
        _ => "",
    };

    /// Lines and phase starts in time order; a divider goes before the first line at or after its phase began. The first phase (the intro) gets
    /// no divider: it is where the transcript starts.
    public static List<TranscriptItem> Merge(List<TranscriptEntry> lines, List<(Phase Phase, double At)> phaseStarts)
    {
        if (lines.Count == 0) return [];
        List<TranscriptItem> items = [];
        var pending = phaseStarts.Skip(1).GetEnumerator();
        (Phase Phase, double At)? next = pending.MoveNext() ? pending.Current : null;
        foreach (var line in lines)
        {
            while (next is { } phase && phase.At <= line.Start)
            {
                items.Add(new PhaseStart(phase.Phase, phase.At));
                next = pending.MoveNext() ? pending.Current : null;
            }
            items.Add(new Line(line));
        }
        while (next is { } rest)
        {
            items.Add(new PhaseStart(rest.Phase, rest.At));
            next = pending.MoveNext() ? pending.Current : null;
        }
        return items;
    }
}

/// Help's ways out of its room, which the app sets as it puts the room on screen.
public sealed record HelpRoomActions(Action TurnOff, Action Finish);

/// What holds a live room still: a sheet over it (flag, keys, leave), or a walkthrough learner's own Pause.
public enum RoomCover { Flag, Keys, Leave, Pause }

/// Minimal Milestone 3 bridge for the live Interview / Learn room model so pure M3 files (`SetupModel`,
/// `AppModel+Practice`, `AppModel+Help`, `AppModel+RoomLeaving`) compile cleanly before Milestone 4 implements
/// the full live Interview, Learn, and Voice room.
public sealed partial class InterviewModel : Observable
{
    public InterviewSession Session { get; }
    public SessionState State { get; }
    public InterviewSetup Setup => Session.Setup;
    public EngineSnapshot Snapshot { get; } = new();
    public EditorDrafts Drafts { get; }
    public BoardController Board { get; }
    public EditorPanelState Panel { get; } = new();
    public BuildFiles? BuildFiles { get; set; }
    public QuestionFlagSubject? FlagOffer { get; set; }
    public string? Overview { get; set; }
    public LocalDefaults? Defaults { get; set; }
    public HelpRoomActions? HelpActions { get; set; }
    public Func<string, Task>? WriteReportAgain { get; set; }
    public Action<double>? RememberLessonSpeed { get; set; }
    public TimeSpan CodeReadTimeout { get; set; } = TimeSpan.FromSeconds(2);
    public SessionResult? Result { get; private set; }
    public string? SessionDirectoryID => State.Directory is { } path ? Path.GetFileName(path) : null;
    public DateTimeOffset OpenedAt { get; } = DateTimeOffset.Now;

    public bool IsDemo { get; }
    public bool IsHelp => Setup.IsHelp;
    public bool IsLearn => Setup.IsLearn;
    public bool IsDesign => Setup.Problem.IsDesign;
    public bool IsLive { get; private set; } = true;
    public bool IsFinishing { get; private set; }
    public bool IsRoomCovered => covers.Any(c => c != RoomCover.Pause);
    public bool IsConfirmingEnd { get; set; }
    public bool IsLeaving { get; set; }
    public bool HasUnsentReply => false;
    public bool EditorHandedBack { get; private set; }

    private readonly HashSet<RoomCover> covers = [];

    public InterviewModel(
        InterviewSession session,
        SessionState initialState,
        OpenGrindSettings settings,
        bool isDemo,
        SessionStore store,
        (IHelpedAttempt Attempt, HelpHandover Handover)? joining = null,
        bool? appIsDark = null)
    {
        _ = store;
        Session = session;
        State = initialState;
        IsDemo = isDemo;
        var handover = joining?.Handover;
        Drafts = handover?.Drafts ?? new EditorDrafts(Setup.Language, EditorDrafts.StartersFor(Setup.Problem, settings.Editor.ClampedIndentSize));
        Board = new BoardController(new BoardConfiguration
        {
            Scene = handover?.BoardScene,
            AppIsDark = appIsDark ?? Palette.IsDark,
            ColorTheme = ColorTheme.Current,
        });
        BuildFiles = handover?.BuildFiles;
    }

    public void RoomCoverChanged(RoomCover cover, bool open)
    {
        if (open) covers.Add(cover); else covers.Remove(cover);
        Changed(nameof(IsRoomCovered));
    }

    public bool IsTalkHeld => State.IsTalkHeld;
    public void SetTalkHeld(bool held) { _ = Session.SetTalkHeld(held); }

    public Task<bool> HasCandidateWork() => Task.FromResult(false);
    public Task<string?> CodeSource() => Task.FromResult<string?>(Drafts.Code(Drafts.Language));
    public void HandBackEditor() => EditorHandedBack = true;

    public void Close()
    {
        IsLive = false;
        if (!EditorHandedBack) Board.TearDown();
    }
}
