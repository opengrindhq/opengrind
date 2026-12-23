using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;
using Windows.Foundation;

namespace OpenGrind.App;

/// Settings → Models: a preset for the whole interview, then each role's provider, model and effort, with what the model is, what it costs, and the
/// recommended pick for that role on that provider. Why it is recommended, and servers' addresses, are in Advanced.
///
/// Built from the shared pieces in Support/Components.swift (`Chip`, `StatusDot`, `SectionLabel`, `MiddotFlow`), so the app's look carries over.
public sealed class ModelsPane : SettingsPaneBody
{
    private readonly ServerModelsStore servers = new();
    /// "Custom model id…" was chosen for a role: the id field shows until a listed model is picked.
    private readonly HashSet<ModelRole> typingID = [];
    /// The model lists of this drawing of the pane: a server's answer reaches the one that is open.
    private readonly List<Dropdown> modelDropdowns = [];

    public ModelsPane(AppModel app) : base(app)
    {
        // Whether each provider's key is there decides the warnings below; a key field not yet shown hasn't looked.
        foreach (var account in Enum.GetValues<APIKeyAccount>())
        {
            var controller = app.KeyController(account);
            if (controller.Status is APIKeyController.StatusType.Unknown) controller.Refresh();
            controller.PropertyChanged += ControllerChanged;
        }
        app.PropertyChanged += AppChanged;
        // The plan's line is from the plan as last seen: look again as the pane opens.
        if (app.UsesPlan && app.OffersPlan && app.Account is not null && !app.IsPlanBusy) _ = app.RefreshPlan();
        servers.Changed += () => { foreach (var dropdown in modelDropdowns) dropdown.Refresh(); };
    }

    public override void Release()
    {
        foreach (var account in Enum.GetValues<APIKeyAccount>()) App.KeyController(account).PropertyChanged -= ControllerChanged;
        App.PropertyChanged -= AppChanged;
    }

