using OpenGrind.Session;

namespace OpenGrind.App;

/// Voices the pickers offer for each engine. `VoiceSettings.Voice == null` means the engine's default (PocketTTS `michael`, Kokoro `af_heart`, the best
/// installed system voice).
public static class VoiceCatalog
{
    /// `Id` is null for the engine's default; `clone:<id>` for a cloned voice.
    public sealed record Option(string? Id, string Name, bool IsClone = false, string? Subtitle = null, string? Group = null);

    /// PocketTTS's own voices, in the order the picker lists them (`PocketVoices.all` in the Mac's audio module, which the Windows app doesn't have yet).
    public sealed record PocketVoice(string Id, string Name, string Description);

    public static readonly PocketVoice[] PocketVoices =
    [
        new("michael", "Michael", "Male"), new("eve", "Eve", "Female"), new("jane", "Jane", "Female"), new("alba", "Alba", "Female"),
        new("bill_boerst", "Bill Boerst", "Male"), new("caro_davy", "Caro Davy", "Female"), new("peter_yearsley", "Peter Yearsley", "Male"),
        new("stuart_bell", "Stuart Bell", "Male"), new("anna", "Anna", "Female"), new("azelma", "Azelma", "Female"), new("charles", "Charles", "Male"),
        new("eponine", "Eponine", "Female"), new("fantine", "Fantine", "Female"), new("george", "George", "Male"), new("paul", "Paul", "Male"),
        new("vera", "Vera", "Female"),
    ];

    /// What PocketTTS speaks with when no voice was chosen.
    public const string DefaultPocketVoice = "michael";

    /// The engine's voices, and for PocketTTS the cloned ones after its own.
    public static List<Option> Options(VoiceEngine engine, IEnumerable<ClonedVoice>? clones = null)
    {
        clones ??= [];
        switch (engine)
        {
            case VoiceEngine.Pocket:
                // The chosen list of PocketTTS's own voices, Michael first and Eve second, then the person's clones. The default is the first,
                // as null. A setting that names one of PocketTTS's other voices keeps speaking with it, except `jean` (non-commercial corpus), which speaks as Michael.
                return
                [
                    .. PocketVoices.Select(v => new Option(v.Id == DefaultPocketVoice ? null : v.Id, v.Name, Subtitle: v.Description)),
                    .. clones.Select(c => new Option(VoiceSettings.CloneVoice(c.Id).Voice, c.Name, IsClone: true, Group: "Your voices")),
                ];
            case VoiceEngine.Kokoro:
                // A pick from Kokoro's v1.0 pack (after hearing all 32 that speak English): Heart stays the default, as null. The
                // Hindi voices read English with an Indian accent.
                return
                [
                    new Option(null, "Heart", Subtitle: "American, female"),
                    .. new (string, string, string)[]
                    {
                        ("af_alloy", "Alloy", "American, female"), ("af_nova", "Nova", "American, female"), ("af_sky", "Sky", "American, female"),
                        ("am_adam", "Adam", "American, male"), ("am_echo", "Echo", "American, male"), ("am_fenrir", "Fenrir", "American, male"),
                        ("am_onyx", "Onyx", "American, male"), ("am_puck", "Puck", "American, male"), ("bf_alice", "Alice", "British, female"),
                        ("bf_lily", "Lily", "British, female"), ("bm_daniel", "Daniel", "British, male"), ("bm_george", "George", "British, male"),
                        ("hf_beta", "Beta", "Indian, female"), ("hm_omega", "Omega", "Indian, male"),
                    }.Select(v => new Option(v.Item1, v.Item2, Subtitle: v.Item3)),
                ];
            default:
                return [new Option(null, "Best installed voice"), .. SystemVoices().Select(v => new Option(v.Id, $"{v.Name} ({v.Language})"))];
        }
    }

    /// The voices Windows has installed, as its own speech synthesiser lists them.
    public static List<(string Id, string Name, string Language)> SystemVoices()
    {
        try
        {
            return [.. Windows.Media.SpeechSynthesis.SpeechSynthesizer.AllVoices.Select(v => (v.Id, v.DisplayName, v.Language))];
        }
        catch { return []; }
    }

    /// `voice` after its engine changed: the voice kept if the engine has it (choosing a cloned voice switches to PocketTTS and must stay chosen), else
    /// the engine's default.
    public static VoiceSettings KeepingVoice(VoiceSettings voice, IEnumerable<ClonedVoice> clones)
    {
        if (voice.Voice is null || !Options(voice.Engine, clones).All(o => o.Id != voice.Voice)) return voice;
        return voice with { Voice = null };
    }

    /// What a picker shows for `voice`: its name, or that a cloned voice is gone.
    public static string Name(VoiceSettings voice, IEnumerable<ClonedVoice> clones)
    {
        if (Options(voice.Engine, clones).FirstOrDefault(o => o.Id == voice.Voice) is { } option) return option.Name;
        return voice.IsClone ? "Deleted voice" : "Default";
    }
}
