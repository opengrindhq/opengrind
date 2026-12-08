using OpenGrind.Session;

namespace OpenGrind.App;

/// What the Companies page lists in its Pinned card and its All companies card, in which order. Pure, so the rules are tested
/// without a window. `Weight` only breaks ties; nobody sees it.
public static class CompanyBrowse
{
    public sealed record Entry(string Id, string Name, int Questions, int Weight = 0);

    /// The page's two orders. The same one applies to both cards.
    public enum Order { MostAsked, Name }

    public static string Title(this Order order) => order == Order.MostAsked ? "Most asked first" : "A to Z";
    public static string Raw(this Order order) => order == Order.MostAsked ? "mostAsked" : "name";
    public static readonly Order[] Orders = [Order.MostAsked, Order.Name];

    /// Every company, or only the pinned ones.
    public enum Show { All, Pinned }

    public static string Title(this Show show) => show == Show.All ? "All" : "Pinned";
    public static string Raw(this Show show) => show == Show.All ? "all" : "pinned";
    public static readonly Show[] Shows = [Show.All, Show.Pinned];

    /// What the page shows, kept in the page memo so Back and Forward find it as it was left.
    public sealed record Choices
    {
        public Show Show { get; init; } = Show.All;
        public Order Order { get; private init; } = Order.MostAsked;
        public string Search { get; private init; } = "";
        /// An order was picked during this search, so it sorts the matches. A search begun or cleared leads with the closest name again, as
        /// Explore's does: an order picked before the search sorted the whole list, not the search.
        public bool OrderChosen { get; private init; }

        public static Choices FromMemo(IReadOnlyDictionary<string, string?> memo)
        {
            var choices = new Choices
            {
                Show = memo.GetValueOrDefault("companyShow") == "pinned" ? Show.Pinned : Show.All,
                Order = memo.GetValueOrDefault("companySort") == "name" ? Order.Name : Order.MostAsked,
                Search = memo.GetValueOrDefault("companySearch") ?? "",
            };
            return choices with { OrderChosen = memo.GetValueOrDefault("companyOrderChosen") == "1" && choices.Query.Length > 0 };
        }

        /// The memo's keys for these choices; null for each one left as a fresh visit has it.
        public Dictionary<string, string?> Memo => new()
        {
            ["companyShow"] = Show == Show.All ? null : Show.Raw(),
            ["companySort"] = Order == Order.MostAsked ? null : Order.Raw(),
            ["companySearch"] = Search.Length == 0 ? null : Search,
            ["companyOrderChosen"] = OrderChosen ? "1" : null,
        };

        public string Query => Search.Trim(' ', '\t');

        /// A search, and no order picked for it: the closest name comes first.
        public bool SortsByBestMatch => Query.Length > 0 && !OrderChosen;

        /// What the order menu's face says: the order the rows are in.
        public string OrderTitle => SortsByBestMatch ? "Best match" : Order.Title();

        public Choices Type(string text)
        {
            var wasBlank = Query.Length == 0;
            var typed = this with { Search = text };
            return wasBlank != (typed.Query.Length == 0) ? typed with { OrderChosen = false } : typed;
        }

        public Choices Pick(Order order) => this with { Order = order, OrderChosen = Query.Length > 0 };

        /// Back to the closest name first, during a search.
        public Choices PickBestMatch() => this with { OrderChosen = false };
    }

    /// What the two cards hold. An empty `Pinned` has no card.
    public sealed record Page(List<Entry> Pinned, List<Entry> All);

    /// Most questions first, the number each row shows, so no row's number contradicts its place. Then by weight, then by name.
    public static List<Entry> ByQuestions(List<Entry> entries) =>
        [.. entries.OrderByDescending(e => e.Questions).ThenByDescending(e => e.Weight).ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase)];

    /// What the Companies page's search lists: closest name first, most questions first within that. A company found by another of its names has
    /// no closeness to go by, so it comes after.
    public static List<Entry> SearchResults(List<Entry> entries, string query) =>
        CatalogRepository.ClosestNamesFirst(ByQuestions(entries), CatalogRepository.SearchWords(query), e => e.Name, keepingOthers: true);

    /// `entries` in `order`. A to Z is by name in any case, then by id, so two companies of one name keep a place.
    public static List<Entry> Ordered(List<Entry> entries, Order order) => order switch
    {
        Order.MostAsked => ByQuestions(entries),
        _ => [.. entries.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ThenBy(e => e.Id, StringComparer.Ordinal)],
    };

    /// The page. `all` is every company with questions, already in `order` (the app keeps both orders made). `everyone` holds the companies with
    /// no questions too, so one pinned before its questions went still shows in Pinned. `matches` is what the search found, closest name first,
    /// null with nothing typed: then both cards hold only matches, closest name first until an order is picked for the search. A pinned company
    /// is in All too, with its pin lit.
    public static Page MakePage(List<Entry> all, List<Entry> everyone, HashSet<string> pinned, Choices choices, List<Entry>? matches)
    {
        var pinnedOnly = choices.Show == Show.Pinned;
        if (matches is not null)
        {
            var found = choices.SortsByBestMatch ? matches : Ordered(matches, choices.Order);
            return new Page([.. found.Where(e => pinned.Contains(e.Id))], pinnedOnly ? [] : found);
        }
        return new Page(Ordered([.. everyone.Where(e => pinned.Contains(e.Id))], choices.Order), pinnedOnly ? [] : all);
    }

    /// The companies with questions that a search in Set a goal finds, by the rule every name search follows: the closest names first, each by
    /// weight then name, and a match inside a word is no match. Nothing is offered for an empty search.
    public static List<Entry> Search(List<Entry> entries, string query)
    {
        var words = CatalogRepository.SearchWords(query);
        if (words.Count == 0) return [];
        var byWeight = entries.Where(e => e.Questions > 0).OrderByDescending(e => e.Weight).ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToList();
        return CatalogRepository.ClosestNamesFirst(byWeight, words, e => e.Name);
    }
}
