/**
 * @param {number} n
 * @param {number} p
 * @param {number} x
 * @return {number}
 */
function bootsHelp(n, p, x) {
    const pr = p / 100.0;
    const qr = (100 - p) / 100.0;
    const dp = new Array(n + 1).fill(0.0);
    dp[0] = 1.0;
    for (let i = 1; i <= n; i++) {
        let total = 0.0;
        if (i >= 2) total += dp[i - 2] * pr;
        if (i >= 3) total += dp[i - 3] * qr;
        dp[i] = total;
    }
    return dp[n] > x / 100.0 ? 1 : 0;
}
