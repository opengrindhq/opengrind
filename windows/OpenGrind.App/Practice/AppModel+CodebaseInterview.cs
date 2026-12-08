using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Codebase question's Interview, and the review a With AI practice asks for at Finish.
public sealed partial class AppModel
{
    /// Attempts whose Codebase report or review is being written now: a second call for one waits for the first.
    public HashSet<string> CodebaseReportsWriting { get; } = [];

    // Starting

    /// What an Interview still needs before Start: the plan or a key for the interviewer and the report, the
    /// assistant's too with AI, and the voice for a spoken round.
    public SessionReadiness CodebaseInterviewReadiness(CodebaseFormat format, IOMode mode, VoiceSettings? voice = null)
    {
        var interviewer = ChatReadiness(speaksWithTeacher: false);
        SessionReadiness.Chat assistant = new SessionReadiness.Chat.Ready();
        if (format.WithAI && interviewer is SessionReadiness.Chat.Ready && !Options.Demo)
        {
            if (UsesPlan)
            {
                if (Plan?.Roles is { HasAssistant: false }) assistant = new SessionReadiness.Chat.PlanNoAssistant();
            }
            else
            {
                assistant = AssistantKeyReadiness(format);
            }
        }
        return SessionReadiness(SessionKind.Interview, mode, voice, chat: interviewer is SessionReadiness.Chat.Ready ? assistant : interviewer);
    }

    /// The sheet's Start on an Interview: the question with what it holds back, the interviewer prepared and started, the assistant for
    /// a With AI format, then the room. A failure keeps the sheet up with why.
    public async void StartCodebaseInterviewFromSheet(CodebaseStartModel sheet)
    {
        if (!ReferenceEquals(CodebaseStart, sheet) || sheet.IsStarting || PracticeOpening is not null || !CanStartSomethingNew) return;
        sheet.IsStarting = true;
        sheet.Failure = null;
        PracticeOpening = sheet.Entry.Id;
        try
        {
            await EnterCodebaseInterview(sheet);
        }
        catch (Exception error)
        {
            Log.Error($"Codebase interview on {sheet.Entry.Id} didn't start: {error.Message}");
            if (ReferenceEquals(CodebaseStart, sheet))
            {
                sheet.Failure = error.Message;
                sheet.IsStarting = false;
            }
        }
        finally { PracticeOpening = null; }
    }

    private async Task EnterCodebaseInterview(CodebaseStartModel sheet)
    {
        var id = sheet.Entry.Id;
        var format = sheet.Format;
        var question = await LoadCodebaseQuestion(id);
        var held = await CodebaseHeldBackLoader(id)();
        var language = ChosenCodebaseLanguage(question, sheet);
        var dossier = question.InterviewDossier(format, held, language)
            ?? throw new PlanSessionError($"This question has no interviewer's notes for {format.Title} yet.");
        var assistant = format.WithAI ? await Factories.CodebaseAssistant(this, format) : null;
        SettleChoice();
        var settings = await SessionSettings(Settings);
        settings.Voice = Settings.Voice;
        var setup = new InterviewSetup(
            dossier, language, SessionStore.CodebaseMinutes, settings.Interview.Strictness, sheet.Mode, interviewerName: settings.Interview.InterviewerName,
            candidateName: settings.Interview.CandidateName, kind: SessionKind.Interview)
        {
            Board = null,
        };
        // The room's own session runs the tests and keeps the record: the interview saves nothing and runs nothing itself.
        var services = Services(setup) with { Store = null, Runner = null };
        var interview = new InterviewSession(setup, settings, services);
        await interview.SetReportAtEnd(false);
        await interview.Prepare();
        var state = interview.State;
        if (state.Status is SessionStatus.Blocked blocked) throw new PlanSessionError(blocked.Blocker.Message);
        if (!ReferenceEquals(CodebaseStart, sheet))
        {
            await interview.Cancel();
            return;
        }
        await interview.Start();
        var session = new CodebaseSession(question, format, language, Runner, assistant: assistant);
        if (sheet.Model == CodebaseAssistantModel.Strong && session.Rights?.StrongOnRequest == true)
        {
            try { session.Choose(CodebaseAssistantModel.Strong); } catch { }
        }
        var link = new CodebaseInterviewLink(interview, session);
        ReplaceSetup(null);
        if (!sheet.IsRandom) StandOnCodebaseQuestion(id);
        var practice = CodebasePractice(session, link, sheet.IsRandom);
        // The round opens on its plan; its clock runs while the card is up.
        if (practice.Codebase is { } fresh) fresh.ShowsKickoff = true;
        Log.Notice($"Codebase interview started on {id} ({RawEnum.Of(format)}, {language.DisplayName}, {sheet.Mode})");
        ShowPractice(practice);
    }

    // The report and the review

    /// Writes a Codebase attempt's report (an Interview) or review (a With AI practice, when asked for), saves it beside the attempt, and
    /// returns it. One call on the report's model, through `Factories`.
    public async Task<CodebaseReport> WriteCodebaseReport(string sessionID, CodebaseReportKind kind)
    {
        if (CodebaseReportsWriting.Contains(sessionID)) throw new PlanSessionError("This report is already being written.");
        CodebaseReportsWriting.Add(sessionID);
        try
        {
            var sessions = Store;
            var saved = await Task.Run(() => sessions.Load(sessionID));
            var directory = saved.Directory;
            var attempt = directory.ReadCodebase() ?? throw new PlanSessionError("The attempt's work log is missing.");
            var question = await LoadCodebaseQuestion(attempt.Question);
            var held = await CodebaseHeldBackLoader(attempt.Question)();
            var input = new CodebaseReportInput(kind, question, attempt.Format, held, attempt);
            var (model, choice) = await Factories.CodebaseReportModel(this);
            var writer = new CodebaseReportWriter(choice.Model, effort: choice.Effort);
            var (report, _) = await writer.Generate(input, model);
            directory.WriteCodebaseReport(report);
            Log.Notice($"Codebase {RawEnum.Of(kind)} written for {sessionID}");
            return report;
        }
        finally { CodebaseReportsWriting.Remove(sessionID); }
    }

    /// The report's model, from the plan or the person's own key, as an Interview's report is made.
    public async Task<(IChatModel, RoleModel)> MakeCodebaseReportModel()
    {
        if (Options.Demo) throw new PlanSessionError("The demo writes no report.");
        var sessionSettings = await SessionSettings(Settings, forReport: true);
        var model = new ChatModelFactory(sessionSettings, Keys, plan: PlanAccess).MakeModel(ModelRole.Report);
        return (model, sessionSettings.Models.Report);
    }
}
