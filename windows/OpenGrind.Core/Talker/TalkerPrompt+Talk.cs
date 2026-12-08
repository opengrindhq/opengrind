namespace OpenGrind.Core;

/// Help on a card or a story question: one template for each role (`talk-help.md`, `talk-help-thinker.md`)
/// with the kind's own part (`card-help*.md`, `story-help*.md`) in its `{{KIND}}` slot, and help's earlier sessions and past
/// attempts (`help-before.md`) as the coding and Build help prompts have them.
public sealed partial record TalkerPrompt
{
    /// The teacher's prompt.
    internal static string TalkHelp(InterviewConfig config, string template)
    {
        if (!config.IsHelp || config.Dossier.Talk is not { } talk) throw new TalkIsHelpOnly();
        return PromptLibrary.Render(template, RawEnum.Of(PromptName.TalkHelp), new Dictionary<string, string>
        {
            ["INTERVIEWER_NAME"] = config.InterviewerName,
            ["CANDIDATE"] = NameNote(config.CandidateName, person: "learner"),
            ["MODE"] = ModeNote(config.Mode, dossier: config.Dossier, dictionary: config.SpeechDictionary, person: "learner"),
            ["KIND"] = PromptLibrary.Part($"{RawEnum.Of(talk.Kind)}-help"),
            ["START"] = PromptLibrary.Part($"{RawEnum.Of(talk.Kind)}-help-start"),
            ["WRAP_UP"] = PromptLibrary.Part("help-wrap-up"),
            ["STATE"] = TalkState(config),
            ["BEFORE"] = BeforeNote(config, config.Help ?? new HelpSeed(code: "")),
            ["QUESTIONS"] = QuestionsNote(),
            ["DOSSIER"] = RenderTalk(config.Dossier),
        });
    }

    /// Where the page stood as help was asked for: a card's answer and marks, or whether a story is saved on the question. Both
    /// prompts' `{{STATE}}`.
    internal static string TalkState(InterviewConfig config)
    {
        var seed = config.Help ?? new HelpSeed(code: "");
        var attempt = seed.Talk ?? new HelpSeed.TalkAttempt();
        switch (config.Dossier.Format)
        {
            case SessionFormat.Card:
                var answer = seed.SolutionShown ? "They had already revealed the card's answer." : "The card's answer is still hidden.";
                if (attempt.LastMark is not { } mark || attempt.TimesMarked <= 0) return answer + " They have never marked this card.";
                var times = attempt.TimesMarked == 1 ? "once" : $"{attempt.TimesMarked} times";
                return answer + $" They have marked this card {times}, last as \"{mark}\""
                    + (attempt.MarkedAt is { } markedAt ? $" ({AbbreviatedDay(markedAt)})." : ".");
            default:
                return attempt.StoryAttached
                    ? "A story they saved is on this question; the fields hold it, with any changes not saved yet."
                    : "No saved story is on this question yet; the fields hold their draft, if any.";
        }
    }

    /// The question as help's two models read it: what the person sees, then the notes only the mentors see.
    internal static string RenderTalk(ProblemDossier d)
    {
        if (d.Talk is not { } talk) return "";
        var output = new List<string>
        {
            $"## {d.Title} ({(talk.Kind == TalkNotes.KindType.Card ? "fundamentals card" : "behavioural question")}; {RawEnum.Of(d.Difficulty)})",
            $"### The question (they see this)\n{d.Statement.Trimmed}",
        };
        if (talk.Kind == TalkNotes.KindType.Card)
        {
            output.Add($"### The model answer (hidden from them until they reveal it)\n{talk.Answer.Trimmed}");
            if (talk.Points.Count > 0) output.Add("### Its key points\n" + string.Join("\n", talk.Points.Select(p => $"- {p.Trimmed}")));
        }
        else
        {
            if (talk.FollowUps.Count > 0)
            {
                output.Add("### Follow-ups an interviewer may ask, and what to listen for\n"
                    + string.Join("\n", talk.FollowUps.Select(f => $"- {f.Ask.Trimmed} Listen for: {f.ListenFor.Trimmed}")));
            }
            if (talk.Rubric.Count > 0)
            {
                output.Add("### What a strong answer shows\n"
                    + string.Join("\n", talk.Rubric.Select(r => $"- {r.Skill.Trimmed}. Strong: {r.Strong.Trimmed} Weak: {r.Weak.Trimmed}")));
            }
        }
        return string.Join("\n\n", output);
    }
}

public sealed partial record ThinkerSession
{
    /// The second mentor's prompt on a card or a story.
    internal static string TalkHelp(InterviewConfig config, string template, string mode, string speech)
    {
        if (!config.IsHelp || config.Dossier.Talk is not { } talk) throw new TalkIsHelpOnly();
        return PromptLibrary.Render(template, RawEnum.Of(PromptName.TalkHelpThinker), new Dictionary<string, string>
        {
            ["INTERVIEWER_NAME"] = config.InterviewerName,
            ["MODE"] = mode,
            ["SPEECH"] = speech,
            ["KIND"] = PromptLibrary.Part($"{RawEnum.Of(talk.Kind)}-help-thinker"),
            ["EVIDENCE_FOR"] = PromptLibrary.Part("help-evidence-for"),
            ["STATE"] = TalkerPrompt.TalkState(config),
            ["BEFORE"] = TalkerPrompt.BeforeNote(config, config.Help ?? new HelpSeed(code: "")),
            ["QUESTIONS_THINKER"] = TalkerPrompt.QuestionsThinkerNote(),
            ["DOSSIER"] = TalkerPrompt.RenderTalk(config.Dossier),
        });
    }
}
