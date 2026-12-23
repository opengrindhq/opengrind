function maxSatisfaction(satisfaction) {
    satisfaction.sort((a, b) => a - b);
    const n = satisfaction.length;
    const unreachable = -Infinity;
    // dp[t]: the best score for exactly t of the dishes seen so far.
    const dp = new Array(n + 1).fill(unreachable);
    dp[0] = 0;
    for (const score of satisfaction) {
        for (let t = n; t > 0; t--) {
            const before = dp[t - 1];
            const without = dp[t];
            if (before !== unreachable) {
                const gain = t * score;
                const val = before + gain;
                if (val > without) {
                    dp[t] = val;
                }
            }
        }
    }
    const best = Math.max(...dp);
    return best > 0 ? best : 0;
}
