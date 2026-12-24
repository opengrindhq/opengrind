/**
 * @param {string} s
 * @return {number}
 */
function strangePrinter(s) {
    const n = s.length;
    // dp[i][j] is the fewest turns that leave s[i..j] on the strip.
    const dp = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let i = n - 1; i >= 0; i--) {
        dp[i][i] = 1;
        for (let j = i + 1; j < n; j++) {
            const rest = dp[i][j - 1];
            const alone = rest + 1;  // print s[j] in its own turn
            let best = alone;
            for (let k = i; k < j; k++) {
                if (s[k] === s[j]) {
                    // The turn that prints s[k] runs on to j. The letters between go on top of it.
                    const before = dp[i][k];
                    const between = k + 1 <= j - 1 ? dp[k + 1][j - 1] : 0;
                    const shared = before + between;
                    best = Math.min(best, shared);
                }
            }
            dp[i][j] = best;
        }
    }
    return dp[0][n - 1];
}
