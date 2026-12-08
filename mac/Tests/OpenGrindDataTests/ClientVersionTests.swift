import Testing
@testable import OpenGrindData

/// The servers accept only `mac/X.Y.Z`; an untagged build's commit hash must never reach them (the sign-in failure of 21 Nov).
struct ClientVersionTests {
    @Test func aCommitHashGivesTheFallback() {
        #expect(ClientVersion.clean("79d178a56") == "0.1.0")
    }

    @Test func aVersionOfThreeNumbersIsKept() {
        #expect(ClientVersion.clean("0.3.1") == "0.3.1")
        #expect(ClientVersion.clean("12.0.104") == "12.0.104")
    }

    @Test func emptyAndMissingGiveTheFallback() {
        #expect(ClientVersion.clean("") == "0.1.0")
        #expect(ClientVersion.clean(nil) == "0.1.0")
    }

    @Test func otherShapesGiveTheFallback() {
        #expect(ClientVersion.clean("1.2") == "0.1.0")
        #expect(ClientVersion.clean("1.2.3.4") == "0.1.0")
        #expect(ClientVersion.clean("1.2.x") == "0.1.0")
        #expect(ClientVersion.clean("1..3") == "0.1.0")
        #expect(ClientVersion.clean("0.3.1-5-g79d178a") == "0.1.0")
    }
}
