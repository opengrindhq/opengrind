import Foundation
import Testing
@testable import OpenGrindApp

/// When Sparkle may start: a release with the public update key, and a feed the pointer names.
@Suite("Updater")
struct UpdaterTests {
    static let release: [String: Any] = ["CFBundleShortVersionString": "0.2.0", "SUPublicEDKey": "Wd9fL0Q9FFG+048BPS+JX0q6T+ltOf8QQo5ZhfpiL8s="]
    static let feed = "https://downloads.example.invalid/appcast.xml"

    @Test func aReleaseWithAFeedStarts() {
        #expect(SparkleUpdater.refusal(info: Self.release, feed: Self.feed) == nil)
    }

    @Test func aDevelopmentBuildNeverStarts() {
        var info = Self.release
        info[AppModel.developmentBuildKey] = true
        #expect(SparkleUpdater.refusal(info: info, feed: Self.feed) != nil)
        #expect(SparkleUpdater.refusal(info: nil, feed: Self.feed) != nil, "swift run has no bundle version")
    }

    @Test func noKeyNoUpdater() {
        var info = Self.release
        info["SUPublicEDKey"] = ""
        #expect(SparkleUpdater.refusal(info: info, feed: Self.feed) != nil)
        info["SUPublicEDKey"] = nil
        #expect(SparkleUpdater.refusal(info: info, feed: Self.feed) != nil)
    }

    @Test func noAddressOrNotHTTPSNoUpdater() {
        #expect(SparkleUpdater.refusal(info: Self.release, feed: nil) != nil)
        #expect(SparkleUpdater.refusal(info: Self.release, feed: "http://downloads.example.invalid/appcast.xml") != nil)
        #expect(SparkleUpdater.refusal(info: Self.release, feed: "not a url") != nil)
    }

    @Test func theAppsInfoPlistCarriesTheUpdateKeyAndDailyChecks() throws {
        let url = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../scripts/app/Info.plist")
        let plist = try #require(NSDictionary(contentsOf: url) as? [String: Any])
        let key = try #require(plist["SUPublicEDKey"] as? String)
        #expect(Data(base64Encoded: key)?.count == 32, "an Ed25519 public key")
        #expect(plist["SUEnableAutomaticChecks"] as? Bool == true)
        #expect(plist["SUAutomaticallyUpdate"] as? Bool == true)
        #expect(plist["SUFeedURL"] == nil, "the feed comes from the signed pointer, never a fixed address")
    }
}
