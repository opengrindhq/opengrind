/**
 * @param {number[]} houses
 * @param {number[][]} cost
 * @param {number} m
 * @param {number} n
 * @param {number} target
 * @return {number}
 */
function minCost(houses, cost, m, n, target) {
    const INF = Infinity;
    const price = (i, colour) => {
        if (houses[i] === 0) return cost[i][colour - 1];
        return houses[i] === colour ? 0 : INF;
    };
    // dp[c][k]: cheapest painting of the houses so far, the last one in colour c, with exactly k runs.
    let dp = table(n, target, INF);
    for (let c = 1; c <= n; c++) dp[c][1] = price(0, c);
    for (let i = 1; i < m; i++) {
        const next = table(n, target, INF);
        for (let k = 1; k <= target; k++) {
            let cheapest = 1;
            let rival = INF;  // cheapest colour other than `cheapest`, ending k - 1 runs
            if (k > 1) {
                for (let d = 1; d <= n; d++) {
                    if (dp[d][k - 1] < dp[cheapest][k - 1]) cheapest = d;
                }
                for (let d = 1; d <= n; d++) {
                    if (d !== cheapest) rival = Math.min(rival, dp[d][k - 1]);
                }
            }
            for (let c = 1; c <= n; c++) {
                const p = price(i, c);
                if (p === INF) continue;
                let best = dp[c][k];
                if (k > 1) best = Math.min(best, c === cheapest ? rival : dp[cheapest][k - 1]);
                if (best < INF) next[c][k] = p + best;
            }
        }
        dp = next;
    }
    let answer = INF;
    for (let c = 1; c <= n; c++) answer = Math.min(answer, dp[c][target]);
    return answer === INF ? -1 : answer;
}

function table(n, target, fill) {
    return Array.from({ length: n + 1 }, () => new Array(target + 1).fill(fill));
}
