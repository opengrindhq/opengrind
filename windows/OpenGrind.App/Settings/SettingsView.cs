// Ported in full, apart from what the Mac's panes draw with SwiftUI's `Form`: a pane here is a `SettingsPaneBody` that lists its sections (see SettingsStyle.cs).
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// The Settings sections.
public enum SettingsPane { Account, Appearance, Keys, Models, Voice, Interview, Editor, Languages, Advanced }

public static class SettingsPaneWords
{
    extension(SettingsPane pane)
    {
        public string Title => pane switch
        {
            SettingsPane.Account => "Account & data",
            SettingsPane.Appearance => "Appearance",
            SettingsPane.Keys => "Keys",
            SettingsPane.Models => "Models",
            SettingsPane.Voice => "Voice & turn-taking",
            SettingsPane.Interview => "Interview",
            SettingsPane.Editor => "Editor",
            SettingsPane.Languages => "Languages",
            _ => "Advanced",
        };

        public string SystemImage => pane switch
        {
            SettingsPane.Account => "person.crop.circle",
            SettingsPane.Appearance => "circle.lefthalf.filled",
            SettingsPane.Keys => "key",
            SettingsPane.Models => "cpu",
            SettingsPane.Voice => "waveform",
            SettingsPane.Interview => "person.2",
            SettingsPane.Editor => "curlybraces",
            SettingsPane.Languages => "hammer",
            _ => "slider.horizontal.3",
        };

        /// One line under the pane's title: what lives here. Account & data has none: its header says who you are.
        public string? Subtitle(bool offersPlan = false) => pane switch
        {
            SettingsPane.Account => null,
            SettingsPane.Appearance => "How OpenGrind looks. Changes apply at once, to every window and the editor.",
            SettingsPane.Keys => "Official API keys, one per provider, kept in your Windows Credential Manager.",
            SettingsPane.Models => "Whether the plan or your own keys run the models, then which provider and model plays each part.",
            SettingsPane.Voice => "How the interviewer sounds, how it hears you, and when it decides you've finished.",
            SettingsPane.Interview => "Defaults for new interviews, names, captions, and the report.",
            SettingsPane.Editor => "The shared editor's look. No autocomplete, as in a real interview.",
            SettingsPane.Languages => "The languages your code can run in on this PC.",
            _ => "Servers you run, measured speeds and the debug drawer.",
        };
    }
}

/// One pane's content: the sections it lists, drawn as OpenGrind's cards and controls (`OpenGrindFormStyle`). A pane that changes what it shows
/// (a choice that adds a row) asks for `Rebuild`; one that only changes a value keeps its controls, so a field being typed in is never replaced.
public abstract class SettingsPaneBody
{
    protected SettingsPaneBody(AppModel app) { App = app; }
    protected AppModel App { get; }
    public event Action? Rebuilt;
    /// The sections as they are now.
    public abstract IEnumerable<SettingsSection> Sections();
    protected void Rebuild() => Rebuilt?.Invoke();
    /// The pane has left the screen: let go of what it listens to.
    public virtual void Release() { }
}

/// The pane list, beside the pane.
public sealed partial class SettingsPaneList : Grid
{
    private readonly AppModel app;
    private readonly Dictionary<SettingsPane, SidebarRow> rows = [];

    public SettingsPaneList(AppModel app)
    {
        this.app = app;
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var title = Ui.Text("Settings", 20, Palette.Label, FontWeights.Bold);
        Font.Display(title, 20, FontWeights.Bold);
        title.Margin = new Thickness(20, 30, 20, 14);
        Children.Add(title);
        var list = new StackPanel { Spacing = 2, Margin = new Thickness(10, 0, 10, 0), VerticalAlignment = VerticalAlignment.Top };
        foreach (var pane in Enum.GetValues<SettingsPane>())
        {
            var row = new SidebarRow(pane.Title, pane.SystemImage, null, () => app.ShowSettings(pane), onBase: false);
            rows[pane] = row;
            list.Children.Add(row);
        }
        SetRow(list, 1);
        Children.Add(list);
        Show();
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
        KeyDown += (_, e) =>
        {
            var all = Enum.GetValues<SettingsPane>();
            var index = Array.IndexOf(all, app.SettingsPane);
            switch (e.Key)
            {
                case VirtualKey.Up: app.ShowSettings(all[Math.Max(index - 1, 0)]); e.Handled = true; break;
                case VirtualKey.Down: app.ShowSettings(all[Math.Min(index + 1, all.Length - 1)]); e.Handled = true; break;
            }
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.Place)) Show();
    }

    private void Show()
    {
        foreach (var (pane, row) in rows) row.Selected = pane == app.SettingsPane;
    }

    /// The buttons the title bar must leave alone: the pane list sits below the top row, so none.
    public IEnumerable<FrameworkElement> Interactive => rows.Values;
}

