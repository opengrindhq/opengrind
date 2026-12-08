using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings → Account & data: who you are, your plan and its use, your sign-ins (GitHub and Google, linked), Sign out; then how fresh the questions
/// are, the tests kept on this PC, and the version.
public sealed class AccountPane : SettingsPaneBody
{
    private string? downloading;
    private string? shownSession;
    private TextBlock? downloadWords;

    public AccountPane(AppModel app) : base(app)
    {
        shownSession = app.Account?.Session;
        app.PropertyChanged += Changed;
        // The plan is looked at again when the pane opens.
        LookAtPlan();
    }

    private void LookAtPlan()
    {
        if (App.Account is not null && App.OffersPlan && !App.IsPlanBusy) _ = App.RefreshPlan();
    }

    public override void Release() => App.PropertyChanged -= Changed;

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        // Another account (or none): its own plan is asked for, as the Mac's `task(id: account.session)` does.
        if (e.PropertyName == nameof(AppModel.Account) && App.Account?.Session != shownSession)
        {
            shownSession = App.Account?.Session;
            LookAtPlan();
        }
        if (e.PropertyName is nameof(AppModel.Account) or nameof(AppModel.CatalogSync) or nameof(AppModel.PlanBase) or nameof(AppModel.PendingAccountSwitch)
            or nameof(AppModel.CatalogRevision) or nameof(AppModel.UpdateStatus) or nameof(AppModel.Plan) or nameof(AppModel.PlanFailure) or nameof(AppModel.IsPlanBusy)
            or nameof(AppModel.PlanProblem) or nameof(AppModel.PlanPageOpening) or nameof(AppModel.OffersPlan) or nameof(AppModel.CanSwitchAccount)) Rebuild();
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        foreach (var section in AccountSections()) yield return section;

        var check = new OpenGrindButton(OpenGrindButton.Words(App.CatalogSync is CatalogSyncState.Syncing ? "Checking…" : "Check now"), OpenGrindButton.Kind.Secondary)
        {
            IsEnabled = App.CatalogSync is not CatalogSyncState.Syncing && App.SyncsCatalog,
        };
        check.Click += async (_, _) => await App.SyncCatalog();
        yield return new SettingsSection("Questions",
            SettingsRows.Labeled(SettingsRows.Label(UpdatedLine, Format.Count(App.Repo?.QuestionCount ?? 0, "question")), check));

        yield return new SettingsSection("Tests on disk", TestsRows());

        // The page opens in the browser, as the plan's checkout does.
        var privacy = new OpenGrindButton(OpenGrindButton.Words("Open privacy policy"), OpenGrindButton.Kind.Secondary);
        privacy.Click += (_, _) => App.OpenPlanURL(App.PrivacyPolicyURL);
        yield return new SettingsSection("Privacy",
            SettingsRows.Labeled(SettingsRows.Label("Privacy policy", "What OpenGrind keeps, why, and who else sees it."), privacy));

