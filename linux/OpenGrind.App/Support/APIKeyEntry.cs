using System.ComponentModel;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Inline API key paste + save + verify control used in onboarding and start sheets.
public sealed class APIKeyEntry : UserControl
{
    private readonly APIKeyController controller;
    private readonly SecretField field;
    private readonly OpenGrindButton save;
    private readonly StackPanel line = new() { Orientation = Orientation.Horizontal, Spacing = 6 };
    private readonly Action? onSaved;

    public APIKeyEntry(APIKeyController controller, string? prompt = null, Action? onSaved = null)
    {
        this.controller = controller;
        this.onSaved = onSaved;
        var placeholder = prompt ?? $"Paste your {controller.Account.DisplayName}";
        field = new SecretField(placeholder, placeholder);
        field.Text = controller.Draft;
        save = new OpenGrindButton(OpenGrindButton.Words("Save"), OpenGrindButton.Kind.Secondary);
        field.Box.TextChanged += (_, _) => { controller.Draft = field.Text; Sync(); };
        field.Submitted += Save;
        save.Click += (_, _) => Save();
        AutomationProperties.SetName(field, controller.Account.DisplayName);

        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(save, 1);
        row.Children.Add(field);
        row.Children.Add(save);

        Content = Ui.Column(8, row, line);
        Focusable = false;
        if (controller.Status is APIKeyController.StatusType.Unknown) controller.Refresh();
        Sync();
        controller.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => controller.PropertyChanged -= Changed;
    }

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
        if (controller.Draft.Length == 0 && field.Text.Length > 0) field.Text = "";
        Sync();
    }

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
        if (busy) line.Children.Add(Ui.Spinner(12, 1.5));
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
        if (status.Detail is not null) line.Help(status.Detail);
    }
}
