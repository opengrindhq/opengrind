using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.LLM;
using OpenGrind.Runner;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A Codebase question's part of the start sheet: the format, Fast or Strong where it allows a choice, and
/// the project's languages. The sheet's `SetupModel` owns it and sets its kind and talk mode as Start is pressed.
public sealed class CodebaseStartModel : Observable
{
    public Guid Id { get; } = Guid.NewGuid();
    public CatalogEntry Entry { get; }
    private CodebaseFormat format;
    public CodebaseFormat Format { get => format; set => Set(ref format, value); }
    /// Practice, or an Interview.
    public SessionKind Kind { get; set; }
    private CodebaseAssistantModel model = CodebaseAssistantModel.Fast;
    public CodebaseAssistantModel Model { get => model; set => Set(ref model, value); }
    /// The languages the project comes in, once the question is read. The sheet's Language row shows only for two or more.
    private List<CodeLanguage> languages = [];
    public List<CodeLanguage> Languages { get => languages; set => Set(ref languages, value); }
    /// The language picked: null until the question is read, then the one last chosen when the project has it.
    private CodeLanguage? language;
    public CodeLanguage? Language { get => language; set => Set(ref language, value); }
    /// The language an "again" asks for, picked once the project is read if it comes in it.
    public CodeLanguage? PreferredLanguage { get; set; }
    /// An app task's frameworks, once the question is read; empty for a project. The sheet's Framework row offers them in place of
    /// languages, and the one picked is the one whose code is `Language`.
    private List<CodebaseFramework> frameworks = [];
    public List<CodebaseFramework> Frameworks { get => frameworks; set => Set(ref frameworks, value); }
    /// The question's phases, once it is read: the format tiles say what each format runs.
    private List<CodebasePhase> phases = [];
    public List<CodebasePhase> Phases { get => phases; set => Set(ref phases, value); }
    /// The framework picked, for an app task.
    public CodebaseFramework? Framework => Frameworks.FirstOrDefault(f => f.Language == Language);
    /// The picked framework's packages and runtime on this PC, for Before you start; null until known, and for a project.
    private SessionReadiness.Framework? frameworkState;
    public SessionReadiness.Framework? FrameworkState { get => frameworkState; set => Set(ref frameworkState, value); }
    /// An app task, known from its topic before the question is read.
    public bool IsApp => Frameworks.Count > 0 || Entry.Topics.FirstOrDefault()?.StartsWith("apps/", StringComparison.Ordinal) == true;
    /// Start waits while an app task's framework is still being looked at: before the question is read, and after a new pick.
    public bool WaitsForFramework => IsApp && FrameworkState is null;
    /// A random interview's pick: its room keeps the question unnamed and puts no page under it, as every random room does.
    public bool IsRandom { get; set; }
    /// An Interview's way of talking: typed, or aloud.
    public IOMode Mode { get; set; } = IOMode.Text;
    private bool isStarting;
    public bool IsStarting { get => isStarting; set => Set(ref isStarting, value); }
    private string? failure;
    public string? Failure { get => failure; set => Set(ref failure, value); }
    /// The practice kept on this question, unfinished: the sheet offers Resume practice beside starting fresh. Null when there is none.
    private CodebaseKept? kept;
    public CodebaseKept? Kept { get => kept; set => Set(ref kept, value); }
    /// Start was pressed over a kept practice: the sheet asks before it is thrown away.
    private bool asksToDiscard;
    public bool AsksToDiscard { get => asksToDiscard; set => Set(ref asksToDiscard, value); }

    public CodebaseStartModel(CatalogEntry entry, CodebaseFormat format, SessionKind kind = SessionKind.Practice)
    {
        Entry = entry;
        this.format = format;
        Kind = kind;
    }
}

