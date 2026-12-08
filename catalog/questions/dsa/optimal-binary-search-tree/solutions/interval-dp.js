function minSearchCost(keys, freq) {
    const n = keys.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + freq[i];
    // cost[i][j] is the best cost for keys i .. j-1; an empty range costs 0.
    const cost = Array.from({length: n + 1}, () => new Array(n + 1).fill(0));
    for (let len = 1; len <= n; len++) {
        for (let i = 0; i + len <= n; i++) {
            const j = i + len;
            let best = Infinity;
            for (let r = i; r < j; r++) best = Math.min(best, cost[i][r] + cost[r + 1][j]);
            cost[i][j] = best + prefix[j] - prefix[i];
        }
    }
    return cost[0][n];
}
