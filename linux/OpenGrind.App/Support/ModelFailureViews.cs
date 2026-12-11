using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "Switch model ⌄": a role's models from every reachable provider, grouped by provider.
public sealed class ModelSwitchDropdown : UserControl
{
    private readonly AppModel app;
    private readonly ModelRole role;
    private readonly RoleModel current;
    private readonly Action<RoleModel> onChoose;
    private readonly ServerModelsStore servers = new();
    private readonly Dropdown dropdown;

    public ModelSwitchDropdown(AppModel app, ModelRole role, RoleModel current, Action<RoleModel> onChoose, string title = "Switch model")
    {
        this.app = app;
        this.role = role;
        this.current = current;
        this.onChoose = onChoose;
        Focusable = false;
        var face = Ui.Row(6, Ui.Image("arrow.left.arrow.right", 11, Palette.Label), Ui.Text(title, 12.5, Palette.Label, FontWeight.SemiBold));
        face.VerticalAlignment = VerticalAlignment.Center;
        dropdown = new Dropdown($"{role.DisplayName} model", Items, $"{RawEnum.Of(current.Provider)}/{current.Model}", Choose, RefreshServers, listWidth: 380, face: face);
        servers.Changed += dropdown.Refresh;
        Content = dropdown;
        AttachedToVisualTree += (_, _) => RefreshKeys();
    }

    private List<ModelProvider> Providers => [.. RawEnum.AllCases<ModelProvider>().Where(provider =>
    {
        if (provider == current.Provider) return true;
        if (provider.UsesConfiguredServer) return provider != ModelProvider.Custom || app.Settings.Provider.LocalBaseURL.Length > 0;
        if (provider.KeyAccount is not { } account) return false;
        return app.KeyController(account).Status is APIKeyController.StatusType.Present or APIKeyController.StatusType.Valid
            or APIKeyController.StatusType.Inconclusive or APIKeyController.StatusType.Verifying;
    })];

    private IReadOnlyList<DropdownItem> Items()
    {
        var items = new List<DropdownItem>();
        foreach (var provider in Providers)
        {
            List<(string Id, string Name, string? Detail)> ids;
            if (provider.UsesConfiguredServer)
            {
                ids = servers.Models(provider)?.Select(m => (m.Id, m.Id, m.Detail)).ToList() ?? [];
                if (provider == current.Provider && !ids.Any(m => m.Id == current.Model)) ids.Insert(0, (current.Model, current.Model, null));
            }
            else
            {
                ids = [.. ModelCatalog.ModelsFor(provider).Where(m => m.Status != CatalogModel.StatusType.Legacy || m.Model == current.Model)
                    .Select(m => (m.Model, m.Name, (string?)PriceText.Short(m.Pricing)))];
            }
            var recommended = ModelCatalog.Recommendation(role, provider).Choice.Model;
            foreach (var entry in ids)
            {
                items.Add(new DropdownItem(
                    $"{RawEnum.Of(provider)}/{entry.Id}", entry.Name, Group: provider.DisplayName, Keywords: entry.Id,
                    Subtitle: entry.Id == current.Model && provider == current.Provider ? "In use now" : null, Detail: entry.Detail, DetailMono: true,
                    Badges: entry.Id == recommended && !provider.UsesConfiguredServer ? [new DropdownBadge("Recommended", DropdownTone.Accent)] : [],
                    TitleMono: provider.UsesConfiguredServer));
            }
        }
        return items;
    }

    private void Choose(object? pick)
    {
        if (pick is not string id) return;
        var split = id.IndexOf('/');
        if (split < 0 || ModelProvider.FromName(id[..split]) is not { } provider) return;
        var model = id[(split + 1)..];
        if (provider == current.Provider && model == current.Model) return;
        app.UpdateSettings(p => p.Models.Choose(new RoleModel(model, current.Effort, provider), role));
        onChoose(app.Settings.Models[role]);
    }

    private void RefreshServers()
    {
        foreach (var provider in Providers.Where(p => p.UsesConfiguredServer)) servers.Refresh(provider, app);
    }

    private void RefreshKeys()
    {
        foreach (var account in RawEnum.AllCases<APIKeyAccount>())
        {
            var controller = app.KeyController(account);
            if (controller.Status is APIKeyController.StatusType.Unknown) controller.Refresh();
        }
    }
}

public static class ModelFailureViewsExtensions
{
    extension(SettingsPane)
    {
        public static SettingsPane? HoldingKey(ModelFailure failure) => failure.Kind switch
        {
            ModelFailureKind.KeyRejected or ModelFailureKind.OutOfCredit =>
                ModelFailureText.IsPlan(failure) ? null : ModelFailureText.ProviderOf(failure) == ModelProvider.Custom ? SettingsPane.Advanced : SettingsPane.Keys,
            _ => null,
        };
    }
}