/// One pane: its title and a line about it, then its form, drawn as OpenGrind's cards and controls by `OpenGrindFormStyle` (SettingsStyle.cs).
public sealed partial class SettingsPaneView : Grid
{
    private readonly AppModel app;
    private readonly SettingsPane pane;
    private readonly SettingsPaneBody body;
    private readonly ContentPresenter form = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public SettingsPaneView(AppModel app, SettingsPane pane)
    {
        this.app = app;
        this.pane = pane;
        body = Body(app, pane);
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        // The reading column: the page's margin and a width that is comfortable to read.
        var title = new ScreenTitle(pane.Title, pane.Subtitle(app.OffersPlan))
        {
            Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 0), MaxWidth = Metrics.ReadingWidth, HorizontalAlignment = HorizontalAlignment.Left,
        };
        Children.Add(title);
        SetRow(form, 1);
        Children.Add(form);
        Fill();
        body.Rebuilt += Rebuild;
        Unloaded += (_, _) => body.Release();
        AutomationProperties.SetName(this, pane.Title);
    }

    /// The pane's body: its sections are made again each time it is asked.
    private static SettingsPaneBody Body(AppModel app, SettingsPane pane) => pane switch
    {
        SettingsPane.Account => new AccountPane(app),
        SettingsPane.Appearance => new AppearanceSettingsView(app),
        SettingsPane.Keys => new KeysPane(app),
        SettingsPane.Models => new ModelsPane(app),
        SettingsPane.Voice => new VoiceSettingsView(app),
        SettingsPane.Interview => new InterviewSettingsView(app),
        SettingsPane.Editor => new EditorSettingsView(app),
        SettingsPane.Languages => new LanguagesSettingsView(app),
        _ => new AdvancedPane(app),
    };

    private void Fill() => form.Content = OpenGrindFormStyle.Build(body.Sections());

    /// The sections again, at the place the person had scrolled to.
    private void Rebuild()
    {
        var offset = (form.Content as ScrollViewer)?.VerticalOffset ?? 0;
        Fill();
        if (offset > 0 && form.Content is ScrollViewer scroller)
        {
            scroller.Loaded += (_, _) => scroller.ChangeView(null, offset, null, disableAnimation: true);
        }
    }

    /// The pane that is open, for a place that asks (a sheet over a room).
    public SettingsPane Pane => pane;
}

/// The Settings section's page: the pane list and the pane, the edge between them draggable.
public sealed partial class SettingsScreen : UserControl
{
    public SettingsScreen(AppModel app)
    {
        var list = new SettingsPaneList(app);
        var side = new Grid();
        side.Children.Add(list);
        var rule = Hairline.Make(vertical: true);
        rule.HorizontalAlignment = HorizontalAlignment.Right;
        side.Children.Add(rule);
        var split = new ResizableSplit(SidePanelWidth.SettingsList, new SettingsPaneView(app, app.SettingsPane), side,
            () => app.Defaults.SettingsListWidth, width =>
            {
                app.Defaults.SettingsListWidth = width;
                if (!app.Options.IsTour) app.Defaults.Save();
            }, name: "the list of settings");
        Content = split;
        IsTabStop = false;
    }
}

// MARK: - Interview defaults

