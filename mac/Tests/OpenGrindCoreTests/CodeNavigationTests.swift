import Foundation
import Testing
@testable import OpenGrindCore

/// Back and Forward through a room's jumps.
@Suite("Code navigation")
struct CodeNavigationTests {
    static let a = CodePlace(path: "A.java", line: 10, column: 4)
    static let b = CodePlace(path: "B.java", line: 3, column: 0)
    static let c = CodePlace(path: "C.java", line: 7, column: 2)

    @Test func backAndForwardStepThroughTheJumps() {
        var history = NavigationHistory()
        #expect(!history.canGoBack && !history.canGoForward)
        history.jumped(from: Self.a, to: Self.b)
        history.jumped(from: Self.b, to: Self.c)
        #expect(history.goBack(from: Self.c) == Self.b)
        #expect(history.goBack(from: Self.b) == Self.a)
        #expect(history.goBack(from: Self.a) == nil)
        #expect(history.goForward(from: Self.a) == Self.b)
        #expect(history.goForward(from: Self.b) == Self.c)
        #expect(history.goForward(from: Self.c) == nil)
        #expect(history.canGoBack && !history.canGoForward)
    }

    @Test func aNewJumpClearsForward() {
        var history = NavigationHistory()
        history.jumped(from: Self.a, to: Self.b)
        #expect(history.goBack(from: Self.b) == Self.a)
        #expect(history.canGoForward)
        history.jumped(from: Self.a, to: Self.c)
        #expect(!history.canGoForward)
        #expect(history.back == [Self.a])
    }

    @Test func aJumpToWhereItIsKeepsNothingAndTheSamePlaceIsKeptOnce() {
        var history = NavigationHistory()
        history.jumped(from: Self.a, to: Self.a)
        #expect(!history.canGoBack)
        history.jumped(from: Self.a, to: Self.b)
        history.jumped(from: Self.a, to: Self.c)
        #expect(history.back == [Self.a])
    }

    @Test func itKeepsTheLatestFifty() {
        var history = NavigationHistory()
        for line in 1...60 { history.jumped(from: CodePlace(path: "A.java", line: line, column: 0), to: Self.b) }
        #expect(history.back.count == NavigationHistory.limit)
        #expect(history.back.first?.line == 11 && history.back.last?.line == 60)
    }

    @Test func aPlaceKeepsItsNameThroughBackAndForward() {
        var history = NavigationHistory()
        let from = CodePlace(path: "A.java", line: 10, column: 4, name: "save")
        let to = CodePlace(path: "B.java", line: 3, column: 9, name: "save")
        history.jumped(from: from, to: to)
        #expect(history.goBack(from: to) == from)
        #expect(history.goForward(from: from)?.name == "save")
        history.renamed(from: "A.java", to: "Z.java")
        #expect(history.back.first?.name == "save" && history.back.first?.path == "Z.java")
    }

    @Test func aDeletedFileIsForgottenAndARenamedOneFollowed() {
        var history = NavigationHistory()
        history.jumped(from: Self.a, to: Self.b)
        history.jumped(from: Self.b, to: Self.c)
        history.forget(path: "A.java")
        history.renamed(from: "B.java", to: "Booking.java")
        #expect(history.back == [CodePlace(path: "Booking.java", line: 3, column: 0)])
    }
}
