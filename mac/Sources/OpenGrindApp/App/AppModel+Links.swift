import Foundation
import OpenGrindCore
import OpenGrindSession

/// Links that open the app (`opengrind://q/two-sum`, `https://opengrind.dev/q/two-sum`): the page each names, and Copy link. A link only
/// navigates: it never starts a session, runs code, signs in, posts or changes a setting. During a session it asks first, on Back's own
/// sheet ("Open Two Sum?"), and "Open when I finish" keeps it until the room has gone. An id the catalog doesn't have opens the nearest
/// page there is, with a note.
extension AppModel {
    /// An address the system handed the app. Not the app's (another host, the landing page): nothing happens.
    func openLink(_ address: String) {
        guard let link = AppLink.parse(address) else {
            Log.notice("Link not for the app: \(address.prefix(200))")
            return
        }
        Log.notice("Link: \(link.page.appAddress)\(link.isExact ? "" : " (nearest)")")
        guard !options.isTour, !isRecovery else { return }
        // At launch, before the catalog has opened, there is nothing to look an id up in: the link waits for it (`openWaitingLink`).
        guard !isCatalogOpening, !isImportingProgress else {
            waitingLink = link
            return
        }
        guard let room = leavableRoom else { return openLinkedPage(link) }
        ask(toOpen: link, over: room)
    }

    /// The link that came while the catalog was opening, or that waits for the room on screen to go.
    func openWaitingLink() {
        guard let link = waitingLink, !isCatalogOpening, leavableRoom == nil, attemptUnderHelp == nil else { return }
        waitingLink = nil
        openLinkedPage(link)
    }

    /// A room came or went: once none is left, the link kept with "Open when I finish" opens, after the room's own last move (its report).
    func roomsChanged() {
        guard waitingLink != nil, leavableRoom == nil else { return }
        Task { @MainActor [self] in openWaitingLink() }
    }

    /// The question before a link takes the window from a room. A finished interview showing its report has nothing left to end.
    private func ask(toOpen link: AppLink, over room: any LeavableRoom) {
        if let interview, interview.result != nil, !interview.isHelp {
            leaveRoomQuietly()
            return openLinkedPage(link)
        }
        guard canGoBackFromRoom else {
            // The room is busy (a report being written, a run going): the link waits for it to go.
            waitingLink = link
            return
        }
        // Help over a practice: what ends is the practice under it, so its words are the ones that count.
        let asked: any LeavableRoom = (interview?.isHelp == true ? attemptUnderHelp as? any LeavableRoom : nil) ?? room
        isLeavingRoom = true
        Task { [self] in
            let request = await asked.leaveRequest()
            isLeavingRoom = false
            guard leavableRoom === room else { return }
            linkOverRoom = (link: link, asked: request != .now)
            interview?.roomCoverChanged(.leave, open: true)
            roomLeave = RoomLeaveWords.link(name: linkName(link.page), ending: roomNoun, request: request)
        }
    }

    /// What a link's sheet calls the session it would end.
    private var roomNoun: String {
        if let interview, !interview.isHelp { return interview.isLearn ? "session" : "interview" }
        if let practice = practice ?? practiceUnderHelp, practice.assessment != nil { return "online assessment" }
        return "practice"
    }

    /// End and open: the room ends as Back's Leave ends it (help over a practice, both), then the page opens.
    func leaveRoomForLink() async {
        guard let pending = linkOverRoom else { return }
        let (link, asked) = (pending.link, pending.asked)
        linkOverRoom = nil
        isLeavingRoom = true
        defer { isLeavingRoom = false }
        for _ in 0..<2 {
            guard let room = leavableRoom else { break }
            guard await room.leave(from: self, asked: asked) else {
                interview?.roomCoverChanged(.leave, open: false)
                return
            }
        }
        guard leavableRoom == nil else { return }
        roomStartedFrom = nil
        openLinkedPage(link)
    }

    /// Open when I finish.
    func keepLinkForLater() {
        guard let pending = linkOverRoom else { return }
        linkOverRoom = nil
        waitingLink = pending.link
    }

    /// The page's name on the link's sheet: "Open Two Sum?".
    func linkName(_ page: AppLink.Page) -> String {
        switch page {
        case .question(let id):
            let kept = repo?.canonicalID(id) ?? id
            return entry(kept)?.title ?? "this question"
        case .company(let id, _, _): return repo?.company(id: id) != nil ? companyName(id) : "this company"
        case .list(let id): return list(id).map(shortName(of:)) ?? "this list"
        case .experience: return "this interview post"
        case .share: return "Share your interview"
        case .companies: return "Companies"
        case .lists: return "Lists"
        case .experiences: return "the interview feed"
        case .home, .questions, .track, .topic: return "Explore"
        }
    }

