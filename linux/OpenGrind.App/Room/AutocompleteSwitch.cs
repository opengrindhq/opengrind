using System.ComponentModel;
using System.Numerics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace OpenGrind.App;

/// The editor's Autocomplete switch, in the line under the code beside the cursor's line and column.
public sealed class AutocompleteSwitch : UserControl
{
    private readonly AppModel app;
    private readonly Border track = new() { Width = 26, Height = 15, CornerRadius = new CornerRadius(7.5) };
    private readonly Border knob = new() { Width = 11, Height = 11, CornerRadius = new CornerRadius(5.5), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(2, 0, 0, 0) };
    private bool isOn;

    private bool IsOn => app.Settings.Editor.Autocomplete;

    public AutocompleteSwitch(AppModel app, bool showsLabel = true)
    {
        this.app = app;
        isOn = IsOn;
        var words = Ui.Text("Autocomplete", 11, Palette.Label3, mono: true);
        words.MaxLines = 1;
        words.VerticalAlignment = VerticalAlignment.Center;
        var grid = new Grid { Width = 26, Height = 15, VerticalAlignment = VerticalAlignment.Center };
        grid.Children.Add(track);
        grid.Children.Add(knob);
        var face = showsLabel ? Ui.Row(6, words, grid) : Ui.Row(6, grid);
        var button = new PlainButton
        {
            Content = face,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        button.Click += (_, _) => Flip();
        AutomationProperties.SetName(button, "Autocomplete");
        button.Help("Suggest words from your code and the language's keywords as you type");
        Content = button;
        Focusable = false;
        Paint(animated: false);
        AttachedToVisualTree += (_, _) => { app.PropertyChanged -= AppChanged; app.PropertyChanged += AppChanged; Sync(); };
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= AppChanged;
    }

    private void Flip()
    {
        isOn = !isOn;
        Paint(animated: true);
        app.UpdateSettings(p => p.Editor.Autocomplete = isOn);
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.Settings)) Sync();
    }

    private void Sync()
    {
        if (isOn == IsOn) return;
        isOn = IsOn;
        Paint(animated: true);
    }

    private void Paint(bool animated)
    {
        track.Background = isOn ? Palette.BrandGradient : Palette.FillStrong;
        track.BorderBrush = isOn ? null : Palette.Line;
        track.BorderThickness = new Thickness(isOn ? 0 : 1);
        knob.Background = isOn ? Palette.OnAccent : Brushes.White;
        var offset = new Vector3(isOn ? 11f : 0f, 0, 0);
        if (animated) Motion.SpringTranslate(knob, offset, 0.25, 0.25); else Motion.Place(knob, offset);
        AutomationProperties.SetItemStatus(this, isOn ? "On" : "Off");
    }
}

/// The slim line under the code: "Saved", cursor Ln/Col, and the Autocomplete switch.
public sealed class EditorStatus : UserControl
{
    private readonly TextBlock savedWords = Ui.Text("Saved", 11, Palette.Label3);
    private readonly StackPanel saved;
    private readonly TextBlock cursorText = Ui.Text("", 11, Palette.Label3, mono: true);

    public EditorStatus(AppModel app, (int Line, int Column)? cursor, bool? saved = null)
    {
        var tick = Ui.Image("checkmark", 9.5, Palette.Label3);
        tick.VerticalAlignment = VerticalAlignment.Center;
        savedWords.VerticalAlignment = VerticalAlignment.Center;
        this.saved = Ui.Row(4, tick, savedWords);
        this.saved.VerticalAlignment = VerticalAlignment.Center;
        this.saved.Help("Your code is kept as you type: it comes back when you open this question again");
        cursorText.MaxLines = 1;
        cursorText.VerticalAlignment = VerticalAlignment.Center;

        var inner = new Grid { Height = 26, ColumnSpacing = 12, Margin = new Thickness(16, 0, 14, 0) };
        inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inner.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inner.Children.Add(this.saved);
        Grid.SetColumn(cursorText, 2);
        inner.Children.Add(cursorText);
        var autocomplete = new AutocompleteSwitch(app) { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(autocomplete, 3);
        inner.Children.Add(autocomplete);

        var wrapper = new Grid();
        var rule = Hairline.Make();
        rule.VerticalAlignment = VerticalAlignment.Top;
        wrapper.Children.Add(rule);
        wrapper.Children.Add(inner);

        Content = wrapper;
        Focusable = false;
        Update(cursor, saved);
    }

    public void Update((int Line, int Column)? cursor, bool? saved = null)
    {
        cursorText.Text = cursor is { } at ? $"Ln {at.Line}, Col {at.Column}" : "";
        this.saved.IsVisible = saved == true;
    }
}
