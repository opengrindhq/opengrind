import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// After Share: thanks, what happens next, what the post adds (from the post itself), and the way back to practice.
struct ShareDoneView: View {
    @Bindable var app: AppModel
    let post: Experience

    var body: some View {
        let adds = ShareFlow.adds(post)
        let company = app.companyName(post.company)
        ScrollView {
            VStack(spacing: 0) {
                Image(systemName: "checkmark.circle.fill")
                    .font(.ui(34, .regular))
                    .foregroundStyle(Palette.positive)
                Text("Thanks, it's on its way")
                    .display(22, .bold)
                    .foregroundStyle(Palette.label)
                    .padding(.top, 12)
                Text("We'll tell you when it's live, usually within the hour.")
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .padding(.top, 5)
                VStack(alignment: .leading, spacing: 10) {
                    ShareLabel("What your post adds")
                    if adds.asked > 0 {
                        line("chart.line.uptrend.xyaxis", Palette.positive,
                             "\(Format.count(adds.asked, "question")) \(adds.asked == 1 ? "gets" : "get") a new “asked at \(company)”")
                    }
                    if adds.new > 0 {
                        line("plus", Palette.accentText,
                             "\(Format.count(adds.new, "new question")) \(adds.new == 1 ? "goes" : "go") to the catalog for review")
                    }
                    line("person.2", Palette.label2, "Shows on \(company)'s page and in the feed")
                }
                .padding(.horizontal, 16)
                .padding(.vertical, 14)
                .frame(width: 420, alignment: .leading)
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 11, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                .padding(.top, 22)
                HStack(spacing: 8) {
                    if adds.asked > 0 {
                        Button("Practise what you were asked") { app.practise(post) }
                            .buttonStyle(.opengrind(.primary, .medium))
                    }
                    Button("See your post") {
                        app.go(.feed)
                        app.open(.experience(app.currentPostID(post.id)))
                    }
                    .buttonStyle(.opengrind(adds.asked > 0 ? .secondary : .primary, .medium))
                }
                .padding(.top, 20)
            }
            .frame(maxWidth: .infinity)
            .padding(.horizontal, Metrics.pageMargin)
            .padding(.top, 96)
            .padding(.bottom, 40)
        }
    }

    private func line(_ symbol: String, _ tint: Color, _ text: String) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 9) {
            Image(systemName: symbol)
                .font(.ui(12, .semibold))
                .foregroundStyle(tint)
                .frame(width: 16)
            Text(text)
                .font(.ui(13))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
        }
    }
}
