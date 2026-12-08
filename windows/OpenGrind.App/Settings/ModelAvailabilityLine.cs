using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Beside a role's model in Settings → Models: whether the provider lists it for this key. Shows the answer the start check (or an earlier press) cached;
/// otherwise a button asks, because a key is only used when the person acts (`APIKeyVerifier`), and one free listing per provider covers every role on
/// it.
public sealed partial class ModelAvailabilityLine : UserControl
{
    private readonly AppModel app;
    private readonly ModelRole role;
    private readonly ModelAvailabilityChecker checker = new();
    private readonly StackPanel line = new() { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
    private ModelCheckResult? result;
    private bool isChecking;
    private string? unconfirmed;

    public ModelAvailabilityLine(AppModel app, ModelRole role)
    {
        this.app = app;
        this.role = role;
        Content = line;
        IsTabStop = false;
        Show();
        _ = ShowCached();
    }

    private RoleModel Choice => app.Settings.Models[role];

    private void Show()
    {
        line.Children.Clear();
        var choice = Choice;
        switch (result)
        {
            case ModelCheckResult.Available:
                Add(StatusDot.Make(Palette.Positive), Say($"In {choice.Provider.DisplayName}'s list for your key", Palette.Label2));
                break;
            case ModelCheckResult.Missing:
                Add(StatusDot.Make(Palette.Warning), Say(choice.Provider.UsesConfiguredServer
                    ? $"{choice.Provider.DisplayName} doesn't have it; interviews won't start with it"
                    : $"Not in {choice.Provider.DisplayName}'s list for your key; interviews won't start with it", Palette.Label));
                break;
            case ModelCheckResult.KeyRejected:
                Add(StatusDot.Make(Palette.Negative), Say($"{choice.Provider.DisplayName} rejected the key", Palette.Label));
                break;
            default:
                if (unconfirmed is { } why)
                {
                    var note = Say(why, Palette.Label3);
                    note.MaxWidth = 240;
                    note.TextAlignment = TextAlignment.Right;
                    note.TextTrimming = TextTrimming.CharacterEllipsis;
                    this.Help(why);
                    Add(note);
                }
                var label = Ui.Row(6);
                if (isChecking) label.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 12, Height = 12 });
                label.Children.Add(OpenGrindButton.Words(isChecking ? "Checking…" : "Check this model", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small));
                var button = new OpenGrindButton(label, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { IsEnabled = !isChecking && choice.Model.Trim(' ', '\t').Length > 0 };
                button.Click += async (_, _) => await Check();
                Add(button);
                break;
        }
    }

    private void Add(params UIElement[] parts)
    {
        foreach (var part in parts) line.Children.Add(part);
    }

    private static TextBlock Say(string text, Microsoft.UI.Xaml.Media.Brush color)
    {
        var block = Ui.Text(text, 12, color);
        block.VerticalAlignment = VerticalAlignment.Center;
        return block;
    }

    /// Only a key this launch has already read: a cached result exists only if it has.
    private string? Key => Choice.Provider.KeyAccount is { } account ? app.Keys.KeyIfAlreadyRead(account) : null;

    private async Task ShowCached()
    {
        unconfirmed = null;
        result = await checker.Cached(Choice, app.Settings.Provider, Key);
        Show();
    }

    private async Task Check()
    {
        isChecking = true;
        Show();
        string? key = null;
        try { key = Choice.Provider.KeyAccount is { } account ? app.Keys.Key(account) : null; } catch { }
        var answer = await checker.Check(Choice, app.Settings.Provider, key);
        isChecking = false;
        result = answer;
        if (answer is ModelCheckResult.Unknown unknown) unconfirmed = $"Couldn't tell: {unknown.Why}";
        Show();
    }
}
