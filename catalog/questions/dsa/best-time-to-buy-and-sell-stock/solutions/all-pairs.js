/**
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(prices) {
    let best = 0;
    const n = prices.length;
    for (let buy = 0; buy < n; buy++) {
        for (let sell = buy + 1; sell < n; sell++) {
            const profit = prices[sell] - prices[buy];
            best = Math.max(best, profit);
        }
    }
    return best;
}
