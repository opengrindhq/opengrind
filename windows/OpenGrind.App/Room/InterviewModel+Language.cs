using OpenGrind.Core;

namespace OpenGrind.App;

/// Changing the editor's language mid-interview (docs/mac/ui.md § Changing language).
public sealed partial class InterviewModel : ILanguageSwitching
{
    public CodeLanguage Language => Drafts.Language;

    /// A Build round's project is in one language, as a Build practice room's is.
    public bool CanSwitchLanguage => IsLive && !IsRunningCode && !IsSwitchingLanguage && BuildFiles is null;

    /// The code on screen decides: the starter switches at once, the candidate's own code asks first (`EditorDrafts.Request`).
    public void RequestLanguage(CodeLanguage target)
    {
        if (!CanSwitchLanguage || target == Drafts.Language) return;
        // The solution on screen moves to the new language at once: nothing of theirs is on screen to ask about.
        if (SolutionShown is not null)
        {
            _ = ShowSolution(target);
            return;
        }
        _ = Request(target);
    }

    private async Task Request(CodeLanguage target)
    {
        var code = await CodeSource() ?? Drafts.Code(Drafts.Language);
        var decision = Drafts.Request(target, code);
        Changed(nameof(Drafts));
        if (decision is EditorDrafts.Decision.SwitchNow now) await PerformLanguageSwitch(now.Language, code);
    }

    public void ConfirmLanguageSwitch()
    {
        if (Drafts.Pending is not { } target || !CanSwitchLanguage) return;
        _ = Confirm(target);
    }

    private async Task Confirm(CodeLanguage target)
    {
        // Read again: the candidate may have typed while the strip was up.
        if (await CodeSource() is not { } code) return;
        await PerformLanguageSwitch(target, code);
    }

    public void CancelLanguageSwitch()
    {
        Drafts.Cancel();
        Changed(nameof(Drafts));
    }

    /// One file of code to put back: not a Build round's project, a Codebase round's or the teacher's code on screen.
    public bool OffersResetToStarter =>
        CanSwitchLanguage && SolutionShown is null && !Setup.Problem.IsDesign && !Setup.Problem.IsTalk && Setup.Problem.CodebaseRound is null;

    public void ResetToStarter()
    {
        if (!OffersResetToStarter) return;
        Editor.ReplaceCode(Drafts.Starter(Drafts.Language), new EditorCaret.Start());
        Editor.Focus();
        Log.Notice("Reset to the starter code");
    }

    /// Keeps `leaving` as the old language's draft, shows the new language's code with its highlighting, and tells the session through the
    /// editor queue, after any edit queued before it. `SetCode` raises the editor's version floor, so a change of the old document still in
    /// flight is dropped rather than reaching the engine as the new language's code.
    private async Task PerformLanguageSwitch(CodeLanguage target, string leaving)
    {
        if (!CanSwitchLanguage || target == Drafts.Language) return;
        IsSwitchingLanguage = true;
        try
        {
            // Help's switches are on the attempt's clock, as practice's are.
            var code = Drafts.SwitchTo(target, leaving, HelpHandover?.Clock?.Invoke() ?? Snapshot.Elapsed, Editor.Caret);
            Changed(nameof(Drafts));
            Editor.SetLanguage(target);
            await Editor.SetCode(code, Drafts.CaretFor(target, code));
            LastEditedCode = code;
            QueueLanguageSwitch(target, code, leaving);
            Log.Notice($"Language switched to {target.DisplayName}");
        }
        finally { IsSwitchingLanguage = false; }
    }
}
