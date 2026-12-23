function minCostClimbingStairs(cost) {
    const n = cost.length;
    // best[i] is the least paid to stand on step i, before its own fee. Steps 0 and 1 are free starts.
    const best = new Array(n + 1).fill(0);
    for (let i = 2; i <= n; i++) {
        const oneDown = i - 1;
        const twoDown = i - 2;
        const fromOne = best[oneDown] + cost[oneDown];
        const fromTwo = best[twoDown] + cost[twoDown];
        best[i] = Math.min(fromOne, fromTwo);
    }
    return best[n];
}
