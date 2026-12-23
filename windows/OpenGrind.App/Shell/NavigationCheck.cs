// Ported in part: the checks that go through the app's own navigation (a back button's name and where it goes, a goal taking Home's place, a
// pinned row, Companies' and the company page's choices kept, a card beside its list and its keys' actions). Missing: the clicks and drags the
// Mac sends through AppKit's event queue (a back button is `Back()` here, a key is the action it runs), the search field's focus, the start sheet,
// the room's way out and the side panels' drags: none of those screens, or the events to drive them, are on Windows yet.
using OpenGrind.Session;

namespace OpenGrind.App;

/// The shell tour's last part (`--shell-tour --tour-others`): moves through the library the way a person would and checks that each back button
/// names the place it returns to and gets there. Each check is logged and written to `navigation-check.txt` beside the pictures.
public static class NavigationCheck
{
    public static async Task Run(AppModel app, string directory, Func<string, Task> snap)
    {
        var lines = new List<string>();
        void Check(string what, bool passed)
        {
            lines.Add($"{(passed ? "PASS" : "FAIL")} {what}");
            if (passed) Log.Notice($"Navigation check: {what}"); else Log.Error($"Navigation check failed: {what}");
        }
        static Task Settle() => Task.Delay(800);

        // Home is only there with no goal: the check runs without one, and puts yours back at the end of this part.
        var goalBefore = app.Progress.Goal;
        app.UpdateProgress(p => p with { Goal = null });

        // A company opened from Home goes back to Home, not to Companies.
        app.Go(AppModel.Section.Home);
        await Settle();
        app.Open(new AppModel.Route.Company("amazon"), AppModel.Section.Companies);
        await Settle();
        Check($"a company opened from Home says ‹ Home (it says ‹ {app.BackTitle})", app.BackTitle == "Home");
        await snap("nav-company-from-home");
        app.Back();
        Check("its back button shows Home", app.CurrentSection == AppModel.Section.Home && app.Path.Count == 0);

        // With a goal Home goes: the goal's tile takes its row, Home's place is the Goal page, and Back from a page opened on Home
        // finds the Goal page. Clearing the goal on its page brings Home back and leaves the list open.
        // The goal is put back as it was.
        var goalList = app.CreateList("Navigation check goal");
        if (app.Repo?.QuestionIDs(app.Repo.ExploreIDs(new CatalogRepository.ExploreQuery { Limit = 1 })).FirstOrDefault() is { } first) app.AddToMyList(goalList, first);
        app.Go(AppModel.Section.Home);
        app.Open(new AppModel.Route.Company("amazon"));
        await Settle();
        app.SetGoal("Navigation check", goalList);
        await Settle();
        Check("a goal takes Home out of the sidebar", !app.SidebarSections.Contains(AppModel.Section.Home));
        Check($"a page opened on Home moves to its own section (it is in {app.CurrentSection.Title()})", app.CurrentSection == AppModel.Section.Companies);
        Check($"its Back names the goal (it says ‹ {app.BackTitle})", app.BackTitle == "Navigation check");
        await snap("nav-goal-replaces-home");
        app.Back();
        Check("its back button shows the Goal page", app.LitGoal);
        app.Go(AppModel.Section.Home);
        await Settle();
        Check("Home's place is the Goal page", app.LitGoal && app.CurrentSection == AppModel.Section.Lists);
        app.GoToGoal();
        await Settle();
        Check($"the goal tile opens the Goal page under Lists (it says ‹ {app.BackTitle})", app.LitGoal && app.BackTitle == "Lists");
        Log.Notice("Navigation check: clearing the goal");
        try { app.ClearGoal(); }
        catch (Exception error) { Log.Error($"Navigation check: clearing the goal threw {error}"); }
        Log.Notice("Navigation check: goal cleared");
        await Settle();
        Check("clearing the goal on its page brings Home back and stays on the list", app.SidebarSections.FirstOrDefault() == AppModel.Section.Home && app.Path is [AppModel.Route.List shown] && shown.Id == goalList && !app.LitGoal);
        await snap("nav-goal-cleared");
        app.DeleteMyList(goalList);
        app.UpdateProgress(p => p with { Goal = goalBefore });
        await Settle();

        // A pinned row says the section the page lives in, wherever it was clicked from.
        app.Go(AppModel.Section.Lists);
        app.GoPinned(new AppModel.Route.Company("amazon"), AppModel.Section.Companies);
        await Settle();
        Check($"a pinned company says ‹ Companies (it says ‹ {app.BackTitle})", app.BackTitle == "Companies");

        // Companies keeps its choices across a company and Back: Pinned, A to Z and a search, as they were left.
        app.Go(AppModel.Section.Companies);
        app.ChooseCompanies(choices => (choices with { Show = CompanyBrowse.Show.Pinned }).Pick(CompanyBrowse.Order.Name).Type("am"));
        await Settle();
        app.Open(new AppModel.Route.Company("amazon"));
        await Settle();
        app.Back();
        var kept = app.CompaniesChoices;
        Check("back to Companies finds Pinned, A to Z and the search as left",
            app.CurrentSection == AppModel.Section.Companies && app.Path.Count == 0 && kept.Show == CompanyBrowse.Show.Pinned && kept.Order == CompanyBrowse.Order.Name && kept.Search == "am" && kept.SortsByBestMatch);
        await snap("nav-companies-kept");

        // A question from a list, then back to the list and back to Lists.
        app.Go(AppModel.Section.Lists);
        app.Open(new AppModel.Route.List("dsa-essential-150"));
        await Settle();
        if (app.List("dsa-essential-150") is { } list && app.Placements(list).FirstOrDefault()?.Item.Id is { } question)
        {
            app.Open(new AppModel.Route.Question(question));
            await Settle();
            Check($"a question opened from a list names the list (it says ‹ {app.BackTitle})", app.BackTitle == app.ShortName(list));
            await snap("nav-question-from-list");
            app.Back();
            Check("back from the question shows the list", app.CurrentSection == AppModel.Section.Lists && app.Path.SequenceEqual([new AppModel.Route.List(list.Id)]));
            app.Back();
            Check("back from the list shows Lists", app.CurrentSection == AppModel.Section.Lists && app.Path.Count == 0);
        }
        else Check("the DSA Essential 150 list has questions", false);

        // The company page keeps its tab: Questions, a question, back to Questions.
        app.Go(AppModel.Section.Companies);
        app.OpenCompany("amazon");
        await Settle();
        CompanyTourRequest.Asked = CompanyScreen.TabNamed("Questions");
        await Settle();
        if (app.Repo?.CompanyQuestions("amazon", "dsa", null, null, 1).Rows.FirstOrDefault()?.Id is { } asked)
        {
            app.Open(new AppModel.Route.Question(asked));
            await Settle();
            Check($"a question from a company names the company (it says ‹ {app.BackTitle})", app.BackTitle == app.CompanyName("amazon"));
            app.Back();
            Check("back to the company finds its Questions tab", app.Path.SequenceEqual([new AppModel.Route.Company("amazon")]) && app.Memo("tab") == "Questions");
            await snap("nav-company-tab-kept");
        }
        else Check("Amazon has a DSA question", false);
        CompanyTourRequest.Asked = null;

        // A behavioural question from a company opens its story page over the company, and Back returns to it.
        if (FirstQuestion(app, "behavioural") is { } story)
        {
            app.OpenQuestion(story);
            await Settle();
            Check($"a behavioural question opens its story page over the company (it says ‹ {app.BackTitle})",
                app.CurrentSection == AppModel.Section.Companies && app.Path.SequenceEqual([new AppModel.Route.Company("amazon"), new AppModel.Route.Story(story)]) && app.BackTitle == app.CompanyName("amazon"));
            await snap("nav-story-from-company");
            app.Back();
            Check("back from the story page shows the company", app.CurrentSection == AppModel.Section.Companies && app.Path.SequenceEqual([new AppModel.Route.Company("amazon")]));
        }
        else Check("the catalog has a Behavioural question", false);

        // Cards from Explore: the card opens beside the list, Down steps, Space then 1 marks and opens the next, Enter closes. From a company it
        // opens in Explore, Back returns there and Forward finds the panel open. The keys run the actions the panel's keys run.
        var explore = app.ExploreScreenModel();
        var companyPlace = app.Place;
        app.Go(AppModel.Section.Explore);
        explore.Category = "fundamentals";
        await Settle();
        var cards = explore.ListedIDs().Take(3).ToList();
        if (cards.Count == 3)
        {
            app.ShowCard(cards[0], explore.ListedIDs(), explore.CategoryName);
            await Settle();
            Check($"a card from Explore opens beside the list (open {app.OpenCardID ?? "none"})", app.Path.Count == 0 && app.OpenCardID == cards[0]);
            await snap("nav-card-from-explore");
            app.StepCard(1);
            Check($"Down steps to the next card without a new page", app.Path.Count == 0 && app.OpenCardID == cards[1]);
            var before = app.Rooms.Marks.GetValueOrDefault(cards[1])?.Seen ?? 0;
            var panel = new CardPanelModel();
            panel.Show(cards[1], app.Rooms);
            panel.ToggleReveal();
            app.MarkCard(CardMark.Knew, panel);
            Check("Space then 1 marks the card Knew it and opens the next",
                app.Rooms.Marks.GetValueOrDefault(cards[1])?.Mark == CardMark.Knew && app.Rooms.Marks.GetValueOrDefault(cards[1])?.Seen == before + 1 && app.OpenCardID == cards[2]);
            app.CloseCard();
            Check("Enter closes the open card", app.OpenCardID is null);
            app.Navigate(companyPlace);
            await Settle();
            app.OpenQuestion(cards[0]);
            await Settle();
            Check($"a card from a company opens in Explore (it says ‹ {app.BackTitle})",
                app.CurrentSection == AppModel.Section.Explore && app.OpenCardID == cards[0] && app.BackTitle == app.CompanyName("amazon"));
            app.Back();
            Check("back from Explore shows the company", app.CurrentSection == AppModel.Section.Companies && app.Path.SequenceEqual([new AppModel.Route.Company("amazon")]));
            app.Forward();
            await Settle();
            Check("forward finds the panel open", app.CurrentSection == AppModel.Section.Explore && app.Path.Count == 0 && app.OpenCardID == cards[0]);
        }
        else Check("Fundamentals has three cards", false);
        explore.Category = "dsa";

        // A category on Home opens Explore with a way back; Forward undoes the Back.
        app.Go(AppModel.Section.Home);
        await Settle();
        explore.Show("dsa");
        app.Show(AppModel.Section.Explore);
        await Settle();
        Check("Explore opened from a Home card says ‹ Home", app.CanGoBack && app.BackTitle == "Home");
        await snap("nav-explore-from-home");
        app.Back();
        Check("its back row shows Home", app.CurrentSection == AppModel.Section.Home && app.Path.Count == 0);
        app.Forward();
        await Settle();
        Check("Forward returns to Explore", app.CurrentSection == AppModel.Section.Explore && app.CanGoBack);

        // The sidebar's row for the section on screen goes to its first page, and Back returns to the page you left.
        app.Go(AppModel.Section.Lists);
        app.Open(new AppModel.Route.List("dsa-essential-150"));
        var listName = app.List("dsa-essential-150")?.Name;
        app.Go(AppModel.Section.Lists);
        Check($"the sidebar row of the section on screen shows its first page, and Back names the list (it says ‹ {app.BackTitle})",
            app.Path.Count == 0 && app.CanGoBack && app.BackTitle == listName);

        await File.WriteAllTextAsync(System.IO.Path.Combine(directory, "navigation-check.txt"), string.Join("\n", lines) + "\n");
    }

    /// The first question listed in a category.
    public static string? FirstQuestion(AppModel app, string category)
    {
        if (app.Repo is not { } repo) return null;
        var query = new CatalogRepository.ExploreQuery { Category = category, Limit = 1 };
        return repo.QuestionIDs(repo.ExploreIDs(query)).FirstOrDefault();
    }
}
