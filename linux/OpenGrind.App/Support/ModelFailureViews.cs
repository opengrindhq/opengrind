using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A failed model call as a card: what failed, why, and what to do, with the person's ways out (Retry, Switch model, and whatever the screen adds)
/// and the server's own words behind "Details". Used by the paused room, the report and History.
///
/// Nothing here switches model by itself: the app never does. The card says what failed and offers the choice.
public sealed class ModelFailureCard : UserControl
{
    private readonly TextBlock chevron;
    private readonly Control details;
    private readonly RotateTransform turn = new();
    private bool showsDetails;

    public ModelFailureCard(
        ModelFailure failure, OpenGrindSettings settings, string? context, bool isRetrying, Action? retry, ModelSwitchDropdown? switcher,
        string? problem, PlanState? plan, IEnumerable<Control>? extra = null)
    {
        Focusable = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var text = new ModelFailureText(failure, settings.Provider, plan);

        var words = Ui.Column(6);
        if (context is not null) words.Children.Add(new SectionLabel(context));
        words.Children.Add(ReportText.Display(text.Title, 19, Palette.Label, selectable: true));
        words.Children.Add(ReportText.Wrapped(text.Reason, 13.5, Palette.Label, selectable: true));
        words.Children.Add(ReportText.Wrapped(text.Advice, 13, Palette.Label2, selectable: true));
        var head = new Grid { ColumnSpacing = 14 };
        head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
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
            if (isRetrying) label.Children.Add(Ui.Spinner(12));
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
        chevron.FontWeight = FontWeight.Bold;
        chevron.RenderTransformOrigin = RelativePoint.Center;
        chevron.RenderTransform = turn;
        var show = new PlainButton
        {
            Content = Ui.Row(5, chevron, Ui.Text("Details", 12, Palette.Label3, FontWeight.Medium)),
            HorizontalAlignment = HorizontalAlignment.Left,
            HorizontalContentAlignment = HorizontalAlignment.Left,
        };
        AutomationProperties.SetName(show, "Show details");
        var mono = Ui.Column(3,
            ReportText.Wrapped($"{failure.ProviderName} · {failure.Model}", 11, Palette.Label2, selectable: true, mono: true),
            ReportText.Wrapped(failure.Detail, 11, Palette.Label2, selectable: true, mono: true));
        details = new Border
        {
            Padding = new Thickness(10),
            CornerRadius = new CornerRadius(8),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = mono,
            IsVisible = false,
        };
        show.Click += (_, _) =>
        {
            showsDetails = !showsDetails;
            turn.Angle = showsDetails ? 90 : 0;
            details.IsVisible = showsDetails;
            AutomationProperties.SetName(show, showsDetails ? "Hide details" : "Show details");
        };
        var disclosure = Ui.Column(6, show, details);
        disclosure.Margin = new Thickness(52, 0, 0, 0);
        column.Children.Add(disclosure);
        Content = new Border { Padding = new Thickness(20), Child = column };
    }
}

/// The kind's symbol in a soft ring of the warning tint: the card's one spot of colour.
public sealed class ModelFailureGlyph : UserControl
{
    public ModelFailureGlyph(ModelFailureKind kind, double size = 38, string? symbol = null)
    {
        var ring = new Ellipse { Width = size, Height = size, Fill = Palette.WarningFill, Stroke = Palette.Faded(Palette.Warning, 0.35), StrokeThickness = 1 };
        var image = Ui.Image(symbol ?? SymbolFor(kind), size * 0.42, Palette.Warning);
        image.FontWeight = FontWeight.SemiBold;
        image.HorizontalAlignment = HorizontalAlignment.Center;
        image.VerticalAlignment = VerticalAlignment.Center;
        var layers = new Grid { Width = size, Height = size };
        layers.Children.Add(ring);
        layers.Children.Add(image);
        Content = layers;
        Width = size;
        Height = size;
        Focusable = false;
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
        Content = dropdown;
        AttachedToVisualTree += (_, _) =>
        {
            servers.Changed -= dropdown.Refresh;
            servers.Changed += dropdown.Refresh;
            RefreshKeys();
        };
        DetachedFromVisualTree += (_, _) => servers.Changed -= dropdown.Refresh;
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
        /// The pane that holds the key a failure asks you to fix; null when the fix isn't a key.
        public static SettingsPane? HoldingKey(ModelFailure failure) => failure.Kind switch
        {
            ModelFailureKind.KeyRejected or ModelFailureKind.OutOfCredit =>
                ModelFailureText.IsPlan(failure) ? null : ModelFailureText.ProviderOf(failure) == ModelProvider.Custom ? SettingsPane.Advanced : SettingsPane.Keys,
            _ => null,
        };
    }
}

