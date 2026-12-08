using System.ComponentModel;
using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings → Advanced: what most people never need and a few look for. Servers you run, why each model is recommended, the models' fine print, what has been
/// measured, and the debug drawer. Nothing that has to be chosen before an interview lives only here.
public sealed class AdvancedPane : SettingsPaneBody
{
    public AdvancedPane(AppModel app) : base(app)
    {
        var custom = app.KeyController(APIKeyAccount.Custom);
        if (custom.Status is APIKeyController.StatusType.Unknown) custom.Refresh();
        custom.PropertyChanged += ControllerChanged;
    }

    public override void Release() => App.KeyController(APIKeyAccount.Custom).PropertyChanged -= ControllerChanged;

    private void ControllerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(APIKeyController.Draft)) Rebuild();
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        var servers = new List<UIElement>();
        foreach (var provider in Enum.GetValues<ModelProvider>().Where(p => p.UsesConfiguredServer)) servers.Add(new ServerRow(App, provider));
        servers.Add(ServerKeyRow(App.KeyController(APIKeyAccount.Custom)));
        yield return new SettingsSection("Servers you run", servers);

        var url = new PromptedField("Server", ServerFile.DefaultBaseURL.AbsoluteUri.TrimEnd('/'));
        url.Box.Text = App.Settings.Community.ServerURL;
        var invalid = Ui.Text("Enter an http or https address. Until then OpenGrind's own server is used.", 12, Palette.Negative);
        invalid.TextWrapping = TextWrapping.Wrap;
        invalid.Margin = new Thickness(ServerLabel.Width + 10, 0, 0, 0);
        invalid.Visibility = App.Settings.Community.ServerURLIsUsable ? Visibility.Collapsed : Visibility.Visible;
        url.Box.TextChanged += (_, _) =>
        {
            App.UpdateSettings(p => p.Community.ServerURL = url.Box.Text);
            invalid.Visibility = App.Settings.Community.ServerURLIsUsable ? Visibility.Collapsed : Visibility.Visible;
        };
        var client = new PromptedField("GitHub client id", App.GithubClientID.Length == 0 ? "None set" : "OpenGrind's own");
        client.Box.Text = App.Settings.Community.GithubClientID;
        client.Box.TextChanged += (_, _) => App.UpdateSettings(p => p.Community.GithubClientID = client.Box.Text);
        var serverRow = new StackPanel { Spacing = 4 };
        serverRow.Children.Add(ServerFieldRow("Server", "Where questions, counts and the feed are read from and posts are sent. Leave empty for OpenGrind's own.", url));
        serverRow.Children.Add(invalid);
        yield return new SettingsSection("Your own OpenGrind server",
        [
            serverRow,
            ServerFieldRow("GitHub client id", "Its GitHub OAuth app's client id, with device flow enabled.", client),
        ]);

        // On the plan these are your own roles, for when you go back to your keys: the plan chooses what runs now.
        var notes = Enum.GetValues<ModelRole>().Select(role => Note(role.DisplayName, ModelCatalog.Recommendation(role, App.Settings.Models[role].Provider).Reason)).ToList();
        yield return new SettingsSection(App.UsesPlan ? "Your own models: why each is recommended" : "Why each model is recommended", notes,
            App.UsesPlan && App.Account is not null ? SettingsSection.FooterText("Learn and Interview run on your plan now, which chooses its own models. These are for your own keys.") : null);

        var chosen = ChosenModels();
        if (chosen.Count > 0)
            yield return new SettingsSection(App.UsesPlan ? "Your own models' fine print" : "Your models' fine print", chosen.Select(m => Note(m.Name, ModelSpecs.Fineprint(m))));

        var recognizers = new List<UIElement>();
        foreach (var recognizer in Enum.GetValues<TurnRecognizer>())
        {
            // Under the name, so the figures start at one edge, row after row, and a line breaks between them and never inside one.
            var name = Ui.Text(recognizer.DisplayName, 13, Palette.Label, FontWeights.Medium);
            var flow = new MiddotFlow(Figures(recognizer), Palette.Label3, 10.5);
            foreach (var child in flow.Children.OfType<TextBlock>()) { Font.Mono(child, 10.5); }
            recognizers.Add(Ui.Column(3, name, flow));
        }
        yield return new SettingsSection("Speech recognition, measured", recognizers,
            SettingsSection.FooterText("When you pause, the whole turn is transcribed again by the model chosen in Voice, and that text is what the interviewer reads. From the interview bench: 114 things candidates say, read by seven synthetic voices, three of them Indian English. Key terms are complexities, techniques, identifiers and numbers."));

        yield return new SettingsSection("Speech models", SpeechCredits.All.Select(c => Note(c.Name, c.Text)));

        var debug = SettingsRows.Toggle("Open the debug drawer in new interviews", null, App.Settings.Debug.ShowDrawer, on => App.UpdateSettings(p => p.Debug.ShowDrawer = on));
        var shortcut = Ui.Text($"Notebook, playbook, latency and cost. Toggle it any time with {KeyHint.Windows("⇧⌘D")}.", 11, Palette.Label3);
        shortcut.TextWrapping = TextWrapping.Wrap;
        var debugRows = new List<UIElement> { debug, shortcut };
        // Hidden, not disabled, until something records: a switch that can't do anything is noise.
        if (OpenGrind.Session.DebugSettings.RecordingIsImplemented)
            debugRows.Add(SettingsRows.Toggle("Keep audio recordings of sessions", null, App.Settings.Debug.KeepRecordings, on => App.UpdateSettings(p => p.Debug.KeepRecordings = on)));
        yield return new SettingsSection("Debug", debugRows);

        var folder = new TextLink(App.Paths.Root, () => _ = Windows.System.Launcher.LaunchFolderPathAsync(App.Paths.Root), 12.5);
        folder.HorizontalAlignment = HorizontalAlignment.Right;
        yield return new SettingsSection("Files", SettingsRows.Labeled("Data folder", folder));
    }

    /// The catalogue models the roles use, each once, in the roles' order.
    private List<CatalogModel> ChosenModels()
    {
        var seen = new HashSet<string>();
        return [.. Enum.GetValues<ModelRole>()
            .Select(role => ModelCatalog.Model(App.Settings.Models[role].Model, App.Settings.Models[role].Provider))
            .OfType<CatalogModel>()
            .Where(model => seen.Add(model.Id))];
    }

    private static UIElement Note(string name, string text)
    {
        var body = Ui.Text(text, 11.5, Palette.Label2);
        body.TextWrapping = TextWrapping.Wrap;
        return Ui.Column(2, Ui.Text(name, 13, Palette.Label, FontWeights.Medium), body);
    }

    private static List<string> Figures(TurnRecognizer recognizer)
    {
        var bench = recognizer.Bench;
        return
        [
            string.Create(CultureInfo.InvariantCulture, $"{bench.WordErrors * 100:0.0}% word errors"),
            string.Create(CultureInfo.InvariantCulture, $"{bench.KeyTerms * 100:0.0}% of key terms"),
            $"{(int)Math.Round(bench.FiveSecondTurn.TotalMilliseconds)} ms a 5 s turn",
        ];
    }

    /// A field in the servers' column, with what it is for under it.
    private static UIElement ServerFieldRow(string label, string note, FrameworkElement field)
    {
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(ServerLabel.Width) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var name = ServerLabel.Make(label);
        Grid.SetColumn(field, 1);
        row.Children.Add(name);
        row.Children.Add(field);
        var under = Ui.Text(note, 11.5, Palette.Label3);
        under.TextWrapping = TextWrapping.Wrap;
        under.Margin = new Thickness(ServerLabel.Width + 10, 0, 0, 0);
        return Ui.Column(4, row, under);
    }

    /// The custom server's optional key on one row: what is stored shows in the field until another is pasted over it.
    private static UIElement ServerKeyRow(APIKeyController controller)
    {
        var prompt = controller.Status is APIKeyController.StatusType.Missing || controller.Failure is not null ? "Paste a key" : controller.Summary;
        var field = new SecretField(controller.Account.DisplayName, prompt);
        field.Text = controller.Draft;
        var save = new OpenGrindButton(OpenGrindButton.Words("Save"), OpenGrindButton.Kind.Secondary);
        void Sync() => save.IsEnabled = field.Text.Trim().Length > 0;
        field.Box.PasswordChanged += (_, _) => { controller.Draft = field.Text; Sync(); };
        field.Submitted += async () => { if (field.Text.Trim().Length > 0) await controller.Save(); };
        save.Click += async (_, _) => await controller.Save();
        Sync();
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(ServerLabel.Width) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        buttons.Children.Add(save);
        if (controller.HasKey)
        {
            var remove = new OpenGrindButton(OpenGrindButton.Words("Remove"), OpenGrindButton.Kind.Secondary) { IsEnabled = !controller.IsEnvironmentOverride };
            remove.Help(controller.IsEnvironmentOverride ? "This key comes from the environment; unset the variable instead." : "Delete the key from the Credential Manager");
            remove.Click += (_, _) => controller.Remove();
            buttons.Children.Add(remove);
        }
        Grid.SetColumn(field, 1);
        Grid.SetColumn(buttons, 2);
        row.Children.Add(ServerLabel.Make(controller.Account.DisplayName));
        row.Children.Add(field);
        row.Children.Add(buttons);
        var column = new StackPanel { Spacing = 4 };
        column.Children.Add(row);
        // On its own line: the field's prompt is hidden while the field holds what was pasted.
        if (controller.Failure is { } failure)
        {
            var text = Ui.Text(failure, 12, Palette.Negative);
            text.TextWrapping = TextWrapping.Wrap;
            text.Margin = new Thickness(ServerLabel.Width + 10, 0, 0, 0);
            column.Children.Add(text);
        }
        return column;
    }
}