public sealed partial class AppModel
{
    /// The assistant's demo pace: a real reply's by default, instant in tests.
    public ScriptedChatModel.Pacing DemoAssistantPacing { get; set; } = ScriptedChatModel.Pacing.Realistic;
    /// How long after a change a Codebase practice is kept again; a test app keeps only on Back and quitting, so nothing it checks moves
    /// under it.
    public TimeSpan? CodebaseKeepPause { get; set; } = TimeSpan.FromSeconds(2);

    // Formats

    /// The format a Codebase question opens on: the one picked on its page, else the first it offers. With AI formats come first, since
    /// those are what is new.
    public CodebaseFormat? CodebaseFormatFor(string id, List<CodebaseFormat> offered)
    {
        if (CodebaseFormatChoice.TryGetValue(id, out var picked) && offered.Contains(picked)) return picked;
        return offered.Count > 0 ? offered[0] : null;
    }

    // Loading

    /// The question as the room may read it, with its hidden tests: the catalog's page with its hidden tests, fetched once and kept (as
    /// `LoadDossier`; a local catalog folder isn't read on Windows). Offline without them, a Run has the examples only. A tour reads the page's
    /// own copy (`fetch: false`), as it does for every other room.
    public async Task<CodebaseQuestion> LoadCodebaseQuestion(string id, bool fetch = true)
    {
        if (Repo is not { } repo || Entry(id) is not { } entry) throw new ProblemLibraryError.NotFound(id);
        byte[]? tests = null;
        if (fetch && entry.HasCodeJudge && repo.TestsFile(id) is { } file && TestsCache is { } cache)
        {
            try
            {
                tests = await cache.Tests(file.Hash, ShardBase, [file.Hash]);
                TestsMissing.Remove(id);
            }
            catch (Exception error)
            {
                TestsMissing.Add(id);
                Log.Error($"Hidden tests for {id}: {error.Message}");
            }
        }
        return await Task.Run(() => repo.CodebaseQuestionFor(id, tests));
    }

    /// Loads what a Codebase question holds back, when the code that needs it asks: On your own's explain keys in the room, the chapter
    /// behind the page's Show solution. Never the assistant.
    public Func<Task<CodebaseHeldBack>> CodebaseHeldBackLoader(string id)
    {
        var repo = Repo;
        var cache = TestsCache;
        var shardBase = ShardBase;
        return async () =>
        {
            if (repo is null || cache is null || repo.HeldFile(id) is not { } file) throw new ProblemLibraryError.NotFound(id);
            return CodebasePage.HeldBack(await cache.Tests(file.Hash, shardBase, [file.Hash]));
        };
    }

    // Starting

    /// The start sheet's Codebase part while the sheet is up for a Codebase question.
    public CodebaseStartModel? CodebaseStart => Setup?.Codebase;

    /// The sheet's Start: the room, with the assistant built for it now. A model that can't be built keeps the sheet up with why.
    public void StartCodebaseFromSheet(CodebaseStartModel sheet)
    {
        if (!ReferenceEquals(CodebaseStart, sheet) || sheet.IsStarting) return;
        sheet.IsStarting = true;
        sheet.Failure = null;
        OpenCodebaseRoom(sheet.Entry.Id, sheet.Format, sheet.Model, sheet);
    }

    /// The language a Codebase room opens in: the last one chosen for a Codebase room when the project has it, else the last one used
    /// anywhere, else the project's first.
    public CodeLanguage CodebaseLanguage(CodebaseQuestion question)
    {
        foreach (var preferred in new[] { Settings.Interview.CodebaseLanguage, (CodeLanguage?)Settings.Interview.Language })
            if (preferred is { } language && question.Languages.Contains(language)) return language;
        return question.Languages.Count > 0 ? question.Languages[0] : CodeLanguage.Python;
    }

    /// The language an app task's room opens in: its framework's, the last framework chosen when the task comes in it, else the task's
    /// first.
    public CodeLanguage CodebaseFrameworkLanguage(CodebaseQuestion question)
    {
        var remembered = question.Frameworks.FirstOrDefault(f => f.Id == Settings.Interview.CodebaseFramework);
        return (remembered ?? question.Frameworks.FirstOrDefault())?.Language ?? CodebaseLanguage(question);
    }

