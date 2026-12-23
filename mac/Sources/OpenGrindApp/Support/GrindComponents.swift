import AppKit
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

// The pieces the catalog screens share (Home, Explore, Question, Lists, Companies, Feed, Share),
// in the Signal look (docs/mac/ui.md): status circles, tier and status tags, progress, company
// tiles, the page header with its back button, cards and stats.

/// Your status on a question: an empty ring, half filled (attempted), a tick (solved), a
/// dashed ring for a question seen in interviews and not written up.
struct StatusGlyph: View {
    let status: QuestionStatus
    var reported = false
    var size: CGFloat = 16
    /// What it stands for, when that isn't the status: a story written, a card known.
    var label: String?

    var body: some View {
        ZStack {
            if reported {
                Circle().strokeBorder(Palette.glyph3, style: StrokeStyle(lineWidth: 1.5, dash: [2.5, 2]))
            } else {
                switch status {
                case .none:
                    Circle().strokeBorder(Palette.glyph3, lineWidth: 1.5)
                case .attempted:
                    Circle().strokeBorder(Palette.warning, lineWidth: 1.5)
                    // Filled on the left, as Explore's table draws it.
                    Circle().trim(from: 0.25, to: 0.75).fill(Palette.warning)
                case .solvedWithHelp:
                    Circle().fill(Palette.positive.opacity(0.55))
                    Image(systemName: "checkmark").font(.system(size: size * 0.5, weight: .bold)).foregroundStyle(Palette.panel)
                case .solved:
                    Circle().fill(Palette.positive)
                    Image(systemName: "checkmark").font(.system(size: size * 0.5, weight: .bold)).foregroundStyle(Palette.panel)
                }
            }
        }
        .frame(width: size, height: size)
        .help(label ?? (reported ? "Seen in interviews, not written up yet" : status.title))
        .accessibilityLabel(label ?? (reported ? "No write-up yet" : status.title))
    }
}

/// "With AI": a Codebase format, or a question offering one, where an assistant is in the room. Violet, with the
/// sparkles, on the question page's formats and on list rows. `short` says just "AI", beside the name of a session an AI runs.
struct WithAIMark: View {
    var compact = false
    var short = false
    var help = "An AI assistant is in the room, as in the AI-assisted rounds"

    var body: some View {
        HStack(spacing: 3) {
            Image(systemName: "sparkles").font(.ui(compact ? 8.5 : 9.5, .semibold))
            if !compact { Text(short ? "AI" : "With AI").font(.ui(10.5, .semibold)) }
        }
        .foregroundStyle(Palette.violet)
        .padding(.horizontal, compact ? 4 : 6)
        .frame(height: 18)
        .background(Palette.violetFill, in: RoundedRectangle(cornerRadius: 4, style: .continuous))
        .fixedSize()
        .help(help)
        .accessibilityLabel("With AI")
    }
}

/// A small filled or outlined label: Core, Stretch, No write-up yet, Yours, New, Variant.
struct Tag: View {
    enum Tone { case accent, neutral, warning, positive, outlineWarning, outlineAccent }
    let text: String
    var tone: Tone = .neutral
    /// A tag of someone's own words, which can be longer than the room it has. The rest are a word or two and never give up any.
    var truncates = false

    init(_ text: String, tone: Tone = .neutral, truncates: Bool = false) {
        self.text = text
        self.tone = tone
        self.truncates = truncates
    }

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 4, style: .continuous)
        Text(text)
            .font(.ui(10.5, .semibold))
            .lineLimit(1)
            .fixedSize(horizontal: !truncates, vertical: true)
            .foregroundStyle(foreground)
            .padding(.horizontal, 6)
            .frame(height: 18)
            .background(fill, in: shape)
            .overlay {
                if tone == .outlineWarning || tone == .outlineAccent { shape.strokeBorder(foreground, lineWidth: 1) }
            }
    }

    private var foreground: Color {
        switch tone {
        case .accent, .outlineAccent: Palette.accentText
        case .neutral: Palette.label2
        case .warning, .outlineWarning: Palette.warning
        case .positive: Palette.positive
        }
    }

    private var fill: Color {
        switch tone {
        case .accent: Palette.accentTint
        case .neutral: Palette.fill
        case .warning: Palette.warningFill
        case .positive: Palette.positiveFill
        case .outlineWarning, .outlineAccent: .clear
        }
    }
}

/// The question's catalog status as a tag: only "No write-up yet". Verified and Reviewed show nothing.
struct QuestionStatusTag: View {
    let status: String