/// The name at the head of a row in "Servers you run": one column wide, so the fields under each other start at one edge.
public static class ServerLabel
{
    public const double Width = 124;

    public static TextBlock Make(string text)
    {
        var label = Ui.Text(text, 13, Palette.Label, FontWeights.Medium);
        label.MaxLines = 1;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.Width = Width;
        return label;
    }
}

/// A server's address and a Test connection button (one free `GET /models`) on one row, and a second row only when there is something to say.
public sealed partial class ServerRow : UserControl
{
    private readonly AppModel app;
    private readonly ModelProvider provider;
    private readonly StackPanel status = new() { Spacing = 4 };
    private bool testing;
    private bool? ok;
    private string? result;
    private readonly OpenGrindButton test;
    private readonly PromptedField field;

    public ServerRow(AppModel app, ModelProvider provider)
    {
        this.app = app;
        this.provider = provider;
        field = new PromptedField("URL", "http://127.0.0.1:8080/v1");
        field.Box.Text = app.Settings.Provider.BaseURLText(provider) ?? "";
        test = new OpenGrindButton(OpenGrindButton.Words("Test connection"), OpenGrindButton.Kind.Secondary);
        test.Click += async (_, _) => await Test();
        // What was tested was the address before this edit.
        field.Box.TextChanged += (_, _) =>
        {
            app.UpdateSettings(p => p.Provider.SetBaseURLText(field.Box.Text, provider));
            result = null;
            ok = null;
            Show();
        };
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(ServerLabel.Width) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(field, 1);
        Grid.SetColumn(test, 2);
        row.Children.Add(ServerLabel.Make(provider.DisplayName));
        row.Children.Add(field);
        row.Children.Add(test);
        var column = new StackPanel { Spacing = 4 };
        column.Children.Add(row);
        column.Children.Add(status);
        Content = column;
        IsTabStop = false;
        Show();
    }

