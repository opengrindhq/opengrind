/**
 * @param {number[]} costs
 * @param {number} coins
 * @return {number}
 */
function maxIceCream(costs, coins) {
    const highest = Math.max(...costs);
    const counts = new Array(highest + 1).fill(0);
    for (const price of costs) counts[price]++;
    let bought = 0;
    for (let price = 1; price <= highest; price++) {
        const affordable = Math.min(counts[price], Math.floor(coins / price));
        bought += affordable;
        coins -= affordable * price;
        if (affordable < counts[price]) break;
    }
    return bought;
}
