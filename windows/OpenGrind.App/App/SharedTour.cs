// Ported in part: the tour's file, its window size, themes, appearances and pictures, and the stops whose screens are on Windows (home, explore,
// search, companies, company, feed, lists, list:<id>, goal, question, settings, onboarding, Practice's start, practice, practice-run and
// practice-passed, practice-autocomplete, the rooms' interview, learn, learn-board, design, failure and help, and an online assessment's stops).
// Every other stop is skipped and listed in tour.txt until its screen is ported.
using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// `--tour=<tour.json> --snapshots=<dir>`: the stops of `shared/tour.json`, the file the Mac app runs too so the two can be put side by
/// side. Each stop is opened through the app's real navigation, drawn once per appearance as `<id>-<appearance>.png`, and then the app
/// quits. It runs on a data root of its own (`LaunchOptions`) and starts, sends and calls nothing but the catalog's own check.
public static partial class SharedTour
{
    public sealed record Stop(string Id, string Open, string? Theme, List<string>? Appearance);
    public sealed record TourFile(double Width, double Height, List<Stop> Stops);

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

    private static MainWindow? tourWindow;

    public static async Task Run(AppModel app, MainWindow window)
    {
        tourWindow = window;
        var notes = new List<string>();
        var directory = app.Options.SnapshotDirectory;
        if (app.Options.SharedTour is not { } path || directory is null)
        {
            Log.Error("--tour needs --snapshots=<dir> as well.");
            Microsoft.UI.Xaml.Application.Current.Exit();
            return;
        }
        TourFile file;
        try { file = Read(path); }
        catch (Exception e)
        {
            Log.Error($"--tour: {path} is not a readable tour file: {e.Message}");
            Microsoft.UI.Xaml.Application.Current.Exit();
            return;
        }
        Directory.CreateDirectory(directory);
        // The tours of our own that take pictures through their steps (`board-tour`) save beside the stops'.
        DemoAutoplay.Snapshots = directory;
        DemoAutoplay.Window = window;
        Motion.Still = true;
        for (var i = 0; i < 120 && (app.Repo is null || app.IsCatalogOpening); i++) await Task.Delay(500);
        // The catalog's check, so the sidebar's footer says what the Mac's does after its own.
        for (var i = 0; i < 40 && app.CatalogSync is CatalogSyncState.Idle or CatalogSyncState.Syncing; i++) await Task.Delay(500);
        await window.SetContentSizeExactly(file.Width, file.Height);
        await Task.Delay(1000);
        notes.Add($"window content {window.Root.ActualWidth} x {window.Root.ActualHeight} DIPs (asked {file.Width} x {file.Height}), scale {window.Root.XamlRoot?.RasterizationScale ?? 1}");
        var kept = (app.ColorTheme, app.Appearance);
        // Windows' caption buttons in the pictures, and what each stop puts under them.
        window.Root.ShowCaptionButtons(true);
        var underCaption = new List<string>();

        foreach (var stop in file.Stops)
        {
            app.ColorTheme = ColorTheme.All.FirstOrDefault(t => t.Id == stop.Theme) ?? ColorTheme.Default;
            foreach (var name in stop.Appearance ?? ["light", "dark"])
            {
                app.Appearance = name == "dark" ? AppAppearance.Dark : AppAppearance.Light;
                var before = (app.Progress, app.Settings.Preparing);
                // What a stop did for its picture is put back before the next.
                void PutBack()
                {
                    HomeTourRequest.Shared.Box = null;
                    HomeTourRequest.Shared.Preparing = null;
                    app.UpdateSettings(s => s.Preparing = before.Preparing);
                    if (stop.Open.Split(':') is ["weeks" or "own" or "goal", _, ..]) app.UpdateProgress(_ => before.Progress);
                }
                bool opened;
                try { opened = await Open(stop.Open, app, notes); } catch (Exception e) { Log.Error($"{stop.Id}: {e}"); notes.Add($"{stop.Id}: {e.GetType().Name}: {e.Message}"); opened = false; }
                if (!opened)
                {
                    notes.Add($"{stop.Id}: skipped, {stop.Open} isn't on Windows yet");
                    PutBack();
                    break;
                }
                Log.Notice($"Tour: {stop.Id} opened");
                await Settle();
                Log.Notice($"Tour: {stop.Id} settled");
                // For a check that acts on the window from outside the app (a real click), the stop stays this long before its picture.
                if (double.TryParse(Environment.GetEnvironmentVariable("OG_TOUR_HOLD"), System.Globalization.CultureInfo.InvariantCulture, out var hold))
                    await Task.Delay(TimeSpan.FromSeconds(hold));
                if (name == (stop.Appearance?.FirstOrDefault() ?? "light"))
                    underCaption.AddRange(CaptionArea.Overlaps(window.Root).Select(o => $"{stop.Id}: {o}"));
                var picture = System.IO.Path.Combine(directory, $"{stop.Id}-{name}.png");
                if (AccountSheets.Showing is { } sheet)
                {
                    // A sheet is a window of its own on the Mac, which takes two pictures: the window under it, dimmed, and the sheet, as `<id>-<appearance>-2`.
                    window.Root.Dim(true);
                    await Task.Delay(250);
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height, dim: RootView.SheetDim);
                    window.Root.Dim(false);
                    // At the size it takes.
                    if (sheet is Microsoft.UI.Xaml.FrameworkElement { ActualWidth: > 0 } drawn)
                        await WindowSnapshot.Save(sheet, System.IO.Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)Math.Ceiling(drawn.ActualWidth), (int)Math.Ceiling(drawn.ActualHeight));
                    else notes.Add($"{stop.Id}: the sheet had no size, so it has no picture");
                    AccountSheets.Close();
                    await Task.Delay(800);
                }
                else if (SampleAccount.Popover(app) is { } popover)
                {
                    // The sidebar's account popover, as the Mac takes it: the window, and the popover as `<id>-<appearance>-2`.
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height);
                    try
                    {
                        await WindowSnapshot.Save(popover, System.IO.Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)Math.Ceiling(popover.ActualWidth),
                            (int)Math.Ceiling(popover.ActualHeight));
                    }
                    catch (Exception e) { notes.Add($"{stop.Id}: the popover couldn't be drawn: {e.Message}"); }
                }
                else if (SolutionAsk.Shown(app) is { } ask)
                {
                    // Show solution's question in a practice room, as the Mac takes its popover: the window, and the question as `<id>-<appearance>-2`.
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height);
                    try
                    {
                        await WindowSnapshot.Save(ask, System.IO.Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)Math.Ceiling(ask.ActualWidth),
                            (int)Math.Ceiling(ask.ActualHeight));
                    }
                    catch (Exception e) { notes.Add($"{stop.Id}: the question couldn't be drawn: {e.Message}"); }
                }
                else if ((OpenDialog(app) ?? SampleAccount.Alert(app)) is { } dialog)
                {
                    // A question over a room (Submit part 1's) or an account's alert, as the Mac takes its alert: the window under it dimmed, and the question as `<id>-<appearance>-2`.
                    window.Root.Dim(true);
                    await Task.Delay(250);
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height, dim: RootView.SheetDim);
                    window.Root.Dim(false);
                    await WindowSnapshot.Save(dialog, System.IO.Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)Math.Ceiling(dialog.ActualWidth),
                        (int)Math.Ceiling(dialog.ActualHeight));
                }
                else if (app.HelpStart is not null && window.Root.HelpSheetContent is { } helpSheet)
                {
                    // Help's start sheet, taken as the start sheet is.
                    window.Root.Dim(true);
                    await Task.Delay(250);
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height, dim: RootView.SheetDim);
                    window.Root.Dim(false);
                    await WindowSnapshot.Save(helpSheet, System.IO.Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)StartSheet.SheetWidth,
                        (int)Math.Ceiling(helpSheet.ActualHeight));
                }
                else if (app.Setup is not null && window.Root.StartSheetContent is { } startSheet)
                {
                    // The start sheet, as the Mac takes it: the window under it dimmed, and the sheet as `<id>-<appearance>-2`.
                    window.Root.Dim(true);
                    await Task.Delay(250);
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height, dim: RootView.SheetDim);
                    window.Root.Dim(false);
                    await WindowSnapshot.Save(startSheet, System.IO.Path.Combine(directory, $"{stop.Id}-{name}-2.png"), (int)StartSheet.SheetWidth,
                        (int)Math.Ceiling(startSheet.ActualHeight));
                }
                else
                {
                    // XAML over a web view is drawn again over the page's picture: an interview's reply dock, and Go to file over the code.
                    var floating = app.Practice?.Finder.QuickOpenShown == true
                        ? Floating<QuickOpenPalette>(window.Root).ToList<Microsoft.UI.Xaml.FrameworkElement>() : [];
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height, overlays: app.Interview is not null, floating: floating);
                }
                app.LoadingHold = null;
                await LeaveRoom(app);
                PutBack();
            }
        }
        app.ColorTheme = kept.ColorTheme;
        app.Appearance = kept.Appearance;
        await File.WriteAllTextAsync(System.IO.Path.Combine(directory, "tour.txt"), string.Join("\n", notes) + "\n");
        window.Root.ShowCaptionButtons(false);
        underCaption.Insert(0, $"caption buttons {CaptionArea.ButtonsWidth:0.#} x {CaptionArea.Height} DIPs; under them:{(underCaption.Count == 0 ? " nothing" : "")}");
        await File.WriteAllTextAsync(System.IO.Path.Combine(directory, "caption-check.txt"), string.Join("\n", underCaption) + "\n");
        await Task.Delay(500);
        Microsoft.UI.Xaml.Application.Current.Exit();
    }

    /// The views of type `T` under `root`: XAML a picture draws again over a web view.
    private static IEnumerable<T> Floating<T>(Microsoft.UI.Xaml.DependencyObject root) where T : Microsoft.UI.Xaml.DependencyObject
    {
        for (var i = 0; i < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, i);
            if (child is T found) yield return found;
            foreach (var inner in Floating<T>(child)) yield return inner;
        }
    }

    /// After a stop: the first screen or a start sheet closed and a practice room left without saving, so the next stop opens on the library.
    private static async Task LeaveRoom(AppModel app)
    {
        DemoFailures.Scenario = DemoFailures.ScenarioType.None;
        app.IsOnboardingPresented = false;
        LeaveShare(app);
        await SampleAccount.Dismiss(app);
        await LeaveAssessment(app);
        // The layout a stop chose is put back, so the next room opens as it would for a new person.
        app.Defaults.Set(EditorPanelDefaults.LayoutKey, null);
        if (app.HelpStart is not null)
        {
            await app.CloseHelpStart();
            await Task.Delay(600);
        }
        if (app.Interview is { Result: not null })
        {
            // Over, its report on screen: nothing to end.
            app.LeaveRoomQuietly();
            await Task.Delay(600);
        }
        if (app.Interview is { } room)
        {
            room.IsLeaving = true;
            // Discarded, not just cancelled: a cancelled interview is saved, and the tour's History would list every room it opened.
            await room.Session.Discard();
            room.Close();
            app.ClearInterview();
            await Task.Delay(600);
        }
        if (app.Setup is not null)
        {
            app.CloseStartSheet();
            await Task.Delay(600);
        }
        if (app.Practice is { } practice)
        {
            if (practice.CodebaseHelp is not null) await app.TurnOffCodebaseHelp(practice);
            // A Codebase Interview's own session saves nothing (the room keeps the record), and ends with the room.
            if (practice.CodebaseInterview is { } link) await link.Interview.Cancel();
            practice.Close();
            app.ClearPractice();
            await Task.Delay(600);
        }
    }

    /// The sample sessions of the report-look tour, saved once under the tour's data root by the first stop that needs History.
    private static Dictionary<string, string>? samples;

    private static async Task EnsureSamples(AppModel app)
    {
        if (samples is not null) return;
        var store = app.Store;
        samples = await Task.Run(() => ReportLookTour.SaveAllSamples(store));
        _ = app.ReloadHistory();
        var last = samples.GetValueOrDefault("learn-short") ?? "";
        for (var i = 0; i < 80 && !app.History.Any(e => e.Id == last); i++) await Task.Delay(250);
    }

    /// `practice-autocomplete:<id>`: the Practice room with the Autocomplete switch on and its list open over a word typed from the code above it.
    private static async Task TourAutocomplete(PracticeModel practice, AppModel app)
    {
        app.UpdateSettings(p => p.Editor.Autocomplete = true);
        const string code = "def top_k_frequent(nums, k):\n    frequency = {}\n    for number in nums:\n        frequency[number] = frequency.get(number, 0) + 1\n    ranked = sorted(frequency, key=frequency.get, reverse=True)\n    return ranked[:k] + freq";
        await practice.Editor.SetCode(code);
        practice.NoteCodeOnScreen(code);
        // One more letter is typed, as a candidate types it, since only typing opens the list.
        await practice.Editor.TourTypeAtEnd("u");
        await Task.Delay(600);
    }

    /// One stop's `open`: `<screen>` or `<screen>:<argument>`. Only the screens ported so far open; the rest say so. `loading:<another open>`
    /// holds that screen as it is while the catalog opens, `loading-page:<another open>` while the page reads what fills it, and
    /// `loading:first-launch` shows Home while the question library is made.
    private static async Task<bool> Open(string target, AppModel app, List<string> notes)
    {
        var parts = target.Split(':', 2);
        var screen = parts[0];
        var argument = parts.Length > 1 ? parts[1] : "";
        if (app.SearchBox is not null) app.CloseSearch();
        // Only a stop that names a question page's tab picks one; every other page keeps its own choice.
        QuestionTabRequest.Shared.TabValue = null;
        QuestionTabRequest.Shared.OpensSolution = false;
        QuestionTabRequest.Shared.ScrollsAllTo = null;
        // A solution left open goes with its stop, the next one on the same question too.
        app.FullSolution = null;
        // Every stop starts from a clean trail, so a Back row names the stop's own parent and never the stop before it.
        app.Go(screen == "history" ? AppModel.Section.Home : AppModel.Section.History);
        if (screen != "account") SampleAccount.Clear(app);
        // Nor does Explore's list carry the stop before's category (the card stop leaves it on Fundamentals): every stop starts on DSA, All.
        app.ExploreScreenModel().Show("dsa");
        if (screen is "history" or "report") await EnsureSamples(app);
        switch (screen)
        {
            case "loading" or "loading-page":
                // The screen held as a slow machine shows it: while the catalog opens, or (`loading-page`) while the page reads what fills it.
                // `loading:first-launch` is the question library being made.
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
                // Your progress and an online assessment's page are History's own pages, not a session's.
                if (HistoryPage.FromToken(id) is { } page) app.OpenHistoryPage(page);
                else app.OpenReport(id);
                return true;
            }
            case "step-board-sheet":
            {
                // For the checks of our own (not in shared/tour.json): a lesson step's larger board under a title as long as a whole question,
                // held open for `win.sh screen`; Done must stay on screen beside it.
                if (tourWindow?.Root.XamlRoot is not { } root) return false;
                var step = new LearnStep("Built from everyone a reader follows, a page reads hundreds of lists. How do you make a page one cheap read, and what does that cost when a post is written?", 277, 366, []);
                var dialog = new SheetDialog(root);
                dialog.Present(new StepBoardSheet(step, [], dialog.Hide, root.Size));
                _ = dialog.ShowAsync();
                await Task.Delay(int.TryParse(Environment.GetEnvironmentVariable("OG_HOLD_SECONDS"), out var hold) ? hold * 1000 : 3000);
                dialog.Hide();
                notes.Add($"{screen}: shown");
                return true;
            }
            case "add-voice-record":
            {
                // For the checks of our own (not in shared/tour.json): Add a voice records three seconds from the real microphone (the VM's hears
                // silence), then Cancel must take the sheet away.
                app.Go(AppModel.Section.Home);
                app.PresentAddVoice(null);
                for (var i = 0; i < 50 && AccountSheets.Showing is not AddVoiceSheet; i++) await Task.Delay(100);
                if (AccountSheets.Showing is not AddVoiceSheet sheet || app.AddVoice is not { } adding) { notes.Add($"{screen}: the sheet didn't open"); return false; }
                var recorder = adding.Recorder;
                _ = recorder.Record();
                for (var i = 0; i < 50 && recorder.Phase is VoiceRecorder.PhaseType.Idle or VoiceRecorder.PhaseType.Asking; i++) await Task.Delay(100);
                await Task.Delay(3000);
                notes.Add($"{screen}: after 3 s: {recorder.Phase}, {recorder.Elapsed:0.0} s, problem {recorder.Problem ?? "none"}");
                recorder.Stop();
                notes.Add($"{screen}: stopped: {recorder.Phase}, {recorder.Elapsed:0.0} s, problem {recorder.Problem ?? "none"}");
                sheet.Cancel();
                await Task.Delay(1000);
                notes.Add($"{screen}: after Cancel: sheet {(AccountSheets.Showing is null ? "closed" : "STILL OPEN")}, adding {(app.AddVoice is null ? "none" : "STILL SET")}");
                return true;
            }
            case "home" or "lists" when argument.Length > 0:
                return OpenHome(parts[0], argument, app);
            case "random":
                return OpenRandom(argument, app);
            case "weeks" or "own" or "goal" when argument.Length > 0:
                AddSampleUse(parts[0], app);
                return await Open(argument, app, notes);
            case "home":
                // A fresh page, as the Mac's tour gets by going elsewhere first.
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Home);
                return true;
            case "question":
            {
                // `question:<id>:<tab>` opens the page on that tab; `question:<id>:window`, and `solutions`, which was a tab once, open its
                // solution across the whole window, as the Solution tile does, and `question:<id>:all` opens it on every step, scrolled part
                // way down.
                var question = argument.Split(':', 2);
                var id = question[0];
                if (app.Entry(id) is null && app.SystemDesign.Listing(id) is null) return false;
                if (question.Length > 1)
                {
                    var reads = question[1] is "window" or "solutions" or "all";
                    var requested = QuestionTabRequest.Parse(question[1]);
                    if (!reads && requested is null) return false;
                    QuestionTabRequest.Shared.TabValue = requested;
                    QuestionTabRequest.Shared.ScrollsAllTo = question[1] == "all" ? 0.45 : null;
                    QuestionTabRequest.Shared.OpensSolution = reads;
                }
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(id);
                return true;
            }
            case "lists":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Lists);
                return true;
            case "list":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Lists);
                // A sample list of your own is found by its name: its id is made with it.
                var (listName, listBox) = argument.Split('/') is [var asked, var over] ? (asked, over) : (argument, "");
                var own = sampleLists.TryGetValue(listName, out var named) ? app.Progress.MyLists.FirstOrDefault(l => l.Name == named)?.Id : null;
                app.Open(new AppModel.Route.List(own ?? listName));
                // `/goal`, `/menu` or `/add`: with that open over it.
                HomeTourRequest.Shared.Box = listBox switch
                {
                    "goal" => new HomeTourRequest.BoxType.Goal(), "menu" => new HomeTourRequest.BoxType.Menu(), "add" => new HomeTourRequest.BoxType.Add(), _ => null,
                };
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
                // The company's page under the Companies list, as a click on a row opens it.
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Companies);
                var company = argument.Split(':');
                app.OpenCompany(company[0]);
                // `company:<id>:<tab>` is for a tour of our own that looks at the page's other tabs.
                if (company.Length > 1 && CompanyScreen.TabNamed(company[1] switch { "questions" => "Questions", "posts" => "Posts", _ => "What to expect" }) is { } tab) CompanyTourRequest.Asked = tab;
                return true;
            case "explore":
                app.Go(AppModel.Section.History);
                app.Go(AppModel.Section.Explore);
                return true;
            case "settings":
                if (RawEnum.Parse<SettingsPane>(argument) is not { } pane) return false;
                app.Go(AppModel.Section.History);
                app.ShowSettings(pane);
                return true;
            case "account":
                // A stop of our own (not in shared/tour.json): Account with a sample account and plan, held in memory only.
                return SampleAccount.Show(argument, app);
            case "onboarding":
                if (argument.Length > 0)
                {
                    if (PreparingOf(argument) is not { } who) return false;
                    HomeTourRequest.Shared.Preparing = who;
                }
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
                return app.Setup is not null;
            case "design-solution":
            {
                // A system design question's practice room, its solution open over the room.
                if (app.SystemDesign.Listing(argument) is not { HasSolution: true }) return false;
                app.Go(AppModel.Section.Explore);
                app.OpenSystemDesign(argument);
                for (var i = 0; i < 80 && app.SystemDesignPractice?.Question is null; i++) await Task.Delay(150);
                if (app.SystemDesignPractice is not { Chapter: not null } design) return false;
                design.SolutionOpen = true;
                return true;
            }
            case "practice":
            case "practice-run":
            case "practice-passed":
            case "practice-autocomplete":
            case "practice-ask":
            case "practice-solution":
            {
                // `<id>:<language>` is for a tour of our own that runs the room in another language (the shared file's stops are Python 3).
                var pieces = argument.Split(':');
                var id = pieces[0];
                var language = pieces.Length > 1 && RawEnum.Parse<CodeLanguage>(pieces[1]) is { } other ? other : CodeLanguage.Python;
                if (app.Entry(id) is null) return false;
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(id);
                // The page's own copy: hidden tests are never fetched by a tour, so a run checks the examples.
                ProblemDossier dossier;
                try { dossier = await app.LoadDossier(id, fetch: false); } catch { return false; }
                // A SQL question is practised in SQL; every other one in Python 3, or the language asked for.
                app.EnterPractice(dossier, dossier.Sql is not null && pieces.Length == 1 ? CodeLanguage.Sql : language, false);
                if (app.Practice is not { } practice) return false;
                for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
                if (screen == "practice-passed")
                {
                    // The reference solution: the dossier's Python, or the question page's optimal approach in another language.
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
                else if (screen == "practice-ask")
                {
                    practice.AsksBeforeSolution = true;
                }
                else if (screen == "practice-solution")
                {
                    practice.OpenSolution();
                }
                else if (screen != "practice")
                {
                    practice.Run();
                    for (var i = 0; i < 1200 && (practice.Runs == 0 || practice.IsRunningCode); i++) await Task.Delay(250);
                    notes.Add($"{target}: {practice.RunSummary?.Headline ?? "no run"}");
                }
                return true;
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
            case "codebase-help-on":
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
            case "help":
            {
                // Help's start sheet over a practice room (Ask Sam), taken once the room is up.
                if (app.Entry(argument) is null) return false;
                app.Go(AppModel.Section.Explore);
                app.OpenQuestion(argument);
                ProblemDossier dossier;
                try { dossier = await app.LoadDossier(argument, fetch: false); } catch { return false; }
                app.EnterPractice(dossier, CodeLanguage.Python, false);
                if (app.Practice is not { } practice) return false;
                for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
                app.AskForHelp(practice);
                return app.HelpStart is not null;
            }
            case "help-on":
            case "help-on-voice-live":
                return await OpenHelpOn(screen, argument, app, notes);
            default:
                return false;
        }
    }

    // MARK: - The typed rooms

    /// A few changes of the person's own, made through the room as typing and the tree make them: in the file the room opened on, a line
    /// changed and one added; a file made beside it; and another file beside it deleted. Returns the changed file, shown.
    private static string MakeTourChanges(PracticeModel practice, CodebaseRoom codebase)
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
        // Another file in its folder, else in a folder below it.
        var inFolder = codebase.Files.Project.Files.Keys
            .Where(p => p != changed && p != codebase.Files.Entry && !codebase.Session.ReadOnly.Contains(p) && (folder.Length == 0 || p.StartsWith(folder + "/", StringComparison.Ordinal)))
            .OrderBy(p => p.Split('/').Length).ThenBy(p => p, StringComparer.Ordinal).ToList();
        practice.CreateFile("Notes", folder.Length == 0 ? null : folder);
        if (inFolder.FirstOrDefault() is { } gone) practice.DeleteItem(gone);
        practice.ShowFile(changed);
        return changed;
    }

    /// The last run's first failing test, as its Ask attaches it: an app task's from the framework's report, a project's from the output's rows.
    private static CodebaseFailureNote? FirstFailure(CodebaseRoom codebase)
    {
        if (codebase.Session.LastRun is not { } run) return null;
        if (run.Report is { } report)
            return CodebaseAppRun.Output(report, [.. run.Dossier.Tests.Where(t => t.Visible)], codebase.Session.Language)
                .FirstOrDefault(l => l.Kind == CodebaseAppRun.Line.KindType.Failed) is { } failed ? CodebaseFailureNote.Of(failed) : null;
        return CodebaseRoom.Rows(run, codebase.Question, codebase.Session.Language).SelectMany(CodebaseOutput.Failing).FirstOrDefault() is { } test
            ? CodebaseRoom.FailureNote(test) : null;
    }

    /// A practice kept to resume: the With AI room as `codebase-ai` leaves it (one question asked, then Run), kept and left as Back's Leave
    /// keeps it. `codebase-resume-start` is then the question's start sheet, offering Resume practice; `codebase-resumed` the room opened again
    /// from it, as it was left.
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
        _ = app.ReloadHistory();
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
        for (var i = 0; i < 60 && !resumed.Editor.IsReady && resumed.Editor.LoadProblem is null; i++) await Task.Delay(250);
        await Task.Delay(600);
        return true;
    }

    /// A Codebase room on the project it starts from, the hidden tests never fetched (a run checks the examples): `codebase:<id>`
    /// On your own, after Run; `codebase-ai:<id>` Inherited project with the scripted assistant, one question asked, then Run, then the lines its reply cited last opened; `codebase-help:<id>`
    /// help's start sheet over the On your own room (the teacher's notes are the one thing it reads from the files host). `codebase-help-on:<id>`
    /// is for the checks of our own (not in shared/tour.json): help started on the demo's scripted models, and the teacher's first line;
    /// `codebase-reading:<id>` is Code reading on its first phase, the explain questions. `codebase-changes:<id>` is the On your own room after a
    /// few changes (`MakeTourChanges`), the tree marking them; `codebase-diff:<id>` the same with the Changes view and the changed file's diff.
    /// With AI is the scripted assistant's, for this stop only: nothing calls a provider.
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
            // These stops show the room at work; the plan that opens a fresh room would cover the code.
            codebase.ShowsKickoff = false;
            for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
            if (withAI)
            {
                codebase.Prompt = question.IsApp ? "Where does a booking request start?" : "What does set do when a cell changes?";
                practice.AskAssistant();
                for (var i = 0; i < 200 && codebase.Session.Chat.LastOrDefault()?.State is not CodebaseChatTurn.StateType.Done; i++) await Task.Delay(100);
            }
            // Code reading opens on its explain questions, which have nothing to run; Search, Go to file, the README, Find usages, Go to
            // definition and the changes show the files, not a run.
            if (screen is "codebase-output" or "codebase-console")
            {
                // A print added where a booking checks the doctor's diary, then a run: what it printed, under a failing test or in the
                // Console.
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
                for (var i = 0; i < 1200 && (practice.Runs == 0 || practice.IsRunningCode); i++) await Task.Delay(250);
                if (codebase.Session.LastRun is not { Report: { } report } run) return false;
                if (screen == "codebase-console")
                {
                    codebase.ShowsConsole = true;
                }
                else if (CodebaseAppRun.Output(report, run.Dossier.Tests.Where(t => t.Visible).ToList(), codebase.Session.Language)
                    .FirstOrDefault(l => l.Output is not null) is { } printing)
                {
                    codebase.OpenOutputs = [printing.Title];
                }
                await Task.Delay(400);
            }
            else if (screen is not ("codebase-reading" or "codebase-search" or "codebase-goto" or "codebase-readme" or "codebase-usages"
                or "codebase-definition" or "codebase-changes" or "codebase-diff"))
            {
                practice.Run();
                for (var i = 0; i < 1200 && (practice.Runs == 0 || practice.IsRunningCode); i++) await Task.Delay(250);
            }
            if (withAI && codebase.Session.Chat.LastOrDefault()?.Reply.Text is { } reply
                && CodebaseCitation.Find(reply, codebase.Session.Project.Files.Keys).LastOrDefault(c => c.First is not null) is { } cited)
            {
                // The reply's last cited lines, opened as a click on the citation opens them.
                practice.OpenAssistantCitation(cited);
                await Task.Delay(400);
            }
            if (screen == "codebase-context")
            {
                // A failing test's Ask, a file attached with @ and another @ typed: the chips over the field, and the picker open.
                if (FirstFailure(codebase) is { } note) practice.AskAboutFailure(note);
                var paths = codebase.Session.Project.Files.Keys.Order(StringComparer.Ordinal).ToList();
                if (codebase.Context.Picks("controller", paths).FirstOrDefault() is { } file) codebase.ChangeContext(c => c.Add(file));
                codebase.Prompt += (codebase.Prompt.Length == 0 ? "" : " ") + "@repo";
                await Task.Delay(600);
            }
            if (screen == "codebase-reading" && codebase.QuestionIDs.FirstOrDefault() is { } first)
            {
                // The questions rather than the brief, the first answer typed and not submitted, the second card open: the banner, the cards and
                // Submit's footer in one picture.
                codebase.ChooseTab(CodebaseTaskTab.Questions);
                codebase.SetDraft(first, "Typed here, not submitted yet.");
                if (codebase.QuestionIDs.Count > 1) codebase.OpenCard(codebase.QuestionIDs[1]);
                await Task.Delay(300);
            }
            if (screen == "codebase-search")
            {
                // The Search view with a word typed, and its first hit opened in the editor.
                practice.ShowProjectSearch();
                practice.Finder.Query = "overlap";
                await practice.SearchProject();
                if (practice.Finder.Results.Files.FirstOrDefault() is { } file && file.Matches.FirstOrDefault() is { } match)
                {
                    practice.Finder.Opened = $"{file.Path}:{match.Line}";
                    practice.OpenMatch(file.Path, match);
                }
                await Task.Delay(600);
            }
            if (screen == "codebase-readme")
            {
                // The README on screen, read as formatted text as the room opens it.
                practice.ShowFile(codebase.Files.Entry);
                await Task.Delay(800);
            }
            if (screen == "codebase-goto")
            {
                // Go to file with a few letters typed.
                practice.Finder.QuickQuery = "appser";
                practice.Finder.QuickOpenShown = true;
                await Task.Delay(600);
            }
            if (screen is "codebase-usages" or "codebase-definition")
            {
                // Find usages of the time range's `overlaps`, with the count lines over the file's methods; or Go to definition from the booking
                // service's overlap check to the query it calls. Both go through the editor's page as F12 and Shift+F12 do.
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
                await Task.Delay(600);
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
                await Task.Delay(900);
            }
            if (screen is "codebase-changes" or "codebase-diff")
            {
                var changed = MakeTourChanges(practice, codebase);
                if (screen == "codebase-diff")
                {
                    practice.ShowChanges();
                    practice.OpenDiff(changed);
                }
                await Task.Delay(800);
            }
            if (screen is "codebase-help" or "codebase-help-on")
            {
                // Ask Sam is offered once the teacher's notes are read, from the files host.
                for (var i = 0; i < 200 && codebase.HelpRound is null; i++) await Task.Delay(100);
                app.AskForHelp(practice);
                if (app.HelpStart is null) return false;
            }
            if (screen == "codebase-help-on" && app.HelpStart is { } sheet)
            {
                app.Factories = app.Factories with { SessionServices = (_, setup) => DemoServices(app, setup) };
                sheet.Mode = IOMode.Text;
                _ = sheet.Start();
                for (var i = 0; i < 600 && practice.CodebaseHelp is null; i++)
                {
                    await Task.Delay(100);
                    if (sheet.Stage is SetupModel.StageType.Ready) _ = sheet.StartAnyway();
                }
                if (practice.CodebaseHelp is not { } help) return false;
                for (var i = 0; i < 300 && help.Lines.Count == 0; i++) await Task.Delay(100);
                help.Draft = "I can't see why the cell keeps its old value.";
                help.Send();
                for (var i = 0; i < 300 && help.Lines.Count < 3; i++) await Task.Delay(100);
                await Task.Delay(1500);
            }
            notes.Add($"{screen}:{id}: run {practice.Runs}, {codebase.Session.Chat.Count} turns, {codebase.Session.LastRun?.Result.Summary ?? "no run"}");
            return true;
        }
        finally
        {
            app.Factories = factories;
        }
    }

    /// `help-on:<id>` and `help-on-voice-live:<id>` are checks of our own (not in shared/tour.json): Ask Sam over a C++ practice room, its
    /// Start pressed on the scripted models (typed, or in voice with the real speech stack), then Turn off help. tour.txt says what the app
    /// held and which room was on screen at each step: help's room over the practice, then the practice back, and nothing left in the banner.
    private static async Task<bool> OpenHelpOn(string screen, string id, AppModel app, List<string> notes)
    {
        if (app.Entry(id) is null) return false;
        app.Go(AppModel.Section.Explore);
        app.OpenQuestion(id);
        ProblemDossier dossier;
        try { dossier = await app.LoadDossier(id, fetch: false); } catch { return false; }
        app.EnterPractice(dossier, CodeLanguage.Cpp, false);
        if (app.Practice is not { } practice) return false;
        for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
        await Task.Delay(1000);
        string State() =>
            $"room {(app.Interview is { } r ? (r.IsHelp ? "help" : "other") + (r.IsLive ? " live" : "") : "none")}, practice {(app.Practice is null ? "away" : ReferenceEquals(app.Practice, practice) ? "on" : "other")}, " +
            $"on screen [{(tourWindow is { } w ? string.Join(", ", Floating<Microsoft.UI.Xaml.Controls.UserControl>(w.Root).Select(v => v.GetType().Name).Where(n => n is nameof(InterviewScreen) or nameof(PracticeScreen)).Distinct()) : "?")}], " +
            $"banner {app.AppProblem ?? "none"}";
        var factories = app.Factories;
        app.Factories = factories with { SessionServices = (_, setup) => DemoServices(app, setup) };
        try
        {
            app.AskForHelp(practice);
            if (app.HelpStart is not { } sheet) return false;
            sheet.Mode = screen == "help-on" ? IOMode.Text : IOMode.Voice;
            // As the sheet's Start does.
            _ = sheet.Start();
            for (var i = 0; i < 600 && app.Interview is null; i++)
            {
                await Task.Delay(100);
                if (sheet.Stage is SetupModel.StageType.Ready) _ = sheet.StartAnyway();
                if (sheet.Stage is SetupModel.StageType.Failed or SetupModel.StageType.Blocked) break;
            }
            if (app.Interview is not { IsHelp: true } room)
            {
                notes.Add($"{screen}:{id}: help didn't start: {sheet.Stage}");
                return false;
            }
            await Task.Delay(3000);
            notes.Add($"{screen}:{id}: help on: {State()}, interviewer {room.Snapshot.Interviewer}");
            await app.TurnOffHelp();
            await Task.Delay(1500);
            notes.Add($"{screen}:{id}: help off: {State()}");
            return true;
        }
        finally
        {
            app.Factories = factories;
        }
    }

    /// The first match of `pattern`'s group in the first file (path order) whose path, lowercased, has one of `pathHas`: where a stop puts the
    /// editor's cursor.
    internal static CodePlace? FirstName(IReadOnlyDictionary<string, string> files, string[] pathHas, string pattern)
    {
        var regex = new System.Text.RegularExpressions.Regex(pattern);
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

    /// The print the output stops add to the clinic app, in each framework: the file, the line it goes after, and the line.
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

    /// `codebase-interview:<id>`: a Codebase Interview in Inherited project, on the demo's scripted models and assistant (nothing calls a
    /// provider), after one exchange, drawn as a voice interview would be (the session stays text: no microphone, no audio). The interviewer's
    /// notes are read from the files host, as help's are.
    private static async Task<bool> OpenCodebaseInterview(string id, AppModel app, List<string> notes)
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
            // Start as the sheet's own button does once Before you start is clear; the scripted models need no key.
            app.StartCodebaseInterviewFromSheet(sheet);
            for (var i = 0; i < 600 && app.Practice?.CodebaseInterview is null && sheet.Failure is null; i++) await Task.Delay(100);
            if (app.Practice is not { CodebaseInterview: { } link } practice)
            {
                notes.Add($"codebase-interview:{id}: {sheet.Failure ?? "no room"}");
                return false;
            }
            for (var i = 0; i < 60 && !practice.Editor.IsReady && practice.Editor.LoadProblem is null; i++) await Task.Delay(250);
            int Said() => link.Lines.Count(l => l.Speaker == Speaker.Interviewer);
            for (var i = 0; i < 300 && Said() == 0; i++) await Task.Delay(100);
            var before = Said();
            link.Draft = "I'll read the brief, then the file it names.";
            link.Send();
            for (var i = 0; i < 300 && Said() <= before; i++) await Task.Delay(100);
            link.PreviewMode = IOMode.Voice;
            await Task.Delay(1500);
            notes.Add($"codebase-interview:{id}: {link.Lines.Count} lines, {link.Plan?.StepLine ?? "no plan"}");
            return true;
        }
        finally
        {
            app.Factories = factories;
        }
    }

    /// The room as it looks mid-conversation, with the demo's scripted models (nothing calls a provider): `interview:<id>` a typed interview
    /// after two exchanges, `interview-voice:<id>` the same drawn as a voice interview would be (the session stays text: no microphone, no
    /// audio), `learn:<id>` a Learn session after three, `failure:<id>` an interview paused on the interviewer's model failing, and the
    /// whiteboard's: `design:<id>` a system design Learn session in the Socratic style, after three (the teacher drawing the design on the board),
    /// `learn-walkthrough:<id>` a system design walkthrough a few steps in, after a question, `learn-code-step:<id>` a DSA or SQL walkthrough
    /// led to its code step, the solution read only in the editor, and `learn-board:<id>` a Learn session after three
    /// with the code and the board stacked.
    private static async Task<bool> OpenRoom(string screen, string id, AppModel app, List<string> notes)
    {
        // A system design question has no catalog entry of a coding question's kind: its room starts from its listing.
        var design = screen is "design" or "learn-walkthrough" or "learn-walkthrough-voice-live";
        if (design ? app.SystemDesign.Listing(id) is not { HasRooms: true } : app.Entry(id) is null) return false;
        // `interview-report:<id>` is for the checks of our own (not in shared/tour.json): the interview runs to its end and its report opens.
        var kind = screen is "learn" or "learn-board" or "learn-code-step" || design ? SessionKind.Learn : SessionKind.Interview;
        // `interview-voice-live:<id>` is for the checks of our own (not in shared/tour.json): the interview in voice mode, on the scripted models,
        // with the real speech stack: Sam speaks, and what is heard is `OG_SPEECH_INPUT` (see `SpeechTestHooks`).
        // `learn-walkthrough-voice-live:<id>` likewise: a walkthrough in voice mode, paused while the teacher speaks and then gone on.
        var voice = screen is "interview-voice-live" or "learn-walkthrough-voice-live";
        app.Go(AppModel.Section.Explore);
        app.OpenQuestion(id);
        // `OG_SPEECH_DOWNLOAD=1` (with `OG_SPEECH_MODELS` an empty folder): the voice's models are fetched first, by the app's own download, from the
        // files host; the stop then runs on what was downloaded.
        if (voice && Environment.GetEnvironmentVariable("OG_SPEECH_DOWNLOAD") == "1")
        {
            var started = DateTime.UtcNow;
            app.StartVoiceDownload();
            for (var i = 0; i < 7200 && app.MissingVoiceModels().Count > 0; i++) await Task.Delay(500);
            var left = app.MissingVoiceModels();
            notes.Add($"voice models: {(left.Count == 0 ? "downloaded" : "STILL MISSING " + string.Join(", ", left))} in {(DateTime.UtcNow - started).TotalSeconds:0} s; voice state {app.SpeechDownloads.Voice}");
            if (left.Count > 0) return false;
        }
        // The scripted models in place of the person's keys, for this stop only.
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
            // The Learn and board stops keep the Socratic lesson they show; the walkthroughs have their own.
            setup.Teaching = screen is "learn-walkthrough" or "learn-walkthrough-voice-live" or "learn-code-step" ? TeachingStyle.Walkthrough : TeachingStyle.Socratic;
            _ = setup.Start();
            for (var i = 0; i < 600 && app.Interview is null; i++)
            {
                await Task.Delay(100);
                // Warnings (a toolchain still being checked) only wait for Start anyway.
                if (setup.Stage is SetupModel.StageType.Ready) _ = setup.StartAnyway();
            }
            if (app.Interview is not { } room) return false;
            for (var i = 0; i < 300 && !room.Snapshot.ProblemRevealed; i++) await Task.Delay(100);
            for (var i = 0; i < 240 && !room.Editor.IsReady && room.Editor.LoadProblem is null; i++) await Task.Delay(250);
            await Task.Delay(1500);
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
                    // Sam's first line is spoken; the candidate's answer is the recorded clip, heard through the real ears.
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
                    // The code and the board in one panel, the board above the code: what the layout setting stacked draws.
                    if (screen == "learn-board") EditorPanelCommands.SetLayout(PanelLayout.Stacked);
                    break;
                case "board-tour":
                    // `board-tour:<id>` is for the checks of our own (not in shared/tour.json): the board's tabs and layouts, pictures through its steps.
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
            await Task.Delay(2500);
            if (screen == "design") await DemoAutoplay.SavePage(room.Board, "design-room-page");
            notes.Add($"{screen}:{id}: {room.Snapshot.Transcript.Count} lines, phase {room.Snapshot.Phase}");
            if (screen is "design" or "learn-board" or "learn") notes.Add($"{screen}:{id}: board page {await room.Board.PageState()}, drawn by the teacher {room.Snapshot.BoardDrawings.Count}, view {room.Board.WebView?.ActualWidth:0} x {room.Board.WebView?.ActualHeight:0} {room.Board.WebView?.Visibility}");
            return true;
        }
        finally
        {
            app.Factories = factories;
        }
    }

    /// The demo's collaborators for a tour room: scripted models, the app's runner and store, and an engine that follows the script.
    private static SessionServices DemoServices(AppModel app, InterviewSetup setup) =>
        new(new SessionServices.ModelsSource.Provided(DemoFailures.Models(setup.Problem, setup.Language, setup.IsLearn, setup.Board, setup.Walks)),
            speech: setup.Mode == IOMode.Text ? null : app.Speech(), runner: app.Runner, store: app.Store, baseEngineSettings: DemoInterview.EngineSettings, modelCheck: DemoFailures.ModelCheck,
            modelSwitch: DemoFailures.ModelSwitch(setup.Problem, setup.Language, setup.Board));

    /// Until layout and the first frames have run, and every web page on screen has drawn (a statement, a chapter).
    private static async Task Settle()
    {
        await Task.Delay(900);
        for (var i = 0; i < 40 && WebPage.Loading > 0; i++) await Task.Delay(250);
        // A page that measured itself has grown to its height; let that frame land.
        await Task.Delay(400);
    }
}
