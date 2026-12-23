using OpenGrind.Session;

namespace OpenGrind.App;

/// What a stop opens on Home beyond its page: a box over it, or letters typed. Nothing but a tour sets it.
public sealed class HomeTourRequest
{
    public static HomeTourRequest Shared { get; } = new();

    public abstract record BoxType
    {
        public sealed record Change : BoxType;
        public sealed record More : BoxType;
        public sealed record Company(string Text) : BoxType;
        /// An open list's: the goal box, the ⋯ menu, and Add questions.
        public sealed record Goal : BoxType;
        public sealed record Menu : BoxType;
        public sealed record Add : BoxType;
    }

    private BoxType? box;
    public BoxType? Box
    {
        get => box;
        set { if (box == value) return; box = value; Changed?.Invoke(); }
    }

    public event Action? Changed;

    /// Runs `show` with the box asked for while `view` is on screen.
    public void Follow(Microsoft.UI.Xaml.FrameworkElement view, Action<BoxType?> show)
    {
        void Now() => show(box);
        view.Loaded += (_, _) => { Changed += Now; if (box is not null) view.DispatcherQueue.TryEnqueue(Now); };
        view.Unloaded += (_, _) => Changed -= Now;
    }

    /// The first screen's answers.
    public Preparing? Preparing { get; set; }
}

/// The shared tour's stops for the first screen, Home and Lists: who they are for, what is open over them, and what a few weeks of use
/// leave on them.
public static partial class SharedTour
{
    /// `swe+ml@3-5`: choices and years by their ids in shared/home.json; `none` for neither.
    private static Preparing? PreparingOf(string text)
    {
        if (text == "none") return new Preparing();
        var parts = text.Split('@');
        if (parts.Length != 2 || HomeFile.Shared.Years.FirstOrDefault(y => y.Id == parts[1]) is not { } years) return null;
        var choices = parts[0].Split('+').ToList();
        return choices.All(id => HomeFile.Shared.Choices.Any(c => c.Id == id)) ? new Preparing { Choices = choices, Years = years.Id } : null;
    }

    /// `home:<who>[/<round>[/<box>]]` and `lists:<who>`.
    private static bool OpenHome(string screen, string argument, AppModel app)
    {
        var parts = argument.Split('/');
        if (PreparingOf(parts[0]) is not { } who) return false;
        app.UpdateSettings(s => s.Preparing = who);
        if (parts.Length > 1 && HomeFile.Shared.TabsFor(who).All(t => t.Id != parts[1])) return false;
        app.Go(AppModel.Section.History);
        // The page reads its tab as it is made, so the tab goes with the place.
        app.Navigate(new LibraryPlace(screen == "lists" ? AppModel.Section.Lists : AppModel.Section.Home, memo: parts.Length > 1 ? new() { ["round"] = parts[1] } : null));
        if (parts.Length < 3) return true;
        if (parts[2] == "change") HomeTourRequest.Shared.Box = new HomeTourRequest.BoxType.Change();
        else if (parts[2] == "more") HomeTourRequest.Shared.Box = new HomeTourRequest.BoxType.More();
        else if (parts[2].Split('=') is ["company", var text]) HomeTourRequest.Shared.Box = new HomeTourRequest.BoxType.Company(text);
        else return false;
        return true;
    }

    /// `random:<question id>`: the question as Home's Random question opens it.
    private static bool OpenRandom(string id, AppModel app)
    {
        if (app.PageRoute(id) is not { } route || app.Entry(id) is null) return false;
        app.Go(AppModel.Section.History);
        app.Go(AppModel.Section.Home);
        app.Navigate(new LibraryPlace(app.CurrentSection, [route], memo: new() { [AppModel.RandomMemoKey] = "coding" }));
        return true;
    }

    /// The names of the sample lists, by what `list:` calls them after `weeks`, `own` or `goal`.
    private static readonly Dictionary<string, string> sampleLists = new()
    {
        ["own-graphs"] = "Graphs I keep missing", ["own-designs"] = "Weekend designs", ["own-onsite"] = "Google onsite", ["own-empty"] = "January interviews",
    };

    /// `weeks:<open>`, `own:<open>` and `goal:<open>`: a stop after a few weeks of use, each adding to the one before. Questions done and
    /// tried; two pinned lists and lists of your own; a goal two weeks away. What was there before comes back after the picture.
    private static void AddSampleUse(string level, AppModel app)
    {
        var coding = app.List("blind-75")?.List.AllItems.Select(i => i.Id).ToList() ?? [];
        var designs = app.List("system-design-hld-core")?.List.AllItems.Select(i => i.Id).ToList() ?? [];
        var marks = new Dictionary<string, LocalProgress.Mark>(app.Progress.Marks);
        foreach (var index in new[] { 0, 1, 2, 4, 10, 11, 13, 14, 16, 22, 23, 25, 28 }.Where(i => i < coding.Count)) marks[coding[index]] = new(QuestionStatus.Solved, DateTimeOffset.Now);
        foreach (var index in new[] { 3, 12 }.Where(i => i < coding.Count)) marks[coding[index]] = new(QuestionStatus.Attempted, DateTimeOffset.Now);
        foreach (var id in designs.Take(3)) marks[id] = new(QuestionStatus.Solved, DateTimeOffset.Now);
        app.UpdateProgress(p => p with { Marks = marks });
        if (level == "weeks") return;
        string[] graphs = ["number-of-islands", "clone-graph", "course-schedule", "pacific-atlantic-water-flow", "alien-dictionary", "graph-valid-tree", "rotting-oranges", "word-ladder", "network-delay-time"];
        app.CreateList(sampleLists["own-empty"]);
        app.CreateList(sampleLists["own-designs"], [("System design", designs.Skip(4).Take(8).ToList())]);
        app.CreateList(sampleLists["own-graphs"], [("Coding", graphs.Where(id => app.Entry(id) is not null).ToList())]);
        // Under the topics of the list they come from, as bringing that list in leaves them.
        var asked = coding.Take(28).ToHashSet();
        var topics = (app.List("blind-75")?.List.Groups ?? []).Select(g => (g.Name, Questions: g.AllItems.Select(i => i.Id).Where(asked.Contains).ToList())).Where(g => g.Questions.Count > 0).ToList();
        var onsite = app.CreateList(sampleLists["own-onsite"], [.. topics, ("System design", designs.Take(14).ToList())]);
        foreach (var id in new[] { "blind-75", "system-design-hld-core" }) if (app.List(id) is not null && !app.IsPinnedList(id)) app.TogglePinnedList(id);
        if (level != "goal") return;
        app.SetGoal(sampleLists["own-onsite"], onsite, DateTimeOffset.Now.AddDays(14), "google", "swe", "mid");
    }
}
