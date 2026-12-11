using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// `--tour=<tour.json> --snapshots=<dir>`: runs `shared/tour.json`, the file macOS and Windows run too
/// so screenshots can be compared side by side across every library, settings, practice, interview,
/// learn, assessment, history, report, feed, and share stop.
public static partial class SharedTour
{
    public sealed record Stop(string Id, string Open, string? Theme, List<string>? Appearance);
    public sealed record TourFile(double Width, double Height, List<Stop> Stops);

    private static MainWindow? tourWindow;

    public static TourFile Read(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllBytes(path));
        var root = document.RootElement;
        var window = root.GetProperty("window");
        var stops = root.GetProperty("stops").EnumerateArray().Select(s => new Stop(
            s.GetProperty("id").GetString() ?? "",
            s.GetProperty("open").GetString() ?? "",
            s.TryGetProperty("theme", out var t) ? t.GetString() : null,
            s.TryGetProperty("appearance", out var a) ? [.. a.EnumerateArray().Select(x => x.GetString() ?? "")] : null)).ToList();
        return new TourFile(window.GetProperty("width").GetDouble(), window.GetProperty("height").GetDouble(), stops);
    }

    public static async Task Run(AppModel app, MainWindow window)
    {
        tourWindow = window;
        var notes = new List<string>();
        var directory = app.Options.SnapshotDirectory;
        if (app.Options.SharedTour is not { } path || directory is null)
        {
            Log.Error("--tour needs --snapshots=<dir> as well.");
            Shutdown();
            return;
        }
        TourFile file;
        try { file = Read(path); }
        catch (Exception e)
        {
            Log.Error($"--tour: {path} is not a readable tour file: {e.Message}");
            Shutdown();
            return;
        }
        Directory.CreateDirectory(directory);
        DemoAutoplay.Snapshots = directory;
        DemoAutoplay.Window = window;
        HomeArtClock.Still = true;
        var prevReduced = Motion.Reduced;
        Motion.SetReduced(true);
        for (var i = 0; i < 120 && (app.Repo is null || app.IsCatalogOpening); i++) await Task.Delay(250);
        await window.SetContentSizeExactly(file.Width, file.Height);
        await Task.Delay(400);
        notes.Add($"window content {window.Root.Bounds.Width} x {window.Root.Bounds.Height} DIPs (asked {file.Width} x {file.Height}), scale {window.RenderScaling}, cef={WebPage.UseEmbeddedBrowser}");
        var kept = (app.ColorTheme, app.Appearance);
        window.Root.ShowCaptionButtons(true);
        var underCaption = new List<string>();

        foreach (var stop in file.Stops)
        {
            app.ColorTheme = ColorTheme.All.FirstOrDefault(t => t.Id == stop.Theme) ?? ColorTheme.Default;
            foreach (var name in stop.Appearance ?? ["light", "dark"])
            {
                app.Appearance = name == "dark" ? AppAppearance.Dark : AppAppearance.Light;
                bool opened;
                try { opened = await Open(stop.Open, app, notes); }
                catch (Exception e)
                {
                    Log.Error($"{stop.Id}: {e}");
                    notes.Add($"{stop.Id}: {e.GetType().Name}: {e.Message}");
                    opened = false;
                }
                if (!opened)
                {
                    notes.Add($"{stop.Id}: skipped, {stop.Open} isn't on Linux yet");
                    break;
                }
                Log.Notice($"Tour: {stop.Id} opened");
                await Settle();
                if (name == (stop.Appearance?.FirstOrDefault() ?? "light"))
                    underCaption.AddRange(CaptionArea.Overlaps(window.Root).Select(o => $"{stop.Id}: {o}"));

                var picture = Path.Combine(directory, $"{stop.Id}-{name}.png");
                if (AccountSheets.Showing is { } sheet)
                {
                    await SaveSheetPair(window, picture, Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)file.Width, (int)file.Height, sheet,
                        sheet is OnboardingView ? ((int)OnboardingView.SheetWidth, (int)OnboardingView.SheetHeight) : null);
                    AccountSheets.Close();
                    await Task.Delay(250);
                }
                else if (SampleAccount.Popover(app) is { } popover)
                {
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height);
                    try
                    {
                        await WindowSnapshot.Save(popover, Path.Combine(directory, $"{stop.Id}-{name}-2.png"),
                            (int)Math.Ceiling(popover.Bounds.Width), (int)Math.Ceiling(popover.Bounds.Height));
                    }
                    catch (Exception e) { notes.Add($"{stop.Id}: the popover couldn't be drawn: {e.Message}"); }
                }
                else if ((OpenDialog(app) ?? SampleAccount.Alert(app)) is { } dialog)
                {
                    await SaveSheetPair(window, picture, Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)file.Width, (int)file.Height, dialog);
                }
                else if (app.HelpStart is not null && window.Root.HelpSheetContent is { } helpSheet)
                {
                    await SaveSheetPair(window, picture, Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)file.Width, (int)file.Height, helpSheet,
                        ((int)StartSheet.SheetWidth, (int)Math.Max(200, Math.Ceiling(helpSheet.Bounds.Height))));
                }
                else if (app.Setup is not null && window.Root.StartSheetContent is { } startSheet)
                {
                    await SaveSheetPair(window, picture, Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)file.Width, (int)file.Height, startSheet,
                        ((int)StartSheet.SheetWidth, (int)Math.Max(200, Math.Ceiling(startSheet.Bounds.Height))));
                }
                else
                {
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height);
                }
                app.LoadingHold = null;
                await LeaveRoom(app);
            }
        }

        Motion.SetReduced(prevReduced);
        app.ColorTheme = kept.ColorTheme;
        app.Appearance = kept.Appearance;
        await File.WriteAllTextAsync(Path.Combine(directory, "tour.txt"), string.Join("\n", notes) + "\n");
        window.Root.ShowCaptionButtons(false);
        underCaption.Insert(0, $"caption buttons {CaptionArea.ButtonsWidth:0.#} x {CaptionArea.Height} DIPs; under them:{(underCaption.Count == 0 ? " nothing" : "")}");
        await File.WriteAllTextAsync(Path.Combine(directory, "caption-check.txt"), string.Join("\n", underCaption) + "\n");
        await Task.Delay(200);
        Shutdown();
    }

    private static async Task SaveSheetPair(MainWindow window, string backdropPath, string sheetPath, int width, int height, Control sheet, (int W, int H)? size = null)
    {
        window.Root.SheetLayer.IsVisible = false;
        window.Root.Dim(true);
        await Task.Delay(120);
        await WindowSnapshot.Save(window.Root, backdropPath, width, height, dim: RootView.SheetDim);
        window.Root.Dim(false);
        window.Root.SheetLayer.IsVisible = true;
        await Task.Delay(50);
        var (w, h) = size ?? (sheet.Bounds.Width > 0
            ? ((int)Math.Ceiling(sheet.Bounds.Width), (int)Math.Ceiling(sheet.Bounds.Height))
            : ((int)StartSheet.SheetWidth, 560));
        await WindowSnapshot.Save(sheet, sheetPath, Math.Max(1, w), Math.Max(1, h));
    }

    private static async Task LeaveRoom(AppModel app)
    {
        DemoFailures.Scenario = DemoFailures.ScenarioType.None;
        LeaveShare(app);
        await SampleAccount.Dismiss(app);
        await LeaveAssessment(app);
        app.Defaults.Set(EditorPanelDefaults.LayoutKey, null);
        if (app.HelpStart is not null)
        {
            await app.CloseHelpStart();
            await Task.Delay(200);
        }
        if (app.Interview is { Result: not null })
        {
            app.LeaveRoomQuietly();
            await Task.Delay(250);
        }
        if (app.Interview is { } room)
        {
            room.IsLeaving = true;
            await room.Session.Discard();
            room.Close();
            app.ClearInterview();
            await Task.Delay(250);
        }
        if (app.Setup is not null)
        {
            app.CloseStartSheet();
            await Task.Delay(200);
        }
        if (app.SystemDesignPractice is not null)
        {
            await app.CloseSystemDesign();
            await Task.Delay(200);
        }
        if (app.Practice is { } practice)
        {
            if (practice.CodebaseHelp is not null) await app.TurnOffCodebaseHelp(practice);
            if (practice.CodebaseInterview is { } link) await link.Interview.Cancel();
            practice.Close();
            app.ClearPractice();
            await Task.Delay(200);
        }
    }

    private static Dictionary<string, string>? samples;

    private static async Task EnsureSamples(AppModel app)
    {
        if (samples is not null) return;
        var store = app.Store;
        samples = await Task.Run(() => ReportLookTour.SaveAllSamples(store));
        app.ReloadHistory();
        var last = samples.GetValueOrDefault("learn-short") ?? "";
        for (var i = 0; i < 80 && !app.History.Any(e => e.Id == last); i++) await Task.Delay(150);
    }

    internal static void ResetSamplesForTest()
    {
        samples = null;
        keptRun = null;
    }

    private static async Task Settle()
    {
        await Task.Delay(WebPage.UseEmbeddedBrowser ? 700 : 300);
        for (var i = 0; i < 40 && WebPage.Loading > 0; i++) await Task.Delay(150);
        await Dispatcher.UIThread.InvokeAsync(() => { });
        if (WebPage.UseEmbeddedBrowser) await Task.Delay(350);
    }

    private static async Task TourAutocomplete(PracticeModel practice, AppModel app)
    {
        app.UpdateSettings(p => p.Editor.Autocomplete = true);
        const string code = "def top_k_frequent(nums, k):\n    frequency = {}\n    for number in nums:\n        frequency[number] = frequency.get(number, 0) + 1\n    ranked = sorted(frequency, key=frequency.get, reverse=True)\n    return ranked[:k] + freq";
        await practice.Editor.SetCode(code);
        practice.NoteCodeOnScreen(code);
        await practice.Editor.TourTypeAtEnd("u");
        await Task.Delay(500);
    }

    internal static async Task<bool> Open(string target, AppModel app, List<string> notes)
    {
        var parts = target.Split(':', 2);
        var screen = parts[0];
        var argument = parts.Length > 1 ? parts[1] : "";
        if (app.SearchBox is not null) app.CloseSearch();
        QuestionTabRequest.Shared.TabValue = null;
        QuestionTabRequest.Shared.RevealsSolutions = false;
        QuestionTabRequest.Shared.OpensFullWindow = false;
        app.Go(screen == "history" ? AppModel.Section.Home : AppModel.Section.History);
        if (screen != "account") SampleAccount.Clear(app);
        app.ExploreScreenModel().Show("dsa");
        if (screen is "history" or "report") await EnsureSamples(app);

        switch (screen)
        {
            case "loading" or "loading-page":
                if (argument == "first-launch")
                {
                    app.LoadingHold = LoadingHold.FirstLaunch;
                    app.Go(AppModel.Section.Home);
                    return true;
                }
                app.LoadingHold = screen == "loading" ? LoadingHold.Pages : LoadingHold.Content;
                return await Open(argument, app, notes);
            case "history":
                app.Go(AppModel.Section.Home);
                app.Go(AppModel.Section.History);
                return true;
            case "share":
                app.Go(AppModel.Section.Home);
                app.Go(AppModel.Section.Share);
                return true;
            case "report":
            {
                if (samples?.GetValueOrDefault(argument) is not { Length: > 0 } id) return false;
                app.Go(AppModel.Section.Home);
                app.Go(AppModel.Section.History);
                if (HistoryPage.FromToken(id) is { } page) app.OpenHistoryPage(page);
                else app.OpenReport(id);
                await Task.Delay(400);
                return true;
            }
            case "step-board-sheet":
            {
                if (tourWindow?.Root.SheetLayer is not { } host) return false;
                var step = new LearnStep("Built from everyone a reader follows, a page reads hundreds of lists. How do you make a page one cheap read, and what does that cost when a post is written?", 277, 366, []);
                var dialog = new SheetDialog(host);
                dialog.Present(new StepBoardSheet(step, [], dialog.Hide, host.Bounds.Size));
                _ = dialog.ShowAsync();
                await Task.Delay(int.TryParse(Environment.GetEnvironmentVariable("OG_HOLD_SECONDS"), out var hold) ? hold * 1000 : 1200);
                dialog.Hide();
                notes.Add($"{screen}: shown");
                return true;
            }
            case "home":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Home);
                return true;
            case "explore":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Explore);
                return true;
            case "lists":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Lists);
                return true;
            case "list":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Lists);
                app.Open(new AppModel.Route.List(argument));
                return true;
            case "goal":
                app.Go(AppModel.Section.History);
                if (app.Progress.Goal is null) app.SetGoalOn("dsa-essential-150", "Interview prep", isFirstList: true);
                app.GoToGoal();
                return true;
            case "companies":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Companies);
                return true;
            case "feed":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Feed);
                return true;
            case "company":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Companies);
                var company = argument.Split(':');
                app.OpenCompany(company[0]);
                if (company.Length > 1 && CompanyScreen.TabNamed(company[1] switch { "questions" => "Questions", "posts" => "Posts", _ => "What to expect" }) is { } tab)
                    CompanyTourRequest.Asked = tab;
                return true;
            case "question":
            {
                var question = argument.Split(':', 2);
                var id = question[0];
                if (app.Entry(id) is null && app.SystemDesign.Listing(id) is null) return false;
                if (question.Length > 1)
                {
                    if ((question[1] == "window" ? QuestionTabRequest.Tab.Solutions : QuestionTabRequest.Parse(question[1])) is not { } requested) return false;
                    QuestionTabRequest.Shared.TabValue = requested;
                    QuestionTabRequest.Shared.RevealsSolutions = requested == QuestionTabRequest.Tab.Solutions;
                    QuestionTabRequest.Shared.OpensFullWindow = question[1] == "window";
                }
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(id);
                return true;
            }
            case "settings":
                if (RawEnum.Parse<SettingsPane>(argument) is not { } pane) return false;
                app.Go(AppModel.Section.History);
                app.ShowSettings(pane);
                return true;
            case "account":
                return SampleAccount.Show(argument, app);
            case "onboarding":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Home);
                app.IsOnboardingPresented = true;
                return true;
            case "search":
                app.Go(AppModel.Section.Explore);
                app.OpenSearch();
                if (app.SearchBox is not { } box) return false;
                box.Text = argument;
                return true;
            case "start":
                if (app.Entry(argument) is null) return false;
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(argument);
                app.StartSession(argument, SessionKind.Practice);
                if (app.Setup is { } setup) setup.Kind = SessionKind.Practice;
                for (var i = 0; i < 30 && tourWindow?.Root.StartSheetContent is null; i++) await Task.Delay(50);
                return app.Setup is not null;
            case "practice":
            case "practice-run":
            case "practice-passed":
            case "practice-autocomplete":
            {
                var pieces = argument.Split(':');
                var id = pieces[0];
                var language = pieces.Length > 1 && RawEnum.Parse<CodeLanguage>(pieces[1]) is { } other ? other : CodeLanguage.Python;
                if (app.Entry(id) is null) return false;
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(id);
                ProblemDossier dossier;
                try { dossier = await app.LoadDossier(id, fetch: false); } catch { return false; }
                app.EnterPractice(dossier, dossier.Sql is not null && pieces.Length == 1 ? CodeLanguage.Sql : language, false);
                if (app.Practice is not { } practice) return false;
                if (WebPage.UseEmbeddedBrowser)
                {
                    for (var i = 0; i < 80 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
                    var current = await practice.Editor.CurrentCode();
                    notes.Add($"{target}: cef editorReady={practice.Editor.IsReady}, loadProblem={practice.Editor.LoadProblem ?? "none"}, codeLen={current?.Length ?? -1}");
                }
                if (screen == "practice-passed")
                {
                    string? code = language == CodeLanguage.Python ? practice.Solution?.ReferencePython : null;
                    if (code is null)
                    {
                        var question = await app.LoadCatalogQuestion(id, fetch: false);
                        var solution = new ApproachSolution(question, dossier);
                        var approach = solution.Approaches.FirstOrDefault(a => a.Optimal) ?? solution.Approaches.LastOrDefault();
                        code = approach?.Code.GetValueOrDefault(RawEnum.Of(language));
                    }
                    if (code is not null)
                    {
                        await practice.Editor.SetCode(code);
                        practice.NoteCodeOnScreen(code);
                    }
                }
                if (screen == "practice-autocomplete")
                {
                    await TourAutocomplete(practice, app);
                }
                else if (screen != "practice")
                {
                    practice.Run();
                    for (var i = 0; i < 400 && (practice.Runs == 0 || practice.IsRunningCode); i++) await Task.Delay(200);
                    notes.Add($"{target}: {practice.RunSummary?.Headline ?? "no run"}");
                }
                return true;
            }
            case "design-practice":
            {
                if (app.SystemDesign.Listing(argument) is null) return false;
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(argument);
                app.OpenSystemDesign(argument);
                if (app.SystemDesignPractice is not { } design) return false;
                for (var i = 0; i < 40 && design.Content is SystemDesignPractice.ContentType.Loading; i++) await Task.Delay(100);
                if (WebPage.UseEmbeddedBrowser)
                {
                    for (var i = 0; i < 80 && !design.Board.IsReady && design.Board.LoadProblem is null; i++) await Task.Delay(250);
                    var state = await design.Board.PageState();
                    var snap = await design.Board.CurrentSnapshot();
                    notes.Add($"{target}: cef boardReady={design.Board.IsReady}, loadProblem={design.Board.LoadProblem ?? "none"}, state={state}, pngBytes={snap?.Png.Length ?? 0}");
                }
                return true;
            }
            case "help":
            {
                if (app.Entry(argument) is null) return false;
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(argument);
                ProblemDossier dossier;
                try { dossier = await app.LoadDossier(argument, fetch: false); } catch { return false; }
                app.EnterPractice(dossier, CodeLanguage.Python, false);
                if (app.Practice is not { } practice) return false;
                if (WebPage.UseEmbeddedBrowser)
                    for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
                app.AskForHelp(practice);
                for (var i = 0; i < 30 && tourWindow?.Root.HelpSheetContent is null; i++) await Task.Delay(50);
                return app.HelpStart is not null;
            }
            case "interview":
            case "interview-voice":
            case "interview-voice-live":
            case "learn":
            case "learn-board":
            case "design":
            case "learn-walkthrough":
            case "learn-walkthrough-voice-live":
            case "learn-code-step":
            case "failure":
            case "interview-report":
            case "board-tour":
                return await OpenRoom(screen, argument, app, notes);
            case "codebase":
            case "codebase-ai":
            case "codebase-reading":
            case "codebase-help":
            case "codebase-search":
            case "codebase-goto":
            case "codebase-readme":
            case "codebase-context":
            case "codebase-usages":
            case "codebase-definition":
            case "codebase-changes":
            case "codebase-diff":
            case "codebase-output":
            case "codebase-console":
                return await OpenCodebase(screen, argument, app, notes);
            case "codebase-interview":
                return await OpenCodebaseInterview(argument, app, notes);
            case "codebase-resume-start":
            case "codebase-resumed":
                return await OpenKeptCodebase(screen, argument, app, notes);
            case "assessment-start":
            case "assessment-ready":
            case "assessment-part1":
            case "assessment-late":
            case "assessment-hand-in":
            case "assessment-between":
            case "assessment-part2":
            case "assessment-history":
                return await OpenAssessment(screen, argument, app, notes);
            case "share-step":
            case "share-done":
                return await OpenShare(screen == "share-done" ? "done" : argument, app);
            case "share-prompt":
                return await OpenSharePrompt(app);
            case "share-notices":
                return await OpenShareNotices(app);
            default:
                return false;
        }
    }

    // MARK: - Codebase tour helpers

    internal static string MakeTourChanges(PracticeModel practice, CodebaseRoom codebase)
    {
        var changed = codebase.Files.ActiveFile;
        var comment = codebase.Session.Language == CodeLanguage.Python ? "#" : "//";
        var lines = (codebase.Files.Project.Files.GetValueOrDefault(changed) ?? "").Split('\n').ToList();
        var at = Math.Min(2, lines.Count - 1);
        lines[at] += $"  {comment} checked";
        lines.Insert(Math.Min(at + 4, lines.Count), $"{comment} Two visits can't share a time.");
        var text = string.Join("\n", lines);
        practice.Editor.SetFileText(changed, text);
        practice.HandleEditorEvent(new EditorController.Event.FileChange(changed, text));
        var folder = string.Join("/", changed.Split('/')[..^1]);
        var inFolder = codebase.Files.Project.Files.Keys
            .Where(p => p != changed && p != codebase.Files.Entry && !codebase.Session.ReadOnly.Contains(p) && (folder.Length == 0 || p.StartsWith(folder + "/", StringComparison.Ordinal)))
            .OrderBy(p => p.Split('/').Length).ThenBy(p => p, StringComparer.Ordinal).ToList();
        practice.CreateFile("Notes", folder.Length == 0 ? null : folder);
        if (inFolder.FirstOrDefault() is { } gone) practice.DeleteItem(gone);
        practice.ShowFile(changed);
        return changed;
    }

    private static CodebaseFailureNote? FirstFailure(CodebaseRoom codebase)
    {
        if (codebase.Session.LastRun is not { } run) return null;
        if (run.Report is { } report)
            return CodebaseAppRun.Output(report, [.. run.Dossier.Tests.Where(t => t.Visible)], codebase.Session.Language)
                .FirstOrDefault(l => l.Kind == CodebaseAppRun.Line.KindType.Failed) is { } failed ? CodebaseFailureNote.Of(failed) : null;
        return CodebaseRoom.Rows(run, codebase.Question, codebase.Session.Language).SelectMany(CodebaseOutput.Failing).FirstOrDefault() is { } test
            ? CodebaseRoom.FailureNote(test) : null;
    }

    private static async Task<bool> OpenKeptCodebase(string screen, string id, AppModel app, List<string> notes)
    {
        if (!await OpenCodebase("codebase-ai", id, app, notes) || app.Practice is not { } practice) return false;
        await practice.SyncCodebaseFromPage();
        if (!practice.KeepCodebaseNow() || practice.KeptDirectory is null)
        {
            notes.Add($"{screen}:{id}: the practice wasn't kept");
            return false;
        }
        practice.Close();
        app.ClearPractice();
        app.ReloadHistory();
        if (await app.KeptCodebase(id) is not { } kept) return false;
        if (screen == "codebase-resume-start")
        {
            app.Go(AppModel.Section.Explore);
            app.OpenQuestion(id);
            app.StartSession(id, SessionKind.Practice);
            if (app.Setup is { } setup) setup.Kind = SessionKind.Practice;
            for (var i = 0; i < 80 && app.Setup?.Codebase?.Kept is null; i++) await Task.Delay(100);
            return app.Setup?.Codebase?.Kept is not null;
        }
        CodebaseQuestion question;
        try { question = await app.LoadCodebaseQuestion(id, fetch: false); } catch { return false; }
        var factories = app.Factories;
        var isApp = question.IsApp;
        app.Factories = factories with { CodebaseAssistant = (_, chosen) => Task.FromResult<CodebaseAssistantModels?>(CodebaseDemoAssistant.Make(chosen, OpenGrind.LLM.ScriptedChatModel.Pacing.Instant, isApp)) };
        try
        {
            await app.EnterCodebase(question, kept.Format, CodebaseAssistantModel.Fast, kept: kept);
        }
        catch (Exception error)
        {
            notes.Add($"{screen}:{id}: the kept practice didn't open: {error.Message}");
            return false;
        }
        finally { app.Factories = factories; }
        if (app.Practice is not { } resumed) return false;
        if (WebPage.UseEmbeddedBrowser)
            for (var i = 0; i < 60 && !resumed.Editor.IsReady && resumed.Editor.LoadProblem is null; i++) await Task.Delay(250);
        await Task.Delay(400);
        return true;
    }

    private static async Task<bool> OpenCodebase(string screen, string id, AppModel app, List<string> notes)
    {
        if (app.Entry(id) is not { IsCodebase: true } entry) return false;
        var withAI = screen is "codebase-ai" or "codebase-context";
        var format = withAI ? CodebaseFormat.InheritedProject : screen == "codebase-reading" ? CodebaseFormat.CodeReading : CodebaseFormat.OnYourOwn;
        if (!entry.CodebaseFormats.Contains(format))
        {
            notes.Add($"{screen}:{id}: the question has no {format.Title} format");
            return false;
        }
        app.Go(AppModel.Section.Explore);
        app.OpenQuestion(id);
        CodebaseQuestion question;
        try { question = await app.LoadCodebaseQuestion(id, fetch: false); }
        catch (Exception error)
        {
            notes.Add($"{screen}:{id}: the question wasn't read: {error.Message}");
            return false;
        }
        var factories = app.Factories;
        var isApp = question.IsApp;
        app.Factories = factories with { CodebaseAssistant = (_, chosen) => Task.FromResult<CodebaseAssistantModels?>(CodebaseDemoAssistant.Make(chosen, OpenGrind.LLM.ScriptedChatModel.Pacing.Instant, isApp)) };
        try
        {
            try { await app.EnterCodebase(question, format, CodebaseAssistantModel.Fast); }
            catch (Exception error)
            {
                notes.Add($"{screen}:{id}: the room didn't open: {error.Message}");
                return false;
            }
            if (app.Practice is not { Codebase: { } codebase } practice) return false;
            codebase.ShowsKickoff = false;
            if (WebPage.UseEmbeddedBrowser)
                for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
            if (withAI)
            {
                codebase.Prompt = question.IsApp ? "Where does a booking request start?" : "What does set do when a cell changes?";
                practice.AskAssistant();
                for (var i = 0; i < 200 && codebase.Session.Chat.LastOrDefault()?.State is not CodebaseChatTurn.StateType.Done; i++) await Task.Delay(100);
            }
            if (screen is "codebase-output" or "codebase-console")
            {
                var edit = PrintEdit(codebase.Session.Language);
                var text = edit is { } e ? codebase.Session.Project.Files.GetValueOrDefault(e.File) : null;
                var at = text?.IndexOf(edit!.Value.After, StringComparison.Ordinal) ?? -1;
                if (edit is null || text is null || at < 0)
                {
                    notes.Add($"{screen}:{id}: no place for the print");
                    return false;
                }
                var printed = text.Insert(at + edit.Value.After.Length, edit.Value.Line);
                practice.StartCodebaseRun(edit.Value.File, printed);
                for (var i = 0; i < 400 && (practice.Runs == 0 || practice.IsRunningCode); i++) await Task.Delay(200);
                if (codebase.Session.LastRun is not { Report: { } report } run) return false;
                if (screen == "codebase-console") codebase.ShowsConsole = true;
                else if (CodebaseAppRun.Output(report, run.Dossier.Tests.Where(t => t.Visible).ToList(), codebase.Session.Language)
                    .FirstOrDefault(l => l.Output is not null) is { } printing)
                    codebase.OpenOutputs = [printing.Title];
                await Task.Delay(300);
            }
            else if (screen is not ("codebase-reading" or "codebase-search" or "codebase-goto" or "codebase-readme" or "codebase-usages"
                or "codebase-definition" or "codebase-changes" or "codebase-diff"))
            {
                practice.Run();
                for (var i = 0; i < 400 && (practice.Runs == 0 || practice.IsRunningCode); i++) await Task.Delay(200);
            }
            if (withAI && codebase.Session.Chat.LastOrDefault()?.Reply.Text is { } reply
                && CodebaseCitation.Find(reply, codebase.Session.Project.Files.Keys).LastOrDefault(c => c.First is not null) is { } cited)
            {
                practice.OpenAssistantCitation(cited);
                await Task.Delay(300);
            }
            if (screen == "codebase-context")
            {
                if (FirstFailure(codebase) is { } note) practice.AskAboutFailure(note);
                var paths = codebase.Session.Project.Files.Keys.Order(StringComparer.Ordinal).ToList();
                if (codebase.Context.Picks("controller", paths).FirstOrDefault() is { } file) codebase.ChangeContext(c => c.Add(file));
                codebase.Prompt += (codebase.Prompt.Length == 0 ? "" : " ") + "@repo";
                await Task.Delay(400);
            }
            if (screen == "codebase-reading" && codebase.QuestionIDs.FirstOrDefault() is { } first)
            {
                codebase.ChooseTab(CodebaseTaskTab.Questions);
                codebase.SetDraft(first, "Typed here, not submitted yet.");
                if (codebase.QuestionIDs.Count > 1) codebase.OpenCard(codebase.QuestionIDs[1]);
                await Task.Delay(250);
            }
            if (screen == "codebase-search")
            {
                practice.ShowProjectSearch();
                practice.Finder.Query = "overlap";
                await practice.SearchProject();
                if (practice.Finder.Results.Files.FirstOrDefault() is { } file && file.Matches.FirstOrDefault() is { } match)
                {
                    practice.Finder.Opened = $"{file.Path}:{match.Line}";
                    practice.OpenMatch(file.Path, match);
                }
                await Task.Delay(400);
            }
            if (screen == "codebase-readme")
            {
                practice.ShowFile(codebase.Files.Entry);
                await Task.Delay(500);
            }
            if (screen == "codebase-goto")
            {
                practice.Finder.QuickQuery = "appser";
                practice.Finder.QuickOpenShown = true;
                await Task.Delay(400);
            }
            if (screen is "codebase-usages" or "codebase-definition")
            {
                var files = codebase.Session.Project.Files;
                var usages = screen == "codebase-usages";
                var place = usages ? FirstName(files, ["time_range", "timerange", "time-range"], @"\b(overlaps)\(")
                    : FirstName(files, ["services/appointments", "service/appointmentservice"], @"\.(\w*[oO]verlaps)\(");
                if (place is null)
                {
                    notes.Add($"{screen}:{id}: no file to start from among {string.Join(", ", files.Keys.Take(6))}");
                    return false;
                }
                practice.ShowFile(place.Path);
                practice.Editor.SelectMatch(place.Path, place.Line, place.Column, 0);
                await Task.Delay(400);
                if (usages)
                {
                    practice.Editor.FindUsages();
                    for (var i = 0; i < 40 && practice.Finder.UsagesOf is null; i++) await Task.Delay(100);
                }
                else
                {
                    practice.Editor.GoToDefinition();
                    for (var i = 0; i < 40 && codebase.Files.ActiveFile == place.Path; i++) await Task.Delay(100);
                }
                await Task.Delay(500);
            }
            if (screen is "codebase-changes" or "codebase-diff")
            {
                var changed = MakeTourChanges(practice, codebase);
                if (screen == "codebase-diff")
                {
                    practice.ShowChanges();
                    practice.OpenDiff(changed);
                }
                await Task.Delay(400);
            }
            if (screen == "codebase-help")
            {
                for (var i = 0; i < 40 && codebase.HelpRound is null; i++) await Task.Delay(100);
                app.AskForHelp(practice);
                if (app.HelpStart is null) return false;
            }
            notes.Add($"{screen}:{id}: run {practice.Runs}, {codebase.Session.Chat.Count} turns, {codebase.Session.LastRun?.Result.Summary ?? "no run"}");
            return true;
        }
        finally
        {
            app.Factories = factories;
        }
    }

    internal static CodePlace? FirstName(IReadOnlyDictionary<string, string> files, string[] pathHas, string pattern)
    {
        var regex = new Regex(pattern);
        foreach (var path in files.Keys.Order(StringComparer.Ordinal).Where(p => pathHas.Any(p.ToLowerInvariant().Contains)))
        {
            var lines = CodebaseLookup.Lines(files[path]);
            for (var index = 0; index < lines.Count; index++)
            {
                var match = regex.Match(lines[index]);
                if (match.Success) return new CodePlace(path, index + 1, match.Groups[1].Index);
            }
        }
        return null;
    }

    internal static (string File, string After, string Line)? PrintEdit(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => ("clinic/queries/appointments.py", "\"\"\"The doctor's visits that aren't cancelled and share some time with [start, end).\"\"\"\n",
            "    print(f\"doctor_overlaps(doctor={doctor_id}, start={start}, end={end})\")\n"),
        CodeLanguage.JavaScript => ("src/repositories/appointments.js", "  async doctorOverlaps(doctorId, start, end) {\n",
            "    console.log('doctorOverlaps', { doctorId, start, end });\n"),
        CodeLanguage.Java => ("src/main/java/com/example/clinic/service/AppointmentService.java", "        Doctor doctor = doctorService.find(request.doctorId());\n",
            "        System.out.println(\"book: doctor \" + doctor.getId() + \" at \" + request.startsAt());\n"),
        _ => null,
    };

    internal static async Task<bool> OpenCodebaseInterview(string id, AppModel app, List<string> notes)
    {
        if (app.Entry(id) is not { IsCodebase: true } entry || !entry.CodebaseFormats.Contains(CodebaseFormat.InheritedProject))
        {
            notes.Add($"codebase-interview:{id}: no Inherited project format");
            return false;
        }
        app.Go(AppModel.Section.Explore);
        app.OpenQuestion(id);
        var factories = app.Factories;
        var isApp = entry.Topics.FirstOrDefault()?.StartsWith("apps/", StringComparison.Ordinal) == true;
        app.Factories = factories with
        {
            CodebaseAssistant = (_, chosen) => Task.FromResult<CodebaseAssistantModels?>(CodebaseDemoAssistant.Make(chosen, OpenGrind.LLM.ScriptedChatModel.Pacing.Instant, isApp)),
            SessionServices = (_, setup) => DemoServices(app, setup),
        };
        try
        {
            app.StartSession(id, SessionKind.Interview);
            if (app.Setup is not { } setup || app.CodebaseStart is not { } sheet) return false;
            setup.Kind = SessionKind.Interview;
            sheet.Kind = SessionKind.Interview;
            sheet.Format = CodebaseFormat.InheritedProject;
            sheet.Mode = IOMode.Text;
            app.StartCodebaseInterviewFromSheet(sheet);
            for (var i = 0; i < 600 && app.Practice?.CodebaseInterview is null && sheet.Failure is null; i++) await Task.Delay(100);
            if (app.Practice is not { CodebaseInterview: { } link } practice)
            {
                notes.Add($"codebase-interview:{id}: {sheet.Failure ?? "no room"}");
                return false;
            }
            if (WebPage.UseEmbeddedBrowser)
                for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
            int Said() => link.Lines.Count(l => l.Speaker == Speaker.Interviewer);
            for (var i = 0; i < 300 && Said() == 0; i++) await Task.Delay(100);
            var before = Said();
            link.Draft = "I'll read the brief, then the file it names.";
            link.Send();
            for (var i = 0; i < 300 && Said() <= before; i++) await Task.Delay(100);
            link.PreviewMode = IOMode.Voice;
            await Task.Delay(400);
            notes.Add($"codebase-interview:{id}: {link.Lines.Count} lines, {link.Plan?.StepLine ?? "no plan"}");
            return true;
        }
        finally
        {
            app.Factories = factories;
        }
    }

    internal static async Task<bool> OpenRoom(string screen, string id, AppModel app, List<string> notes)
    {
        var design = screen is "design" or "learn-walkthrough" or "learn-walkthrough-voice-live";
        if (design ? app.SystemDesign.Listing(id) is not { HasRooms: true } : app.Entry(id) is null) return false;
        var kind = screen is "learn" or "learn-board" or "learn-code-step" || design ? SessionKind.Learn : SessionKind.Interview;
        var voice = screen is "interview-voice-live" or "learn-walkthrough-voice-live";
        app.Go(AppModel.Section.Explore);
        app.OpenQuestion(id);
        if (voice && Environment.GetEnvironmentVariable("OG_SPEECH_DOWNLOAD") == "1")
        {
            var started = DateTime.UtcNow;
            app.StartVoiceDownload();
            for (var i = 0; i < 7200 && app.MissingVoiceModels().Count > 0; i++) await Task.Delay(500);
            var left = app.MissingVoiceModels();
            notes.Add($"voice models: {(left.Count == 0 ? "downloaded" : "STILL MISSING " + string.Join(", ", left))} in {(DateTime.UtcNow - started).TotalSeconds:0} s; voice state {app.SpeechDownloads.Voice}");
            if (left.Count > 0) return false;
        }
        var factories = app.Factories;
        app.Factories = factories with { SessionServices = (_, setup) => DemoServices(app, setup) };
        try
        {
            DemoFailures.Scenario = screen == "failure" ? DemoFailures.ScenarioType.FailingInterview : DemoFailures.ScenarioType.None;
            if (design)
            {
                app.StartSystemDesignSession(id, kind);
                for (var i = 0; i < 50 && app.Setup is null; i++) await Task.Delay(100);
            }
            else app.StartSession(id, kind);
            if (app.Setup is not { } setup) return false;
            setup.Kind = kind;
            setup.Mode = voice ? IOMode.Voice : IOMode.Text;
            setup.Teaching = screen is "learn-walkthrough" or "learn-walkthrough-voice-live" or "learn-code-step" ? TeachingStyle.Walkthrough : TeachingStyle.Socratic;
            _ = setup.Start();
            for (var i = 0; i < 600 && app.Interview is null; i++)
            {
                await Task.Delay(100);
                if (setup.Stage is SetupModel.StageType.Ready) _ = setup.StartAnyway();
                else if (setup.Stage is SetupModel.StageType.Failed) break;
            }
            if (app.Interview is not { } room) return false;
            for (var i = 0; i < 300 && !room.Snapshot.ProblemRevealed; i++) await Task.Delay(100);
            if (WebPage.UseEmbeddedBrowser)
            {
                for (var i = 0; i < 120 && !room.Editor.IsReady && room.Editor.LoadProblem is null; i++) await Task.Delay(250);
                if (design)
                    for (var i = 0; i < 120 && !room.Board.IsReady && room.Board.LoadProblem is null; i++) await Task.Delay(250);
            }
            await Task.Delay(WebPage.UseEmbeddedBrowser ? 800 : 250);
            int Lines() => room.Snapshot.Transcript.Count(t => t.Speaker == Speaker.Interviewer && t.End is not null);
            async Task Say(string text)
            {
                var before = Lines();
                room.Draft = text;
                room.Send();
                for (var i = 0; i < 600 && Lines() <= before && room.IsLive && room.TalkerFailure is null; i++) await Task.Delay(100);
            }
            switch (screen)
            {
                case "interview-report":
                    await Say("Can the array have duplicates?");
                    await Say("I'd keep a map from each value to its index and look up the complement in one pass.");
                    room.End();
                    for (var i = 0; i < 600 && room.Result is null; i++) await Task.Delay(100);
                    if (room.IsAskingForReport) await room.ChooseWriteReport();
                    for (var i = 0; i < 600 && room.ReportDocument is null; i++) await Task.Delay(100);
                    notes.Add($"interview-report:{id}: result {(room.Result is null ? "none" : "kept")}, report {(room.ReportDocument is null ? "NOT opened" : "opened")}");
                    break;
                case "interview-voice-live":
                    for (var i = 0; i < 1200 && Lines() < 3 && room.IsLive; i++) await Task.Delay(100);
                    break;
                case "interview":
                case "interview-voice":
                    await Say("Can the array have duplicates?");
                    await Say("I'd keep a map from each value to its index and look up the complement in one pass.");
                    if (screen == "interview-voice") room.PreviewMode = IOMode.Voice;
                    break;
                case "learn":
                case "learn-board":
                    await Say("It wants two numbers that add up to the target.");
                    await Say("I'd try every pair of numbers and check their sum.");
                    await Say("That's n squared pairs, and I keep looking at the same numbers.");
                    if (screen == "learn-board") EditorPanelCommands.SetLayout(PanelLayout.Stacked);
                    break;
                case "board-tour":
                    await DemoAutoplay.BoardTour(room, app, "room", RoomDefaults.ShowInterviewerKey);
                    break;
                case "learn-walkthrough":
                    await DemoLearnTour.WalkThrough(room);
                    break;
                case "learn-walkthrough-voice-live":
                {
                    string State() => $"interviewer {room.Snapshot.Interviewer}, engine paused {room.Snapshot.IsPaused}, learner's pause {room.IsPausedByLearner}, Go on {room.CanGoOn}, walks {room.WalksNow}, covered {room.IsRoomCovered}";
                    for (var i = 0; i < 600 && room.Snapshot.Interviewer != InterviewerState.Speaking; i++) await Task.Delay(100);
                    await Task.Delay(1500);
                    notes.Add($"{screen}: before Pause: {State()}");
                    room.PauseLesson();
                    await Task.Delay(2000);
                    notes.Add($"{screen}: 2 s after Pause: {State()}");
                    room.GoOn();
                    for (var i = 0; i < 100 && room.Snapshot.Interviewer != InterviewerState.Speaking; i++) await Task.Delay(100);
                    notes.Add($"{screen}: after Go on: {State()}");
                    break;
                }
                case "learn-code-step":
                    await DemoLearnTour.WalkToCode(room);
                    break;
                case "design":
                    await Say("It wants a short link for any long address.");
                    await Say("I'd store each link under a short code in a key value store.");
                    await Say("Most of the traffic is people opening links, so reads dominate.");
                    break;
                case "failure":
                    await Say("Can the input be empty?");
                    for (var i = 0; i < 200 && room.ThinkerFailure is null; i++) await Task.Delay(100);
                    room.Draft = "I'd keep a running best and extend it in one pass.";
                    room.Send();
                    for (var i = 0; i < 200 && room.TalkerFailure is null; i++) await Task.Delay(100);
                    break;
            }
            await Task.Delay(WebPage.UseEmbeddedBrowser ? 1200 : 350);
            if (screen == "design" && WebPage.UseEmbeddedBrowser) await DemoAutoplay.SavePage(room.Board, "design-room-page");
            notes.Add($"{screen}:{id}: {room.Snapshot.Transcript.Count} lines, phase {room.Snapshot.Phase}");
            if (screen is "design" or "learn-board" or "learn")
                notes.Add($"{screen}:{id}: board page {await room.Board.PageState()}, drawn by the teacher {room.Snapshot.BoardDrawings.Count}, view {room.Board.WebView?.Bounds.Width:0} x {room.Board.WebView?.Bounds.Height:0}");
            return true;
        }
        finally
        {
            app.Factories = factories;
        }
    }

    internal static SessionServices DemoServices(AppModel app, InterviewSetup setup) =>
        new(new SessionServices.ModelsSource.Provided(DemoFailures.Models(setup.Problem, setup.Language, setup.IsLearn, setup.Board, setup.Walks)),
            speech: setup.Mode == IOMode.Text ? null : app.Speech(), runner: app.Runner, store: app.Store, baseEngineSettings: DemoInterview.EngineSettings, modelCheck: DemoFailures.ModelCheck,
            modelSwitch: DemoFailures.ModelSwitch(setup.Problem, setup.Language, setup.Board));

    private static void Shutdown()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            Dispatcher.UIThread.Post(() => desktop.Shutdown());
    }
}
