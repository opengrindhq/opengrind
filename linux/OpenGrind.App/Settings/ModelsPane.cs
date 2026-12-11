using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings -> Models: a preset for the whole interview, then each role's provider, model and effort.
public sealed class ModelsPane : SettingsPaneBody
{
    private readonly ServerModelsStore servers = new();
    private readonly HashSet<ModelRole> typingID = [];
    private readonly List<Dropdown> modelDropdowns = [];

    public ModelsPane(AppModel app) : base(app)
    {
        servers.Changed += () => Dispatcher.UIThread.Post(() =>
        {
            foreach (var dropdown in modelDropdowns) dropdown.Refresh();
        });
    }

    public override void Attach()
    {
        Release();
        foreach (var account in Enum.GetValues<APIKeyAccount>())
        {
            var controller = App.KeyController(account);
            if (controller.Status is APIKeyController.StatusType.Unknown) controller.Refresh();
            controller.PropertyChanged += ControllerChanged;
        }
        App.PropertyChanged += AppChanged;
        if (App.UsesPlan && App.OffersPlan && App.Account is not null && !App.IsPlanBusy) _ = App.RefreshPlan();
    }

    public override void Release()
    {
        foreach (var account in Enum.GetValues<APIKeyAccount>()) App.KeyController(account).PropertyChanged -= ControllerChanged;
        App.PropertyChanged -= AppChanged;
    }

