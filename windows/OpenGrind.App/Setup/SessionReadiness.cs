// Ported whole. Windows' words for the system's own settings (the microphone's privacy switch), and a model with no file to download here (`IsAvailable`).
using OpenGrind.Core;
using OpenGrind.Session;
using Model = OpenGrind.Session.ModelManager.Model;

namespace OpenGrind.App;

/// What a Learn or Interview session still needs before it can start, worked out before Start from what is known without a network call or a
/// credential prompt: the models' keys and settings, the plan, the speech models on disk, the microphone permission. A pure value: the app makes one
/// with `AppModel.SessionReadiness(kind, mode, voice, speaksWithTeacher)`, which screens read where they draw, so it updates when a key is saved or a
/// download finishes.
///
/// It asks for no more than the session would refuse to start without, plus the voice models the session would load: a session never starts in a
/// voice mode without its voice.
public sealed record SessionReadiness
{
    /// Whether the chat models could be built now.
    public abstract record Chat
    {
        public sealed record Ready : Chat;
        /// No key for `Account`, which a chosen provider needs.
        public sealed record MissingKey(APIKeyAccount Account) : Chat;
        /// The key was checked this launch and refused.
        public sealed record RejectedKey(APIKeyAccount Account) : Chat;
        /// Settings → Models can't work as set: a server address, a model name. The words say where to fix it.
        public sealed record Settings(string Words) : Chat;
        public sealed record PlanSignIn : Chat;
        public sealed record PlanBuy : Chat;
        public sealed record PlanFixPayment : Chat;
        public sealed record PlanUsedUp : Chat;
        /// The plan is chosen and nothing is known of it yet: `Checking` while a check runs, else it failed or hasn't run.
        public sealed record PlanUnknown(bool Checking) : Chat;
        public sealed record PlanSignInAgain : Chat;
        public sealed record PlanRefused : Chat;
        public sealed record PlanUpdateRequired : Chat;
        public sealed record PlanNoAssistant : Chat;
    }

    /// An app task's framework, as the start sheet knows it: its packages on this PC, and whether its runtime can run it. `Name` is the
    /// framework's ("Spring Boot"); `Runtime` is what is needed to run it when this computer can't, null when it can.
    public sealed record Framework(string Name, Framework.PackagesType Packages, string? Runtime = null)
    {
        public abstract record PackagesType
        {
            public sealed record Ready : PackagesType;
            /// Not here; `Bytes` is what fetching them downloads.
            public sealed record Missing(long Bytes) : PackagesType;
            public sealed record Downloading(long Received, long Total) : PackagesType;
            /// The last try failed, in plain words.
            public sealed record Failed(string Why) : PackagesType;
        }
    }

    /// What fixes an item.
    public abstract record Fix
    {
        /// Paste a key for `Account`.
        public sealed record ChatKey(APIKeyAccount Account) : Fix;
        /// Something in Settings → Models that a key won't fix.
        public sealed record ModelSettings : Fix;
        /// Download these models (`AppModel.StartVoiceDownload`), about `Bytes` in all.
        public sealed record VoiceDownload(List<Model> Models, long Bytes) : Fix
        {
            public bool Equals(VoiceDownload? other) => other is not null && Bytes == other.Bytes && Models.SequenceEqual(other.Models);
            public override int GetHashCode() => HashCode.Combine(Models.Count, Bytes);
        }
        /// Allow the microphone in Windows' settings, or type instead.
        public sealed record MicrophoneDenied : Fix;
        public sealed record PlanSignIn : Fix;
        public sealed record PlanBuy : Fix;
        public sealed record PlanFixPayment : Fix;
        public sealed record PlanUsedUp : Fix;
        public sealed record PlanUnknown(bool Checking) : Fix;
        public sealed record PlanSignInAgain : Fix;
        public sealed record PlanRefused : Fix;
        public sealed record PlanUpdateRequired : Fix;
        public sealed record PlanNoAssistant : Fix;
        /// Install or update the runtime an app task's framework runs on.
        public sealed record FrameworkRuntime : Fix;
        /// Download an app task's framework packages, or wait for them.
        public sealed record FrameworkPackages(Framework.PackagesType Packages) : Fix;
        /// An online assessment's coding language has no toolchain here: install it, or pick another.
        public sealed record Toolchain(CodeLanguage Language) : Fix;
        /// An online assessment's tests: still coming down (`Checking`), or they couldn't be.
        public sealed record AssessmentTests(bool Checking) : Fix;

