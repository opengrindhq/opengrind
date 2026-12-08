import Foundation

/// The PocketTTS voices the app offers: the ones PocketTTS ships with that may be used commercially, in a chosen order,
/// Michael first (the default) and Eve second. FluidAudio
/// fetches a voice's file (~0.5 MB) the first time it is used.
public enum PocketVoices {
    public struct Voice: Sendable, Hashable, Identifiable {
        /// The settings value and PocketTTS's own name for the voice ("bill_boerst").
        public let id: String
        public let name: String
        public let description: String
    }

    /// In the order the voice picker lists them.
    public static let all: [Voice] = [
        Voice(id: "michael", name: "Michael", description: "Male"),
        Voice(id: "eve", name: "Eve", description: "Female"),
        Voice(id: "jane", name: "Jane", description: "Female"),
        Voice(id: "alba", name: "Alba", description: "Female"),
        Voice(id: "bill_boerst", name: "Bill Boerst", description: "Male"),
        Voice(id: "caro_davy", name: "Caro Davy", description: "Female"),
        Voice(id: "peter_yearsley", name: "Peter Yearsley", description: "Male"),
        Voice(id: "stuart_bell", name: "Stuart Bell", description: "Male"),
        Voice(id: "anna", name: "Anna", description: "Female"),
        Voice(id: "azelma", name: "Azelma", description: "Female"),
        Voice(id: "charles", name: "Charles", description: "Male"),
        Voice(id: "eponine", name: "Eponine", description: "Female"),
        Voice(id: "fantine", name: "Fantine", description: "Female"),
        Voice(id: "george", name: "George", description: "Male"),
        Voice(id: "paul", name: "Paul", description: "Male"),
        Voice(id: "vera", name: "Vera", description: "Female"),
    ]

    /// What PocketTTS speaks with when no voice was chosen.
    public static let defaultVoice = "michael"

    /// Voices PocketTTS has that the app doesn't speak with: `jean`, whose source corpus is non-commercial only.
    /// A saved setting that names one speaks with the default instead.
    public static let retired: Set<String> = ["jean"]

    public static func named(_ id: String) -> Voice? { all.first { $0.id == id } }
}
