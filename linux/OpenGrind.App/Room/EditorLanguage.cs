using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Runner;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The editor's language and a draft per language, for one interview or practice attempt.
public sealed class EditorDrafts
{
    public CodeLanguage StartLanguage { get; }
    public CodeLanguage Language { get; private set; }
    public Dictionary<CodeLanguage, string> Starters { get; }
    private Dictionary<CodeLanguage, string> stored = [];
    public IReadOnlyDictionary<CodeLanguage, string> Stored => stored;
    private Dictionary<CodeLanguage, EditorCaret> carets = [];
    public IReadOnlyDictionary<CodeLanguage, EditorCaret> Carets => carets;
    public CodeLanguage? Pending { get; private set; }
    private List<LanguageSwitch> switches = [];
    public IReadOnlyList<LanguageSwitch> Switches => switches;

    public EditorDrafts(CodeLanguage language, Dictionary<CodeLanguage, string> starters)
    {
        StartLanguage = language;
        Language = language;
        Starters = starters;
    }

    public EditorDrafts Copy() => new(StartLanguage, Starters) { Language = Language, stored = new(stored), carets = new(carets), Pending = Pending, switches = [.. switches] };

    public static Dictionary<CodeLanguage, string> StartersFor(ProblemDossier problem, int indentSize = 4)
    {
        CodeLanguage[] languages = problem.Sql is not null ? [CodeLanguage.Sql] : CodeLanguage.Programming;
        var indent = problem.IsBuild || problem.IsBuildRound || problem.CodebaseRound is not null ? 4 : indentSize;
        return languages.ToDictionary(l => l, l => LocalCodeRunner.Reindented(ProblemCatalog.StarterCode(problem, l), indent));
    }

    public string Starter(CodeLanguage language) => Starters.TryGetValue(language, out var code) ? code : "";
    public List<CodeLanguage> Available => [.. Enum.GetValues<CodeLanguage>().Where(Starters.ContainsKey)];
    public string Code(CodeLanguage language) => stored.TryGetValue(language, out var code) ? code : Starter(language);
    public bool IsEdited(string code) => Comparable(code) != Comparable(Starter(Language));

    public bool HasDraft(CodeLanguage language)
    {
        if (language == Language || !stored.TryGetValue(language, out var code)) return false;
        return Comparable(code) != Comparable(Starter(language));
    }

    public static string Comparable(string code) =>
        string.Join("\n", code.Split('\n').Select(line => line.TrimEnd(' ', '\t', '\r'))).Trim();

    public EditorCaret CaretFor(CodeLanguage language, string code)
    {
        if (Comparable(code) == Comparable(Starter(language))) return new EditorCaret.Start();
        return carets.TryGetValue(language, out var caret) ? caret : new EditorCaret.End();
    }

    public static EditorCaret ProjectCaret(string code, string? starter) =>
        starter is not null && Comparable(code) == Comparable(starter) ? new EditorCaret.Start() : new EditorCaret.End();

    public abstract record Decision
    {
        public sealed record Unchanged : Decision;
        public sealed record Confirm(CodeLanguage Language) : Decision;
        public sealed record SwitchNow(CodeLanguage Language) : Decision;
    }

    public Decision Request(CodeLanguage target, string codeOnScreen)
    {
        if (target == Language)
        {
            Pending = null;
            return new Decision.Unchanged();
        }
        if (IsEdited(codeOnScreen))
        {
            Pending = target;
            return new Decision.Confirm(target);
        }
        Pending = null;
        return new Decision.SwitchNow(target);
    }

    public void Cancel() => Pending = null;
    public void AskToStartOver(CodeLanguage target) => Pending = target == Language ? null : target;

    public string SwitchTo(CodeLanguage target, string leaving, double time, EditorCaret? caret = null)
    {
        Pending = null;
        if (target == Language) return leaving;
        stored[Language] = leaving;
        if (caret is not null) carets[Language] = caret; else carets.Remove(Language);
        switches.Add(new LanguageSwitch(time, Language, target));
        Language = target;
        if (stored.Remove(target, out var code)) return code;
        return Starter(target);
    }

    public void ShowSolution(CodeLanguage target, double time)
    {
        Pending = null;
        if (target == Language) return;
        switches.Add(new LanguageSwitch(time, Language, target));
        Language = target;
    }

    public List<CodeDraft> OtherDrafts => [.. Enum.GetValues<CodeLanguage>().Where(HasDraft).Select(l => new CodeDraft(l, stored.TryGetValue(l, out var c) ? c : ""))];
}

public interface ILanguageSwitching
{
    EditorDrafts Drafts { get; }
    bool CanSwitchLanguage { get; }
    string? CodeTabFile => null;
    List<CodeLanguage> OfferedLanguages => Drafts.Available;
    bool LanguageStartsOver => false;
    string LanguageTitle(CodeLanguage language) => language.DisplayName;
    void RequestLanguage(CodeLanguage language);
    void ConfirmLanguageSwitch();
    void CancelLanguageSwitch();
    bool OffersResetToStarter => false;
    void ResetToStarter() { }
}

public sealed record LanguageMenuReset
{
    public static readonly LanguageMenuReset Choice = new();
}

