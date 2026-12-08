// Ported whole: changing the editor's language in practice, in a Build room and in a Codebase room (a new attempt).
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Changing the editor's language in practice: the room's picker and drafts, with no session behind them (docs/mac/ui.md § Changing language).
public sealed partial class PracticeModel : ILanguageSwitching
{
    public CodeLanguage Language => Drafts.Language;

    /// A Codebase room's session is in one language, so another is a new attempt (`RestartCodebase`). The menu is off while help is on, whose
    /// session is tied to this attempt, and for a whole Interview, whose interviewer has the project in its language.
    public bool CanSwitchLanguage
    {
        get
        {
            if (IsFinished || IsRunningCode || IsSwitchingLanguage) return false;
            if (Codebase is not { } codebase) return true;
            return CodebaseInterview is null && !CodebaseHelpLive && !IsHelpOn && !codebase.IsSubmitting && !codebase.IsJudging
                && !codebase.Session.IsAsking && !codebase.Session.IsRunning && RestartCodebase is not null;
        }
    }

    /// An app task's languages are its frameworks: the room is in Spring Boot, not in Java.
    public string LanguageTitle(CodeLanguage language) =>
        Codebase?.Question.Frameworks.FirstOrDefault(f => f.Language == language)?.Title ?? language.DisplayName;

    /// A Build room has its files in the row below, so the tab says what it is rather than repeat one of them.
    public string? CodeTabFile => Build is null && Codebase is null ? null : "Code";

    /// The languages a Codebase project comes in; every other room offers what its starters do.
    public List<CodeLanguage> OfferedLanguages => Codebase?.Question.Languages ?? Drafts.Available;

    /// After work, another language starts the attempt over, so the menu and the bar say so.
    public bool LanguageStartsOver => Codebase is not null && HasWork;

    public void RequestLanguage(CodeLanguage target)
    {
        if (!CanSwitchLanguage || target == Drafts.Language) return;
        if (Codebase is not null)
        {
            _ = RequestCodebaseLanguage(target);
            return;
        }
        _ = Request(target);
    }

    private async Task Request(CodeLanguage target)
    {
        if (Build is { } build)
        {
            await SyncFilesFromPage();
            var decision = Drafts.Request(target, BuildCodeForSwitchDecision(build));
            Changed(nameof(Drafts));
            if (decision is EditorDrafts.Decision.SwitchNow now) await PerformBuildLanguageSwitch(now.Language);
            return;
        }
        var code = await CurrentCode();
        var asked = Drafts.Request(target, code);
        Changed(nameof(Drafts));
        if (asked is EditorDrafts.Decision.SwitchNow switchNow) await PerformLanguageSwitch(switchNow.Language, code);
    }

    public void ConfirmLanguageSwitch()
    {
        if (Drafts.Pending is not { } target || !CanSwitchLanguage) return;
        if (Codebase is not null)
        {
            _ = StartCodebaseOver(target);
            return;
        }
        _ = Confirm(target);
    }

    private async Task Confirm(CodeLanguage target)
    {
        if (Build is not null)
        {
            await PerformBuildLanguageSwitch(target);
            return;
        }
        var code = await CurrentCode();
        await PerformLanguageSwitch(target, code);
    }

    public void CancelLanguageSwitch()
    {
        Drafts.Cancel();
        Changed(nameof(Drafts));
    }

    /// One file of code to put back: not a Build or Codebase room's project.
    public bool OffersResetToStarter => Build is null && Codebase is null && !Problem.IsDesign && !Problem.IsTalk && CanSwitchLanguage;

    public void ResetToStarter()
    {
        if (!OffersResetToStarter) return;
        Editor.ReplaceCode(Drafts.Starter(Drafts.Language), new EditorCaret.Start());
        Editor.Focus();
        Log.Notice("Practice code reset to the starter");
    }

    /// A Codebase room's menu: before any work the new language opens at once; after work the bar asks first, since this practice is kept
    /// unfinished, to resume, and a new one begins.
    private async Task RequestCodebaseLanguage(CodeLanguage target)
    {
        if (Codebase is not { } codebase || !codebase.Question.Languages.Contains(target)) return;
        // An edit the page hasn't reported yet is work too.
        await SyncCodebaseFromPage();
        if (HasWork)
        {
            Drafts.AskToStartOver(target);
            Changed(nameof(Drafts));
        }
        else
        {
            await StartCodebaseOver(target);
        }
    }

    private async Task StartCodebaseOver(CodeLanguage target)
    {
        if (!CanSwitchLanguage) return;
        IsSwitchingLanguage = true;
        bool opened;
        try { opened = RestartCodebase is { } restart && await restart(target); }
        finally { IsSwitchingLanguage = false; }
        // The room stays open (its attempt couldn't be saved): the bar goes, and the reason is the app's problem banner.
        if (!opened) CancelLanguageSwitch();
    }

    private async Task PerformLanguageSwitch(CodeLanguage target, string leaving)
    {
        if (!CanSwitchLanguage || target == Drafts.Language) return;
        IsSwitchingLanguage = true;
        try
        {
            var code = Drafts.SwitchTo(target, leaving, AttemptTime, Editor.Caret);
            Changed(nameof(Drafts));
            Editor.SetLanguage(target);
            await Editor.SetCode(code, Drafts.CaretFor(target, code));
            NoteCodeOnScreen(code);
            Log.Notice($"Practice language switched to {target.DisplayName}");
        }
        finally { IsSwitchingLanguage = false; }
    }
}

public static class PracticeOutcomeLanguage
{
    extension(PracticeOutcome outcome)
    {
        /// The outcome with the attempt's final language and its switches, when there were any.
        public PracticeOutcome WithLanguage(EditorDrafts drafts)
        {
            if (drafts.Switches.Count == 0) return outcome;
            return outcome with { FinalLanguage = drafts.Language, LanguageSwitches = [.. drafts.Switches] };
        }
    }
}
