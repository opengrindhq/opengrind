using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings → Keys: one official API key per provider, in the Windows Credential Manager. There is no sign-in with a Google, ChatGPT or Claude
/// account.
public sealed class KeysPane : SettingsPaneBody
{
    public KeysPane(AppModel app) : base(app)
    {
        // What is stored is shown without reading any key; looked at before the pane listens, so a first look draws it once.
        foreach (var account in Enum.GetValues<APIKeyAccount>())
        {
            var controller = app.KeyController(account);
            if (controller.Status is APIKeyController.StatusType.Unknown) controller.Refresh();
            controller.PropertyChanged += ControllerChanged;
        }
        app.PropertyChanged += AppChanged;
    }

    public override void Release()
    {
        foreach (var account in Enum.GetValues<APIKeyAccount>()) App.KeyController(account).PropertyChanged -= ControllerChanged;
        App.PropertyChanged -= AppChanged;
    }

    // What is typed into a field is not a change the pane draws again for.
    private void ControllerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(APIKeyController.Draft)) Rebuild();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Settings) or nameof(AppModel.PlanBase) or nameof(AppModel.Account)) Rebuild();
    }

    /// The model providers' keys, those the current roles need first.
    private List<APIKeyAccount> ProviderAccounts
    {
        get
        {
            var needed = App.Settings.RequiredKeys;
            var rest = Enum.GetValues<APIKeyAccount>().Where(a => a != APIKeyAccount.Custom && !needed.Contains(a));
            return [.. needed, .. rest];
        }
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        // On the plan no key is used; the keys wait for your own roles. Signed out, the plan is chosen but can't run: said as a warning, never as being
        // on the plan.
        if (App.UsesPlan)
        {
            if (App.Account is null)
            {
                var words = Ui.Text("Learn and Interview are set to the OpenGrind plan. Sign in to use it, or set Models to your own keys.", 12.5, Palette.Label);
                words.TextWrapping = TextWrapping.Wrap;
                var glyph = Ui.Image("exclamationmark.triangle.fill", 12, Palette.Warning);
                glyph.VerticalAlignment = VerticalAlignment.Top;
                glyph.Margin = new Thickness(0, 2, 0, 0);
                var line = new Grid { ColumnSpacing = 10 };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(words, 1);
                line.Children.Add(glyph);
                line.Children.Add(words);
                var box = new Border
                {
                    Padding = new Thickness(14, 11, 14, 11), CornerRadius = new CornerRadius(10), Background = Palette.WarningFill,
                    BorderBrush = Palette.Faded(Palette.Warning, 0.35), BorderThickness = new Thickness(1), Child = line,
                };
                yield return new SettingsSection(null, box) { Bare = true };
            }
            else
            {
                var words = Ui.Text("Learn and Interview run on your plan now, with no key. These keys are used only when Models is set to your own API keys.", 13, Palette.Label2);
                words.TextWrapping = TextWrapping.Wrap;
                var glyph = Ui.Image("sparkles", 12, Palette.AccentText);
                glyph.VerticalAlignment = VerticalAlignment.Top;
                glyph.Margin = new Thickness(0, 2, 0, 0);
                var line = new Grid { ColumnSpacing = 10 };
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                Grid.SetColumn(words, 1);
                line.Children.Add(glyph);
                line.Children.Add(words);
                yield return new SettingsSection(null, line);
            }
        }
        foreach (var account in ProviderAccounts)
        {
            var controller = App.KeyController(account);
            var title = Ui.Text(account.Provider.DisplayName.ToUpperInvariant(), 10, Palette.Label3, FontWeights.SemiBold);
            title.CharacterSpacing = Font.Tracking(0.8, 10);
            var header = Ui.Row(6, title);
            if (!App.UsesPlan && App.Settings.RequiredKeys.Contains(account) && controller.Status is APIKeyController.StatusType.Missing)
            {
                var needed = Ui.Text("NEEDED", 10, Palette.Label3, FontWeights.SemiBold);
                needed.CharacterSpacing = Font.Tracking(0.8, 10);
                header.Children.Add(StatusDot.Make(Palette.Warning, 6));
                header.Children.Add(needed);
            }
            foreach (var child in header.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
            yield return new SettingsSection(null, APIKeyField.Rows(controller), Footer(account)) { HeaderView = header };
        }
    }

    private UIElement Footer(APIKeyAccount account)
    {
        var roles = Enum.GetValues<ModelRole>().Where(r => App.Settings.Models[r].Provider == account.Provider).ToList();
        var column = new StackPanel { Spacing = 2 };
        column.Children.Add(SettingsSection.FooterText(Usage(account, roles)));
        if (account.Provider.WhereToGetAKey is { } hint) column.Children.Add(SettingsSection.FooterText(hint));
        return column;
    }

    private static string Usage(APIKeyAccount account, List<ModelRole> roles)
    {
        var note = account == APIKeyAccount.Gemini ? " An AI Studio key; its free tier covers the Flash models, not Gemini 4 Argon." : "";
        if (roles.Count == 0) return "No role uses it now." + note;
        return $"Used by the {ListWords.And(roles.Select(r => r.DisplayName.ToLowerInvariant()))}." + note;
    }
}

