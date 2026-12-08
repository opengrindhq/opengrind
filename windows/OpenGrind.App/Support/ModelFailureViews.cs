using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A failed model call as a card: what failed, why, and what to do, with the person's ways out (Retry, Switch model, and whatever the screen adds)
/// and the server's own words behind "Details". Used by the paused room, the report and History.
///
/// Nothing here switches model by itself: the app never does. The card says what failed and offers the choice.
public sealed partial class ModelFailureCard : UserControl
{
    private readonly TextBlock chevron;
    private readonly FrameworkElement details;
    private readonly RotateTransform turn = new();
    private bool showsDetails;

    /// `context` is "Step 2 of 3: repairing…" or similar, above the reason. `switcher` is the role's model switcher, placed beside Retry; null
    /// hides it. `plan` is the plan as last seen, for the date a used-up month resets. `extra` are the screen's own buttons.
    public ModelFailureCard(
        ModelFailure failure, OpenGrindSettings settings, string? context, bool isRetrying, Action? retry, ModelSwitchDropdown? switcher,
        string? problem, PlanState? plan, IEnumerable<UIElement>? extra = null)
    {
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var text = new ModelFailureText(failure, settings.Provider, plan);

        var words = Ui.Column(6);
        if (context is not null) words.Children.Add(new SectionLabel(context));
        words.Children.Add(ReportText.Display(text.Title, 19, Palette.Label, selectable: true));
        words.Children.Add(ReportText.Wrapped(text.Reason, 13.5, Palette.Label, selectable: true));
        words.Children.Add(ReportText.Wrapped(text.Advice, 13, Palette.Label2, selectable: true));
        var head = new Grid { ColumnSpacing = 14 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var glyph = new ModelFailureGlyph(failure.Kind, 38, text.Symbol) { VerticalAlignment = VerticalAlignment.Top };
        head.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        head.Children.Add(words);

        var column = Ui.Column(14, head);
        var actions = Ui.Row(8);
        if (retry is not null && text.OffersRetry)
        {
            // Retry leads only when a moment fixes it; otherwise the failure's own fix beside it does.
            var kind = text.RetryLeads && !text.IsCalm ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
            var label = Ui.Row(7);
            if (isRetrying) label.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 12, Height = 12, VerticalAlignment = VerticalAlignment.Center });
            label.Children.Add(OpenGrindButton.Words(isRetrying ? "Retrying…" : text.RetryTitle ?? "Retry", kind, OpenGrindButton.Size.Medium));
            var button = new OpenGrindButton(label, kind, OpenGrindButton.Size.Medium) { IsEnabled = !isRetrying };
            button.Click += (_, _) => retry();
            actions.Children.Add(button);
        }
        if (switcher is not null) actions.Children.Add(switcher);
        foreach (var element in extra ?? []) actions.Children.Add(element);
        // Under the glyph's column: the words' own left edge.
        actions.Margin = new Thickness(52, 0, 0, 0);
        column.Children.Add(actions);
        if (problem is not null)
        {
            var warn = Ui.Row(6, Ui.Image("exclamationmark.circle", 12, Palette.Negative), ReportText.Wrapped(problem, 12, Palette.Negative, selectable: true));
            warn.Margin = new Thickness(52, 0, 0, 0);
            column.Children.Add(warn);
        }

        // Details: the server's own words, behind a quiet disclosure.
        chevron = Ui.Image("chevron.right", 9, Palette.Label3);
        chevron.FontWeight = FontWeights.Bold;
        chevron.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
        chevron.RenderTransform = turn;
        var show = new PlainButton
        {
            Content = Ui.Row(5, chevron, Ui.Text("Details", 12, Palette.Label3, FontWeights.Medium)), HorizontalAlignment = HorizontalAlignment.Left,
            HorizontalContentAlignment = HorizontalAlignment.Left,
        };
        AutomationProperties.SetName(show, "Show details");
        var mono = Ui.Column(3, ReportText.Wrapped($"{failure.ProviderName} · {failure.Model}", 11, Palette.Label2, selectable: true, mono: true),
            ReportText.Wrapped(failure.Detail, 11, Palette.Label2, selectable: true, mono: true));
        details = new Border
        {
            Padding = new Thickness(10), CornerRadius = new CornerRadius(8), Background = Palette.Sunken, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = mono, Visibility = Visibility.Collapsed,
        };
        show.Click += (_, _) =>
        {
            showsDetails = !showsDetails;
            turn.Angle = showsDetails ? 90 : 0;
            details.Visibility = showsDetails ? Visibility.Visible : Visibility.Collapsed;
            AutomationProperties.SetName(show, showsDetails ? "Hide details" : "Show details");
        };
        var disclosure = Ui.Column(6, show, details);
        disclosure.Margin = new Thickness(52, 0, 0, 0);
        column.Children.Add(disclosure);
        column.Padding = new Thickness(20);
        Content = column;
    }
}

