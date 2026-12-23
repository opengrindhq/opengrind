function minFrogCost(heights, k) {
    const n = heights.length;
    // cost[i] is the least total cost to reach stair i.
    const cost = new Array(n).fill(0);
    for (let i = 1; i < n; i++) {
        let best = Infinity;
        // The last jump onto stair i came from one of the up to k stairs before it.
        for (let j = Math.max(0, i - k); j < i; j++) {
            const jump = Math.abs(heights[i] - heights[j]);
            const total = cost[j] + jump;
            best = Math.min(best, total);
        }
        cost[i] = best;
    }
    return cost[n - 1];
}
