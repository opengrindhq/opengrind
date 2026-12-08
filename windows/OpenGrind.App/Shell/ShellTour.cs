// Ported in part: Home and Explore (each category, a search, a filter, a sort), the problem banner, and with `--tour-others` the other sections,
// a question, a company, a story and a card (shut and revealed), a list with every category, and the navigation check. Missing: the importing screen (Windows has no older progress to bring in), the Share
// composer, History, a practised round and the setup sheet (none of those screens are on Windows yet).
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

/// `--shell-tour --snapshots=<dir>`: Home and Explore (each category, a search, a filter, a sort), the update banner and a problem banner, in light and dark at a
/// small and a large window. Saved by `WindowSnapshot`, then the app quits. The banner is put on screen for the picture and taken off again;
/// nothing is saved.
public static class ShellTour
{
    /// The narrowest window the library allows, and a wide one.
    private static readonly (double Width, double Height, string Label)[] Sizes = [(1800, 1000, "large"), (1100, 700, "small")];

    public static async Task Run(AppModel app, MainWindow window)
    {
        await Task.Delay(1500);
        if (app.Options.SnapshotDirectory is not { } directory)
        {
            Log.Error("--shell-tour needs --snapshots=<dir> as well.");
            Microsoft.UI.Xaml.Application.Current.Exit();
            return;
        }
        Directory.CreateDirectory(directory);
        HomeArtClock.Still = true;
        for (var i = 0; i < 120 && (app.Repo is null || app.IsCatalogOpening); i++) await Task.Delay(500);
        double width = Sizes[0].Width, height = Sizes[0].Height;
        async Task Snap(string name)
        {
            await Task.Delay(700);
            await WindowSnapshot.Save(window.Root, System.IO.Path.Combine(directory, name + ".png"), (int)width, (int)height);
        }
        async Task Resize((double Width, double Height, string Label) size)
        {
            (width, height) = (size.Width, size.Height);
            await window.SetContentSizeExactly(width, height);
            await Task.Delay(800);
        }

        if (app.Options.TourOthers)
        {
            foreach (var size in Sizes)
            {
                await Resize(size);
                foreach (var appearance in new[] { AppAppearance.Light, AppAppearance.Dark })
                {
                    app.Appearance = appearance;
                    try { await Others(app, $"{size.Label}-{(appearance == AppAppearance.Light ? "light" : "dark")}", Snap); }
                    catch (Exception error) { Log.Error($"shell tour: {error}"); }
                }
            }
            app.Appearance = AppAppearance.Light;
            await Resize(Sizes[0]);
            await NavigationCheck.Run(app, directory, Snap);
            Microsoft.UI.Xaml.Application.Current.Exit();
            return;
        }

        var explore = app.ExploreScreenModel();
        foreach (var size in Sizes)
        {
            await Resize(size);
            foreach (var appearance in new[] { AppAppearance.Light, AppAppearance.Dark })
            {
                app.Appearance = appearance;
                var suffix = $"{size.Label}-{(appearance == AppAppearance.Light ? "light" : "dark")}";
                app.Go(AppModel.Section.Home);
                await Snap($"home-{suffix}");
                if (app.Progress.Goal?.List is not null)
                {
                    app.GoToGoal();
                    await Snap($"goal-{suffix}");
                }
                app.Go(AppModel.Section.Explore);
                await Task.Delay(300);
                explore.RefreshIfNeeded();
                foreach (var category in explore.Categories.Select(c => c.Id).ToList())
                {
                    explore.Category = category;
                    await Snap($"explore-{category}-{suffix}");
                }
                explore.Category = "dsa";
                explore.Search = "longest sub";
                await Snap($"explore-search-{suffix}");
                // A search in a column of subjects stays in the subject lit, and keeps going when another is chosen.
                explore.Show("system-design");
                explore.Search = "recommendation";
                await Snap($"explore-subject-search-{suffix}");
                if (explore.Subjects.FirstOrDefault(s => s.Id != explore.Track && explore.ShownCount(s) > 0) is { } other)
                {
                    explore.ChooseSubject(other.Id);
                    await Snap($"explore-subject-search-moved-{suffix}");
                }
                explore.Show("fundamentals");
                explore.ChooseSubject("python");
                explore.Search = "tcp handshake";
                await Snap($"explore-subject-search-elsewhere-{suffix}");
                explore.Show("dsa");
                explore.Level = 3;
                explore.Sort(ExploreModel.ColumnType.Title);
                await Snap($"explore-hard-by-title-{suffix}");
                explore.ClearFilters();
                explore.UseDefaultOrder();
                explore.Search = "zzzz no such words";
                await Snap($"explore-nothing-{suffix}");
                explore.Search = "";
                if (size.Label == "large")
                {
                    var notice = app.UserNotice;
                    app.UserNotice = UserNoticeText.Text(new UserNotice.RestoredFromSnapshot(DateTimeOffset.FromUnixTimeSeconds(1_793_000_000), "user.db.damaged"));
                    app.UpdateStatus = new SyncClient.UpdateStatus.Available("9.9.0", "Example notes for the picture.");
                    app.AppProblem = "Your progress couldn't be saved: an example for the picture.";
                    app.Go(AppModel.Section.Home);
                    await Snap($"notices-{suffix}");
                    app.UserNotice = notice;
                    app.AppProblem = null;
                    app.UpdateStatus = new SyncClient.UpdateStatus.Required("9.9.0", null);
                    await Snap($"required-{suffix}");
                    app.RefreshUpdateStatus();
                    app.TourShowsRecovery = true;
                    await Snap($"recovery-{suffix}");
                    app.TourShowsRecovery = false;
                }
            }
        }
        Microsoft.UI.Xaml.Application.Current.Exit();
    }

