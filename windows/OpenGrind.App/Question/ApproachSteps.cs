// Ported whole.
namespace OpenGrind.App;

/// A DSA or SQL solution read a step at a time, as a system design one is: the question, the hints, each approach from the first idea to the
/// best, the best one's code in every language it has, and the mistakes to avoid. Pure, so it is tested without a window.
public static class ApproachSteps
{
    public abstract record Kind
    {
        public sealed record Question : Kind;
        public sealed record Hints : Kind;
        /// The approach at this index.
        public sealed record Approach(int Index) : Kind;
        /// An editorial with no approaches to read it with.
        public sealed record WriteUp : Kind;
        public sealed record Code : Kind;
        public sealed record Mistakes : Kind;
    }

    /// `Detail` is under the title in the reader's list ("3 hints", "O(n) time · best", "4 languages"); `CardTitle` is what the Solutions
    /// tab's card calls it, the approach's name left out ("First approach", "Better approach").
    public sealed record Step(int Number, Kind KindValue, string Title, string? Detail, string CardTitle);

    /// The steps in order, the question first (step 0) when there is one to show.
    public static List<Step> Steps(ApproachSolution solution, int hints, bool hasQuestion = true)
    {
        var steps = new List<Step>();
        void Add(Kind kind, string title, string? detail = null, string? card = null)
        {
            var number = steps.Count == 0 && !hasQuestion ? 1 : steps.Count == 0 ? 0 : steps[^1].Number + 1;
            steps.Add(new Step(number, kind, title, detail, card ?? title));
        }
        if (hasQuestion) Add(new Kind.Question(), "The question");
        if (hints > 0) Add(new Kind.Hints(), "Hints", hints == 1 ? "1 hint" : $"{hints} hints");
        var best = Best(solution);
        for (var index = 0; index < solution.Approaches.Count; index++)
        {
            var approach = solution.Approaches[index];
            var detail = approach.Time.Length == 0 ? null : $"{Time(approach.Time)} time";
            if (index == best && solution.Approaches.Count > 1) detail = detail is null ? "best" : $"{detail} · best";
            Add(new Kind.Approach(index), approach.Name, detail, CardName(index, best, solution.Approaches.Count));
        }
        if (solution.Approaches.Count == 0 && solution.Editorial is not null) Add(new Kind.WriteUp(), "The solution");
        if (best is { } b && ApproachSolution.Languages(solution.Approaches[b]) is { Count: > 0 } languages)
        {
            Add(new Kind.Code(), "The code", languages.Count == 1 ? ApproachSolution.Title(languages[0]) : $"{languages.Count} languages");
        }
        if (HasMistakes(solution)) Add(new Kind.Mistakes(), "Mistakes to avoid");
        return steps;
    }

    /// The approach that counts as best: the one marked optimal, else the last.
    public static int? Best(ApproachSolution solution)
    {
        var optimal = solution.Approaches.FindIndex(a => a.Optimal);
        return optimal >= 0 ? optimal : solution.Approaches.Count == 0 ? null : solution.Approaches.Count - 1;
    }

    /// The card's name for an approach, which doesn't give it away.
    public static string CardName(int index, int? best, int count)
    {
        if (count == 1) return "The approach";
        if (index == 0) return "First approach";
        if (index == best) return "Better approach";
        return $"Approach {index + 1}";
    }

    /// "O(n^2)" as "O(n²)".
    public static string Time(string text) => Format.Constraint(text);

    /// The best approach's bugs, each once.
    public static List<string> Bugs(ApproachSolution solution)
    {
        if (Best(solution) is not { } best) return [];
        var bugs = new List<string>();
        foreach (var bug in solution.Approaches[best].CommonBugs)
        {
            if (!bugs.Contains(bug)) bugs.Add(bug);
        }
        return bugs;
    }

    public static bool HasMistakes(ApproachSolution solution) => solution.WrongIdeas.Count > 0 || Bugs(solution).Count > 0;

    /// The step a number names, if any.
    public static Step? StepNamed(int number, List<Step> steps) => steps.FirstOrDefault(s => s.Number == number);
}
