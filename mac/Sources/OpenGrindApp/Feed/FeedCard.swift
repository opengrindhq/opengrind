import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// A post in the feed, always the same shape: the company and level, the month, rounds and who; how it went; up to three of the
/// questions and how many more; the tip's first line; how many found it helpful, and "Practise these". A question's chip opens it,
/// a new question's chip is plain. Round notes stay on the post's own page. Share's review shows the same card.
struct FeedCard: View {
    @Bindable var app: AppModel
    let experience: Experience
    /// Share's preview: the card as it will look, with nothing to click.
    var preview = false
    var open: () -> Void = {}
    @State private var hovering = false

    static let chipsShown = 3

    var body: some View {
        VStack(alignment: .leading, spacing: 9) {
            HStack(alignment: .center, spacing: 11) {
                CompanyTile(name: app.companyName(experience.company), size: 30)
                VStack(alignment: .leading, spacing: 2) {
                    Text(Self.headline(experience, company: app.companyName(experience.company)))
                        .font(.ui(13.5, .semibold))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                    Text(Self.meta(experience))
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                }
                .frame(maxWidth: .infinity, alignment: .leading)
                if !preview, app.isMine(experience.id) { Tag("Yours") }
                if let outcome = Self.outcome(experience.outcome) { Tag(outcome.title, tone: outcome.tone) }
            }
            VStack(alignment: .leading, spacing: 8) {
                chips
                if let tip = Self.tip(experience.notes) {
                    Text("“\(tip)”")
                        .font(.ui(12.5).italic())
                        .foregroundStyle(Palette.label2)
                        .lineLimit(2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                footer
            }
            .padding(.leading, 41)
        }
        .padding(.horizontal, 14)
        .padding(.vertical, 12)
        .background(hovering && !preview ? Palette.raised2 : Palette.raised, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 11, style: .continuous).strokeBorder(hovering && !preview ? Palette.line2 : Palette.line, lineWidth: 1))
        .contentShape(RoundedRectangle(cornerRadius: 11, style: .continuous))
        .onHover { hovering = $0 }
        .onTapGesture { if !preview { open() } }
        .accessibilityElement(children: .contain)
        .accessibilityAddTraits(preview ? [] : .isButton)
    }

    // MARK: The questions

    /// A question as its chip shows it: a catalog one by id, a new one by its words.
    struct ChipItem: Hashable {
        var id: String?
        var title: String
    }

    /// Every question once, in round order.
    static func chipItems(_ experience: Experience, title: (String) -> String) -> [ChipItem] {
        var items: [ChipItem] = []
        for ref in experience.rounds.sorted(by: { $0.position < $1.position }).flatMap(\.questions) {
            let item: ChipItem
            if let id = ref.id {
                item = ChipItem(id: id, title: title(id))
            } else if let words = ref.title ?? ref.description, !words.isEmpty {
                item = ChipItem(id: nil, title: words)
            } else {
                continue
            }
            if !items.contains(item) { items.append(item) }
        }
        return items
    }

    private var items: [ChipItem] {
        Self.chipItems(experience) { app.entry($0)?.title ?? $0 }
    }

    @ViewBuilder private var chips: some View {
        let all = items
        if !all.isEmpty {
            WrappingRow(spacing: 6) {
                ForEach(Array(all.prefix(Self.chipsShown).enumerated()), id: \.offset) { _, item in
                    QuestionChip(item: item, preview: preview) { if let id = item.id { app.openQuestion(id) } }
                }
                if all.count > Self.chipsShown {
                    Text("+\(all.count - Self.chipsShown)")
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.label3)
                        .padding(.horizontal, 9)
                        .frame(height: 24)
                        .overlay(Capsule().strokeBorder(Palette.line2, lineWidth: 1))
                        .help(all.dropFirst(Self.chipsShown).map(\.title).joined(separator: ", "))
                }
            }
        }
    }

    // MARK: The foot