    private void ControllerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(APIKeyController.Draft)) return;
        if (Dispatcher.UIThread.CheckAccess()) Rebuild();
        else Dispatcher.UIThread.Post(Rebuild);
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(AppModel.Plan) or nameof(AppModel.Account) or nameof(AppModel.PlanFailure) or nameof(AppModel.IsPlanBusy) or nameof(AppModel.PlanBase)
            or nameof(AppModel.PlanProblem) or nameof(AppModel.PlanPageOpening))) return;
        if (Dispatcher.UIThread.CheckAccess()) Rebuild();
        else Dispatcher.UIThread.Post(Rebuild);
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        modelDropdowns.Clear();
        if (App.OffersPlan)
        {
            var track = ChoiceTrack.Make<bool>([true, false], App.UsesPlan, onPlan => { App.ChoosePlan(onPlan); Rebuild(); }, onPlan => onPlan ? "OpenGrind plan" : "My own API keys");
            var rows = new List<Control> { SettingsRows.Labeled(SettingsRows.Label("Learn and Interview run on"), track) };
            if (App.UsesPlan)
            {
                var line = Ui.Text(PlanWords.ModelsLine(App.Plan, App.Account is not null, App.IsPlanBusy), 13, Palette.Label);
                line.VerticalAlignment = VerticalAlignment.Center;
                line.TextWrapping = TextWrapping.Wrap;
                var details = new TextLink("Plan details ›", () => App.ShowSettings(SettingsPane.Account), 12.5);
                var status = new Grid { ColumnSpacing = 12 };
                status.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                status.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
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
        yield return new SettingsSection("Presets", new PresetRow(App, Rebuild));
        foreach (var role in Enum.GetValues<ModelRole>()) yield return RoleSection(role);
    }

    private SettingsSection RoleSection(ModelRole role)
    {
        var choice = App.Settings.Models[role];
        var known = ModelCatalog.Model(choice.Model, choice.Provider);
        var recommendation = ModelCatalog.Recommendation(role, choice.Provider);
        var empty = choice.Model.Trim(' ', '\t').Length == 0;
        var showsIDField = typingID.Contains(role) || empty || (!choice.Provider.UsesConfiguredServer && known is null);
        var rows = new List<Control>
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
        _ => "Answers in a Codebase room's With AI formats. Strong on request uses the thinker's model.",
    };

    private abstract record Pick
    {
        public sealed record Model(string Id) : Pick;
        public sealed record Custom : Pick;
        public sealed record Refresh : Pick;
        public sealed record Note(int Index) : Pick;
    }

    private Control ModelDropdownFor(ModelRole role)
    {
        var choice = App.Settings.Models[role];
        var provider = choice.Provider;
        var model = choice.Model.Trim(' ', '\t');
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

        Control face;
        if (ModelCatalog.Model(model, provider) is { } known) face = Ui.Text(known.Name, 12.5, Palette.Label, FontWeight.Medium);
        else if (model.Length == 0) face = Ui.Text("Choose a model", 12.5, Palette.Label3, FontWeight.Medium);
        else
        {
            var mono = Ui.Text(model, 12, Palette.Label, FontWeight.Medium, mono: true);
            mono.MaxWidth = 260;
            face = mono;
        }
        if (face is TextBlock text) { text.MaxLines = 1; text.TextTrimming = TextTrimming.CharacterEllipsis; text.VerticalAlignment = VerticalAlignment.Center; }
        var dropdown = new Dropdown($"{role.DisplayName} model", Items, selection, Choose, onOpen: () => { if (provider.UsesConfiguredServer) servers.Refresh(provider, App); },
            listWidth: provider.UsesConfiguredServer ? 400 : 460, face: face);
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
        return servers.State(provider) switch
        {
            ServerModelsStore.StateType.Loading { Previous: null } or ServerModelsStore.StateType.Unknown =>
                [Note(0, "Asking the server for its models…", address is null ? "" : $"GET {address}", "hourglass")],
            ServerModelsStore.StateType.Loading { Previous: { } previous } => ServedItems(previous, group),
            ServerModelsStore.StateType.Loaded loaded =>
                loaded.Models.Count == 0 ? [Note(1, "The server lists no models", "Pull or load one there, then refresh.", "tray")] : ServedItems(loaded.Models, group),
            ServerModelsStore.StateType.Unreachable unreachable =>
                [Note(2, "Server not reachable", $"{unreachable.Why} Start it, then refresh.", "exclamationmark.triangle", warning: true)],
            ServerModelsStore.StateType.Failed failed =>
                [Note(3, "Couldn't read the server's models", failed.Why, "exclamationmark.triangle", warning: true)],
            _ => [],
        };
    }

    private static List<DropdownItem> ServedItems(List<ServedModel> models, string group) =>
        models.Count == 0 ? [] : [.. models.Select(m => new DropdownItem(new Pick.Model(m.Id), m.Id, Group: group, Subtitle: m.Detail, TitleMono: true))];

    private Control ModelIDField(ModelRole role, bool focus)
    {
        var provider = App.Settings.Models[role].Provider;
        var field = new PromptedField("Model id", provider.UsesConfiguredServer ? "the name the server serves" : "model id") { Width = 300 };
        field.Box.Text = App.Settings.Models[role].Model;
        field.Box.FontFamily = Typefaces.Mono;
        field.Box.FontSize = 12.5;
        field.Box.TextAlignment = TextAlignment.Right;
        field.Box.TextChanged += (_, _) => App.UpdateSettings(p => p.Models[role].Model = field.Box.Text ?? "");
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Enter) return;
            e.Handled = true;
            var typed = (field.Box.Text ?? "").Trim(' ', '\t');
            App.UpdateSettings(p => p.Models.SetModel(typed, role));
            if (typed.Length > 0) { typingID.Remove(role); Rebuild(); }
        };
        if (focus) field.AttachedToVisualTree += (_, _) => field.Box.Focus();
        return field;
    }

    private Control? EffortRow(ModelRole role)
    {
        var choice = App.Settings.Models[role];
        switch (ModelCatalog.EffortSettingFor(role, choice.Provider, choice.Model))
        {
            case EffortSetting.Fixed fixedLevel:
            {
                var value = Ui.Text(fixedLevel.IsOff ? "Off" : fixedLevel.WireValue is { } wire ? EffortText.Title(wire) : "The model's own", 12.5, Palette.Label, FontWeight.Medium);
                var row = Ui.Row(6, value);
                if (fixedLevel.WireValue is { } w && EffortText.Differs(w, fixedLevel.IsOff)) row.Children.Add(Ui.Text(w, 11, Palette.Label3, mono: true));
                foreach (var child in row.Children.OfType<Control>()) child.VerticalAlignment = VerticalAlignment.Center;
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

public sealed class PresetRow : UserControl
{
    public PresetRow(AppModel app, Action? rebuild = null)
    {
        var row = new Grid { ColumnSpacing = 10, Margin = new Thickness(0, 4, 0, 4) };
        var presets = ModelCatalog.Presets;
        for (var i = 0; i < presets.Count; i++)
        {
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var tile = new PresetTile(app, presets[i], rebuild);
            Grid.SetColumn(tile, i);
            row.Children.Add(tile);
        }
        Content = row;
        Focusable = false;
    }
}

public sealed class PresetTile : PlainButton
{
    public PresetTile(AppModel app, ModelPreset preset, Action? rebuild = null)
    {
        var selected = preset.Matches(app.Settings.Models);
        var missingKeys = preset.KeyAccounts.Where(a => app.KeyController(a).Status is APIKeyController.StatusType.Missing).ToList();
        var name = Ui.Text(preset.Name, 13, Palette.Label, FontWeight.SemiBold);
        var summary = Ui.Text(preset.Summary, 11.5, Palette.Label2);
        summary.TextWrapping = TextWrapping.Wrap;
        var keyLine = Ui.Text(KeyLine(preset.KeyAccounts.Select(a => a.Provider.DisplayName).ToList(), missingKeys.Select(a => a.Provider.DisplayName).ToList()), 11, Palette.Label3);
        keyLine.TextWrapping = TextWrapping.Wrap;
        var bottom = new Grid { ColumnSpacing = 5, VerticalAlignment = VerticalAlignment.Bottom };
        bottom.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        bottom.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var dot = StatusDot.Make(missingKeys.Count == 0 ? Palette.Positive : Palette.Warning, 6);
        dot.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(keyLine, 1);
        bottom.Children.Add(dot);
        bottom.Children.Add(keyLine);

        var inner = new Grid { Margin = new Thickness(10), MinHeight = 92, RowSpacing = 6 };
        inner.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        inner.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        inner.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        inner.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Grid.SetRow(summary, 1);
        Grid.SetRow(bottom, 3);
        inner.Children.Add(name);
        inner.Children.Add(summary);
        inner.Children.Add(bottom);

        var face = new Border
        {
            Background = Palette.Panel,
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(selected ? 1.5 : 1),
            Child = inner,
            BorderBrush = selected ? Palette.AccentColor : Palette.Line2,
        };
        var halo = new Border { CornerRadius = new CornerRadius(14), Margin = new Thickness(-4), Background = selected ? Palette.AccentTint : null };
        var stack = new Grid();
        stack.Children.Add(halo);
        stack.Children.Add(face);
        Content = stack;
        VerticalAlignment = VerticalAlignment.Stretch;
        Click += (_, _) =>
        {
            app.UpdateSettings(p => preset.Apply(p.Models));
            rebuild?.Invoke();
        };
        AutomationProperties.SetName(this, preset.Name);
        this.Help(selected ? "In use" : $"Use {preset.Name} for every role");
        Hover.Track(this, (hovering, _) => { if (!selected) face.BorderBrush = hovering ? Palette.Glyph3 : Palette.Line2; });
    }

    public static string KeyLine(List<string> providers, List<string> missing)
    {
        if (missing.Count == 1) return $"Needs {missing[0]} key";
        if (missing.Count > 0) return "Needs both keys";
        return providers.Count == 1 ? $"{providers[0]} key ready" : "Both keys ready";
    }
}

// MARK: - The provider list

public sealed class ProviderDropdown : UserControl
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
                    Detail = app.Settings.Provider.BaseURL(provider) is { } url ? ServerModelLister.HostAndPort(url) : "no address",
                    DetailMono = true,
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
        Focusable = false;
    }

    private static (string Text, DropdownTone Tone)? KeyStatus(AppModel app, APIKeyAccount account) => app.KeyController(account).Status switch
    {
        APIKeyController.StatusType.Present or APIKeyController.StatusType.Valid or APIKeyController.StatusType.Inconclusive or APIKeyController.StatusType.Verifying => ("Key saved", DropdownTone.Positive),
        APIKeyController.StatusType.Missing => ("No key", DropdownTone.Warning),
        APIKeyController.StatusType.Rejected => ("Key rejected", DropdownTone.Negative),
        APIKeyController.StatusType.Failed => ("Keyring error", DropdownTone.Negative),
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

public sealed class ModelFacts : UserControl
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
            ((Control)price.Children[0]).VerticalAlignment = VerticalAlignment.Center;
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
        Focusable = false;
    }

    private static TextBlock Note(string text)
    {
        var note = Ui.Text(text, 11.5, Palette.Label2);
        note.TextWrapping = TextWrapping.Wrap;
        return note;
    }
}

/// Two things side by side when they fit whole (the second at the right), one above the other when they don't.
public sealed class SideBySideOrStacked : Panel
{
    private readonly double gap, stackGap;
    private readonly bool trailing;
    private bool stacked;

    public SideBySideOrStacked(Control first, Control second, double gap, double stackGap, bool trailing = false)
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
        else if (trailing)
        {
            a.Arrange(new Rect(Math.Max(0, final.Width - a.DesiredSize.Width), 0, Math.Min(final.Width, a.DesiredSize.Width), a.DesiredSize.Height));
            b.Arrange(new Rect(Math.Max(0, final.Width - b.DesiredSize.Width), a.DesiredSize.Height + stackGap, Math.Min(final.Width, b.DesiredSize.Width), b.DesiredSize.Height));
        }
        else
        {
            a.Arrange(new Rect(0, 0, final.Width, a.DesiredSize.Height));
            b.Arrange(new Rect(0, a.DesiredSize.Height + stackGap, Math.Min(final.Width, b.DesiredSize.Width), b.DesiredSize.Height));
        }
        return final;
    }
}

