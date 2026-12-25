/**
 * @param {number[]} costs
 * @param {number} coins
 * @return {number}
 */
function maxIceCream(costs, coins) {
    const prices = [...costs].sort((a, b) => a - b);
    let bought = 0;
    for (const price of prices) {
        if (price > coins) break; // every later bar costs at least as much
        coins -= price;
        bought++;
    }
    return bought;
}
