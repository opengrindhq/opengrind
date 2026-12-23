/**
 * @param {number} k
 * @param {number[]} prices
 * @return {number}
 */
function maxProfit(k, prices) {
    const n = prices.length;
    let best = 0;

    function tryFrom(start, tradesLeft, total) {
        best = Math.max(best, total);
        const daysLeft = n - start;
        if (tradesLeft === 0 || daysLeft < 2) return; // a trade needs two days
        for (let buyDay = start; buyDay < n; buyDay++) {
            for (let sellDay = buyDay + 1; sellDay < n; sellDay++) {
                const buy = prices[buyDay], sell = prices[sellDay];
                const gain = sell - buy;
                if (gain > 0) {
                    const after = total + gain;
                    tryFrom(sellDay + 1, tradesLeft - 1, after);
                }
            }
        }
    }

    tryFrom(0, k, 0);
    return best;
}
