import SwiftUI

/// The six drawings on the first screen, in one line weight on a 24-point square. The system's symbols for these come in different weights
/// and one is shaded, so they are drawn.
struct ChoiceIcon: View {
    /// An id of `HomeFile.choices`.
    let id: String

    var body: some View {
        Outline(id: id)
            .stroke(style: StrokeStyle(lineWidth: 1.6, lineCap: .round, lineJoin: .round))
            .frame(width: 24, height: 24)
            .accessibilityHidden(true)
    }

    private struct Outline: Shape {
        let id: String

        func path(in rect: CGRect) -> Path {
            var path = Path()
            func line(_ points: (CGFloat, CGFloat)..., closed: Bool = false) {
                path.addLines(points.map { CGPoint(x: $0.0, y: $0.1) })
                if closed { path.closeSubpath() }
            }
            func box(_ x: CGFloat, _ y: CGFloat, _ width: CGFloat, _ height: CGFloat) {
                path.addRoundedRect(in: CGRect(x: x, y: y, width: width, height: height), cornerSize: CGSize(width: 2.5, height: 2.5))
            }
            func circle(_ x: CGFloat, _ y: CGFloat) { path.addEllipse(in: CGRect(x: x - 2, y: y - 2, width: 4, height: 4)) }
            // The front half of a drum's rim.
            func rim(_ y: CGFloat) {
                path.move(to: CGPoint(x: 4.5, y: y))
                path.addCurve(to: CGPoint(x: 12, y: y + 2.8), control1: CGPoint(x: 4.5, y: y + 1.55), control2: CGPoint(x: 7.85, y: y + 2.8))
                path.addCurve(to: CGPoint(x: 19.5, y: y), control1: CGPoint(x: 16.15, y: y + 2.8), control2: CGPoint(x: 19.5, y: y + 1.55))
            }
            switch id {
            case "swe":
                line((8, 7), (3, 12), (8, 17))
                line((16, 7), (21, 12), (16, 17))
                line((13.5, 5), (10.5, 19))
            case "frontend":
                box(3, 4.5, 18, 15)
                line((3, 9), (21, 9))
                line((6.2, 6.8), (6.21, 6.8))
                line((8.7, 6.8), (8.71, 6.8))
            case "mobile":
                box(7, 2.5, 10, 19)
                line((10.8, 18.5), (13.2, 18.5))
            case "data":
                path.addEllipse(in: CGRect(x: 4.5, y: 2.7, width: 15, height: 5.6))
                line((4.5, 5.5), (4.5, 18.5))
                line((19.5, 5.5), (19.5, 18.5))
                rim(12)
                rim(18.5)
            case "ml":
                for (x, y) in [(5.0, 7.0), (5, 17), (12.5, 12), (19.5, 7), (19.5, 17)] { circle(x, y) }
                line((6.8, 8.2), (10.8, 10.9))
                line((6.8, 15.8), (10.8, 13.1))
                line((14.3, 10.9), (17.8, 8.2))
                line((14.3, 13.1), (17.8, 15.8))
            default:
                line((10, 4), (11.7, 9.3), (17, 11), (11.7, 12.7), (10, 18), (8.3, 12.7), (3, 11), (8.3, 9.3), closed: true)
                line((18, 15), (18.9, 17.6), (21.5, 18.5), (18.9, 19.4), (18, 22), (17.1, 19.4), (14.5, 18.5), (17.1, 17.6), closed: true)
            }
            return path.applying(CGAffineTransform(scaleX: rect.width / 24, y: rect.height / 24))
        }
    }
}
