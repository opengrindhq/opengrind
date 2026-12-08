import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// Step 3: one optional tip, the post exactly as the feed will show it, anonymous unless a name is chosen, and a closed fold for the
/// exact day and the location.
struct ShareReviewStep: View {
    @Bindable var app: AppModel
    @Binding var draft: ShareDraft
    @State private var showsDetails = false

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            ShareLabel("One tip for the next person", optional: true)
            PromptedField("What they cared about, what you'd do differently…", text: $draft.notes,
                          prompt: "What they cared about, what you'd do differently…", axis: .vertical, newlineOnReturn: true)
                .lineLimit(2...5)
                .padding(.top, 9)
            ShareLabel("This is how it will look")
                .padding(.top, 24)
            FeedCard(app: app, experience: ShareFlow.experience(from: draft, id: 0), preview: true)
                .padding(.top, 9)
            name.padding(.top, 14)
            Hairline().padding(.top, 18)
            details
        }
        .onAppear { showsDetails = draft.precision == "day" || !draft.location.trimmingCharacters(in: .whitespaces).isEmpty }
    }

    // MARK: The name

    private var accountName: String { app.account?.githubName ?? "" }

    @ViewBuilder private var name: some View {
        if draft.anonymous {
            HStack(spacing: 6) {
                Text("Show as \(Text("Anonymous").fontWeight(.semibold))")
                    .font(.ui(13))
                    .foregroundStyle(Palette.label)
                Spacer(minLength: 12)
                Button("Use my name instead") {
                    draft.anonymous = false
                    if draft.shownName.trimmingCharacters(in: .whitespaces).isEmpty { draft.shownName = accountName }
                }
                .buttonStyle(.plain)
                .font(.ui(12.5, .medium))
                .foregroundStyle(Palette.accentText)
            }
        } else {
            HStack(spacing: 10) {
                Text("Show as").font(.ui(13)).foregroundStyle(Palette.label)
                PromptedField(accountName.isEmpty ? "A name" : accountName, text: $draft.shownName, prompt: accountName.isEmpty ? "A name" : accountName)
                    .frame(width: 220)
                Spacer(minLength: 12)
                Button("Stay anonymous") { draft.anonymous = true }
                    .buttonStyle(.plain)
                    .font(.ui(12.5, .medium))
                    .foregroundStyle(Palette.accentText)
            }
        }
    }

    // MARK: More details

    private var details: some View {
        VStack(alignment: .leading, spacing: 12) {
            Button {
                withAnimation(.easeOut(duration: 0.18)) { showsDetails.toggle() }
            } label: {
                HStack(spacing: 7) {
                    Image(systemName: "chevron.right")
                        .font(.ui(9.5, .bold))
                        .rotationEffect(.degrees(showsDetails ? 90 : 0))
                        .foregroundStyle(Palette.label3)
                    Text("More details").font(.ui(13, .medium)).foregroundStyle(Palette.label)
                    Text("the exact day and the location, if you want them on the post")
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                    Spacer()
                }
                .frame(height: 36)
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            if showsDetails {
                VStack(alignment: .leading, spacing: 14) {
                    VStack(alignment: .leading, spacing: 8) {
                        ShareLabel("Exact day", optional: true)
                        HStack(spacing: 8) {
                            ShareChip(title: draft.precision == "day" ? "Exact day" : "Add the exact day", isOn: draft.precision == "day",
                                      systemImage: draft.precision == "day" ? "checkmark" : "calendar") {
                                draft.precision = draft.precision == "day" ? "month" : "day"
                                if draft.precision == "day" { draft.date = min(draft.date, Date()) }
                            }
                            if draft.precision == "day" {
                                Dropdown(title: "Day", items: dayItems, selection: day, listWidth: 90, filterable: false, identifier: "Share day",
                                         onChoose: setDay)
                                Text(monthName).font(.ui(13)).foregroundStyle(Palette.label2)
                            }
                        }
                    }
                    VStack(alignment: .leading, spacing: 8) {
                        ShareLabel("Location", optional: true)
                        PromptedField("City, or Remote", text: $draft.location, prompt: "City, or Remote")
                            .frame(width: 260)
                    }
                }
                .padding(.leading, 17)
                .padding(.bottom, 4)
                .transition(.opacity)
            }
        }
        .padding(.top, 4)
    }

    private var day: Int { ShareFlow.utc.component(.day, from: draft.date) }

    private var monthName: String {
        let parts = ShareFlow.utc.dateComponents([.year, .month], from: draft.date)
        let name = DateFormatter().monthSymbols[(parts.month ?? 1) - 1]
        return "\(name) \(parts.year ?? 0)"
    }

    private var dayItems: [DropdownItem<Int>] {
        let utc = ShareFlow.utc
        let parts = utc.dateComponents([.year, .month], from: draft.date)
        let first = utc.date(from: DateComponents(year: parts.year, month: parts.month, day: 1)) ?? Date()
        let count = utc.range(of: .day, in: .month, for: first)?.count ?? 31
        return (1...count).map { day in
            let date = utc.date(from: DateComponents(year: parts.year, month: parts.month, day: day)) ?? Date()
            return DropdownItem(id: day, title: String(day), isEnabled: date <= Date())
        }
    }

    private func setDay(_ day: Int) {
        var parts = ShareFlow.utc.dateComponents([.year, .month], from: draft.date)
        parts.day = day
        guard let date = ShareFlow.utc.date(from: parts) else { return }
        draft.date = min(date, Date())
    }
}