/// The editor's tab, "solution.py · Python 3", as the language picker.
public sealed class LanguagePicker : UserControl
{
    public LanguagePicker(ILanguageSwitching model, ToolchainReport? toolchains)
    {
        var language = model.Drafts.Language;
        var installed = toolchains?.Runnable.ToHashSet();
        var items = model.OfferedLanguages.Select(l =>
        {
            var missing = l != CodeLanguage.Sql && installed is not null && !installed.Contains(l);
            IReadOnlyList<DropdownBadge> badges = model.LanguageStartsOver && l != model.Drafts.Language ? [new DropdownBadge("Starts over")]
                : model.Drafts.HasDraft(l) ? [new DropdownBadge("Draft")] : [];
            return new DropdownItem(l, model.LanguageTitle(l), Detail: missing ? "can't run here" : model.CodeTabFile is null ? RoomTitle.FileName(l) : null,
                DetailMono: !missing, DetailTone: missing ? DropdownTone.Warning : DropdownTone.Quiet, Badges: badges);
        }).ToList();
        if (model.OffersResetToStarter) items.Add(new DropdownItem(LanguageMenuReset.Choice, "Reset to starter code", Group: "", SystemImage: "arrow.counterclockwise"));
        var face = new LanguageTabFace(language, model.LanguageTitle(language), model.CodeTabFile, model.CanSwitchLanguage);
        var dropdown = new Dropdown("Language", items, language, choice =>
        {
            if (choice is CodeLanguage l) model.RequestLanguage(l);
            else if (choice is LanguageMenuReset) model.ResetToStarter();
        }, listWidth: 236, filterable: false, face: face, chrome: false)
        {
            IsEnabled = model.CanSwitchLanguage,
        };
        dropdown.Help(model.CanSwitchLanguage ? "Change the language" : "The language can't change while code is running");
        Content = dropdown;
        Focusable = false;
    }
}

/// The face of the picker: the room's file chip, then the language and a chevron.
public sealed class LanguageTabFace : UserControl
{
    public LanguageTabFace(CodeLanguage language, string title, string? file, bool enabled)
    {
        var name = Ui.Text(title, 12, Palette.Label3);
        name.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 8.5, Palette.Glyph3);
        chevron.FontWeight = FontWeight.SemiBold;
        chevron.VerticalAlignment = VerticalAlignment.Center;
        var words = Ui.Row(5, name, chevron);
        words.Margin = new Thickness(0, 0, 8, 0);
        var row = Ui.Row(10, new RoomTitle(language, file), words);
        var back = new Border { Padding = new Thickness(2), CornerRadius = new CornerRadius(9), Child = row, Background = Brushes.Transparent };
        Content = back;
        Hover.Track(back, (hovering, _) =>
        {
            var lit = hovering && enabled;
            name.Foreground = lit ? Palette.Label2 : Palette.Label3;
            chevron.Foreground = lit ? Palette.Label2 : Palette.Glyph3;
            back.Background = lit ? Palette.Fill : Brushes.Transparent;
        });
        Focusable = false;
    }
}

/// "Switch to Java? Your Python 3 code stays here as a draft."
public sealed class LanguageSwitchBar : UserControl
{
    public LanguageSwitchBar(ILanguageSwitching model)
    {
        Focusable = false;
        if (model.Drafts.Pending is not { } target) return;
        var current = model.Drafts.Language;
        var glyph = Ui.Image("arrow.left.arrow.right", 11, Palette.AccentText);
        glyph.FontWeight = FontWeight.SemiBold;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var question = Ui.Text("", 12.5, Palette.Label);
        question.Inlines ??= new InlineCollection();
        question.Inlines.Add(new Run { Text = model.LanguageStartsOver ? "Start over in " : "Switch to " });
        question.Inlines.Add(new Run { Text = model.LanguageTitle(target), FontWeight = FontWeight.SemiBold });
        question.Inlines.Add(new Run { Text = "?" });
        question.VerticalAlignment = VerticalAlignment.Center;
        var note = Ui.Text(model.LanguageStartsOver ? "This practice is kept unfinished, to resume." : $"Your {model.LanguageTitle(current)} code stays here as a draft.", 12, Palette.Label3);
        note.MaxLines = 1;
        note.TextTrimming = TextTrimming.CharacterEllipsis;
        note.VerticalAlignment = VerticalAlignment.Center;
        var stay = new OpenGrindButton(OpenGrindButton.Words($"Stay in {model.LanguageTitle(current)}", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        stay.Click += (_, _) => model.CancelLanguageSwitch();
        var go = new OpenGrindButton(OpenGrindButton.Words(model.LanguageStartsOver ? "Start over" : "Switch", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { IsEnabled = model.CanSwitchLanguage };
        go.Click += (_, _) => model.ConfirmLanguageSwitch();
        var row = new Grid { Height = 38, ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Control[] parts = [glyph, question, note, stay, go];
        for (var i = 0; i < parts.Length; i++)
        {
            Grid.SetColumn(parts[i], i);
            row.Children.Add(parts[i]);
        }
        stay.VerticalAlignment = VerticalAlignment.Center;
        go.VerticalAlignment = VerticalAlignment.Center;
        var bar = new Border { Padding = new Thickness(14, 0, 8, 0), Background = Palette.Faded(Palette.AccentTint, 0.55), Child = row };
        Content = Ui.Column(0, bar, Hairline.Make());
        AutomationProperties.SetName(this, (model.LanguageStartsOver ? "Start over in " : "Switch to ") + model.LanguageTitle(target) + "?");
    }
}