    /// Reads the sheet's question for the languages it comes in, and sets the Language row to the last choice. An app task's Framework row
    /// is set to the last framework chosen, and Before you start learns where its packages stand. A question that can't be read leaves the
    /// row out; Start reports the same failure.
    public async Task LoadStartLanguages(CodebaseStartModel sheet)
    {
        if (sheet.Kept is null) sheet.Kept = await KeptCodebase(sheet.Entry.Id);
        if (sheet.Languages.Count > 0) return;
        CodebaseQuestion question;
        try { question = await LoadCodebaseQuestion(sheet.Entry.Id); } catch { return; }
        await ApplyStartLanguages(sheet, question);
    }

    /// The sheet's rows from a question already read: its languages or frameworks, and where the picked framework stands.
    public async Task ApplyStartLanguages(CodebaseStartModel sheet, CodebaseQuestion question)
    {
        sheet.Languages = question.Languages;
        sheet.Frameworks = question.Frameworks;
        sheet.Phases = question.Phases;
        sheet.Language = sheet.PreferredLanguage is { } wanted && question.Languages.Contains(wanted) ? wanted
            : question.IsApp ? CodebaseFrameworkLanguage(question) : CodebaseLanguage(question);
        await RefreshFramework(sheet);
    }

    /// The Framework row's pick.
    public void ChooseFramework(CodebaseFramework framework, CodebaseStartModel sheet)
    {
        sheet.Language = framework.Language;
        sheet.FrameworkState = null;
        _ = RefreshFramework(sheet);
    }

    /// Where the sheet's framework stands on this PC: its runtime, and its packages. A download already going is followed.
    public async Task RefreshFramework(CodebaseStartModel sheet)
    {
        if (sheet.Framework is not { } framework || Stacks.Named(framework.Id) is not { } stack) return;
        var runtime = await Runner.RuntimeProblem(stack);
        var packages = PackageStore.Shared.State(stack);
        if (sheet.Framework?.Id != framework.Id) return;
        sheet.FrameworkState = new SessionReadiness.Framework(stack.Name, Packages(packages), runtime);
        if (packages is PackageState.Downloading) DownloadFrameworkPackages(sheet);
    }

    /// Before you start's Download: the framework's packages, once, with the row following the bytes. It keeps going if the sheet closes;
    /// a sheet opened later follows it.
    public void DownloadFrameworkPackages(CodebaseStartModel sheet)
    {
        if (sheet.Framework is not { } framework || Stacks.Named(framework.Id) is not { } stack) return;
        if (sheet.FrameworkState?.Packages is SessionReadiness.Framework.PackagesType.Ready) return;
        var runtime = sheet.FrameworkState?.Runtime;
        var main = new MainActor();
        void Show(PackageState state) => main.Post(() =>
        {
            if (sheet.Framework?.Id == framework.Id) sheet.FrameworkState = new SessionReadiness.Framework(stack.Name, Packages(state), runtime);
        });
        Show(new PackageState.Downloading(0, stack.TotalBytes));
        _ = Task.Run(async () =>
        {
            try { await PackageStore.Shared.Provide(stack, Show); } catch { }
        });
    }

    public static SessionReadiness.Framework.PackagesType Packages(PackageState state) => state switch
    {
        PackageState.Ready => new SessionReadiness.Framework.PackagesType.Ready(),
        PackageState.Missing m => new SessionReadiness.Framework.PackagesType.Missing(m.Bytes),
        PackageState.Downloading d => new SessionReadiness.Framework.PackagesType.Downloading(d.Received, d.Total),
        PackageState.Failed f => new SessionReadiness.Framework.PackagesType.Failed(f.Reason),
        _ => new SessionReadiness.Framework.PackagesType.Missing(0),
    };

