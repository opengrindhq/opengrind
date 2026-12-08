import CoreGraphics

// The drawings on Home's cards and their motion. The first six are copied verbatim from the approved design so their
// geometry and timing can't drift: change the design and copy again rather than editing a number in them. Codebase's was drawn here in
// the same style, so it is the one edited by hand.

/// A category with a drawing on Home.
enum HomeArtKind: String, CaseIterable, Sendable {
    case dsa, build, systemDesign = "system-design", sql, behavioural, fundamentals, debugReview = "debug-review"

    /// The drawing's own space.
    var viewBox: CGSize { self == .dsa ? CGSize(width: 240, height: 170) : CGSize(width: 320, height: 150) }
}

enum HomeArtScenes {
    /// The drawing, as the design's SVG.
    static func svg(_ kind: HomeArtKind) -> String {
        switch kind {
        case .dsa: dsa
        case .build: build
        case .systemDesign: systemDesign
        case .sql: sql
        case .behavioural: behavioural
        case .fundamentals: fundamentals
        case .debugReview: debugReview
        }
    }

    private static let dsa = """
        <svg viewBox="0 0 240 170">
        <path class="ge" d="M22 60L58 22M58 22L98 52M98 52L132 18M132 18L178 44M178 44L218 24M22 60L64 104M98 52L64 104M98 52L118 96M178 44L170 112M218 24L212 92M178 44L212 92M64 104L118 96M118 96L170 112M170 112L212 92M64 104L34 146M34 146L96 150M64 104L96 150M96 150L150 156M118 96L150 156M170 112L150 156"></path>
        <path class="trail" d="M34 146L64 104L98 52L118 96L170 112L178 44L218 24"></path>
        <path class="comet" pathLength="100" d="M34 146L64 104L98 52L118 96L170 112L178 44L218 24"></path>
        <circle class="pt" cx="22" cy="60" r="3"></circle><circle class="pt" cx="58" cy="22" r="3.5"></circle><circle class="pt" cx="98" cy="52" r="4"></circle><circle class="pt" cx="132" cy="18" r="3"></circle><circle class="pt" cx="178" cy="44" r="4"></circle><circle class="pt" cx="218" cy="24" r="3.5"></circle><circle class="pt" cx="64" cy="104" r="4"></circle><circle class="pt" cx="118" cy="96" r="3.5"></circle><circle class="pt" cx="170" cy="112" r="4"></circle><circle class="pt" cx="212" cy="92" r="3"></circle><circle class="pt" cx="34" cy="146" r="4"></circle><circle class="pt" cx="96" cy="150" r="3"></circle><circle class="pt" cx="150" cy="156" r="3.5"></circle>
        <g class="tw" style="animation-delay:.48s"><circle class="ha" cx="34" cy="146" r="10"></circle><circle class="dt" cx="34" cy="146" r="4.5"></circle></g>
        <circle class="dt tw" style="animation-delay:1.23s" cx="64" cy="104" r="4.5"></circle><circle class="dt tw" style="animation-delay:2.14s" cx="98" cy="52" r="4.5"></circle><circle class="dt tw" style="animation-delay:2.84s" cx="118" cy="96" r="4"></circle><circle class="dt tw" style="animation-delay:3.63s" cx="170" cy="112" r="4.5"></circle><circle class="dt tw" style="animation-delay:4.63s" cx="178" cy="44" r="4.5"></circle>
        <g class="tw" style="animation-delay:5.28s"><circle class="ha" cx="218" cy="24" r="10"></circle><circle class="dt" cx="218" cy="24" r="4.5"></circle></g>
        </svg>
        """

