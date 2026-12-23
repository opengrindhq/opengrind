using System.Text.Json;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The choices the Mac keeps in UserDefaults (the sidebar's width and whether it shows, a page's folds, whether the first screen was answered), in
/// `defaults.json` in the data root. What the Mac keeps in `settings.json` (the appearance, the colour, the models) is `OpenGrindSettings`, the same
/// file on both. Read with JsonDocument and written with Utf8JsonWriter, so nothing needs reflection.
public sealed class LocalDefaults
{
    private string file = "";
    /// The first screen was answered or passed by, or the welcome of an earlier version closed (`onboardingDefaultsKey`).
    public bool OnboardingDone { get; set; }
    /// Settings' list of panes, where its edge was dragged to.
    public double? SettingsListWidth { get; set; }
    public double? SidebarWidth { get; set; }
    /// The interview feed's list of posts, where its edge was dragged to.
    public double? FeedListWidth { get; set; }
    public bool ShowSidebar { get; set; } = true;
    /// A question page's side panel (`layout.questionSideWidth`).
    public double? QuestionSideWidth { get; set; }
    /// A card's panel beside a list (`layout.cardPanelWidth`).
    public double? CardPanelWidth { get; set; }
    /// Topics shown on a question's page (`library.showTopics`): they can give the approach away, so off at first.
    public bool ShowTopics { get; set; }
    /// The Asked at tab's window (`question.evidenceWindow`), as its raw value.
    public string? EvidenceWindow { get; set; }
    /// The code language a solution is read in (`question.solutionLanguage`).
    public string SolutionLanguage { get; set; } = "python";
    /// A story's steps show their question first and their answer on a tap (`question.thinkFirst`).
    public bool ThinkFirst { get; set; }
    /// What a page keeps for itself under a key of its own (the folds of a list), as UserDefaults keeps it on the Mac.
    private readonly Dictionary<string, string> values = [];
    /// Off for a tour, which never changes the person's files.
    public bool Persist { get; set; } = true;

    public string? Get(string key) => values.GetValueOrDefault(key);

    /// Keeps `value` under `key`, or forgets the key with null, and saves.
    public void Set(string key, string? value)
    {
        if (value is null) values.Remove(key); else values[key] = value;
        if (Persist) Save();
    }
    /// The subject each Explore category with a column of subjects was last on (`explore.subjects`).
    public Dictionary<string, string> ExploreSubjects { get; set; } = [];
    /// The places opened last, newest first (`search.recentPlaces`).
    public List<string> RecentPlaces { get; set; } = [];

    public static LocalDefaults Load(string root)
    {
        var settings = new LocalDefaults { file = System.IO.Path.Combine(root, "defaults.json") };
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllBytes(settings.file));
            var r = document.RootElement;
            if (r.TryGetProperty("onboardingDone", out var done)) settings.OnboardingDone = done.ValueKind == JsonValueKind.True;
            if (r.TryGetProperty("settingsListWidth", out var list) && list.TryGetDouble(out var listWidth)) settings.SettingsListWidth = listWidth;
            if (r.TryGetProperty("sidebarWidth", out var w) && w.TryGetDouble(out var width)) settings.SidebarWidth = width;
            if (r.TryGetProperty("feedListWidth", out var f) && f.TryGetDouble(out var feedWidth)) settings.FeedListWidth = feedWidth;
            if (r.TryGetProperty("showSidebar", out var s)) settings.ShowSidebar = s.ValueKind != JsonValueKind.False;
            if (r.TryGetProperty("questionSideWidth", out var q) && q.TryGetDouble(out var side)) settings.QuestionSideWidth = side;
            if (r.TryGetProperty("cardPanelWidth", out var c) && c.TryGetDouble(out var cardWidth)) settings.CardPanelWidth = cardWidth;
            if (r.TryGetProperty("showTopics", out var t)) settings.ShowTopics = t.ValueKind == JsonValueKind.True;
            if (r.TryGetProperty("evidenceWindow", out var e)) settings.EvidenceWindow = e.GetString();
            if (r.TryGetProperty("solutionLanguage", out var l) && l.GetString() is { Length: > 0 } language) settings.SolutionLanguage = language;
            if (r.TryGetProperty("thinkFirst", out var think)) settings.ThinkFirst = think.ValueKind == JsonValueKind.True;
            if (r.TryGetProperty("values", out var v) && v.ValueKind == JsonValueKind.Object)
            {
                foreach (var pair in v.EnumerateObject()) if (pair.Value.GetString() is { } text) settings.values[pair.Name] = text;
            }
            if (r.TryGetProperty("exploreSubjects", out var subjects) && subjects.ValueKind == JsonValueKind.Object)
            {
                foreach (var pair in subjects.EnumerateObject()) if (pair.Value.GetString() is { } subject) settings.ExploreSubjects[pair.Name] = subject;
            }
            if (r.TryGetProperty("recentPlaces", out var places) && places.ValueKind == JsonValueKind.Array)
            {
                settings.RecentPlaces = [.. places.EnumerateArray().Select(p => p.GetString()).OfType<string>()];
            }
        }
        catch { }
        return settings;
    }

    public void Save()
    {
        try
        {
            using var stream = File.Create(file);
            using var json = new Utf8JsonWriter(stream, new JsonWriterOptions { Indented = true });
            json.WriteStartObject();
            json.WriteBoolean("onboardingDone", OnboardingDone);
            if (SettingsListWidth is { } list) json.WriteNumber("settingsListWidth", list);
            if (SidebarWidth is { } width) json.WriteNumber("sidebarWidth", width);
            if (FeedListWidth is { } feed) json.WriteNumber("feedListWidth", feed);
            json.WriteBoolean("showSidebar", ShowSidebar);
            if (QuestionSideWidth is { } side) json.WriteNumber("questionSideWidth", side);
            if (CardPanelWidth is { } card) json.WriteNumber("cardPanelWidth", card);
            json.WriteBoolean("showTopics", ShowTopics);
            if (EvidenceWindow is not null) json.WriteString("evidenceWindow", EvidenceWindow);
            json.WriteString("solutionLanguage", SolutionLanguage);
            json.WriteBoolean("thinkFirst", ThinkFirst);
            if (values.Count > 0)
            {
                json.WriteStartObject("values");
                foreach (var (key, value) in values) json.WriteString(key, value);
                json.WriteEndObject();
            }
            json.WriteStartObject("exploreSubjects");
            foreach (var (category, subject) in ExploreSubjects) json.WriteString(category, subject);
            json.WriteEndObject();
            json.WriteStartArray("recentPlaces");
            foreach (var place in RecentPlaces) json.WriteStringValue(place);
            json.WriteEndArray();
            json.WriteEndObject();
        }
        catch (Exception e) { Log.Error($"defaults.json: {e.Message}"); }
    }
}
