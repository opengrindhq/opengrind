using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;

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
            SettingsPane.Keys => "Official API keys, one per provider, kept in your system keyring.",
            SettingsPane.Models => "Whether the plan or your own keys run the models, then which provider and model plays each part.",
            SettingsPane.Voice => "How the interviewer sounds, how it hears you, and when it decides you've finished.",
            SettingsPane.Interview => "Defaults for new interviews, names, captions, and the report.",
            SettingsPane.Editor => "The shared editor's look. No autocomplete, as in a real interview.",
            SettingsPane.Languages => "The languages your code can run in on this computer.",
            _ => "Servers you run, measured speeds and the debug drawer.",
        };
    }
}

/// One pane's content: the sections it lists, drawn as OpenGrind's cards and controls.
public abstract class SettingsPaneBody
{
    protected SettingsPaneBody(AppModel app) { App = app; }
    protected AppModel App { get; }
    public event Action? Rebuilt;
    public abstract IEnumerable<SettingsSection> Sections();
    protected void Rebuild() => Rebuilt?.Invoke();
    public virtual void Attach() { }
    public virtual void Release() { }
}

/// The pane list, beside the pane.
public sealed class SettingsPaneList : Grid
{
    private readonly AppModel app;
    private readonly Dictionary<SettingsPane, SidebarRow> rows = [];

    public SettingsPaneList(AppModel app)
    {
        this.app = app;
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        var title = Ui.Text("Settings", 20, Palette.Label, FontWeight.Bold);
        Font.Display(title, 20, FontWeight.Bold);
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
        AttachedToVisualTree += (_, _) =>
        {
            app.PropertyChanged -= Changed;
            app.PropertyChanged += Changed;
            Show();
        };
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
        KeyDown += (_, e) =>
        {
            var all = Enum.GetValues<SettingsPane>();
            var index = Array.IndexOf(all, app.SettingsPane);
            switch (e.Key)
            {
                case Key.Up: app.ShowSettings(all[Math.Max(index - 1, 0)]); e.Handled = true; break;
                case Key.Down: app.ShowSettings(all[Math.Min(index + 1, all.Length - 1)]); e.Handled = true; break;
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

    public IEnumerable<Control> Interactive => rows.Values;
}

/// One pane: its title and a line about it, then its form, drawn as OpenGrind's cards and controls.
public sealed class SettingsPaneView : Grid
{
    private readonly AppModel app;
    private readonly SettingsPane pane;
    private readonly SettingsPaneBody body;
    private readonly ContentPresenter form = new()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch,
        VerticalContentAlignment = VerticalAlignment.Stretch,
    };

    public SettingsPaneView(AppModel app, SettingsPane pane)
    {
        this.app = app;
        this.pane = pane;
        body = Body(app, pane);
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        var captionRight = CaptionArea.ButtonsWidth > 0 ? CaptionArea.ButtonsWidth + CaptionArea.Gap - Metrics.Gutter : 0;
        var rightMargin = Math.Max(Metrics.PageMargin, captionRight);
        var title = new ScreenTitle(pane.Title, pane.Subtitle(app.OffersPlan))
        {
            Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, rightMargin, 0),
            MaxWidth = Metrics.ReadingWidth,
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        Children.Add(title);
        SetRow(form, 1);
        Children.Add(form);
        Fill();
        AttachedToVisualTree += (_, _) =>
        {
            body.Attach();
            body.Rebuilt -= Rebuild;
            body.Rebuilt += Rebuild;
            Fill();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            body.Rebuilt -= Rebuild;
            body.Release();
        };
        AutomationProperties.SetName(this, pane.Title);
    }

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

    private void Rebuild()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            Dispatcher.UIThread.Post(Rebuild);
            return;
        }
        var offset = (form.Content as ScrollViewer)?.Offset.Y ?? 0;
        Fill();
        if (offset > 0 && form.Content is ScrollViewer scroller)
        {
            scroller.AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => scroller.Offset = new Vector(0, offset));
        }
    }

    public SettingsPane Pane => pane;
}

/// The Settings section's page: the pane list and the pane, the edge between them draggable.
public sealed class SettingsScreen : UserControl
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
        Focusable = false;
    }
}

// MARK: - Interview defaults

public sealed class InterviewSettingsView(AppModel app) : SettingsPaneBody(app)
{
    public static readonly double[] Durations = [30, 45, 60];

    public override IEnumerable<SettingsSection> Sections()
    {
        var interview = App.Settings.Interview;
        yield return new SettingsSection("Defaults for new interviews",
        [
            SettingsRows.Labeled("Language",
                ChoiceTrack.Make(CodeLanguage.Programming, interview.Language, l => App.UpdateSettings(p => p.Interview.Language = l), l => l.DisplayName, compact: true)),
            SettingsRows.Labeled("Length",
                ChoiceTrack.Make(Durations, interview.DurationMinutes, d => App.UpdateSettings(p => p.Interview.DurationMinutes = d), d => $"{(int)d} min", compact: true)),
            SettingsRows.Labeled("Interviewer",
                ChoiceTrack.Make(Enum.GetValues<Strictness>(), interview.Strictness, s => App.UpdateSettings(p => p.Interview.Strictness = s), Format.Strictness, compact: true)),
            SettingsRows.Labeled("Mode",
                ChoiceTrack.Make(IOMode.Offered, interview.Mode.OfferedOrNearest, m => App.UpdateSettings(p => p.Interview.Mode = m), Format.Mode, compact: true)),
        ]);
        var interviewer = new PromptedField("Interviewer's name", "Interviewer's name") { Width = 220 };
        interviewer.Box.Text = interview.InterviewerName;
        interviewer.Box.TextChanged += (_, _) => App.UpdateSettings(p => p.Interview.InterviewerName = interviewer.Box.Text ?? "");
        var you = new PromptedField("Your name", "Optional") { Width = 220 };
        you.Box.Text = interview.CandidateName ?? "";
        you.Box.TextChanged += (_, _) =>
        {
            var text = you.Box.Text ?? "";
            App.UpdateSettings(p => p.Interview.CandidateName = text.Trim(' ', '\t').Length == 0 ? null : text);
        };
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
public sealed class Stepper : UserControl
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
        var column = new StackPanel { Orientation = Orientation.Vertical, Spacing = 0, VerticalAlignment = VerticalAlignment.Center };
        column.Children.Add(up);
        column.Children.Add(down);
        Content = column;
        Focusable = false;
        AutomationProperties.SetName(this, label);
        Paint();
    }

