/**
 * @param {string} s
 * @return {number}
 */
function minSwaps(s) {
    const n = s.length;
    let ones = 0;
    for (const ch of s) {
        if (ch === "1") ones++;
    }
    let best = -1;
    for (const first of ["0", "1"]) {
        // The alternating string of this length that starts with `first`.
        const other = first === "0" ? "1" : "0";
        const target = [];
        for (let i = 0; i < n; i++) {
            target.push(i % 2 === 0 ? first : other);
        }
        const targetOnes = target.filter((ch) => ch === "1").length;
        let misplacedOnes = 0;
        // A swap never changes how many ones there are, so this form is out of reach.
        if (targetOnes !== ones) continue;
        // Every misplaced one trades with its own misplaced zero, so counting the ones is enough.
        for (let i = 0; i < n; i++) {
            if (s[i] === "1" && target[i] === "0") misplacedOnes++;
        }
        if (best < 0 || misplacedOnes < best) best = misplacedOnes;
    }
    return best;
}
