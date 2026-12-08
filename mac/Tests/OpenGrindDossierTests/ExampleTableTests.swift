import Testing
import OpenGrindCore
@testable import OpenGrindDossier

@Suite struct ExampleTableTests {
    private func grid(_ rows: [[JSONValue]]) -> JSONValue { .array(rows.map { .array($0) }) }
    private func ints(_ rows: [[Int]]) -> JSONValue { grid(rows.map { $0.map { JSONValue.int(Int64($0)) } }) }

    @Test func shortTablesStayOnOneLine() {
        #expect(ExampleTable.table(ints([[1, 2], [3, 4]])) == nil)
    }

    @Test func plainListsAreNotTables() {
        #expect(ExampleTable.table(.array((0..<30).map { JSONValue.int(Int64($0)) })) == nil)
    }

    @Test func wideNumberTablesGetARowToALineWithColumnsLinedUp() {
        let table = ExampleTable.table(ints([[1, 200, 3, 4, 5, 6, 7, 8, 9], [10, 2, 30, 4, 5, 6, 7, 8, 9]]))
        #expect(table?.bracketed == true)
        #expect(table?.rows == ["[ 1, 200,  3, 4, 5, 6, 7, 8, 9],", "[10,   2, 30, 4, 5, 6, 7, 8, 9]"])
    }

    @Test func raggedTablesKeepEachRowAsItIs() {
        let table = ExampleTable.table(ints([[1, 2, 3, 4, 5, 6, 7, 8, 9, 10], [11, 12, 13, 14, 15, 16, 17]]))
        #expect(table?.rows == ["[1, 2, 3, 4, 5, 6, 7, 8, 9, 10],", "[11, 12, 13, 14, 15, 16, 17]"])
    }

    @Test func boardsOfCharactersReadAsBoards() {
        let row = { (s: String) in s.map { JSONValue.string(String($0)) } }
        let table = ExampleTable.table(grid([row("53..7...."), row(".6.195...")]))
        #expect(table == .init(rows: ["5 3 . . 7 . . . .", ". 6 . 1 9 5 . . ."], bracketed: false))
    }

    @Test func aBoardWithAQuoteKeepsItsQuotes() {
        let row = { (s: String) in s.map { JSONValue.string(String($0)) } }
        #expect(ExampleTable.table(grid([row("\"3..7...."), row(".6.195...")]))?.bracketed == true)
    }

    @Test func labelledAndUnlabelledForms() {
        let table = ExampleTable.Table(rows: ["[1, 2],", "[3, 4]"], bracketed: true)
        #expect(ExampleTable.labelled("g", "x", table: table) == "g = [\n  [1, 2],\n  [3, 4]\n]")
        #expect(ExampleTable.unlabelled(table) == "[\n  [1, 2],\n  [3, 4]\n]")
        let board = ExampleTable.Table(rows: ["a b", "c d"], bracketed: false)
        #expect(ExampleTable.labelled("board", "x", table: board) == "board =\n  a b\n  c d")
        #expect(ExampleTable.labelled("k", "3", table: nil) == "k = 3")
    }
}
