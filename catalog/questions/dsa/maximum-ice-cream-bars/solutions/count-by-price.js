/**
 * @param {number[]} costs
 * @param {number} coins
 * @return {number}
 */
function maxIceCream(costs, coins) {
    let highest = 0;
    for (const price of costs) highest = Math.max(highest, price);
    const counts = new Array(highest + 1).fill(0);
    for (const price of costs) counts[price]++;
    let bought = 0;
    for (let price = 1; price <= highest; price++) {
        const most = Math.floor(coins / price); // how many bars the coins cover at this price
        const affordable = Math.min(counts[price], most);
        const spend = affordable * price;
        bought += affordable;
        coins -= spend;
        if (affordable < counts[price]) break; // the coins left are below this price
    }
    return bought;
}
