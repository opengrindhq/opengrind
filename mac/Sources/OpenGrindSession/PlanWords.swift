import Foundation

/// The plan's use in a person's words: only whole percentages and dates, taken from what the plan's server said. A
/// number it didn't say is never made up: with no estimate there is no line.
public enum PlanUse {
    /// What a session or a written report is: the things `PlanState.Estimates` has a typical use for.
    public enum Kind: Sendable, Hashable {
        case interview, lesson, report, summary
        /// A help session. Its estimate is optional; without it the lesson's stands in (`estimate`).
        case help
        /// A With AI practice. Only its own estimate: nothing stands in for it.
        case assisted

        func percent(in plan: PlanState?) -> Int? { estimate(in: plan)?.percent }

        /// The estimate shown for this kind, and the kind whose estimate it is: help's own, else the lesson's.
        func estimate(in plan: PlanState?) -> (percent: Int, of: Kind)? {
            let e = plan?.estimates
            switch self {
            case .interview: return e?.interview.map { ($0, .interview) }
            case .lesson: return e?.lesson.map { ($0, .lesson) }
            case .report: return e?.report.map { ($0, .report) }
            case .summary: return e?.summary.map { ($0, .summary) }
            case .help: return e?.help.map { ($0, .help) } ?? e?.lesson.map { ($0, .lesson) }
            case .assisted: return e?.assisted.map { ($0, .assisted) }
            }
        }
    }

    /// Where a use is drawn from now: the month while it has use left, else a pack. Nil when neither is.
    enum Source: Equatable { case month, pack }

    static func source(of plan: PlanState, now: Date) -> Source? {
        if plan.monthIsUsable(now: now) { return .month }
        if plan.packIsUsable(now: now) { return .pack }
        return nil
    }

    /// "about 3%", and "less than 1%" for a use the server rounded down to nothing.
    static func about(_ percent: Int) -> String { percent <= 0 ? "less than 1%" : "about \(percent)%" }

    /// Under Start: "An interview usually uses about 3% of this month. You have 63% left." Each half is left out when it isn't known:
    /// no estimate, no first half; nothing to run on, no second.
    public static func startNote(_ kind: Kind, plan: PlanState?, now: Date = Date()) -> String? {
        guard let plan, let source = source(of: plan, now: now) else { return nil }
        var parts: [String] = []
        if let (percent, of) = kind.estimate(in: plan) {
            let what = switch of {
            case .lesson: "A lesson"
            case .help: "Help"
            case .assisted: "A With AI practice"
            default: "An interview"
            }
            parts.append("\(what) usually uses \(about(percent)) of \(source == .month ? "this month" : "your pack").")
        }
        if let left = leftLine(plan, now: now) { parts.append(left) }
        return parts.isEmpty ? nil : parts.joined(separator: " ")
    }

    /// "You have 63% left." From the month's use and the pack; with both, each by name.
    static func leftLine(_ plan: PlanState, now: Date) -> String? {
        let month = plan.monthIsUsable(now: now) ? plan.monthPercentLeft : nil
        let pack = plan.packIsUsable(now: now) ? plan.pack?.percentLeft : nil
        switch (month, pack) {
        case (let month?, let pack?): return "You have \(month)% of the month and \(pack)% of your pack left."
        case (let month?, nil): return "You have \(month)% left."
        case (nil, let pack?): return "You have \(pack)% of your pack left."
        case (nil, nil): return nil
        }
    }

    /// Under a report's or summary's button: "Uses about 3% of this month (63% left → 60% left)". Counted as what is left, as the
    /// start note and the plan card count it, never below 0; the same for a pack.
    public static func afterLine(_ kind: Kind, plan: PlanState?, now: Date = Date()) -> String? {
        guard let plan, let source = source(of: plan, now: now), let percent = kind.percent(in: plan) else { return nil }
        let before = source == .month ? plan.monthPercentLeft ?? 0 : plan.pack?.percentLeft ?? 0
        let after = max(0, before - percent)
        let change = percent <= 0 ? "" : " (\(before)% left → \(after)% left)"
        return "Uses \(about(percent)) of \(source == .month ? "this month" : "your pack")\(change)"
    }
}

