// Ported in part: the drafts, the switching contract, the picker, the switch bar, History's language label and the report's.
using OpenGrind.Core;
using OpenGrind.Runner;
using OpenGrind.Session;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// The editor's language and a draft per language, for one interview or practice attempt.
///
/// Switching never translates and never loses code: the language being left keeps exactly what was on screen, and the one being opened
/// shows its own earlier draft, or its starter code the first time. Plain logic, tested without an editor. A value: copy it (`Copy`) before
/// changing one that must stay as it was.
public sealed class EditorDrafts
{
    /// The language the session started in.
    public CodeLanguage StartLanguage { get; }
    /// The language on screen now.
    public CodeLanguage Language { get; private set; }
    /// Each language's starter code (the signature with an empty body).
    public Dictionary<CodeLanguage, string> Starters { get; }
    /// The code of languages not on screen, as they were left.
    private Dictionary<CodeLanguage, string> stored = [];
    public IReadOnlyDictionary<CodeLanguage, string> Stored => stored;
    /// Where the caret was in each language not on screen, as it was left.
    private Dictionary<CodeLanguage, EditorCaret> carets = [];
    public IReadOnlyDictionary<CodeLanguage, EditorCaret> Carets => carets;
    /// A switch waiting for the candidate to confirm it.
    public CodeLanguage? Pending { get; private set; }
    /// Every switch so far, in order.
    private List<LanguageSwitch> switches = [];
    public IReadOnlyList<LanguageSwitch> Switches => switches;

    public EditorDrafts(CodeLanguage language, Dictionary<CodeLanguage, string> starters)
    {
        StartLanguage = language;
        Language = language;
        Starters = starters;
    }

    /// A copy that changes on its own.
    public EditorDrafts Copy() => new(StartLanguage, Starters) { Language = Language, stored = new(stored), carets = new(carets), Pending = Pending, switches = [.. switches] };

    /// The starter code of every language for `problem`, indented by `indentSize` spaces a step (Settings › Editor).
    public static Dictionary<CodeLanguage, string> StartersFor(ProblemDossier problem, int indentSize = 4)
    {
        // A SQL question is answered in SQL only; every other question in a programming language.
        CodeLanguage[] languages = problem.Sql is not null ? [CodeLanguage.Sql] : CodeLanguage.Programming;
        // A project (Build, a Build round, a Codebase round) keeps its files as written: its starts mark changes against them.
        var indent = problem.IsBuild || problem.IsBuildRound || problem.CodebaseRound is not null ? 4 : indentSize;
        return languages.ToDictionary(l => l, l => LocalCodeRunner.Reindented(ProblemCatalog.StarterCode(problem, l), indent));
    }

    public string Starter(CodeLanguage language) => Starters.TryGetValue(language, out var code) ? code : "";

    /// The languages this question can be answered in, in the usual order.
    public List<CodeLanguage> Available => [.. Enum.GetValues<CodeLanguage>().Where(Starters.ContainsKey)];

    /// What switching to `language` would open: its earlier draft, else its starter.
    public string Code(CodeLanguage language) => stored.TryGetValue(language, out var code) ? code : Starter(language);

    /// `code` is no longer the current language's starter (whitespace at either end, and at the end of a line, aside).
    public bool IsEdited(string code) => Comparable(code) != Comparable(Starter(Language));

    /// Another language holds code of the candidate's own, kept from an earlier visit.
    public bool HasDraft(CodeLanguage language)
    {
        if (language == Language || !stored.TryGetValue(language, out var code)) return false;
        return Comparable(code) != Comparable(Starter(language));
    }

    /// A text as two are compared for "edited": a starter's indented empty line is the same as the empty line an editor or a person may
    /// leave of it, so only spaces at a line's end and at either end of the text are let go.
    public static string Comparable(string code) =>
        string.Join("\n", code.Split('\n').Select(line => line.TrimEnd(' ', '\t', '\r'))).Trim();

    /// Where the caret goes when `code` opens in `language`: where the code goes in its starter, where it was left in a draft met again, else
    /// the end of code of their own.
    public EditorCaret CaretFor(CodeLanguage language, string code)
    {
        if (Comparable(code) == Comparable(Starter(language))) return new EditorCaret.Start();
        return carets.TryGetValue(language, out var caret) ? caret : new EditorCaret.End();
    }

