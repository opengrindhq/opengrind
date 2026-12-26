function minSearchCost(keys, freq) {
    const n = keys.length;
    const prefix = new Array(n + 1).fill(0);
    for (let k = 0; k < n; k++) prefix[k + 1] = prefix[k] + freq[k];
    // cost[i][j] is the cheapest tree for the keys at i .. j-1. A run with no keys costs 0.
    const cost = Array.from({length: n + 1}, () => new Array(n + 1).fill(0));
    for (let length = 1; length <= n; length++) {
        for (let i = 0; i + length <= n; i++) {
            const j = i + length;
            const weight = prefix[j] - prefix[i];
            let cheapest = Infinity;
            for (let r = i; r < j; r++) {
                // The key at r goes on top. Both sides are shorter runs, already solved.
                const left = cost[i][r];
                const right = cost[r + 1][j];
                const total = weight + left + right;
                cheapest = Math.min(cheapest, total);
            }
            cost[i][j] = cheapest;
        }
    }
    return cost[0][n];
}