    private static let build = """
        <svg viewBox="0 0 320 150">
        <g class="tok" style="animation-delay:.3s"><rect class="kw" x="50" y="16" width="34" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:.4s"><rect class="f4" x="90" y="16" width="66" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:.5s"><rect class="f3" x="162" y="16" width="10" height="8" rx="4"></rect></g>
        <g class="tok" style="animation-delay:.66s"><rect class="kw" x="68" y="32" width="28" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:.76s"><rect class="f4" x="102" y="32" width="48" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:.86s"><rect class="f3" x="156" y="32" width="38" height="8" rx="4"></rect></g>
        <g class="tok" style="animation-delay:1.02s"><rect class="kw" x="68" y="48" width="28" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:1.12s"><rect class="f4" x="102" y="48" width="74" height="8" rx="4"></rect></g>
        <g class="tok" style="animation-delay:1.38s"><rect class="kw" x="68" y="64" width="36" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:1.48s"><rect class="f4" x="110" y="64" width="58" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:1.58s"><rect class="f3" x="174" y="64" width="10" height="8" rx="4"></rect></g>
        <g class="tok" style="animation-delay:1.74s"><rect class="f4" x="86" y="80" width="44" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:1.84s"><rect class="f3" x="136" y="80" width="70" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:1.94s"><rect class="f4" x="212" y="80" width="28" height="8" rx="4"></rect></g>
        <g class="tok" style="animation-delay:2.1s"><rect class="kw" x="86" y="96" width="40" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:2.2s"><rect class="f4" x="132" y="96" width="30" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:2.3s"><rect class="f3" x="168" y="96" width="46" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:2.4s"><rect class="f4" x="220" y="96" width="22" height="8" rx="4"></rect></g>
        <g class="tok" style="animation-delay:2.56s"><rect class="f3" x="68" y="112" width="14" height="8" rx="4"></rect></g><g class="tok" style="animation-delay:2.82s"><rect class="f3" x="50" y="128" width="14" height="8" rx="4"></rect></g>
        <rect class="ac car" style="animation-delay:.3s" x="178" y="14" width="2" height="12" rx="1"></rect><rect class="ac car" style="animation-delay:.66s" x="200" y="30" width="2" height="12" rx="1"></rect><rect class="ac car" style="animation-delay:1.02s" x="182" y="46" width="2" height="12" rx="1"></rect><rect class="ac car" style="animation-delay:1.38s" x="190" y="62" width="2" height="12" rx="1"></rect><rect class="ac car" style="animation-delay:1.74s" x="246" y="78" width="2" height="12" rx="1"></rect><rect class="ac car" style="animation-delay:2.1s" x="248" y="94" width="2" height="12" rx="1"></rect><rect class="ac car" style="animation-delay:2.56s" x="88" y="110" width="2" height="12" rx="1"></rect><rect class="ac carL" style="animation-delay:2.82s" x="70" y="126" width="2" height="12" rx="1"></rect>
        </svg>
        """

    private static let systemDesign = """
        <svg viewBox="0 0 320 150">
        <path class="s3" d="M54 75H110"></path><path class="s3" d="M134 75C156 75 156 44 180 44"></path><path class="s3" d="M134 75C156 75 156 106 180 106"></path><path class="s3" d="M228 44C250 44 250 75 268 75"></path><path class="s3" d="M228 106C250 106 250 75 268 75"></path>
        <path class="wire wC" pathLength="100" d="M54 75H110"></path><path class="wire wA1" pathLength="100" d="M134 75C156 75 156 44 180 44"></path><path class="wire wB1" pathLength="100" d="M134 75C156 75 156 106 180 106"></path><path class="wire wA2" pathLength="100" d="M228 44C250 44 250 75 268 75"></path><path class="wire wB2" pathLength="100" d="M228 106C250 106 250 75 268 75"></path>
        <rect class="o3" x="22" y="57" width="32" height="36" rx="6"></rect><rect class="f2" x="28" y="63" width="20" height="18" rx="2"></rect><rect class="f3" x="33" y="86" width="10" height="2" rx="1"></rect>
        <rect class="o3" x="110" y="51" width="24" height="48" rx="6"></rect><rect class="f3" x="117" y="62" width="10" height="2" rx="1"></rect><rect class="f3" x="117" y="69" width="10" height="2" rx="1"></rect><rect class="f3" x="117" y="76" width="10" height="2" rx="1"></rect><rect class="ac" x="117" y="83" width="10" height="2" rx="1"></rect>
        <rect class="o3" x="180" y="30" width="48" height="28" rx="6"></rect><rect class="f3" x="188" y="38" width="18" height="2" rx="1"></rect><rect class="f3" x="188" y="44" width="24" height="2" rx="1"></rect><rect class="f3" x="188" y="50" width="12" height="2" rx="1"></rect><circle class="f3" cx="218" cy="39" r="2"></circle>
        <rect class="o3" x="180" y="92" width="48" height="28" rx="6"></rect><rect class="f3" x="188" y="100" width="18" height="2" rx="1"></rect><rect class="f3" x="188" y="106" width="24" height="2" rx="1"></rect><rect class="f3" x="188" y="112" width="12" height="2" rx="1"></rect><circle class="f3" cx="218" cy="101" r="2"></circle>
        <path class="o3" d="M268 56V94A18 6 0 0 0 304 94V56"></path><path class="s3" d="M268 72A18 6 0 0 0 304 72"></path><ellipse class="o3" cx="286" cy="56" rx="18" ry="6"></ellipse>
        <g class="glowA"><rect class="ft" x="180" y="30" width="48" height="28" rx="6"></rect><rect class="acs" x="180" y="30" width="48" height="28" rx="6"></rect></g>
        <g class="glowB"><rect class="ft" x="180" y="92" width="48" height="28" rx="6"></rect><rect class="acs" x="180" y="92" width="48" height="28" rx="6"></rect></g>
        <g class="glowD"><path class="ft" d="M268 56V94A18 6 0 0 0 304 94V56A18 6 0 0 0 268 56Z"></path><path class="acs" d="M268 56V94A18 6 0 0 0 304 94V56"></path><ellipse class="acs" cx="286" cy="56" rx="18" ry="6"></ellipse></g>
        </svg>
        """

