/**
 * @param {number[]} prices
 * @return {number}
 */
function getDescentPeriods(prices) {
    let total = 0;
    for (let i = 0; i < prices.length; i++) {
        let j = i + 1;
        while (j < prices.length && prices[j - 1] - prices[j] === 1) {
            j++;
        }
        const found = j - i;
        total += found;
    }
    return total;
}
