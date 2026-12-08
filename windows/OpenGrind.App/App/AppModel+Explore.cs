// Explore's model and Random, from AppModel.swift (`exploreModel`, `startRandom`, `randomCandidates`) and UpdateViews.swift
// (`exploreScreenModel`).
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    /// Explore's place, filters and list: kept for the whole launch (`ExploreScreenModel()`).
    public ExploreModel? ExploreModel { get; private set; }

    public ExploreModel ExploreScreenModel()
    {
        if (ExploreModel is { } kept) return kept;
        // A launch on a data folder of its own (a tour) keeps its choices to itself.
        var made = new ExploreModel(this, ExploreSubjectMemory.ForData(Options.DataRoot, Defaults));
        ExploreModel = made;
        return made;
    }

    /// Explore's list while Explore is the page, the one Random draws from.
    private ExploreModel? RandomList => CurrentSection == Section.Explore && Path.Count == 0 ? ExploreModel : null;

    /// What Random draws from with no list given: the list Explore shows while Explore is on screen, with its category, track, filters and
    /// search; else every question.
    public List<CatalogEntry> RandomCandidates() => RandomList?.ListedEntries() ?? [];

    /// Whether Random of this kind has anything to pick: on Explore only if a listed question has that room.
    public bool CanStartRandom(SessionKind kind) => RandomList?.ListedModes.Contains(kind) ?? true;

    /// A random question from `ids` (a list's), else from what the library shows.
    public void StartRandom(SessionKind kind, List<string>? from = null) =>
        StartRandom(kind, from is null ? RandomCandidates() : [.. from.Select(Entry).OfType<CatalogEntry>()]);

    /// "Random interview": a hidden pick from the current filter (or from `ids`, for an assessment from a list).
    public void StartRandomInterview(List<string>? from = null) => StartRandom(SessionKind.Interview, from);

    public void StartRandom(SessionKind kind, List<CatalogEntry> among)
    {
        if (!IsWindowFree) return;
        var pool = among.Where(e => e.Supports(kind)).ToList();
        var last = History.FirstOrDefault(e => e.IsComplete)?.Problem.Id;
        if (RandomPick.Choose([.. pool.Select(e => (e.Id, Status(e.Id)))], kind, last) is not { } id
            || pool.FirstOrDefault(e => e.Id == id) is not { } pick) return;
        if (kind != SessionKind.Interview)
        {
            StartSession(pick.Id, kind);
            return;
        }
        // The pick's sheet over the page being browsed, which stays as it is: nothing on screen names the question.
        ReplaceSetup(new SetupModel(this, pick, isRandom: true, kind: SessionKind.Interview));
    }
}