extension ReportCostEstimate {
    /// This estimate for a report or summary that runs on the plan, with the plan's own words about it. Anything not on the plan, or
    /// with no estimate from the server, comes back as it was.
    public func onPlan(_ plan: PlanState?, learn: Bool, now: Date = Date()) -> ReportCostEstimate {
        guard price == .onPlan else { return self }
        var copy = self
        copy.planLine = PlanUse.afterLine(learn ? .summary : .report, plan: plan, now: now)
        return copy
    }
}

/// The plan's states in one set of words, used by the sheet, Setup's row, a failed call and the card alike.
public enum PlanWords {
    public static let monthUsedUpTitle = "This month's plan is used up"
    public static let packsUsedUpTitle = "Your packs are used up"
    public static let noPlanTitle = "You have no plan yet"
    public static let onHoldTitle = "Your plan's payment failed"
    public static let couldntCheckTitle = "Couldn't check your plan"
    public static let signInTitle = "Sign in to use your plan"
    public static let signInAgainTitle = "Your sign-in has expired"
    public static let updateRequiredTitle = "OpenGrind needs an update to use your plan"
    public static let refusedTitle = "The plan isn't available for this account"

    /// A day as the plan's short lines say it: "Jan 8". The full date ("Jan 8, 2027") is `PlanFailure.dayText`.
    public static func shortDay(_ date: Date, timeZone: TimeZone = .current, locale: Locale = .current) -> String {
        let formatter = DateFormatter()
        formatter.locale = locale
        formatter.timeZone = timeZone
        formatter.setLocalizedDateFormatFromTemplate("MMMd")
        return formatter.string(from: date)
    }

    /// The used-up title for this plan: the month's, or the packs' when no month is running (a pack used up leaves no `pack`).
    public static func usedUpTitle(_ plan: PlanState?) -> String {
        plan?.hasMonth == false ? packsUsedUpTitle : monthUsedUpTitle
    }
}

/// What to say, and what to offer, when the plan has nothing to run on: its use is gone (402 `used_up`), there was never any
/// (402 `no_plan`), or the subscription is on hold after a failed payment.
public struct PlanChoiceSheet: Equatable, Sendable {
    public enum Kind: Equatable, Sendable { case usedUp, noPlan, onHold }

    /// What each button does: open a checkout for a pack or the monthly plan, open the manage page to fix the payment, or go on with
    /// the person's own key.
    public enum Choice: Equatable, Sendable { case buyPack, getMonthly, fixPayment, useOwnKey }

    public var kind: Kind
    public var title: String
    public var message: String
    /// Buttons in order, the first the main one.
    public var choices: [Choice]

    public init(kind: Kind, title: String, message: String, choices: [Choice]) {
        self.kind = kind; self.title = title; self.message = message; self.choices = choices
    }

    /// The sheet for `kind` as the plan stands: a 402 `no_plan` while the subscription is on hold is a payment to fix, never a
    /// second subscription.
    public static func kind(_ kind: Kind, plan: PlanState?) -> Kind {
        kind == .noPlan && plan?.status == .onHold ? .onHold : kind
    }