/// `list.formatted(.list(type: .and))`: "a", "a and b", "a, b, and c".
public static class ListWords
{
    public static string And(IEnumerable<string> items)
    {
        var all = items.ToList();
        return all.Count switch
        {
            0 => "",
            1 => all[0],
            2 => $"{all[0]} and {all[1]}",
            _ => $"{string.Join(", ", all.Take(all.Count - 1))}, and {all[^1]}",
        };
    }
}

/// Status, then one row like the custom server's key: the field, Save and verify, Verify, Remove.
public static class APIKeyField
{
    public static IEnumerable<UIElement> Rows(APIKeyController controller)
    {
        var summary = SettingsRows.Value(controller.Summary, Color(controller));
        yield return SettingsRows.Labeled(controller.Account.DisplayName, summary);

        var field = new SecretField(controller.Account.DisplayName, "Paste a key");
        field.Text = controller.Draft;
        var save = new OpenGrindButton(OpenGrindButton.Words(controller.CanVerify ? "Save and verify" : "Save"), OpenGrindButton.Kind.Secondary);
        void Sync() => save.IsEnabled = field.Text.Trim().Length > 0;
        field.Box.PasswordChanged += (_, _) => { controller.Draft = field.Text; Sync(); };
        field.Submitted += async () => { if (field.Text.Trim().Length > 0) await controller.Save(); };
        save.Click += async (_, _) => await controller.Save();
        Sync();

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        buttons.Children.Add(save);
        if (controller.CanVerify && controller.HasKey)
        {
            var verify = new OpenGrindButton(OpenGrindButton.Words("Verify"), OpenGrindButton.Kind.Secondary) { IsEnabled = controller.Status is not APIKeyController.StatusType.Verifying };
            verify.Click += async (_, _) => await controller.Verify();
            buttons.Children.Add(verify);
        }
        if (controller.HasKey)
        {
            var remove = new OpenGrindButton(OpenGrindButton.Words("Remove", OpenGrindButton.Kind.Secondary), OpenGrindButton.Kind.Secondary) { IsEnabled = !controller.IsEnvironmentOverride };
            remove.Help(controller.IsEnvironmentOverride ? "This key comes from the environment; unset the variable instead." : "Delete the key from the Credential Manager");
            remove.Click += (_, _) => controller.Remove();
            buttons.Children.Add(remove);
        }
        if (controller.Status is APIKeyController.StatusType.Verifying)
            buttons.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 14, Height = 14 });
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(buttons, 1);
        row.Children.Add(field);
        row.Children.Add(buttons);
        AutomationProperties.SetName(row, controller.Account.DisplayName);
        yield return row;
    }

    private static Microsoft.UI.Xaml.Media.Brush Color(APIKeyController controller) => controller.Status switch
    {
        APIKeyController.StatusType.Valid => Palette.Positive,
        APIKeyController.StatusType.Rejected or APIKeyController.StatusType.Failed => Palette.Negative,
        APIKeyController.StatusType.Inconclusive => Palette.Warning,
        _ => Palette.Label2,
    };
}
