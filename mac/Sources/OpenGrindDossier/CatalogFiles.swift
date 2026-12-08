import Foundation
import OpenGrindCore

/// `index.json`: every question's listing fields, for Explore and search.
public struct CatalogIndex: Codable, Sendable, Hashable {
    public var questions: [Listing]

    public init(questions: [Listing]) { self.questions = questions }

    public struct Listing: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var title: String
        public var summary: String
        public var knownAs: [String]?
        public var domain: String
        public var difficulty: Difficulty
        public var topics: CatalogQuestion.Topics
        /// `reported`, `draft`, `verified` or `reviewed` (docs/catalog-format.md § Not stored per question).
        public var status: String
        public var related: [CatalogQuestion.Related]?
        /// The rooms the question has (`practice`, `learn`, `interview`), derived by the build from which
        /// files it ships. Missing in an older index: all three.
        public var modes: [String]?

        public init(
            id: String, title: String, summary: String, knownAs: [String]? = nil, domain: String = "dsa",
            difficulty: Difficulty, topics: CatalogQuestion.Topics, status: String = "verified",
            related: [CatalogQuestion.Related]? = nil, modes: [String]? = nil
        ) {
            self.id = id; self.title = title; self.summary = summary; self.knownAs = knownAs; self.domain = domain
            self.difficulty = difficulty; self.topics = topics; self.status = status; self.related = related; self.modes = modes
        }
    }
}

/// `topics.json`: domain → group id → group.
public struct CatalogTopics: Codable, Sendable, Hashable {
    public var dsa: [String: Group]
    /// The SQL questions' groups. Missing in a topics file from before SQL.
    public var sql: [String: Group]?

    public init(dsa: [String: Group], sql: [String: Group]? = nil) { self.dsa = dsa; self.sql = sql }

    /// A group by its id, in the DSA taxonomy or the SQL one (their ids never overlap).
    private func group(_ id: String) -> Group? { dsa[id] ?? sql?[id] }

    public struct Group: Codable, Sendable, Hashable {
        public var name: String
        public var subtopics: [String: String]?
    }

    /// "two-pointers/opposite-ends" → "From opposite ends"; a group id alone → its name.
    public func name(of topic: String) -> String {
        let parts = topic.split(separator: "/").map(String.init)
        guard let group = parts.first.flatMap({ group($0) }) else { return topic }
        if parts.count > 1 { return group.subtopics?[parts[1]] ?? parts[1] }
        return group.name
    }

    public func groupName(of topic: String) -> String {
        let group = topic.split(separator: "/").first.map(String.init) ?? topic
        return self.group(group)?.name ?? group
    }
}

/// `companies.json`.
public struct CatalogCompanies: Codable, Sendable, Hashable {
    public var companies: [Company]

    public init(companies: [Company]) { self.companies = companies }

    public struct Company: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var name: String
        public var aliases: [String]?

        public init(id: String, name: String, aliases: [String]? = nil) {
            self.id = id; self.name = name; self.aliases = aliases
        }
    }
}

/// `lists.json`: curated lists as trees, company lists as rules (their members come from the
/// Publisher, `CompanyListMembers`).
public struct CatalogLists: Codable, Sendable, Hashable {
    public var lists: [List]

    public init(lists: [List]) { self.lists = lists }

    public struct List: Codable, Sendable, Hashable, Identifiable {
        public var id: String
        public var name: String
        public var kind: Kind
        public var description: String
        public var groups: [Group]?
        public var items: [Item]?
        public var rule: Rule?
        /// The category its questions come from (`list.category_id`); nil for a list across categories, a company's or yours.
        public var category: String?

        public init(id: String, name: String, kind: Kind, description: String, groups: [Group]? = nil, items: [Item]? = nil, rule: Rule? = nil,
                    category: String? = nil) {
            self.id = id; self.name = name; self.kind = kind; self.description = description
            self.groups = groups; self.items = items; self.rule = rule; self.category = category
        }

        /// Core and stretch both appear: only then does a row's tier say anything.
        public var mixesTiers: Bool { Set(allItems.map(\.resolvedTier)).count > 1 }

        /// Every question in the list, in order.
        public var allItems: [Item] {
            (items ?? []) + (groups ?? []).flatMap(\.allItems)
        }

        /// 0, 1 or 2 levels of grouping.
        public var depth: Int {
            guard let groups else { return 0 }
            return groups.contains { $0.groups != nil } ? 2 : 1
        }
    }

    public enum Kind: String, Codable, Sendable, Hashable, CaseIterable {
        /// `plan`: a Loop plan, one list across categories for a company's loop at a level.
        case path, classic, company, plan, mine
    }

    public struct Group: Codable, Sendable, Hashable {
        public var name: String
        public var items: [Item]?
        public var groups: [Group]?

        public init(name: String, items: [Item]? = nil, groups: [Group]? = nil) {
            self.name = name; self.items = items; self.groups = groups
        }

        public var allItems: [Item] { (items ?? []) + (groups ?? []).flatMap(\.allItems) }
    }

    public struct Item: Codable, Sendable, Hashable {
        public var id: String
        public var tier: Tier?

        public init(id: String, tier: Tier? = nil) { self.id = id; self.tier = tier }

        public var resolvedTier: Tier { tier ?? .core }
    }

    public enum Tier: String, Codable, Sendable, Hashable { case core, stretch }

    public struct Rule: Codable, Sendable, Hashable {
        public var company: String
        public var window: String
        public var size: Int
        public var groupBy: String?
        public init(company: String, window: String, size: Int, groupBy: String? = nil) {
            self.company = company; self.window = window; self.size = size; self.groupBy = groupBy
        }
    }
}
