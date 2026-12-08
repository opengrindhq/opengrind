namespace OpenGrind.Core;

/// How far a Codebase attempt has got, as rules: which phases are open, what a
/// Run covers, and when the next phase opens. Plain values, so every rule is tested without a room.
///
/// A phase with tests is done when one run passes every test a Run judges: the examples
/// of every phase open so far, and an open scale or speed-up phase's large tests. An explain phase is done when every
/// question in it has an answer. When everything open is done, the next phase opens.
///
/// A class, where Swift's was a struct: a `with` copy would share its lists. The session holds the one, and nothing else changes it.
public sealed partial record CodebaseProgress
{
    public CodebaseFormat Format { get; }
    /// The phases this format runs, in order.
    public List<CodebasePhase> Phases { get; }
    /// Question id -> its phase, for the explain phases this format runs.
    private readonly Dictionary<string, string> explainPhase;
    /// Phase id -> its question ids.
    private readonly Dictionary<string, List<string>> questions;

    /// How many of `Phases` are open: always at least the first.
    public int OpenCount { get; private set; }
    /// Test phases whose every test passed in one complete run of the round, in order: the gate's, not the judge's verdict, which
    /// waits for Finish (`CodebaseSession.PhasesPassed`).
    public List<string> Passed { get; private set; } = [];
    /// Question id -> the person's answer.
    public Dictionary<string, string> Answers { get; private set; } = [];

    public CodebaseProgress(CodebaseQuestion question, CodebaseFormat format)
    {
        Format = format;
        Phases = question.PhasesFor(format);
        var runs = Phases.Select(p => p.Id).ToHashSet();
        var asked = question.Explain.Where(q => runs.Contains(q.Phase)).ToList();
        explainPhase = new Dictionary<string, string>();
        foreach (var q in asked) explainPhase.TryAdd(q.Id, q.Phase);
        questions = asked.Select(q => q.Id).GroupBy(id => asked.First(q => q.Id == id).Phase).ToDictionary(g => g.Key, g => g.ToList());
        OpenCount = Phases.Count == 0 ? 0 : 1;
    }

    /// The phases open now, in order. A locked phase shows only its title.
    public List<CodebasePhase> Open => Phases.Take(OpenCount).ToList();

    /// The newest open phase: the one whose brief the task panel leads with.
    public CodebasePhase? Current => Open.LastOrDefault();

    public List<CodebasePhase> Locked => Phases.Skip(OpenCount).ToList();

    /// The open phases a Run covers.
    public List<CodebasePhase> OpenTestPhases => Open.Where(p => p.Kind.HasTests).ToList();

    /// Why Run has nothing to run, in the room's words, for its tooltip: only an explain phase is open, and the first phase with tests
    /// opens when its answers are submitted. Worded from step numbers, never from a phase's title ("Fix the answers" is a phase's name and
    /// read as if the person's own answers needed fixing). Null whenever a Run has tests.
    public string? RunLockedReason
    {
        get
        {
            if (RunOpensIn is not { } step) return null;
            var due = AnswersDue;
            var answers = due == 1 ? "your answer" : due > 1 ? $"your {due} answers" : "your answers";
            return $"Submit {answers} to open step {step} and Run.";
        }
    }

    /// The short line beside a Run that is off: "opens in step 2".
    public string? RunLockedNote => RunOpensIn is { } step ? $"opens in step {step}" : null;

    /// The number of the step Run turns on in, while Run has nothing to run.
    private int? RunOpensIn
    {
        get
        {
            if (OpenTestPhases.Count != 0) return null;
            var index = Phases.FindIndex(p => p.Kind.HasTests);
            return index < 0 ? null : index + 1;
        }
    }

    /// How many questions the open explain phases ask.
    internal int AnswersDue => Open.Where(p => p.Kind == CodebasePhaseKind.Explain).Sum(p => questions.GetValueOrDefault(p.Id)?.Count ?? 0);