    private void ControllerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(APIKeyController.Draft)) Rebuild();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Plan) or nameof(AppModel.Account) or nameof(AppModel.PlanFailure) or nameof(AppModel.IsPlanBusy) or nameof(AppModel.PlanBase)
            or nameof(AppModel.PlanProblem) or nameof(AppModel.PlanPageOpening)) Rebuild();
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        modelDropdowns.Clear();
        if (App.OffersPlan)
        {
            var track = ChoiceTrack.Make<bool>([true, false], App.UsesPlan, onPlan => { App.ChoosePlan(onPlan); Rebuild(); }, onPlan => onPlan ? "OpenGrind plan" : "My own API keys");
            var rows = new List<UIElement> { SettingsRows.Labeled(SettingsRows.Label("Learn and Interview run on"), track) };
            // On the plan: one line of where it stands, and the way to Account, where the plan lives.
            if (App.UsesPlan)
            {
                var line = Ui.Text(PlanWords.ModelsLine(App.Plan, App.Account is not null, App.IsPlanBusy), 13, Palette.Label);
                line.VerticalAlignment = VerticalAlignment.Center;
                line.TextWrapping = TextWrapping.Wrap;
                var details = new TextLink("Plan details ›", () => App.ShowSettings(SettingsPane.Account), 12.5);
                var status = new Grid { ColumnSpacing = 12 };
                status.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                status.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                Grid.SetColumn(details, 1);
                status.Children.Add(line);
                status.Children.Add(details);
                rows.Add(status);
            }
            var footer = App.UsesPlan ? SettingsSection.FooterText("Models are chosen for you on the plan.")
                : App.PlanGlance is not null ? SettingsSection.FooterText("Your plan stays active. Switch back any time.") : null;
            yield return new SettingsSection(null, rows, footer);
        }
        if (App.UsesPlan) yield break;
        yield return new SettingsSection("Presets", new PresetRow(App));
        foreach (var role in Enum.GetValues<ModelRole>()) yield return RoleSection(role);
    }

    // A role

    private SettingsSection RoleSection(ModelRole role)
    {
        var choice = App.Settings.Models[role];
        var known = ModelCatalog.Model(choice.Model, choice.Provider);
        var recommendation = ModelCatalog.Recommendation(role, choice.Provider);
        var empty = choice.Model.Trim(' ', '\t').Length == 0;
        // The id field shows for a model no list names, an empty one, or after "Custom model id…". A server's own list isn't known until it is
        // opened, so a server's model shows it only when empty or asked for.
        var showsIDField = typingID.Contains(role) || empty || (!choice.Provider.UsesConfiguredServer && known is null);
        var rows = new List<UIElement>
        {
            SettingsRows.Labeled("Provider", new ProviderDropdown(App, role, provider =>
            {
                typingID.Remove(role);
                App.UpdateSettings(p => p.Models.SwitchProvider(role, provider));
                Rebuild();
            })),
            SettingsRows.Labeled("Model", ModelDropdownFor(role)),
        };
        if (showsIDField)
        {
            rows.Add(SettingsRows.Labeled(SettingsRows.Label("Model id",
                choice.Provider.UsesConfiguredServer ? "The name the server serves it under." : $"Any model {choice.Provider.DisplayName} serves."),
                ModelIDField(role, focus: typingID.Contains(role))));
        }
        if (EffortRow(role) is { } effort) rows.Add(effort);
        rows.Add(new ModelFacts(App, role, choice, known, recommendation.HasModel && recommendation.IsChosenBy(choice)));
        if (recommendation.HasModel && !recommendation.IsChosenBy(choice)) rows.Add(new RecommendationLine(App, role, recommendation, Rebuild));
        return new SettingsSection(role.DisplayName, rows, SettingsSection.FooterText(Caption(role)));
    }

    private string Caption(ModelRole role) => role switch
    {
        ModelRole.Talker => TalkerCaption.Text(App.Settings),
        ModelRole.Thinker => "Follows the interview in the background: what you understand, your approach, bugs, when to hint or step in.",
        ModelRole.Report => "Writes the report after the interview, and Learn's summary.",
        ModelRole.Teacher => "Speaks in Learn: every line the mentor says.",
        _ => "Answers in AI-assisted rounds' With AI formats. Strong on request uses the thinker's model.",
    };

    // The model

    private abstract record Pick
    {
        public sealed record Model(string Id) : Pick;
        public sealed record Custom : Pick;
        public sealed record Refresh : Pick;
        public sealed record Note(int Index) : Pick;
    }

    private FrameworkElement ModelDropdownFor(ModelRole role)
    {
        var choice = App.Settings.Models[role];
        var provider = choice.Provider;
        var model = choice.Model.Trim(' ', '\t');
        Dropdown? dropdown = null;
        List<string> Listed() => provider.UsesConfiguredServer
            ? servers.Models(provider)?.Select(m => m.Id).ToList() ?? []
            : ModelCatalog.ModelsFor(provider).Select(m => m.Model).ToList();
        object? selection = model.Length == 0 ? null : Listed().Contains(model) ? new Pick.Model(model) : new Pick.Custom();

        IReadOnlyList<DropdownItem> Items()
        {
            var items = provider.UsesConfiguredServer ? ServerItems(role) : CatalogueItems(role);
            if (provider.UsesConfiguredServer)
            {
                items.Add(new DropdownItem(new Pick.Refresh(), "Refresh", Group: "", IsEnabled: !servers.IsLoading(provider), SystemImage: "arrow.clockwise", KeepsOpen: true));
            }
            var inUse = selection is Pick.Custom ? $"In use: {model}" : null;
            items.Add(new DropdownItem(new Pick.Custom(), "Custom model id…", Group: "",
                Subtitle: inUse ?? (provider.UsesConfiguredServer ? "Type a name the server serves" : $"Any id {provider.DisplayName} serves"), SystemImage: "keyboard"));
            return items;
        }

        void Choose(object? pick)
        {
            switch (pick)
            {
                case Pick.Model m:
                    App.UpdateSettings(p => p.Models.SetModel(m.Id, role));
                    typingID.Remove(role);
                    Rebuild();
                    break;
                case Pick.Custom:
                    typingID.Add(role);
                    Rebuild();
                    break;
                case Pick.Refresh:
                    servers.Refresh(provider, App);
                    break;
            }
        }

        FrameworkElement face;
        if (ModelCatalog.Model(model, provider) is { } known) face = Ui.Text(known.Name, 12.5, Palette.Label, FontWeights.Medium);
        else if (model.Length == 0) face = Ui.Text("Choose a model", 12.5, Palette.Label3, FontWeights.Medium);
        else
        {
            var mono = Ui.Text(model, 12, Palette.Label, FontWeights.Medium, mono: true);
            mono.MaxWidth = 260;
            face = mono;
        }
        if (face is TextBlock text) { text.MaxLines = 1; text.TextTrimming = TextTrimming.CharacterEllipsis; text.VerticalAlignment = VerticalAlignment.Center; }
        dropdown = new Dropdown($"{role.DisplayName} model", Items, selection, Choose, onOpen: () => { if (provider.UsesConfiguredServer) servers.Refresh(provider, App); },
            listWidth: provider.UsesConfiguredServer ? 400 : 460, face: face);
        // A server's answer arrives while its list is open: the list is drawn again with it.
        modelDropdowns.Add(dropdown);
        return dropdown;
    }

    private List<DropdownItem> CatalogueItems(ModelRole role)
    {
        var provider = App.Settings.Models[role].Provider;
        var recommended = ModelCatalog.Recommendation(role, provider).Choice.Model;
        return [.. ModelCatalog.ModelsFor(provider).Select(model =>
        {
            var badges = new List<DropdownBadge>();
            var name = model.Name;
            switch (model.Status)
            {
                case CatalogModel.StatusType.Preview:
                    badges.Add(new DropdownBadge("Preview", DropdownTone.Warning));
                    name = name.Replace(" (preview)", "");
                    break;
                case CatalogModel.StatusType.Legacy:
                    badges.Add(new DropdownBadge("Legacy"));
                    break;
            }
            if (model.Model == recommended) badges.Add(new DropdownBadge($"Recommended for the {role.DisplayName.ToLowerInvariant()}", DropdownTone.Accent));
            return new DropdownItem(new Pick.Model(model.Model), name, Subtitle: model.GoodFor, Detail: model.Pricing is null ? "no price" : PriceText.Short(model.Pricing),
                DetailMono: true, Badges: badges, Keywords: model.Model);
        })];
    }

    private List<DropdownItem> ServerItems(ModelRole role)
    {
        var provider = App.Settings.Models[role].Provider;
        var address = App.Settings.Provider.BaseURL(provider) is { } url ? ServerModelLister.HostAndPort(url) : null;
        var group = address is null ? provider.DisplayName : $"{provider.DisplayName} at {address}";
        DropdownItem Note(int index, string title, string subtitle, string icon, bool warning = false) =>
            new(new Pick.Note(index), title, Group: group, Subtitle: subtitle, SystemImage: icon, IsNote: true, DetailTone: warning ? DropdownTone.Warning : DropdownTone.Quiet);
        switch (servers.State(provider))
        {
            case ServerModelsStore.StateType.Loading { Previous: null } or ServerModelsStore.StateType.Unknown:
                return [Note(0, "Asking the server for its models…", address is null ? "" : $"GET {address}", "hourglass")];
            case ServerModelsStore.StateType.Loading { Previous: { } previous }:
                return ServedItems(previous, group);
            case ServerModelsStore.StateType.Loaded loaded:
                return loaded.Models.Count == 0 ? [Note(1, "The server lists no models", "Pull or load one there, then refresh.", "tray")] : ServedItems(loaded.Models, group);
            case ServerModelsStore.StateType.Unreachable unreachable:
                return [Note(2, "Server not reachable", $"{unreachable.Why} Start it, then refresh.", "exclamationmark.triangle", warning: true)];
            case ServerModelsStore.StateType.Failed failed:
                return [Note(3, "Couldn't read the server's models", failed.Why, "exclamationmark.triangle", warning: true)];
            default:
                return [];
        }
    }

    private static List<DropdownItem> ServedItems(List<ServedModel> models, string group) =>
        models.Count == 0 ? [] : [.. models.Select(m => new DropdownItem(new Pick.Model(m.Id), m.Id, Group: group, Subtitle: m.Detail, TitleMono: true))];

    /// The id typed for a model no list names. Each keystroke is saved; the effort is settled on Return, so a half-typed id never changes it.
    private FrameworkElement ModelIDField(ModelRole role, bool focus)
    {
        var provider = App.Settings.Models[role].Provider;
        var field = new PromptedField("Model id", provider.UsesConfiguredServer ? "the name the server serves" : "model id") { Width = 300 };
        field.Box.Text = App.Settings.Models[role].Model;
        field.Box.FontFamily = Typefaces.Mono;
        field.Box.FontSize = 12.5;
        field.Box.TextAlignment = TextAlignment.Right;
        field.Box.TextChanged += (_, _) => App.UpdateSettings(p => p.Models[role].Model = field.Box.Text);
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key != Windows.System.VirtualKey.Enter) return;
            e.Handled = true;
            var typed = field.Box.Text.Trim(' ', '\t');
            App.UpdateSettings(p => p.Models.SetModel(typed, role));
            if (typed.Length > 0) { typingID.Remove(role); Rebuild(); }
        };
        if (focus) field.Loaded += (_, _) => field.Box.Focus(FocusState.Programmatic);
        return field;
    }

    // Effort, thinking level or reasoning effort, in the provider's words: only the levels that change what the model is sent in this role. The
    // talker's reasoning is off or at its lowest on every model with named levels, so there it is a fixed line, not a choice.
    private UIElement? EffortRow(ModelRole role)
    {
        var choice = App.Settings.Models[role];
        switch (ModelCatalog.EffortSettingFor(role, choice.Provider, choice.Model))
        {
            case EffortSetting.Fixed fixedLevel:
            {
                var value = Ui.Text(fixedLevel.IsOff ? "Off" : fixedLevel.WireValue is { } wire ? EffortText.Title(wire) : "The model's own", 12.5, Palette.Label, FontWeights.Medium);
                var row = Ui.Row(6, value);
                if (fixedLevel.WireValue is { } w && EffortText.Differs(w, fixedLevel.IsOff)) row.Children.Add(Ui.Text(w, 11, Palette.Label3, mono: true));
                foreach (var child in row.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
                return SettingsRows.Labeled(SettingsRows.Label(EffortText.Term(choice.Provider), fixedLevel.IsOff
                    ? "The talker always runs with it off, for the fastest first word."
                    : $"The talker runs at the lowest {TalkerCaption.ModelName(choice)} allows; it can't be turned off."), row);
            }
            case EffortSetting.LevelsCase levels:
            {
                var recommended = ModelCatalog.Recommendation(role, choice.Provider).Choice;
                var items = levels.Value.Select(level => new DropdownItem(level.Effort, EffortText.Title(level.WireValue), Subtitle: EffortText.Subtitle(level.WireValue),
                    Detail: EffortText.Differs(level.WireValue, false) ? level.WireValue : null, DetailMono: true,
                    Badges: recommended.Model == choice.Model && recommended.Effort == level.Effort ? [new DropdownBadge("Recommended", DropdownTone.Accent)] : null)).ToList();
                // Haiku's and Sonnet's talker stops at high: say why the list is short.
                if (role == ModelRole.Talker && choice.Provider == ModelProvider.Anthropic && levels.Value.Count < ModelCatalog.EffortLadder.Length && levels.Value.Count > 0)
                {
                    var top = levels.Value[^1];
                    items.Add(new DropdownItem(new Pick.Note(9), $"Nothing above {EffortText.Title(top.WireValue).ToLowerInvariant()} for the talker", Group: "",
                        Subtitle: $"It runs with thinking off, which {TalkerCaption.ModelName(choice)} takes up to {top.WireValue}.", SystemImage: "info.circle", IsNote: true));
                }
                var selected = ModelCatalog.EffectiveEffort(choice, role);
                var dropdown = new Dropdown(EffortText.Term(choice.Provider), items, selected, id =>
                {
                    if (id is Effort effort) { App.UpdateSettings(p => p.Models[role].Effort = effort); Rebuild(); }
                }, placeholder: "Default", listWidth: 330);
                return SettingsRows.Labeled(EffortText.Term(choice.Provider), dropdown);
            }
            default:
                return null;
        }
    }
}

