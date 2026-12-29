/**
 * @param {number} n
 * @param {number} p
 * @param {number} x
 * @return {number}
 */
function bootsHelp(n, p, x) {
    const pr = p / 100.0;
    const qr = (100 - p) / 100.0;
    const limit = x / 100.0;
    const dp = new Array(n + 1).fill(0.0); // dp[i]: the chance of ever landing on i
    dp[0] = 1.0;
    for (let i = 1; i <= n; i++) {
        let byTwo = 0.0;
        let byThree = 0.0;
        if (i >= 2) {
            const twoBack = dp[i - 2];
            byTwo = twoBack * pr; // the last jump was a 2
        }
        if (i >= 3) {
            const threeBack = dp[i - 3];
            byThree = threeBack * qr; // the last jump was a 3
        }
        const chance = byTwo + byThree;
        dp[i] = chance;
    }
    return dp[n] > limit ? 1 : 0;
}
