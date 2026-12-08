import Foundation

/// The cue reader (R1): reads the text between a tag's square brackets as `formats/cues.json` tag.checks says, with
/// the patterns taken from the bundled format files. The reference reading is `jobs/verify/figure_format.py` cue_verdicts; the
/// conformance set under jobs/verify/conformance/cues holds the two to the same answers.
public enum CueReader {
    /// One tag. `inner` is the text between the square brackets as `TalkerReplyParser` cuts it, the word BOARD included.
    /// Counts run across every tag of one reply: pass the last read's `counts` in `now` for the next tag.
    /// `withhold` is the host's own check on a cue that passed the format's checks but the count: the hint it returns drops the
    /// cue with no-right before it is counted, so a withheld cue counts toward nothing (R1 d).
    public static func read(_ inner: String, now: CueNow, withhold: (String) -> String? = { _ in nil }) -> CueRead {
        let g = CueGrammar.shared
        let tagText = "[" + inner + "]"
        let group = g.wrapper.wholeMatch(tagText)?.group(1, in: tagText)
        let cues = group.map(Self.split) ?? []
        if group == nil || tagText.unicodeScalars.count > g.longest || (group ?? "").unicodeScalars.filter({ $0 == "\"" }).count % 2 == 1
            || cues.contains(where: \.isEmpty) {
            let hint = "a tag is [BOARD cue; cue] with no other square bracket inside, its quotes paired, no empty cue, "
                + "and at most \(g.longest) characters"
            return CueRead(tag: nil, drops: [Drop(cue: "", code: .badFormat, hint: hint)], counts: now.counts)
        }
        var counts = now.counts
        let size = now.room.limitsKey
        let allowed = rights(room: now.room, has: now.has)
        var kept: [Cue] = [], drops: [Drop] = []
        var given: Given?
        let read = carried(cues, lines: (g.linesVerbs, g.linesMost))
        for (index, written) in read.enumerated() {
            var cue = written
            var verb = String(String.UnicodeScalarView(cue.unicodeScalars.prefix { $0 != " " }))
            if let pattern = g.loose[verb], pattern.wholeMatch(cue) == nil {
                let folded = foldedIDs(cue)
                if pattern.wholeMatch(folded) != nil { cue = folded }
            }
            if now.room != .interview, g.verbs[verb] != nil, !fits(cue), fits(mended(cue)) {
                cue = mended(cue)
                verb = String(String.UnicodeScalarView(cue.unicodeScalars.prefix { $0 != " " }))
            }
            var problem: (Drop.Code, String)?
            if index > 0, let over = linesOver(before: read[index - 1], cue: cue, lines: (g.linesVerbs, g.linesMost)) {
                problem = (.badFormat, over)
            } else if g.loose[verb]?.wholeMatch(cue) == nil {
                problem = (.badFormat, badFormatHint(verb: verb, cue: cue))
            } else if verb == "note", (Self.args(verb: verb, cue: cue)["words"]?.stringValue ?? "").replacingOccurrences(of: "\n", with: "").isEmpty {
                problem = (.badFormat, "a note's words are empty once their escapes are filled: write the words")
            } else if !now.can.contains(verb) {
                problem = (.newerFormat, "\(verb) is not a verb this board performs yet")
            } else if !allowed.contains(verb) {
                problem = (.noRight, "\(verb) is not for a \(now.room.rawValue) on this question"
                    + (now.room == .interview && ["show", "add", "draw", "picture"].contains(verb)
                        ? "; an interview shows no drawn figure, and of a stored one only its example groups: put up an input or a one-line note with a verb the session sheet lists" : ""))
            } else if now.held.contains(verb) {
                problem = (.noRight, "\(verb) is held by the session's policy now")
            } else if now.room == .interview, let plain = g.noView[verb], plain.wholeMatch(cue) == nil {
                problem = (.noRight, "an interview shows an input only in the form the statement uses")
            } else if now.room == .interview, verb == "see", spaced(cue).dropFirst().first == "out" {
                problem = (.noRight, "an interview shows an input and nothing else, never the expected answer")
            } else if verb == "put", let inputs = now.inputs, let hint = putBodyHint(cue, inputs: inputs) {
                problem = (.badBody, hint)
            } else if verb == "try", cue.contains(" = "), let hint = tryNumbersHint(cue, turn: now.turn) {
                problem = (.typedNumber, hint)
            } else if let words = g.wordsOf[verb]?.wholeMatch(cue)?.group(named: "WORDS", in: cue) {
                if given == nil { given = givenValues(now.said + (now.sentence.map { [$0] } ?? [])) }
                if let typed = workedRefusals(filled(words), given: given!, worked: g.workedRooms.contains(now.room.rawValue)).first {
                    problem = (.typedNumber, typed.hint)
                }
            }
            // Quoted words longer than their token allows: the cue matched only with the bound taken off (tag.checks too-long).
            if problem == nil, g.verbs[verb]?.wholeMatch(cue) == nil {
                let most = verb == "draw" ? g.requestMost : g.wordsMost
                if let over = quotedTexts(cue).first(where: { $0.unicodeScalars.count > most }) {
                    problem = (.tooLong, "words in double quotes are at most \(most) characters as written, and these have \(over.unicodeScalars.count)")
                }
            }
            if problem == nil, let words = g.wordsOf[verb]?.wholeMatch(cue)?.group(named: "WORDS", in: cue), let longest = g.markText[verb] {
                let length = filled(words).unicodeScalars.count
                if length > longest { problem = (.tooLong, "a \(verb)'s words hold at most \(longest) characters, and these have \(length)") }
            }
            // A line of a lesson's notes column (a note with no named where the room takes column) may restate its sentence.
            let column = g.columnRooms.contains(now.room.rawValue)
                && !(cue.split(separator: "\"", omittingEmptySubsequences: false).last.map { $0.split(separator: " ").contains("named") } ?? false)
            if problem == nil, verb == "note", now.room != .interview, !column, let sentence = now.sentence,
               let words = g.wordsOf[verb]?.wholeMatch(cue)?.group(named: "WORDS", in: cue) {
                let heard = Set(plainWords(sentence)), mine = plainWords(filled(words))
                if !mine.isEmpty, mine.allSatisfy(heard.contains) {
                    problem = (.echo, "every word of this note is in the sentence it goes with; a note says what the sentence doesn't "
                        + "(a name, a number, the rule in a few words), or leave it out")
                }
            }
            if problem == nil, let hint = withhold(cue) {
                problem = (.noRight, hint)
            }
            if problem == nil {
                let points = verb == "point" ? spaced(cue).count - 1 : 0
                if verb == "point" && counts.points + points > g.points[size, default: 0] {
                    problem = (.tooMany, "more than \(g.points[size, default: 0]) points in one reply")
                } else if verb != "point" && counts.cues + 1 > g.most[size, default: 0] {
                    problem = (.tooMany, "more than \(g.most[size, default: 0]) cues in one reply")
                } else if verb == "step" && plainStep(cue) && counts.steps > 0 {
                    problem = (.tooMany, "one step a reply: the board's run line gives the next step's values only after a step, "
                        + "so a second step would be spoken without them; step again in your next reply")
                } else if verb == "point" {
                    counts.points += points
                } else {
                    counts.cues += 1
                    if verb == "step" && plainStep(cue) { counts.steps += 1 }
                }
            }
            if let problem {
                drops.append(Drop(cue: cue, code: problem.0, hint: problem.1))
            } else {
                kept.append(Cue(verb: verb, text: cue, args: args(verb: verb, cue: cue)))
            }
        }
        return CueRead(tag: kept.isEmpty ? nil : CueTag(text: tagText, cues: kept), drops: drops, counts: counts)
    }