    /// - Parameter inSession: asked in the middle of a running session, which stays on the plan: a key chosen now is for the next one.
    public static func make(
        _ asked: Kind, plan: PlanState?, inSession: Bool = false, timeZone: TimeZone = .current, locale: Locale = .current
    ) -> PlanChoiceSheet {
        let kind = Self.kind(asked, plan: plan)
        let next = inSession ? " This session stays on the plan; your own key is used from the next one." : ""
        switch kind {
        case .usedUp:
            let hasMonth = plan?.hasMonth ?? false
            let date = plan?.resetsText(timeZone: timeZone, locale: locale)
            let message: String
            if inSession {
                // The session that met it carries on: said first, then when the month comes back.
                let day = plan?.resetsDate.map { PlanWords.shortDay($0, timeZone: timeZone, locale: locale) }
                let when: String = if hasMonth, let day {
                    plan?.status == .ending ? " Your monthly plan ends on \(day)." : " It resets on \(day)."
                } else { "" }
                return PlanChoiceSheet(kind: kind, title: PlanWords.usedUpTitle(plan), message: "This session can finish." + when,
                                       choices: [.buyPack, .useOwnKey])
            }
            if hasMonth {
                if plan?.status == .ending {
                    message = "Your monthly plan ends" + (date.map { " on \($0)" } ?? "") + ", so it won't reset. You can buy a pack or use your own key."
                } else {
                    message = (date.map { "It resets on \($0). Until then, you" } ?? "You") + " can buy a pack or use your own key."
                }
            } else {
                message = "You can buy another pack or use your own key."
            }
            return PlanChoiceSheet(kind: kind, title: PlanWords.usedUpTitle(plan), message: message + next, choices: [.buyPack, .useOwnKey])
        case .noPlan:
            return PlanChoiceSheet(
                kind: kind, title: PlanWords.noPlanTitle,
                message: "Learn and Interview need the monthly plan or a pack, or your own key." + next,
                choices: [.getMonthly, .buyPack, .useOwnKey])
        case .onHold:
            return PlanChoiceSheet(
                kind: kind, title: PlanWords.onHoldTitle,
                message: "The monthly plan works again once the payment is fixed. A pack works meanwhile, or your own key." + next,
                choices: [.fixPayment, .buyPack, .useOwnKey])
        }
    }

    /// The button's words. In a running session, the own key is for the next one, and the button says so.
    public static func label(_ choice: Choice, inSession: Bool = false) -> String {
        switch choice {
        case .buyPack: "Buy a pack"
        case .getMonthly: "Get the monthly plan"
        case .fixPayment: "Fix the payment"
        case .useOwnKey: inSession ? "Use my own key from the next session" : "Use my own key"
        }
    }
}


/// What can be bought, as the app shows it wherever someone chooses to buy: the name, the price and what it gives. Prices are words,
/// before tax; never an amount of AI.
public struct PlanOffer: Equatable, Sendable, Identifiable {
    public var kind: PlanCheckoutKind
    /// "Monthly plan", "6-month pack".
    public var name: String
    /// "$20", "$10".
    public var price: String
    /// "a month", "once".
    public var per: String
    public var bullets: [String]
    /// The buy sheet's button: "Get the monthly plan", "Buy a pack".
    public var buyTitle: String
    public var id: String { kind.rawValue }

    public static let monthly = PlanOffer(
        kind: .monthly, name: "Monthly plan", price: "$20", per: "a month",
        bullets: ["A fresh share of use every month", "Cancel any time"], buyTitle: "Get the monthly plan")
    public static let pack = PlanOffer(
        kind: .pack, name: "6-month pack", price: "$10", per: "once",
        bullets: ["One share of use that lasts 6 months", "Tops up the monthly plan when it runs out"], buyTitle: "Buy a pack")
    /// Side by side, the monthly plan first.
    public static let all = [monthly, pack]

    public static func offer(_ kind: PlanCheckoutKind) -> PlanOffer { kind == .monthly ? monthly : pack }

    /// The welcome sheet's line on the plan side.
    public static let welcomeLine = "The plan pays for the AI, so you need no key. From $10."
    /// Under the buy sheet's two tiles.
    public static let includedLine = "Both include the teacher and the mock interviewer, with models chosen for you. Works on every computer you sign in on. Prices are before tax."
    /// Under Account's tiles, signed in.
    public static let pricesLine = "Prices are before tax. Payment opens in your browser."
}

/// Account → OpenGrind plan: the plan's state in a title, a line, bars of what is left and the buttons, the same layout for every
/// state. Percentages and dates only: never money, tokens or a count of sessions.
public struct PlanCardWords: Equatable, Sendable {
    /// "This month  63% left   resets Jan 8": what is left of the month or the pack.
    public struct Bar: Equatable, Sendable {
        /// "This month", "Pack".
        public var label: String
        /// "63% left".
        public var left: String
        /// On the right: "resets Jan 8", "until Jun 2, 2027".
        public var detail: String?
        /// 0...1, how much is left.
        public var fraction: Double
        /// Under the bar: "Used after the month runs out."
        public var note: String?
        /// Under 15% left: the bar turns amber.
        public var isLow: Bool
    }