    /// Where a project's file opens: where its code goes when it is its starter's own text (a file the starter has none of is the person's),
    /// else the end, as for code of their own. Placing it is no edit.
    public static EditorCaret ProjectCaret(string code, string? starter) =>
        starter is not null && Comparable(code) == Comparable(starter) ? new EditorCaret.Start() : new EditorCaret.End();

    public abstract record Decision
    {
        /// The language is already the current one.
        public sealed record Unchanged : Decision;
        /// The code on screen is the candidate's own: ask first.
        public sealed record Confirm(CodeLanguage Language) : Decision;
        /// Nothing to lose sight of (the starter is on screen): switch at once.
        public sealed record SwitchNow(CodeLanguage Language) : Decision;
    }

    /// The candidate picked `target` with `codeOnScreen` in the editor.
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

    /// A Codebase room with work in it: another language is a new attempt, so it waits for the candidate to say yes.
    public void AskToStartOver(CodeLanguage target) => Pending = target == Language ? null : target;

    /// Switches to `target`, keeping `leaving` (the code on screen) as the current language's draft, with the caret where it was (`caret`),
    /// and returns the code the editor shows now.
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

    /// A walkthrough's solution on screen moves to `target`: the language changes, and nothing on screen is kept as a draft, since it is
    /// the teacher's code.
    public void ShowSolution(CodeLanguage target, double time)
    {
        Pending = null;
        if (target == Language) return;
        switches.Add(new LanguageSwitch(time, Language, target));
        Language = target;
    }

    /// The drafts of languages other than the current one that hold the candidate's own code, in `CodeLanguage` order: what is kept in the
    /// session folder beside the final code.
    public List<CodeDraft> OtherDrafts => [.. Enum.GetValues<CodeLanguage>().Where(HasDraft).Select(l => new CodeDraft(l, stored.TryGetValue(l, out var c) ? c : ""))];
}

/// A room whose editor can change language: the interview's and practice's.
public interface ILanguageSwitching
{
    EditorDrafts Drafts { get; }
    /// False while a run is going, a switch is being made, or the session is over.
    bool CanSwitchLanguage { get; }
    /// The file the code's tab names, when it isn't the language's usual one.
    string? CodeTabFile => null;
    /// The languages the picker lists: the question's own. A Codebase room lists only the languages its project comes in.
    List<CodeLanguage> OfferedLanguages => Drafts.Available;
    /// Choosing another language ends this attempt and opens a new one (a Codebase room after work): the picker marks the other languages
    /// "Starts over" and the bar asks in those words.
    bool LanguageStartsOver => false;
    /// What the picker and the bar call a language: its name, or an app task's framework (Spring Boot for Java).
    string LanguageTitle(CodeLanguage language) => language.DisplayName;
    /// The candidate picked a language in the tab row.
    void RequestLanguage(CodeLanguage language);
    void ConfirmLanguageSwitch();
    void CancelLanguageSwitch();
    /// The menu ends with Reset to starter code: a room whose code is one file (a DSA or SQL question), while it can be typed in.
    bool OffersResetToStarter => false;
    /// Puts the language's starter back as one edit, so Ctrl+Z brings their code back. No question asked: nothing is lost.
    void ResetToStarter() { }
}

/// The language menu's Reset to starter code row, under the languages.
public sealed record LanguageMenuReset
{
    public static readonly LanguageMenuReset Choice = new();
}

#if !OG_PURE
/// The editor's tab, "solution.py · Python 3", as the language picker: the file chip, the language and a small chevron. Quiet until hovered,
/// like the rest of the tab row; the list opens under it (`Dropdown`), each language with its file and whether it holds a draft.
public sealed partial class LanguagePicker : UserControl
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
        // Under a rule (a group with no name): a command, not another language.
        if (model.OffersResetToStarter) items.Add(new DropdownItem(LanguageMenuReset.Choice, "Reset to starter code", Group: "", SystemImage: "arrow.counterclockwise"));
        var face = new LanguageTabFace(language, model.LanguageTitle(language), model.CodeTabFile, model.CanSwitchLanguage);
        var dropdown = new Dropdown("Language", items, language, choice =>
        {
            if (choice is CodeLanguage l) model.RequestLanguage(l);
            else if (choice is LanguageMenuReset) model.ResetToStarter();
        }, listWidth: 236,
            filterable: false, face: face, chrome: false)
        {
            IsEnabled = model.CanSwitchLanguage,
        };
        dropdown.Help(model.CanSwitchLanguage ? "Change the language" : "The language can't change while code is running");
        Content = dropdown;
        IsTabStop = false;
    }
}