    /// The language a started room opens in: the sheet's pick when the project has it, else `CodebaseLanguage`. A pick is remembered for
    /// the next Codebase room: an app task's as its framework.
    public CodeLanguage ChosenCodebaseLanguage(CodebaseQuestion question, CodebaseStartModel? sheet)
    {
        if (sheet?.Language is not { } pick || !question.Languages.Contains(pick))
            return question.IsApp ? CodebaseFrameworkLanguage(question) : CodebaseLanguage(question);
        if (question.Frameworks.FirstOrDefault(f => f.Language == pick) is { } framework)
            UpdateSettings(s => s.Interview.CodebaseFramework = framework.Id);
        else
            UpdateSettings(s => s.Interview.CodebaseLanguage = pick);
        return pick;
    }

    /// Reads the question, builds the assistant for a With AI format (and only then), and opens the room on the question's page.
    public async void OpenCodebaseRoom(string id, CodebaseFormat format, CodebaseAssistantModel model, CodebaseStartModel? sheet = null)
    {
        if (PracticeOpening is not null || !CanStartSomethingNew) return;
        PracticeOpening = id;
        try
        {
            var question = await LoadCodebaseQuestion(id);
            await EnterCodebase(question, format, model, sheet);
        }
        catch (Exception error)
        {
            Log.Error($"Codebase room on {id} didn't open: {error.Message}");
            if (sheet is not null && ReferenceEquals(CodebaseStart, sheet))
            {
                sheet.Failure = error.Message;
                sheet.IsStarting = false;
            }
            else
            {
                AppProblem = $"The question couldn't be opened: {error.Message}";
            }
        }
        finally { PracticeOpening = null; }
    }

    /// The room on a question already read. The assistant is built here and only for a With AI format, through `Factories`, so a test can
    /// see that On your own never asks for one.
    /// `kept`: a practice kept to resume, opened again as it was left, in its own format and language.
    public async Task EnterCodebase(
        CodebaseQuestion question, CodebaseFormat format, CodebaseAssistantModel model, CodebaseStartModel? sheet = null, CodebaseKept? kept = null)
    {
        var id = question.Id;
        format = kept?.Format ?? format;
        var assistant = format.WithAI ? await Factories.CodebaseAssistant(this, format) : null;
        if (!CanStartSomethingNew || (sheet is not null && !ReferenceEquals(CodebaseStart, sheet))) return;
        var language = kept?.Language ?? ChosenCodebaseLanguage(question, sheet);
        var session = new CodebaseSession(
            question, format, language, Runner, assistant: assistant, heldBack: format == CodebaseFormat.OnYourOwn ? CodebaseHeldBackLoader(id) : null);
        if (kept is not null)
        {
            session.Resume(kept.Attempt, kept.Resume.GatePassed, kept.Resume.RevealedKeys);
        }
        else if (model == CodebaseAssistantModel.Strong && session.Rights?.StrongOnRequest == true)
        {
            try { session.Choose(CodebaseAssistantModel.Strong); } catch { }
        }
        if (sheet is not null) ReplaceSetup(null);
        if (sheet?.IsRandom != true) StandOnCodebaseQuestion(id);
        var practice = CodebasePractice(session, isRandom: sheet?.IsRandom == true, kept: kept);
        // A fresh room opens on its plan (`CodebaseKickoffView`); a resumed one where it was left.
        if (practice.Codebase is { } fresh) fresh.ShowsKickoff = kept is null;
        Log.Notice($"Codebase practice {(kept is null ? "started" : "resumed")} on {id} ({RawEnum.Of(format)}, {language.DisplayName})");
        WireCodebaseRoom(practice);
        ShowPractice(practice);
        if (format == CodebaseFormat.OnYourOwn) LoadCodebaseHelpRound(practice, question, language);
    }

