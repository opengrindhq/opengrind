/**
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(prices) {
    let best = 0;
    let run = 0;
    for (let day = 1; day < prices.length; day++) {
        const change = prices[day] - prices[day - 1];
        run = Math.max(0, run + change); // below zero, buying today beats carrying on
        best = Math.max(best, run);
    }
    return best;
}
