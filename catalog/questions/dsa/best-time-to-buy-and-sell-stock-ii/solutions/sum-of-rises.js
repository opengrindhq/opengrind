/**
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(prices) {
    let total = 0;
    for (let day = 1; day < prices.length; day++) {
        const yesterday = prices[day - 1];
        const today = prices[day];
        const change = today - yesterday;
        if (change > 0) { // hold a share that night only when the price rises
            total += change;
        }
    }
    return total;
}
