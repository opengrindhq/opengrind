// Ported in part: the root and its files, and `Audio` (the audio module's layout, `AudioPaths`). Missing: `problemLibrary()` (the built catalog
// read for trying a change), which come with those modules.
namespace OpenGrind.Session;

/// Where OpenGrind keeps its files (docs/mac/architecture.md § Persistence).
///
/// Everything hangs off one root so tests, previews and the CLI can point the whole app at a
/// temporary directory with a single value.
public sealed record OpenGrindPaths
{
    /// `%LOCALAPPDATA%\OpenGrind`, or a test override.
    public string Root { get; set; }
    /// A built catalog read ahead of everything else, for trying a change before it is published
    /// (`--catalog-dir=`). Null in normal use.
    public string? LocalCatalog { get; set; }

    public OpenGrindPaths(string root, string? localCatalog = null)
    {
        Root = root;
        LocalCatalog = localCatalog;
    }

    /// `%LOCALAPPDATA%\OpenGrind`.
    public static OpenGrindPaths Standard =>
        new(OpenGrind.Runner.DataHome.Root);

    /// `settings.json`.
    public string SettingsFile => Path.Combine(Root, "settings.json");
    /// One directory per interview (`SessionStore`).
    public string Sessions => Path.Combine(Root, "sessions");
    /// A Build question's unfinished projects, per question, format and language (`BuildDraftStore`).
    public string BuildDrafts => Path.Combine(Root, "build-drafts");

    /// The folder the old downloaded catalog lived in. Nothing writes it any more; it is the user's to delete.
    public string LegacyCatalog => Path.Combine(Root, "catalog");
    /// Progress, your lists, drafts, unsent posts and the outbox, kept safe by `OpenGrindData.UserStore`.
    public string UserDatabase => Path.Combine(Root, "user.db");
    /// The plan as last seen: a status, a percentage and a date, kept so the start check needs no network (`PlanCache`).
    public string PlanFile => Path.Combine(Root, "plan.json");
    /// Launches that didn't reach the first screen (`LaunchGuard`).
    public string LaunchStateFile => Path.Combine(Root, "launch-state.json");
    /// Progress before user.db: read once, at the first launch with user.db, and left in place.
    public string ProgressFile => Path.Combine(Root, "progress.json");
    /// Models, voices and the phrase cache, as the audio module lays them out.
    public AudioPaths Audio => new(Root);
    /// Questions you flagged, on their own, so a bad record here can't touch your progress (`QuestionFlagStore`).
    public string FlagsFile => Path.Combine(Root, "flags.json");
}

/// Where the audio layer keeps files under `%LOCALAPPDATA%\OpenGrind\`: the speech models it downloads (`models\<set>\`), cloned
/// voices and their embeddings, and the phrase cache. The Mac keeps FluidAudio's Core ML models in its own folder; here every model is ours.
public sealed record AudioPaths(string Root)
{
    /// `%LOCALAPPDATA%\OpenGrind`.
    public static AudioPaths Standard => new(OpenGrindPaths.Standard.Root);

    /// The speech models OpenGrind downloads: one folder per set (silero, smartturn, eou, tdt, pocket).
    public string Models => Path.Combine(Root, "models");
    /// Cloned voice embeddings.
    public string Voices => Path.Combine(Root, "voices");
    /// The reference clips voices are cloned from (Settings, Voice, Add a voice).
    public string ClonedVoices => Path.Combine(Voices, "clones");
    /// Pre-rendered phrase audio, keyed by engine + voice + text.
    public string PhraseCache => Path.Combine(Voices, "cache");

    /// Creates `directory` (and parents) if needed and returns it.
    public static string EnsureDirectory(string directory)
    {
        Directory.CreateDirectory(directory);
        return directory;
    }
}