    private static let sql = """
        <svg viewBox="0 0 320 150">
        <rect class="f2" x="34" y="3" width="18" height="4" rx="2"></rect><rect class="f2" x="60" y="3" width="40" height="4" rx="2"></rect><rect class="f2" x="140" y="3" width="30" height="4" rx="2"></rect><rect class="f2" x="200" y="3" width="48" height="4" rx="2"></rect><path class="s2" d="M30 11.5H292"></path>
        <g class="r0"><rect class="f3" x="34" y="16" width="18" height="8" rx="4"></rect><rect class="f2" x="60" y="16" width="72" height="8" rx="4"></rect><rect class="f2" x="140" y="16" width="52" height="8" rx="4"></rect><rect class="f2" x="200" y="16" width="86" height="8" rx="4"></rect></g>
        <g class="r1"><rect class="f3" x="34" y="30" width="18" height="8" rx="4"></rect><rect class="f2" x="60" y="30" width="64" height="8" rx="4"></rect><rect class="f2" x="140" y="30" width="44" height="8" rx="4"></rect><rect class="f2" x="200" y="30" width="80" height="8" rx="4"></rect></g>
        <g class="r2"><rect class="f3" x="34" y="44" width="18" height="8" rx="4"></rect><rect class="f2" x="60" y="44" width="76" height="8" rx="4"></rect><rect class="f2" x="140" y="44" width="56" height="8" rx="4"></rect><rect class="f2" x="200" y="44" width="70" height="8" rx="4"></rect></g>
        <g class="r3"><rect class="f3" x="34" y="58" width="18" height="8" rx="4"></rect><rect class="f2" x="60" y="58" width="58" height="8" rx="4"></rect><rect class="f2" x="140" y="58" width="48" height="8" rx="4"></rect><rect class="f2" x="200" y="58" width="88" height="8" rx="4"></rect></g>
        <g class="r4"><rect class="f3" x="34" y="72" width="18" height="8" rx="4"></rect><rect class="f2" x="60" y="72" width="68" height="8" rx="4"></rect><rect class="f2" x="140" y="72" width="40" height="8" rx="4"></rect><rect class="f2" x="200" y="72" width="76" height="8" rx="4"></rect></g>
        <g class="r5"><rect class="f3" x="34" y="86" width="18" height="8" rx="4"></rect><rect class="f2" x="60" y="86" width="62" height="8" rx="4"></rect><rect class="f2" x="140" y="86" width="54" height="8" rx="4"></rect><rect class="f2" x="200" y="86" width="66" height="8" rx="4"></rect></g>
        <rect class="ac ptr" x="24" y="16" width="3" height="8" rx="1.5"></rect><rect class="ac" x="34" y="98" width="34" height="9" rx="4.5"></rect><path class="s2" d="M76 102.5H292"></path>
        <g class="mv1"><rect class="ac" x="34" y="30" width="18" height="8" rx="4"></rect><rect class="f4" x="60" y="30" width="64" height="8" rx="4"></rect><rect class="f4" x="140" y="30" width="44" height="8" rx="4"></rect><rect class="f4" x="200" y="30" width="80" height="8" rx="4"></rect></g>
        <g class="mv3"><rect class="ac" x="34" y="58" width="18" height="8" rx="4"></rect><rect class="f4" x="60" y="58" width="58" height="8" rx="4"></rect><rect class="f4" x="140" y="58" width="48" height="8" rx="4"></rect><rect class="f4" x="200" y="58" width="88" height="8" rx="4"></rect></g>
        <g class="mv4"><rect class="ac" x="34" y="72" width="18" height="8" rx="4"></rect><rect class="f4" x="60" y="72" width="68" height="8" rx="4"></rect><rect class="f4" x="140" y="72" width="40" height="8" rx="4"></rect><rect class="f4" x="200" y="72" width="76" height="8" rx="4"></rect></g>
        </svg>
        """