// MARK: - Presets

public sealed partial class PresetRow : UserControl
{
    public PresetRow(AppModel app)
    {
        var row = new Grid { ColumnSpacing = 10, Margin = new Thickness(0, 4, 0, 4) };
        var presets = ModelCatalog.Presets;
        for (var i = 0; i < presets.Count; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var tile = new PresetTile(app, presets[i]);
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        Content = row;
        IsTabStop = false;
    }
}

public sealed partial class PresetTile : PlainButton
{
    public PresetTile(AppModel app, ModelPreset preset)
    {
        var selected = preset.Matches(app.Settings.Models);
        var missingKeys = preset.KeyAccounts.Where(a => app.KeyController(a).Status is APIKeyController.StatusType.Missing).ToList();
        var name = Ui.Text(preset.Name, 13, Palette.Label, FontWeights.SemiBold);
        var summary = Ui.Text(preset.Summary, 11.5, Palette.Label2);
        summary.TextWrapping = TextWrapping.Wrap;
        var keyLine = Ui.Text(KeyLine(preset.KeyAccounts.Select(a => a.Provider.DisplayName).ToList(), missingKeys.Select(a => a.Provider.DisplayName).ToList()), 11, Palette.Label3);
        keyLine.TextWrapping = TextWrapping.Wrap;
        var bottom = new Grid { ColumnSpacing = 5, VerticalAlignment = VerticalAlignment.Bottom };
        bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var dot = StatusDot.Make(missingKeys.Count == 0 ? Palette.Positive : Palette.Warning, 6);
        dot.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(keyLine, 1);
        bottom.Children.Add(dot);
        bottom.Children.Add(keyLine);
        var inner = new Grid { Padding = new Thickness(10), MinHeight = 112, RowSpacing = 6 };
        inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        inner.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        inner.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(summary, 1);
        Grid.SetRow(bottom, 3);
        inner.Children.Add(name);
        inner.Children.Add(summary);
        inner.Children.Add(bottom);
        var face = new Border
        {
            Background = Palette.Panel, CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(selected ? 1.5 : 1), Child = inner,
            BorderBrush = selected ? Palette.AccentColor : Palette.Line2,
        };
        var halo = new Border { CornerRadius = new CornerRadius(14), Margin = new Thickness(-4), Background = selected ? Palette.AccentTint : null };
        var stack = new Grid();
        stack.Children.Add(halo);
        stack.Children.Add(face);
        Content = stack;
        VerticalAlignment = VerticalAlignment.Stretch;
        Click += (_, _) => app.UpdateSettings(p => preset.Apply(p.Models));
        AutomationProperties.SetName(this, preset.Name);
        this.Help(selected ? "In use" : $"Use {preset.Name} for every role");
        Hover.Track(this, (hovering, _) => { if (!selected) face.BorderBrush = hovering ? Palette.Glyph3 : Palette.Line2; });
    }

