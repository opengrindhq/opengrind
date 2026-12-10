using Avalonia.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The tours' sample account and plan, for looking at every plan and account screen: `account:<state>` in a tour file.
/// Held in memory only: nothing is saved to the keyring or the plan cache, and nothing asks the plan's server.
public static class SampleAccount
{
    public static readonly CommunityClient.Account Account = new(
        "sample-session", "priyash", "2026-01-01", true, logins: [CommunityClient.Login.Github], githubName: "priyash");

    public static readonly string[] States =
    [
        "welcome", "welcome-key", "sign-in", "sign-in-code", "sign-in-done", "signed-out", "no-plan", "buy", "buy-paying", "buy-done",
        "plan", "checking", "ending", "on-hold", "used-up-pack", "used-up", "pack-only", "daily-limit", "couldnt-check", "popover",
        "popover-low", "models", "models-own", "keys", "keys-plan", "start", "start-key", "start-signed-out", "start-used-up",
        "run-out", "sign-out", "sign-out-busy", "link-conflict",
    ];

    private enum Place { Account, Home, Settings, Welcome, Start }

    private static string? sheetStage;
    private static (bool Kept, bool? Choice) keptChoice;
    private static readonly List<APIKeyAccount> standInKeys = [];

    public static bool Show(string state, AppModel app)
    {
        if (!States.Contains(state)) return false;
        const string resets = "2027-01-08T05:30:00Z";
        const string until = "2027-06-02T00:00:00Z";
        var estimates = new PlanState.EstimatesType(interview: 6, lesson: 6, report: 1, summary: 1, help: 2);
        var onPlan = new PlanState(PlanState.StatusType.Active, 37, resets, pack: new PlanState.PackType(80, until), estimates: estimates);
        var usedUp = new PlanState(PlanState.StatusType.Active, 100, resets, estimates: estimates);
        var signedIn = true;
        PlanState? plan = onPlan;
        PlanFailure? failure = null;
        var usePlan = keptChoice.Kept ? keptChoice.Choice : app.Settings.Models.UsePlan;
        var place = Place.Account;
        var pane = SettingsPane.Account;
        switch (state)
        {
            case "welcome" or "welcome-key":
                signedIn = false; plan = null; usePlan = state == "welcome"; place = Place.Welcome; break;
            case "sign-in" or "signed-out":
                signedIn = false; plan = null; break;
            case "sign-in-code":
                signedIn = false; plan = null; sheetStage = "code"; break;
            case "sign-in-done": sheetStage = "welcome"; break;
            case "no-plan" or "buy": plan = new PlanState(PlanState.StatusType.NoPlan); break;
            case "buy-paying": plan = new PlanState(PlanState.StatusType.NoPlan); sheetStage = "paying"; break;
            case "buy-done": plan = new PlanState(PlanState.StatusType.Active, 0, resets); sheetStage = "done"; break;
            case "checking": plan = null; break;
            case "ending": plan = new PlanState(PlanState.StatusType.Ending, 37, resets); break;
            case "on-hold": plan = new PlanState(PlanState.StatusType.OnHold, 37, resets); break;
            case "used-up-pack": plan = new PlanState(PlanState.StatusType.Active, 100, resets, pack: new PlanState.PackType(62, until)); break;
            case "used-up" or "run-out": plan = usedUp; break;
            case "pack-only": plan = new PlanState(PlanState.StatusType.NoPlan, pack: new PlanState.PackType(41, until)); break;
            case "daily-limit": failure = new PlanFailure.DailyLimit(); break;
            case "couldnt-check": plan = null; failure = new PlanFailure.Offline("Check your connection."); break;
            case "popover": place = Place.Home; break;
            case "popover-low": plan = new PlanState(PlanState.StatusType.Active, 92, resets); place = Place.Home; break;
            case "models": usePlan = true; place = Place.Settings; pane = SettingsPane.Models; break;
            case "models-own": usePlan = false; place = Place.Settings; pane = SettingsPane.Models; break;
            case "keys": signedIn = false; plan = null; usePlan = true; place = Place.Settings; pane = SettingsPane.Keys; break;
            case "keys-plan": usePlan = true; place = Place.Settings; pane = SettingsPane.Keys; break;
            case "start": usePlan = true; place = Place.Start; break;
            case "start-key": usePlan = false; place = Place.Start; break;
            case "start-signed-out": signedIn = false; plan = null; usePlan = null; place = Place.Start; break;
            case "start-used-up": plan = usedUp; usePlan = true; place = Place.Start; break;
        }
        if (!keptChoice.Kept) keptChoice = (true, app.Settings.Models.UsePlan);
        app.PlanIsSample = true;
        if (!app.OffersPlan) app.PlanBaseOverride = new Uri("https://plan.sample.invalid");
        app.Account = signedIn ? Account : null;
        app.Plan = plan;
        app.NotePlanFailure(failure);
        if (app.Settings.Models.UsePlan != usePlan) app.UpdateSettings(p => p.Models.UsePlan = usePlan);
        app.SamplePlanSessionRunning = state == "sign-out-busy";
        if (state == "start-key") StoreStandInKeys(app);
        app.IsAccountPopoverPresented = false;
        switch (place)
        {
            case Place.Account: app.ShowSettings(SettingsPane.Account); break;
            case Place.Settings: app.ShowSettings(pane); break;
            case Place.Home:
                app.Go(AppModel.Section.Home);
                app.IsAccountPopoverPresented = true;
                break;
            case Place.Welcome:
                app.Go(AppModel.Section.Home);
                app.IsOnboardingPresented = true;
                break;
            case Place.Start:
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion("two-sum");
                app.StartSession("two-sum", SessionKind.Interview);
                break;
        }
        switch (state)
        {
            case "sign-in" or "sign-in-code" or "sign-in-done": app.IsSignInPresented = true; break;
            case "buy" or "buy-paying" or "buy-done": app.PlanBuy = new PlanBuyRequest(null); break;
            case "run-out": app.ShowPlanSheet(PlanChoiceSheet.KindType.UsedUp, inSession: true); break;
            case "sign-out": app.IsSignOutConfirmPresented = true; break;
            case "link-conflict": app.LinkConflict = CommunityClient.Login.Google; break;
        }
        return true;
    }

