import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// What a report page is about, as the tag at the top of its header says it.
enum PageKind: String, CaseIterable, Hashable {
    case interview, practice, learn, assessment, progress

    /// The tag's word, in capitals.
    var tag: String {
        switch self {
        case .interview: "INTERVIEW"
        case .practice: "PRACTICE"
        case .learn: "LEARN"
        case .assessment: "ASSESSMENT"
        case .progress: "PROGRESS"
        }
    }

    var symbol: String {
        switch self {
        case .interview: SessionKindTiles.symbol(.interview)
        case .practice: SessionKindTiles.symbol(.practice)
        case .learn: SessionKindTiles.symbol(.learn)
        case .assessment: "timer"
        case .progress: "chart.line.uptrend.xyaxis"
        }
    }
}

/// The top of every report page: the kind's tag and the date, the title, then the difficulty and the facts (language, time used,
/// mode, interviewer) on one line.
///
///     ReportHeader(kind: .interview, date: document.startedAt, title: document.problem.title,
///                difficulty: document.problem.difficulty, facts: ["Python 3", "44 of 45 min", "Voice"])
///
/// `lead` is a line above the title ("Random interview. The problem was"). Leave out what a page doesn't have: no date, no
/// difficulty, no facts.
struct ReportHeader: View {
    let kind: PageKind
    var date: Date? = nil
    let title: String
    var lead: String? = nil
    var difficulty: Difficulty? = nil
    var facts: [String] = []

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 10) {
                PageTag(kind: kind)
                if let date {
                    Text(Format.longDateTime(date))
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label3)
                }
            }
            if let lead {
                Text(lead)
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .padding(.top, 10)
            }
            Text(title)
                .display(36, .bold)
                .foregroundStyle(Palette.label)
                .textSelection(.enabled)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 8)
            if difficulty != nil || !facts.isEmpty {
                HStack(spacing: 10) {
                    if let difficulty { DifficultyPill(difficulty: difficulty) }
                    if !facts.isEmpty { middotted(facts) }
                }
                .font(.ui(13))
                .padding(.top, 12)
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }
}

/// The kind's tag: its symbol and word in a quiet outlined pill, as `KindTag` draws a History row's.
struct PageTag: View {
    let kind: PageKind

    var body: some View {
        HStack(spacing: 4) {
            Image(systemName: kind.symbol).font(.ui(9, .semibold))
            Text(kind.tag).font(.ui(9.5, .semibold)).tracking(0.6)
        }
        .foregroundStyle(Palette.label2)
        .padding(.horizontal, 6)
        .frame(height: 18)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 5, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
        .accessibilityLabel(kind.tag.capitalized)
    }
}
