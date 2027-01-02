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
    for (let p = 0; p < n; p++) {
        best[p][p] = new Array(k + 1).fill(1);
    }
    for (let length = 2; length <= n; length++) {
        for (let i = 0; i + length - 1 < n; i++) {
            const j = i + length - 1;
            const first = s.charCodeAt(i);
            const last = s.charCodeAt(j);
            const gap = Math.abs(first - last);
            // The shorter way around the alphabet, since it wraps from a to z.
            const cost = Math.min(gap, 26 - gap);
            // Drop the first letter or the last letter.
            const withoutFirst = best[i + 1][j];
            const withoutLast = best[i][j - 1];
            const row = new Array(k + 1);
            for (let c = 0; c <= k; c++) {
                row[c] = Math.max(withoutFirst[c], withoutLast[c]);
            }
            // Keep both ends as a matched pair, paying its cost, and add the best palindrome inside.
            for (let c = cost; c <= k; c++) {
                const inside = length > 2 ? best[i + 1][j - 1][c - cost] : 0;
                row[c] = Math.max(row[c], inside + 2);
            }
            best[i][j] = row;
        }
    }
    return best[0][n - 1][k];
}
