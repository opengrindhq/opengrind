/**
 * @param {number} k
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(k, prices) {
    // buy[j]: best total while holding one share, after at most j buys.
    // sell[j]: best total while holding nothing, after at most j finished trades.
    const buy = new Array(k + 1).fill(-Infinity);
    const sell = new Array(k + 1).fill(0);
    for (let day = 0; day < prices.length; day++) {
        const price = prices[day];
        const previousSell = sell.slice();
        for (let j = 1; j <= k; j++) {
            const earned = previousSell[j - 1]; // what the trades before this one made
            const keep = buy[j];
            const bought = earned - price;
            buy[j] = Math.max(keep, bought);
            const wait = sell[j];
            const sold = buy[j] + price;
            sell[j] = Math.max(wait, sold);
        }
    }
    return sell[k];
}
