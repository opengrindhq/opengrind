import ArgumentParser
import Foundation
import OpenGrindCore

extension DevCommand {
    /// `opengrind dev sheet`: reads Facts as JSON lines and prints the session sheets the app renders, so
    /// mac/tools/board-bench/sheet.py twin can compare them with its own on the whole catalog.
    struct Sheet: ParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Render session sheets as the app renders them, from JSON lines of a question's facts.",
            discussion: """
                Input on stdin: one JSON line {"id": ..., "facts": {...}} per question, as `sheet.py facts` prints them.
                Output: one JSON line {"id", "room", "verbs", "when", "text"} per question and room. verbs is the list the
                sheet was given; the sheet lists the room's rights within it.
                Example:
                  python3 mac/tools/board-bench/sheet.py facts --dev | opengrind dev sheet > sheets.jsonl
                """)

        @Option(name: .customLong("room"), help: ArgumentHelp("A room to render (repeatable). Left out: every room.", valueName: "room"))
        var rooms: [String] = []

        @Option(help: ArgumentHelp("The verbs the caller allows, joined by commas; an empty text is none. Left out: this build's verbs (formats/client.json).", valueName: "verbs"))
        var verbs: String?

        @Option(help: ArgumentHelp("always, or asked for a session that draws only when asked.", valueName: "when"))
        var when: String = SheetWhen.always.rawValue

        func run() throws {
            let rooms = try (self.rooms.isEmpty ? BoardRoom.allCases.map(\.rawValue) : self.rooms).map { name in
                guard let room = BoardRoom(rawValue: name) else {
                    throw ValidationError("Rooms: \(BoardRoom.allCases.map(\.rawValue).joined(separator: ", ")).")
                }
                return room
            }
            guard let when = SheetWhen(rawValue: when) else { throw ValidationError("when is always or asked.") }
            let verbs = verbs.map { $0.split(separator: ",").map(String.init).filter { !$0.isEmpty } } ?? ClientInfo.current.verbs
            let encoder = JSONEncoder()
            encoder.outputFormatting = [.withoutEscapingSlashes]
            let input = String(decoding: FileHandle.standardInput.readDataToEndOfFile(), as: UTF8.self)
            let lines: [SessionSheet.Line]
            do {
                lines = try SessionSheet.lines(input, rooms: rooms, verbs: verbs, when: when)
            } catch let error as SessionSheet.LineError {
                throw ValidationError(error.description)
            }
            for line in lines { print(String(decoding: try encoder.encode(line), as: UTF8.self)) }
        }
    }
}
