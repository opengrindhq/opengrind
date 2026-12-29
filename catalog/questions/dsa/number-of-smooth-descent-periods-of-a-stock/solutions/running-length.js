/**
 * @param {number[]} prices
 * @return {number}
 */
function getDescentPeriods(prices) {
    let total = 0;
    let run = 0;
    for (let i = 0; i < prices.length; i++) {
        const price = prices[i];
        if (i > 0 && prices[i - 1] - price === 1) {
            run++;
        } else {
            run = 1;
        }
        total += run;
    }
    return total;
}
