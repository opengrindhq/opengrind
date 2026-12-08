import Foundation

/// A place in a project's file: where a jump left from, or went to. The line is 1-based, the column 0-based in UTF-16 units, as the
/// editor page counts them. `name` is the name that was there, when one was (a jump's ends, a use Find usages listed): if edits move
/// it before the place is opened, the editor finds it again nearby.
public struct CodePlace: Sendable, Hashable {
    public var path: String
    public var line: Int
    public var column: Int
    public var name: String?

    public init(path: String, line: Int, column: Int, name: String? = nil) {
        self.path = path; self.line = line; self.column = column; self.name = name
    }
}

/// Back and Forward through a room's jumps (Go to definition, a Search view or Find usages line clicked), as an IDE keeps them: a
/// jump keeps where it left from and clears what Back had stepped over; Back and Forward each keep where they were, for the other.
public struct NavigationHistory: Sendable, Hashable {
    /// The places Back goes to, the most recent last.
    public private(set) var back: [CodePlace] = []
    /// The places Forward goes to, the next last.
    public private(set) var forward: [CodePlace] = []

    /// The most places kept each way; the oldest go first.
    public static let limit = 50

    public init() {}

    public var canGoBack: Bool { !back.isEmpty }
    public var canGoForward: Bool { !forward.isEmpty }

    /// A jump from `from` to `to`. A jump to where it already is keeps nothing.
    public mutating func jumped(from: CodePlace, to: CodePlace) {
        guard from != to else { return }
        Self.push(from, onto: &back)
        forward = []
    }

    /// Where Back goes from `current`, which Forward then comes back to; nil when there is nowhere.
    public mutating func goBack(from current: CodePlace) -> CodePlace? {
        guard let place = back.popLast() else { return nil }
        Self.push(current, onto: &forward)
        return place
    }

    /// Where Forward goes from `current`, which Back then comes back to; nil when there is nowhere.
    public mutating func goForward(from current: CodePlace) -> CodePlace? {
        guard let place = forward.popLast() else { return nil }
        Self.push(current, onto: &back)
        return place
    }

    /// A file was deleted: no step goes to it.
    public mutating func forget(path: String) {
        back.removeAll { $0.path == path }
        forward.removeAll { $0.path == path }
    }

    /// A file was renamed: its steps go to its new name.
    public mutating func renamed(from: String, to: String) {
        for i in back.indices where back[i].path == from { back[i].path = to }
        for i in forward.indices where forward[i].path == from { forward[i].path = to }
    }

    private static func push(_ place: CodePlace, onto list: inout [CodePlace]) {
        if list.last == place { return }
        list.append(place)
        if list.count > limit { list.removeFirst(list.count - limit) }
    }
}