/// The kind's symbol in a soft ring of the warning tint: the card's one spot of colour.
public sealed partial class ModelFailureGlyph : UserControl
{
    /// `symbol` is the cause's own symbol, when it says more than the kind's (a clock for the daily limit).
    public ModelFailureGlyph(ModelFailureKind kind, double size = 38, string? symbol = null)
    {
        var ring = new Ellipse { Width = size, Height = size, Fill = Palette.WarningFill, Stroke = Palette.Faded(Palette.Warning, 0.35), StrokeThickness = 1 };
        var image = Ui.Image(symbol ?? SymbolFor(kind), size * 0.42, Palette.Warning);
        image.FontWeight = FontWeights.SemiBold;
        var layers = new Grid { Width = size, Height = size };
        layers.Children.Add(ring);
        layers.Children.Add(image);
        Content = layers;
        Width = size;
        Height = size;
        IsTabStop = false;
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }

    public static string SymbolFor(ModelFailureKind kind) => kind switch
    {
        ModelFailureKind.Temporary => "clock.arrow.circlepath",
        ModelFailureKind.OutOfCredit => "creditcard",
        ModelFailureKind.ModelUnavailable => "questionmark.square.dashed",
        ModelFailureKind.KeyRejected => "key",
        ModelFailureKind.TooLarge => "arrow.up.left.and.arrow.down.right",
        ModelFailureKind.Blocked => "hand.raised",
        ModelFailureKind.LocalServerDown => "server.rack",
        _ => "exclamationmark.triangle",
    };
}

/// "Switch model ⌄": a role's models from every provider this PC can reach (a key saved, or a server you run), grouped by provider, the one in
/// use ticked. Choosing one saves it as the role's model in Settings and hands it to `onChoose`, which puts it to work.
public sealed partial class ModelSwitchDropdown : UserControl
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
        IsTabStop = false;
        var face = Ui.Row(6, Ui.Image("arrow.left.arrow.right", 11, Palette.Label), Ui.Text(title, 12.5, Palette.Label, FontWeights.SemiBold));
        face.VerticalAlignment = VerticalAlignment.Center;
        dropdown = new Dropdown($"{role.DisplayName} model", Items, $"{RawEnum.Of(current.Provider)}/{current.Model}", Choose, RefreshServers, listWidth: 380, face: face);
        servers.Changed += dropdown.Refresh;
        Content = dropdown;
        Loaded += (_, _) => RefreshKeys();
    }

    /// Providers worth offering: a key saved, or a server you run (its list is asked for as the list opens).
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
        /// The pane that holds the key a failure asks you to fix; null when the fix isn't a key.
        public static SettingsPane? HoldingKey(ModelFailure failure) => failure.Kind switch
        {
            // A plan failure is never fixed in Keys: it has its own fix (`PlanFailureFix`).
            ModelFailureKind.KeyRejected or ModelFailureKind.OutOfCredit =>
                ModelFailureText.IsPlan(failure) ? null : ModelFailureText.ProviderOf(failure) == ModelProvider.Custom ? SettingsPane.Advanced : SettingsPane.Keys,
            _ => null,
        };
    }
}

/// "Open Keys" on a room's failure. A room covers Settings, and Switch model offers only providers with a saved key, so with one key this is the
/// only way to fix it. The pane opens over the room, which stays as it was. A key that changed there is put to work as the pane closes. Where the
/// interview would carry on behind it, `covers` tells the room it is covered. Empty when the failure isn't a key's.
public sealed partial class OpenKeyPaneButton : UserControl
{
    private readonly AppModel app;
    private readonly ModelFailure failure;
    private readonly Action<bool> covers;
    private readonly Action<ModelProvider> keyChanged;
    private bool isOpen;

    public OpenKeyPaneButton(AppModel app, ModelFailure failure, OpenGrindButton.Kind kind, OpenGrindButton.Size size, Action<bool>? covers, Action<ModelProvider> keyChanged)
    {
        this.app = app;
        this.failure = failure;
        this.covers = covers ?? (_ => { });
        this.keyChanged = keyChanged;
        IsTabStop = false;
        if (SettingsPane.HoldingKey(failure) is not { } pane) return;
        var button = new OpenGrindButton(OpenGrindButton.Words($"Open {pane.Title}", kind, size), kind, size);
        button.Click += async (_, _) => await Open(pane);
        Content = button;
        // The banner can go while the pane is up, when the analysis recovers: the room mustn't stay covered.
        Unloaded += (_, _) => { if (isOpen) this.covers(false); };
    }