    private static let behavioural = """
        <svg viewBox="0 0 320 150">
        <path class="s2" d="M24 118.5H296"></path><circle class="f3" cx="70" cy="56" r="14"></circle><path class="f3" d="M36 118C36 95 50 78 70 78C90 78 104 95 104 118Z"></path><circle class="f3" cx="250" cy="56" r="14"></circle><path class="f3" d="M216 118C216 95 230 78 250 78C270 78 284 95 284 118Z"></path>
        <g class="spL"><circle class="acp" cx="70" cy="56" r="14"></circle><path class="acp" d="M36 118C36 95 50 78 70 78C90 78 104 95 104 118Z"></path></g><g class="spR"><circle class="acp" cx="250" cy="56" r="14"></circle><path class="acp" d="M216 118C216 95 230 78 250 78C270 78 284 95 284 118Z"></path></g>
        <g class="voice"><rect class="ac vb" style="animation-delay:-.52s" x="118" y="84" width="4" height="16" rx="2"></rect><rect class="ac vb" style="animation-delay:-.39s" x="128" y="79" width="4" height="26" rx="2"></rect><rect class="ac vb" style="animation-delay:-.26s" x="138" y="75" width="4" height="34" rx="2"></rect><rect class="ac vb" style="animation-delay:-.13s" x="148" y="72" width="4" height="40" rx="2"></rect><rect class="ac vb" x="158" y="69" width="4" height="46" rx="2"></rect><rect class="ac vb" style="animation-delay:-.13s" x="168" y="72" width="4" height="40" rx="2"></rect><rect class="ac vb" style="animation-delay:-.26s" x="178" y="75" width="4" height="34" rx="2"></rect><rect class="ac vb" style="animation-delay:-.39s" x="188" y="79" width="4" height="26" rx="2"></rect><rect class="ac vb" style="animation-delay:-.52s" x="198" y="84" width="4" height="16" rx="2"></rect></g>
        </svg>
        """