public sealed class InterviewSettingsView(AppModel app) : SettingsPaneBody(app)
{
    public override IEnumerable<SettingsSection> Sections()
    {
        var interview = App.Settings.Interview;
        yield return new SettingsSection("Defaults for new interviews",
        [
            SettingsRows.Labeled("Language",
                ChoiceTrack.Make(CodeLanguage.Programming, interview.Language, l => App.UpdateSettings(p => p.Interview.Language = l), l => l.DisplayName, compact: true)),
            SettingsRows.Labeled("Length",
                ChoiceTrack.Make(SetupModel.Durations, interview.DurationMinutes, d => App.UpdateSettings(p => p.Interview.DurationMinutes = d), d => $"{(int)d} min", compact: true)),
            SettingsRows.Labeled("Interviewer",
                ChoiceTrack.Make(Enum.GetValues<Strictness>(), interview.Strictness, s => App.UpdateSettings(p => p.Interview.Strictness = s), Format.Strictness, compact: true)),
            // Talk and read is help's alone; if it was the last choice there, these defaults show voice, which they'd open with.
            SettingsRows.Labeled("Mode",
                ChoiceTrack.Make(IOMode.Offered, interview.Mode.OfferedOrNearest, m => App.UpdateSettings(p => p.Interview.Mode = m), Format.Mode, compact: true)),
        ]);
        var interviewer = new PromptedField("Interviewer's name", "Interviewer's name") { Width = 220 };
        interviewer.Box.Text = interview.InterviewerName;
        interviewer.Box.TextChanged += (_, _) => App.UpdateSettings(p => p.Interview.InterviewerName = interviewer.Box.Text);
        var you = new PromptedField("Your name", "Optional") { Width = 220 };
        you.Box.Text = interview.CandidateName ?? "";
        you.Box.TextChanged += (_, _) => App.UpdateSettings(p => p.Interview.CandidateName = you.Box.Text.Trim(' ', '\t').Length == 0 ? null : you.Box.Text);
        yield return new SettingsSection("People",
        [
            SettingsRows.Labeled("Interviewer's name", interviewer),
            SettingsRows.Labeled("Your name", you),
        ]);
        yield return new SettingsSection("Interview room",
            SettingsRows.Toggle("Captions", "Show the interviewer's line as it is spoken.", App.Settings.ShowCaptions, on => App.UpdateSettings(p => p.ShowCaptions = on)));
        yield return ReportPolicySection.Make(App);
    }
}

// MARK: - Editor

public sealed class EditorSettingsView(AppModel app) : SettingsPaneBody(app)
{
    public override IEnumerable<SettingsSection> Sections()
    {
        var editor = App.Settings.Editor;
        var size = Ui.Text($"{editor.ClampedFontSize} pt", 13, Palette.Label2);
        size.VerticalAlignment = VerticalAlignment.Center;
        // Its own style and ideal width: a stepper leaves the value beside it.
        var stepper = new Stepper(editor.FontSize, EditorSettings.FontSizeRange.LowerBound, EditorSettings.FontSizeRange.UpperBound, value =>
        {
            App.UpdateSettings(p => p.Editor.FontSize = value);
            size.Text = $"{App.Settings.Editor.ClampedFontSize} pt";
        }, "Font size");
        var indent = MenuPicker.Make("Indent", editor.ClampedIndentSize, [2, 4], n => $"{n} spaces", picked => App.UpdateSettings(p => p.Editor.IndentSize = picked));
        yield return new SettingsSection("Typing",
        [
            SettingsRows.Labeled("Font size", Ui.Row(10, size, stepper)),
            SettingsRows.Labeled("Indent", indent),
            SettingsRows.Toggle("Vim keybindings", null, editor.VimMode, on => App.UpdateSettings(p => p.Editor.VimMode = on)),
            SettingsRows.Toggle("Autocomplete", null, editor.Autocomplete, on => App.UpdateSettings(p => p.Editor.Autocomplete = on)),
        ]);
    }
}

/// A number with a step up and a step down: two small stacked chevrons, the value kept in a range.
public sealed partial class Stepper : UserControl
{
    private int value;
    private readonly int low, high;
    private readonly Action<int> changed;
    private readonly PlainButton up, down;

    public Stepper(int value, int low, int high, Action<int> changed, string label)
    {
        this.value = value;
        this.low = low;
        this.high = high;
        this.changed = changed;
        up = Arrow("chevron.up", $"Increase {label.ToLowerInvariant()}", +1);
        down = Arrow("chevron.down", $"Decrease {label.ToLowerInvariant()}", -1);
        var column = new StackPanel { Orientation = Orientation.Vertical, Spacing = 0 };
        column.Children.Add(up);
        column.Children.Add(down);
        // Two stacked chevrons with no box around them, as the Mac's stepper draws them.
        column.VerticalAlignment = VerticalAlignment.Center;
        Content = column;
        IsTabStop = false;
        AutomationProperties.SetName(this, label);
        Paint();
    }

    private PlainButton Arrow(string symbol, string name, int step)
    {
        var glyph = Ui.Image(symbol, 8, Palette.Label2);
        glyph.FontWeight = FontWeights.Bold;
        var button = new PlainButton { Width = 22, Height = 12, Content = glyph };
        button.Click += (_, _) =>
        {
            var next = Math.Clamp(value + step, low, high);
            if (next == value) return;
            value = next;
            Paint();
            changed(value);
        };
        AutomationProperties.SetName(button, name);
        return button;
    }

    private void Paint()
    {
        up.IsEnabled = value < high;
        down.IsEnabled = value > low;
        up.Opacity = up.IsEnabled ? 1 : 0.4;
        down.Opacity = down.IsEnabled ? 1 : 0.4;
    }
}

// MARK: - Languages

