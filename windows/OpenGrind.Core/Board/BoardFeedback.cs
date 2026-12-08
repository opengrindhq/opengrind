namespace OpenGrind.Core;

/// Who hears what the new board's page did: the session in the app, the engine in a simulation. Both pass the
/// page's answers through `BoardPageAnswer`, so a report or a refusal reaches the engine the same way wherever the page runs.
public interface IBoardFeedback
{
    Task BoardReport(BoardReport report);
    Task DrawingFailed(string tag, string reason);
    Task BoardCuesFailed(int seq, List<string> cues, string reason);

    /// A cue the page performed by taking an older mark off to make room: `did` is the page's answer, which names it and why.
    /// Only for a page older than effects; a newer one's answer comes typed through `boardEffects`.
    Task BoardTookOff(string cue, string did) => Task.CompletedTask;

    /// What a done cue did beyond what it asked (`formats/figure.json` engine.effects): a figure replaced, a figure or a mark taken
    /// off and why. `cue` is empty for marks that aged off at a reply.
    Task BoardEffects(string cue, List<BoardEffect> effects) => Task.CompletedTask;

    /// A cue the page refused after its word was said, with its typed refusal and the tag's seq.
    Task DrawingRefused(BoardResult result, int seq) => DrawingFailed(result.Cue, result.Failure ?? "refused");
}

// Swift: `extension InterviewEngine: BoardFeedback {}`. The C# conformance is `InterviewEngine : IBoardFeedback`, in
// Engine/InterviewEngine+Board.cs.

/// The page's answers to `open` and to a tag of cues, handed on to a session.
public static class BoardPageAnswer
{
    /// What became of a tag of cues.
    public abstract record AppliedType
    {
        private AppliedType() { }

        /// Nothing was done: the call failed, or the page refused the tag whole. Every cue of it is told with this reason.
        public sealed record Whole(string Reason) : AppliedType;
        /// The page performed the call; each cue it refused, with "<code>: <hint>".
        public sealed record Performed(List<Refusal> Refused) : AppliedType
        {
            public bool Equals(Performed? other) => other is not null && Refused.SequenceEqual(other.Refused);
            public override int GetHashCode() => Refused.Count;
        }
    }

    public sealed record Refusal(string Cue, string Reason);

    /// Why a call to the page's board engine came back with nothing done, as "<code>: <hint>"; null when it was performed.
    public static string? WholeFailure(BoardResponse? response)
    {
        if (response is null) return "not-open: the board page did not answer";
        if (response.Ok) return null;
        return response.Error is { } error ? $"{RawEnum.Of(error.Code)}: {error.Hint}" : "bad-request: the board refused the call";
    }

    /// The answer to `open`: its report goes to the session. Returns why it failed, null when the board opened. After a failed
    /// open every cue is refused by the page (or its call fails) and told as such.
    public static async Task<string?> Opened(BoardResponse? response, IBoardFeedback feedback)
    {
        if (response?.Report is { } report) await feedback.BoardReport(report);
        return WholeFailure(response);
    }

    /// The answer to a reply heard (`BoardRequest.Op.reply`): its report, which names the marks that aged out, goes to the session.
    /// A failed call tells nobody: nothing the teacher did was refused, and the marks stay until the next reply.
    public static async Task Replied(BoardResponse? response, IBoardFeedback feedback)
    {
        if (response?.Effects is { Count: > 0 } effects) await feedback.BoardEffects("", effects);
        if (response?.Report is { } report) await feedback.BoardReport(report);
    }

    /// The answer to a tag of cues published as drawing `seq`: each cue the page refused is told the way a refused drawing is,
    /// a tag refused whole fails every cue of it, and the report goes to the session.
    public static async Task<AppliedType> Applied(BoardResponse? response, int seq, CueTag tag, IBoardFeedback feedback)
    {
        if (WholeFailure(response) is { } reason)
        {
            await feedback.BoardCuesFailed(seq, tag.Cues.Select(c => c.Text).ToList(), reason);
            return new AppliedType.Whole(reason);
        }
        var refused = new List<Refusal>();
        foreach (var result in response?.Results ?? [])
        {
            if (result.Ok && result.Effects is { } effects)
            {
                // The typed answer: what the cue did beyond what it asked.
                var told = effects.Where(e => e.Kind == "replaced" || e.Kind == "took-off" || e.Kind == "fallback").ToList();
                if (told.Count > 0) await feedback.BoardEffects(result.Cue, told);
            }
            else if (result.Ok && result.Did is { } did && did.Contains("took off", StringComparison.Ordinal))
            {
                // A page older than effects says it only in words.
                await feedback.BoardTookOff(result.Cue, did);
            }
            if (result.Failure is not { } failure) continue;
            refused.Add(new Refusal(result.Cue, failure));
            await feedback.DrawingRefused(result, seq);
        }
        if (response?.Report is { } report) await feedback.BoardReport(report);
        return new AppliedType.Performed(refused);
    }
}
