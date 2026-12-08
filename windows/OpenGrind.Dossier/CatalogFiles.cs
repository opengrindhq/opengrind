// Ported in part: CatalogIndex, CatalogTopics, CatalogCompanies and CatalogLists. Missing: CatalogLists' JSON coding (`lists.json`):
// the Windows app reads lists from catalog.db, and `rule` and `tier` are `RuleValue` and `TierValue` here.
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// `index.json`: every question's listing fields, for Explore and search.
public sealed record CatalogIndex
{
    [JsonRequired] public List<Listing> Questions { get; set; } = [];

    public CatalogIndex(List<Listing> questions) { Questions = questions; }

    [JsonConstructor] internal CatalogIndex() { }

    public sealed record Listing
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Title { get; set; } = "";
        [JsonRequired] public string Summary { get; set; } = "";
        public List<string>? KnownAs { get; set; }
        [JsonRequired] public string Domain { get; set; } = "dsa";
        [JsonRequired] public Difficulty Difficulty { get; set; }
        [JsonRequired] public CatalogQuestion.TopicsType Topics { get; set; } = null!;
        /// `reported`, `draft`, `verified` or `reviewed` (docs/catalog-format.md § Not stored per question).
        [JsonRequired] public string Status { get; set; } = "verified";
        public List<CatalogQuestion.RelatedType>? Related { get; set; }
        /// The rooms the question has (`practice`, `learn`, `interview`), derived by the build from which files it ships. Missing in
        /// an older index: all three.
        public List<string>? Modes { get; set; }
    }
}

/// `topics.json`: domain → group id → group.
public sealed record CatalogTopics
{
    [JsonRequired] public Dictionary<string, Group> Dsa { get; set; } = [];
    /// The SQL questions' groups. Missing in a topics file from before SQL.
    public Dictionary<string, Group>? Sql { get; set; }

    public CatalogTopics(Dictionary<string, Group> dsa, Dictionary<string, Group>? sql = null) { Dsa = dsa; Sql = sql; }

    [JsonConstructor] internal CatalogTopics() { }

    /// A group by its id, in the DSA taxonomy or the SQL one (their ids never overlap).
    private Group? GroupOf(string id) => Dsa.GetValueOrDefault(id) ?? Sql?.GetValueOrDefault(id);

    public sealed record Group
    {
        [JsonRequired] public string Name { get; set; } = "";
        public Dictionary<string, string>? Subtopics { get; set; }
    }

    /// "two-pointers/opposite-ends" → "From opposite ends"; a group id alone → its name.
    public string NameOf(string topic)
    {
        var parts = topic.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0 || GroupOf(parts[0]) is not { } group) return topic;
        if (parts.Length > 1) return group.Subtopics?.GetValueOrDefault(parts[1]) ?? parts[1];
        return group.Name;
    }

    public string GroupName(string topic)
    {
        var parts = topic.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var group = parts.Length > 0 ? parts[0] : topic;
        return GroupOf(group)?.Name ?? group;
    }
}

/// `companies.json`.
public sealed record CatalogCompanies
{
    [JsonRequired] public List<Company> Companies { get; set; } = [];

    public CatalogCompanies(List<Company> companies) { Companies = companies; }

    [JsonConstructor] internal CatalogCompanies() { }

    public sealed record Company
    {
        [JsonRequired] public string Id { get; set; } = "";
        [JsonRequired] public string Name { get; set; } = "";
        public List<string>? Aliases { get; set; }

        public Company(string id, string name, List<string>? aliases = null) { Id = id; Name = name; Aliases = aliases; }

        [JsonConstructor] internal Company() { }
    }
}

/// `lists.json`: curated lists as trees, company lists as rules (their members come from the Publisher, `CompanyListMembers`).
public sealed record CatalogLists(List<CatalogLists.List> Lists)
{
    public sealed record List(
        string Id, string Name, CatalogLists.Kind Kind, string Description, List<CatalogLists.Group>? Groups = null, List<CatalogLists.Item>? Items = null,
        CatalogLists.Rule? RuleValue = null, string? Category = null)
    {
        public string Id { get; set; } = Id;
        public string Name { get; set; } = Name;
        public CatalogLists.Kind Kind { get; set; } = Kind;
        public string Description { get; set; } = Description;
        public List<CatalogLists.Group>? Groups { get; set; } = Groups;
        public List<CatalogLists.Item>? Items { get; set; } = Items;
        /// `rule` in Swift; the name clashes with the nested type.
        public CatalogLists.Rule? RuleValue { get; set; } = RuleValue;
        /// The category its questions come from (`list.category_id`); null for a list across categories, a company's or yours.
        public string? Category { get; set; } = Category;

        /// Core and stretch both appear: only then does a row's tier say anything.
        public bool MixesTiers => AllItems.Select(i => i.ResolvedTier).Distinct().Count() > 1;

        /// Every question in the list, in order.
        public List<CatalogLists.Item> AllItems => [.. Items ?? [], .. (Groups ?? []).SelectMany(g => g.AllItems)];

        /// 0, 1 or 2 levels of grouping.
        public int Depth => Groups is null ? 0 : Groups.Any(g => g.Groups is not null) ? 2 : 1;
    }

    public enum Kind
    {
        /// `plan`: a Loop plan, one list across categories for a company's loop at a level.
        Path, Classic, Company, Plan, Mine,
    }

    public sealed record Group(string Name, List<CatalogLists.Item>? Items = null, List<CatalogLists.Group>? Groups = null)
    {
        public string Name { get; set; } = Name;
        public List<CatalogLists.Item>? Items { get; set; } = Items;
        public List<CatalogLists.Group>? Groups { get; set; } = Groups;

        public List<CatalogLists.Item> AllItems => [.. Items ?? [], .. (Groups ?? []).SelectMany(g => g.AllItems)];
    }

    public sealed record Item(string Id, CatalogLists.Tier? TierValue = null)
    {
        public string Id { get; set; } = Id;
        /// `tier` in Swift; the name clashes with the nested type.
        public CatalogLists.Tier? TierValue { get; set; } = TierValue;

        public CatalogLists.Tier ResolvedTier => TierValue ?? CatalogLists.Tier.Core;
    }

    public enum Tier { Core, Stretch }

    public sealed record Rule(string Company, string Window, int Size, string? GroupBy = null);
}
