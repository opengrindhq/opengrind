/**
 * @param {number[]} prob
 * @param {number} target
 * @return {number}
 */
function headsProbability(prob, target) {
    const n = prob.length;
    const dp = new Array(n + 1).fill(0);
    dp[0] = 1;
    for (const p of prob) {
        // High to low, so dp[j - 1] still holds the count from before this coin.
        for (let j = n; j >= 1; j--) {
            dp[j] = dp[j] * (1 - p) + dp[j - 1] * p;
        }
        dp[0] *= 1 - p;
    }
    return dp[target];
}
