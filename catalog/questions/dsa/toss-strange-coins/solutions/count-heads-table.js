/**
 * @param {number[]} prob
 * @param {number} target
 * @return {number}
 */
function headsProbability(prob, target) {
    const n = prob.length;
    // dp[j] is the chance of exactly j heads among the coins added so far.
    const dp = new Array(n + 1).fill(0);
    dp[0] = 1;
    for (const p of prob) {
        const q = 1 - p;
        // High to low, so dp[j - 1] still holds the chance from before this coin.
        for (let j = n; j >= 1; j--) {
            const tails = dp[j] * q;      // already j heads, and this coin lands tails
            const heads = dp[j - 1] * p;  // one head short, and this coin lands heads
            dp[j] = tails + heads;
        }
        dp[0] *= q;
    }
    return dp[target];
}
