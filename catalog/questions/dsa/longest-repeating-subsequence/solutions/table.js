/**
 * @param {string} text
 * @return {number}
 */
function longestRepeatingSubsequence(text) {
    const n = text.length;
    // best[i][j]: the answer using the first i letters for one copy and the first j letters for the other.
    // A copy with no letters spells nothing, so row 0 and column 0 stay 0.
    const best = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 1; i <= n; i++) {
        const a = text[i - 1];
        for (let j = 1; j <= n; j++) {
            const b = text[j - 1];
            const diag = best[i - 1][j - 1], up = best[i - 1][j], left = best[i][j - 1];
            const gain = i !== j && a === b ? 1 : 0;  // the same letter, at two different indexes
            if (gain === 1) {
                // Both copies end with this letter.
                best[i][j] = diag + gain;
            } else {
                // One copy drops its last letter: the first (up) or the second (left).
                best[i][j] = Math.max(up, left);
            }
        }
    }
    return best[n][n];
}
