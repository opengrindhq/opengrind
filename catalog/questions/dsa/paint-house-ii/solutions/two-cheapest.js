/**
 * @param {number[][]} costs
 * @return {number}
 */
function minPaintCost(costs) {
    let low = 0, second = 0, lowColor = -1;
    for (const row of costs) {
        const dp = row.map((cost, c) => cost + (c === lowColor ? second : low));
        lowColor = 0;
        for (let c = 1; c < dp.length; c++) if (dp[c] < dp[lowColor]) lowColor = c;
        low = dp[lowColor];
        second = Infinity;
        for (let c = 0; c < dp.length; c++) if (c !== lowColor) second = Math.min(second, dp[c]);
    }
    return low;
}
