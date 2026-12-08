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
        const target = [];
        for (let i = 0; i < n; i++) {
            if (i % 2 === 0) {
                target.push(first);
            } else {
                target.push(first === "0" ? "1" : "0");
            }
        }
        if (target.filter((ch) => ch === "1").length !== ones) continue;
        // A swap can fix a one that sits on a zero spot and a zero on a one spot together.
        let misplacedOnes = 0;
        for (let i = 0; i < n; i++) {
            if (s[i] === "1" && target[i] === "0") misplacedOnes++;
        }
        if (best < 0 || misplacedOnes < best) best = misplacedOnes;
    }
    return best;
}