    /// A preset uses one provider or two. Short enough for one line on the narrowest tile, so the three dots stay level.
    public static string KeyLine(List<string> providers, List<string> missing)
    {
        if (missing.Count == 1) return $"Needs {missing[0]} key";
        if (missing.Count > 0) return "Needs both keys";
        return providers.Count == 1 ? $"{providers[0]} key ready" : "Both keys ready";
    }
}

// MARK: - The provider list

/// The provider list: each provider with what it is and whether its key (or server) is there.
public sealed partial class ProviderDropdown : UserControl
{
    public ProviderDropdown(AppModel app, ModelRole role, Action<ModelProvider> choose)
    {
        var current = app.Settings.Models[role].Provider;
        var items = Enum.GetValues<ModelProvider>().Select(provider =>
        {
            var item = new DropdownItem(provider, provider.DisplayName, Group: provider.UsesConfiguredServer ? "Servers you run" : "With an API key", Subtitle: provider.Detail);
            if (provider.UsesConfiguredServer)
            {
                item = item with
                {
                    Detail = app.Settings.Provider.BaseURL(provider) is { } url ? ServerModelLister.HostAndPort(url) : "no address", DetailMono = true,
                };
                if (provider == ModelProvider.Custom && KeyStatus(app, APIKeyAccount.Custom)?.Tone == DropdownTone.Positive)
                    item = item with { Subtitle = "Any OpenAI-compatible server, with the key you saved" };
            }
            else if (provider.KeyAccount is { } account && KeyStatus(app, account) is { } status)
            {
                item = item with { Detail = status.Text, DetailTone = status.Tone };
            }
            return item;
        }).ToList();
        Content = new Dropdown($"{role.DisplayName} provider", items, current, id => choose((ModelProvider)id!), listWidth: 420);
        IsTabStop = false;
    }

