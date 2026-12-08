using System.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Pasting one API key where a screen asks for it (the welcome sheet, the start screen): a secure field, Save, and a line under it saying where the key stands in
/// plain words. Saving stores it in the Credential Manager and checks it with one free request. A check that couldn't tell reads as a warning, not a success.
/// Settings → Keys has its own fuller row (`APIKeyField`).
public sealed partial class APIKeyEntry : UserControl
{
    private readonly APIKeyController controller;
    private readonly SecretField field;
    private readonly OpenGrindButton save;
    private readonly StackPanel line = new() { Orientation = Orientation.Horizontal, Spacing = 6 };
    /// Called once a save has left a key in place: the start sheet switches to the person's own key with it.
    private readonly Action? onSaved;

    /// `prompt`: the field's prompt; "Paste your Claude API key" by default.
    public APIKeyEntry(APIKeyController controller, string? prompt = null, Action? onSaved = null)
    {
        this.controller = controller;
        this.onSaved = onSaved;
        var placeholder = prompt ?? $"Paste your {controller.Account.DisplayName}";
        field = new SecretField(placeholder, placeholder);
        field.Text = controller.Draft;
        save = new OpenGrindButton(OpenGrindButton.Words("Save"), OpenGrindButton.Kind.Secondary);
        field.Box.PasswordChanged += (_, _) => { controller.Draft = field.Text; Sync(); };
        field.Submitted += Save;
        save.Click += (_, _) => Save();
        AutomationProperties.SetName(field, controller.Account.DisplayName);
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(save, 1);
        row.Children.Add(field);
        row.Children.Add(save);
        var column = new StackPanel { Spacing = 8 };
        column.Children.Add(row);
        column.Children.Add(line);
        Content = column;
        IsTabStop = false;
        if (controller.Status is APIKeyController.StatusType.Unknown) controller.Refresh();
        Sync();
        controller.PropertyChanged += Changed;
        Unloaded += (_, _) => controller.PropertyChanged -= Changed;
    }

    /// Return in the field.
    public void Submit() => Save();

    private bool CanSave => controller.Draft.Trim().Length > 0 && controller.Status is not APIKeyController.StatusType.Verifying;

    private void Save()
    {
        if (!CanSave) return;
        _ = SaveThen();
    }

    private async Task SaveThen()
    {
        await controller.Save();
        if (controller.HasKey) onSaved?.Invoke();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(APIKeyController.Draft)) return;
        // A saved key empties the field.
        if (controller.Draft.Length == 0 && field.Text.Length > 0) field.Text = "";
        Sync();
    }

    /// The line under the field: a mark for how it reads, the words, the system's words on hover.
    private void Sync()
    {
        save.IsEnabled = CanSave;
        line.Children.Clear();
        var status = controller.StatusLine;
        var busy = controller.Status is APIKeyController.StatusType.Verifying;
        var color = status.Tone switch
        {
            APIKeyController.StatusLineType.ToneType.Positive => Palette.Positive,
            APIKeyController.StatusLineType.ToneType.Warning => Palette.Warning,
            APIKeyController.StatusLineType.ToneType.Negative => Palette.Negative,
            _ => Palette.Label2,
        };
        if (busy) line.Children.Add(new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 12, Height = 12 });
        else
        {
            var symbol = status.Tone switch
            {
                APIKeyController.StatusLineType.ToneType.Positive => "checkmark.circle.fill",
                APIKeyController.StatusLineType.ToneType.Warning => "exclamationmark.triangle.fill",
                APIKeyController.StatusLineType.ToneType.Negative => "xmark.octagon.fill",
                _ => null,
            };
            if (symbol is not null) line.Children.Add(Ui.Image(symbol, 11.5, color));
        }
        var text = Ui.Text(status.Text, 12.5, color);
        text.TextWrapping = TextWrapping.Wrap;
        line.Children.Add(text);
        ToolTipService.SetToolTip(line, status.Detail);
    }
}
