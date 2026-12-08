/**
 * @param {number} k
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(k, prices) {
    // sell[j]: best profit after at most j completed trades, holding nothing.
    // buy[j]: best cash after at most j buys, holding one share.
    const buy = new Array(k + 1).fill(-Infinity);
    const sell = new Array(k + 1).fill(0);
    for (const price of prices) {
        const previousSell = sell.slice();
        for (let j = 1; j <= k; j++) {
            buy[j] = Math.max(buy[j], previousSell[j - 1] - price);
            sell[j] = Math.max(sell[j], buy[j] + price);
        }
    }
    return sell[k];
}