    private static (string Text, DropdownTone Tone)? KeyStatus(AppModel app, APIKeyAccount account) => app.KeyController(account).Status switch
    {
        APIKeyController.StatusType.Present or APIKeyController.StatusType.Valid or APIKeyController.StatusType.Inconclusive or APIKeyController.StatusType.Verifying => ("Key saved", DropdownTone.Positive),
        APIKeyController.StatusType.Missing => ("No key", DropdownTone.Warning),
        APIKeyController.StatusType.Rejected => ("Key rejected", DropdownTone.Negative),
        APIKeyController.StatusType.Failed => ("Credential store error", DropdownTone.Negative),
        _ => null,
    };
}

public static class ModelRecommendationWords
{
    extension(ModelRecommendation recommendation)
    {
        public bool IsChosenBy(RoleModel current) => current.Model == recommendation.Choice.Model && current.Provider == recommendation.Choice.Provider;
    }
}

// MARK: - What the chosen model is

/// What the chosen model is and what it costs, and whether it is the one we recommend. The rest of its specification is in Advanced. One layout at every
/// width: the description alone on its line, wrapping freely; under it the price with the Recommended pill, and whether the model is ready to use at the
/// right, or on a line of its own when the two don't fit side by side.
public sealed partial class ModelFacts : UserControl
{
    public ModelFacts(AppModel app, ModelRole role, RoleModel choice, CatalogModel? known, bool isRecommended)
    {
        var column = new StackPanel { Spacing = 3 };
        var readiness = new ModelReadiness(app, role);
        if (known is not null)
        {
            var description = Ui.Text(known.Summary, 12, Palette.Label);
            description.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(description);
            var price = Ui.Row(7, Ui.Text(string.Join(" · ", ModelSpecs.Front(known)), 11.5, Palette.Label2));
            ((FrameworkElement)price.Children[0]).VerticalAlignment = VerticalAlignment.Center;
            if (isRecommended) price.Children.Add(new RecommendedBadge());
            column.Children.Add(new SideBySideOrStacked(price, readiness, 16, 8));
        }
        else
        {
            if (choice.Provider.UsesConfiguredServer) column.Children.Add(Note("A model on a server you run."));
            else if (choice.Model.Trim(' ', '\t').Length > 0)
            {
                column.Children.Add(Note(Pricing.PricingFor(choice.Model) is { } priced ? "Not a model we list. " + PriceText.Long(priced) : "Not a model we list, so no price is known."));
            }
            readiness.Margin = new Thickness(0, 5, 0, 0);
            column.Children.Add(readiness);
        }
        Content = column;
        IsTabStop = false;
    }