    private var practiseCount: Int { Set(experience.questionIDs.filter { app.entry($0) != nil }).count }

    @ViewBuilder private var footer: some View {
        let helpful = experience.helpful
        let practise = practiseCount
        if helpful > 0 || practise > 0 {
            HStack(spacing: 6) {
                if helpful > 0 {
                    Label("\(helpful) helpful", systemImage: "hand.thumbsup")
                        .labelStyle(TightLabel())
                        .foregroundStyle(Palette.label3)
                }
                if helpful > 0 && practise > 0 { Text("·").foregroundStyle(Palette.glyph3) }
                if practise > 0 {
                    Button { app.practise(experience) } label: {
                        Text("Practise \(practise == 1 ? "this one" : "these \(practise)")").foregroundStyle(Palette.accentText)
                    }
                    .buttonStyle(.plain)
                    .disabled(preview)
                }
            }
            .font(.ui(12))
        }
    }

    // MARK: The words

    /// "Acme · Software engineer L4": the role and the level, either alone, or the company only.
    static func headline(_ experience: Experience, company: String) -> String {
        let role = experience.role?.trimmingCharacters(in: .whitespaces) ?? ""
        let level = experience.level?.trimmingCharacters(in: .whitespaces) ?? ""
        // A ladder's level often names the role already ("Software Engineer III"): then it's said once.
        let saysRole = !role.isEmpty && level.localizedCaseInsensitiveContains(role)
        let rank = (saysRole ? [level] : [role, level]).filter { !$0.isEmpty }.joined(separator: " ")
        return rank.isEmpty ? company : "\(company) · \(rank)"
    }

    /// "Dec 2026 · 3 rounds · Anonymous".
    static func meta(_ experience: Experience) -> String {
        [Ago.dated(experience.date, precision: "month"), experience.roundCountText, experience.name ?? "Anonymous"].joined(separator: " · ")
    }

    static func outcome(_ raw: String?) -> (title: String, tone: Tag.Tone)? {
        switch raw {
        case "offer": ("Offer", .positive)
        case "rejected": ("No offer", .neutral)
        case "waiting": ("Waiting", .warning)
        case "withdrew": ("Withdrew", .neutral)
        default: nil
        }
    }

    /// The tip's first line.
    static func tip(_ notes: String?) -> String? {
        notes?.split(whereSeparator: \.isNewline).lazy.map { $0.trimmingCharacters(in: .whitespaces) }.first { !$0.isEmpty }
    }
}

/// A question on a card: a catalog one opens its page; a new one is plain.
private struct QuestionChip: View {
    let item: FeedCard.ChipItem
    let preview: Bool
    let action: () -> Void
    @State private var hovering = false

    var body: some View {
        if item.id == nil || preview {
            face(link: false)
        } else {
            Button(action: action) { face(link: true) }
                .buttonStyle(.plain)
                .onHover { hovering = $0 }
                .help("Open \(item.title)")
        }
    }

    private func face(link: Bool) -> some View {
        Text(item.title)
            .font(.ui(12, .medium))
            .foregroundStyle(link && hovering ? Palette.accentText : item.id == nil ? Palette.label2 : Palette.label)
            .lineLimit(1)
            .truncationMode(.tail)
            .frame(maxWidth: 200)
            .padding(.horizontal, 10)
            .frame(height: 24)
            .background(link && hovering ? Palette.accentTint : Palette.panel, in: Capsule())
            .overlay(Capsule().strokeBorder(item.id == nil ? Palette.line2 : link && hovering ? Palette.accentRing : Palette.line2,
                                            style: StrokeStyle(lineWidth: 1, dash: item.id == nil ? [3, 2.5] : [])))
            .fixedSize()
    }
}

/// An icon and its words, closer than the system's label puts them.
private struct TightLabel: LabelStyle {
    func makeBody(configuration: Configuration) -> some View {
        HStack(spacing: 4) {
            configuration.icon.font(.ui(10.5))
            configuration.title
        }
    }
}