    var body: some View {
        switch status {
        case "reported": Tag("No write-up yet", tone: .outlineWarning)
        default: EmptyView()
        }
    }
}

struct TierTag: View {
    let tier: CatalogLists.Tier
    var body: some View {
        Tag(tier == .core ? "Core" : "Stretch", tone: tier == .core ? .accent : .neutral)
    }
}

/// A 5 pt bar in the brand gradient (list and goal progress).
struct FillBar: View {
    let value: Double
    var height: CGFloat = 5

    var body: some View {
        GeometryReader { proxy in
            ZStack(alignment: .leading) {
                Capsule().fill(Palette.fillStrong)
                Capsule().fill(Palette.brandGradient).frame(width: max(0, min(1, value)) * proxy.size.width)
            }
        }
        .frame(height: height)
        .accessibilityValue("\(Int((value * 100).rounded())) percent")
    }
}

/// A ring that fills clockwise, for pinned lists in the sidebar.
struct ProgressRing: View {
    let value: Double
    var size: CGFloat = 14
    var line: CGFloat = 2.5

    var body: some View {
        ZStack {
            Circle().stroke(Palette.line2, lineWidth: line)
            Circle().trim(from: 0, to: max(0, min(1, value))).stroke(Palette.accent, style: StrokeStyle(lineWidth: line, lineCap: .round))
                .rotationEffect(.degrees(-90))
        }
        .frame(width: size, height: size)
    }
}

/// A section's title, the same on every section's first page, and under it one line about the page when there is something to say.
struct ScreenTitle: View {
    let title: String
    var subtitle: String?

    var body: some View {
        VStack(alignment: .leading, spacing: 5) {
            Text(title)
                .display(26, .bold)
                .foregroundStyle(Palette.label)
            if let subtitle, !subtitle.isEmpty {
                Text(subtitle)
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .frame(maxWidth: 720, alignment: .leading)
                    .fixedSize(horizontal: false, vertical: true)
            }
        }
        .accessibilityElement(children: .combine)
        .accessibilityAddTraits(.isHeader)
    }
}

/// How far along a list is: a ring and "45 of 150 done", the same on Home and on a list's page.
struct ProgressSummary: View {
    let done: Int
    let total: Int
    var ringSize: CGFloat = 40

    var body: some View {
        HStack(spacing: 10) {
            ProgressRing(value: HomeProgress.fraction(done, of: total), size: ringSize, line: 5)
            Text("\(Text("\(done.formatted()) of \(total.formatted())").fontWeight(.semibold).foregroundStyle(Palette.label)) done")
                .font(.ui(13)).monospacedDigit().foregroundStyle(Palette.label2)
        }
        .fixedSize()
        .accessibilityElement(children: .combine)
    }
}

/// A session's Delete on its row, in the slot `Slot` holds for it inside the row's own button: a button can't sit inside a button.
/// Always there, quiet until the row is hovered, as a company row's pin is.
struct RowDeleteButton: View {
    /// A clear space the size of the button, laid out in the row.
    struct Slot: View {
        var body: some View { Color.clear.frame(width: RowDeleteButton.size, height: RowDeleteButton.size) }
    }

    static let size: CGFloat = 28
    /// From the slot to the row's trailing edge: the chevron, the gap before it and the row's padding.
    static let trailing: CGFloat = 10 + 16 + 14
    let hovering: Bool
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            Image(systemName: "trash")
                .font(.ui(12.5))
                .foregroundStyle(hovering ? Palette.label2 : Palette.glyph3)
                .frame(width: Self.size, height: Self.size)
                .contentShape(Rectangle())
        }
        .buttonStyle(HoverLift())
        .help("Delete this session")
        .accessibilityLabel("Delete this session")
        .padding(.trailing, Self.trailing)
    }
}

/// Pin or unpin a list or a company: the same control on every page that has one.
struct PinButton: View {
    let isPinned: Bool
    let name: String
    /// On the page's right edge, where its words line up with what's under it.
    var flush: Edge.Set = []
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            Label(isPinned ? "Pinned" : "Pin", systemImage: isPinned ? "pin.fill" : "pin")
        }
        .buttonStyle(.opengrind(.ghost, .small, flush: flush))
        .help(isPinned ? "Unpin from the sidebar" : "Pin to the sidebar")
        .accessibilityLabel(isPinned ? "Unpin \(name)" : "Pin \(name)")
    }
}

/// Copy link: the page on screen's address on the web, which opens the app where it is installed and the page where it isn't. A company's
/// link names the role and level chosen when it is pressed.
struct CopyLinkButton: View {
    @Bindable var app: AppModel
    @State private var copied = false