    private static TextBlock Note(string text)
    {
        var note = Ui.Text(text, 11.5, Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        return note;
    }
}

/// Two things side by side when they fit whole (the second at the right), one above the other when they don't (`ViewThatFits`).
public sealed partial class SideBySideOrStacked : Panel
{
    private readonly double gap, stackGap;
    /// Stacked, each is at the right edge (a settings row's buttons); otherwise at the left.
    private readonly bool trailing;
    /// What the last measure decided. Arrange goes by it and never measures: a measure inside an arrange, at another size, makes the layout come
    /// round again, and at a display scale that rounds sizes (125%) it never settles ("Layout cycle detected").
    private bool stacked;

    public SideBySideOrStacked(UIElement first, UIElement second, double gap, double stackGap, bool trailing = false)
    {
        this.gap = gap;
        this.stackGap = stackGap;
        this.trailing = trailing;
        Children.Add(first);
        Children.Add(second);
    }

    private bool Fits(double width)
    {
        var (a, b) = (Children[0], Children[1]);
        a.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        b.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return a.DesiredSize.Width + gap + b.DesiredSize.Width <= width;
    }

    protected override Size MeasureOverride(Size available)
    {
        var width = double.IsFinite(available.Width) ? available.Width : 10_000;
        var (a, b) = (Children[0], Children[1]);
        stacked = !Fits(width);
        if (!stacked)
        {
            return new Size(Math.Min(width, a.DesiredSize.Width + gap + b.DesiredSize.Width), Math.Max(a.DesiredSize.Height, b.DesiredSize.Height));
        }
        a.Measure(new Size(width, double.PositiveInfinity));
        b.Measure(new Size(width, double.PositiveInfinity));
        var bHeight = b.DesiredSize.Height;
        // Stacked at the right edge, it is as wide as the wider of the two; stacked at the left it takes the line.
        var stackedWidth = trailing ? Math.Min(width, Math.Max(a.DesiredSize.Width, b.DesiredSize.Width)) : width;
        return new Size(stackedWidth, a.DesiredSize.Height + (bHeight > 0 ? stackGap + bHeight : 0));
    }

    protected override Size ArrangeOverride(Size final)
    {
        var (a, b) = (Children[0], Children[1]);
        if (!stacked)
        {
            a.Arrange(new Rect(0, (final.Height - a.DesiredSize.Height) / 2, a.DesiredSize.Width, a.DesiredSize.Height));
            b.Arrange(new Rect(final.Width - b.DesiredSize.Width, (final.Height - b.DesiredSize.Height) / 2, b.DesiredSize.Width, b.DesiredSize.Height));
        }
        else
        {
            if (trailing)
            {
                a.Arrange(new Rect(Math.Max(0, final.Width - a.DesiredSize.Width), 0, Math.Min(final.Width, a.DesiredSize.Width), a.DesiredSize.Height));
                b.Arrange(new Rect(Math.Max(0, final.Width - b.DesiredSize.Width), a.DesiredSize.Height + stackGap, Math.Min(final.Width, b.DesiredSize.Width), b.DesiredSize.Height));
            }
            else
            {
                a.Arrange(new Rect(0, 0, final.Width, a.DesiredSize.Height));
                b.Arrange(new Rect(0, a.DesiredSize.Height + stackGap, Math.Min(final.Width, b.DesiredSize.Width), b.DesiredSize.Height));
            }
        }
        return final;
    }
}

/// Whose the speech models are, as their licences ask us to say. Plain text: the app links to no outside site.
public static class SpeechCredits
{
    public static readonly IReadOnlyList<(string Name, string Text)> All =
    [
        ("Speech recognition: Parakeet", "From NVIDIA. Parakeet TDT is licensed CC BY 4.0; Parakeet Realtime EOU is licensed by NVIDIA Corporation under the NVIDIA Open Model License. Both are converted to run on this computer."),
        ("The interviewer's voice: Pocket TTS", "From Kyutai, licensed CC BY 4.0, converted to run on this computer. Its built-in voices come from the VCTK corpus (University of Edinburgh, CC BY 4.0), Alba MacKenna's recordings (CC BY 4.0) and LibriVox readers (CC0)."),
        ("Voice activity: Silero VAD", "Copyright (c) 2020-present Silero Team, MIT licence."),
        ("End of turn: Smart Turn", "Copyright (c) 2024-2025 Daily, BSD 2-Clause licence."),
    ];
}

/// What is said about a catalogue model, and where: enough to choose in Models, the fine print in Advanced.
public static class ModelSpecs
{
    /// Under the model in Models: its prices in and out, and a free tier if it has one.
    public static List<string> Front(CatalogModel model) => [PriceText.Long(model.Pricing), .. (model.FreeTier == true ? new[] { "Free tier" } : Array.Empty<string>())];

