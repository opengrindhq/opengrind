import OpenGrindCore
import SwiftUI

/// The debug drawer's Hearing tab: the room as measured when listening began, and the spoken
/// turns dropped as noise, with the evidence each was judged on.
struct HearingView: View {
    let room: RoomMeasurement?
    let dropped: [DroppedFragment]
    let usesMicrophone: Bool

    var body: some View {
        VStack(alignment: .leading, spacing: 14) {
            VStack(alignment: .leading, spacing: 6) {
                Text("Room").font(.headline)
                if let room {
                    HStack(spacing: 18) {
                        stat("Outcome", outcome(room.outcome))
                        stat("Measured", String(format: "%.1f s", room.seconds))
                        stat("Floor", room.seconds > 0 ? String(format: "%.0f dBFS", room.floorDB) : "n/a")
                        stat("Noise peaks", room.seconds > 0 ? String(format: "%.0f dBFS", room.noiseDB) : "n/a")
                        stat("Margin", String(format: "%.0f dB", room.marginDB))
                        stat("Gate opens at", String(format: "%.0f dBFS", room.thresholdDB))
                        stat("Voice heard", String(format: "%.2f", room.peakVoice))
                    }
                    Text(room.summary).font(.caption).foregroundStyle(.secondary)
                } else {
                    Text(usesMicrophone
                         ? "Not measured yet: it is taken in the first two seconds of listening, before the interviewer speaks."
                         : "Typed input: there is no room to measure.")
                        .foregroundStyle(.secondary)
                }
            }
            Divider()
            VStack(alignment: .leading, spacing: 6) {
                Text("Dropped as noise").font(.headline)
                if dropped.isEmpty {
                    Text("Nothing yet. A turn of a word or two with little, weak-sounding speech behind it is dropped here instead of being answered.")
                        .foregroundStyle(.secondary)
                } else {
                    Grid(alignment: .topLeading, horizontalSpacing: 14, verticalSpacing: 6) {
                        ForEach(dropped.reversed()) { fragment in
                            GridRow {
                                Text(Format.clock(fragment.at)).monospacedDigit().foregroundStyle(.secondary)
                                Text("“\(fragment.text)”")
                                VStack(alignment: .leading, spacing: 1) {
                                    Text(fragment.reason)
                                    Text(fragment.evidence.summary).font(.caption).foregroundStyle(.secondary)
                                }
                            }
                        }
                    }
                }
            }
        }
        .textSelection(.enabled)
    }

    private func outcome(_ outcome: RoomMeasurement.Outcome) -> String {
        switch outcome {
        case .measured: "Measured"
        case .speechHeard: "Speech heard: defaults"
        case .tooShort: "Too short: defaults"
        }
    }

    private func stat(_ label: String, _ value: String) -> some View {
        VStack(alignment: .leading, spacing: 2) {
            Text(label).font(.caption).foregroundStyle(.secondary)
            Text(value).monospacedDigit()
        }
    }
}