    // MARK: - Where a link goes

    /// Puts the page a link names on screen, or the nearest one there is, and says so when it isn't the one asked for.
    private func openLinkedPage(_ link: AppLink) {
        fullSolution = nil
        // Someone who came by a link came for its page. The first screen is asked again at the next launch.
        isOnboardingPresented = false
        let found = showLinkedPage(link.page)
        linkNote = link.isExact && found ? nil : "That link didn't match a page here, so this is the nearest one."
    }

    /// The page, and whether it was there. A miss opens the page above it.
    private func showLinkedPage(_ page: AppLink.Page) -> Bool {
        switch page {
        case .home:
            return true
        case .question(let asked):
            let id = repo?.canonicalID(asked) ?? asked
            guard entry(id) != nil else {
                exploreScreenModel().show(category: exploreScreenModel().category)
                exploreScreenModel().search = asked.replacingOccurrences(of: "-", with: " ")
                show(.explore)
                return false
            }
            openQuestion(id)
            return true
        case .questions(let category):
            guard let category else {
                show(.explore)
                return true
            }
            let known = repo?.categories().contains { $0.id == category && $0.count > 0 } == true
            if known { exploreScreenModel().show(category: category) }
            show(.explore)
            return known
        case .track(let track):
            return showExplore(track: track, topic: nil)
        case .topic(let track, let topic):
            return showExplore(track: track, topic: topic)
        case .companies:
            show(.companies)
            return true
        case .company(let id, let family, let band):
            guard repo?.company(id: id) != nil else {
                show(.companies)
                return false
            }
            let ladder = repo?.ladder(company: id) ?? []
            let rungs = ladder.first { $0.family.id == family }?.rungs
            let knownFamily = family.map { _ in rungs != nil } ?? true
            let knownBand = band.map { band in rungs?.contains { $0.band == band } == true } ?? true
            openCompany(id, family: knownFamily ? family : nil, band: knownFamily && knownBand ? band : nil, in: .companies)
            return knownFamily && knownBand
        case .lists:
            show(.lists)
            return true
        case .list(let id):
            guard list(id) != nil else {
                show(.lists)
                return false
            }
            open(.list(id), in: .lists)
            return true
        case .experiences:
            show(.feed)
            return true
        case .experience(let id):
            guard experience(id) != nil else {
                show(.feed)
                return false
            }
            open(.experience(id), in: .feed)
            return true
        case .share:
            show(.share)
            return true
        }
    }

    /// Explore on a track, or on one of its topics: the category it belongs to, narrowed to it. A topic the track doesn't have opens the
    /// track; a track the catalog doesn't have, Explore as it was.
    private func showExplore(track: String, topic: String?) -> Bool {
        let explore = exploreScreenModel()
        guard let known = repo?.tracks().first(where: { $0.id == track }) else {
            show(.explore)
            return false
        }
        explore.show(category: known.categoryID)
        let topicID = topic.map { "\(track)/\($0)" }
        let topicKnown = topicID.map { repo?.topicName($0) != nil } ?? true
        explore.track = topicKnown ? (topicID ?? track) : track
        show(.explore)
        return topicKnown
    }

    // MARK: - Copy link

    /// The page on screen as a link, for Copy link: nil where the page has no address of its own.
    var pageLink: AppLink.Page? {
        switch path.last {
        case .question(let id)?, .systemDesignQuestion(let id)?, .story(let id)?: return .question(id)
        case .list(let id)?: return repo?.list(id: id) != nil ? .list(id) : nil
        case .company(let id)?:
            let family = memo("family")
            return .company(id, family: family, band: family == nil ? nil : memo("band"))
        case .experience(let id)?: return repo?.post(id: id) != nil ? .experience(id) : nil
        case nil: return nil
        }
    }
}

extension RoomLeaveWords {
    /// A link that came during a session: what opening it now ends, and what that keeps, in the words Back would use.
    static func link(name: String, ending noun: String, request: RoomLeaveRequest) -> RoomLeaveWords {
        var kept = ""
        if case .ask(let words) = request {
            // Back's sheet begins "The interview ends."; this sheet has just said so.
            let said = "The \(noun) ends. "
            kept = " " + (words.message.hasPrefix(said) ? String(words.message.dropFirst(said.count)) : words.message)
        }
        return RoomLeaveWords(title: "Open \(name)?", message: "Opening it now ends the \(noun).\(kept)", leave: "End and open", stay: "Open when I finish")
    }
}