    public static Control? Alert(AppModel app) =>
        app.PlanIsSample && (app.IsSignOutConfirmPresented || app.LinkConflict is not null) ? AccountSheets.Showing : null;

    public static Control? Popover(AppModel app) =>
        app.PlanIsSample && app.IsAccountPopoverPresented ? SidebarAccountRow.OpenPopover : null;

    public static async Task Dismiss(AppModel app)
    {
        if (!app.PlanIsSample) return;
        var wasUp = app.IsSignInPresented || app.PlanBuy is not null || app.PlanSheet is not null || app.IsSignOutConfirmPresented
            || app.LinkConflict is not null || app.IsAccountPopoverPresented;
        AccountSheets.Close();
        app.IsSignInPresented = false;
        app.PlanBuy = null;
        app.PlanSheet = null;
        app.IsSignOutConfirmPresented = false;
        app.LinkConflict = null;
        app.IsAccountPopoverPresented = false;
        app.SamplePlanSessionRunning = false;
        sheetStage = null;
        foreach (var key in standInKeys)
        {
            try { app.Keys.DeleteKey(key); } catch { }
            app.KeyController(key).Refresh();
        }
        standInKeys.Clear();
        if (wasUp) await Task.Delay(200);
    }

    public static void Clear(AppModel app)
    {
        if (!app.PlanIsSample) return;
        app.IsAccountPopoverPresented = false;
        app.Account = null;
        app.Plan = null;
        app.NotePlanFailure(null);
        app.PlanBaseOverride = null;
        app.PlanIsSample = false;
        if (keptChoice.Kept) app.UpdateSettings(p => p.Models.UsePlan = keptChoice.Choice);
        keptChoice = (false, null);
    }

    public static string? TakeStage(AppModel app)
    {
        if (!app.PlanIsSample || sheetStage is not { } wanted) return null;
        sheetStage = null;
        return wanted;
    }

    public static readonly CommunityClient.DeviceCode DeviceCode = new("sample", "WDJB-MJHT", new Uri("https://sample.invalid/device"), 900, 5);

    private static void StoreStandInKeys(AppModel app)
    {
        foreach (var account in Enum.GetValues<ModelRole>().Select(r => app.Settings.Models[r].Provider.KeyAccount).OfType<APIKeyAccount>().Distinct())
        {
            if (app.KeyController(account).IsKeyStored) continue;
            try { app.Keys.SetKey("tour-stand-in", account); } catch { continue; }
            app.KeyController(account).Refresh();
            standInKeys.Add(account);
        }
    }
}