    /// The Practice model of a Codebase room, for a practice, a start over and an Interview alike. Its problem is the session's own
    /// question, filled in for the room's language, never the question as given: the record it saves carries that statement.
    public PracticeModel CodebasePractice(CodebaseSession session, CodebaseInterviewLink? interview = null, bool isRandom = false, CodebaseKept? kept = null) =>
        new(session.Question.Dossier, session.Language, isRandom, Settings, Runner, Store, testsMissing: session.Question.TestsMissing, codebase: session,
            interview: interview, kept: kept) { KeepPause = CodebaseKeepPause };

    /// Lets a Codebase room start over in another language through the app (`RestartCodebase`).
    public void WireCodebaseRoom(PracticeModel practice)
    {
        var weakApp = new WeakReference<AppModel>(this);
        var weakPractice = new WeakReference<PracticeModel>(practice);
        practice.RestartCodebase = async language =>
        {
            if (!weakApp.TryGetTarget(out var app) || !weakPractice.TryGetTarget(out var room)) return false;
            return await app.RestartCodebase(room, language);
        };
    }

    /// The room's language menu: a fresh attempt at the same question in `language`, in the same format and
    /// with the same assistant and model (reused, never built again). Work done so far is kept to resume as Back keeps it, so nothing is
    /// lost and nothing is judged; with none, the old room just goes. Returns false when the room stays open: the keep failed, or the
    /// project doesn't come in `language`.
    public async Task<bool> RestartCodebase(PracticeModel old, CodeLanguage language)
    {
        if (!ReferenceEquals(Practice, old) || old.Codebase is not { } room || old.CodebaseInterview is not null || old.CodebaseHelpLive || old.IsFinished
            || HoldsRoomActions) return false;
        CodebaseSession session;
        try { session = room.Session.Fresh(language); }
        catch (Exception error)
        {
            AppProblem = $"The question couldn't be opened in {language.DisplayName}: {error.Message}";
            return false;
        }
        await old.SyncCodebaseFromPage();
        if (!ReferenceEquals(Practice, old)) return false;
        // The same keep Back makes; a failed one keeps the room open with its reason. Nothing to keep keeps nothing.
        if (!await old.FlushCodebaseKeep() || !ReferenceEquals(Practice, old)) return false;
        var question = room.Session.Original;
        old.Close();
        ClearPractice();
        UpdateSettings(s => s.Interview.CodebaseLanguage = language);
        var next = CodebasePractice(session);
        Log.Notice($"Codebase practice on {question.Id} started over in {language.DisplayName}");
        WireCodebaseRoom(next);
        ShowPractice(next);
        if (session.Format == CodebaseFormat.OnYourOwn) LoadCodebaseHelpRound(next, question, language);
        _ = ReloadHistory();
        return true;
    }

    /// On your own offers Ask Sam once the teacher has what it works from: the dossier, the bugs and the chapter, from
    /// what the room holds back. Read from the catalog only, never a model; a question without a dossier offers no help.
    public async void LoadCodebaseHelpRound(PracticeModel practice, CodebaseQuestion question, CodeLanguage language)
    {
        var load = CodebaseHeldBackLoader(question.Id);
        CodebaseHeldBack held;
        try { held = await load(); } catch { return; }
        if (practice.Codebase is { } room) room.HelpRound = question.InterviewDossier(CodebaseFormat.OnYourOwn, held, language);
    }

    /// Puts the question's page under the room, as Practice from a list does.
    public void StandOnCodebaseQuestion(string id) => StandOnQuestion(id);

    /// The assistant's models: the plan's or the person's own, and in a demo run a scripted stand-in that reaches nothing.
    public async Task<CodebaseAssistantModels?> MakeCodebaseAssistant(CodebaseFormat format)
    {
        if (!format.WithAI) return null;
        if (Options.Demo) return DemoAssistant(format, DemoAssistantPacing);
        if (UsesPlan && Plan?.Roles is { HasAssistant: false })
            throw new PlanSessionError("The plan has no assistant yet. Use your own key, or practise On your own.");
        var sessionSettings = await SessionSettings(Settings);
        try
        {
            return new ChatModelFactory(sessionSettings, Keys, plan: PlanAccess).MakeCodebaseAssistant(format);
        }
        catch (ChatModelFactoryError.MissingAPIKey missing) when (OffersPlan)
        {
            throw new PlanSessionError(new SessionBlocker.MissingAPIKey(missing.Account).MessageOffering(offersPlan: true));
        }
    }