    var body: some View {
        Button {
            guard let page = app.pageLink else { return }
            NSPasteboard.general.clearContents()
            NSPasteboard.general.setString(page.webAddress, forType: .string)
            copied = true
            Task {
                try? await Task.sleep(for: .seconds(1.5))
                copied = false
            }
        } label: {
            Label(copied ? "Copied" : "Copy link", systemImage: copied ? "checkmark" : "link")
        }
        .buttonStyle(.opengrind(.ghost, .small))
        .help("Copy a link to this page")
    }
}

/// A company's monogram on a soft tile: the first letter of its name.
struct CompanyTile: View {
    let name: String
    var size: CGFloat = 26

    var body: some View {
        Text(String(name.first.map(String.init) ?? "?").uppercased())
            .font(.ui(size * 0.46, .bold))
            .foregroundStyle(Palette.label2)
            .frame(width: size, height: size)
            .background(Palette.raised2, in: RoundedRectangle(cornerRadius: size * 0.27, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: size * 0.27, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            .accessibilityHidden(true)
    }
}

/// A raised card on a panel.
extension View {
    func card(padding: CGFloat = 16, radius: CGFloat = 10) -> some View {
        self.padding(padding)
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: radius, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: radius, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

/// "TIMES · 12 MO" over "48".
struct Stat: View {
    let label: String
    let value: String
    var size: CGFloat = 26

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            SectionLabel(label)
            Text(value).display(size, .bold).foregroundStyle(Palette.label).monospacedDigit()
        }
    }
}

/// The top row of a page in the library: the way back when there is one, the title, and actions
/// on the right. It sits in the window's toolbar row, inside the panel.
///
/// Over the page and opaque: on macOS 26 a scroll view laid out under this row reaches up under
/// the toolbar for its edge effect. Drawn below it, the row lost its clicks to the scroll view
/// and its back button vanished under the content as soon as the page scrolled.
struct PageHeader<Actions: View>: View {
    @Bindable var app: AppModel
    var title: String?
    var background: Color
    @ViewBuilder var actions: Actions

    init(app: AppModel, title: String? = nil, background: Color = Palette.panel,
         @ViewBuilder actions: () -> Actions = { EmptyView() }) {
        self.app = app
        self.title = title
        self.background = background
        self.actions = actions()
    }

    var body: some View {
        HStack(spacing: 10) {
            if app.canGoBack {
                BackButton(app: app)
            }
            if app.randomRound != nil {
                Rectangle().fill(Palette.line2).frame(width: 1, height: 16).padding(.horizontal, 2)
                Button { app.openAnotherRandomQuestion() } label: { RandomLabel(title: "Another random question") }
                    .buttonStyle(.secondary)
            }
            if let title {
                // A plain title, as a real window's: a double-click on it goes to the row behind.
                Text(title).font(.ui(13, .semibold)).foregroundStyle(Palette.label)
                    .allowsHitTesting(false)
            }
            Spacer(minLength: 8)
            if app.pageLink != nil { CopyLinkButton(app: app) }
            actions
        }
        .padding(.horizontal, Metrics.pageMargin)
        .frame(maxWidth: .infinity, alignment: .leading)
        .titleBarRow(height: Metrics.toolbarHeight - Metrics.gutter, fill: background)
        .zIndex(1)
    }
}

/// "‹ Amazon": Back (⌘[, in the Go menu), named for the place it returns to.
struct BackButton: View {
    @Bindable var app: AppModel

    var body: some View {
        BackLink(title: app.backTitle, shortcut: "⌘[") { app.back() }
    }
}

/// How every way back looks and reads: "‹ Amazon", named for where it goes. The report and a
/// practice attempt, which have their own top row, use it too.
struct BackLink: View {
    let title: String
    var shortcut: String?
    /// A room's top row is shared with its title, phases and Finish: there the name takes what the row can give it.
    var compresses = false
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            HStack(spacing: 5) {
                Image(systemName: "chevron.left").font(.ui(11, .bold))
                if compresses {
                    Text(title).lineLimit(1).truncationMode(.tail)
                } else {
                    Text(title)
                        .lineLimit(1)
                        .truncationMode(.tail)
                        // As wide as the name, up to a long question's title.
                        .frame(maxWidth: 380, alignment: .leading)
                        .fixedSize(horizontal: true, vertical: false)
                }
            }
        }
        .buttonStyle(.opengrind(.ghost, flush: .leading))
        .help("Back to \(title)" + (shortcut.map { " (\($0))" } ?? ""))
        .accessibilityLabel("Back to \(title)")
    }
}

