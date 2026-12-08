import ArgumentParser
import Foundation
import OpenGrindCore

extension DevCommand {
    /// `opengrind dev cues`: reads JSON lines {inner, now} and prints the cue reader's answer for each as a JSON line,
    /// so a script can put the app's own reader in front of the page's engine. Each line is read on its own, with the
    /// counts its `now` gives; one answer line for every input line, in order.
    struct Cues: ParsableCommand {
        static let configuration = CommandConfiguration(
            abstract: "Read board tags as the app reads them: JSON lines {inner, now} in, the reader's answer out as JSON lines.",
            discussion: """
                now is formats/board.schema.json's now. Left out, has is nothing, can is this build's client verbs, held and said \
                are empty and counts are zero; room is required. An input line that can't be read prints {"error": …}.
                """)

        func run() throws {
            let encoder = JSONEncoder()
            encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
            while let line = readLine(strippingNewline: true) {
                guard !line.trimmingCharacters(in: .whitespaces).isEmpty else { continue }
                let out: Data
                do {
                    let input = try JSONDecoder().decode(Input.self, from: Data(line.utf8))
                    out = try encoder.encode(Output(CueReader.read(input.inner, now: input.now.now)))
                } catch {
                    out = try encoder.encode(["error": "\(error)"])
                }
                print(String(decoding: out, as: UTF8.self))
            }
        }

        struct Input: Decodable {
            var inner: String
            var now: Now
        }

        /// A `now` with defaults for what is left out.
        struct Now: Decodable {
            var room: BoardRoom
            var has: BoardHas?
            var can: [String]?
            var held: [String]?
            var said: [String]?
            var counts: CueCounts?
            var sentence: String?
            var inputs: [String: String]?

            var now: CueNow {
                CueNow(room: room, has: has ?? BoardHas(), can: can ?? ClientInfo.current.verbs, held: held ?? [], said: said ?? [],
                       sentence: sentence, counts: counts ?? CueCounts(), inputs: inputs)
            }
        }

        /// The reader's answer with `tag` written as null when nothing was kept.
        struct Output: Encodable {
            var read: CueRead
            init(_ read: CueRead) { self.read = read }

            enum CodingKeys: String, CodingKey { case tag, drops, counts }

            func encode(to encoder: any Encoder) throws {
                var c = encoder.container(keyedBy: CodingKeys.self)
                try c.encode(read.tag, forKey: .tag)
                try c.encode(read.drops, forKey: .drops)
                try c.encode(read.counts, forKey: .counts)
            }
        }
    }
}
