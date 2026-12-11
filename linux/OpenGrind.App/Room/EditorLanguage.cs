using OpenGrind.Core;
using OpenGrind.Runner;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The editor's language and a draft per language, for one interview or practice attempt (picker UI added in Task 2).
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
        if (target == Language) { Pending = null; return new Decision.Unchanged(); }
        if (IsEdited(codeOnScreen)) { Pending = target; return new Decision.Confirm(target); }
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