        /// The start sheet draws these as the compact plan-or-key choice (signed out) or the amber used-up line, which say what Start
        /// waits for themselves.
        public bool IsPlanChoice => this is PlanSignIn or PlanUsedUp;
    }

    public sealed record Item(Fix Fix, string Title, string Reason)
    {
        public string Id => Fix switch
        {
            Fix.ChatKey => "chatKey",
            Fix.ModelSettings => "modelSettings",
            Fix.VoiceDownload => "voiceDownload",
            Fix.MicrophoneDenied => "microphone",
            Fix.FrameworkRuntime => "frameworkRuntime",
            Fix.FrameworkPackages => "frameworkPackages",
            Fix.Toolchain => "runToolchain",
            Fix.AssessmentTests => "runTests",
            _ => "plan",
        };
    }

    /// `Voice` is the voice the setup chose. `AppleInstalled`: whether Apple's recogniser is installed, null while the system hasn't said (Windows has
    /// none). `SpeaksWithTeacher`: a Learn session, or a Build round: the teacher's model speaks (`InterviewSetup.SpeaksWithTeacher`).
    public sealed record Inputs(
        SessionKind Kind, IOMode Mode, Chat Chat, RecognitionSettings Recognition, VoiceSettings Voice, HashSet<Model> Downloaded, bool? AppleInstalled,
        MicrophoneAuthorization Microphone, SpeechDownloads.VoiceState Download, bool SpeaksWithTeacher)
    {
        /// The app offers the OpenGrind plan, so a missing key can be swapped for it.
        public bool OffersPlan { get; init; }
        /// The used-up words for the plan as last seen: the month's, or the packs'.
        public string UsedUpTitle { get; init; } = PlanWords.MonthUsedUpTitle;
        public string UsedUpReason { get; init; } = "Buy a pack, or use your own key.";
        /// Why the plan couldn't be checked, in its words.
        public string? PlanProblem { get; init; }
        /// Who the models are for, in the key's reason, when it is neither the interviewer nor the teacher ("assistant").
        public string? Speaker { get; init; }
        /// Whether there is a file to download for a model on this PC; null counts every model as available.
        public Func<Model, bool>? IsAvailable { get; init; }
    }

    /// In order: an app task's framework (`Adding`), the models' key or settings, the voice, the microphone.
    public List<Item> Items { get; private set; }
    /// The speech models the session would load that aren't on disk, in download order.
    public List<Model> MissingModels { get; }

    public bool IsReady => Items.Count == 0;

    /// An app task's framework can't run yet: Start waits whatever the session needs, a practice with no model included.
    public bool BlocksEveryStart => Items.Any(i => i.Id.StartsWith("framework", StringComparison.Ordinal) || i.Id.StartsWith("run", StringComparison.Ordinal));

    public Item? ItemWith(string id) => Items.FirstOrDefault(i => i.Id == id);

    public SessionReadiness(Inputs inputs)
    {
        if (inputs.Kind == SessionKind.Practice)
        {
            Items = [];
            MissingModels = [];
            return;
        }
        var items = new List<Item>();
        if (ChatItem(inputs) is { } chat) items.Add(chat);
        var missing = SpeechModels(inputs.Mode, inputs.Recognition, inputs.Voice, inputs.Downloaded, inputs.AppleInstalled, inputs.IsAvailable)
            .Where(m => !inputs.Downloaded.Contains(m)).ToList();
        if (missing.Count > 0)
        {
            var bytes = missing.Sum(m => m.ApproximateBytes);
            items.Add(new Item(new Fix.VoiceDownload(missing, bytes),
                inputs.Mode == IOMode.Voice ? "Download the voice models" : inputs.Mode == IOMode.VoiceInTextOut ? "Download the listening models" : "Download the voice",
                DownloadReason(inputs, bytes)));
        }
        if (inputs.Mode.HearsSpeech && inputs.Microphone is MicrophoneAuthorization.Denied or MicrophoneAuthorization.Restricted)
        {
            items.Add(new Item(new Fix.MicrophoneDenied(), "Allow the microphone",
                $"{(inputs.Mode == IOMode.Voice ? "Voice mode" : "Talking")} needs it. Turn it on in Settings → Privacy & security → Microphone, or type instead."));
        }
        Items = items;
        MissingModels = missing;
    }

    // Speech models