    /// How many questions an explain phase asks.
    internal int QuestionsAsked(CodebasePhase phase) => questions.GetValueOrDefault(phase.Id)?.Count ?? 0;

    /// Every phase this format runs is open and done.
    public bool IsComplete => OpenCount == Phases.Count && Open.All(IsDone);

    public bool IsDone(CodebasePhase phase) =>
        phase.Kind.HasTests ? Passed.Contains(phase.Id) : (questions.GetValueOrDefault(phase.Id) ?? []).All(q => Answers.ContainsKey(q));

    /// Takes in a finished run of the open test phases, made on `dossier`. Returns the phase it opened, if any.
    public CodebasePhase? Record(RunResult result, ProblemDossier dossier)
    {
        // A run stopped early has no word on the tests it didn't reach, so only a run that judged every test counts.
        var complete = dossier.Tests.Count != 0 && result.TestedCases.Count == dossier.Tests.Count;
        if (!complete) return null;
        var tallies = new Dictionary<string, BuildStageTally>();
        foreach (var tally in result.PhaseTallies(dossier)) tallies.TryAdd(tally.Stage, tally);
        // A phase with no test in this run (no example, and no large test downloaded) can't hold the next one shut.
        bool Green(CodebasePhase phase)
        {
            if (!tallies.TryGetValue(phase.Id, out var tally)) return !dossier.Tests.Any(t => t.Stage == phase.Id);
            return tally.Total > 0 && tally.Passed == tally.Total;
        }
        foreach (var phase in OpenTestPhases.Where(p => Green(p) && !Passed.Contains(p.Id)).ToList()) Passed.Add(phase.Id);
        // The gate: every open test phase green in this one run.
        if (!OpenTestPhases.All(Green)) return null;
        return OpenNextIfDone();
    }

    /// Records an answer to an explain question; an empty answer clears it. Returns the phase it opened, if any.
    public CodebasePhase? Answer(string question, string text)
    {
        if (!explainPhase.ContainsKey(question)) return null;
        var trimmed = text.Trim();
        if (trimmed.Length == 0) Answers.Remove(question); else Answers[question] = trimmed;
        return OpenNextIfDone();
    }

    /// A kept practice brought back as it was saved: `openCount` phases open, the gate's `passed` phases and the `answers`. What
    /// doesn't fit this format (a phase or a question it doesn't run, more phases than it has) is left out.
    public void Restore(int openCount, List<string> passed, Dictionary<string, string> answers)
    {
        OpenCount = Phases.Count == 0 ? 0 : Math.Min(Math.Max(openCount, 1), Phases.Count);
        var tested = Phases.Where(p => p.Kind.HasTests).Select(p => p.Id).ToHashSet();
        Passed = passed.Where(tested.Contains).ToList();
        Answers = answers.Where(a => explainPhase.ContainsKey(a.Key) && a.Value.Length > 0).ToDictionary(a => a.Key, a => a.Value);
    }

    private CodebasePhase? OpenNextIfDone()
    {
        if (!(OpenCount < Phases.Count && Open.All(IsDone))) return null;
        OpenCount += 1;
        return Phases[OpenCount - 1];
    }
}

public sealed partial record RunResult
{
    /// The run's cases grouped by phase (a test's `stage`), in no order. Pass the dossier the run used.
    public List<BuildStageTally> PhaseTallies(ProblemDossier dossier)
    {
        var phaseOfTest = new Dictionary<string, string>();
        foreach (var test in dossier.Tests)
            if (test.Stage is { } stage) phaseOfTest.TryAdd(test.Id, stage);
        var tallies = new Dictionary<string, BuildStageTally>();
        foreach (var result in TestedCases)
        {
            if (!phaseOfTest.TryGetValue(result.TestID, out var phase)) continue;
            var tally = tallies.TryGetValue(phase, out var t) ? t : new BuildStageTally(phase, 0, 0);
            tallies[phase] = tally with { Total = tally.Total + 1, Passed = tally.Passed + (result.Passed ? 1 : 0) };
        }
        return tallies.Values.ToList();
    }
}