    /// What a button does. Manage and Fix the payment open the payment company's page in the browser; the rest open the buy sheet.
    public enum Action: Equatable, Sendable {
        case manage, fixPayment, buyPack, buyAnotherPack, getMonthly

        public var title: String {
            switch self {
            case .manage: "Manage subscription"
            case .fixPayment: "Fix the payment"
            case .buyPack: "Buy a pack"
            case .buyAnotherPack: "Buy another pack"
            case .getMonthly: "Get the monthly plan"
            }
        }

        /// The button opens the browser itself, so it carries the external-link arrow.
        public var opensBrowser: Bool { self == .manage || self == .fixPayment }
    }

    /// "Monthly plan", "This month is used up", "6-month pack", "Your payment didn't go through", "You have no plan yet."
    public var title: String
    /// Beside the title: "Active" (in green), "Cancelled".
    public var status: String?
    public var statusIsGood = false
    /// Under the title: "Renews Jan 8, 2027".
    public var line: String?
    /// The state is a warning (a failed payment): the card is tinted amber.
    public var isWarning = false
    public var bars: [Bar] = []
    public var actions: [Action] = []
    /// The filled button, when one leads.
    public var primary: Action?
    /// The one button sits at the title's right, not in a row under the bars.
    public var actionBesideTitle = false
    /// No plan: the two offers are shown to choose from.
    public var showsOffers = false

    /// Under 15% left reads as low.
    public static let lowBelow = 15

    public static func make(_ plan: PlanState?, now: Date = Date(), timeZone: TimeZone = .current, locale: Locale = .current) -> PlanCardWords {
        let plan = plan ?? .empty
        let full = plan.resetsText(timeZone: timeZone, locale: locale)
        let short = plan.resetsDate.map { PlanWords.shortDay($0, timeZone: timeZone, locale: locale) }
        let packBar = plan.pack.map { pack in
            Bar(label: "Pack", left: "\(pack.percentLeft)% left", detail: plan.packUntilText(timeZone: timeZone, locale: locale).map { "until \($0)" },
                fraction: Double(pack.percentLeft) / 100, note: nil, isLow: pack.percentLeft < lowBelow)
        }
        func monthBar() -> Bar? {
            guard let left = plan.monthPercentLeft else { return nil }
            let detail = short.map { (plan.status == .ending ? "ends " : "resets ") + $0 }
            return Bar(label: "This month", left: "\(left)% left", detail: detail, fraction: Double(left) / 100, note: nil, isLow: left < lowBelow)
        }
        switch plan.status {
        case .onHold:
            return PlanCardWords(title: "Your payment didn't go through", line: "The plan is paused until it's fixed.", isWarning: true,
                                 bars: packBar.map { [$0] } ?? [], actions: [.fixPayment], primary: .fixPayment, actionBesideTitle: true)
        case .active, .ending:
            if !plan.monthIsUsable(now: now) {
                let month = monthBar().map { [$0] } ?? []
                if var pack = packBar, plan.packIsUsable(now: now) {
                    pack.note = short.map { "Your pack carries you until \($0)." }
                    return PlanCardWords(title: "This month is used up", bars: month + [pack])
                }
                let when = short.map { (plan.status == .ending ? "It ends on " : "It resets on ") + $0 + ". " } ?? ""
                return PlanCardWords(title: "This month is used up", line: when + "A pack carries you until then.", bars: month,
                                     actions: [.buyPack], actionBesideTitle: true)
            }
            var bars = monthBar().map { [$0] } ?? []
            if var pack = packBar {
                pack.note = "Used after the month runs out."
                bars.append(pack)
            }
            if plan.status == .ending {
                let until = full.map { "Works until \($0). " } ?? ""
                return PlanCardWords(title: "Monthly plan", status: "Cancelled", line: until + "To keep it, renew under Manage subscription.",
                                     bars: bars, actions: [.manage])
            }
            return PlanCardWords(title: "Monthly plan", status: "Active", statusIsGood: true, line: full.map { "Renews \($0)" },
                                 bars: bars, actions: [.manage, .buyPack])
        case .noPlan:
            guard let pack = packBar else { return PlanCardWords(title: "You have no plan yet.", showsOffers: true) }
            let title = plan.packIsUsable(now: now) ? PlanOffer.pack.name : "Your pack is used up"
            return PlanCardWords(title: title, bars: [pack], actions: [.getMonthly, .buyAnotherPack])
        }
    }

