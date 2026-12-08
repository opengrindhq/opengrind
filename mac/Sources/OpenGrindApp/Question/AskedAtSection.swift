import OpenGrindSession
import SwiftUI

/// The companies read for one question. Kept with the question's id, so a step to the next one shows nothing until its own are read.
struct AskedAtRead {
    let question: String
    let companies: [CatalogRepository.CompanyFact]
}

/// Which companies asked a story or a card, which have no Asked at tab. Reads as the rows beside it do, and is nothing at all when no company did.
struct AskedAtSection: View {
    /// What is around it: the side column of a page, or a card's panel.
    enum Place { case side, card }

    let app: AppModel
    let id: String
    let read: AskedAtRead?
    var place = Place.side
    /// The question whose whole list is showing, so a step to the next starts short again.
    @State private var showsAllOf: String?

    var body: some View {
        let companies = read?.question == id ? read?.companies ?? [] : []
        if !companies.isEmpty {
            let short = Array(companies.prefix(ShortList.count(of: companies.count, short: QuestionListOrder.shortCount)))
            VStack(alignment: .leading, spacing: 8) {
                heading
                VStack(alignment: .leading, spacing: 0) {
                    ForEach(showsAllOf == id ? companies : short) { row($0) }
                    if short.count < companies.count {
                        Button(showsAllOf == id ? "Show fewer" : "Show all \(companies.count)") {
                            withAnimation(.easeOut(duration: 0.18)) { showsAllOf = showsAllOf == id ? nil : id }
                        }
                        .buttonStyle(.plain)
                        .font(.ui(12, .medium))
                        .foregroundStyle(Palette.accentText)
                        .padding(.top, 5)
                    }
                }
            }
        }
    }

    @ViewBuilder private var heading: some View {
        switch place {
        case .side: SectionLabel("Asked at")
        case .card: Text("ASKED AT").font(.mono(10, .medium)).tracking(0.8).foregroundStyle(Palette.label3)
        }
    }

    private func row(_ company: CatalogRepository.CompanyFact) -> some View {
        SideLink {
            app.open(.company(company.id))
        } label: {
            Text(company.name)
                .font(place == .card ? .ui(13.5) : .ui(12.5))
                .foregroundStyle(Palette.label)
                .lineLimit(1)
                .help(company.name)
        }
    }
}