public sealed class LanguagesSettingsView : SettingsPaneBody
{
    public LanguagesSettingsView(AppModel app) : base(app)
    {
        app.PropertyChanged += Changed;
    }

    public override void Release() => App.PropertyChanged -= Changed;

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.Toolchains)) Rebuild();
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        List<UIElement> rows;
        if (App.Toolchains is { } report) rows = [.. ToolchainRows.Make(report, App.IsCheckingToolchains)];
        else
        {
            var looking = Ui.Row(8, new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 14, Height = 14 }, Ui.Text("Looking for languages…", 13, Palette.Label2));
            rows = [looking];
        }
        // Under the card: it is about all the rows, and in with them it would take a language's place.
        var footer = new Grid { ColumnSpacing = 16 };
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var words = SettingsSection.FooterText("Your code runs in a sandbox. Install a missing language, then press Check again.");
        var check = new ToolchainCheck(App);
        SetColumn(check, 1);
        footer.Children.Add(words);
        footer.Children.Add(check);
        yield return new SettingsSection("Languages for running code", rows, footer);
    }

    private static void SetColumn(FrameworkElement element, int column) => Grid.SetColumn(element, column);
}

/// Check again, saying it is looking and when it last looked. At the end of a Settings row, or first under Onboarding's list.
public sealed partial class ToolchainCheck : UserControl
{
    private readonly AppModel app;
    private readonly bool buttonFirst;
    private readonly OpenGrindButton button;
    private readonly TextBlock checkedAt = Ui.Text("", 12, Palette.Label3);
    private readonly TextBlock buttonWords;

    public ToolchainCheck(AppModel app, bool buttonFirst = false)
    {
        this.app = app;
        this.buttonFirst = buttonFirst;
        buttonWords = OpenGrindButton.Words("Check again", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular);
        button = new OpenGrindButton(buttonWords, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular);
        button.Click += async (_, _) => await app.DetectToolchains();
        checkedAt.VerticalAlignment = VerticalAlignment.Center;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, HorizontalAlignment = buttonFirst ? HorizontalAlignment.Left : HorizontalAlignment.Right };
        if (buttonFirst) { row.Children.Add(button); row.Children.Add(checkedAt); }
        else { row.Children.Add(checkedAt); row.Children.Add(button); }
        Content = row;
        IsTabStop = false;
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
        Show();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.IsCheckingToolchains) or nameof(AppModel.ToolchainsCheckedAt)) Show();
    }

    private void Show()
    {
        buttonWords.Text = app.IsCheckingToolchains ? "Checking…" : "Check again";
        button.IsEnabled = !app.IsCheckingToolchains;
        checkedAt.Text = app.ToolchainsCheckedAt is { } at && !app.IsCheckingToolchains ? CheckedLine(at) : "";
    }

    public static string CheckedLine(DateTimeOffset date) => $"Checked at {date.ToLocalTime().ToString("h:mm tt", System.Globalization.CultureInfo.InvariantCulture)}";
}

/// Installed version or the install command, per language; for one this PC didn't answer about, that it is checking or couldn't.
public static class ToolchainRows
{
    public static IEnumerable<UIElement> Make(ToolchainReport report, bool checking = false)
    {
        foreach (var row in report.Rows)
        {
            var symbol = row.IsInstalled ? "checkmark.circle.fill" : row.Unchecked || row.IsUnavailable ? "questionmark.circle" : "xmark.circle";
            var icon = Ui.Image(symbol, 14, row.IsInstalled ? Palette.Positive : Palette.Label2);
            var name = Ui.Text(row.Language.DisplayName, 13, row.IsInstalled ? Palette.Label : Palette.Label2, FontWeights.Medium);
            name.VerticalAlignment = VerticalAlignment.Center;
            FrameworkElement content;
            if (row.InstallCommand is { Length: > 0 } command)
            {
                var text = Ui.Text(command, 12.5, Palette.Label2, mono: true);
                text.IsTextSelectionEnabled = true;
                text.VerticalAlignment = VerticalAlignment.Center;
                var copy = new IconButton("doc.on.doc", "Copy the command", () =>
                {
                    var package = new Windows.ApplicationModel.DataTransfer.DataPackage();
                    package.SetText(command);
                    Windows.ApplicationModel.DataTransfer.Clipboard.SetContent(package);
                }, help: "Copy the command", size: 24, iconSize: 12);
                content = Ui.Row(6, text, copy);
            }
            else content = SettingsRows.Value(row.Unchecked && checking ? "Checking…" : row.Detail);
            var label = Ui.Row(8, icon, name);
            yield return SettingsRows.Labeled(label, content);
        }
    }
}