    /// In Advanced, as sentences: the cached price, any price quirk, and how it reasons.
    public static string Fineprint(CatalogModel model) =>
        string.Join(" ", new[] { PriceText.Cached(model.Pricing), model.PriceNote, model.Reasoning.Summary }.OfType<string>());
}

/// The first role on a provider says what the provider is missing, so five cards don't repeat it.
public static class ModelNotices
{
    public static bool IsShown(ModelRole role, ModelSettings models) =>
        Enum.GetValues<ModelRole>().First(r => models[r].Provider == models[role].Provider) == role;
}

/// The right of a role's facts: what stops its model being used, "No Gemini key yet" with a way to the Keys pane or "No address for Custom server yet"
/// with a way to Advanced, or else a way to check the model.
public sealed partial class ModelReadiness : UserControl
{
    public ModelReadiness(AppModel app, ModelRole role)
    {
        var provider = app.Settings.Models[role].Provider;
        var isFirstOnProvider = ModelNotices.IsShown(role, app.Settings.Models);
        IsTabStop = false;
        if (provider.UsesConfiguredServer && app.Settings.Provider.BaseURL(provider) is null)
        {
            if (isFirstOnProvider) Content = Line(app, $"No address for {provider.DisplayName} yet.", "Add it in Advanced", SettingsPane.Advanced);
        }
        else if (provider.RequiresKey && provider.KeyAccount is { } account && app.KeyController(account).Status is APIKeyController.StatusType.Missing)
        {
            if (isFirstOnProvider) Content = Line(app, $"No {account.DisplayName} yet.", "Add it in Keys", SettingsPane.Keys);
        }
        else Content = new ModelAvailabilityLine(app, role);
    }