    /// The plan answered 429 `daily_limit`: today's limit, and when it opens again in the person's own time. What is left of the month
    /// or the pack shows under it, as it was.
    public static func dailyLimit(
        _ plan: PlanState?, now: Date = Date(), timeZone: TimeZone = .current, locale: Locale = .current
    ) -> PlanCardWords {
        var words = make(plan, now: now, timeZone: timeZone, locale: locale)
        let back = PlanFailure.timeText(PlanFailure.nextMidnightUTC(after: now), timeZone: timeZone, locale: locale)
        let whose = plan?.hasMonth == false && plan?.pack != nil ? "Your pack" : "Your month"
        words.title = "You've reached today's limit"
        words.status = nil
        words.line = "It opens again at \(back). \(whose) isn't affected."
        words.isWarning = false
        words.actions = []
        words.primary = nil
        words.actionBesideTitle = false
        words.showsOffers = false
        words.bars = words.bars.map { var bar = $0; bar.note = nil; return bar }
        return words
    }

    /// Nothing has been seen yet and the check failed.
    public static let couldntCheck = PlanCardWords(title: PlanWords.couldntCheckTitle, line: "Check your connection.")
    /// Nothing has been seen yet and the check is running: the card shows grey bars under this.
    public static let checking = PlanCardWords(title: "Checking your plan…")
}

/// The plan at a glance, for the sidebar's account row and its popover, and Models' one status line. Nil from `make` when there is
/// no month and no pack.
public struct PlanGlance: Equatable, Sendable {
    /// The sidebar's 28 by 4 meter: what is left of the month while it runs, else of the pack.
    public var percentLeft: Int
    /// Under 15% left: amber, and the popover offers a pack.
    public var isLow: Bool
    /// "Monthly plan", "6-month pack".
    public var title: String
    /// The popover's bar under the title: what is left of the month, or of the pack alone.
    public var fraction: Double
    /// Under the popover's bar: "63% left · resets Jan 8"; low, "8% left this month · resets Jan 8".
    public var line: String
    /// The pack's row in the popover beside the month's: "80% left".
    public var packLeft: String?
    public var packFraction: Double?
    /// Models' line: "Monthly plan · 63% left this month".
    public var modelsLine: String

    public static func make(_ plan: PlanState?, now: Date = Date(), timeZone: TimeZone = .current, locale: Locale = .current) -> PlanGlance? {
        guard let plan, plan.hasMonth || plan.pack != nil else { return nil }
        let short = plan.resetsDate.map { PlanWords.shortDay($0, timeZone: timeZone, locale: locale) }
        let until = plan.packUntilText(timeZone: timeZone, locale: locale)
        if plan.hasMonth {
            let month = plan.monthIsUsable(now: now) ? plan.monthPercentLeft ?? 0 : 0
            let pack = plan.pack?.percentLeft
            let usable = plan.packIsUsable(now: now)
            // A month that ran out with a pack still going: the pack carries on, and the meter shows it.
            let left = month == 0 && usable ? pack ?? 0 : month
            let isLow = left < PlanCardWords.lowBelow
            let resets = short.map { (plan.status == .ending ? " · ends " : " · resets ") + $0 } ?? ""
            let line = isLow ? "\(month)% left this month\(resets)" : "\(month)% left\(resets)"
            let models = month == 0
                ? "This month is used up" + (usable ? " · Pack \(pack ?? 0)% left" : "")
                : "Monthly plan · \(month)% left this month"
            return PlanGlance(percentLeft: left, isLow: isLow, title: PlanOffer.monthly.name, fraction: Double(month) / 100, line: line,
                              packLeft: pack.map { "\($0)% left" }, packFraction: pack.map { Double($0) / 100 }, modelsLine: models)
        }
        let left = plan.packIsUsable(now: now) ? plan.pack?.percentLeft ?? 0 : 0
        return PlanGlance(percentLeft: left, isLow: left < PlanCardWords.lowBelow, title: PlanOffer.pack.name, fraction: Double(left) / 100,
                          line: "\(left)% left" + (until.map { " · until \($0)" } ?? ""), packLeft: nil, packFraction: nil,
                          modelsLine: left == 0 ? "Your pack is used up" : "\(PlanOffer.pack.name) · \(left)% left")
    }
}

