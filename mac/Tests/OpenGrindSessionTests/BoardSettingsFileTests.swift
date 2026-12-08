import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// The board is no setting (note of 15 Nov 2026): a settings file saved while it was one still loads, and what
/// is saved no longer has the key.
@Suite struct BoardSettingsFileTests {
    @Test func aFileFromWhenTheBoardWasASettingStillLoads() throws {
        for old in [#"{"newBoard": true}"#, #"{"newBoard": false}"#, #"{"newBoard": null, "showCaptions": false}"#] {
            let settings = try SettingsStore.decode(Data(old.utf8))
            #expect(settings.version == OpenGrindSettings.currentVersion)
        }
        #expect(try SettingsStore.decode(Data(#"{"newBoard": true, "showCaptions": false}"#.utf8)).showCaptions == false, "its other keys are read")
    }

    @Test func savedSettingsNeverCarryTheOldKey() throws {
        let object = try #require(try JSONSerialization.jsonObject(with: SettingsStore.encode(OpenGrindSettings())) as? [String: Any])
        #expect(object["newBoard"] == nil)
        let resaved = try SettingsStore.decode(Data(#"{"newBoard": true}"#.utf8))
        let again = try #require(try JSONSerialization.jsonObject(with: SettingsStore.encode(resaved)) as? [String: Any])
        #expect(again["newBoard"] == nil, "a file saved again drops it")
    }
}
