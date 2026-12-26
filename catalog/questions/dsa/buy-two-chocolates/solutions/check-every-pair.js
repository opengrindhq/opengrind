/**
 * @param {number[]} prices
 * @param {number} money
 * @return {number}
 */
function buyChoco(prices, money) {
    let best = null;
    for (let i = 0; i < prices.length; i++) {
        for (let j = i + 1; j < prices.length; j++) {
            const cost = prices[i] + prices[j];
            if (cost <= money && (best === null || cost < best)) {
                best = cost;
            }
        }
    }
    return best !== null ? money - best : money;
}
