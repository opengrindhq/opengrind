import Foundation

/// Whether the interviewer's drawing takes the candidate to the board. Only a
/// board that isn't on screen asks the question: the code's tab shown in tabs (a split shows
/// both panes). It is shown when the candidate isn't typing, or hasn't written anything yet;
/// while they type, the mention waits for their next pause. Learn opens on the board and its
/// teacher draws on most turns, so it waits for the pause too: yanked on every drawing, a
/// learner writing code would lose the line they were on. While a lesson's code step has the
/// teacher's code on screen the learner is reading it as it is explained, so a drawing is only
/// mentioned: they look when they want.
enum BoardSwitchPolicy {
    /// No edit for this long is a pause. The editor reports an edit 300 ms after the last key
    /// and at least every 2 s while keys keep coming, so 4 s is a stop, not a gap between words.
    static let pause: TimeInterval = 4
    /// How long "Back to code ⌘1" stays at the board's foot after the board was shown for a
    /// drawing, unless the code is shown sooner.
    static let backToCodeFor: TimeInterval = 10

    enum Decision: Equatable {
        /// The board is on screen already: nothing to do.
        case stay
        case showBoard
        /// The candidate is typing: the mention now, the board when the pause would end (if no
        /// edit comes before then).
        case waitUntil(Date)
        /// The code step's code is on screen: the mention, and no switch.
        case mention
    }

    /// - Parameters:
    ///   - codeStep: a walkthrough's code step has the teacher's code on screen.
    ///   - lastEdit: when the editor last reported an edit; nil before the first one.
    ///   - onlyStarter: the editor holds just the starter code.
    static func decide(boardOnScreen: Bool, codeStep: Bool, lastEdit: Date?, onlyStarter: Bool, now: Date) -> Decision {
        guard !boardOnScreen else { return .stay }
        guard !codeStep else { return .mention }
        guard !onlyStarter, let lastEdit else { return .showBoard }
        let pauseEnds = lastEdit.addingTimeInterval(pause)
        return now >= pauseEnds ? .showBoard : .waitUntil(pauseEnds)
    }
}
