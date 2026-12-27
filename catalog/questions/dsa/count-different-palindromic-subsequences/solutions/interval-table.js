/**
 * @param {string} s
 * @return {number}
 */
function countPalindromicSubsequences(s) {
    const MOD = 1000000007;
    const n = s.length;
    // first[k][i]: first position at or after i holding letter k (n if none).
    // last[k][j]: last position at or before j holding letter k (-1 if none).
    const first = [], last = [];
    for (let k = 0; k < 4; k++) {
        const ch = "abcd"[k];
        const f = new Array(n + 1).fill(n);
        for (let i = n - 1; i >= 0; i--) f[i] = s[i] === ch ? i : f[i + 1];
        const l = new Array(n).fill(-1);
        for (let j = 0; j < n; j++) l[j] = s[j] === ch ? j : (j > 0 ? l[j - 1] : -1);
        first.push(f);
        last.push(l);
    }
    // dp[i][j]: different palindromes inside s[i..j]; stays 0 when i > j.
    const dp = [];
    for (let i = 0; i <= n; i++) dp.push(new Array(n + 1).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        for (let j = i; j < n; j++) {
            // Three kinds of palindrome: one letter alone, an equal pair, and a pair wrapped around a shorter one.
            let alone = 0, pairs = 0, wrapped = 0;
            for (let k = 0; k < 4; k++) {
                const lo = first[k][i];
                if (lo <= j) {
                    alone += 1;
                    // Only the first and last of this letter: a pair inside them makes nothing new.
                    const hi = last[k][j];
                    if (lo < hi) {
                        pairs += 1;
                        wrapped += dp[lo + 1][hi - 1];
                    }
                }
            }
            dp[i][j] = (alone + pairs + wrapped) % MOD;
        }
    }
    return dp[0][n - 1];
}