    /// The cues of a tag with put carried over (`formats/cues.json` reading.carry): a cue whose second word is = right after a
    /// put, as written or itself carried, is read as put and that cue. Then a cue of texts alone right after a cue whose verb
    /// takes lines continues its lines while they stay within the most (reading.lines). `lines` is the verbs that take lines
    /// and that most; the grammar passes none while it reads its own good cues.
    static func carried(_ cues: [String], lines: (verbs: Set<String>, most: Int) = ([], 0)) -> [String] {
        var out: [String] = []
        for cue in cues {
            if let last = out.last, firstWord(last) == "put", spaced(cue).dropFirst().first == "=" {
                out.append("put " + cue)
            } else if let last = out.last, lines.verbs.contains(firstWord(last)), textsOnly(cue),
                      quoteCount(last) / 2 + quoteCount(cue) / 2 <= lines.most {
                if let m = last.wholeMatch(of: /(.*") (named \S+)/) {
                    out[out.count - 1] = String(m.1) + " " + cue + " " + String(m.2)
                } else {
                    out[out.count - 1] = last + " " + cue
                }
            } else {
                out.append(cue)
            }
        }
        return out
    }

    /// The hint for a cue of texts alone that would carry the lines of the cue before it past the most (reading.lines), or nil.
    static func linesOver(before: String, cue: String, lines: (verbs: Set<String>, most: Int)) -> String? {
        let verb = firstWord(before)
        guard lines.verbs.contains(verb), textsOnly(cue) else { return nil }
        return "a \(verb) holds at most \(lines.most) lines, and a text after ; continues the \(verb) before it only up to that: "
            + "put the rest in a second \(verb)"
    }

    private static func firstWord(_ cue: String) -> String {
        String(String.UnicodeScalarView(cue.unicodeScalars.prefix { $0 != " " }))
    }

    private static func quoteCount(_ text: String) -> Int { text.unicodeScalars.filter { $0 == "\"" }.count }

    /// A cue made only of texts in double quotes, a space between each (reading.lines).
    private static func textsOnly(_ cue: String) -> Bool {
        cue.wholeMatch(of: /"[^"]*"(?: "[^"]*")*/) != nil
    }

    /// Why the page would refuse a put's body, as far as how its names are drawn tells (`formats/cues.json` tag.checks bad-body),
    /// or nil: a name drawn as a card given more than one value or a /, or, in a put of several names, a name drawn otherwise than
    /// as a row or a card (a card's one value is a one-item row). The hint writes the cue's inputs each alone, the verb carried over.
    static func putBodyHint(_ cue: String, inputs: [String: String]) -> String? {
        let sets = (putArgs(Array(spaced(cue).dropFirst()))["sets"]?.arrayValue ?? []).compactMap { set -> (String, [[String]])? in
            guard let name = set["name"]?.stringValue, let rows = set["rows"]?.arrayValue else { return nil }
            return (name, rows.map { ($0.arrayValue ?? []).compactMap { $0["t"]?.stringValue } })
        }
        let words = putTail(Array(spaced(cue).dropFirst())).words
        for (name, rows) in sets where inputs[name] == "card" && (rows.count > 1 || rows.reduce(0) { $0 + $1.count } > 1) {
            return "\(name) holds one value, as a card; write it alone, as put \(name) = \(writtenValues(words, of: name).first ?? "VALUE")"
        }
        guard sets.count > 1, let wide = sets.first(where: { inputs[$0.0] != nil && inputs[$0.0] != "row" && inputs[$0.0] != "card" }) else { return nil }
        let alone = "put " + sets.map { "\($0.0) = " + writtenValues(words, of: $0.0).joined(separator: " ") }.joined(separator: "; ")
        return "several names in one put are one figure, their lists in line, and \(wide.0) is no list; put each input alone: \(alone)"
    }

    /// The values of one set of a put as written, / between rows included, without the comma that ends the set.
    private static func writtenValues(_ words: [String], of name: String) -> [String] {
        guard let start = words.firstIndex(of: name), start + 1 < words.count, words[start + 1] == "=" else { return [] }
        var out: [String] = []
        for word in words[(start + 2)...] {
            if word == "as" { break }
            let ends = word.unicodeScalars.last == "," && !isQuoted(word)
            out.append(ends ? String(String.UnicodeScalarView(word.unicodeScalars.dropLast())) : word)
            if ends { break }
        }
        return out
    }

    /// Why a try's values are not the learner's, or nil (`formats/cues.json` reading.values): each number of them must be in the
    /// learner's last turn, in any form reading.forms reads, and with no turn given the try is dropped. Its names and its quoted
    /// texts are not read.
    static func tryNumbersHint(_ cue: String, turn: String?) -> String? {
        guard let turn else { return "a try's values are the learner's, and no last turn of theirs was given" }
        guard let typed = ungivenNumbers(tryValues(cue), given: givenValues([turn])).first else { return nil }
        return "\(typed) is not in the learner's last turn: try runs on values they just said; an input of your own goes up with put"
    }