/// "Open Keys" on a room's failure: opens the relevant Settings pane over the room, reloading the key when it changes.
public sealed class OpenKeyPaneButton : UserControl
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
        Focusable = false;
        if (SettingsPane.HoldingKey(failure) is not { } pane) return;
        var button = new OpenGrindButton(OpenGrindButton.Words($"Open {pane.Title}", kind, size), kind, size);
        button.Click += async (_, _) => await OpenAsync(pane);
        Content = button;
        // The banner can go while the pane is up, when the analysis recovers: the room mustn't stay covered.
        DetachedFromVisualTree += (_, _) =>
        {
            if (isOpen)
            {
                isOpen = false;
                this.covers(false);
            }
        };
    }

    public bool Shows => Content is not null;

    private ModelProvider? Provider => ModelFailureText.ProviderOf(failure);

    private string KeyNow => Provider?.KeyAccount is { } account ? app.KeyController(account).Summary : "";

    private async Task OpenAsync(SettingsPane pane)
    {
        if (isOpen || app.SheetHost is not { } host) return;
        var keyWhenOpened = KeyNow;
        isOpen = true;
        covers(true);
        try
        {
            var dialog = new SheetDialog(host);
            dialog.Present(new KeyPaneSheet(app, pane, dialog.Hide));
            await dialog.ShowAsync();
        }
        catch (Exception ex)
        {
            Log.Error($"Opening {pane.Title} sheet failed: {ex.Message}");
        }
        finally
        {
            if (isOpen)
            {
                isOpen = false;
                covers(false);
            }
        }
        try
        {
            if (KeyNow != keyWhenOpened && Provider is { } provider) keyChanged(provider);
        }
        catch (Exception ex)
        {
            Log.Error($"Refreshing after key change failed: {ex.Message}");
        }
    }

    /// The pane as Settings draws it, and Done.
    private sealed class KeyPaneSheet : Grid, ISheetView
    {
        private readonly Action close;

        public KeyPaneSheet(AppModel app, SettingsPane pane, Action close)
        {
            this.close = close;
            Width = 720;
            Height = 600;
            Background = Palette.Panel;
            RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
            RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Children.Add(new SettingsPaneView(app, pane));
            var line = Hairline.Make();
            SetRow(line, 1);
            Children.Add(line);
            var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(14),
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
public sealed class ModelFailureBanner : UserControl
{
    public ModelFailureBanner(ModelFailure failure, OpenGrindSettings settings, bool isRetrying, Action retry, ModelSwitchDropdown? switcher, OpenKeyPaneButton? keys,
        IEnumerable<Control>? options, PlanState? plan, Action dismiss)
    {
        Focusable = false;
        var text = new ModelFailureText(failure, settings.Provider, plan);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var glyph = new ModelFailureGlyph(failure.Kind, 26, text.Symbol) { VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(glyph);
        var title = Ui.Text($"{text.Title}; the interview goes on", 12.5, Palette.Label, FontWeight.SemiBold);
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
        Content = new Border
        {
            Padding = new Thickness(14, 10, 14, 10),
            CornerRadius = new CornerRadius(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Faded(Palette.Warning, 0.35),
            BorderThickness = new Thickness(1),
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 28, OffsetY = 5, Color = Palette.DropShadow.Color }),
            Child = row,
        };
    }
}