    /// A demo's assistant: scripted, reads nothing and is never a provider (`CodebaseDemoAssistant`).
    public static CodebaseAssistantModels DemoAssistant(CodebaseFormat format, ScriptedChatModel.Pacing? pacing = null) =>
        CodebaseDemoAssistant.Make(format, pacing);

    // Readiness

    /// What a With AI room still needs before Start: the plan with an assistant, or the person's own key for the assistant (and the
    /// thinker's, for Strong). On your own needs nothing. Asks no server and reads no key, as `SessionReadiness` doesn't.
    public SessionReadiness CodebaseReadiness(CodebaseFormat format)
    {
        SessionReadiness.Chat chat = new SessionReadiness.Chat.Ready();
        if (format.WithAI && !Options.Demo)
        {
            if (UsesPlan)
            {
                chat = ChatReadiness(speaksWithTeacher: false);
                if (chat is SessionReadiness.Chat.Ready && Plan?.Roles is { HasAssistant: false }) chat = new SessionReadiness.Chat.PlanNoAssistant();
            }
            else
            {
                chat = AssistantKeyReadiness(format);
            }
        }
        return new SessionReadiness(new SessionReadiness.Inputs(SessionKind.Interview, IOMode.Text, chat, Settings.Recognition, Settings.Voice, [], false,
            MicrophoneAuthorization.Authorized, new SpeechDownloads.VoiceState.Idle(), false)
        {
            OffersPlan = OffersPlan, UsedUpTitle = PlanWords.UsedUpTitle(Plan), UsedUpReason = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, Plan).Message,
            PlanProblem = PlanFailure?.Line, Speaker = "assistant",
        });
    }

    /// Whether the assistant's models could be built from the person's own keys and servers, with the keys only seen.
    public SessionReadiness.Chat AssistantKeyReadiness(CodebaseFormat format)
    {
        var roles = new List<ModelRole> { ModelRole.Assistant };
        if (format.Assistant?.StrongOnRequest == true) roles.Add(ModelRole.Thinker);
        var seen = new Dictionary<APIKeyAccount, string>();
        foreach (var role in roles)
        {
            if (settings.Models[role].Provider.KeyAccount is not { } account) continue;
            var controller = KeyController(account);
            if (controller.Status is APIKeyController.StatusType.Rejected && account.Provider.RequiresKey) return new SessionReadiness.Chat.RejectedKey(account);
            if (controller.IsKeyStored) seen[account] = "stand-in";
        }
        var standIn = new APIKeyStore(new InMemorySecretBackend(seen), new Dictionary<string, string>());
        try
        {
            _ = new ChatModelFactory(settings, standIn).MakeCodebaseAssistant(format);
            return new SessionReadiness.Chat.Ready();
        }
        catch (ChatModelFactoryError.MissingAPIKey missing)
        {
            return new SessionReadiness.Chat.MissingKey(missing.Account);
        }
        catch (Exception error)
        {
            return new SessionReadiness.Chat.Settings(error.Message);
        }
    }

    /// The plan's line under Start, only when the plan says what a With AI practice uses.
    public string? CodebasePlanNote()
    {
        if (!UsesPlan || Options.Demo || PlanStartCheck != PlanStartCheck.Ready || Plan?.Estimates?.Assisted is null) return null;
        return "This session runs on your OpenGrind plan." + (PlanUse.StartNote(PlanUse.Kind.Assisted, Plan) is { } note ? $" {note}" : "");
    }
}
