using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// `--tour=<tour.json> --snapshots=<dir>`: runs `shared/tour.json`, the file macOS and Windows run too
/// so screenshots can be compared side by side. M2 supports all library, settings, search, and onboarding stops;
/// rooms and later screens skip cleanly into `tour.txt` until M3–M5 land.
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

    public static async Task Run(AppModel app, MainWindow window)
    {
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
        HomeArtClock.Still = true;
        for (var i = 0; i < 120 && (app.Repo is null || app.IsCatalogOpening); i++) await Task.Delay(250);
        await window.SetContentSizeExactly(file.Width, file.Height);
        await Task.Delay(400);
        notes.Add($"window content {window.Root.Bounds.Width} x {window.Root.Bounds.Height} DIPs (asked {file.Width} x {file.Height}), scale {window.RenderScaling}");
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
                    window.Root.SheetLayer.IsVisible = false;
                    window.Root.Dim(true);
                    await Task.Delay(150);
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height, dim: RootView.SheetDim);
                    window.Root.Dim(false);
                    window.Root.SheetLayer.IsVisible = true;
                    await Task.Delay(50);
                    var (width, height) = sheet is Control { Bounds.Width: > 0 } drawn and not OnboardingView
                        ? ((int)Math.Ceiling(drawn.Bounds.Width), (int)Math.Ceiling(drawn.Bounds.Height))
                        : ((int)OnboardingView.SheetWidth, (int)OnboardingView.SheetHeight);
                    await WindowSnapshot.Save(sheet, Path.Combine(directory, $"{stop.Id}-{name}-2.png"), width, height);
                    AccountSheets.Close();
                    await Task.Delay(300);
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
                else
                {
                    await WindowSnapshot.Save(window.Root, picture, (int)file.Width, (int)file.Height);
                }
                app.LoadingHold = null;
                await SampleAccount.Dismiss(app);
            }
        }

        app.ColorTheme = kept.ColorTheme;
        app.Appearance = kept.Appearance;
        await File.WriteAllTextAsync(Path.Combine(directory, "tour.txt"), string.Join("\n", notes) + "\n");
        window.Root.ShowCaptionButtons(false);
        underCaption.Insert(0, $"caption buttons {CaptionArea.ButtonsWidth:0.#} x {CaptionArea.Height} DIPs; under them:{(underCaption.Count == 0 ? " nothing" : "")}");
        await File.WriteAllTextAsync(Path.Combine(directory, "caption-check.txt"), string.Join("\n", underCaption) + "\n");
        await Task.Delay(200);
        Shutdown();
    }

    private static async Task Settle()
    {
        await Task.Delay(350);
        for (var i = 0; i < 40 && WebPage.Loading > 0; i++) await Task.Delay(100);
        await Dispatcher.UIThread.InvokeAsync(() => { });
    }

    private static async Task<bool> Open(string target, AppModel app, List<string> notes)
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
            default:
                return false;
        }
    }

    private static void Shutdown()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            Dispatcher.UIThread.Post(() => desktop.Shutdown());
    }
}
