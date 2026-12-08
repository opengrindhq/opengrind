/**
 * @param {number[]} startPos
 * @param {number[]} homePos
 * @param {number[]} rowCosts
 * @param {number[]} colCosts
 * @return {number}
 */
function cheapestTripHome(startPos, homePos, rowCosts, colCosts) {
    // Each line from the start toward the home is entered once. The start line itself is never entered.
    const enteredCost = (costs, from, to) => {
        let total = 0;
        if (to > from) {
            for (let i = from + 1; i <= to; i++) total += costs[i];
        } else {
            for (let i = to; i < from; i++) total += costs[i];
        }
        return total;
    };
    return enteredCost(rowCosts, startPos[0], homePos[0]) + enteredCost(colCosts, startPos[1], homePos[1]);
}
