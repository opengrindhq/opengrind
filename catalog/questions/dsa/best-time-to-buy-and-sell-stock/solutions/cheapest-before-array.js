/**
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(prices) {
    const n = prices.length;
    // cheapest[i] is the lowest price on any of days 0..i.
    const cheapest = new Array(n).fill(0);
    cheapest[0] = prices[0];
    for (let i = 1; i < n; i++) {
        cheapest[i] = Math.min(cheapest[i - 1], prices[i]);
    }
    let best = 0;
    for (let sell = 1; sell < n; sell++) {
        const cost = cheapest[sell - 1]; // the cheapest day before the sale
        const profit = prices[sell] - cost;
        best = Math.max(best, profit);
    }
    return best;
}