    private static let fundamentals = """
        <svg viewBox="0 0 320 150">
        <g><path class="f3" d="M102 112L160 136L160 143L102 119Z"></path><path class="f2" d="M160 136L218 112L218 119L160 143Z"></path><path class="o3f" d="M160 88L218 112L160 136L102 112Z"></path><g class="L0"><path class="fl" d="M102 112L160 136L160 143L102 119Z"></path><path class="fr" d="M160 136L218 112L218 119L160 143Z"></path><path class="ft" d="M160 88L218 112L160 136L102 112Z"></path><path class="acs" d="M160 88L218 112L160 136L102 112Z"></path><path class="s3" d="M220 112H230"></path><rect class="ac" x="234" y="108" width="44" height="8" rx="4"></rect></g></g>
        <g><path class="f3" d="M102 94L160 118L160 125L102 101Z"></path><path class="f2" d="M160 118L218 94L218 101L160 125Z"></path><path class="o3f" d="M160 70L218 94L160 118L102 94Z"></path><g class="L1"><path class="fl" d="M102 94L160 118L160 125L102 101Z"></path><path class="fr" d="M160 118L218 94L218 101L160 125Z"></path><path class="ft" d="M160 70L218 94L160 118L102 94Z"></path><path class="acs" d="M160 70L218 94L160 118L102 94Z"></path><path class="s3" d="M220 94H230"></path><rect class="ac" x="234" y="90" width="34" height="8" rx="4"></rect></g></g>
        <g><path class="f3" d="M102 76L160 100L160 107L102 83Z"></path><path class="f2" d="M160 100L218 76L218 83L160 107Z"></path><path class="o3f" d="M160 52L218 76L160 100L102 76Z"></path><g class="L2"><path class="fl" d="M102 76L160 100L160 107L102 83Z"></path><path class="fr" d="M160 100L218 76L218 83L160 107Z"></path><path class="ft" d="M160 52L218 76L160 100L102 76Z"></path><path class="acs" d="M160 52L218 76L160 100L102 76Z"></path><path class="s3" d="M220 76H230"></path><rect class="ac" x="234" y="72" width="52" height="8" rx="4"></rect></g></g>
        <g><path class="f3" d="M102 58L160 82L160 89L102 65Z"></path><path class="f2" d="M160 82L218 58L218 65L160 89Z"></path><path class="o3f" d="M160 34L218 58L160 82L102 58Z"></path><g class="L3"><path class="fl" d="M102 58L160 82L160 89L102 65Z"></path><path class="fr" d="M160 82L218 58L218 65L160 89Z"></path><path class="ft" d="M160 34L218 58L160 82L102 58Z"></path><path class="acs" d="M160 34L218 58L160 82L102 58Z"></path><path class="s3" d="M220 58H230"></path><rect class="ac" x="234" y="54" width="38" height="8" rx="4"></rect></g></g>
        <g><path class="f3" d="M102 40L160 64L160 71L102 47Z"></path><path class="f2" d="M160 64L218 40L218 47L160 71Z"></path><path class="o3f" d="M160 16L218 40L160 64L102 40Z"></path><g class="L4"><path class="fl" d="M102 40L160 64L160 71L102 47Z"></path><path class="fr" d="M160 64L218 40L218 47L160 71Z"></path><path class="ft" d="M160 16L218 40L160 64L102 40Z"></path><path class="acs" d="M160 16L218 40L160 64L102 40Z"></path><path class="s3" d="M220 40H230"></path><rect class="ac" x="234" y="36" width="46" height="8" rx="4"></rect></g></g>
        </svg>
        """

    /// Codebase: a project in an editor, a file picked, the assistant's reply with its sparkle, the fixed line, then the
    /// tests' tick.
    private static let debugReview = """
        <svg viewBox="0 0 320 150">
        <rect class="o3" x="18" y="12" width="196" height="126" rx="8"></rect><path class="s2" d="M18 28.5H214"></path><path class="s2" d="M66.5 29V138"></path>
        <circle class="f2" cx="29" cy="20.5" r="2.5"></circle><circle class="f2" cx="37" cy="20.5" r="2.5"></circle><circle class="f2" cx="45" cy="20.5" r="2.5"></circle>
        <rect class="f3" x="26" y="38" width="30" height="6" rx="3"></rect><rect class="f3" x="26" y="50" width="24" height="6" rx="3"></rect><rect class="f3" x="26" y="62" width="32" height="6" rx="3"></rect><rect class="f3" x="26" y="74" width="26" height="6" rx="3"></rect>
        <g class="sel"><rect class="ha" x="22" y="46" width="40" height="14" rx="4"></rect><rect class="ac" x="26" y="50" width="24" height="6" rx="3"></rect></g>
        <rect class="kw" x="76" y="38" width="22" height="6" rx="3"></rect><rect class="f3" x="102" y="38" width="52" height="6" rx="3"></rect>
        <rect class="f2" x="86" y="50" width="40" height="6" rx="3"></rect><rect class="f3" x="130" y="50" width="30" height="6" rx="3"></rect>
        <rect class="kw" x="86" y="62" width="18" height="6" rx="3"></rect><rect class="f2" x="108" y="62" width="60" height="6" rx="3"></rect>
        <g class="fix"><rect class="ha" x="72" y="70" width="136" height="14" rx="4"></rect><rect class="ac" x="72" y="70" width="2.5" height="14" rx="1.25"></rect></g>
        <rect class="f2" x="96" y="74" width="46" height="6" rx="3"></rect><rect class="f3" x="146" y="74" width="34" height="6" rx="3"></rect>
        <rect class="f2" x="96" y="86" width="28" height="6" rx="3"></rect><rect class="kw" x="128" y="86" width="20" height="6" rx="3"></rect><rect class="f3" x="152" y="86" width="26" height="6" rx="3"></rect>
        <rect class="f2" x="86" y="98" width="52" height="6" rx="3"></rect>
        <rect class="kw" x="76" y="110" width="26" height="6" rx="3"></rect><rect class="f3" x="106" y="110" width="40" height="6" rx="3"></rect>
        <rect class="f2" x="86" y="122" width="34" height="6" rx="3"></rect>
        <g class="bub"><rect class="o3" x="228" y="16" width="78" height="58" rx="10"></rect><path class="o3" d="M245 73.25L241 84L256 73.25"></path>
        <path class="ac spk" d="M241 21C242 26 243 27 248 28C243 29 242 30 241 35C240 30 239 29 234 28C239 27 240 26 241 21Z"></path>
        <rect class="f3" x="254" y="25" width="42" height="6" rx="3"></rect><rect class="f2" x="236" y="42" width="60" height="6" rx="3"></rect><rect class="f2" x="236" y="54" width="42" height="6" rx="3"></rect></g>
        <circle class="o3" cx="267" cy="112" r="16"></circle>
        <g class="tick"><circle class="ac" cx="267" cy="112" r="16"></circle><path class="tk" d="M259.5 112.5L264.5 117.5L275 107"></path></g>
        </svg>
        """

