/**
 * @param {number[]} costs
 * @param {number} minWeight
 * @return {number}
 */
function minCostToReach(costs, minWeight) {
    // dp[total] is the lowest cost to reach a weight of total or more.
    const dp = new Array(minWeight + 1).fill(0);
    for (let total = 1; total <= minWeight; total++) {
        // Buy each item last. What it leaves to reach is never below zero.
        const left = costs.map((_, i) => Math.max(0, total - (1 << i)));
        const ways = costs.map((cost, i) => cost + dp[left[i]]);
        const best = Math.min(...ways);
        dp[total] = best;
    }
    return dp[minWeight];
}
