/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function longestPalindromicSubsequence(s, k) {
    const n = s.length;
    // best[i][j][c]: the longest palindromic subsequence of s[i..j] that costs at most c operations.
    const best = [];
    for (let i = 0; i < n; i++) {
        best.push(new Array(n).fill(null));
    }
    for (let length = 1; length <= n; length++) {
        for (let i = 0; i + length - 1 < n; i++) {
            const j = i + length - 1;
            if (i === j) {
                best[i][j] = new Array(k + 1).fill(1);
                continue;
            }
            const gap = Math.abs(s.charCodeAt(i) - s.charCodeAt(j));
            // The shorter way around the alphabet, since it wraps from a to z.
            const cost = Math.min(gap, 26 - gap);
            const row = new Array(k + 1);
            for (let c = 0; c <= k; c++) {
                row[c] = Math.max(best[i + 1][j][c], best[i][j - 1][c]);
            }
            if (cost <= k) {
                for (let c = cost; c <= k; c++) {
                    const inner = j > i + 1 ? best[i + 1][j - 1][c - cost] : 0;
                    row[c] = Math.max(row[c], inner + 2);
                }
            }
            best[i][j] = row;
        }
    }
    return best[0][n - 1][k];
}
