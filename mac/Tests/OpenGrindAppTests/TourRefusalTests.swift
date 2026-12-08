import Foundation
import Testing
@testable import OpenGrindApp

/// A tour clicks, saves lists and marks and moves stored choices, so it never runs on a person's data or in the release app's
/// defaults. One rule on `LaunchOptions` covers every tour.
@Suite("Tour refusal")
struct TourRefusalTests {
    static let own = "com.dev.opengrind.clicktour.test"
    static let standard = URL(fileURLWithPath: "/Users/someone/Library/Application Support/OpenGrind", isDirectory: true)

    static func refusal(_ arguments: [String], bundle: String? = own) -> String? {
        LaunchOptions.parse(["OpenGrind"] + arguments).tourRefusal(bundleIdentifier: bundle, standardRoot: standard)
    }

    static let tours = [["--shell-tour"], ["--shell-tour", "--tour-others"], ["--click-tour"], ["--screens-tour"], ["--themes-tour"],
                        ["--system-design-tour"], ["--report-look"], ["--design-tour"], ["--demo", "--autoplay"],
                        ["--demo", "--autoplay", "--settings-tour"]]

    @Test func aPersonsOwnLaunchIsNeverRefused() {
        #expect(Self.refusal([], bundle: LaunchOptions.releaseBundleIdentifier) == nil)
        #expect(Self.refusal(["--demo"], bundle: LaunchOptions.releaseBundleIdentifier) == nil)
        #expect(Self.refusal(["--data-root=/tmp/x", "--snapshots=/tmp/s"], bundle: LaunchOptions.releaseBundleIdentifier) == nil)
    }

    @Test func aTourWithoutADataRootIsRefused() {
        for tour in Self.tours where !tour.contains("--demo") {
            let reason = Self.refusal(tour + ["--snapshots=/tmp/s"])
            #expect(reason?.contains("--data-root") == true, "\(tour)")
        }
    }

    @Test func theSettingsTourIsTheDemoWithOnlyItsSettingsPanes() {
        let options = LaunchOptions.parse(["OpenGrind", "--demo", "--autoplay", "--settings-tour"])
        #expect(options.settingsTourOnly && options.autoplay && !options.learnTourOnly)
        #expect(!options.usesKeychain)
        #expect(!LaunchOptions.parse(["OpenGrind", "--demo", "--autoplay"]).settingsTourOnly, "the full tour still plays everything")
    }

    @Test func theDemoHasADataRootOfItsOwn() {
        #expect(Self.refusal(["--demo", "--autoplay", "--snapshots=/tmp/s"]) == nil)
        #expect(Self.refusal(["--demo", "--design-tour"]) == nil)
    }

    @Test func aTourOnTheStandardRootIsRefused() {
        for tour in Self.tours {
            #expect(Self.refusal(tour + ["--data-root=\(Self.standard.path)"]) != nil, "\(tour)")
        }
        #expect(Self.refusal(["--click-tour", "--data-root=\(Self.standard.path)/"]) != nil, "a trailing slash is the same folder")
        #expect(Self.refusal(["--click-tour", "--data-root=\(Self.standard.path.lowercased())"]) != nil, "the volume ignores case")
        #expect(Self.refusal(["--click-tour", "--data-root=\(Self.standard.path)/../OpenGrind"]) != nil)
    }

    @Test func aLinkToTheStandardRootIsRefused() throws {
        let folder = FileManager.default.temporaryDirectory.appending(path: "tour-refusal-\(UUID().uuidString)", directoryHint: .isDirectory)
        let real = folder.appending(path: "real", directoryHint: .isDirectory)
        let link = folder.appending(path: "link", directoryHint: .notDirectory)
        try FileManager.default.createDirectory(at: real, withIntermediateDirectories: true)
        try FileManager.default.createSymbolicLink(at: link, withDestinationURL: real)
        defer { try? FileManager.default.removeItem(at: folder) }
        let options = LaunchOptions.parse(["OpenGrind", "--click-tour", "--data-root=\(link.path)"])
        #expect(options.tourRefusal(bundleIdentifier: Self.own, standardRoot: real) != nil)
        #expect(options.tourRefusal(bundleIdentifier: Self.own, standardRoot: Self.standard) == nil)
    }

    @Test func aTourInTheReleaseAppIsRefused() {
        for tour in Self.tours {
            let reason = Self.refusal(tour + ["--data-root=/tmp/tour-root"], bundle: LaunchOptions.releaseBundleIdentifier)
            #expect(reason?.contains("bundle id") == true, "\(tour)")
        }
    }

    @Test func aCopyWithItsOwnBundleOrNoneMayRun() {
        for tour in Self.tours {
            #expect(Self.refusal(tour + ["--data-root=/tmp/tour-root"]) == nil, "\(tour)")
            #expect(Self.refusal(tour + ["--data-root=/tmp/tour-root"], bundle: nil) == nil, "\(tour)")
        }
    }

    @Test func theReleaseBundleIdIsTheAppsOwn() throws {
        let plist = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../scripts/app/Info.plist").standardized
        let info = try #require(NSDictionary(contentsOf: plist))
        #expect(info["CFBundleIdentifier"] as? String == LaunchOptions.releaseBundleIdentifier)
    }
}

@Suite("Click tour restores stored choices")
@MainActor
struct ClickTourDefaultsTests {
    @Test func putsBackOnlyWhatDiffersKeyByKey() throws {
        let name = "opengrind.test.\(UUID().uuidString)"
        let defaults = try #require(UserDefaults(suiteName: name))
        defer { defaults.removePersistentDomain(forName: name) }
        defaults.set(300.0, forKey: "width")
        defaults.set("a", forKey: "kept")
        defaults.set(true, forKey: "gone")
        let before = defaults.persistentDomain(forName: name) ?? [:]
        defaults.set(420.0, forKey: "width")
        defaults.removeObject(forKey: "gone")
        defaults.set(1, forKey: "added")
        ClickTour.restore(defaults: before, in: defaults, domain: name)
        let after = defaults.persistentDomain(forName: name) ?? [:]
        #expect((after as NSDictionary).isEqual(to: before))
    }
}