/// The face of the picker: the room's file chip, then the language and a chevron.
public sealed partial class LanguageTabFace : UserControl
{
    public LanguageTabFace(CodeLanguage language, string title, string? file, bool enabled)
    {
        var name = Ui.Text(title, 12, Palette.Label3);
        name.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 8.5, Palette.Glyph3);
        chevron.FontWeight = FontWeights.SemiBold;
        chevron.VerticalAlignment = VerticalAlignment.Center;
        var words = Ui.Row(5, name, chevron);
        words.Margin = new Thickness(0, 0, 8, 0);
        var row = Ui.Row(10, new RoomTitle(language, file), words);
        var back = new Border { Padding = new Thickness(2), CornerRadius = new CornerRadius(9), Child = row, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        Content = back;
        Hover.Track(back, (hovering, _) =>
        {
            var lit = hovering && enabled;
            name.Foreground = lit ? Palette.Label2 : Palette.Label3;
            chevron.Foreground = lit ? Palette.Label2 : Palette.Glyph3;
            back.Background = lit ? Palette.Fill : new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        });
        IsTabStop = false;
    }
}

/// "Switch to Java? Your Python 3 code stays here as a draft." A quiet strip under the tab row rather than a dialog: nothing is lost either way,
/// so it only has to make sure the switch was meant.
public sealed partial class LanguageSwitchBar : UserControl
{
    public LanguageSwitchBar(ILanguageSwitching model)
    {
        IsTabStop = false;
        if (model.Drafts.Pending is not { } target) return;
        var current = model.Drafts.Language;
        var glyph = Ui.Image("arrow.left.arrow.right", 11, Palette.AccentText);
        glyph.FontWeight = FontWeights.SemiBold;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        var question = Ui.Text("", 12.5, Palette.Label);
        question.Inlines.Add(new Run { Text = model.LanguageStartsOver ? "Start over in " : "Switch to " });
        question.Inlines.Add(new Run { Text = model.LanguageTitle(target), FontWeight = Typefaces.Weight(FontWeights.SemiBold) });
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
        var row = new Grid { Height = 38, Padding = new Thickness(14, 0, 8, 0), ColumnSpacing = 10, Background = Palette.Faded(Palette.AccentTint, 0.55) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        UIElement[] parts = [glyph, question, note, stay, go];
        for (var i = 0; i < parts.Length; i++)
        {
            Grid.SetColumn((FrameworkElement)parts[i], i);
            row.Children.Add(parts[i]);
        }
        stay.VerticalAlignment = VerticalAlignment.Center;
        go.VerticalAlignment = VerticalAlignment.Center;
        Content = Ui.Column(0, row, Hairline.Make());
        AutomationProperties.SetName(this, (model.LanguageStartsOver ? "Start over in " : "Switch to ") + model.LanguageTitle(target) + "?");
    }
}
#endif

public static class SessionHistoryEntryLanguage
{
    extension(SessionHistoryEntry entry)
    {
        /// "Python 3", or "Python 3 → Java" for a session whose editor was switched: practice records every switch, an interview's outcome
        /// only the final language.
        public string LanguageLabel
        {
            get
            {
                if (entry.Practice?.LanguageSwitches is { Count: > 0 } switches)
                    return string.Join(" → ", switches.Path(entry.Record.Language).Select(l => l.DisplayName));
                if (entry.Language == entry.Record.Language) return entry.Record.Language.DisplayName;
                return $"{entry.Record.Language.DisplayName} → {entry.Language.DisplayName}";
            }
        }
    }
}

public static class ReportDocumentLanguage
{
    extension(ReportDocument document)
    {
        /// "Java", or "Python 3 → Java" when the editor was switched.
        public string LanguageLabel =>
            document.StartLanguage is { } start ? $"{start.DisplayName} → {document.Language.DisplayName}" : document.Language.DisplayName;

        /// "Also drafted in Python 3; the draft is in the session folder." Null without other drafts.
        public string? DraftsNote
        {
            get
            {
                if (document.OtherDrafts.Count == 0) return null;
                var names = string.Join(", ", document.OtherDrafts.Select(d => d.Language.DisplayName));
                return $"Also drafted in {names}; kept in the session folder, under drafts.";
            }
        }
    }
}