    /// Every speech model a session in `mode` would load (`InterviewSession.PrepareSpeech`), whether on disk or not, in the order to download
    /// them: what it can't run without first.
    ///
    /// The recogniser is the one `RecognizerChoice.Resolve` would pick now, so a downloaded stand-in for a missing choice counts, as it does
    /// when a session starts; with none that can run, it is the model the session asks for (`RecognizerChoice.MissingModel`).
    ///
    /// With Apple's recogniser chosen and the system not asked yet (`appleInstalled` null), it counts as able to run: nothing blocks and nothing
    /// is listed to download on a guess, so a quick click can't start a Parakeet download Apple's would have made needless. For any other choice
    /// an unknown answer counts as not installed, as before.
    ///
    /// `isAvailable`: a model there is no file for on Windows (the other Parakeet models, Kokoro) is never listed: the recogniser asked for stands
    /// in as v2, and a voice without its model is the system voice.
    public static List<Model> SpeechModels(
        IOMode mode, RecognitionSettings recognition, VoiceSettings voice, HashSet<Model> downloaded, bool? appleInstalled, Func<Model, bool>? isAvailable = null)
    {
        bool Available(Model model) => isAvailable?.Invoke(model) ?? true;
        switch (mode)
        {
            case IOMode.Text:
                return [];
            case IOMode.TextInVoiceOut:
                return SpeechStack.TtsModel(voice.Engine) is { } tts && Available(tts) ? [tts] : [];
            default:
                var choice = RecognizerChoice.Resolve(recognition.Model, recognizer =>
                    recognizer.Model is { } model ? downloaded.Contains(model) : appleInstalled ?? (recognition.Model == TurnRecognizer.Apple));
                List<Model> models = [Model.Vad];
                if (choice.Recognizer is { } recognizer)
                {
                    if (recognizer.Model is { } model) models.Add(model);
                }
                else if (choice.MissingModel is { } missing)
                {
                    models.Add(Available(missing) ? missing : TurnRecognizer.Recommended.Model ?? missing);
                }
                models.Add(Model.StreamingASR);
                // Talk and read speaks nothing: no voice to download.
                if (mode.SpeaksAloud && SpeechStack.TtsModel(voice.Engine) is { } speech && Available(speech)) models.Add(speech);
                return models;
        }
    }

    // Words

    private static Item? ChatItem(Inputs inputs)
    {
        var speaker = inputs.Speaker ?? (inputs.SpeaksWithTeacher ? "teacher" : "interviewer");
        return inputs.Chat switch
        {
            Chat.MissingKey m => new Item(new Fix.ChatKey(m.Account), inputs.OffersPlan ? "Add a key or use the plan" : $"Add your {m.Account.DisplayName}",
                KeyReason(m.Account, speaker, inputs.OffersPlan)),
            // The field's own line says it was refused; this says why the key is needed.
            Chat.RejectedKey r => new Item(new Fix.ChatKey(r.Account), inputs.OffersPlan ? "Check your key or use the plan" : $"Check your {r.Account.DisplayName}",
                KeyReason(r.Account, speaker, inputs.OffersPlan)),
            Chat.Settings s => new Item(new Fix.ModelSettings(), "Finish the model settings", s.Words),
            Chat.PlanSignIn => new Item(new Fix.PlanSignIn(), PlanWords.SignInTitle, "The plan belongs to your account. Or use your own key."),
            Chat.PlanSignInAgain => new Item(new Fix.PlanSignInAgain(), PlanWords.SignInAgainTitle, "Sign in again to use your plan, or use your own key."),
            Chat.PlanRefused => new Item(new Fix.PlanRefused(), PlanWords.RefusedTitle, "Sorry: this account can't use it. Your own key still works."),
            Chat.PlanUpdateRequired => new Item(new Fix.PlanUpdateRequired(), PlanWords.UpdateRequiredTitle,
                $"{new PlanFailure.UpdateRequired().Sentences().Reason} Update the app, or use your own key."),
            Chat.PlanUnknown u => new Item(new Fix.PlanUnknown(u.Checking), u.Checking ? "Checking your plan…" : PlanWords.CouldntCheckTitle,
                u.Checking ? "This takes a moment." : inputs.PlanProblem ?? "OpenGrind hasn't heard from the plan's server yet."),
            Chat.PlanBuy => new Item(new Fix.PlanBuy(), PlanWords.NoPlanTitle, "Get the monthly plan, buy a pack, or use your own key."),
            Chat.PlanFixPayment => new Item(new Fix.PlanFixPayment(), PlanWords.OnHoldTitle, "The monthly plan works again once the payment is fixed. Or use your own key."),
            Chat.PlanUsedUp => new Item(new Fix.PlanUsedUp(), inputs.UsedUpTitle, inputs.UsedUpReason),
            Chat.PlanNoAssistant => new Item(new Fix.PlanNoAssistant(), "The plan has no assistant yet",
                "With AI rounds can't run on the plan yet. Your own key works, or practise On your own."),
            _ => null,
        };
    }

