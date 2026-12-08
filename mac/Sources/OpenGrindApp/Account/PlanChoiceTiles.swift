import OpenGrindSession
import SwiftUI

/// The monthly plan and the 6-month pack side by side, each with its price and what it gives. Shown read-only (signed out), with
/// Choose on each (Account, no plan yet), or with the buy sheet's own buttons.
struct PlanChoiceTiles: View {
    enum Buttons { case none, choose, buy }

    let buttons: Buttons
    var choose: (PlanCheckoutKind) -> Void = { _ in }

    var body: some View {
        HStack(alignment: .top, spacing: 12) {
            ForEach(PlanOffer.all) { offer in
                PlanOfferTile(offer: offer, buttons: buttons) { choose(offer.kind) }
            }
        }
    }
}

/// One offer: "Monthly plan", "$20 a month", its two lines, and its button.
struct PlanOfferTile: View {
    let offer: PlanOffer
    let buttons: PlanChoiceTiles.Buttons
    let action: () -> Void

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        VStack(alignment: .leading, spacing: 0) {
            Text(offer.name)
                .font(.ui(13, .semibold))
                .foregroundStyle(Palette.label)
            HStack(alignment: .firstTextBaseline, spacing: 6) {
                Text(offer.price)
                    .display(28, .bold)
                    .foregroundStyle(Palette.label)
                Text(offer.per)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label3)
            }
            .padding(.top, 4)
            VStack(alignment: .leading, spacing: 5) {
                ForEach(offer.bullets, id: \.self) { bullet in
                    HStack(alignment: .firstTextBaseline, spacing: 8) {
                        Image(systemName: "checkmark")
                            .font(.ui(10, .bold))
                            .foregroundStyle(Palette.accentText)
                        Text(bullet)
                            .font(.ui(12.5))
                            .foregroundStyle(Palette.label2)
                            .fixedSize(horizontal: false, vertical: true)
                    }
                }
            }
            .padding(.top, 8)
            Spacer(minLength: 0)
            switch buttons {
            case .none:
                EmptyView()
            case .choose:
                Button(action: action) { Text("Choose").frame(maxWidth: .infinity) }
                    .buttonStyle(.opengrind(.secondary, .medium))
                    .padding(.top, 12)
            case .buy:
                Button(action: action) { Text(offer.buyTitle).frame(maxWidth: .infinity) }
                    .buttonStyle(.opengrind(offer.kind == .monthly ? .primary : .secondary, .medium))
                    .padding(.top, 14)
            }
        }
        .padding(14)
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .background(Palette.card, in: shape)
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
        .accessibilityElement(children: .contain)
    }
}
