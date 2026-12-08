// Ported whole. The live speech stack is `WindowsSpeechStack`, and the live factories read the microphone's privacy switch from the
// registry (`MicrophonePrivacy`, which the Mac asks the system's permission for).
using OpenGrind.Core;
using OpenGrind.Session;
using OpenGrind.Speech;

namespace OpenGrind.App;

/// The only ways the app builds the AI side: an interview's collaborators (whose models are
/// built from them: `SessionServices.Models`), the speech stack (models, voices, the
/// interview's microphone), and the setup screen's microphone check.
///
/// Practice must never call any of them. The one exception is a With AI Codebase room's assistant, asked for
/// only by its start sheet; an On your own room never asks. That is enforced by shape (a `PracticeModel` is made
/// from a dossier, a runner and a store, and has nowhere to put a model) and checked by
/// `PracticeNoAITests`, which swaps in factories that fail if called and walks practice from
/// the setup screen to History, and through the hand-over from a live interview.
public sealed record AIFactories
{
    /// The collaborators for one interview (chat models, speech, runner, store).
    public Func<AppModel, InterviewSetup, SessionServices> SessionServices { get; set; }
    /// The app's one speech stack, made on first use.
    public Func<OpenGrindPaths, SpeechStack> SpeechStack { get; set; }
    /// Opens the setup screen's microphone level meter.
    public Func<MicrophoneLevelMeter, Task> OpenMicrophone { get; set; }
    /// A With AI Codebase room's assistant, built only when its start sheet's Start is pressed. On your own never
    /// calls it.
    public Func<AppModel, CodebaseFormat, Task<CodebaseAssistantModels?>> CodebaseAssistant { get; set; } =
        (app, format) => app.MakeCodebaseAssistant(format);
    /// The model that writes a Codebase Interview's report, or a With AI practice's review when the person asks for it at Finish.
    public Func<AppModel, Task<(IChatModel, RoleModel)>> CodebaseReportModel { get; set; } = app => app.MakeCodebaseReportModel();
    /// Where the start sheet's key check asks: null is each provider's own free request; a test points it at a stub.
    public APIKeyVerifier? KeyVerifier { get; set; }

    public AIFactories(
        Func<AppModel, InterviewSetup, SessionServices> sessionServices, Func<OpenGrindPaths, SpeechStack> speechStack,
        Func<MicrophoneLevelMeter, Task> openMicrophone,
        Func<AppModel, CodebaseFormat, Task<CodebaseAssistantModels?>>? codebaseAssistant = null,
        Func<AppModel, Task<(IChatModel, RoleModel)>>? codebaseReportModel = null, APIKeyVerifier? keyVerifier = null)
    {
        SessionServices = sessionServices;
        SpeechStack = speechStack;
        OpenMicrophone = openMicrophone;
        if (codebaseAssistant is not null) CodebaseAssistant = codebaseAssistant;
        if (codebaseReportModel is not null) CodebaseReportModel = codebaseReportModel;
        KeyVerifier = keyVerifier;
    }

    /// What reads the microphone's switch is set before anything asks, once: the app's first reading of it is at launch.
    static AIFactories() => MicrophonePrivacy.Install();

    /// A fresh copy each time, as the Mac's value type is copied wherever it is kept.
    public static AIFactories Live => new(
        sessionServices: (app, setup) => app.LiveServices(setup),
        speechStack: paths => SpeechTestHooks.Stack(paths.Audio),
        openMicrophone: meter => meter.Start());
}
