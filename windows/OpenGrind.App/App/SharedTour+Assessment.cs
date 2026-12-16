using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The online assessment's stops, `<screen>:<coding id>+<app task id>`: the two parts are named so both apps draw the same questions.
/// Nothing calls a model or fetches the tests. Both parts' hidden tests come from a built catalog when `OPENGRIND_TOUR_CATALOG` names
/// one (its `q\<id>.json`, copied into the tour's data root); without it the sheet holds each part's page, and a hand-in judges the
/// examples. The assistant is the demo's, the run's clock is moved by the stop, and the Start check's key is a stand-in kept in memory.
public static partial class SharedTour
{
    /// A run a stop handed in for its picture only: its parts are deleted as the stop is left, so History shows the History stop's run.
    private static Guid? throwawayRun;
    /// The History stop's run, made once and kept for both appearances.
    private static Guid? keptRun;
    /// The stand-in keys the ready sheet stored, removed as the stop is left.
    private static readonly List<APIKeyAccount> standInKeys = [];

    /// `assessment-start` (the sheet with what a new computer is missing: the key, and the tests with Try again), `assessment-ready`
    /// (nothing missing: Start can be pressed), `assessment-part1` (part 1's room 6:12 in), `assessment-late` (3:20 left, the warning
    /// colour), `assessment-hand-in` (Submit part 1's question), `assessment-between` (the card between the parts), `assessment-part2`
    /// (part 2's room 11:05 in) and `assessment-history` (History after a whole run, part 1 on the reference solution).
    private static async Task<bool> OpenAssessment(string screen, string argument, AppModel app, List<string> notes)
    {
        var ids = argument.Split('+');
        if (ids.Length != 2 || app.Entry(ids[0]) is not { } coding || app.Entry(ids[1]) is not { } task
            || !AppModel.IsAssessmentCoding(coding) || !AppModel.IsAssessmentApp(task)
            // Questions the menu's pick could draw, so the pictures show what a person gets.
            || coding.Difficulty != AssessmentRunPick.Difficulty || task.Difficulty != AssessmentRunPick.Difficulty) return false;
        if (screen == "assessment-history" && keptRun is not null) return await ShowHistory(app);
        app.Go(AppModel.Section.History);
        app.Go(AppModel.Section.Home);
        if (!app.CanStartAssessmentRun()) return false;
        // The menu's sheet with the stop's two parts, filled before it is shown; its own fetch sees one going and waits.
        var sheet = new AssessmentRunSheet(coding, task) { IsFetching = true };
        var setup = new SetupModel(app, task, isRandom: true, kind: SessionKind.Practice, run: sheet);
        if (setup.Codebase is not { } codebase) return false;
        var (dossier, question) = Seed(ids, app);
        CodebaseQuestion? page = null;
        try { page = await app.LoadCodebaseQuestion(task.Id, fetch: false); } catch { }
        if ((question ?? page) is { } read) await app.ApplyStartLanguages(codebase, read);
        if (screen == "assessment-start") sheet.FetchFailed = true;
        else
        {
            if (dossier is null) try { dossier = await app.LoadDossier(coding.Id, fetch: false); } catch { }
            sheet.Part1Dossier = dossier;
            sheet.Part2Question = question ?? page;
        }
        if (screen == "assessment-ready") StoreStandInKeys(app);
        app.ReplaceSetup(setup);
        for (var i = 0; i < 50 && DemoAutoplay.Window?.Root.StartSheetContent is not { IsLoaded: true }; i++) await Task.Delay(100);
        if (DemoAutoplay.Window?.Root.StartSheetContent is not { IsLoaded: true }) notes.Add($"{screen}: the start sheet wasn't on screen after 5 s");
        if (screen is "assessment-start" or "assessment-ready") return true;

        var clock = new ManualClock();
        var factories = app.Factories;
        app.Factories = factories with { CodebaseAssistant = (_, chosen) => Task.FromResult<CodebaseAssistantModels?>(CodebaseDemoAssistant.Make(chosen, OpenGrind.LLM.ScriptedChatModel.Pacing.Instant, true)) };
        try
        {
            await app.BeginAssessmentRun(setup, clock);
            if (app.Practice is not { Assessment: { } run } practice) return false;
            for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
            switch (screen)
            {
                case "assessment-part1":
                    clock.Advance(6 * 60 + 12);
                    return true;
                case "assessment-late":
                    clock.Advance(45 * 60 - 200);
                    return true;
                case "assessment-hand-in":
                    clock.Advance(6 * 60 + 12);
                    run.IsConfirmingHandIn = true;
                    // The question is a dialog over the window: up once it has drawn.
                    for (var i = 0; i < 40 && OpenDialog(app) is null; i++) await Task.Delay(100);
                    return true;
            }
            if (screen == "assessment-history" && practice.Solution?.ReferencePython is { } reference)
            {
                await practice.Editor.SetCode(reference);
                practice.NoteCodeOnScreen(reference);
            }
            clock.Advance(6 * 60 + 12);
            await run.SubmitPart1();
            if (run.Stage != AssessmentRun.StageType.Between) return false;
            if (screen == "assessment-between")
            {
                throwawayRun = run.Id;
                return true;
            }
            app.StartAssessmentPart2();
            if (app.Practice is not { } part2 || !ReferenceEquals(part2.Assessment, run)) return false;
            for (var i = 0; i < 60 && !part2.Editor.IsReady && part2.Editor.LoadProblem is null; i++) await Task.Delay(250);
            clock.Advance(11 * 60 + 5);
            if (screen == "assessment-part2")
            {
                throwawayRun = run.Id;
                return true;
            }
            // End assessment: part 2's Submit runs its tests through the framework, then both parts are in History.
            await run.EndAssessment();
            if (run.Stage != AssessmentRun.StageType.Ended) return false;
            keptRun = run.Id;
            notes.Add($"{screen}: run {run.Id} saved");
            return await ShowHistory(app);
        }
        finally
        {
            app.Factories = factories;
        }
    }