    private Uri? Url => app.Settings.Provider.BaseURL(provider);

    private string Address => (app.Settings.Provider.BaseURLText(provider) ?? "").Trim(' ', '\t');

    private void Show()
    {
        test.IsEnabled = !testing && Url is not null;
        status.Children.Clear();
        status.Visibility = Visibility.Collapsed;
        var indent = new Thickness(ServerLabel.Width + 10, 0, 0, 0);
        if (testing)
        {
            var row = Ui.Row(8, new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 14, Height = 14 }, Ui.Text("Asking the server…", 12, Palette.Label2));
            row.Margin = indent;
            status.Children.Add(row);
            status.Visibility = Visibility.Visible;
        }
        else if (Url is null)
        {
            // Every server is listed here whether or not it is in use, so an empty field isn't a mistake.
            if (Address.Length > 0)
            {
                var text = Ui.Text("Enter an http(s) URL including /v1.", 12, Palette.Negative);
                text.Margin = indent;
                status.Children.Add(text);
                status.Visibility = Visibility.Visible;
            }
        }
        else if (result is not null)
        {
            var text = Ui.Text(result, 12, Palette.Label2);
            text.MaxLines = 2;
            text.TextWrapping = TextWrapping.Wrap;
            var row = Ui.Row(8, StatusDot.Make(ok == true ? Palette.Positive : Palette.Warning, 6), text);
            row.Margin = indent;
            status.Children.Add(row);
            status.Visibility = Visibility.Visible;
        }
    }

    private async Task Test()
    {
        if (Url is not { } url) return;
        testing = true;
        Show();
        string? key = null;
        if (provider == ModelProvider.Custom) { try { key = app.Keys.Key(APIKeyAccount.Custom); } catch { } }
        var answer = await new APIKeyVerifier().CheckServer(url, key);
        testing = false;
        switch (answer)
        {
            case ClaudeKeyVerifier.Result.Valid: ok = true; result = "The server answered."; break;
            case ClaudeKeyVerifier.Result.Rejected rejected: ok = false; result = $"Refused (HTTP {rejected.Status}): {rejected.Message}"; break;
            case ClaudeKeyVerifier.Result.Inconclusive inconclusive: ok = false; result = inconclusive.Message; break;
        }
        Show();
    }
}
