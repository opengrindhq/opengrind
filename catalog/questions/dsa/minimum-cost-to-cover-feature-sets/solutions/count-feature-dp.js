function minCosts(cost, features) {
    const n = cost.length;
    const INF = 1000000000;
    // dp[j][m] is the cheapest total of j models whose masks combine to m.
    const dp = [];
    for (let j = 0; j <= n; j++) {
        dp.push([INF, INF, INF, INF]);
    }
    dp[0][0] = 0;
    for (let i = 0; i < n; i++) {
        const c = cost[i], f = features[i];
        // Going downward on j means model i is never counted twice.
        for (let j = i; j >= 0; j--) {
            for (let m = 0; m < 4; m++) {
                const base = dp[j][m];
                if (base < INF) {
                    const nm = m | f;
                    const old = dp[j + 1][nm];
                    const total = base + c;
                    const kept = Math.min(old, total);
                    dp[j + 1][nm] = kept;
                }
            }
        }
    }
    const result = [];
    for (let k = 1; k <= n; k++) {
        result.push(dp[k][3] < INF ? dp[k][3] : -1);
    }
    return result;
}
