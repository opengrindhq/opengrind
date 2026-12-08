import Foundation

extension SmartTurnFixture {
    /// The synthetic input of `make_smart_turn_fixture.py`, regenerated sample for sample.
    static func signal() -> [Float] {
        let n = signalSampleCount
        let duration = Double(n) / 16_000
        var state: UInt64 = 12345
        var out = [Float](repeating: 0, count: n)
        for i in 0..<n {
            let t = Double(i) / 16_000
            let envelope = min(1.0, t / 0.02) * min(1.0, (duration - t) / 0.02)
            let tone =
                0.30 * sin(2 * .pi * 150 * t)
                + 0.20 * sin(2 * .pi * 450 * t + 0.3)
                + 0.10 * sin(2 * .pi * 1200 * t + 1.1)
                + 0.05 * sin(2 * .pi * 2500 * t + 2.0)
                + 0.02 * sin(2 * .pi * 5000 * t)
            state = (state &* 1_103_515_245 &+ 12345) % 2_147_483_648
            let noise = (Double(state) / 2_147_483_648.0 - 0.5) * 0.02
            out[i] = Float(envelope * tone + noise)
        }
        return out
    }
}
