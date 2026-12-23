/**
 * @param {number[]} prices
 * @param {number} fee
 * @return {number}
 */
function maxProfit(prices, fee) {
    const n = prices.length;
    // cash[i]: the best total after day i with no share. holding[i]: the best total after day i with one share.
    const cash = new Array(n).fill(0);
    const holding = new Array(n).fill(0);
    holding[0] = -prices[0];
    for (let i = 1; i < n; i++) {
        const price = prices[i];
        const wait = cash[i - 1];
        const keep = holding[i - 1];
        const sell = keep + price - fee; // the fee is paid here, once for each trade
        const buy = wait - price;
        cash[i] = Math.max(wait, sell);
        holding[i] = Math.max(keep, buy);
    }
    return cash[n - 1];
}