    private PlainButton Arrow(string symbol, string name, int step)
    {
        var glyph = Ui.Image(symbol, 8, Palette.Label2);
        glyph.FontWeight = FontWeight.Bold;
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
    public LanguagesSettingsView(AppModel app) : base(app) { }

    public override void Attach()
    {
        App.PropertyChanged -= Changed;
        App.PropertyChanged += Changed;
    }

    public override void Release() => App.PropertyChanged -= Changed;

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(AppModel.Toolchains)) return;
        if (Dispatcher.UIThread.CheckAccess()) Rebuild();
        else Dispatcher.UIThread.Post(Rebuild);
    }

    public override IEnumerable<SettingsSection> Sections()
    {
        List<Control> rows;
        if (App.Toolchains is { } report) rows = [.. ToolchainRows.Make(report, App.IsCheckingToolchains)];
        else
        {
            var looking = Ui.Row(8, Ui.Spinner(14), Ui.Text("Looking for languages…", 13, Palette.Label2));
            rows = [looking];
        }
        var footer = new Grid { ColumnSpacing = 16 };
        footer.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        footer.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var words = SettingsSection.FooterText("Your code runs in a sandbox. Install a missing language, then press Check again.");
        var check = new ToolchainCheck(App);
        Grid.SetColumn(check, 1);
        footer.Children.Add(words);
        footer.Children.Add(check);
        yield return new SettingsSection("Languages for running code", rows, footer);
    }
}

/// Check again, saying it is looking and when it last looked.
public sealed class ToolchainCheck : UserControl
{
    private readonly AppModel app;
    private readonly OpenGrindButton button;
    private readonly TextBlock checkedAt = Ui.Text("", 12, Palette.Label3);
    private readonly TextBlock buttonWords;

    public ToolchainCheck(AppModel app, bool buttonFirst = false)
    {
        this.app = app;
        buttonWords = OpenGrindButton.Words("Check again", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular);
        button = new OpenGrindButton(buttonWords, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Regular);
        button.Click += async (_, _) => await app.DetectToolchains();
        checkedAt.VerticalAlignment = VerticalAlignment.Center;
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, HorizontalAlignment = buttonFirst ? HorizontalAlignment.Left : HorizontalAlignment.Right };
        if (buttonFirst) { row.Children.Add(button); row.Children.Add(checkedAt); }
        else { row.Children.Add(checkedAt); row.Children.Add(button); }
        Content = row;
        Focusable = false;
        AttachedToVisualTree += (_, _) =>
        {
            app.PropertyChanged -= Changed;
            app.PropertyChanged += Changed;
            Show();
        };
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
        Show();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(AppModel.IsCheckingToolchains) or nameof(AppModel.ToolchainsCheckedAt))) return;
        if (Dispatcher.UIThread.CheckAccess()) Show();
        else Dispatcher.UIThread.Post(Show);
    }

    private void Show()
    {
        buttonWords.Text = app.IsCheckingToolchains ? "Checking…" : "Check again";
        button.IsEnabled = !app.IsCheckingToolchains;
        checkedAt.Text = app.ToolchainsCheckedAt is { } at && !app.IsCheckingToolchains ? CheckedLine(at) : "";
    }

    public static string CheckedLine(DateTimeOffset date) => $"Checked at {date.ToLocalTime().ToString("h:mm tt", CultureInfo.InvariantCulture)}";
}

/// Installed version or the install command, per language.
public static class ToolchainRows
{
    public static IEnumerable<Control> Make(ToolchainReport report, bool checking = false)
    {
        foreach (var row in report.Rows)
        {
            var symbol = row.IsInstalled ? "checkmark.circle.fill" : row.Unchecked || row.IsUnavailable ? "questionmark.circle" : "xmark.circle";
            var icon = Ui.Image(symbol, 14, row.IsInstalled ? Palette.Positive : Palette.Label2);
            var name = Ui.Text(row.Language.DisplayName, 13, row.IsInstalled ? Palette.Label : Palette.Label2, FontWeight.Medium);
            name.VerticalAlignment = VerticalAlignment.Center;
            Control content;
            if (row.InstallCommand is { Length: > 0 } command)
            {
                var text = Ui.Text(command, 12.5, Palette.Label2, mono: true);
                text.VerticalAlignment = VerticalAlignment.Center;
                IconButton? copy = null;
                copy = new IconButton("doc.on.doc", "Copy the command", () =>
                {
                    if (TopLevel.GetTopLevel(copy)?.Clipboard is { } clipboard) _ = clipboard.SetTextAsync(command);
                }, help: "Copy the command", size: 24, iconSize: 12);
                content = Ui.Row(6, text, copy);
            }
            else content = SettingsRows.Value(row.Unchecked && checking ? "Checking…" : row.Detail);
            var label = Ui.Row(8, icon, name);
            yield return SettingsRows.Labeled(label, content);
        }
    }
}
