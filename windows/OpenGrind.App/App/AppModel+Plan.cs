// Ported in part: the paid plan and the sign-in: the plan's state, its pages, the account and which account is meant.
// Missing: the plan's roles for a session, `PlanRoutedModel`'s use, the used-up sheet's use inside a room, the room's session on the plan.
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The paid plan and Google sign-in. The plan's server is found through `planBase` in the signed pointer; with none, or while
/// signed out, the app offers no plan, except the line in Settings → Models that says to sign in.
public sealed partial class AppModel
{
    // The account and the plan's state

    private CommunityClient.Account? account;
    /// Signed in with GitHub or Google (credential store), for sharing and "asked this too".
    public CommunityClient.Account? Account
    {
        get => account;
        internal set
        {
            var old = account;
            if (!Set(ref account, value)) return;
            // Clients built for a plan session read the session through this, so a sign-in after a 401 reaches their next Retry.
            planSession.Set(account?.Session ?? "", account?.AccountID);
            // Another session, or none: what a request began under is no longer this account's to write (`RefreshPlan`).
            if (account?.Session != old?.Session) planGeneration += 1;
        }
    }

    /// The signed-in session as plan clients read it, and which plan request is the newest: a reply is kept only if nothing (a newer request, a
    /// sign-out, another account) has happened since it began.
    internal readonly PlanSession planSession = new("");
    private int planGeneration;
    /// What API requests go through; tests replace it.
    public HttpClient CommunitySession { get; set; } = SharedHttp;
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(60) };
    /// Opens a checkout or manage page in the browser; tests replace it.
    public Action<Uri> OpenPlanURL { get; set; } = url => _ = Windows.System.Launcher.LaunchUriAsync(url);
    /// How many plan requests are in flight, whatever order their replies come in: `IsPlanBusy` is true while any is.
    private int planInFlight;

    private CommunityClient.Account? pendingAccountSwitch;
    /// A sign-in again that came back as another OpenGrind account, held until the person says to switch to it. It is not saved, no write is sent
    /// under it and no client uses it until then.
    public CommunityClient.Account? PendingAccountSwitch
    {
        get => pendingAccountSwitch;
        private set => Set(ref pendingAccountSwitch, value);
    }

    private PlanState? plan;
    /// The paid plan as last seen: from the last fetch, kept on disk so the start check needs no network. Null when signed out or
    /// never fetched.
    public PlanState? Plan
    {
        get => plan;
        internal set => Set(ref plan, value);
    }

    private string? planProblem;
    /// Why the last fetch of the plan, a checkout or the manage page failed, in words.
    public string? PlanProblem
    {
        get => planProblem;
        private set => Set(ref planProblem, value);
    }

    private bool isPlanBusy;
    /// A plan fetch, a checkout or the manage page is in flight.
    public bool IsPlanBusy
    {
        get => isPlanBusy;
        private set => Set(ref isPlanBusy, value);
    }

    private PlanChoiceSheet.Choice? planPageOpening;
    /// The plan page being asked for now (checkout, a pack, manage), so its button can say so.
    public PlanChoiceSheet.Choice? PlanPageOpening
    {
        get => planPageOpening;
        private set => Set(ref planPageOpening, value);
    }

    private PlanSheetRequest? planSheet;
    /// The sheet that says the plan has nothing to run on, with what to do about it; null when it isn't up.
    public PlanSheetRequest? PlanSheet
    {
        get => planSheet;
        set => Set(ref planSheet, value);
    }

    private Uri? planBaseOverride;
    /// Where the plan's server is, for tests, which have no signed pointer to carry one. Observed, like the pointer's.
    public Uri? PlanBaseOverride
    {
        get => planBaseOverride;
        set
        {
            if (!Set(ref planBaseOverride, value)) return;
            Changed(nameof(PlanBase));
            Changed(nameof(OffersPlan));
        }
    }
    private Uri? pointerPlanBase;
    private PlanFailure? planFailure;
    /// Why the last plan request failed, sorted, for the card's and the sheet's buttons (sign in again, update, try again).
    public PlanFailure? PlanFailure
    {
        get => planFailure;
        private set => Set(ref planFailure, value);
    }

    private bool isKeySheetPresented;
    /// Settings → Keys as a sheet over a room, which holds Settings (`UseOwnKey`).
    public bool IsKeySheetPresented
    {
        get => isKeySheetPresented;
        set => Set(ref isKeySheetPresented, value);
    }

    /// The key sheet waits for the plan sheet to go first: two sheets can't be up at once.
    private bool keySheetAfterPlanSheet;
    /// Onboarding asked to sign in to the plan: the sign-in sheet opens once onboarding's sheet has gone.
    public bool SignInAfterOnboarding { get; set; }
    private PlanCache? planCacheValue;
    private PlanCache planCache => planCacheValue ??= new PlanCache(Paths.PlanFile);

    private bool isSignInPresented;
    /// Open while the sign-in sheet shows; `SignInReason` says what it's for.
    public bool IsSignInPresented
    {
        get => isSignInPresented;
        set => Set(ref isSignInPresented, value);
    }

    public string? SignInReason { get; set; }
    /// The login the sheet starts at once when it opens ("Add Google" in Settings), instead of asking which.
    public CommunityClient.Login? SignInAutoStart { get; set; }
    /// The sheet signs in with a login the account already holds, instead of adding one.
    public bool SignInAgain { get; set; }

    // Where, and whether

    /// Where the plan's server answers: the signed pointer's `planBase`. Null until the plan exists. `PlanBaseOverride` is for tests, and
    /// `OPENGRIND_PLAN_BASE` for a debug build trying the plan before the pointer has it.
    public Uri? PlanBase => PlanBaseOverride ?? DebugPlanBase ?? pointerPlanBase;

    private static Uri? DebugPlanBase =>
        Environment.GetEnvironmentVariable("OPENGRIND_PLAN_BASE") is { Length: > 0 } text && Uri.TryCreate(text, UriKind.Absolute, out var url) ? url : null;

    /// Whether the app offers a plan at all.
    public bool OffersPlan => PlanBase is not null;

    /// Reads the pointer's `planBase` again: at launch, once the catalog is open, and after each sync. Only a change is written, so nothing redraws
    /// for nothing; a plan that has just appeared is asked for at once when someone is signed in.
    public void RefreshPlanBase() => NotePlanBase(SyncClient?.CurrentPointer()?.Payload.PlanURL);

    /// Keeps the plan's address when it changed, and asks for the plan at once when one has just appeared and someone is signed in.
    public void NotePlanBase(Uri? found)
    {
        if (found == pointerPlanBase) return;
        var wasOffered = OffersPlan;
        pointerPlanBase = found;
        Changed(nameof(PlanBase));
        Changed(nameof(OffersPlan));
        if (!wasOffered && OffersPlan && Account is not null) _ = RefreshPlan();
    }

    /// Where model calls for the plan go, and as whom; null when there is no plan address or nobody is signed in.
    public PlanAccess? PlanAccess =>
        PlanBase is { } planBase && Account is not null ? new PlanAccess(planBase, planSession, CommunityClient.ClientVersion, CommunitySession) : null;

    /// Learn and Interview run on the plan: it is offered, and it was chosen, or nothing was chosen yet and the person's own roles can't run
    /// (`OwnKeysCanRun`: the keys they need are stored, or the roles are on a server they run). So someone new lands on the plan, someone whose own
    /// setup works stays on it, and a key pasted for some other provider changes nothing. A choice made in Settings → Models, or by a fix, always
    /// wins, and the undecided side is written down the first time it matters (`SettleChoice`).
    public bool UsesPlan => OffersPlan && (settings.Models.UsePlan ?? !OwnKeysCanRun);

    /// Writes down the side an undecided choice stands on now, so a key pasted later doesn't move a session, a report retry or a paid plan to the
    /// person's own keys. Nothing changes once a choice is made, or while the plan isn't offered.
    public void SettleChoice(bool? onPlan = null)
    {
        if (!OffersPlan || settings.Models.UsePlan is not null) return;
        var side = onPlan ?? UsesPlan;
        UpdateSettings(p => p.Models.UsePlan = side);
    }

    // The plan's state

    /// What a plan request began under: who it asked as and where, and its place in line. Its reply is kept only while all of that still holds.
    private sealed record PlanStamp(string Session, string? Account, Uri Base, int Generation);

    private PlanStamp BeginPlanRequest(PlanAccess access)
    {
        planGeneration += 1;
        return new PlanStamp(access.Session, access.Account, access.PlanBase, planGeneration);
    }

    /// The same account and address as when `stamp` began, whatever has been asked since. The account is the id in the session token, so the same
    /// person signing in again (a new token) is still them; a token whose id can't be read is told apart by the token.
    private bool IsSameAccount(PlanStamp stamp)
    {
        if (PlanAccess is not { } access || access.PlanBase != stamp.Base) return false;
        if (stamp.Account is { } was && access.Account is { } now) return was == now;
        return access.Session == stamp.Session;
    }

    /// The same account and address, and no newer plan request: the only reply that may be written to memory and disk.
    private bool IsNewest(PlanStamp stamp) => IsSameAccount(stamp) && planGeneration == stamp.Generation;

    private void PlanRequestStarted()
    {
        planInFlight += 1;
        IsPlanBusy = true;
    }

    private void PlanRequestEnded()
    {
        planInFlight = Math.Max(0, planInFlight - 1);
        IsPlanBusy = planInFlight > 0;
    }

    /// Keeps a failed plan request's words and kind, for the card's and the sheet's buttons.
    public void NotePlanFailure(PlanFailure? failure)
    {
        PlanFailure = failure;
        PlanProblem = failure?.Line;
    }

    /// Asks for the plan's state and keeps it, for Settings and the start check. A failure leaves what was last seen. A reply that comes back after
    /// a sign-out, after another account's sign-in, or after a newer request began is dropped: it would write the wrong account's plan into memory
    /// and onto disk, or an older answer over a newer one.
    public async Task RefreshPlan()
    {
        if (PlanIsSample || PlanAccess is not { } access) return;
        var stamp = BeginPlanRequest(access);
        PlanRequestStarted();
        try
        {
            var state = await access.Client.Plan();
            if (!IsNewest(stamp)) return;
            Plan = state;
            NotePlanFailure(null);
            planCache.Save(state);
            // Something bought, seen while undecided: this person is on the plan, whatever key they paste later.
            if (state.HasMonth || state.Pack is not null) SettleChoice(onPlan: true);
        }
        catch (PlanFailure failure)
        {
            if (IsNewest(stamp)) NotePlanFailure(failure);
        }
        catch (Exception error)
        {
            if (IsNewest(stamp)) NotePlanFailure(new PlanFailure.Other(0, error.Message));
        }
        finally { PlanRequestEnded(); }
    }

    /// Opens the checkout page for the monthly plan in the browser. The purchase lands on this account whatever email is typed there.
    public Task BuyPlan() => OpenPlanPage(PlanChoiceSheet.Choice.GetMonthly, client => client.Checkout(PlanCheckoutKind.Monthly));

    /// Opens the checkout page for a pack, used after the month runs out.
    public Task BuyPack() => OpenPlanPage(PlanChoiceSheet.Choice.BuyPack, client => client.Checkout(PlanCheckoutKind.Pack));

    /// Opens the payment company's page for this customer: cancel, the card, receipts, a failed payment.
    public Task ManagePlan() => OpenPlanPage(PlanChoiceSheet.Choice.FixPayment, client => client.Manage());

    private async Task OpenPlanPage(PlanChoiceSheet.Choice choice, Func<PlanClient, Task<Uri>> page)
    {
        if (PlanAccess is not { } access || PlanPageOpening is not null) return;
        PlanPageOpening = choice;
        PlanRequestStarted();
        try
        {
            var url = await page(access.Client);
            NotePlanFailure(null);
            OpenPlanURL(url);
        }
        catch (PlanFailure failure)
        {
            NotePlanFailure(failure);
            // A plan that is already active, or none to manage, is news: say it and look again.
            if (failure is PlanFailure.Conflict or PlanFailure.NoPlan)
            {
                await RefreshPlan();
                PlanProblem = failure.Line;
            }
        }
        catch (Exception error)
        {
            NotePlanFailure(new PlanFailure.Other(0, error.Message));
        }
        finally
        {
            PlanRequestEnded();
            PlanPageOpening = null;
        }
    }

    /// Whether Learn and Interview could start on the plan from what this PC last saw: signed in, and a plan last seen active or ending. Offline
    /// and prompt-free: it reads nothing from the network or the credential store.
    public PlanStartCheck PlanStartCheck => OpenGrind.Session.PlanStartCheck.Evaluate(Account is not null, Plan, IsPlanBusy, PlanFailure);

    // Plan or own keys

    /// The segmented choice in Settings → Models, and the fixes that switch it. Choosing the plan fills every role from the plan at each session's
    /// start; choosing keys goes back to the person's own per-role choices, which were never changed, with their keys.
    public void ChoosePlan(bool on) => UpdateSettings(p => p.Models.UsePlan = on);

    /// Whether the person's own roles could run now, for an interview and for a lesson (whose teacher may be on another provider). Nothing here
    /// reads a key (`APIKeyController.IsKeyStored`).
    public bool OwnKeysCanRun => OwnKeyReadiness(speaksWithTeacher: false) is OwnKeyReadinessResult.Ready && OwnKeyReadiness(speaksWithTeacher: true) is OwnKeyReadinessResult.Ready;

    /// "Use my own key": switches to the keys side. Without a key to run on it shows where one goes: on the start sheet, nowhere, since its
    /// key row appears in place of the plan's, inside the sheet; anywhere else, Settings → Keys.
    public void UseOwnKey()
    {
        ChoosePlan(false);
        if (OwnKeysCanRun) return;
        // The start sheet stays where it is, whatever is under it: its own key field takes the plan row's place.
        if (Setup is { IsHelp: false }) return;
        ShowSettings(SettingsPane.Keys);
    }

    /// Keys as a sheet, once no other sheet is up.
    public void RequestKeySheet()
    {
        if (PlanSheet is not null) keySheetAfterPlanSheet = true; else IsKeySheetPresented = true;
    }

    /// Onboarding's sheet has gone: the plan's sign-in it asked for comes up.
    public void OnboardingDismissed()
    {
        if (!SignInAfterOnboarding) return;
        SignInAfterOnboarding = false;
        if (Account is null) RequestSignIn("to use your plan"); else SignInAgainForPlan();
    }

    /// The plan sheet has gone: the key sheet it was waiting for comes up.
    public void PlanSheetDismissed()
    {
        if (!keySheetAfterPlanSheet) return;
        keySheetAfterPlanSheet = false;
        IsKeySheetPresented = true;
    }

    /// Opens the used-up, no-plan or on-hold sheet. `inSession` when a running session met it. A missing plan while the subscription is on hold is
    /// the payment to fix, never a second subscription.
    public void ShowPlanSheet(PlanChoiceSheet.KindType kind, bool inSession = false)
    {
        NotePlanFailure(null);
        PlanSheet = new PlanSheetRequest(PlanChoiceSheet.KindFor(kind, Plan), inSession);
    }

    /// What a button of that sheet does. A page leaves the sheet up until it has opened, so a refusal is said in it.
    public void Choose(PlanChoiceSheet.Choice choice)
    {
        switch (choice)
        {
            case PlanChoiceSheet.Choice.BuyPack: _ = Opened(BuyPack()); break;
            case PlanChoiceSheet.Choice.GetMonthly: _ = Opened(BuyPlan()); break;
            case PlanChoiceSheet.Choice.FixPayment: _ = Opened(ManagePlan()); break;
            case PlanChoiceSheet.Choice.UseOwnKey:
                // First, so a key sheet it asks for waits for this one to go.
                UseOwnKey();
                PlanSheet = null;
                break;
        }
    }

    private async Task Opened(Task page)
    {
        await page;
        if (PlanProblem is null) PlanSheet = null;
    }

    /// Signs in again with a login the account holds, the fix for an expired session or an account that is gone. A room's Retry then goes on with the
    /// new session (`PlanSession`).
    public void SignInAgainForPlan() =>
        RequestSignIn("to go on with your plan", Account?.Logins.Cast<CommunityClient.Login?>().FirstOrDefault(l => CanSignIn(l!.Value)), again: Account is not null);

    /// A plan session is open: its clients send the signed-in session, so the account can't change under it.
    public bool IsPlanSessionRunning => SamplePlanSessionRunning || Interview is { } room && (room.IsLive || room.IsFinishing) && room.RunsOnPlan;

    // The plan for a session

    /// What the plan chose for each role, asked for at the start of a Learn or Interview session or a report written later. Throws a sentence
    /// for a person when there is no plan to use, so nothing starts on a plan that can't answer.
    /// `forReport` is a report or summary, whose words say "write it again", not "start again", and which raises the plan's sheet when there is
    /// nothing to run on. A session's start doesn't: Setup's blocked card has the same choices.
    public async Task<PlanRoles> PlanRolesForSession(bool forReport = false)
    {
        if (PlanAccess is not { } access) throw new ChatModelFactoryError.PlanUnavailable();
        var stamp = BeginPlanRequest(access);
        PlanRequestStarted();
        try
        {
            var again = forReport ? "then write it again" : "then start again";
            PlanState state;
            try
            {
                state = await access.Client.Plan();
            }
            catch (PlanFailure failure)
            {
                if (IsNewest(stamp)) NotePlanFailure(failure);
                throw new PlanSessionError(failure.Line, failure);
            }
            // Another account signed in meanwhile: this one's roles aren't theirs to run on, and nothing of them is kept.
            if (!IsSameAccount(stamp)) throw PlanSessionError.AccountChanged;
            // Only the newest answer is kept as what was last seen; this session still runs on the roles it was told.
            if (IsNewest(stamp))
            {
                Plan = state;
                NotePlanFailure(null);
                planCache.Save(state);
            }
            if (state.HasMonth || state.Pack is not null) SettleChoice(onPlan: true);
            if (state.IsUsedUp())
            {
                if (forReport) ShowPlanSheet(PlanChoiceSheet.KindType.UsedUp);
                throw new PlanSessionError($"{PlanWords.UsedUpTitle(state)}. Buy a pack or use your own key, {again}.", new PlanFailure.UsedUp());
            }
            if (state.Status == PlanState.StatusType.OnHold && !state.AllowsCalls)
            {
                if (forReport) ShowPlanSheet(PlanChoiceSheet.KindType.OnHold);
                throw new PlanSessionError($"{PlanWords.OnHoldTitle}, so the plan can't be used yet. Fix the payment or use your own key, {again}.", new PlanFailure.NoPlan());
            }
            if (!state.AllowsCalls)
            {
                if (forReport) ShowPlanSheet(PlanChoiceSheet.KindType.NoPlan);
                throw new PlanSessionError($"{PlanWords.NoPlanTitle}. Get one or use your own key, {again}.", new PlanFailure.NoPlan());
            }
            if (state.Roles is not { } roles)
            {
                // The plan is there, but names its models in a form this version can't call.
                if (IsNewest(stamp)) NotePlanFailure(new PlanFailure.UpdateRequired());
                throw new PlanSessionError(new PlanFailure.UpdateRequired().Line, new PlanFailure.UpdateRequired());
            }
            return roles;
        }
        finally { PlanRequestEnded(); }
    }

    /// The settings a session runs with: Settings', or with every role from the plan when the plan is chosen. The demo's models are
    /// scripted and never leave the app, so it never runs on the plan, whatever the pointer that came with the app says about one
    /// (<c>CheckKeysAtStart</c> leaves the demo alone the same way). The shared tour's rooms run on the demo's scripted models too.
    public async Task<OpenGrindSettings> SessionSettings(OpenGrindSettings @base, bool forReport = false)
    {
        if (!UsesPlan || Options.Demo || Options.SharedTour is not null) return @base;
        return @base.Applying(await PlanRolesForSession(forReport));
    }

    /// Under Start: what a session of `kind` usually uses of the plan, and what is left. Null off the plan, for practice, and with nothing known.
    public string? PlanStartNote(SessionKind kind)
    {
        if (!UsesPlan || PlanStartCheck != OpenGrind.Session.PlanStartCheck.Ready || kind == SessionKind.Practice) return null;
        // Said quietly, so nobody wonders whose key a session runs on.
        return PlanUse.StartLine(kind == SessionKind.Help ? PlanUse.Kind.Help : kind == SessionKind.Learn ? PlanUse.Kind.Lesson : PlanUse.Kind.Interview, Plan);
    }

    /// Beside Start on the keys side, while a plan with use is there to go back to: "Runs on your Claude key".
    public string? OwnKeyStartNote(SessionKind kind)
    {
        if (UsesPlan || !OffersPlan || Account is null || kind == SessionKind.Practice || Plan?.HasUse() != true) return null;
        var provider = settings.Models[kind is SessionKind.Learn or SessionKind.Help ? ModelRole.Teacher : ModelRole.Talker].Provider;
        return provider == ModelProvider.Anthropic ? "Runs on your Claude key" : $"Runs on your {provider.DisplayName} key";
    }

    /// The plan as the sidebar and Models show it: only signed in, where the plan is offered, and with a month or a pack.
    public PlanGlance? PlanGlance => OffersPlan && Account is not null ? OpenGrind.Session.PlanGlance.Make(Plan) : null;

    // Buying

    /// Opens the buy sheet: the two offers to choose from, or straight to paying for `kind` (a tile's Choose, Buy a pack).
    public void OpenPlanBuy(PlanCheckoutKind? kind = null)
    {
        if (Account is null) { RequestSignIn("to buy the plan"); return; }
        PlanBuy = new PlanBuyRequest(kind);
    }

    /// Opens the checkout page for `kind` in the browser.
    public Task OpenCheckout(PlanCheckoutKind kind) => kind == PlanCheckoutKind.Monthly ? BuyPlan() : BuyPack();

    /// Who answers a session started now, for the Connecting card's row: the plan, or the speaking role's provider.
    public string ModelsName(bool speaksWithTeacher) =>
        UsesPlan ? "OpenGrind plan" : settings.Models[speaksWithTeacher ? ModelRole.Teacher : ModelRole.Talker].Provider.DisplayName;

    // Google

    /// The Google sign-in this build can run. An installed package uses the Desktop-type client of server.json (`googleDesktopClientId`), whose answer comes
    /// back to a loopback address: it can't declare the Mac's scheme, so with no Desktop client it offers no Google sign-in. A build with no
    /// package identity can use the Mac's client id (server.json's `googleClientId`, or the environment, for development), whose answer comes back on its
    /// own scheme (`ProtocolActivation`).
    public GoogleSignIn? GoogleSignIn
    {
        get
        {
            if (GoogleDesktopClient.Current is { } desktop) return OpenGrind.Session.GoogleSignIn.Desktop(desktop.ID, desktop.Secret, CommunitySession);
            if (!IsDevelopmentBuild()) return null;
            var env = Environment.GetEnvironmentVariable("OPENGRIND_GOOGLE_CLIENT_ID");
            var id = string.IsNullOrEmpty(env) ? ServerFile.GoogleClientID : env;
            return id is null ? null : OpenGrind.Session.GoogleSignIn.Of(id, CommunitySession);
        }
    }

    /// Whether this build can run `login`'s sign-in: GitHub needs its client id, Google one in server.json. With none, its button is hidden
    /// everywhere.
    public bool CanSignIn(CommunityClient.Login login) => login == CommunityClient.Login.Github ? GithubClientID.Length > 0 : GoogleSignIn is not null;

    /// Signs in with Google, or adds Google to the account that is signed in. Throws a sentence for a person.
    public async Task<bool> SignInWithGoogle(CancellationToken cancellationToken = default)
    {
        if (GoogleSignIn is not { } google) throw new CommunityClient.CommunityError.NotConfigured();
        Uri callback;
        OpenGrind.Session.GoogleSignIn.AttemptType attempt;
        if (google.UsesLoopback)
        {
            // The listener is up, and its port part of the address Google is given, before the page opens.
            using var loopback = LoopbackRedirect.Start();
            google = google.WithLoopback(loopback.RedirectURI);
            attempt = google.Attempt();
            callback = await GoogleWebSignIn.Run(attempt.Url, loopback, cancellationToken);
        }
        else
        {
            attempt = google.Attempt();
            callback = await GoogleWebSignIn.Run(attempt.Url, google.CallbackScheme, cancellationToken);
        }
        var code = google.Code(callback, attempt);
        var idToken = await google.IdToken(code, attempt);
        var linking = SignInAgain ? null : Account;
        var signedIn = await Community.ExchangeGoogleIDToken(idToken, linking);
        return CompleteSignIn(signedIn, linking, SignInAgain);
    }

    // Which account

    /// Takes a finished sign-in, if it is the account the person means. Adding a login joins the signed-in account by construction. Signing in again
    /// must come back as the same account (the id in the session token): another one is held in `PendingAccountSwitch` and nothing changes, no
    /// session, no plan, no queued write, until the person says to switch to it.
    /// Returns false when it was held for that choice.
    public bool CompleteSignIn(CommunityClient.Account @new, CommunityClient.Account? linkedTo, bool again)
    {
        if (again && Account is { } current)
        {
            if (current.AccountID is not { } was || @new.AccountID is not { } now || was != now)
            {
                PendingAccountSwitch = @new;
                return false;
            }
            PendingAccountSwitch = null;
            FinishSignIn(@new, sameAccount: true);
            return true;
        }
        PendingAccountSwitch = null;
        FinishSignIn(@new, sameAccount: linkedTo is not null);
        return true;
    }

    /// Whether the held account can be switched to now: not while a session runs on the plan, whose calls send this account's session. It is ended
    /// first.
    public bool CanSwitchAccount => !IsPlanSessionRunning;

    /// The person chose the other account: the old one is signed out first (its session, plan and cache go), then the new one is signed in, which
    /// is when anything queued is sent, as the account they chose. Refused while a plan session runs.
    public void SwitchToPendingAccount()
    {
        if (PendingAccountSwitch is not { } next || !CanSwitchAccount) return;
        PendingAccountSwitch = null;
        SignOut();
        FinishSignIn(next);
    }

    /// The person kept the account they had.
    public void KeepCurrentAccount() => PendingAccountSwitch = null;
}

/// The buy sheet as asked for: `Kind` null shows the two offers first.
public sealed record PlanBuyRequest(PlanCheckoutKind? Kind)
{
    public string Id => Kind is { } kind ? OpenGrind.Core.RawEnum.Of(kind) : "choose";
}

/// The used-up, no-plan or on-hold sheet as asked for.
public sealed record PlanSheetRequest(PlanChoiceSheet.KindType Kind, bool InSession = false);

/// Why a session or a report can't run on the plan, in a sentence for a person, with the plan's own failure when it says one.
public sealed class PlanSessionError(string message, PlanFailure? failure = null) : Exception(message)
{
    public PlanFailure? Failure { get; } = failure;

    /// Another account signed in while the plan was being asked: nothing of the answer is used.
    public static readonly PlanSessionError AccountChanged = new("You signed in as someone else while the plan was being checked. Start again.");
}
