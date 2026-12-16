namespace OpenGrind.App;

// What `NavigationTrail.cs` needs of the app for its places: the names of the sections and pages, which the app model and its screens (WinUI's)
// declare.

public enum SettingsPane { Account, Appearance }

public sealed record ExploreChoices(string Category)
{
    public bool IsSameList(ExploreChoices other) => other == this;
}

public sealed partial class AppModel
{
    public enum Section { Home, Explore, Lists, Companies, Feed, History, Settings, Share }

    public abstract record Route
    {
        public sealed record Question(string Id) : Route;
        public sealed record List(string Id) : Route;
        public sealed record SystemDesignQuestion(string Id) : Route;

        public bool IsAnsweredPage => this is Question or SystemDesignQuestion;
    }
}
