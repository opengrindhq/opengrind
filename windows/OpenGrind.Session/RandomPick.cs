using OpenGrind.Core;

namespace OpenGrind.Session;

/// Which question a random Learn, Practice or Interview starts. Every candidate can come up, but
/// the pick leans towards what that kind of session is for: Learn towards questions you haven't
/// started, Practice towards ones you tried and didn't solve on your own, Interview towards ones
/// you haven't solved. The question you did last is skipped while there is another.
public static class RandomPick
{
    public static int Weight(QuestionStatus status, SessionKind kind) => (kind, status) switch
    {
        (SessionKind.Learn, QuestionStatus.None) => 6,
        (SessionKind.Learn, QuestionStatus.Attempted) => 3,
        (SessionKind.Learn, _) => 1,
        (SessionKind.Practice, QuestionStatus.Attempted) => 4,
        (SessionKind.Practice, QuestionStatus.SolvedWithHelp) => 3,
        (SessionKind.Practice, QuestionStatus.None) => 2,
        (SessionKind.Practice, QuestionStatus.Solved) => 1,
        (SessionKind.Interview, QuestionStatus.Solved) => 1,
        (SessionKind.Interview, QuestionStatus.SolvedWithHelp) => 2,
        (SessionKind.Interview, _) => 3,
        // Help is joined from a practice, never picked at random.
        (SessionKind.Help, _) => 0,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    /// `generator` gives the roll: an integer in `0..<total` for the total it is asked for (`Int.random(in:using:)`).
    public static string? Choose(List<(string Id, QuestionStatus Status)> candidates, SessionKind kind, string? last, Func<int, int> generator)
    {
        var pool = candidates.ToList();
        if (pool.Count > 1 && last is not null) pool.RemoveAll(c => c.Id == last);
        var weights = pool.Select(c => Weight(c.Status, kind)).ToList();
        var total = weights.Sum();
        if (total <= 0) return null;
        var roll = generator(total);
        foreach (var (candidate, weight) in pool.Zip(weights))
        {
            if (roll < weight) return candidate.Id;
            roll -= weight;
        }
        return null;
    }

    public static string? Choose(List<(string Id, QuestionStatus Status)> candidates, SessionKind kind, string? last) =>
        Choose(candidates, kind, last, total => Random.Shared.Next(total));
}
