using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Session;

/// `shared/home.json`, the one list both apps read of what Home and Lists offer: the six things someone can be preparing for, the
/// rounds each brings, the questions we picked for a round few people report, how lists are grouped and named, and the name every
/// screen gives a category. What is made of it is in `HomeRounds.cs`.
public sealed partial record HomeFile
{
    /// A category as every screen names it. `Formerly` is what the app or the catalog called it: a list of yours may still have a
    /// section of that name.
    public sealed record NameType
    {
        [JsonRequired] public string Category { get; init; } = "";
        [JsonRequired] public string Name { get; init; } = "";
        public List<string>? Formerly { get; init; }
    }

    /// Something to prepare for, as first launch and Home's Change offer it.
    public sealed record Choice
    {
        [JsonRequired] public string Id { get; init; } = "";
        [JsonRequired] public string Name { get; init; } = "";
        [JsonRequired] public string Line { get; init; } = "";
        /// The role family a company's page opens at.
        [JsonRequired] public string Family { get; init; } = "";
    }

    /// How long someone has worked, with the level a company's page opens at and the rounds that are left out.
    public sealed record YearsType
    {
        [JsonRequired] public string Id { get; init; } = "";
        [JsonRequired] public string Name { get; init; } = "";
        [JsonRequired] public string Band { get; init; } = "";
        public List<string>? Without { get; init; }
    }

    /// The tabs that come when any of these choices is made. The steps are in the order the tabs stand.
    public sealed record Step
    {
        [JsonRequired] public List<string> Choices { get; init; } = [];
        [JsonRequired] public List<string> Tabs { get; init; } = [];
    }

    /// Where a round's ten questions on Home come from.
    [JsonConverter(typeof(JsonStringEnumConverter<ShowsType>))]
    public enum ShowsType
    {
        /// Asked in the last six months, most asked first.
        [JsonStringEnumMemberName("lately")] Lately,
        /// The most asked ever.
        [JsonStringEnumMemberName("most-asked")] MostAsked,
        /// `Picks`, in their order.
        [JsonStringEnumMemberName("picks")] Picks,
        /// It never has a tab on Home.
        [JsonStringEnumMemberName("none")] None,
    }

    /// A kind of interview round: a tab on Home and in a list of several kinds.
    public sealed record Round
    {
        [JsonRequired] public string Id { get; init; } = "";
        [JsonRequired] public string Name { get; init; } = "";
        [JsonRequired] public string Category { get; init; } = "";
        /// Null for the category's questions that no other round's track takes.
        public string? Track { get; init; }
        [JsonRequired] public ShowsType Shows { get; init; }
        [JsonRequired] public string Heading { get; init; } = "";
        [JsonRequired] public string Line { get; init; } = "";
        /// Its short lists, first the one to start with.
        [JsonRequired] public List<string> Lists { get; init; } = [];
        public List<string>? Picks { get; init; }
    }

    /// Lists that stand together on the Lists page.
    public sealed record Group
    {
        [JsonRequired] public string Name { get; init; } = "";
        [JsonRequired] public List<string> Rounds { get; init; } = [];
        [JsonRequired] public List<string> Lists { get; init; } = [];
    }

    /// A catalog list's words: its name where the catalog's isn't the one we show, the few words on its row, the line on its card and
    /// what its page says. The catalog's own stand in for any that is missing. `Formerly` is the name a goal set before then was saved with.
    public sealed record ListWords
    {
        public string? Name { get; init; }
        public string? Formerly { get; init; }
        public string? Line { get; init; }
        public string? Card { get; init; }
        public string? About { get; init; }
    }

    [JsonRequired] public List<NameType> Names { get; init; } = [];
    [JsonRequired] public List<Choice> Choices { get; init; } = [];
    [JsonRequired] public List<YearsType> Years { get; init; } = [];
    /// The tabs everyone has, first.
    [JsonRequired] public List<string> Everyone { get; init; } = [];
    [JsonRequired] public List<Step> Plan { get; init; } = [];
    /// The choices whose tabs Home shows to someone who made none.
    [JsonRequired] public List<string> Undecided { get; init; } = [];
    /// Every round, in the order the tabs of a list stand.
    [JsonRequired] public List<Round> Rounds { get; init; } = [];
    /// The rounds Home's last line leads to, unless they have a tab.
    [JsonRequired] public List<string> AlsoHere { get; init; } = [];
    [JsonRequired] public List<Group> Groups { get; init; } = [];
    /// Groups that stay folded on the Lists page until they are asked for.
    [JsonRequired] public List<Group> Folded { get; init; } = [];
    [JsonRequired] public Dictionary<string, ListWords> Lists { get; init; } = [];

    private static readonly Lazy<HomeFile> shared = new(() =>
    {
        using var stream = typeof(HomeFile).Assembly.GetManifestResourceStream("shared/home.json")
            ?? throw new InvalidOperationException("home.json is missing from the app's resources");
        return JsonSerializer.Deserialize(stream, SessionJson.Default.HomeFile) ?? throw new InvalidOperationException("home.json is empty");
    });

    public static HomeFile Shared => shared.Value;
}

/// What someone said they are preparing for, on the first screen or in Home's Change. Empty while they haven't said.
public sealed record Preparing
{
    /// Ids of `HomeFile.Choices`.
    public List<string> Choices { get; set; } = [];
    /// An id of `HomeFile.Years`, or empty.
    public string Years { get; set; } = "";

    /// Both questions are answered.
    [JsonIgnore] public bool IsComplete => Choices.Count > 0 && Years.Length > 0;

    public bool Equals(Preparing? other) => other is not null && Years == other.Years && Choices.SequenceEqual(other.Choices);
    public override int GetHashCode() => HashCode.Combine(Years, Choices.Count);
}