    private static string DownloadReason(Inputs inputs, long bytes)
    {
        switch (inputs.Download)
        {
            case SpeechDownloads.VoiceState.Downloading downloading:
                return $"Downloading {downloading.Progress.BytesText}.";
            case SpeechDownloads.VoiceState.Failed failed:
                return failed.Problem.Message;
            default:
                var size = SpeechDownloads.ByteText(bytes);
                return DownloadWhy(inputs.Mode, inputs.SpeaksWithTeacher ? "teacher" : "interviewer", size);
        }
    }

    /// Why the voice models are worth the download, for a session in `mode` that speaks with `speaker` ("teacher").
    public static string DownloadWhy(IOMode mode, string speaker, string size)
    {
        var gives = mode switch
        {
            IOMode.VoiceInTextOut => $"let the {speaker} hear you accurately",
            IOMode.TextInVoiceOut => $"give the {speaker} a natural voice",
            _ => $"give the {speaker} a natural voice and accurate listening",
        };
        return $"These {gives}, on this PC. {size}, downloaded once.";
    }

    /// The same readiness with an app task's framework rows first.
    public SessionReadiness Adding(Framework? framework)
    {
        var copy = (SessionReadiness)MemberwiseClone();
        copy.Items = [.. FrameworkItems(framework), .. Items];
        return copy;
    }

    /// The same readiness with an online assessment's own rows first: the coding language's toolchain, then both parts' tests.
    public SessionReadiness AddingRun(AssessmentReadiness run)
    {
        var copy = (SessionReadiness)MemberwiseClone();
        copy.Items = [.. RunItems(run), .. Items];
        return copy;
    }

    /// What an online assessment needs beyond part 2's framework and assistant, as the start sheet knows it. `ToolchainFound`: the language's
    /// toolchain is here, null while nobody has looked. `TestsHere`: both parts' tests are on this computer, null while they are being fetched.
    public sealed record AssessmentReadiness(CodeLanguage Language, bool? ToolchainFound, bool? TestsHere);

    /// An online assessment's rows: the toolchain, then the tests.
    internal static List<Item> RunItems(AssessmentReadiness run)
    {
        var items = new List<Item>();
        if (run.ToolchainFound == false)
        {
            items.Add(new Item(new Fix.Toolchain(run.Language), $"Install {run.Language.DisplayName}",
                $"Part 1 is written in {run.Language.DisplayName}, and it isn't on this computer. Or pick another language."));
        }
        switch (run.TestsHere)
        {
            case null:
                items.Add(new Item(new Fix.AssessmentTests(true), "Getting the tests…", "Both parts' tests are downloaded before the clock starts."));
                break;
            case false:
                items.Add(new Item(new Fix.AssessmentTests(false), "Download the tests", "The tests couldn't be downloaded. Check the connection and try again."));
                break;
        }
        return items;
    }

    /// An app task's framework rows: the runtime it needs, then its packages.
    internal static List<Item> FrameworkItems(Framework? framework)
    {
        if (framework is null) return [];
        var items = new List<Item>();
        if (framework.Runtime is { } runtime) items.Add(new Item(new Fix.FrameworkRuntime(), $"Install what {framework.Name} runs on", runtime));
        string? reason = framework.Packages switch
        {
            Framework.PackagesType.Missing m => $"{framework.Name} packages, {SpeechDownloads.ByteText(m.Bytes)}, downloaded once.",
            Framework.PackagesType.Downloading d => $"Downloading {SpeechDownloads.ByteText(d.Received)} of {SpeechDownloads.ByteText(d.Total)}.",
            Framework.PackagesType.Failed f => f.Why,
            _ => null,
        };
        if (reason is not null) items.Add(new Item(new Fix.FrameworkPackages(framework.Packages), $"Download the {framework.Name} packages", reason));
        return items;
    }