    private static FrameworkElement Line(AppModel app, string text, string link, SettingsPane pane)
    {
        var words = Ui.Text(text, 12, Palette.Label);
        words.VerticalAlignment = VerticalAlignment.Center;
        var dot = StatusDot.Make(Palette.Warning, 6);
        dot.VerticalAlignment = VerticalAlignment.Center;
        return Ui.Row(6, dot, words, new TextLink(link, () => app.ShowSettings(pane)));
    }
}

/// "RECOMMENDED": a small accent pill beside a name.
public sealed partial class RecommendedBadge : UserControl
{
    public RecommendedBadge()
    {
        var words = Ui.Text("Recommended", 10, Palette.AccentText, FontWeights.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border { Height = 18, Padding = new Thickness(7, 0, 7, 0), CornerRadius = new CornerRadius(9), Background = Palette.AccentTint, Child = words, VerticalAlignment = VerticalAlignment.Center };
        IsTabStop = false;
    }
}

/// The recommended pick for this role on this provider, while another is chosen, and a button to take it.
public sealed partial class RecommendationLine : UserControl
{
    public RecommendationLine(AppModel app, ModelRole role, ModelRecommendation recommendation, Action rebuild)
    {
        var pick = recommendation.Choice;
        // The talker's level is fixed on models with named levels: no effort to recommend.
        var offersEffort = ModelCatalog.EffortSettingFor(role, pick.Provider, pick.Model).Levels.Count > 0;
        var effort = offersEffort ? $", {EffortText.Title(RawEnum.Of(pick.Effort)).ToLowerInvariant()} {EffortText.Noun(pick.Provider)}" : "";
        var title = Ui.Text($"Recommended on {pick.Provider.DisplayName}: {TalkerCaption.ModelName(pick)}{effort}", 12, Palette.Label, FontWeights.SemiBold);
        title.TextWrapping = TextWrapping.Wrap;
        var bulb = Ui.Image("lightbulb", 11.5, Palette.Label2);
        var use = new OpenGrindButton(OpenGrindButton.Words("Use", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        use.Click += (_, _) => { app.UpdateSettings(p => p.Models.Choose(pick, role)); rebuild(); };
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(title, 1);
        Grid.SetColumn(use, 2);
        use.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(bulb);
        row.Children.Add(title);
        row.Children.Add(use);
        Content = row;
        IsTabStop = false;
    }
}

// MARK: - Words

/// Reasoning levels in the providers' words.
public static class EffortText
{
    /// What the provider calls the setting.
    public static string Term(ModelProvider provider) => provider switch
    {
        ModelProvider.Anthropic => "Effort",
        ModelProvider.Gemini => "Thinking level",
        ModelProvider.OpenAI or ModelProvider.OpenRouter or ModelProvider.Groq => "Reasoning effort",
        _ => "Effort",
    };

    /// The setting as a noun after a level: "medium effort", "high thinking".
    public static string Noun(ModelProvider provider) => provider switch
    {
        ModelProvider.Gemini => "thinking",
        ModelProvider.OpenAI or ModelProvider.OpenRouter or ModelProvider.Groq => "reasoning",
        _ => "effort",
    };

    public static string Title(string wireValue) => wireValue switch
    {
        "none" => "Off",
        "minimal" => "Minimal",
        "low" => "Low",
        "medium" => "Medium",
        "high" => "High",
        "xhigh" => "Extra high",
        "max" => "Max",
        _ => wireValue.Length == 0 ? wireValue : char.ToUpperInvariant(wireValue[0]) + wireValue[1..],
    };

    /// What choosing it means, in a few words.
    public static string Subtitle(string wireValue) => wireValue switch
    {
        "none" => "Fastest first word; no reasoning",
        "minimal" => "Barely thinks; as fast as it goes",
        "low" => "Quick, with a little reasoning",
        "medium" => "Balanced speed and care",
        "high" => "Slower, more careful",
        "xhigh" => "Much slower; for the hardest work",
        "max" => "Slowest; as careful as it gets",
        _ => "",
    };

    /// Whether the provider's own word is worth showing beside the title ("xhigh", "none").
    public static bool Differs(string wireValue, bool isOff)
    {
        var shown = isOff ? "off" : Title(wireValue).ToLowerInvariant();
        return shown != wireValue;
    }
}

/// "$0.75 in · $3.75 out per 1M tokens".
public static class PriceText
{
    public static string Long(ModelPricing? pricing) =>
        pricing is null ? "No price known" : $"{Usd(pricing.InputPerMTok)} in · {Usd(pricing.OutputPerMTok)} out per 1M tokens";

    /// "$0.075 cached per 1M tokens."; null with no price.
    public static string? Cached(ModelPricing? pricing) =>
        pricing is null ? null : $"{Usd(pricing.InputPerMTok * pricing.CacheReadMultiplier)} cached per 1M tokens.";

    public static string Short(ModelPricing? pricing) =>
        pricing is null ? "no price" : $"{Usd(pricing.InputPerMTok)} / {Usd(pricing.OutputPerMTok)} per 1M";

    /// At least two decimals, at most three: $2.00, $0.10, $0.075.
    public static string Usd(double value)
    {
        var text = value.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
        if (text.EndsWith('0')) text = text[..^1];
        return "$" + text;
    }
}

// MARK: - Servers' models

/// The models each server you run says it has, fetched when its model list opens (or Refresh is chosen) and kept while the pane is open, so the list
/// shows the last answer while it asks again.
public sealed class ServerModelsStore
{
    public abstract record StateType
    {
        private StateType() { }
        public sealed record Unknown : StateType;
        /// Asking; the previous answer's models, if there was one.
        public sealed record Loading(List<ServedModel>? Previous) : StateType;
        public sealed record Loaded(List<ServedModel> Models) : StateType;
        public sealed record Unreachable(string Why) : StateType;
        public sealed record Failed(string Why) : StateType;
    }

    private readonly Dictionary<ModelProvider, StateType> states = [];
    private readonly Dictionary<ModelProvider, CancellationTokenSource> tasks = [];
    private readonly ServerModelLister lister;
    /// The answer for a provider changed.
    public event Action? Changed;

    public ServerModelsStore(ServerModelLister? lister = null)
    {
        this.lister = lister ?? new ServerModelLister();
    }

    public StateType State(ModelProvider provider) => states.GetValueOrDefault(provider) ?? new StateType.Unknown();

    public List<ServedModel>? Models(ModelProvider provider) => State(provider) switch
    {
        StateType.Loaded loaded => loaded.Models,
        StateType.Loading { Previous: { } previous } => previous,
        _ => null,
    };

    public bool IsLoading(ModelProvider provider) => State(provider) is StateType.Loading;

    /// Asks the server at its configured address: one `GET`, nothing started.
    public void Refresh(ModelProvider provider, AppModel app)
    {
        if (app.Settings.Provider.BaseURL(provider) is not { } url)
        {
            states[provider] = new StateType.Failed("Its address isn't an http(s) URL; set it in Settings, under Advanced.");
            Changed?.Invoke();
            return;
        }
        // The custom server's key is optional; Ollama and LM Studio take none.
        string? key = null;
        if (provider == ModelProvider.Custom) { try { key = app.Keys.Key(APIKeyAccount.Custom); } catch { } }
        if (tasks.TryGetValue(provider, out var running)) running.Cancel();
        var source = new CancellationTokenSource();
        tasks[provider] = source;
        states[provider] = new StateType.Loading(Models(provider));
        Changed?.Invoke();
        _ = Ask(provider, url, key, source);
    }

    private async Task Ask(ModelProvider provider, Uri url, string? key, CancellationTokenSource source)
    {
        var answer = await lister.List(provider, url, key);
        if (source.IsCancellationRequested) return;
        states[provider] = answer switch
        {
            ServedModels.Models models => new StateType.Loaded(models.Value),
            ServedModels.Unreachable unreachable => new StateType.Unreachable(unreachable.Detail),
            ServedModels.Failed failed => new StateType.Failed(failed.Detail),
            _ => new StateType.Failed("No answer."),
        };
        Changed?.Invoke();
    }
}
