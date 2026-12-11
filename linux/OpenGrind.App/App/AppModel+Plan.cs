using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    private CommunityClient.Account? account;
    public CommunityClient.Account? Account
    {
        get => account;
        internal set
        {
            var old = account;
            if (!Set(ref account, value)) return;
            planSession.Set(account?.Session ?? "", account?.AccountID);
            if (account?.Session != old?.Session) planGeneration += 1;
        }
    }

    internal readonly PlanSession planSession = new("");
    private int planGeneration;
    public HttpClient CommunitySession { get; set; } = SharedHttp;
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(60) };
    public Action<Uri> OpenPlanURL { get; set; } = url => PackageUpdates.OpenUrl(url);
    private int planInFlight;

    private CommunityClient.Account? pendingAccountSwitch;
    public CommunityClient.Account? PendingAccountSwitch { get => pendingAccountSwitch; private set => Set(ref pendingAccountSwitch, value); }

    private PlanState? plan;
    public PlanState? Plan { get => plan; internal set => Set(ref plan, value); }

    private string? planProblem;
    public string? PlanProblem { get => planProblem; private set => Set(ref planProblem, value); }

    private bool isPlanBusy;
    public bool IsPlanBusy { get => isPlanBusy; private set => Set(ref isPlanBusy, value); }

    private PlanChoiceSheet.Choice? planPageOpening;
    public PlanChoiceSheet.Choice? PlanPageOpening { get => planPageOpening; private set => Set(ref planPageOpening, value); }

    private PlanSheetRequest? planSheet;
    public PlanSheetRequest? PlanSheet { get => planSheet; set => Set(ref planSheet, value); }

    private Uri? planBaseOverride;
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
    public PlanFailure? PlanFailure { get => planFailure; private set => Set(ref planFailure, value); }

    private bool isKeySheetPresented;
    public bool IsKeySheetPresented { get => isKeySheetPresented; set => Set(ref isKeySheetPresented, value); }

    private bool keySheetAfterPlanSheet;
    public bool SignInAfterOnboarding { get; set; }
    private PlanCache? planCacheValue;
    private PlanCache planCache => planCacheValue ??= new PlanCache(Paths.PlanFile);

    private bool isSignInPresented;
    public bool IsSignInPresented { get => isSignInPresented; set => Set(ref isSignInPresented, value); }

    public string? SignInReason { get; set; }
    public CommunityClient.Login? SignInAutoStart { get; set; }
    public bool SignInAgain { get; set; }

    public Uri? PlanBase => PlanBaseOverride ?? DebugPlanBase ?? pointerPlanBase;

    private static Uri? DebugPlanBase =>
        Environment.GetEnvironmentVariable("OPENGRIND_PLAN_BASE") is { Length: > 0 } text && Uri.TryCreate(text, UriKind.Absolute, out var url) ? url : null;

    public bool OffersPlan => PlanBase is not null;

    public void RefreshPlanBase() => NotePlanBase(SyncClient?.CurrentPointer()?.Payload.PlanURL);

    public void NotePlanBase(Uri? found)
    {
        if (found == pointerPlanBase) return;
        var wasOffered = OffersPlan;
        pointerPlanBase = found;
        Changed(nameof(PlanBase));
        Changed(nameof(OffersPlan));
        if (!wasOffered && OffersPlan && Account is not null) _ = RefreshPlan();
    }

    public PlanAccess? PlanAccess =>
        PlanBase is { } planBase && Account is not null ? new PlanAccess(planBase, planSession, CommunityClient.ClientVersion, CommunitySession) : null;

    public bool UsesPlan => OffersPlan && (settings.Models.UsePlan ?? !OwnKeysCanRun);

    public void SettleChoice(bool? onPlan = null)
    {
        if (!OffersPlan || settings.Models.UsePlan is not null) return;
        var side = onPlan ?? UsesPlan;
        UpdateSettings(p => p.Models.UsePlan = side);
    }

    private sealed record PlanStamp(string Session, string? Account, Uri Base, int Generation);

    private PlanStamp BeginPlanRequest(PlanAccess access)
    {
        planGeneration += 1;
        return new PlanStamp(access.Session, access.Account, access.PlanBase, planGeneration);
    }

    private bool IsSameAccount(PlanStamp stamp)
    {
        if (PlanAccess is not { } access || access.PlanBase != stamp.Base) return false;
        if (stamp.Account is { } was && access.Account is { } now) return was == now;
        return access.Session == stamp.Session;
    }

    private bool IsNewest(PlanStamp stamp) => IsSameAccount(stamp) && planGeneration == stamp.Generation;

    private void PlanRequestStarted() { planInFlight += 1; IsPlanBusy = true; }
    private void PlanRequestEnded() { planInFlight = Math.Max(0, planInFlight - 1); IsPlanBusy = planInFlight > 0; }

    public void NotePlanFailure(PlanFailure? failure)
    {
        PlanFailure = failure;
        PlanProblem = failure?.Line;
    }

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
            if (state.HasMonth || state.Pack is not null) SettleChoice(onPlan: true);
        }
        catch (PlanFailure failure) { if (IsNewest(stamp)) NotePlanFailure(failure); }
        catch (Exception error) { if (IsNewest(stamp)) NotePlanFailure(new PlanFailure.Other(0, error.Message)); }
        finally { PlanRequestEnded(); }
    }

    public Task BuyPlan() => OpenPlanPage(PlanChoiceSheet.Choice.GetMonthly, client => client.Checkout(PlanCheckoutKind.Monthly));
    public Task BuyPack() => OpenPlanPage(PlanChoiceSheet.Choice.BuyPack, client => client.Checkout(PlanCheckoutKind.Pack));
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
            if (failure is PlanFailure.Conflict or PlanFailure.NoPlan)
            {
                await RefreshPlan();
                PlanProblem = failure.Line;
            }
        }
        catch (Exception error) { NotePlanFailure(new PlanFailure.Other(0, error.Message)); }
        finally
        {
            PlanRequestEnded();
            PlanPageOpening = null;
        }
    }

    public PlanStartCheck PlanStartCheck => OpenGrind.Session.PlanStartCheck.Evaluate(Account is not null, Plan, IsPlanBusy, PlanFailure);

    public void ChoosePlan(bool on) => UpdateSettings(p => p.Models.UsePlan = on);

    public bool OwnKeysCanRun => OwnKeyReadiness(speaksWithTeacher: false) is OwnKeyReadinessResult.Ready && OwnKeyReadiness(speaksWithTeacher: true) is OwnKeyReadinessResult.Ready;

    public void UseOwnKey()
    {
        ChoosePlan(false);
        if (OwnKeysCanRun) return;
        if (Setup is { IsHelp: false }) return;
        ShowSettings(SettingsPane.Keys);
    }

    public void RequestKeySheet()
    {
        if (PlanSheet is not null) keySheetAfterPlanSheet = true; else IsKeySheetPresented = true;
    }

    public void OnboardingDismissed()
    {
        if (!SignInAfterOnboarding) return;
        SignInAfterOnboarding = false;
        if (Account is null) RequestSignIn("to use your plan"); else SignInAgainForPlan();
    }

    public void PlanSheetDismissed()
    {
        if (!keySheetAfterPlanSheet) return;
        keySheetAfterPlanSheet = false;
        IsKeySheetPresented = true;
    }

    public void ShowPlanSheet(PlanChoiceSheet.KindType kind, bool inSession = false)
    {
        NotePlanFailure(null);
        PlanSheet = new PlanSheetRequest(PlanChoiceSheet.KindFor(kind, Plan), inSession);
    }

    public void Choose(PlanChoiceSheet.Choice choice)
    {
        switch (choice)
        {
            case PlanChoiceSheet.Choice.BuyPack: _ = Opened(BuyPack()); break;
            case PlanChoiceSheet.Choice.GetMonthly: _ = Opened(BuyPlan()); break;
            case PlanChoiceSheet.Choice.FixPayment: _ = Opened(ManagePlan()); break;
            case PlanChoiceSheet.Choice.UseOwnKey:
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

    public void SignInAgainForPlan() =>
        RequestSignIn("to go on with your plan", Account?.Logins.Cast<CommunityClient.Login?>().FirstOrDefault(l => CanSignIn(l!.Value)), again: Account is not null);

    public bool IsPlanSessionRunning => SamplePlanSessionRunning
        || (Interview is { } room && (room.IsLive || room.IsFinishing) && room.RunsOnPlan);

    public async Task<PlanRoles> PlanRolesForSession(bool forReport = false)
    {
        if (PlanAccess is not { } access) throw new ChatModelFactoryError.PlanUnavailable();
        var stamp = BeginPlanRequest(access);
        PlanRequestStarted();
        try
        {
            var again = forReport ? "then write it again" : "then start again";
            PlanState state;
            try { state = await access.Client.Plan(); }
            catch (PlanFailure failure)
            {
                if (IsNewest(stamp)) NotePlanFailure(failure);
                throw new PlanSessionError(failure.Line, failure);
            }
            if (!IsSameAccount(stamp)) throw PlanSessionError.AccountChanged;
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
                if (IsNewest(stamp)) NotePlanFailure(new PlanFailure.UpdateRequired());
                throw new PlanSessionError(new PlanFailure.UpdateRequired().Line, new PlanFailure.UpdateRequired());
            }
            return roles;
        }
        finally { PlanRequestEnded(); }
    }

    public async Task<OpenGrindSettings> SessionSettings(OpenGrindSettings @base, bool forReport = false)
    {
        if (!UsesPlan || Options.Demo || Options.SharedTour is not null) return @base;
        return @base.Applying(await PlanRolesForSession(forReport));
    }

    public string? PlanStartNote(SessionKind kind)
    {
        if (!UsesPlan || PlanStartCheck != OpenGrind.Session.PlanStartCheck.Ready || kind == SessionKind.Practice) return null;
        return PlanUse.StartLine(kind == SessionKind.Help ? PlanUse.Kind.Help : kind == SessionKind.Learn ? PlanUse.Kind.Lesson : PlanUse.Kind.Interview, Plan);
    }

    public string? OwnKeyStartNote(SessionKind kind)
    {
        if (UsesPlan || !OffersPlan || Account is null || kind == SessionKind.Practice || Plan?.HasUse() != true) return null;
        var provider = settings.Models[kind is SessionKind.Learn or SessionKind.Help ? ModelRole.Teacher : ModelRole.Talker].Provider;
        return provider == ModelProvider.Anthropic ? "Runs on your Claude key" : $"Runs on your {provider.DisplayName} key";
    }

    public PlanGlance? PlanGlance => OffersPlan && Account is not null ? OpenGrind.Session.PlanGlance.Make(Plan) : null;

    public void OpenPlanBuy(PlanCheckoutKind? kind = null)
    {
        if (Account is null) { RequestSignIn("to buy the plan"); return; }
        PlanBuy = new PlanBuyRequest(kind);
    }

    public Task OpenCheckout(PlanCheckoutKind kind) => kind == PlanCheckoutKind.Monthly ? BuyPlan() : BuyPack();

    public string ModelsName(bool speaksWithTeacher) =>
        UsesPlan ? "OpenGrind plan" : settings.Models[speaksWithTeacher ? ModelRole.Teacher : ModelRole.Talker].Provider.DisplayName;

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

    public bool CanSignIn(CommunityClient.Login login) => login == CommunityClient.Login.Github ? GithubClientID.Length > 0 : GoogleSignIn is not null;

    public async Task<bool> SignInWithGoogle(CancellationToken cancellationToken = default)
    {
        if (GoogleSignIn is not { } google) throw new CommunityClient.CommunityError.NotConfigured();
        Uri callback;
        OpenGrind.Session.GoogleSignIn.AttemptType attempt;
        using var loopback = LoopbackRedirect.Start();
        google = google.WithLoopback(loopback.RedirectURI);
        attempt = google.Attempt();
        callback = await GoogleWebSignIn.Run(attempt.Url, loopback, cancellationToken);
        var code = google.Code(callback, attempt);
        var idToken = await google.IdToken(code, attempt);
        var linking = SignInAgain ? null : Account;
        var signedIn = await Community.ExchangeGoogleIDToken(idToken, linking);
        return CompleteSignIn(signedIn, linking, SignInAgain);
    }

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

    public bool CanSwitchAccount => !IsPlanSessionRunning;

    public void SwitchToPendingAccount()
    {
        if (PendingAccountSwitch is not { } next || !CanSwitchAccount) return;
        PendingAccountSwitch = null;
        SignOut();
        FinishSignIn(next);
    }

    public void KeepCurrentAccount() => PendingAccountSwitch = null;
}
