/**
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(prices) {
    let lowest = prices[0];
    let best = 0;
    for (const price of prices) {
        lowest = Math.min(lowest, price);
        const profit = price - lowest; // the best trade that sells today
        best = Math.max(best, profit);
    }
    return best;
}
