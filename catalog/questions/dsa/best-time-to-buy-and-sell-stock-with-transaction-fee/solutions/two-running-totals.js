/**
 * @param {number[]} prices
 * @param {number} fee
 * @return {number}
 */
function maxProfit(prices, fee) {
    let cash = 0;                 // best profit so far, holding no share
    let holding = -prices[0];     // best profit so far, holding one share
    for (let i = 1; i < prices.length; i++) {
        const price = prices[i];
        // Both updates use the totals from the day before. The fee is paid when selling.
        const newCash = Math.max(cash, holding + price - fee);
        holding = Math.max(holding, cash - price);
        cash = newCash;
    }
    return cash;
}