        var notes = UpdateNotes;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        if (notes is not null)
        {
            var whatsNew = new OpenGrindButton(OpenGrindButton.Words("What's new"), OpenGrindButton.Kind.Secondary);
            var flyout = new Flyout { Content = new TextBlock { Text = notes, Width = 320, TextWrapping = TextWrapping.Wrap, FontSize = 12.5, Foreground = Palette.Label } };
            whatsNew.Click += (_, _) => flyout.ShowAt(whatsNew);
            buttons.Children.Add(whatsNew);
        }
        var updates = new OpenGrindButton(OpenGrindButton.Words("Check for updates"), OpenGrindButton.Kind.Secondary) { IsEnabled = App.Updater.CanUpdate };
        updates.Click += (_, _) => App.Updater.CheckNow();
        buttons.Children.Add(updates);
        yield return new SettingsSection("Updates", SettingsRows.Labeled(SettingsRows.Label(VersionText, UpdateLine), buttons));
    }

    // The account

    /// Who you are, the plan's card, the sign-ins and Sign out; signed out, the way in and what the plan offers.
    private IEnumerable<SettingsSection> AccountSections()
    {
        if (App.Account is { } account)
        {
            // Who you are: the monogram, the name and the login it was signed in with.
            var name = Ui.Text(AccountWords.Name(account), 16, Palette.Label, FontWeights.SemiBold);
            var handle = Ui.Text(AccountWords.HandleLine(account), 12.5, Palette.Label3);
            var who = Ui.Column(2, name, handle);
            who.VerticalAlignment = VerticalAlignment.Center;
            yield return new SettingsSection("Account", Ui.Row(14, new AccountMonogram(account, 48), who));
            // The plan, the sign-ins and Sign out stay in the header's column, in this order, however wide the window.
            if (App.OffersPlan) foreach (var section in PlanCard.Sections(App)) yield return Kept(section);
            yield return Kept(SignIns(account));
            var signOut = new OpenGrindButton(OpenGrindButton.Words("Sign out"), OpenGrindButton.Kind.Secondary) { IsEnabled = App.CanSwitchAccount };
            signOut.Click += (_, _) => App.IsSignOutConfirmPresented = true;
            // A session on the plan sends this account's sign-in: it ends first.
            var row = Ui.Row(10, signOut);
            if (!App.CanSwitchAccount)
            {
                var wait = Ui.Text("Finish the session first.", 12, Palette.Label3);
                wait.VerticalAlignment = VerticalAlignment.Center;
                row.Children.Add(wait);
            }
            yield return new SettingsSection(null, row) { Bare = true, KeepsWithPrevious = true };
        }
        else
        {
            var words = Ui.Text(App.OffersPlan
                ? "Sign in to keep your plan and share interviews. Your plan works on every computer you sign in on."
                : "Sign in to share interviews.", 13, Palette.Label);
            words.TextWrapping = TextWrapping.Wrap;
            words.VerticalAlignment = VerticalAlignment.Center;
            var signIn = new OpenGrindButton(OpenGrindButton.Words("Sign in", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
            {
                VerticalAlignment = VerticalAlignment.Center,
            };
            signIn.Click += (_, _) => App.RequestSignIn(null);
            var line = new Grid { ColumnSpacing = 16 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(signIn, 1);
            line.Children.Add(words);
            line.Children.Add(signIn);
            yield return new SettingsSection("Account", line);
            if (App.OffersPlan) foreach (var section in PlanCard.Sections(App)) yield return Kept(section);
        }
    }

    private static SettingsSection Kept(SettingsSection section)
    {
        section.KeepsWithPrevious = true;
        return section;
    }

    /// The logins this account holds, the one signed in with marked, and Add for the one it lacks: either opens the account after.
    private SettingsSection SignIns(CommunityClient.Account account)
    {
        var shown = Enum.GetValues<CommunityClient.Login>().Where(login => account.Logins.Contains(login) || App.CanSignIn(login)).ToList();
        var current = AccountWords.SignedInWith(account);
        var rows = new List<UIElement>();
        foreach (var login in shown)
        {
            var logo = new ProviderLogo(login, 16) { Width = 20, VerticalAlignment = VerticalAlignment.Center };
            var name = Ui.Text(string.Join(" · ", new[] { login.DisplayName, AccountWords.LoginName(account, login) }.OfType<string>()), 13, Palette.Label);
            name.VerticalAlignment = VerticalAlignment.Center;
            var row = new Grid { ColumnSpacing = 12 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(name, 1);
            row.Children.Add(logo);
            row.Children.Add(name);
            FrameworkElement? side = null;
            if (login == current)
            {
                var check = Ui.Image("checkmark", 10.5, Palette.Positive);
                check.FontWeight = FontWeights.Bold;
                side = Ui.Row(5, check, Ui.Text("Signed in with this", 12.5, Palette.Positive));
            }
            else if (!account.Logins.Contains(login))
            {
                var add = Secondary("Add");
                var which = login;
                add.Click += (_, _) => App.RequestSignIn(null, which);
                side = add;
            }
            if (side is not null)
            {
                side.VerticalAlignment = VerticalAlignment.Center;
                Grid.SetColumn(side, 2);
                row.Children.Add(side);
            }
            rows.Add(row);
        }
        var footer = shown.Any(login => !account.Logins.Contains(login)) ? SettingsSection.FooterText("Add both and either one opens this account.") : null;
        return new SettingsSection("Sign-ins", rows, footer);
    }

    private static OpenGrindButton Secondary(string text) => new(OpenGrindButton.Words(text), OpenGrindButton.Kind.Secondary);

    // The questions

    private string UpdatedLine => App.CatalogSync switch
    {
        CatalogSyncState.Syncing => "Checking for new questions…",
        CatalogSyncState.Offline => LastUpdated is { } at ? $"Updated {at}, offline now" : "The questions that came with this version, offline now",
        CatalogSyncState.Failed => LastUpdated is { } failed ? $"Updated {failed}; the last check failed" : "The questions that came with this version; the last check failed",
        _ => LastUpdated is { } done ? $"Updated {done}" : "The questions that came with this version",
    };

    /// When the newest shard was applied, as people say it.
    private string? LastUpdated => App.SyncClient?.State().UpdatedAt is { } at ? Ago.Day(at).ToLowerInvariant() : null;

    // The tests on disk

    private List<UIElement> TestsRows()
    {
        var onDisk = App.TestsCache?.UsedBytes ?? 0;
        var unlimited = App.TestsCache?.IsUnlimited ?? false;
        var used = Ui.Text(UsedLine(onDisk, unlimited ? null : TestsCache.DefaultLimit), 12, Palette.Label2, mono: true);
        var head = new Grid();
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var label = Ui.Text("Space used", 13, Palette.Label);
        Grid.SetColumn(used, 1);
        head.Children.Add(label);
        head.Children.Add(used);
        var note = Ui.Text(unlimited
            ? "Every question's tests stay on this PC and the limit is off, until you clear them."
            : "A question's tests download the first time you practice it. Past 500 MB the ones used longest ago are removed, and download again if needed.", 12, Palette.Label3);
        note.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(6, head, new FillBar(unlimited ? 1 : (double)onDisk / TestsCache.DefaultLimit), note);

        downloadWords = OpenGrindButton.Words(downloading ?? (unlimited ? "All downloaded" : "Download all tests"));
        var download = new OpenGrindButton(downloadWords, OpenGrindButton.Kind.Secondary) { IsEnabled = downloading is null && App.Repo is not null && !unlimited };
        download.Click += async (_, _) => await DownloadAll();
        var clear = new OpenGrindButton(OpenGrindButton.Words("Clear tests"), OpenGrindButton.Kind.Secondary) { IsEnabled = onDisk != 0 };
        clear.Click += (_, _) => { App.TestsCache?.Clear(); Rebuild(); };
        return
        [
            column,
            SettingsRows.Labeled(SettingsRows.Label("Run every question offline", "About 1.1 GB. The 500 MB limit is then turned off."), download),
            SettingsRows.Labeled(SettingsRows.Label("Free this space", "Your progress isn't touched, and tests download again when you need them."), clear),
        ];
    }

    /// "12 MB of 500 MB"; "0 MB of 500 MB" with none yet. Binary units, as the limit is set: 500 MB, not 524.3.
    public static string UsedLine(long bytes, long? limit)
    {
        var used = bytes == 0 ? "0 MB" : Memory(bytes);
        return limit is { } cap ? $"{used} of {Memory(cap)}" : $"{used}, no limit";
    }

    private static string Memory(long bytes)
    {
        string[] units = ["bytes", "KB", "MB", "GB", "TB"];
        var value = (double)bytes;
        var unit = 0;
        while (value >= 1024 && unit < units.Length - 1) { value /= 1024; unit++; }
        var text = value >= 100 || unit == 0 ? Math.Round(value).ToString("0", System.Globalization.CultureInfo.InvariantCulture)
            : value.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
        return $"{text} {units[unit]}";
    }

    private async Task DownloadAll()
    {
        if (App.TestsCache is not { } cache || App.Repo?.AllTestsFiles() is not { } all) return;
        downloading = "Downloading…";
        Rebuild();
        try
        {
            await cache.DownloadAll(all, App.ShardBase, progress: (done, total) =>
            {
                downloading = $"Downloading {done} of {total}…";
                if (downloadWords is { } words) words.DispatcherQueue.TryEnqueue(() => words.Text = downloading);
            });
        }
        catch (Exception e)
        {
            App.AppProblem = $"Downloading the tests stopped: {e.Message} Those already fetched stay on this PC.";
        }
        downloading = null;
        Rebuild();
    }

    // The version

    private string VersionText => AppModel.IsDevelopmentBuild()
        ? ClientVersion.Commit is { } commit ? $"Version in development ({commit})" : "Version in development"
        : $"Version {ClientVersion.Current}";

    private string? UpdateNotes => App.UpdateStatus switch
    {
        SyncClient.UpdateStatus.Available a => a.Notes is { Length: > 0 } notes ? notes : null,
        SyncClient.UpdateStatus.Required r => r.Notes is { Length: > 0 } notes ? notes : null,
        _ => null,
    };

    private string UpdateLine => App.UpdateStatus switch
    {
        SyncClient.UpdateStatus.Available a => $"OpenGrind {a.Latest} is out. Updates never start during a session.",
        SyncClient.UpdateStatus.Required r => $"This version is older than {r.Minimum}, the oldest that reads today's questions.",
        _ => App.Updater.CanUpdate ? "Up to date. Updates never start during a session." : "Updates install themselves from the first release on.",
    };
}
