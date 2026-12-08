namespace OpenGrind.Core;

/// Help in a Codebase room: one template for each role (`codebase-help.md`, `codebase-help-thinker.md`),
/// with the room's work before the join (`codebase-help-attempt.md`) and help's earlier sessions and past attempts
/// (`help-before.md`) as every help prompt has them. The teacher reads the question as Learn's teacher does, with no key; the
/// second mentor reads the key, the bugs and the chapter.
public sealed partial record TalkerPrompt
{
    /// The teacher's prompt.
    internal static string CodebaseHelp(InterviewConfig config, string template) =>
        PromptLibrary.Render(template, RawEnum.Of(PromptName.CodebaseHelp), new Dictionary<string, string>
        {
            ["INTERVIEWER_NAME"] = config.InterviewerName,
            ["CANDIDATE"] = NameNote(config.CandidateName, person: "learner"),
            ["LANGUAGE"] = config.Language.DisplayName,
            ["MODE"] = ModeNote(config.Mode, dossier: config.Dossier, dictionary: config.SpeechDictionary, person: "learner"),
            ["WRAP_UP"] = PromptLibrary.Part("help-wrap-up"),
            ["ATTEMPT"] = CodebaseAttemptNote(config),
            ["QUESTIONS"] = QuestionsNote(),
            ["DOSSIER"] = DossierRenderer.Render(config.Dossier, DossierRenderer.Audience.Teacher),
        });

    /// The room's work before help joined, for both prompts: how long it was open, the files opened and edited, the phases open,
    /// and every run as the room showed it (examples by id with what came back, a hidden or large test only counted).
    internal static string CodebaseAttemptNote(InterviewConfig config)
    {
        var seed = config.Help ?? new HelpSeed(code: "");
        Func<double, string> clock = DossierRenderer.Clock;
        var log = seed.Codebase?.Log ?? [];
        var opened = new List<string>();
        var edited = new List<string>();
        foreach (var line in log)
        {
            switch (line.Action)
            {
                case CodebaseAction.Open open when !opened.Contains(open.File): opened.Add(open.File); break;
                case CodebaseAction.Edit edit when !edited.Contains(edit.File): edited.Add(edit.File); break;
                case CodebaseAction.Paste paste when !edited.Contains(paste.File): edited.Add(paste.File); break;
            }
        }
        var work = new List<string>
        {
            opened.Count == 0 ? "They had opened no file." : "They had opened " + string.Join(", ", opened) + ".",
            edited.Count == 0 ? "They had changed nothing." : "They had changed " + string.Join(", ", edited) + ".",
        };
        if (config.Dossier.CodebaseRound is { } round)
        {
            var open = (seed.Codebase?.Open ?? []).ToHashSet();
            var titles = round.Phases.Where(p => open.Contains(p.Id)).Select(p => p.Title).ToList();
            if (titles.Count > 0) work.Add("Open on their screen: " + string.Join(", ", titles) + ".");
        }
        if (seed.Runs.Count > 0)
        {
            work.Add(seed.Runs[^1].Code == seed.Code ? "The project now is what their last run ran." : "They have changed the project since their last run.");
        }
        var runs = seed.Runs.Select(record =>
        {
            var lines = new List<string> { $"- at {clock(record.At)}: {record.Result.Summary}" };
            foreach (var c in record.Result.TestedCases.Where(c => c.Visible && c.RanAndFailed))
            {
                if (c.OnlyMessage is { } message)
                {
                    lines.Add($"  {c.TestID}: {Characters.Prefix(message, 160)}");
                    continue;
                }
                var got = c.Error is { } error ? $"an error: {Characters.Prefix(error, 160)}" : c.Actual?.CompactText ?? "nothing";
                lines.Add($"  {c.TestID}: expected {c.Expected.CompactText}, got {got}");
            }
            lines.AddRange(record.Result.DebugPrintLines(maxCases: 1, maxCharactersPerCase: 300).Select(l => "  " + l));
            return string.Join("\n", lines);
        }).ToList();
        return PromptLibrary.Part("codebase-help-attempt", new Dictionary<string, string>
        {
            ["OPEN"] = clock(seed.OpenSeconds), ["WORK"] = string.Join(" ", work),
            ["RUNS"] = runs.Count == 0 ? "none" : string.Join("\n", runs),
            ["BEFORE"] = BeforeNote(config, seed),
        });
    }
}

public sealed partial record ThinkerSession
{
    /// The second mentor's prompt.
    internal static string CodebaseHelp(InterviewConfig config, string template, string mode, string speech) =>
        PromptLibrary.Render(template, RawEnum.Of(PromptName.CodebaseHelpThinker), new Dictionary<string, string>
        {
            ["INTERVIEWER_NAME"] = config.InterviewerName,
            ["LANGUAGE"] = config.Language.DisplayName,
            ["MODE"] = mode,
            ["SPEECH"] = speech,
            ["EVIDENCE_FOR"] = PromptLibrary.Part("help-evidence-for"),
            ["ATTEMPT"] = TalkerPrompt.CodebaseAttemptNote(config),
            ["QUESTIONS_THINKER"] = TalkerPrompt.QuestionsThinkerNote(),
            ["DOSSIER"] = DossierRenderer.Render(config.Dossier, DossierRenderer.Audience.Mentor),
        });
}