    /// Whether the failure has a pane to open: the button is drawn only then.
    public bool Shows => Content is not null;

    private ModelProvider? Provider => ModelFailureText.ProviderOf(failure);

    private string KeyNow => Provider?.KeyAccount is { } account ? app.KeyController(account).Summary : "";

    private async Task Open(SettingsPane pane)
    {
        if (isOpen || XamlRoot is null) return;
        var keyWhenOpened = KeyNow;
        isOpen = true;
        covers(true);
        var dialog = new SheetDialog(XamlRoot);
        dialog.Present(new KeyPaneSheet(app, pane, dialog.Hide));
        await dialog.ShowAsync();
        isOpen = false;
        covers(false);
        if (KeyNow != keyWhenOpened && Provider is { } provider) keyChanged(provider);
    }

    /// The pane as Settings draws it, and Done.
    private sealed partial class KeyPaneSheet : Grid, ISheetView
    {
        private readonly Action close;

        public KeyPaneSheet(AppModel app, SettingsPane pane, Action close)
        {
            this.close = close;
            Width = 720;
            Height = 600;
            Background = Palette.Panel;
            RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Children.Add(new SettingsPaneView(app, pane));
            var line = Hairline.Make();
            SetRow(line, 1);
            Children.Add(line);
            var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
            {
                HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(14),
            };
            done.Click += (_, _) => close();
            SetRow(done, 2);
            Children.Add(done);
        }

        public void Cancel() => close();
        public void Confirm() { }
        public void Opened() { }
    }
}

/// A slim note over the editor: the background analysis stopped, why, and Retry and Switch model. The interview carries on under it.
public sealed partial class ModelFailureBanner : UserControl
{
    /// `options`: on a plan session, the plan's one fix in place of the switcher and Keys.
    public ModelFailureBanner(ModelFailure failure, OpenGrindSettings settings, bool isRetrying, Action retry, ModelSwitchDropdown? switcher, OpenKeyPaneButton? keys,
        IEnumerable<UIElement>? options, PlanState? plan, Action dismiss)
    {
        IsTabStop = false;
        var text = new ModelFailureText(failure, settings.Provider, plan);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var glyph = new ModelFailureGlyph(failure.Kind, 26, text.Symbol) { VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(glyph);
        var title = Ui.Text($"{text.Title}; the interview goes on", 12.5, Palette.Label, FontWeights.SemiBold);
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        var reason = Ui.Text(text.Reason, 12, Palette.Label2);
        reason.TextWrapping = TextWrapping.Wrap;
        reason.MaxLines = 2;
        reason.TextTrimming = TextTrimming.CharacterEllipsis;
        var words = Ui.Column(2, title, reason);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.Help(failure.Detail);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        var actions = Ui.Row(8);
        actions.VerticalAlignment = VerticalAlignment.Center;
        actions.Margin = new Thickness(8, 0, 0, 0);
        if (text.OffersRetry)
        {
            var again = new OpenGrindButton(OpenGrindButton.Words(isRetrying ? "Retrying…" : text.RetryTitle ?? "Retry", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { IsEnabled = !isRetrying };
            again.Click += (_, _) => retry();
            actions.Children.Add(again);
        }
        if (switcher is not null) actions.Children.Add(switcher);
        if (keys is { Shows: true }) actions.Children.Add(keys);
        foreach (var option in options ?? []) actions.Children.Add(option);
        var hide = new PlainButton { Content = Ui.Image("xmark", 10.5, Palette.Label3), Width = 22, Height = 22, VerticalAlignment = VerticalAlignment.Center };
        hide.Click += (_, _) => dismiss();
        hide.Help("Hide; the analysis stays off until you retry");
        AutomationProperties.SetName(hide, "Hide");
        actions.Children.Add(hide);
        Grid.SetColumn(actions, 2);
        row.Children.Add(actions);
        var face = new Border
        {
            Padding = new Thickness(14, 10, 14, 10), CornerRadius = new CornerRadius(12), Background = Palette.Raised,
            BorderBrush = Palette.Faded(Palette.Warning, 0.35), BorderThickness = new Thickness(1), Child = row,
        };
        // The banner's drop: a soft shadow under the rounded face.
        var host = new Grid();
        var shape = new Rectangle { RadiusX = 12, RadiusY = 12, Fill = Palette.Raised };
        var shadow = new Grid { IsHitTestVisible = false };
        shadow.Children.Add(host);
        shadow.Children.Add(shape);
        Motion.Shadow(host, shape, () => Palette.DropShadow.Color, 28, 5);
        var layers = new Grid();
        layers.Children.Add(shadow);
        layers.Children.Add(face);
        Content = layers;
    }
}