/// How long ago, in the one way the app says it: "Today", "11 days ago", "Last month", "3 months ago".
enum Ago {
    /// For a date only known to the month, such as "last asked": whole calendar months in UTC.
    static func month(_ date: Date?, now: Date = Date()) -> String {
        guard let date, date > .distantPast else { return "Not known" }
        return months(monthsBetween(date, now))
    }

    /// For a date known to the day. Past a month it reads as `month` does.
    static func day(_ date: Date?, now: Date = Date(), calendar: Calendar = .current) -> String {
        guard let date, date > .distantPast else { return "Not known" }
        let days = calendar.dateComponents([.day], from: calendar.startOfDay(for: date), to: calendar.startOfDay(for: now)).day ?? 0
        switch days {
        case ..<1: return "Today"
        case 1: return "Yesterday"
        case 2..<30: return "\(days) days ago"
        case 30..<60: return months(1)
        default: return months(days / 30)
        }
    }

    /// A sighting or an interview, at the precision its date is known to.
    static func at(_ date: Date, precision: String, now: Date = Date(), calendar: Calendar = .current) -> String {
        precision == "day" ? day(localDay(ofUTC: date, in: calendar), now: now, calendar: calendar) : month(date, now: now)
    }

    /// A date known only to the day is stored as midnight UTC. It is that calendar day wherever you read it, so it becomes the same day here.
    private static func localDay(ofUTC date: Date, in calendar: Calendar) -> Date {
        var utc = Calendar(identifier: .gregorian)
        utc.timeZone = TimeZone(identifier: "UTC")!
        let day = utc.dateComponents([.year, .month, .day], from: date)
        return calendar.date(from: day) ?? date
    }

    /// The words for a count of whole months back.
    static func months(_ back: Int) -> String {
        switch back {
        case ..<1: "This month"
        case 1: "Last month"
        case 2..<24: "\(back) months ago"
        default: "\(back / 12) years ago"
        }
    }

    /// Whole calendar months from `date` to `now`, in UTC.
    private static func monthsBetween(_ date: Date, _ now: Date) -> Int {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        let a = calendar.dateComponents([.year, .month], from: date)
        let b = calendar.dateComponents([.year, .month], from: now)
        return ((b.year ?? 0) - (a.year ?? 0)) * 12 + (b.month ?? 0) - (a.month ?? 0)
    }

    /// A sighting's or an interview's date at its precision, for a tooltip: "30 Oct 2026", "Oct 2026", "Q4 2026".
    static func dated(_ date: Date, precision: String) -> String {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        let c = calendar.dateComponents([.year, .month, .day], from: date)
        let month = DateFormatter().shortMonthSymbols[(c.month ?? 1) - 1]
        switch precision {
        case "day": return "\(c.day ?? 1) \(month) \(c.year ?? 0)"
        case "quarter": return "Q\(((c.month ?? 1) - 1) / 3 + 1) \(c.year ?? 0)"
        default: return "\(month) \(c.year ?? 0)"
        }
    }
}

/// An empty state inside a page: a glyph, a line, maybe an action.
struct EmptyNote<Action: View>: View {
    let systemImage: String
    let title: String
    let message: String
    @ViewBuilder var action: Action

    init(systemImage: String, title: String, message: String, @ViewBuilder action: () -> Action = { EmptyView() }) {
        self.systemImage = systemImage
        self.title = title
        self.message = message
        self.action = action()
    }

    var body: some View {
        VStack(spacing: 10) {
            Image(systemName: systemImage)
                .font(.ui(18))
                .foregroundStyle(Palette.label2)
                .frame(width: 42, height: 42)
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 11, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
            Text(title).font(.ui(14, .semibold)).foregroundStyle(Palette.label)
            Text(message).font(.ui(12.5)).foregroundStyle(Palette.label2).multilineTextAlignment(.center).frame(maxWidth: 360)
            action.padding(.top, 4)
        }
        .padding(.vertical, 28)
        .frame(maxWidth: .infinity)
    }
}

/// The one empty state for a catalog with no questions at all (the first update hasn't arrived), on Home and Explore.
struct NoQuestionsYet: View {
    var body: some View {
        EmptyNote(systemImage: "tray", title: "No questions on this Mac yet", message: "They arrive with the first update.")
            .frame(maxWidth: .infinity)
            .padding(.top, 40)
    }
}
