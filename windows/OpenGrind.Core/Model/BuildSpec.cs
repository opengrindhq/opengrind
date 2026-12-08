namespace OpenGrind.Core;

/// A Build round's spec as the candidate reads it: classic shows only the opener, and a staged round the brief,
/// the open stage and the ones before it. Nothing beyond the stage reached is written, so nothing can leak.
public static class BuildSpec
{
    /// The name as this language calls it: the signature's names are snake_case, and only Python keeps them.
    public static string MethodName(string name, CodeLanguage language)
    {
        if (language == CodeLanguage.Python) return name;
        var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return name;
        return parts[0] + string.Concat(parts.Skip(1).Select(p => Characters.Prefix(p, 1).ToUpperInvariant() + p[Characters.Prefix(p, 1).Length..]));
    }

    public static List<DesignSignature.Method> Methods(string of, ProblemDossier problem)
    {
        if (problem.Signature is not Signature.Design { Value: var design } || problem.Build is not { } build) return [];
        return design.Methods.Where(m => build.MethodStages.GetValueOrDefault(m.Name) == of).ToList();
    }

    internal static string Requirements(string of, BuildBlueprint blueprint) =>
        string.Join("\n", blueprint.Requirements.Where(r => r.Stage == of).Select(r => $"- {r.Text}"));

    internal static string MethodList(string of, ProblemDossier problem, CodeLanguage language) =>
        string.Join("\n", Methods(of, problem).Select(method =>
        {
            var parameters = string.Join(", ", method.Params.Select(p => MethodName(p.Name, language)));
            var about = problem.Build?.MethodNotes.TryGetValue(method.Name, out var note) == true ? $" {note}" : "";
            return $"- `{MethodName(method.Name, language)}({parameters})`{about}";
        }));

    internal static List<string> StageBlock(BuildStage stage, ProblemDossier problem, CodeLanguage language)
    {
        if (problem.Build is not { } blueprint) return [];
        return new[] { stage.Goal, Section("Requirements", Requirements(stage.Id, blueprint)), Section("Methods", MethodList(stage.Id, problem, language)) }
            .OfType<string>().ToList();
    }

    private static string? Section(string title, string body) => body.Length == 0 ? null : $"### {title}\n\n{body}";

    /// The stages up to and including `stage`, in order; empty for an unknown one.
    public static List<BuildStage> Reached(string? stage, BuildBlueprint blueprint)
    {
        if (stage is null) return [];
        var last = blueprint.Stages.FindIndex(s => s.Id == stage);
        return last < 0 ? [] : blueprint.Stages.Take(last + 1).ToList();
    }

    /// The spec as Markdown: the newest stage first, the earlier ones under it.
    public static string Markdown(ProblemDossier problem, BuildFormat format, string? stage, CodeLanguage language)
    {
        if (problem.Build is not { } blueprint) return problem.Statement;
        var reached = Reached(stage, blueprint);
        if (format == BuildFormat.Classic || reached.Count == 0)
            return $"# {blueprint.Scenario.Opener}\n\nThe details are the interviewer's: ask for what you need.";
        var current = reached[^1];
        var parts = new List<string> { blueprint.Scenario.Brief };
        if (blueprint.Twists.FirstOrDefault(t => t.Stage == current.Id) is { } twist) parts.Add($"> {twist.Say}");
        parts.Add($"## {current.Title}");
        parts.AddRange(StageBlock(current, problem, language));
        foreach (var earlier in reached.Take(reached.Count - 1).Reverse())
        {
            parts.Add($"## Earlier: {earlier.Title}");
            parts.AddRange(StageBlock(earlier, problem, language));
        }
        return string.Join("\n\n", parts);
    }

    /// The examples the room shows under the spec: those of the stages open, in a staged round; none in classic.
    public static List<Example> Examples(ProblemDossier problem, BuildFormat format, string? stage)
    {
        if (format == BuildFormat.Classic || stage is null) return [];
        return problem.ForBuildStage(stage).Examples;
    }

    /// The stage after `stage`, if any.
    public static BuildStage? Next(string? after, BuildBlueprint blueprint)
    {
        if (after is null) return null;
        var index = blueprint.Stages.FindIndex(s => s.Id == after);
        return index >= 0 && index + 1 < blueprint.Stages.Count ? blueprint.Stages[index + 1] : null;
    }

    /// "stage 2 of 3, Charge for the stay"
    public static string Label(BuildStage stage, BuildBlueprint blueprint)
    {
        var index = blueprint.Stages.FindIndex(s => s.Id == stage.Id);
        var number = (index < 0 ? 0 : index) + 1;
        return $"stage {number} of {blueprint.Stages.Count}, {stage.Title}";
    }

    /// One line per stage of a run: "Park and leave 8/8, Charge for the stay 2/5".
    public static string? TallyLine(RunResult result, ProblemDossier dossier)
    {
        if (dossier.Build is not { } blueprint) return null;
        var tallies = result.StageTallies(dossier);
        if (tallies.Count == 0) return null;
        return string.Join(", ", tallies.Select(t =>
        {
            var title = blueprint.Stages.FirstOrDefault(s => s.Id == t.Stage)?.Title ?? t.Stage;
            return $"{title} {t.Passed}/{t.Total}";
        }));
    }
}