    /// The sections and pages beyond Home and Explore.
    private static async Task Others(AppModel app, string suffix, Func<string, Task> snap)
    {
        foreach (var section in new[] { AppModel.Section.Lists, AppModel.Section.Companies, AppModel.Section.Feed, AppModel.Section.Settings })
        {
            if (section == AppModel.Section.Settings) app.ShowSettings(SettingsPane.Account); else app.Go(section);
            await snap($"{(section == AppModel.Section.Feed ? "feed" : section.ToString().ToLowerInvariant())}-{suffix}");
        }
        app.Go(AppModel.Section.Explore);
        if (NavigationCheck.FirstQuestion(app, "dsa") is { } first)
        {
            app.OpenQuestion(first);
            await snap($"question-{suffix}");
            QuestionTabRequest.Shared.TabValue = QuestionTabRequest.Tab.AskedAt;
            await snap($"question-asked-{suffix}");
            QuestionTabRequest.Shared.TabValue = null;
        }
        app.Go(AppModel.Section.Lists);
        app.Open(new AppModel.Route.List("blind-75"));
        await snap($"list-path-{suffix}");
        app.Go(AppModel.Section.Companies);
        app.OpenCompany("amazon");
        await snap($"company-{suffix}");
        CompanyTourRequest.Asked = CompanyScreen.TabNamed("Questions");
        await snap($"company-questions-{suffix}");
        CompanyTourRequest.Asked = null;
        // A Behavioural question and a Fundamentals card, opened from Explore as a person would.
        var explore = app.ExploreScreenModel();
        foreach (var category in new[] { "behavioural", "fundamentals" })
        {
            app.Go(AppModel.Section.Explore);
            explore.Category = category;
            await Task.Delay(500);
            if (explore.ListedIDs().FirstOrDefault() is not { } first2) continue;
            app.OpenRow(first2, explore.ListedIDs(), explore.CategoryName);
            await snap($"{(category == "behavioural" ? "story" : "card")}-{suffix}");
            if (category == "fundamentals")
            {
                CardTourRequest.Shared.Reveals = true;
                await snap($"card-revealed-{suffix}");
                CardTourRequest.Shared.Reveals = false;
            }
        }
        explore.Category = "dsa";
        // Each category in one list, so the rows can be compared; and the list that has a card open beside it.
        var kept = app.Progress.MyLists;
        var rows = new List<string>();
        foreach (var category in new[] { "dsa", "system-design", "behavioural", "fundamentals" })
        {
            if (app.Repo is not { } repo) break;
            rows.AddRange(repo.QuestionIDs(repo.ExploreIDs(new CatalogRepository.ExploreQuery { Category = category, Limit = 2 })));
        }
        var id = app.CreateList("Tour: every category");
        foreach (var row in rows) app.AddToMyList(id, row);
        app.Go(AppModel.Section.Lists);
        app.Open(new AppModel.Route.List(id));
        await snap($"list-mixed-{suffix}");
        if (rows.FirstOrDefault(app.IsCard) is { } card)
        {
            app.OpenRow(card, rows, "Tour: every category", toggles: false);
            await snap($"list-card-{suffix}");
        }
        app.Back();
        app.UpdateProgress(p => p with { MyLists = kept });
    }
}
