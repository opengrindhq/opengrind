import OpenGrindSession
import SwiftUI

/// A plan bar: what is left of the month or a pack, in the brand gradient, amber when low, with a visible track even when empty.
struct PlanBar: View {
    let fraction: Double
    var isLow = false
    var height: CGFloat = 6

    var body: some View {
        GeometryReader { proxy in
            ZStack(alignment: .leading) {
                Capsule().fill(Palette.sunken)
                    .overlay(Capsule().strokeBorder(Palette.line, lineWidth: 1))
                Capsule()
                    .fill(isLow ? AnyShapeStyle(Palette.warning) : AnyShapeStyle(Palette.brandGradient))
                    .frame(width: max(0, min(1, fraction)) * proxy.size.width)
            }
        }
        .frame(height: height)
        .accessibilityValue("\(Int((fraction * 100).rounded())) percent left")
    }
}

/// The sidebar's use meter: 28 by 4 points, rounded, the accent on a visible track; amber under 15%, and an empty amber track at 0%.
struct PlanMeter: View {
    let percentLeft: Int
    let isLow: Bool

    var body: some View {
        ZStack(alignment: .leading) {
            Capsule().fill(percentLeft == 0 ? Palette.warning.opacity(0.35) : Palette.line2)
            Capsule()
                .fill(isLow ? Palette.warning : Palette.accent)
                .frame(width: 28 * CGFloat(max(0, min(100, percentLeft))) / 100)
        }
        .frame(width: 28, height: 4)
        .accessibilityElement()
        .accessibilityLabel("\(percentLeft)% of your plan left")
    }
}