    /// The values of a try with values, its names and quoted texts taken out: what is read for numbers against the last turn.
    static func tryValues(_ cue: String) -> String {
        let body = String(String.UnicodeScalarView(cue.unicodeScalars.dropFirst("try ".unicodeScalars.count)))
        let bare = body.replacingOccurrences(of: #""[^"]*""#, with: "\"\"", options: .regularExpression)
        return bare.replacingOccurrences(of: #"(?:^|, )[A-Za-z_][A-Za-z0-9_]* = "#, with: " ", options: .regularExpression)
    }

    /// A step with no number, back or end: the next step, which the run line reports on after it is taken
    /// (`formats/cues.json` tag.checks too-many). The cue has matched step's pattern, so a bare `step` is the whole cue.
    static func plainStep(_ cue: String) -> Bool { spaced(cue).count == 1 }

    /// A cue with each figure it names folded (`formats/cues.json` reading.spelling): the figure after show, add, unmark or clear,
    /// and the figure before an address's colon, written with _ or in mixed case, read lowered with _ as -. A word in capitals
    /// alone is a placeholder of the grammar and stays.
    static func foldedIDs(_ cue: String) -> String {
        let words = spaced(cue)
        guard let verb = words.first else { return cue }
        let mixedCase = { (w: String) in w.contains("_") || (w.contains(where: \.isUppercase) && w.contains(where: \.isLowercase)) }
        // A part of point or a mark written in mixed case or with _ is read as its words in quotes: rel:Owner is rel:"Owner".
        let marking = ["point", "pointer", "highlight", "bracket", "cross", "arrow", "callout"].contains(verb)
        let asWords = { (t: String) in marking && t.wholeMatch(of: /[A-Za-z][A-Za-z0-9_]*/) != nil && mixedCase(t) ? "\"\(t)\"" : t }
        var out = [verb]
        for (i, w) in words.dropFirst().enumerated() {
            if w.hasPrefix("\"") { out.append(w); continue }
            if marking, ["to", "as", "named"].contains(w) || (i > 0 && ["as", "named"].contains(words[i])) { out.append(w); continue }
            let colon = w.firstIndex(of: ":")
            let head = colon.map { String(w[..<$0]) } ?? w
            let named = colon != nil || (i == 0 && ["show", "add", "unmark", "clear"].contains(verb))
            guard named, head.wholeMatch(of: /[A-Za-z][A-Za-z0-9_-]*/) != nil else { out.append(colon == nil ? asWords(w) : w); continue }
            let rest = colon.map { asWords(String(w[w.index(after: $0)...])) }
            out.append((mixedCase(head) ? head.lowercased().replacingOccurrences(of: "_", with: "-") : head) + (rest.map { ":" + $0 } ?? ""))
        }
        return out.joined(separator: " ")
    }

    /// Whether a cue matches its verb whole, its quoted words within the words token, and a mark's words within its mark
    /// (`formats/cues.json` reading.mends).
    static func fits(_ cue: String) -> Bool {
        let g = CueGrammar.shared
        let verb = String(String.UnicodeScalarView(cue.unicodeScalars.prefix { $0 != " " }))
        guard let strict = g.verbs[verb], g.loose[verb]?.wholeMatch(cue) != nil, strict.wholeMatch(cue) != nil else { return false }
        if let longest = g.markText[verb], let words = g.wordsOf[verb]?.wholeMatch(cue)?.group(named: "WORDS", in: cue),
           filled(words).unicodeScalars.count > longest {
            return false
        }
        return true
    }

    /// A cue read one obvious way outside an interview (`formats/cues.json` reading.mends): \" in quotes as \x22; commas between a
    /// put's or a try's values left out; a figure's part written with a capital, as F:M-2, read as its words, F:"M-2"; a note's line
    /// longer than the words token split at its last space before the bound; a pointer whose words its mark can't hold drawn as a
    /// callout.
    static func mended(_ cue: String) -> String {
        let g = CueGrammar.shared
        var out = cue.replacingOccurrences(of: "\\\"", with: "\\x22")
        let verb = String(String.UnicodeScalarView(out.unicodeScalars.prefix { $0 != " " }))
        var parts = out.components(separatedBy: "\"")
        for i in stride(from: 0, to: parts.count, by: 2) {
            if ["put", "try"].contains(verb) { parts[i] = parts[i].replacingOccurrences(of: #",\s*(?=-?[0-9])"#, with: " ", options: .regularExpression) }
            if ["point", "pointer", "highlight", "bracket", "cross", "arrow", "callout"].contains(verb) {
                parts[i] = parts[i].replacingOccurrences(
                    of: #"(?<![^\s])([a-z][a-z0-9]*(?:-[a-z0-9]+)*):((?=[A-Za-z0-9_.-]*[A-Z])(?=[A-Za-z0-9_.-]*[a-z0-9])[A-Za-z0-9][A-Za-z0-9_.-]*)(?![^\s])"#,
                    with: "$1:\"$2\"", options: .regularExpression)
            }
        }
        if g.linesVerbs.contains(verb) {
            for i in stride(from: 1, to: parts.count, by: 2) {
                let text = Array(parts[i].unicodeScalars)
                guard text.count > g.wordsMost, let cut = text[...min(g.wordsMost, text.count - 1)].lastIndex(of: " "), cut > 0,
                      text.count - cut - 1 <= g.wordsMost else { continue }
                parts[i] = String(String.UnicodeScalarView(text[..<cut])) + "\" \"" + String(String.UnicodeScalarView(text[(cut + 1)...]))
            }
        }
        out = parts.joined(separator: "\"")
        if verb == "pointer", let words = g.wordsOf["pointer"]?.wholeMatch(out)?.group(named: "WORDS", in: out),
           filled(words).unicodeScalars.count > g.markText["pointer"] ?? .max {
            out = "callout" + out.dropFirst("pointer".count)
        }
        return out
    }

    /// Why a cue is no cue, in words a model can act on (`formats/cues.json` tag.checks bad-format): its first word is no verb, or
    /// the place where its words stop fitting the verb's form and what fits there, with a good cue of that verb to compare and a
    /// placeholder of the grammar named.
    static func badFormatHint(verb: String, cue: String) -> String {
        let g = CueGrammar.shared
        guard g.verbs[verb] != nil else {
            let word = String(String.UnicodeScalarView(verb.unicodeScalars.prefix(24)))
            return "\(word.isEmpty ? "nothing" : word) is no verb: a cue starts with one of the verbs the session sheet lists"
        }
        let words = spaced(cue)
        let (place, fits) = badFormatPlace(verb: verb, cue: cue)
        let fit = fits.joined(separator: " or ")
        var out: String
        if let place {
            let raw = words[place]
            let word = String(String.UnicodeScalarView(raw.unicodeScalars.prefix(hintWord)))
            if fits.isEmpty {
                out = "\(verb) is whole before \(word), and nothing more fits"
            } else {
                out = "\(verb) stops fitting its form at \(word): there it takes \(fit)"
                // An address is never quoted whole; the words after its colon are.
                if let colon = raw.firstIndex(of: ":"), !raw.hasPrefix("\"") {
                    let figure = raw[..<colon], rest = raw[raw.index(after: colon)...]
                    if !rest.hasPrefix("\""), !rest.hasPrefix("#") {
                        out += "; \(word) is no address as written: name a part's id, or quote the words it shows after the colon, \(figure):\"\(rest)\""
                    }
                } else if !raw.hasPrefix("\""), !completions(verb: verb, run: Array(words[..<place]) + ["\"\(raw)\""]).isEmpty {
                    out += "; \(word) is no \(fits[0]) as written: write it in double quotes, \"\(word)\""
                }
            }
        } else {
            out = "\(verb) stops before its form is whole" + (fit.isEmpty ? "" : ": next it takes \(fit)")
        }
        let stand = words.dropFirst().lazy.map { String($0.prefix { $0 != ":" }) }
            .first { !$0.isEmpty && $0.unicodeScalars.allSatisfy { ("A"..."Z").contains($0) } }
        return out + (g.formOf[verb].map { "; a \(verb) is written like \($0)" } ?? "")
            + (stand.map { "; \($0) is a placeholder of the grammar: write a name the session sheet lists" } ?? "")
    }

    /// The code points of a word a bad-format hint names.
    static let hintWord = 40

    /// Where a cue stops fitting its verb's form (tag.checks bad-format): the index of the word, or nil for the end, and what may
    /// come there, at most three; none when the cue is whole before the word.
    static func badFormatPlace(verb: String, cue: String) -> (Int?, [String]) {
        let words = spaced(cue)
        let place = words.count > 1 ? (1..<words.count).first { completions(verb: verb, run: Array(words[...$0])).isEmpty } : nil
        var fits: [String] = []
        for case let name? in completions(verb: verb, run: place.map { Array(words[..<$0]) } ?? words) where !fits.contains(name) {
            fits.append(name)
        }
        return (place, Array(fits.prefix(3)))
    }

    /// What comes next after a run of a cue's words in each good cue that completes it, in good's order: nil where the good cue
    /// ends there, else what that word stands for.
    static func completions(verb: String, run: [String]) -> [String?] {
        let g = CueGrammar.shared
        guard let loose = g.loose[verb] else { return [] }
        var out: [String?] = []
        for good in g.goodWords[verb] ?? [] {
            for j in 1...good.count {
                let whole = (run + good[j...]).joined(separator: " ")
                guard loose.wholeMatch(whole) != nil else { continue }
                out.append(j < good.count ? fitName(verb: verb, whole: whole, at: run.joined(separator: " ").utf16.count + 1, word: good[j]) : nil)
            }
        }
        return out
    }

    /// What the word at `at` (UTF-16) of a whole cue stands for: the meta-name and meaning of the token whose group holds it, else
    /// the word itself.
    static func fitName(verb: String, whole: String, at: Int, word: String) -> String {
        let g = CueGrammar.shared
        guard let (pattern, names) = g.grouped[verb], let m = pattern.firstMatch(in: whole, range: NSRange(location: 0, length: whole.utf16.count)) else { return word }
        for (i, token) in names.enumerated() {
            let r = m.range(withName: "g\(i + 1)")
            guard r.location != NSNotFound, r.location <= at, at < r.location + r.length, let meta = g.metaNames[token] else { continue }
            return g.means[meta].map { "\(meta) (\($0))" } ?? meta
        }
        return word
    }

    /// Each text between double quotes in a cue, without its quotes, as written.
    static func quotedTexts(_ cue: String) -> [String] {
        var out: [String] = [], current = String.UnicodeScalarView(), quoted = false
        for scalar in cue.unicodeScalars {
            if scalar == "\"" {
                if quoted { out.append(String(current)) }
                current = String.UnicodeScalarView()
                quoted.toggle()
            } else if quoted {
                current.append(scalar)
            }
        }
        return out
    }

    /// A text's words as the echo check compares them (`formats/cues.json` tag.checks echo): lowercased, cut at every character
    /// that is not a letter or a digit.
    static func plainWords(_ text: String) -> [String] {
        text.lowercased().split { !($0.isLetter || $0.isNumber) }.map(String.init)
    }

    // MARK: - Rights

    /// The verbs of the grammar a room allows on a question that has `has`: `formats/cues.json` rights.verbs, a function of the
    /// two and of nothing else.
    public static func rights(room: BoardRoom, has: BoardHas) -> Set<String> {
        let held: [String: Bool] = ["tests": has.tests, "estimates": has.estimates, "figures": has.figures, "stages": has.stages]
        var out = Set<String>()
        for (verb, rooms) in CueGrammar.shared.rights {
            guard let needs = rooms[room.rawValue] else { continue }
            if needs.isEmpty || needs.contains(where: { held[$0] == true }) { out.insert(verb) }
        }
        return out
    }

    // MARK: - Reading a cue's text

    /// A tag's group cut into cues: a ; outside double quotes ends one, and each is trimmed of spaces (`formats/cues.json`
    /// tag.split). A scan over code points, not a pattern, so every client cuts alike.
    static func split(_ group: String) -> [String] {
        var cues: [String] = [], current = String.UnicodeScalarView(), quoted = false
        for scalar in group.unicodeScalars {
            if scalar == "\"" { quoted.toggle() }
            if scalar == ";" && !quoted {
                cues.append(trimmed(String(current)))
                current = String.UnicodeScalarView()
            } else {
                current.append(scalar)
            }
        }
        cues.append(trimmed(String(current)))
        return cues
    }

    /// A cue's words, split at spaces outside double quotes; empty pieces left out.
    static func spaced(_ text: String) -> [String] {
        var out: [String] = [], current = String.UnicodeScalarView(), quoted = false
        for scalar in text.unicodeScalars {
            if scalar == "\"" { quoted.toggle() }
            if scalar == " " && !quoted {
                if !current.isEmpty { out.append(String(current)) }
                current = String.UnicodeScalarView()
            } else {
                current.append(scalar)
            }
        }
        if !current.isEmpty { out.append(String(current)) }
        return out
    }

    /// Words or a quoted value with the quotes removed and every \x and two hex digits filled (`formats/cues.json` reading.escapes).
    static func filled(_ words: String) -> String {
        let scalars = Array(words.unicodeScalars)
        let inner = scalars.count >= 2 && scalars.first == "\"" && scalars.last == "\"" ? String(String.UnicodeScalarView(scalars[1..<(scalars.count - 1)])) : words
        var out = String.UnicodeScalarView(), rest = Array(inner.unicodeScalars)[...]
        while let first = rest.first {
            if first == "\\", rest.count >= 4, rest[rest.startIndex + 1] == "x",
               let code = UInt32(String(String.UnicodeScalarView(rest[(rest.startIndex + 2)..<(rest.startIndex + 4)])), radix: 16),
               rest[(rest.startIndex + 2)..<(rest.startIndex + 4)].allSatisfy(\.properties.isASCIIHexDigit),
               let scalar = Unicode.Scalar(code) {
                out.append(scalar)
                rest = rest.dropFirst(4)
            } else {
                out.append(first)
                rest = rest.dropFirst()
            }
        }
        return String(out)
    }

    /// The numbers typed in a text, by `formats/figure.json` numbers.token, outside every placeholder.
    public static func typedNumbers(_ text: String) -> [String] {
        let g = CueGrammar.shared
        let ns = NSMutableString(string: text)
        g.braces.replaceMatches(in: ns, range: NSRange(location: 0, length: ns.length), withTemplate: " ")
        let plain = ns as String
        return g.number.matches(in: plain, range: NSRange(plain.startIndex..., in: plain)).compactMap { Range($0.range, in: plain).map { String(plain[$0]) } }
    }

    // MARK: - Values (`formats/cues.json` reading.forms)

    /// What given texts give: every value, and every number in digits as written with its commas out.
    public struct Given: Sendable, Hashable {
        public var values: [Double]
        public var literals: Set<String>
    }

    /// One number in digits of a text: as written, the values it may have, the seconds of a unit of time right after it, and
    /// its own value.
    struct NumberInText {
        var literal: String
        var values: [Double]
        var time: [Double]?
        var base: Double?
    }

    /// A word of a table of reading.forms (scale or time): as written, in any case for an entry of small letters, and a word
    /// ending in s that is not listed without its s.
    static func listed(_ table: [String: [Double]], _ word: String) -> [Double]? {
        var tries = [word]
        if word.unicodeScalars.count > 1, word.hasSuffix("s") { tries.append(String(word.dropLast())) }
        for w in tries {
            if let hit = table[w] { return hit }
            let low = w.lowercased()
            if let hit = table[low], low.unicodeScalars.allSatisfy({ ("a"..."z").contains($0) }) { return hit }
        }
        return nil
    }

    /// The word right after a number ending at `end`: at once or after one space, the longest run of the letters a to z.
    static func wordAfter(_ text: [Unicode.Scalar], _ end: Int) -> String? {
        var i = end
        if i < text.count, text[i] == " " { i += 1 }
        var out = String.UnicodeScalarView()
        while i < text.count, ("a"..."z").contains(text[i]) || ("A"..."Z").contains(text[i]) { out.append(text[i]); i += 1 }
        return out.isEmpty ? nil : String(out)
    }

    /// A number in digits as reading.forms digits reads it: each digit by its value, commas out; nil when that is no number.
    static func digitsValue(_ literal: String) -> Double? {
        var plain = ""
        for scalar in literal.unicodeScalars {
            if scalar.properties.numericType == .decimal, let v = scalar.properties.numericValue {
                plain += String(Int(v))
            } else if scalar != "," {
                plain.unicodeScalars.append(scalar)
            }
        }
        guard plain.wholeMatch(of: /[0-9]+(?:\.[0-9]+)?/) != nil else { return nil }
        return Double(plain)
    }

    /// The numbers in digits of a text, outside every placeholder (reading.forms digits and after).
    static func numberValues(_ text: String) -> [NumberInText] {
        let g = CueGrammar.shared
        let ns = NSMutableString(string: text)
        g.braces.replaceMatches(in: ns, range: NSRange(location: 0, length: ns.length), withTemplate: " ")
        let plain = ns as String
        let scalars = Array(plain.unicodeScalars)
        var out: [NumberInText] = []
        for m in g.number.matches(in: plain, range: NSRange(plain.startIndex..., in: plain)) {
            guard let range = Range(m.range, in: plain) else { continue }
            let literal = String(plain[range])
            let end = plain.unicodeScalars.distance(from: plain.unicodeScalars.startIndex, to: range.upperBound.samePosition(in: plain.unicodeScalars) ?? plain.unicodeScalars.endIndex)
            let base = digitsValue(literal)
            let word = wordAfter(scalars, end)
            let factors = word.flatMap { listed(g.scale, $0) }
            let values = base.map { b in factors.map { $0.map { b * $0 } } ?? [b] } ?? []
            let time = base == nil ? nil : word.flatMap { listed(g.time, $0) }
            out.append(NumberInText(literal: literal, values: values, time: time, base: base))
        }
        return out
    }

    /// The numbers spelt in English in a text (reading.forms spelt).
    static func speltValues(_ text: String) -> [Double] {
        let g = CueGrammar.shared
        let lower = Array(text.lowercased().unicodeScalars)
        var runs: [(word: String, start: Int, end: Int)] = []
        var i = 0
        while i < lower.count {
            guard ("a"..."z").contains(lower[i]) else { i += 1; continue }
            let start = i
            var word = String.UnicodeScalarView()
            while i < lower.count, ("a"..."z").contains(lower[i]) { word.append(lower[i]); i += 1 }
            runs.append((String(word), start, i))
        }
        func joined(_ a: Int, _ b: Int) -> Bool {
            let between = lower[runs[a].end..<runs[b].start]
            return between.count == 1 && (between.first == " " || between.first == "-")
        }
        func numberWord(_ w: String) -> Bool { g.words[w] != nil || w == "hundred" || g.large[w] != nil }
        var out: [Double] = []
        var k = 0
        while k < runs.count {
            let w = runs[k].word
            let starts = g.words[w] != nil || w == "hundred" || g.large[w] != nil
                || (w == "a" && k + 1 < runs.count && joined(k, k + 1) && (runs[k + 1].word == "hundred" || g.large[runs[k + 1].word] != nil))
            guard starts else { k += 1; continue }
            var total = 0.0, part = 0.0, j = k
            // point and its figures, or and a half, right after a word of words: (the run after it, the part with it).
            func fraction(_ at: Int) -> (Int, Double)? {
                guard at > k, g.words[runs[at - 1].word] != nil else { return nil }
                if runs[at].word == "point" {
                    var figures = "", n = at + 1
                    while n < runs.count, joined(n - 1, n), let v = g.words[runs[n].word], v < 10 {
                        figures += String(Int(v))
                        n += 1
                    }
                    return figures.isEmpty ? nil : (n, part + Double("0." + figures)!)
                }
                if runs[at].word == "and", at + 2 < runs.count, joined(at, at + 1), joined(at + 1, at + 2),
                   runs[at + 1].word == "a", runs[at + 2].word == "half" {
                    return (at + 3, part + 0.5)
                }
                return nil
            }
            loop: while j < runs.count {
                let w = runs[j].word
                if j > k, !joined(j - 1, j) { break }
                if let v = g.words[w] {
                    let r = part.truncatingRemainder(dividingBy: 100)
                    guard r == 0 || (r.truncatingRemainder(dividingBy: 10) == 0 && r >= 20 && v < 10) else { break loop }
                    part += v
                } else if w == "hundred" {
                    part = part == 0 ? g.hundred : part * g.hundred
                } else if let v = g.large[w] {
                    total += part == 0 ? v : part * v
                    part = 0
                } else if w == "a", j == k {
                } else if w == "and", j + 1 < runs.count, joined(j, j + 1), numberWord(runs[j + 1].word) {
                } else if let (after, with) = fraction(j) {
                    // After a fraction only a large word goes on.
                    j = after
                    part = with
                    if j < runs.count, joined(j - 1, j), let v = g.large[runs[j].word] {
                        total += part * v
                        part = 0
                        j += 1
                    }
                    break
                } else {
                    break
                }
                j += 1
            }
            out.append(total + part)
            k = max(j, k + 1)
        }
        return out
    }

    /// What the given texts give (reading.forms given).
    public static func givenValues(_ texts: [String]) -> Given {
        let g = CueGrammar.shared
        var values: [Double] = [], literals = Set<String>()
        for text in texts {
            for n in numberValues(text) {
                literals.insert(n.literal.replacingOccurrences(of: ",", with: ""))
                if let base = n.base { values.append(base) }
                values += n.values
            }
            let ns = NSMutableString(string: text)
            g.braces.replaceMatches(in: ns, range: NSRange(location: 0, length: ns.length), withTemplate: " ")
            values += speltValues(ns as String)
        }
        return Given(values: values, literals: literals)
    }

    static func same(_ a: Double, _ b: Double) -> Bool { abs(a - b) <= 1e-9 * max(abs(a), abs(b)) }

    /// The numbers in digits of a cue's words that are not given (reading.forms match and constant), as written.
    public static func ungivenNumbers(_ words: String, given: Given) -> [String] {
        let sizes = CueGrammar.shared.time.values.flatMap { $0 }
        return numberValues(words).compactMap { n in
            if given.literals.contains(n.literal.replacingOccurrences(of: ",", with: "")) { return nil }
            if n.values.contains(where: { v in given.values.contains { same(v, $0) } }) { return nil }
            if let time = n.time, n.values.contains(where: { v in time.contains { t in sizes.contains { $0 > t && same(v * t, $0) } } }) { return nil }
            return n.literal
        }
    }

    private static func trimmed(_ s: String) -> String {
        var scalars = Substring(s).unicodeScalars[...]
        while scalars.first == " " { scalars.removeFirst() }
        while scalars.last == " " { scalars.removeLast() }
        return String(String.UnicodeScalarView(scalars))
    }

    // MARK: - Args

    /// A kept cue's args, by verb (`formats/board.schema.json` cue). The cue has matched its verb's pattern whole, so its words
    /// are read by place and by the grammar's own words (as, to, named, =, / and ,), which no id, address or bare value can be.
    /// Addresses stay raw strings; only the page reads them.
    static func args(verb: String, cue: String) -> [String: JSONValue] {
        let words = Array(spaced(cue).dropFirst())
        func at(_ i: Int) -> String? { i < words.count ? words[i] : nil }
        func quoted(_ word: String) -> Bool { isQuoted(word) }
        /// The words from `i` on: `as x` and `named x` pairs read off the end, the rest left in order.
        func tail(_ i: Int) -> (rest: [String], as: String?, named: String?) {
            var rest = Array(words.dropFirst(i)), view: String?, named: String?
            if rest.count >= 2, rest[rest.count - 2] == "named" { named = rest.removeLast(); rest.removeLast() }
            if rest.count >= 2, rest[rest.count - 2] == "as" { view = rest.removeLast(); rest.removeLast() }
            return (rest, view, named)
        }
        var out: [String: JSONValue] = [:]
        switch verb {
        case "show":
            let (figure, after) = colon(at(0) ?? "")
            out["figure"] = .string(figure)
            if let after { out["upto"] = .string(after) }
        case "add":
            if let first = at(0) {
                let (figure, after) = colon(first)
                out["figure"] = .string(figure)
                if let after {
                    let isPart = after.hasPrefix("#") || after.unicodeScalars.allSatisfy { ("0"..."9").contains($0) }
                    out[isPart ? "part" : "group"] = .string(after)
                }
            }
        case "point":
            out["where"] = .array(words.map(JSONValue.string))
        case "see":
            let data = at(0) ?? "", rest = tail(1)
            if data == "out" {
                out["scope"] = .string("out")
            } else if let dot = data.unicodeScalars.firstIndex(of: "."), ["in", "run", "given"].contains(String(data.unicodeScalars[..<dot])) {
                out["scope"] = .string(String(data.unicodeScalars[..<dot]))
                out["name"] = .string(String(data.unicodeScalars[data.unicodeScalars.index(after: dot)...]))
            } else {
                out["scope"] = .null
                out["name"] = .string(data)
            }
            if let view = rest.as { out["view"] = .string(view) }
            if let named = rest.named { out["named"] = .string(named) }
        case "put":
            out = putArgs(words)
        case "pointer", "callout":
            out["where"] = .string(at(0) ?? "")
            out["words"] = .string(filled(at(1) ?? ""))
            if let named = tail(2).named { out["named"] = .string(named) }
        case "highlight", "cross":
            let rest = tail(0)
            out["where"] = .array(rest.rest.map(JSONValue.string))
            if let tone = rest.as { out["tone"] = .string(tone) }
            if let named = rest.named { out["named"] = .string(named) }
        case "bracket", "arrow":
            out["from"] = .string(at(0) ?? "")
            out["to"] = .string(at(2) ?? "")
            let rest = tail(3)
            if let words = rest.rest.first, quoted(words) { out["words"] = .string(filled(words)) }
            if let named = rest.named { out["named"] = .string(named) }
        case "unmark":
            if let first = at(0) {
                let (figure, after) = colon(first)
                out["figure"] = .string(figure)
                if let after { out["mark"] = .string(after) }
            }
        case "clear":
            if let first = at(0) { out["figure"] = .string(first) }
        case "note":
            // A note's lines, each a text in double quotes, joined by a line break (`formats/cues.json` verbs.note).
            let rest = tail(0)
            out["words"] = .string(rest.rest.map(filled).joined(separator: "\n"))
            if let named = rest.named { out["named"] = .string(named) }
        case "picture":
            let rest = tail(0)
            var items: [[String: JSONValue]] = []
            for word in rest.rest {
                if quoted(word), !items.isEmpty, items[items.count - 1]["words"] == nil {
                    items[items.count - 1]["words"] = .string(filled(word))
                } else {
                    items.append(["name": .string(word)])
                }
            }
            out["items"] = .array(items.map(JSONValue.object))
            if let named = rest.named { out["named"] = .string(named) }
        default:
            break
        }
        return out
    }

    /// The addresses a cue's text names, as written: a point's or a mark's targets and an arrow's or bracket's far end
    /// (`formats/figure.json` marks.ageing; the reference's `cue_addresses`).
    public static func addresses(ofCue cue: String) -> [String] {
        let verb = String(String.UnicodeScalarView(cue.unicodeScalars.prefix { $0 != " " }))
        let args = args(verb: verb, cue: cue)
        var out: [String] = []
        switch args["where"] {
        case .string(let one)?: out.append(one)
        case .array(let many)?: out += many.compactMap(\.stringValue)
        default: break
        }
        for key in ["from", "to"] { if case .string(let end)? = args[key] { out.append(end) } }
        return out.filter { !$0.isEmpty }
    }

    /// A word cut at its first colon: what comes before, and what comes after if there is a colon.
    private static func colon(_ word: String) -> (String, String?) {
        let scalars = word.unicodeScalars
        guard let i = scalars.firstIndex(of: ":") else { return (word, nil) }
        return (String(scalars[..<i]), String(scalars[scalars.index(after: i)...]))
    }

    /// A word that is a whole quoted text: a double quote at each end.
    private static func isQuoted(_ word: String) -> Bool {
        word.unicodeScalars.count >= 2 && word.unicodeScalars.first == "\"" && word.unicodeScalars.last == "\""
    }

    /// put's sets: `name = values, name = values` with `/` between rows, then perhaps `as view`. A word ending in a comma outside
    /// quotes ends a set's values.
    private static func putArgs(_ written: [String]) -> [String: JSONValue] {
        let (words, parts, named) = putTail(written)
        var sets: [JSONValue] = [], view: String?
        var name: String?, rows: [[JSONValue]] = [[]]
        func finish() {
            if let name { sets.append(.object(["name": .string(name), "rows": .array(rows.map { .array($0) })])) }
            name = nil; rows = [[]]
        }
        var i = 0
        while i < words.count {
            let word = words[i]
            if name == nil {
                name = word
                i += 2   // the name and its =
                continue
            }
            if word == "as" && i + 1 < words.count {
                view = words[i + 1]
                break
            }
            if word == "/" {
                rows.append([])
            } else {
                let ends = word.unicodeScalars.last == "," && !isQuoted(word)
                let value = ends ? String(String.UnicodeScalarView(word.unicodeScalars.dropLast())) : word
                rows[rows.count - 1].append(Self.value(value).json)
                if ends { finish() }
            }
            i += 1
        }
        finish()
        var out: [String: JSONValue] = ["sets": .array(sets)]
        if let view { out["view"] = .string(view) }
        if parts { out["parts"] = .bool(true) }
        if let named { out["named"] = .string(named) }
        return out
    }

    /// A put's words after the verb with its ending read off (`formats/cues.json` verbs.put): named and an id come last, part by
    /// part before them; a put whose values end in those words is read with the ending.
    static func putTail(_ written: [String]) -> (words: [String], parts: Bool, named: String?) {
        var words = written, named: String?
        if words.count >= 2, words[words.count - 2] == "named" { named = words.removeLast(); words.removeLast() }
        let parts = words.count > 5 && Array(words.suffix(3)) == ["part", "by", "part"]
        if parts { words.removeLast(3) }
        return (words, parts, named)
    }

    /// One value of a put: the grammar's value token is a number whole, a quoted text or a bare word (`formats/cues.json`
    /// reading.values), and a bare word may start with a digit or a minus, as 1+4 and -x do.
    static func value(_ word: String) -> CueValue {
        guard let first = word.unicodeScalars.first else { return CueValue(k: .word, t: word) }
        if first == "\"" { return CueValue(k: .text, t: filled(word)) }
        if word.wholeMatch(of: /-?[0-9]+(?:\.[0-9]+)?/) != nil { return CueValue(k: .number, t: word) }
        return CueValue(k: .word, t: word)
    }
}

/// The grammar as the bundled format files give it: every pattern is built from `formats/cues.json` and `formats/figure.json` the
/// way the reference's expand() builds it, so none is typed here.
struct CueGrammar: @unchecked Sendable {
    let wrapper: NSRegularExpression
    let longest: Int
    let most: [String: Int]
    let points: [String: Int]
    let verbs: [String: NSRegularExpression]
    /// Each verb's pattern with the words and request tokens' upper bounds taken off: a cue that matches this and not its verb's
    /// pattern holds quoted words that are too long (tag.checks too-long).
    let loose: [String: NSRegularExpression]
    /// The upper bounds of the words and request tokens.
    let wordsMost: Int
    let requestMost: Int
    /// reading.lines: the verbs whose pattern takes <lines>, and the most lines that token allows.
    let linesVerbs: Set<String>
    let linesMost: Int
    /// A good cue of each verb, the first `formats/cues.json` good writes: the form a bad-format hint shows.
    let formOf: [String: String]
    /// The verbs under tag.typed, with their own words caught as the group WORDS (from the loose patterns).
    let wordsOf: [String: NSRegularExpression]
    /// The verbs that take a view, with the view left out: a cue that does not match it names a view.
    let noView: [String: NSRegularExpression]
    let number: NSRegularExpression
    let braces: NSRegularExpression
    /// The longest words of each mark that has a limit: formats/figure.json marks, its text.
    let markText: [String: Int]
    /// verb → room → what the question must have (any one), from rights.verbs.
    let rights: [String: [String: [String]]]
    /// reading.forms: words of scale and of time with their factors, and the words of a spelt number.
    let scale: [String: [Double]]
    let time: [String: [Double]]
    let words: [String: Double]
    let large: [String: Double]
    let hundred: Double
    /// reading.worked: the joins and brackets of structure, the operators and relations of a statement, and the rooms that read
    /// statements (rights.takes worked).
    let joins: Set<Unicode.Scalar>
    let brackets: Set<Unicode.Scalar>
    let operators: [String: String]
    let relations: [String: String]
    let workedRooms: Set<String>
    /// cues.json rights.takes column: the rooms whose notes with no named go to the notes column.
    let columnRooms: Set<String>
    /// tag.checks bad-format: each verb's good cues as words (good, read as split and carry read them), its loose pattern with each
    /// token of `formats/sheet.json` session.forms.tokens caught as a group g1, g2, ..., the token of each group, and the
    /// meta-names and their meanings.
    let goodWords: [String: [[String]]]
    let grouped: [String: (pattern: NSRegularExpression, names: [String])]
    let metaNames: [String: String]
    let means: [String: String]

    static let shared: CueGrammar = {
        do {
            return try CueGrammar(cues: BoardFormats.data("cues"), figure: BoardFormats.data("figure"), sheet: BoardFormats.data("sheet"))
        } catch {
            fatalError("the bundled cue grammar can't be read: \(error)")
        }
    }()

    /// How a verb's pattern takes a view; the same pattern with it left out names no view (as the reference reads it).
    static let viewPart = "(?: as <view>)?"
    /// A placeholder, which typed numbers are read outside of.
    static let placeholder = #"\{\{([^{}]*)\}\}"#

    init(cues cuesData: Data, figure figureData: Data, sheet sheetData: Data) throws {
        guard let cues = try JSONSerialization.jsonObject(with: cuesData) as? [String: Any],
              let figure = try JSONSerialization.jsonObject(with: figureData) as? [String: Any],
              let tag = cues["tag"] as? [String: Any], let verbSpecs = cues["verbs"] as? [String: [String: Any]],
              let cueTokens = cues["tokens"] as? [String: Any], let address = figure["address"] as? [String: Any],
              let addressTokens = address["tokens"] as? [String: Any], let sketch = figure["sketch"] as? [String: Any],
              let numbers = figure["numbers"] as? [String: Any], let numberToken = numbers["token"] as? String,
              let wrapper = tag["wrapper"] as? String, let longest = tag["longest"] as? Int,
              let most = tag["most"] as? [String: Int], let points = tag["points"] as? [String: Int],
              let typed = tag["typed"] as? [String], let rights = (cues["rights"] as? [String: Any])?["verbs"] as? [String: Any]
        else { throw CocoaError(.fileReadCorruptFile) }
        var tokens: [String: String] = [:]
        for (key, value) in addressTokens { if let value = value as? String { tokens[key] = value } }
        for (key, value) in cueTokens { if let value = value as? String { tokens[key] = value } }
        if let num = sketch["num"] as? String { tokens["num"] = num }
        // The words and request tokens with their upper bounds taken off: {least,most} becomes {least,}.
        var looseTokens = tokens
        var upperBounds: [String: Int] = [:]
        let bounds = try NSRegularExpression(pattern: #"\{([0-9]+),([0-9]+)\}"#)
        for name in ["words", "request"] {
            guard let token = tokens[name], let m = bounds.firstMatch(in: token, range: NSRange(token.startIndex..., in: token)),
                  let least = m.group(1, in: token), let upper = m.group(2, in: token), let n = Int(upper)
            else { throw CocoaError(.fileReadCorruptFile) }
            upperBounds[name] = n
            looseTokens[name] = token.replacingOccurrences(of: "{\(least),\(upper)}", with: "{\(least),}")
        }
        wordsMost = upperBounds["words"] ?? 0
        requestMost = upperBounds["request"] ?? 0
        linesVerbs = Set(verbSpecs.compactMap { verb, spec in ((spec["pattern"] as? String) ?? "").contains("<lines>") ? verb : nil })
        guard let linesToken = tokens["lines"], let repeatMost = linesToken.firstMatch(of: /\{0,([0-9]+)\}/).flatMap({ Int($0.1) })
        else { throw CocoaError(.fileReadCorruptFile) }
        linesMost = repeatMost + 1
        func whole(_ pattern: String, _ with: [String: String]? = nil) throws -> NSRegularExpression {
            try NSRegularExpression(pattern: #"\A(?:"# + Self.expand(pattern, with ?? tokens) + #")\z"#)
        }
        self.wrapper = try whole(wrapper)
        self.longest = longest
        self.most = most
        self.points = points
        var verbs: [String: NSRegularExpression] = [:], loose: [String: NSRegularExpression] = [:]
        var wordsOf: [String: NSRegularExpression] = [:], noView: [String: NSRegularExpression] = [:]
        for (verb, spec) in verbSpecs {
            guard let pattern = spec["pattern"] as? String else { continue }
            verbs[verb] = try whole(pattern)
            loose[verb] = try whole(pattern, looseTokens)
            // A typed verb's words are its first <lines> or <words> (`formats/cues.json` tag.words).
            if typed.contains(verb), let at = [pattern.range(of: "<lines>"), pattern.range(of: "<words>")].compactMap({ $0 }).min(by: { $0.lowerBound < $1.lowerBound }) {
                wordsOf[verb] = try whole(pattern.replacingCharacters(in: at, with: "(?<WORDS>\(pattern[at]))"), looseTokens)
            }
            if pattern.contains(Self.viewPart) {
                noView[verb] = try whole(pattern.replacingOccurrences(of: Self.viewPart, with: ""), looseTokens)
            }
        }
        self.verbs = verbs
        self.loose = loose
        var formOf: [String: String] = [:]
        for good in cues["good"] as? [String] ?? [] {
            guard let group = self.wrapper.wholeMatch(good)?.group(1, in: good) else { continue }
            for cue in CueReader.split(group) {
                let verb = String(String.UnicodeScalarView(cue.unicodeScalars.prefix { $0 != " " }))
                if formOf[verb] == nil { formOf[verb] = cue }
            }
        }
        self.formOf = formOf
        self.wordsOf = wordsOf
        self.noView = noView
        var markText: [String: Int] = [:]
        for (verb, spec) in figure["marks"] as? [String: Any] ?? [:] {
            if let text = (spec as? [String: Any])?["text"] as? Int { markText[verb] = text }
        }
        self.markText = markText
        number = try NSRegularExpression(pattern: numberToken)
        braces = try NSRegularExpression(pattern: Self.placeholder)
        var table: [String: [String: [String]]] = [:]
        for (verb, rooms) in rights {
            guard let rooms = rooms as? [String: [String]] else { continue }
            table[verb] = rooms
        }
        self.rights = table
        guard let values = (cues["reading"] as? [String: Any])?["forms"] as? [String: Any],
              let hundred = (values["hundred"] as? NSNumber)?.doubleValue
        else { throw CocoaError(.fileReadCorruptFile) }
        func valueLists(_ key: String) -> [String: [Double]] {
            (values[key] as? [String: [NSNumber]] ?? [:]).mapValues { $0.map(\.doubleValue) }
        }
        func valueTable(_ key: String) -> [String: Double] {
            (values[key] as? [String: NSNumber] ?? [:]).mapValues(\.doubleValue)
        }
        scale = valueLists("scale")
        time = valueLists("time")
        words = valueTable("words")
        large = valueTable("large")
        self.hundred = hundred
        guard let reading = cues["reading"] as? [String: Any], let worked = reading["worked"] as? [String: Any],
              let joins = worked["joins"] as? [String], let brackets = worked["brackets"] as? [String],
              let operators = worked["operators"] as? [String: String], let relations = worked["relations"] as? [String: String],
              let takes = (cues["rights"] as? [String: Any])?["takes"] as? [String: Any], let workedRooms = takes["worked"] as? [String],
              let sheet = try JSONSerialization.jsonObject(with: sheetData) as? [String: Any], let session = sheet["session"] as? [String: Any],
              let metaNames = (session["forms"] as? [String: Any])?["tokens"] as? [String: String], let means = session["means"] as? [String: String]
        else { throw CocoaError(.fileReadCorruptFile) }
        self.joins = Set(joins.flatMap(\.unicodeScalars))
        self.brackets = Set(brackets.flatMap(\.unicodeScalars))
        self.operators = operators
        self.relations = relations
        self.workedRooms = Set(workedRooms)
        self.columnRooms = Set(takes["column"] as? [String] ?? [])
        self.metaNames = metaNames
        self.means = means
        var goodWords: [String: [[String]]] = [:]
        for good in cues["good"] as? [String] ?? [] {
            guard let group = self.wrapper.wholeMatch(good)?.group(1, in: good) else { continue }
            for cue in CueReader.carried(CueReader.split(group)) {
                let words = CueReader.spaced(cue)
                if let verb = words.first { goodWords[verb, default: []].append(words) }
            }
        }
        self.goodWords = goodWords
        let tokenName = try NSRegularExpression(pattern: "<([a-z]+)>")
        var grouped: [String: (pattern: NSRegularExpression, names: [String])] = [:]
        for (verb, spec) in verbSpecs {
            guard let pattern = spec["pattern"] as? String else { continue }
            var names: [String] = [], marked = ""
            var last = pattern.startIndex
            for m in tokenName.matches(in: pattern, range: NSRange(pattern.startIndex..., in: pattern)) {
                guard let whole = Range(m.range, in: pattern), let name = m.group(1, in: pattern) else { continue }
                marked += pattern[last..<whole.lowerBound]
                if metaNames[name] != nil {
                    names.append(name)
                    marked += "(?<g\(names.count)><\(name)>)"
                } else {
                    marked += pattern[whole]
                }
                last = whole.upperBound
            }
            marked += pattern[last...]
            grouped[verb] = (try whole(marked, looseTokens), names)
        }
        self.grouped = grouped
    }

    /// A pattern with every <token> filled in, however deep they nest (the reference's expand()).
    static func expand(_ pattern: String, _ tokens: [String: String]) throws -> String {
        let name = try NSRegularExpression(pattern: "<([a-z]+)>")
        var out = pattern
        for _ in 0..<8 {
            let ns = out as NSString
            let found = name.matches(in: out, range: NSRange(location: 0, length: ns.length))
            if found.isEmpty { return out }
            var next = ""
            var last = 0
            for m in found {
                next += ns.substring(with: NSRange(location: last, length: m.range.location - last))
                let key = ns.substring(with: m.range(at: 1))
                guard let value = tokens[key] else { throw CocoaError(.fileReadCorruptFile, userInfo: [NSDebugDescriptionErrorKey: "no token \(key)"]) }
                next += value
                last = m.range.location + m.range.length
            }
            next += ns.substring(from: last)
            out = next
        }
        throw CocoaError(.fileReadCorruptFile, userInfo: [NSDebugDescriptionErrorKey: "tokens nest too deep in \(pattern)"])
    }
}

extension NSRegularExpression {
    /// The match of the whole text, for a pattern anchored at both ends.
    func wholeMatch(_ text: String) -> NSTextCheckingResult? {
        firstMatch(in: text, range: NSRange(text.startIndex..., in: text))
    }
}

extension NSTextCheckingResult {
    func group(_ i: Int, in text: String) -> String? {
        Range(range(at: i), in: text).map { String(text[$0]) }
    }

    func group(named name: String, in text: String) -> String? {
        Range(range(withName: name), in: text).map { String(text[$0]) }
    }
}
