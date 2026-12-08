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
            let best = dp[i][j - 1] + 1;  // print s[j] in its own turn
            for (let k = i; k < j; k++) {
                if (s[k] === s[j]) {
                    // One turn covers s[k..j]; the stretch between them is printed separately.
                    const inner = k + 1 <= j - 1 ? dp[k + 1][j - 1] : 0;
                    best = Math.min(best, dp[i][k] + inner);
                }
            }
            dp[i][j] = best;
        }
    }
    return dp[0][n - 1];
}
