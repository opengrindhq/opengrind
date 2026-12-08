using Microsoft.UI.Text;
using Windows.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "Sign in to OpenGrind": Continue with GitHub (its device flow: the sheet shows a code, opens GitHub's page, and waits while the code is entered there)
/// or with Google (finished in the browser). One account can hold both. Signed in already, the same sheet adds the login not held yet; a login that
/// belongs to another account is said in an alert over the pane (`LinkConflict`). On a computer where the account has a plan, it ends with "Your plan is
/// here"; otherwise it just closes. Cancel leaves the screen underneath as it was.
public sealed partial class SignInSheet : UserControl, ISheetView
{
    private abstract record Stage
    {
        private Stage() { }
        public sealed record Intro : Stage;
        public sealed record Starting : Stage;
        public sealed record Waiting(CommunityClient.DeviceCode Code) : Stage;
        public sealed record WaitingForGoogle : Stage;
        /// Signed in where the account has a plan: "Welcome back", and the plan's line.
        public sealed record Welcome(string Line) : Stage;
        /// Signing in again came back as another OpenGrind account (its login shown): nothing has changed yet.
        public sealed record DifferentAccount(string Login) : Stage;
        public sealed record Failed(string Message) : Stage;
    }

    private readonly AppModel app;
    private readonly Action close;
    private Stage stage = new Stage.Intro();
    private CancellationTokenSource? task;
    private readonly ContentPresenter content = new();
    private readonly StackPanel buttons = new() { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };

    /// The logins this sheet offers: both when signed out, else the one not held; Google only where this build has a client id.
    private List<CommunityClient.Login> Offered
    {
        get
        {
            // Signing in again offers the logins the account holds, since its session ran out; adding offers the one it lacks.
            var wanted = app.SignInAgain ? app.Account?.Logins ?? [.. Enum.GetValues<CommunityClient.Login>()]
                : app.Account?.Linkable ?? [.. Enum.GetValues<CommunityClient.Login>()];
            return [.. wanted.Where(app.CanSignIn)];
        }
    }

    private bool IsAdding => app.Account is not null && !app.SignInAgain;
    private bool IsWelcome => stage is Stage.Welcome;
    /// Share asked: the sheet says what a shared post is, and that it can be anonymous.
    private bool ForSharing => app.SignInReason == AppModel.ShareSignInReason;

    public SignInSheet(AppModel app, Action close)
    {
        this.app = app;
        this.close = close;
        buttons.Margin = new Thickness(0, 18, 0, 0);
        var column = new StackPanel { Padding = new Thickness(22), Width = 470, Background = Palette.Panel };
        column.Children.Add(content);
        column.Children.Add(buttons);
        Content = column;
        IsTabStop = false;
        // A tour's sample opens on the stage it pictures.
        switch (SampleAccount.TakeStage(app))
        {
            case "code": stage = new Stage.Waiting(SampleAccount.DeviceCode); break;
            case "welcome" when PlanWords.HereLine(app.Plan) is { } line: stage = new Stage.Welcome(line); break;
        }
        Render();
        Unloaded += (_, _) => LeftTheScreen();
    }

    public void Opened()
    {
        // "Add" in Account goes straight to that login.
        if (app.SignInAutoStart is { } login)
        {
            app.SignInAutoStart = null;
            Begin(login);
        }
    }

    private void LeftTheScreen()
    {
        task?.Cancel();
        app.KeepCurrentAccount();
        app.SignInAgain = false;
    }

    private void Set(Stage next)
    {
        stage = next;
        Render();
    }

    private void Render()
    {
        content.Content = Body();
        buttons.Children.Clear();
        buttons.Children.Add(IsWelcome ? Button("Done", OpenGrindButton.Kind.Primary, Close) : Button("Cancel", OpenGrindButton.Kind.Secondary, Close));
    }

    private static OpenGrindButton Button(string text, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(text, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => action();
        return button;
    }

    private static OpenGrindButton Button(UIElement label, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => action();
        return button;
    }

    private static TextBlock Words(string text, double size, Microsoft.UI.Xaml.Media.Brush color, FontWeight? weight = null)
    {
        var block = Ui.Text(text, size, color, weight);
        block.TextWrapping = TextWrapping.Wrap;
        return block;
    }

    private FrameworkElement Body()
    {
        switch (stage)
        {
            case Stage.Intro:
                return Intro();
            case Stage.Starting:
                return Ui.Column(14, Heading("Enter this code on GitHub", CommunityClient.Login.Github), WaitingLine("Asking GitHub for a code…"));
            case Stage.Waiting waiting:
            {
                var code = Ui.Text(waiting.Code.UserCode, 22, Palette.Label, FontWeights.SemiBold, mono: true);
                code.CharacterSpacing = Font.Tracking(3, 22);
                code.IsTextSelectionEnabled = true;
                code.VerticalAlignment = VerticalAlignment.Center;
                var box = new Border
                {
                    Height = 44, Padding = new Thickness(14, 0, 14, 0), CornerRadius = new CornerRadius(9), Background = Palette.Sunken, BorderBrush = Palette.Line2,
                    BorderThickness = new Thickness(1), Child = code,
                };
                var copy = Button(Ui.Row(6, Ui.Image("doc.on.doc", 12, Palette.Label), OpenGrindButton.Words("Copy", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium)),
                    OpenGrindButton.Kind.Secondary, () => Copy(waiting.Code));
                var open = Button(Ui.Row(5, OpenGrindButton.Words("Open GitHub", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), ExternalArrow.Make()),
                    OpenGrindButton.Kind.Primary, () => Open(waiting.Code));
                var row = Ui.Row(10, box, copy, open);
                row.Margin = new Thickness(0, 16, 0, 0);
                var wait = WaitingLine("Waiting for GitHub…");
                wait.Margin = new Thickness(0, 12, 0, 0);
                return Ui.Column(0, Heading("Enter this code on GitHub", CommunityClient.Login.Github), row, wait);
            }
            case Stage.WaitingForGoogle:
                return Ui.Column(14, Heading("Finish signing in in your browser", CommunityClient.Login.Google), WaitingLine("Waiting for Google…"));
            case Stage.Welcome welcome:
            {
                var column = new StackPanel { Spacing = 10, HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 6, 0, 0) };
                if (app.Account is { } account)
                {
                    var monogram = new AccountMonogram(account, 56) { HorizontalAlignment = HorizontalAlignment.Center };
                    var hello = new TextBlock { Text = $"Welcome back, {AccountWords.FirstName(account)}", Foreground = Palette.Label, HorizontalAlignment = HorizontalAlignment.Center };
                    Font.Display(hello, 18, FontWeights.Bold);
                    column.Children.Add(monogram);
                    column.Children.Add(hello);
                }
                var line = Words(welcome.Line, 12.5, Palette.Label2);
                line.TextAlignment = TextAlignment.Center;
                line.HorizontalAlignment = HorizontalAlignment.Center;
                column.Children.Add(line);
                if (PlanGlance.Make(app.Plan) is { } glance)
                {
                    column.Children.Add(new PlanBar(glance.PercentLeft / 100.0, glance.IsLow)
                    {
                        Width = 220, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0),
                    });
                }
                return column;
            }
            case Stage.DifferentAccount different:
            {
                var column = new StackPanel { Spacing = 12 };
                column.Children.Add(Ui.Text("That's a different OpenGrind account", 14, Palette.Label, FontWeights.SemiBold));
                column.Children.Add(Words($"{different.Login} isn't the account this app is signed in to. You're still signed in as {app.Account?.Login ?? "before"}; nothing was changed or sent. Switching signs that account out first.", 12.5, Palette.Label2));
                if (!app.CanSwitchAccount)
                {
                    // The session's calls send this account's sign-in: it would carry on as someone else.
                    column.Children.Add(Words("A session is running on this account's plan. End it first, then switch.", 12.5, Palette.Warning));
                }
                var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
                var switchTo = Button("Switch to it", OpenGrindButton.Kind.Primary, () =>
                {
                    app.SwitchToPendingAccount();
                    _ = Finished(task?.Token ?? CancellationToken.None);
                });
                switchTo.IsEnabled = app.CanSwitchAccount;
                actions.Children.Add(switchTo);
                actions.Children.Add(Button("Keep my current account", OpenGrindButton.Kind.Secondary, Close));
                column.Children.Add(actions);
                return column;
            }
            case Stage.Failed failed:
            {
                var retry = Button("Try again", OpenGrindButton.Kind.Secondary, () => Set(new Stage.Intro()));
                retry.HorizontalAlignment = HorizontalAlignment.Left;
                return Ui.Column(12, Words(failed.Message, 13, Palette.Negative), retry);
            }
            default:
                return new Grid();
        }
    }

    private FrameworkElement Intro()
    {
        var title = new TextBlock { Text = IsAdding ? "Add a sign-in" : app.SignInAgain ? "Sign in again" : ForSharing ? "Sign in to share" : "Sign in to OpenGrind", Foreground = Palette.Label };
        Font.Display(title, 17, FontWeights.Bold);
        var line = Words(IsAdding ? "Then either one opens this account."
            : app.SignInAgain ? "Your sign-in has expired. Sign in with a login this account holds."
            : ForSharing ? ShareFlow.SignInWords
            : "Your account keeps your plan and your shared interviews. Use the same sign-in on any computer.", 12.5, Palette.Label2);
        var head = new Grid { ColumnSpacing = 12 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var glyph = new BrandGlyph { VerticalAlignment = VerticalAlignment.Top };
        var titles = Ui.Column(3, title, line);
        Grid.SetColumn(titles, 1);
        head.Children.Add(glyph);
        head.Children.Add(titles);
        var logins = new StackPanel { Spacing = 8, Margin = new Thickness(0, 18, 0, 0) };
        foreach (var login in Offered)
        {
            var which = login;
            var label = Ui.Row(8, new ProviderLogo(login, 15) { VerticalAlignment = VerticalAlignment.Center },
                OpenGrindButton.Words($"Continue with {login.DisplayName}", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium));
            var button = Button(label, OpenGrindButton.Kind.Secondary, () => Begin(which));
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            logins.Children.Add(button);
        }
        if (Offered.Count == 0)
            logins.Children.Add(Words("This build has no sign-in set up yet. A fork can add a GitHub client id in Settings → Advanced.", 12, Palette.Warning));
        var fine = Ui.Text("OpenGrind never sees your password.", 11, Palette.Label3);
        fine.HorizontalAlignment = HorizontalAlignment.Center;
        fine.Margin = new Thickness(0, 12, 0, 0);
        return Ui.Column(0, head, logins, fine);
    }

    private static FrameworkElement Heading(string title, CommunityClient.Login glyph)
    {
        var chip = new Border
        {
            Width = 32, Height = 32, CornerRadius = new CornerRadius(9), Background = Palette.Raised,
            Child = new ProviderLogo(glyph, 20) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
        };
        var text = new TextBlock { Text = title, Foreground = Palette.Label, VerticalAlignment = VerticalAlignment.Center };
        Font.Display(text, 17, FontWeights.Bold);
        return Ui.Row(12, chip, text);
    }

    private static StackPanel WaitingLine(string text) =>
        Ui.Row(6, Ui.Spinner(14), Ui.Text(text, 11.5, Palette.Label3));

    private static void Copy(CommunityClient.DeviceCode code)
    {
        var package = new Windows.ApplicationModel.DataTransfer.DataPackage();
        package.SetText(code.UserCode);
        Windows.ApplicationModel.DataTransfer.Clipboard.SetContent(package);
    }

    private static void Open(CommunityClient.DeviceCode code) => _ = Windows.System.Launcher.LaunchUriAsync(code.VerificationURI);

    /// Starts `login`'s flow. Signed in already, the account's session goes with it, so the login is added to that account.
    private void Begin(CommunityClient.Login login)
    {
        task?.Cancel();
        var source = new CancellationTokenSource();
        task = source;
        var client = app.Community;
        // Adding a login sends the session so it joins this account; signing in again sends none, and the answer is the account the login belongs to, with a
        // new session.
        var linking = app.SignInAgain ? null : app.Account;
        switch (login)
        {
            case CommunityClient.Login.Github:
                Set(new Stage.Starting());
                _ = Github(client, linking, source.Token);
                break;
            default:
                Set(new Stage.WaitingForGoogle());
                _ = Google(linking, source.Token);
                break;
        }
    }

    private async Task Github(CommunityClient client, CommunityClient.Account? linking, CancellationToken token)
    {
        try
        {
            var code = await client.StartSignIn();
            Set(new Stage.Waiting(code));
            Copy(code);
            Open(code);
            var account = await client.FinishSignIn(code, linking, token);
            var applied = app.CompleteSignIn(account, linking, app.SignInAgain);
            if (applied) await Finished(token, adding: linking is not null);
            else Set(new Stage.DifferentAccount(account.Login));
        }
        catch (OperationCanceledException) { }
        catch (Exception error) { if (!token.IsCancellationRequested) Failed(error); }
    }

    private async Task Google(CommunityClient.Account? linking, CancellationToken token)
    {
        try
        {
            var applied = await app.SignInWithGoogle(token);
            if (applied) await Finished(token, adding: linking is not null);
            else Set(new Stage.DifferentAccount(app.PendingAccountSwitch?.Login ?? "Google"));
        }
        catch (OperationCanceledException) { }
        catch (Exception error) { if (!token.IsCancellationRequested) Failed(error); }
    }

    /// Signed in: on a computer where the account has a plan, say so; otherwise the sheet just closes. A login added to the account just closes it: the
    /// Sign-ins list shows it.
    private async Task Finished(CancellationToken token, bool adding = false)
    {
        if (adding || !app.OffersPlan)
        {
            Close();
            return;
        }
        await app.RefreshPlan();
        if (token.IsCancellationRequested) return;
        if (PlanWords.HereLine(app.Plan) is { } line) Set(new Stage.Welcome(line));
        else Close();
    }

    /// A login that already has its own account is said over the pane, once this sheet has gone.
    private void Failed(Exception error)
    {
        if (error is CommunityClient.CommunityError.LoginBelongsElsewhere elsewhere)
        {
            Close();
            app.LinkConflict = elsewhere.Login;
        }
        else
        {
            Set(new Stage.Failed(error.Message));
        }
    }

    private void Close()
    {
        task?.Cancel();
        app.KeepCurrentAccount();
        app.SignInAgain = false;
        app.IsSignInPresented = false;
        close();
    }

    public void Cancel() => Close();

    /// Return: Done once welcomed; otherwise nothing, since the two logins are equal and neither is the default.
    public void Confirm()
    {
        if (IsWelcome) Close();
    }
}

/// OpenGrind's mark in a tinted square, as the sheets' glyph.
public sealed partial class BrandGlyph : UserControl
{
    public BrandGlyph()
    {
        Content = new Border
        {
            Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint,
            Child = new BrandMark(22) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center },
        };
        IsTabStop = false;
    }
}
