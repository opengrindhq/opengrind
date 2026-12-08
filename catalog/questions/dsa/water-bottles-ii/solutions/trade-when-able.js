/**
 * @param {number} numBottles
 * @param {number} numExchange
 * @return {number}
 */
function maxBottlesDrunk(numBottles, numExchange) {
    let drunk = numBottles, empty = numBottles, price = numExchange;
    while (empty >= price) {
        // Pay `price` empties, drink the full bottle, and it comes back as one empty.
        empty = empty - price + 1;
        drunk++;
        price++;
    }
    return drunk;
}
