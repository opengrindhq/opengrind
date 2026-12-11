using Avalonia.Controls;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The online assessment's stops, `<screen>:<coding id>+<app task id>`: nothing calls a model or fetches hidden tests unless
/// `OPENGRIND_TOUR_CATALOG` names a built catalog on disk.
public static partial class SharedTour
{
    private static Guid? throwawayRun;
    private static Guid? keptRun;
    private static readonly List<APIKeyAccount> standInKeys = [];

    private static async Task<bool> OpenAssessment(string screen, string argument, AppModel app, List<string> notes)
    {
        var ids = argument.Split('+');
        if (ids.Length != 2 || app.Entry(ids[0]) is not { } coding || app.Entry(ids[1]) is not { } task
            || !AppModel.IsAssessmentCoding(coding) || !AppModel.IsAssessmentApp(task)
            || coding.Difficulty != AssessmentRunPick.Difficulty || task.Difficulty != AssessmentRunPick.Difficulty) return false;
        if (screen == "assessment-history" && keptRun is not null) return await ShowHistory(app);
        app.Go(AppModel.Section.History);
        app.Go(AppModel.Section.Home);
        if (!app.CanStartAssessmentRun()) return false;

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
        for (var i = 0; i < 40 && tourWindow?.Root.StartSheetContent is not { } s; i++) await Task.Delay(100);
        if (screen is "assessment-start" or "assessment-ready") return true;

        var clock = new ManualClock();
        var factories = app.Factories;
        app.Factories = factories with { CodebaseAssistant = (_, chosen) => Task.FromResult<CodebaseAssistantModels?>(CodebaseDemoAssistant.Make(chosen, OpenGrind.LLM.ScriptedChatModel.Pacing.Instant, true)) };
        try
        {
            await app.BeginAssessmentRun(setup, clock);
            if (app.Practice is not { Assessment: { } run } practice) return false;
            if (WebPage.UseEmbeddedBrowser)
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
            if (WebPage.UseEmbeddedBrowser)
                for (var i = 0; i < 60 && !part2.Editor.IsReady && part2.Editor.LoadProblem is null; i++) await Task.Delay(250);
            clock.Advance(11 * 60 + 5);
            if (screen == "assessment-part2")
            {
                throwawayRun = run.Id;
                return true;
            }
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

    private static async Task<bool> ShowHistory(AppModel app)
    {
        await EnsureSamples(app);
        app.Go(AppModel.Section.Home);
        app.Go(AppModel.Section.History);
        return true;
    }

    private static async Task LeaveAssessment(AppModel app)
    {
        if (app.Practice?.Assessment is { } run)
        {
            run.IsConfirmingHandIn = false;
            run.Stop();
            await Task.Delay(250);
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
            foreach (var entry in app.History.Where(e => e.Record.Run?.Id == id).ToList())
                try { app.Store.Delete(entry.Id); } catch { }
            app.ReloadHistory();
            for (var i = 0; i < 30 && app.History.Any(e => e.Record.Run?.Id == id); i++) await Task.Delay(100);
        }
    }

    private static Control? OpenDialog(AppModel app)
    {
        if (app.Practice?.Assessment is not { IsConfirmingHandIn: true }) return null;
        return tourWindow?.Root.SheetLayer.Children.OfType<Control>().LastOrDefault(c => c.IsVisible);
    }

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

    private static (ProblemDossier? Dossier, CodebaseQuestion? Question) Seed(string[] ids, AppModel app)
    {
        if (Environment.GetEnvironmentVariable("OPENGRIND_TOUR_CATALOG") is not { Length: > 0 } source) return (null, null);
        var folder = Path.Combine(app.Paths.Root, "tour-catalog");
        var files = Path.Combine(folder, "q");
        Directory.CreateDirectory(files);
        foreach (var id in ids)
        {
            var target = Path.Combine(files, $"{id}.json");
            var from = Path.Combine(source, "q", $"{id}.json");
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
