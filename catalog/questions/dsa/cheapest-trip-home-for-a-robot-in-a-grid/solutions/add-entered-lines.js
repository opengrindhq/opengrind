/**
 * @param {number[]} startPos
 * @param {number[]} homePos
 * @param {number[]} rowCosts
 * @param {number[]} colCosts
 * @return {number}
 */
function cheapestTripHome(startPos, homePos, rowCosts, colCosts) {
    let row = startPos[0], col = startPos[1];
    const homeRow = homePos[0], homeCol = homePos[1];
    let total = 0;
    // Walk straight home, paying for each line as we enter it. The start lines are never entered.
    while (row !== homeRow || col !== homeCol) {
        let paid;
        if (row !== homeRow) {
            row += homeRow > row ? 1 : -1;
            paid = rowCosts[row];
        } else {
            col += homeCol > col ? 1 : -1;
            paid = colCosts[col];
        }
        total += paid;
    }
    return total;
}
