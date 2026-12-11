import Foundation
import Testing
@testable import OpenGrindCore

/// Links that open the app: every address in `shared/fixtures/core/links.json` reads as recorded, and every page `formats/links.json`
/// lists reads back as itself. The Windows twin runs the same file, so both apps read every address alike.
///
/// Record: `OPENGRIND_RECORD_LINKS=1 swift test --filter AppLinkTests` writes each case's path and exact from this code. The
/// addresses are written by hand.
@Suite struct AppLinkTests {
    struct Case: Codable {
        var address: String
        var path: String?
        var exact: Bool?
    }

    struct Cases: Codable {
        var description: String
        var cases: [Case]
    }

    static let root = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../..").standardized
    static let fixture = root.appending(path: "shared/fixtures/core/links.json")
    static let formats = root.appending(path: "formats/links.json")

    @Test func readsEveryRecordedAddress() throws {
        var file = try JSONDecoder().decode(Cases.self, from: Data(contentsOf: Self.fixture))
        if ProcessInfo.processInfo.environment["OPENGRIND_RECORD_LINKS"] == "1" {
            file.cases = file.cases.map { item in
                let link = AppLink.parse(item.address)
                return Case(address: item.address, path: link?.page.path, exact: link?.isExact)
            }
            let encoder = JSONEncoder()
            encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
            try (encoder.encode(file) + Data("\n".utf8)).write(to: Self.fixture)
            return
        }
        #expect(file.cases.count > 40)
        for item in file.cases {
            let link = AppLink.parse(item.address)
            #expect(link?.page.path == item.path, "\(item.address)")
            #expect(link?.isExact == item.exact, "\(item.address)")
        }
    }

    @Test func everyPageTheFormatListsReadsBackAsItself() throws {
        let format = try #require(try JSONSerialization.jsonObject(with: Data(contentsOf: Self.formats)) as? [String: Any])
        #expect(format["scheme"] as? String == AppLink.scheme)
        #expect(format["webHost"] as? String == AppLink.webHost)
        #expect(Set(format["claimed"] as? [String] ?? []) == AppLink.claimed)
        #expect(Set([AppLink.webHost] + (format["otherHosts"] as? [String] ?? [])) == AppLink.webHosts)
        var names = try #require(format["listNames"] as? [String: String])
        names["description"] = nil
        #expect(names == AppLink.listNames)
        let pages = try #require(format["pages"] as? [[String: String]])
        #expect(pages.count == 15)
        for page in pages {
            let example = try #require(page["example"])
            for address in ["https://opengrind.dev/\(example)", "opengrind://\(example)"] {
                let link = try #require(AppLink.parse(address), "\(address)")
                #expect(link.isExact, "\(address)")
                // `topics` alone is Explore, which writes itself as `questions`.
                #expect(link.page.path == (example == "topics" ? "questions" : example), "\(address)")
            }
        }
    }

    @Test func aListTheSiteRenamedOpensByEitherIDAndWritesTheSites() {
        for (site, catalog) in AppLink.listNames {
            #expect(AppLink.parse("https://opengrind.dev/lists/\(site)")?.page == .list(catalog))
            #expect(AppLink.parse("opengrind://lists/\(catalog)")?.page == .list(catalog))
            #expect(AppLink.Page.list(catalog).path == "lists/\(site)")
        }
    }

    @Test func aPageWritesTheAddressesThatReadBackAsIt() {
        let pages: [AppLink.Page] = [
            .home, .question("two-sum"), .questions(category: nil), .questions(category: "sql"), .track("dynamic-programming"),
            .topic(track: "dynamic-programming", topic: "knapsack"), .companies, .company("google", family: nil, band: nil),
            .company("google", family: "swe", band: nil), .company("google", family: "swe", band: "senior"), .lists, .list("dsa-essential-150"),
            .experiences, .experience(42), .share,
        ]
        for page in pages {
            #expect(AppLink.parse(page.appAddress) == AppLink(page), "\(page.appAddress)")
            if page != .home { #expect(AppLink.parse(page.webAddress) == AppLink(page), "\(page.webAddress)") }
        }
        #expect(AppLink.Page.company("google", family: "swe", band: "senior").webAddress == "https://opengrind.dev/companies/google/swe/senior")
        #expect(AppLink.Page.question("two-sum").appAddress == "opengrind://q/two-sum")
    }
}
