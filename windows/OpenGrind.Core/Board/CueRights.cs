namespace OpenGrind.Core;

/// The verbs a session may write: the rights of the room and of what the question has, within the client's
/// verbs. An off policy gives none. Nothing else is held by turn: when an interviewer may show something is judged by the model
/// from the sheet's words, by meaning, and code holds it to the room's verbs and content.
public static class CueRights
{
    /// rights(room, has) ∩ the client's verbs, in the client's order; none under an off policy. try comes only with `records`:
    /// its run is recorded on the Mac, so a session that records nothing has no try (`formats/sheet.json` session.build.record).
    /// A help room whose solution was shown at the start is rendered as a lesson (`sheetRoom`); before that the rights of the help
    /// room (`formats/cues.json` rights) leave out what its host holds back.
    public static List<string> Verbs(BoardRoom room, BoardHas has, BoardDrawingPolicy policy, ClientInfo? client = null, bool records = false)
    {
        if (policy == BoardDrawingPolicy.Off) return [];
        var allowed = CueReader.Rights(room, has);
        client ??= ClientInfo.Current;
        return client.Verbs.Where(verb => allowed.Contains(verb) && (verb != "try" || records)).ToList();
    }

    /// Whether a help session began with the solution already shown (`HelpSeed.solutionShownAt`).
    public static bool SolutionShown(InterviewConfig config) => config.IsHelp && config.Help?.SolutionShownAt is not null;

    /// The room a session's sheet is rendered for: a help room whose solution was shown at the start is a lesson, as the engine's
    /// board room is (`InterviewEngine.boardRoom`).
    public static BoardRoom SheetRoom(InterviewConfig config) => SolutionShown(config) ? BoardRoom.Lesson : Room(config.Purpose);

    /// The walk flag (`formats/sheet.json` session.build.walk): a lesson whose teacher walks the learner through it, on the
    /// question kinds that have a walkthrough's prompt (`PromptName.walks`). Its sheet says a group goes up as the teacher explains.
    public static bool Walks(InterviewConfig config) => PromptName.Walks(config);

    /// The record flag (`formats/sheet.json` session.build.record): a lesson on a question of kind function with
    /// board data, when the host found a Python 3 and gave the engine a recorder (`InterviewConfig.recordsRuns`). Only then does
    /// the session have try, list run and step with no stored runs, and record the learner's runs.
    public static bool Records(InterviewConfig config)
    {
        if (config.RecordsRuns != true || !config.IsLearning || !config.UsesCues || config.Dossier.Sql is not null || config.Dossier.IsDesign
            || config.Dossier.IsBuildRound || config.Dossier.Signature is not Signature.Function) return false;
        return true;
    }

    /// The verbs the policy holds, out of `verbs`: every one under an off policy, else none. A held cue is dropped with no-right,
    /// silently.
    public static List<string> Held(BoardDrawingPolicy policy, List<string> verbs) => policy == BoardDrawingPolicy.Off ? verbs : [];

    /// When the session sheet says the session may draw: an interview's sheet names the moments (`formats/sheet.json` asked), a
    /// lesson's says nothing.
    public static SheetWhen When(BoardRoom room) => room == BoardRoom.Interview ? SheetWhen.Asked : SheetWhen.Always;

    /// The room a session's board is in: Learn's is a lesson, help's is help, everything else an interview. Nothing opens a
    /// debrief yet. A help session whose solution is shown is in a lesson (`InterviewEngine.boardRoom`).
    public static BoardRoom Room(SessionPurpose purpose) => purpose switch
    {
        SessionPurpose.Learn => BoardRoom.Lesson,
        SessionPurpose.Help => BoardRoom.Help,
        SessionPurpose.Interview => BoardRoom.Interview,
        _ => throw new ArgumentOutOfRangeException(nameof(purpose)),
    };

    /// What a question has, from its facts' `has` (`formats/board.schema.json` facts). Anything missing is false.
    public static BoardHas Has(JSONValue facts)
    {
        bool Flag(string key) => facts["has"]?[key]?.BoolValue ?? false;
        return new BoardHas(tests: Flag("tests"), estimates: Flag("estimates"), figures: Flag("figures"), stages: Flag("stages"));
    }

    /// How each input of a question is drawn, for the reader's check of a put's body (`formats/board.schema.json` now.inputs):
    /// each parameter by its draw's form, none when its type is never drawn, and each table as grid.
    public static Dictionary<string, string> Inputs(JSONValue facts)
    {
        var output = new Dictionary<string, string>();
        foreach (var p in facts["params"]?.ArrayValue ?? [])
        {
            if (p["name"]?.StringValue is not { } name) continue;
            output[name] = p["draw"]?["form"]?.StringValue ?? "none";
        }
        foreach (var table in facts["tables"]?.ArrayValue ?? [])
        {
            if (table["name"]?.StringValue is { } name && !output.ContainsKey(name)) output[name] = "grid";
        }
        return output;
    }
}
