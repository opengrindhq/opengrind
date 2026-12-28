/**
 * @param {number} numBottles
 * @param {number} numExchange
 * @return {number}
 */
function maxBottlesDrunk(numBottles, numExchange) {
    let drunk = numBottles, empty = numBottles, price = numExchange;
    while (empty >= price) {
        const left = empty - price;
        empty = left + 1; // the new bottle, once drunk, is an empty too
        drunk++;
        price++;
    }
    return drunk;
}
