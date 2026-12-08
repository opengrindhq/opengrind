/**
 * @param {number[][]} values
 * @return {number}
 */
function maxSpending(values) {
    const prices = values.flat().sort((a, b) => a - b);
    let total = 0;
    prices.forEach((price, i) => {
        total += price * (i + 1);
    });
    return total;
}
