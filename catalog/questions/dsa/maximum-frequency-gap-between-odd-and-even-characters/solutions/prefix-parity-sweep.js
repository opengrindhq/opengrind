/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function maxDifference(s, k) {
    const n = s.length;
    // counts[c][i] is how many times digit c appears in s[0..i-1].
    const counts = [];
    for (let c = 0; c < 5; c++) {
        const row = new Array(n + 1).fill(0);
        for (let i = 0; i < n; i++) {
            row[i + 1] = row[i] + (s.charCodeAt(i) - 48 === c ? 1 : 0);
        }
        counts.push(row);
    }
    const NEVER = 1000000000;
    let best = -NEVER;
    for (let a = 0; a < 5; a++) {
        for (let b = 0; b < 5; b++) {
            if (a === b) continue;
            const ca = counts[a];
            const cb = counts[b];
            // lowest[state]: least count(a) - count(b) over start positions, at least k back, with that parity state.
            const lowest = [NEVER, NEVER, NEVER, NEVER];
            for (let j = k; j <= n; j++) {
                const i = j - k;
                const startState = (ca[i] & 1) * 2 + (cb[i] & 1);
                lowest[startState] = Math.min(lowest[startState], ca[i] - cb[i]);
                // Odd count of a and even count of b: opposite parity for a, same parity for b.
                const need = (1 - (ca[j] & 1)) * 2 + (cb[j] & 1);
                if (lowest[need] < NEVER) {
                    best = Math.max(best, ca[j] - cb[j] - lowest[need]);
                }
            }
        }
    }
    return best;
}