    /// After an assessment stop: the hand-in question down, the run's clock stopped, the stand-in keys gone and a throwaway run deleted.
    private static async Task LeaveAssessment(AppModel app)
    {
        if (app.Practice?.Assessment is { } run)
        {
            run.IsConfirmingHandIn = false;
            run.Stop();
            await Task.Delay(600);
        }
        foreach (var account in standInKeys)
        {
            try { app.Keys.DeleteKey(account); } catch { }
            app.KeyController(account).Refresh();
        }
        standInKeys.Clear();
        if (throwawayRun is { } id)
        {
            throwawayRun = null;
            foreach (var entry in app.History.Where(e => e.Record.Run?.Id == id).ToList()) app.DeleteSession(entry.Id);
            _ = app.ReloadHistory();
            for (var i = 0; i < 40 && app.History.Any(e => e.Record.Run?.Id == id); i++) await Task.Delay(100);
        }
    }

    /// The dialog up over the window (Submit part 1's question), for its own picture.
    private static ContentDialog? OpenDialog(AppModel app) =>
        app.Practice?.Assessment is { IsConfirmingHandIn: true } && DemoAutoplay.Window?.Root.XamlRoot is { } root
            ? VisualTreeHelper.GetOpenPopupsForXamlRoot(root).Select(p => p.Child).OfType<ContentDialog>().FirstOrDefault()
            : null;

    private static async Task<bool> ShowHistory(AppModel app)
    {
        await EnsureSamples(app);
        app.Go(AppModel.Section.Home);
        app.Go(AppModel.Section.History);
        return true;
    }

    /// The assistant's keys as a person would have them, in the tour's own memory (a tour never reaches the credential store): the
    /// sheet's key row is satisfied, and nothing checks the key, since Start is never pressed.
    private static void StoreStandInKeys(AppModel app)
    {
        ModelRole[] roles = [ModelRole.Assistant, ModelRole.Thinker];
        foreach (var account in roles.Select(r => app.Settings.Models[r].Provider.KeyAccount).OfType<APIKeyAccount>().Distinct())
        {
            if (app.KeyController(account).IsKeyStored) continue;
            try { app.Keys.SetKey("tour-stand-in", account); } catch { continue; }
            app.KeyController(account).Refresh();
            standInKeys.Add(account);
        }
    }

    /// Both parts with their hidden tests, from the built catalog `OPENGRIND_TOUR_CATALOG` names, copied into the tour's data root.
    private static (ProblemDossier? Dossier, CodebaseQuestion? Question) Seed(string[] ids, AppModel app)
    {
        if (Environment.GetEnvironmentVariable("OPENGRIND_TOUR_CATALOG") is not { Length: > 0 } source) return (null, null);
        var folder = System.IO.Path.Combine(app.Paths.Root, "tour-catalog");
        var files = System.IO.Path.Combine(folder, "q");
        Directory.CreateDirectory(files);
        foreach (var id in ids)
        {
            var target = System.IO.Path.Combine(files, $"{id}.json");
            var from = System.IO.Path.Combine(source, "q", $"{id}.json");
            if (!File.Exists(target) && File.Exists(from)) File.Copy(from, target);
        }
        var library = new ProblemLibrary([folder]);
        ProblemDossier? dossier = null;
        CodebaseQuestion? question = null;
        try { dossier = library.Load(ids[0]); } catch { }
        try { question = library.CodebaseQuestion(ids[1]); } catch { }
        return (dossier, question);
    }
}
