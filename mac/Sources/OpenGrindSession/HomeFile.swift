import Foundation

/// `shared/home.json`, the one list both apps read of what Home and Lists offer: the six things someone can be preparing for, the
/// rounds each brings, the questions we picked for a round few people report, how lists are grouped and named, and the name every
/// screen gives a category. What is made of it is in `HomeRounds.swift`.
public struct HomeFile: Decodable, Sendable {
    /// A category as every screen names it. `formerly` is what the app or the catalog called it: a list of yours may still have a
    /// section of that name.
    public struct Name: Decodable, Sendable {
        public var category: String
        public var name: String
        public var formerly: [String]?
    }

    /// Something to prepare for, as first launch and Home's Change offer it.
    public struct Choice: Decodable, Sendable, Identifiable {
        public var id: String
        public var name: String
        public var line: String
        /// The role family a company's page opens at.
        public var family: String
    }

    /// How long someone has worked, with the level a company's page opens at and the rounds that are left out.
    public struct Years: Decodable, Sendable, Identifiable {
        public var id: String
        public var name: String
        public var band: String
        public var without: [String]?
    }

    /// The tabs that come when any of these choices is made. The steps are in the order the tabs stand.
    public struct Step: Decodable, Sendable {
        public var choices: [String]
        public var tabs: [String]
    }

    /// Where a round's ten questions on Home come from.
    public enum Shows: String, Decodable, Sendable {
        /// Asked in the last six months, most asked first.
        case lately
        /// The most asked ever.
        case mostAsked = "most-asked"
        /// `picks`, in their order.
        case picks
        /// It never has a tab on Home.
        case none
    }

    /// A kind of interview round: a tab on Home and in a list of several kinds.
    public struct Round: Decodable, Sendable, Identifiable {
        public var id: String
        public var name: String
        public var category: String
        /// Nil for the category's questions that no other round's track takes.
        public var track: String?
        public var shows: Shows
        public var heading: String
        public var line: String
        /// Its short lists, first the one to start with.
        public var lists: [String]
        public var picks: [String]?
    }

    /// Lists that stand together on the Lists page.
    public struct Group: Decodable, Sendable, Identifiable {
        public var name: String
        public var rounds: [String]
        public var lists: [String]
        public var id: String { name }
    }

    /// A catalog list's words: its name where the catalog's isn't the one we show, the few words on its row, the line on its card and
    /// what its page says. The catalog's own stand in for any that is missing. `formerly` is the name a goal set before then was saved with.
    public struct ListWords: Decodable, Sendable {
        public var name: String?
        public var formerly: String?
        public var line: String?
        public var card: String?
        public var about: String?
    }

    public var names: [Name]
    public var choices: [Choice]
    public var years: [Years]
    /// The tabs everyone has, first.
    public var everyone: [String]
    public var plan: [Step]
    /// The choices whose tabs Home shows to someone who made none.
    public var undecided: [String]
    /// Every round, in the order the tabs of a list stand.
    public var rounds: [Round]
    /// The rounds Home's last line leads to, unless they have a tab.
    public var alsoHere: [String]
    public var groups: [Group]
    /// Groups that stay folded on the Lists page until they are asked for.
    public var folded: [Group]
    public var lists: [String: ListWords]

    /// Found the way `ServerFile` finds its file: `Bundle.module` stops the app with no word of what is missing.
    public static let shared: HomeFile = {
        for folder in ServerFile.resourceBundleFolders {
            guard let file = Bundle(url: folder.appending(path: "OpenGrind_OpenGrindSession.bundle"))?.url(forResource: "home", withExtension: "json"),
                  let data = try? Data(contentsOf: file) else { continue }
            do { return try JSONDecoder().decode(HomeFile.self, from: data) } catch { fatalError("home.json can't be read: \(error)") }
        }
        fatalError("home.json is missing from the app's resources")
    }()
}

/// What someone said they are preparing for, on the first screen or in Home's Change. Empty while they haven't said.
public struct Preparing: Codable, Sendable, Hashable {
    /// Ids of `HomeFile.choices`.
    public var choices: [String] = []
    /// An id of `HomeFile.years`, or empty.
    public var years = ""

    public init(choices: [String] = [], years: String = "") {
        self.choices = choices
        self.years = years
    }

    /// Both questions are answered.
    public var isComplete: Bool { !choices.isEmpty && !years.isEmpty }
}