/// Whose the speech models are, as their licences ask us to say.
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

public static class ModelSpecs
{
    public static List<string> Front(CatalogModel model) => [PriceText.Long(model.Pricing), .. (model.FreeTier == true ? new[] { "Free tier" } : Array.Empty<string>())];

    public static string Fineprint(CatalogModel model) =>
        string.Join(" ", new[] { PriceText.Cached(model.Pricing), model.PriceNote, model.Reasoning.Summary }.OfType<string>());
}

public static class ModelNotices
{
    public static bool IsShown(ModelRole role, ModelSettings models) =>
        Enum.GetValues<ModelRole>().First(r => models[r].Provider == models[role].Provider) == role;
}

public sealed class ModelReadiness : UserControl
{
    public ModelReadiness(AppModel app, ModelRole role)
    {
        var provider = app.Settings.Models[role].Provider;
        var isFirstOnProvider = ModelNotices.IsShown(role, app.Settings.Models);
        Focusable = false;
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

    private static Control Line(AppModel app, string text, string link, SettingsPane pane)
    {
        var words = Ui.Text(text, 12, Palette.Label);
        words.VerticalAlignment = VerticalAlignment.Center;
        var dot = StatusDot.Make(Palette.Warning, 6);
        dot.VerticalAlignment = VerticalAlignment.Center;
        return Ui.Row(6, dot, words, new TextLink(link, () => app.ShowSettings(pane)));
    }
}

public sealed class RecommendedBadge : UserControl
{
    public RecommendedBadge()
    {
        var words = Ui.Text("Recommended", 10, Palette.AccentText, FontWeight.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Height = 18,
            Padding = new Thickness(7, 0, 7, 0),
            CornerRadius = new CornerRadius(9),
            Background = Palette.AccentTint,
            Child = words,
            VerticalAlignment = VerticalAlignment.Center,
        };
        Focusable = false;
    }
}

public sealed class RecommendationLine : UserControl
{
    public RecommendationLine(AppModel app, ModelRole role, ModelRecommendation recommendation, Action rebuild)
    {
        var pick = recommendation.Choice;
        var offersEffort = ModelCatalog.EffortSettingFor(role, pick.Provider, pick.Model).Levels.Count > 0;
        var effort = offersEffort ? $", {EffortText.Title(RawEnum.Of(pick.Effort)).ToLowerInvariant()} {EffortText.Noun(pick.Provider)}" : "";
        var title = Ui.Text($"Recommended on {pick.Provider.DisplayName}: {TalkerCaption.ModelName(pick)}{effort}", 12, Palette.Label, FontWeight.SemiBold);
        title.TextWrapping = TextWrapping.Wrap;
        var bulb = Ui.Image("lightbulb", 11.5, Palette.Label2);
        var use = new OpenGrindButton(OpenGrindButton.Words("Use", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
        use.Click += (_, _) => { app.UpdateSettings(p => p.Models.Choose(pick, role)); rebuild(); };
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(title, 1);
        Grid.SetColumn(use, 2);
        use.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(bulb);
        row.Children.Add(title);
        row.Children.Add(use);
        Content = row;
        Focusable = false;
    }
}

// MARK: - Words

public static class EffortText
{
    public static string Term(ModelProvider provider) => provider switch
    {
        ModelProvider.Anthropic => "Effort",
        ModelProvider.Gemini => "Thinking level",
        ModelProvider.OpenAI or ModelProvider.OpenRouter or ModelProvider.Groq => "Reasoning effort",
        _ => "Effort",
    };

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

    public static bool Differs(string wireValue, bool isOff)
    {
        var shown = isOff ? "off" : Title(wireValue).ToLowerInvariant();
        return shown != wireValue;
    }
}

public static class PriceText
{
    public static string Long(ModelPricing? pricing) =>
        pricing is null ? "No price known" : $"{Usd(pricing.InputPerMTok)} in · {Usd(pricing.OutputPerMTok)} out per 1M tokens";

    public static string? Cached(ModelPricing? pricing) =>
        pricing is null ? null : $"{Usd(pricing.InputPerMTok * pricing.CacheReadMultiplier)} cached per 1M tokens.";

    public static string Short(ModelPricing? pricing) =>
        pricing is null ? "no price" : $"{Usd(pricing.InputPerMTok)} / {Usd(pricing.OutputPerMTok)} per 1M";

    public static string Usd(double value)
    {
        var text = value.ToString("F3", CultureInfo.InvariantCulture);
        if (text.EndsWith('0')) text = text[..^1];
        return "$" + text;
    }
}

// MARK: - Servers' models

public sealed class ServerModelsStore
{
    public abstract record StateType
    {
        private StateType() { }
        public sealed record Unknown : StateType;
        public sealed record Loading(List<ServedModel>? Previous) : StateType;
        public sealed record Loaded(List<ServedModel> Models) : StateType;
        public sealed record Unreachable(string Why) : StateType;
        public sealed record Failed(string Why) : StateType;
    }

    private readonly Dictionary<ModelProvider, StateType> states = [];
    private readonly Dictionary<ModelProvider, CancellationTokenSource> tasks = [];
    private readonly ServerModelLister lister;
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

    public void Refresh(ModelProvider provider, AppModel app)
    {
        if (app.Settings.Provider.BaseURL(provider) is not { } url)
        {
            states[provider] = new StateType.Failed("Its address isn't an http(s) URL; set it in Settings, under Advanced.");
            Changed?.Invoke();
            return;
        }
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