    /// Every motion the drawings use, as the design's CSS keyframes. Each runs 8 s and repeats.
    static let keyframes = """
        @keyframes comet{0%,6%{stroke-dashoffset:9}66%{stroke-dashoffset:-100}66.1%,100%{stroke-dashoffset:9}}
        @keyframes trail{0%,62%{opacity:0}70%,82%{opacity:.55}90%,100%{opacity:0}}
        @keyframes tw{0%{opacity:0}3%{opacity:1}62%{opacity:1}70%,100%{opacity:0}}
        @keyframes tok{0%{opacity:0;transform:translateX(-6px)}3%{opacity:1;transform:none}57%{opacity:1;transform:none}61%,100%{opacity:0;transform:none}}
        @keyframes car{0%{opacity:0}1%,4.5%{opacity:1}5%,100%{opacity:0}}
        @keyframes carL{0%{opacity:0}1%,25%{opacity:1}26%,100%{opacity:0}}
        @keyframes sdC{0%,3.75%{stroke-dashoffset:18}11.25%{stroke-dashoffset:-100}11.3%,31.25%{stroke-dashoffset:18}38.75%{stroke-dashoffset:-100}38.8%,58.75%{stroke-dashoffset:18}66.25%{stroke-dashoffset:-100}66.3%,100%{stroke-dashoffset:18}}
        @keyframes sdA1{0%,11.25%{stroke-dashoffset:18}18.75%{stroke-dashoffset:-100}18.8%,66.25%{stroke-dashoffset:18}73.75%{stroke-dashoffset:-100}73.8%,100%{stroke-dashoffset:18}}
        @keyframes sdB1{0%,38.75%{stroke-dashoffset:18}46.25%{stroke-dashoffset:-100}46.3%,100%{stroke-dashoffset:18}}
        @keyframes sdA2{0%,18.75%{stroke-dashoffset:18}26.25%{stroke-dashoffset:-100}26.3%,73.75%{stroke-dashoffset:18}81.25%{stroke-dashoffset:-100}81.3%,100%{stroke-dashoffset:18}}
        @keyframes sdB2{0%,46.25%{stroke-dashoffset:18}53.75%{stroke-dashoffset:-100}53.8%,100%{stroke-dashoffset:18}}
        @keyframes glA{0%,17%{opacity:0}19%,24%{opacity:1}30%,72%{opacity:0}74%,79%{opacity:1}85%,100%{opacity:0}}
        @keyframes glB{0%,44.5%{opacity:0}46.5%,52%{opacity:1}58%,100%{opacity:0}}
        @keyframes glD{0%,25%{opacity:0}27%,31%{opacity:1}36%,52%{opacity:0}54.5%,58%{opacity:1}63%,80%{opacity:0}82%,86%{opacity:1}91%,100%{opacity:0}}
        @keyframes sq0{0%,6%{opacity:1}8%,88%{opacity:.3}94%,100%{opacity:1}}
        @keyframes sq1{0%,11%{opacity:1}13%,88%{opacity:.3}94%,100%{opacity:1}}
        @keyframes sq2{0%,16%{opacity:1}18%,88%{opacity:.3}94%,100%{opacity:1}}
        @keyframes sq3{0%,21%{opacity:1}23%,88%{opacity:.3}94%,100%{opacity:1}}
        @keyframes sq4{0%,26%{opacity:1}28%,88%{opacity:.3}94%,100%{opacity:1}}
        @keyframes sq5{0%,31%{opacity:1}33%,88%{opacity:.3}94%,100%{opacity:1}}
        @keyframes mv1{0%,11%{opacity:0;transform:none}13%,37.5%{opacity:1;transform:none}45%,82%{opacity:1;transform:translateY(84px)}88%,100%{opacity:0;transform:translateY(84px)}}
        @keyframes mv3{0%,21%{opacity:0;transform:none}23%,37.5%{opacity:1;transform:none}45%,82%{opacity:1;transform:translateY(70px)}88%,100%{opacity:0;transform:translateY(70px)}}
        @keyframes mv4{0%,26%{opacity:0;transform:none}28%,37.5%{opacity:1;transform:none}45%,82%{opacity:1;transform:translateY(70px)}88%,100%{opacity:0;transform:translateY(70px)}}
        @keyframes ptr{0%{opacity:0;transform:none}6.25%{opacity:1;transform:none}11.25%{transform:translateY(14px)}16.25%{transform:translateY(28px)}21.25%{transform:translateY(42px)}26.25%{transform:translateY(56px)}31.25%{transform:translateY(70px)}36.25%,100%{opacity:0;transform:translateY(70px)}}
        @keyframes spL{0%,2%{opacity:0}5%,39%{opacity:1}43%,100%{opacity:0}}
        @keyframes spR{0%,46%{opacity:0}49%,83%{opacity:1}87%,100%{opacity:0}}
        @keyframes voice{0%,40%{transform:translateX(-16px)}48%,84%{transform:translateX(16px)}94%,100%{transform:translateX(-16px)}}
        @keyframes vb{0%,4%{transform:scaleY(.18)}8%{transform:scaleY(1)}12%{transform:scaleY(.5)}16%{transform:scaleY(.9)}20%{transform:scaleY(.4)}24%{transform:scaleY(1)}28%{transform:scaleY(.55)}32%{transform:scaleY(.85)}36%{transform:scaleY(.45)}40%,48%{transform:scaleY(.18)}52%{transform:scaleY(.9)}56%{transform:scaleY(.45)}60%{transform:scaleY(1)}64%{transform:scaleY(.5)}68%{transform:scaleY(.8)}72%{transform:scaleY(.4)}76%{transform:scaleY(1)}80%{transform:scaleY(.5)}84%,100%{transform:scaleY(.18)}}
        @keyframes fl0{0%,6%{opacity:0}8%,18%{opacity:1}20%,82%{opacity:.35}88%,100%{opacity:0}}
        @keyframes fl1{0%,18.5%{opacity:0}20.5%,30.5%{opacity:1}32.5%,82%{opacity:.35}88%,100%{opacity:0}}
        @keyframes fl2{0%,31%{opacity:0}33%,43%{opacity:1}45%,82%{opacity:.35}88%,100%{opacity:0}}
        @keyframes fl3{0%,43.5%{opacity:0}45.5%,55.5%{opacity:1}57.5%,82%{opacity:.35}88%,100%{opacity:0}}
        @keyframes fl4{0%,56%{opacity:0}58%,82%{opacity:1}88%,100%{opacity:0}}
        @keyframes sel{0%,2%{opacity:0}6%,82%{opacity:1}88%,100%{opacity:0}}
        @keyframes bub{0%,10%{opacity:0}15%,82%{opacity:1}88%,100%{opacity:0}}
        @keyframes spk{0%,12%{opacity:0}16%{opacity:1}22%{opacity:.4}28%{opacity:1}34%{opacity:.4}40%,82%{opacity:1}88%,100%{opacity:0}}
        @keyframes fix{0%,40%{opacity:0}45%,82%{opacity:1}88%,100%{opacity:0}}
        @keyframes tick{0%,56%{opacity:0}60%,82%{opacity:1}88%,100%{opacity:0}}
        """
}