    private static string KeyReason(APIKeyAccount account, string speaker, bool offersPlan)
    {
        var own = account == APIKeyAccount.Anthropic
            ? $"The {speaker} runs on Claude, with your own key."
            : $"Settings → Models uses {account.Provider.DisplayName} for this session.";
        return offersPlan ? own + " The OpenGrind plan needs no key." : own;
    }
}

#if !OG_PURE
public sealed partial class AppModel
{
    /// What a `kind` session in `mode` still needs now. `voice` is the voice the setup chose (Settings' by default); `speaksWithTeacher` is true
    /// for Learn and Build rounds (`InterviewSetup.SpeaksWithTeacher`), which is Learn's by default. `microphone` overrides the app's listened-to
    /// permission (tests); `chat` the models' own readiness (a Codebase round's).
    ///
    /// Asks no server and reads no key: whether a key is stored is seen once per account and kept until a key is saved or removed
    /// (`APIKeyController.IsKeyStored`), so this never shows a credential prompt and costs nothing on a redraw.
    public SessionReadiness SessionReadiness(
        SessionKind kind, IOMode mode, VoiceSettings? voice = null, bool? speaksWithTeacher = null, MicrophoneAuthorization? microphone = null,
        SessionReadiness.Chat? chat = null)
    {
        var teacher = speaksWithTeacher ?? kind.SpeaksWithTeacher;
        var chosen = voice ?? Settings.Voice;
        if (kind == SessionKind.Practice)
        {
            return new SessionReadiness(new SessionReadiness.Inputs(kind, mode, new SessionReadiness.Chat.Ready(), Settings.Recognition, chosen, [], false,
                MicrophoneAuthorization.Authorized, new SpeechDownloads.VoiceState.Idle(), teacher));
        }
        // Text mode never makes the speech stack; it needs nothing from it.
        var downloads = mode == IOMode.Text ? SpeechDownloadsIfMade : SpeechDownloads;
        return new SessionReadiness(new SessionReadiness.Inputs(kind, mode, chat ?? ChatReadiness(teacher), Settings.Recognition, chosen,
            downloads?.Downloaded ?? [], downloads is null ? false : downloads.AppleInstalledIfKnown, microphone ?? Microphone,
            downloads?.Voice ?? new SpeechDownloads.VoiceState.Idle(), teacher)
        {
            OffersPlan = OffersPlan, UsedUpTitle = PlanWords.UsedUpTitle(Plan), UsedUpReason = PlanChoiceSheet.Make(PlanChoiceSheet.KindType.UsedUp, Plan).Message,
            PlanProblem = PlanFailure?.Line, IsAvailable = downloads is null ? null : downloads.IsAvailable,
        });
    }

    /// Whether the chat models a session uses could be built now, and if not, what is missing. On the plan no key is needed: only an account,
    /// and a plan last seen active.
    public SessionReadiness.Chat ChatReadiness(bool speaksWithTeacher)
    {
        // The demo's models are scripted: no key or plan is needed.
        if (Options.Demo) return new SessionReadiness.Chat.Ready();
        if (UsesPlan)
        {
            return PlanStartCheck switch
            {
                PlanStartCheck.Ready => new SessionReadiness.Chat.Ready(),
                PlanStartCheck.SignIn => new SessionReadiness.Chat.PlanSignIn(),
                PlanStartCheck.Buy => new SessionReadiness.Chat.PlanBuy(),
                PlanStartCheck.FixPayment => new SessionReadiness.Chat.PlanFixPayment(),
                PlanStartCheck.UsedUp => new SessionReadiness.Chat.PlanUsedUp(),
                PlanStartCheck.Checking => new SessionReadiness.Chat.PlanUnknown(true),
                PlanStartCheck.SignInAgain => new SessionReadiness.Chat.PlanSignInAgain(),
                PlanStartCheck.Refused => new SessionReadiness.Chat.PlanRefused(),
                PlanStartCheck.UpdateRequired => new SessionReadiness.Chat.PlanUpdateRequired(),
                _ => new SessionReadiness.Chat.PlanUnknown(false),
            };
        }
        return OwnKeyReadiness(speaksWithTeacher) switch
        {
            OwnKeyReadinessResult.MissingKey m => new SessionReadiness.Chat.MissingKey(m.Account),
            OwnKeyReadinessResult.RejectedKey r => new SessionReadiness.Chat.RejectedKey(r.Account),
            OwnKeyReadinessResult.SettingsProblem s => new SessionReadiness.Chat.Settings(s.Why),
            _ => new SessionReadiness.Chat.Ready(),
        };
    }
}
#endif
