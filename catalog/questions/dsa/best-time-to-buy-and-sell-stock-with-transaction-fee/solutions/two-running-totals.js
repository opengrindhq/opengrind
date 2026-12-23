/**
 * @param {number[]} prices
 * @param {number} fee
 * @return {number}
 */
function maxProfit(prices, fee) {
    let cash = 0;                 // best total so far, holding no share
    let holding = -prices[0];     // best total so far, holding one share
    for (let i = 1; i < prices.length; i++) {
        const price = prices[i];
        // Work out both moves from the totals of the day before, then update.
        const sell = holding + price - fee; // the fee is paid here, once for each trade
        const buy = cash - price;
        cash = Math.max(cash, sell);
        holding = Math.max(holding, buy);
    }
    return cash;
}
