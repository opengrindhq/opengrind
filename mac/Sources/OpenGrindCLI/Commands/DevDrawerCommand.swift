import ArgumentParser
import Foundation
import OpenGrindCore

extension DevCommand {
    /// `opengrind dev drawer`: reads Facts as JSON lines and prints the drawer's prompts the app renders, so
    /// mac/tools/board-bench/sheet.py drawer-twin can compare them with its own on the whole catalog.
    struct Drawer: ParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Render the drawer's prompts as the app renders them, from JSON lines of a question's facts.",
            discussion: """
                Input on stdin: one JSON line {"id": ..., "facts": {...}} per question, as `sheet.py facts` prints them.
                Output: one JSON line {"id", "room", "text"} per question and each room the drawer serves, rendered with
                the twin's request and said.
                Example:
                  python3 mac/tools/board-bench/sheet.py facts --dev | opengrind dev drawer > drawer.jsonl
                """)

        /// sheet.py's TWIN_REQUEST and TWIN_SAID: any text works, the same on both sides.
        static let request = "the parts of this problem and how they connect"
        static let said = "none"

        struct Line: Codable {
            var id: String
            var room: String
            var text: String
        }

        func run() throws {
            // The rooms the drawer serves: those whose rights hold draw for a question that has everything.
            let every = BoardHas(tests: true, estimates: true, figures: true, stages: true)
            let rooms = BoardRoom.allCases.filter { CueReader.rights(room: $0, has: every).contains("draw") }
            let encoder = JSONEncoder()
            encoder.outputFormatting = [.withoutEscapingSlashes]
            let input = String(decoding: FileHandle.standardInput.readDataToEndOfFile(), as: UTF8.self)
            for (number, text) in input.split(separator: "\n", omittingEmptySubsequences: false).enumerated()
            where !text.trimmingCharacters(in: .whitespaces).isEmpty {
                let row: JSONValue
                do {
                    row = try JSONValue.parse(String(text))
                } catch {
                    throw ValidationError("line \(number + 1) is not JSON: \(error)")
                }
                guard let id = row["id"]?.stringValue, let facts = row["facts"] else {
                    throw ValidationError("line \(number + 1) has no id and facts")
                }
                for room in rooms {
                    let prompt = try DrawerPrompt.text(facts: SheetFacts(json: facts), room: room, request: Self.request, said: Self.said)
                    print(String(decoding: try encoder.encode(Line(id: id, room: room.rawValue, text: prompt)), as: UTF8.self))
                }
            }
        }
    }
}
