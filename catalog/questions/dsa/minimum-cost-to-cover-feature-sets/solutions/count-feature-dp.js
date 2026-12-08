function minCosts(cost, features) {
    const n = cost.length;
    const INF = 1000000000;
    const dp = [];
    for (let j = 0; j <= n; j++) {
        dp.push([INF, INF, INF, INF]);
    }
    dp[0][0] = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i; j >= 0; j--) {
            for (let m = 0; m < 4; m++) {
                if (dp[j][m] < INF) {
                    const nm = m | features[i];
                    dp[j + 1][nm] = Math.min(dp[j + 1][nm], dp[j][m] + cost[i]);
                }
            }
        }
    }
    const res = [];
    for (let k = 1; k <= n; k++) {
        res.push(dp[k][3] >= INF ? -1 : dp[k][3]);
    }
    return res;
}
