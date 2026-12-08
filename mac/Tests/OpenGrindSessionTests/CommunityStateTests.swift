import Foundation
import Testing
@testable import OpenGrindSession

@Suite("Account state")
struct CommunityStateTests {
    @Test func readsTheReviewOfYourPosts() throws {
        let json = #"{"since":"2016-09-13","canPost":true,"reason":null,"posts":[{"id":2,"status":"hidden","reason":"Take out the name."},{"id":1,"status":"live","reason":null}]}"#
        let state = try JSONDecoder().decode(CommunityClient.AccountState.self, from: Data(json.utf8))
        #expect(state.posts?.map(\.status) == ["hidden", "live"])
        #expect(state.posts?.first?.reason == "Take out the name.")
    }

    @Test func anOlderServerWithoutPostsStillReads() throws {
        let json = #"{"since":"2016-09-13","canPost":false,"trust":0,"reason":"Too new."}"#
        let state = try JSONDecoder().decode(CommunityClient.AccountState.self, from: Data(json.utf8))
        #expect(state.posts == nil)
        #expect(state.reason == "Too new.")
    }
}
