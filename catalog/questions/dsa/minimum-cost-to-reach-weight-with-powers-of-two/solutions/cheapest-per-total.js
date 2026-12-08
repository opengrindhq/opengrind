/**
 * @param {number[]} costs
 * @param {number} minWeight
 * @return {number}
 */
function minCostToReach(costs, minWeight) {
    const dp = new Array(minWeight + 1).fill(0);
    for (let total = 1; total <= minWeight; total++) {
        let best = Infinity;
        for (let i = 0; i < costs.length; i++) {
            const prev = Math.max(0, total - (1 << i));
            best = Math.min(best, costs[i] + dp[prev]);
        }
        dp[total] = best;
    }
    return dp[minWeight];
}
