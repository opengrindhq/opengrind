import Foundation
import Testing
@testable import OpenGrindApp

/// Every theme but the default has its rendered icon, and no icon is left for a theme that is gone
/// (`scripts/make-icon.sh` makes and prunes them).
@Suite("App icon")
struct AppIconTests {
    private static let themes = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../Sources/OpenGrindApp/Resources/Themes").standardized

    @Test func everyOtherThemeHasItsIconAndNoIconIsLeftOver() throws {
        let list = try ColorTheme.decodeList(Data(contentsOf: Self.themes.appending(path: "themes.json")))
        let wanted = Set(list.themes.map(\.id)).subtracting([list.defaultID])
        let files = try FileManager.default.contentsOfDirectory(atPath: Self.themes.appending(path: "Icons").path)
        let found = Set(files.filter { $0.hasSuffix(".png") }.map { String($0.dropLast(4)) })
        #expect(wanted.subtracting(found).isEmpty, "run scripts/make-icon.sh: missing \(wanted.subtracting(found).sorted())")
        #expect(found.subtracting(wanted).isEmpty, "run scripts/make-icon.sh: left over \(found.subtracting(wanted).sorted())")
        #expect(files.allSatisfy { $0.hasSuffix(".png") }, "only PNGs belong in Themes/Icons: \(files.sorted())")
        for id in wanted { #expect(AppIcon.url(for: id) != nil, "\(id).png is not in the app's resources") }
    }
}
