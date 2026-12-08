namespace OpenGrind.Core;

/// One phase as the step bar draws it: done (a check), current (the accent pill with its progress), open but not the newest, or
/// locked (a lock, with what opens it). Made from `CodebaseProgress`, so every word is a tested rule.
public sealed record CodebaseStep
{
    public enum StateType { Done, Current, Open, Locked }

    public string Id { get; init; } = "";
    /// Its place in the round, from 1.
    public int Number { get; init; }
    public string Title { get; init; } = "";
    public StateType State { get; init; }
    /// The current step's progress, in mono after its title: "1/3 answered", "0/3 examples". Null for any other step.
    public string? Progress { get; init; }
    /// A locked step's tooltip: what opens it, and what comes with it. Null for a step that is open.
    public string? OpensWhen { get; init; }

    public CodebaseStep(string id, int number, string title, StateType state, string? progress = null, string? opensWhen = null)
    {
        Id = id; Number = number; Title = title; State = state; Progress = progress; OpensWhen = opensWhen;
    }
}

/// The one thing the room asks for next. Only that button is filled: the explain step's is the Submit under its questions (Run is
/// off), a test step's is Run, and Finish is filled once every step is open and done.
public enum CodebaseNextAction { SubmitAnswers, Run, Finish }

public static class CodebaseNextActionExtensions
{
    extension(CodebaseNextAction action)
    {
        public bool FillsRun => action == CodebaseNextAction.Run;
        public bool FillsFinish => action == CodebaseNextAction.Finish;
    }
}

public sealed partial record CodebaseProgress
{
    public CodebaseNextAction NextAction
    {
        get
        {
            if (IsComplete) return CodebaseNextAction.Finish;
            return OpenTestPhases.Count == 0 ? CodebaseNextAction.SubmitAnswers : CodebaseNextAction.Run;
        }
    }

    /// The phases as the step bar draws them. `answered` is how many of the open explain questions have text, saved or drafted (the
    /// room knows its drafts); `examples` is how many of a test phase's examples passed in the last complete run, and how many it has.
    /// `testsWord` is what they are called: "examples", or "tests" for an app task, whose visible tests are files.
    public List<CodebaseStep> Steps(int answered, Func<CodebasePhase, (int Passed, int Total)> examples, string testsWord = "examples")
    {
        var steps = new List<CodebaseStep>();
        for (var index = 0; index < Phases.Count; index++)
        {
            var phase = Phases[index];
            CodebaseStep.StateType state;
            if (index >= OpenCount) state = CodebaseStep.StateType.Locked;
            else if (IsDone(phase)) state = CodebaseStep.StateType.Done;
            else if (phase.Id == Current?.Id) state = CodebaseStep.StateType.Current;
            else state = CodebaseStep.StateType.Open;
            string? progress = null;
            if (state == CodebaseStep.StateType.Current)
            {
                if (phase.Kind == CodebasePhaseKind.Explain)
                {
                    var asked = QuestionsAsked(phase);
                    if (asked > 0) progress = $"{Math.Min(answered, asked)}/{asked} answered";
                }
                else
                {
                    var tally = examples(phase);
                    if (tally.Total > 0) progress = $"{tally.Passed}/{tally.Total} {testsWord}";
                }
            }
            steps.Add(new CodebaseStep(phase.Id, index + 1, phase.Title, state, progress, state == CodebaseStep.StateType.Locked ? OpensWhen(index, phase) : null));
        }
        return steps;
    }

    /// What opens the step at `index` (0-based), which is locked: the rule of the step before it while that one is the newest open step,
    /// else only that it comes after it. Then, where it is true, what comes with it.
    private string OpensWhen(int index, CodebasePhase phase)
    {
        if (index != OpenCount) return $"Opens after step {index}.";
        var before = Phases[index - 1];
        string line;
        switch (before.Kind)
        {
            case CodebasePhaseKind.Explain:
                var asked = QuestionsAsked(before);
                line = asked == 1 ? "Opens when you submit your answer." : asked > 1 ? $"Opens when you submit your {asked} answers." : "Opens when you submit your answers.";
                break;
            case CodebasePhaseKind.Fix:
            case CodebasePhaseKind.Build:
                line = $"Opens when one Run passes every example of step {index}.";
                break;
            default:
                line = $"Opens when one Run passes every test a Run judges in step {index}.";
                break;
        }
        if (phase.Kind.HasTests && OpenTestPhases.Count == 0) line += " Then Run turns on.";
        return line;
    }

    /// How many of a test phase's examples passed in `run`, and how many it has: a run that judged every test it was given counts, any
    /// other (stopped early, didn't compile) says nothing yet, so the step reads "0/3 examples" before the first run.
    public static (int Passed, int Total) Examples(CodebasePhase phase, CodebaseQuestion question, CodebaseRun? run)
    {
        var ids = question.Dossier.Tests.Where(t => t.Stage == phase.Id && t.Visible && !t.IsLarge).Select(t => t.Id).ToHashSet();
        ids.UnionWith(phase.Tests ?? []);
        if (ids.Count == 0) return (0, 0);
        if (run is null || run.Dossier.Tests.Count == 0 || run.Result.TestedCases.Count != run.Dossier.Tests.Count) return (0, ids.Count);
        return (run.Result.TestedCases.Count(c => c.Passed && ids.Contains(c.TestID)), ids.Count);
    }

    /// A phase's brief cut to its first sentence, with Markdown's marks dropped: the card that says a step opened, and the plan's rows.
    public static string FirstSentence(string brief)
    {
        var flat = brief.Split('\n').Select(line => line.Trim()).FirstOrDefault(line => line.Length > 0) ?? "";
        var text = flat.Replace("`", "").Replace("**", "");
        var end = text.Length;
        for (var index = 0; index < text.Length; index++)
        {
            if (text[index] is '.' or '!' or '?' && (index + 1 == text.Length || text[index + 1] == ' '))
            {
                end = index + 1;
                break;
            }
        }
        return text[..end].Trim();
    }
}
