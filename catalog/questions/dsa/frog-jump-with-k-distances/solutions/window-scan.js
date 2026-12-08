function minFrogCost(heights, k) {
    const n = heights.length;
    const dp = new Array(n).fill(0);
    for (let i = 1; i < n; i++) {
        let best = Infinity;
        for (let j = Math.max(0, i - k); j < i; j++) {
            best = Math.min(best, dp[j] + Math.abs(heights[i] - heights[j]));
        }
        dp[i] = best;
    }
    return dp[n - 1];
}