extension PlanWords {
    /// Models' one line on the plan side: where the plan stands, read from what was last seen. Signed out, it never says a plan is
    /// there.
    public static func modelsLine(_ plan: PlanState?, signedIn: Bool, checking: Bool, now: Date = Date()) -> String {
        guard signedIn else { return signInTitle }
        guard let plan else { return checking ? "Checking your plan…" : couldntCheckTitle }
        if plan.status == .onHold { return "Your payment didn't go through" }
        return PlanGlance.make(plan, now: now)?.modelsLine ?? "You have no plan yet"
    }

    /// The sign-in sheet's last step on a computer where the account has a plan: "Your monthly plan is here. 63% left this month."
    /// Nil with nothing bought: the sheet just closes.
    public static func hereLine(_ plan: PlanState?, now: Date = Date()) -> String? {
        guard let plan else { return nil }
        if plan.hasMonth {
            let left = plan.monthIsUsable(now: now) ? plan.monthPercentLeft ?? 0 : 0
            return "Your monthly plan is here. \(left)% left this month."
        }
        guard let pack = plan.pack else { return nil }
        return "Your 6-month pack is here. \(pack.percentLeft)% left."
    }

    /// The buy sheet's last step: its title and its bar's words, once the purchase is seen.
    public static func boughtWords(
        _ kind: PlanCheckoutKind, plan: PlanState?, timeZone: TimeZone = .current, locale: Locale = .current
    ) -> (title: String, bar: String, fraction: Double) {
        switch kind {
        case .monthly:
            let left = plan?.monthPercentLeft ?? 100
            let resets = plan?.resetsText(timeZone: timeZone, locale: locale).map { " · resets \($0)" } ?? ""
            return ("You're on the monthly plan", "This month · \(left)% left\(resets)", Double(left) / 100)
        case .pack:
            let left = plan?.pack?.percentLeft ?? 100
            let until = plan?.packUntilText(timeZone: timeZone, locale: locale).map { " · until \($0)" } ?? ""
            return ("You have a 6-month pack", "Pack · \(left)% left\(until)", Double(left) / 100)
        }
    }

    /// Whether `now` shows the purchase of `kind` that wasn't there `before`: a month that wasn't running, or a pack that is new or
    /// has more left.
    public static func showsPurchase(_ kind: PlanCheckoutKind, before: PlanState?, now: PlanState?) -> Bool {
        guard let now else { return false }
        switch kind {
        case .monthly:
            return now.hasMonth && before?.hasMonth != true
        case .pack:
            guard let pack = now.pack else { return false }
            guard let was = before?.pack else { return true }
            return pack.percentLeft > was.percentLeft || pack.until != was.until
        }
    }
}

extension PlanUse {
    /// The start sheet's line beside Start: "Runs on your plan · about 6% · 63% left". Each part after the first is left out when it
    /// isn't known.
    public static func startLine(_ kind: Kind, plan: PlanState?, now: Date = Date()) -> String {
        var parts = ["Runs on your plan"]
        guard let plan, let source = source(of: plan, now: now) else { return parts[0] }
        if let (percent, _) = kind.estimate(in: plan) { parts.append(about(percent)) }
        let left = source == .month ? plan.monthPercentLeft : plan.pack?.percentLeft
        if let left { parts.append("\(left)% left") }
        return parts.joined(separator: " · ")
    }
}
