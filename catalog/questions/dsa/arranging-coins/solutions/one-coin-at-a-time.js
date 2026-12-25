/**
 * @param {number} n
 * @return {number}
 */
function arrangeCoins(n) {
    let rows = 0, rowSize = 1, placed = 0;
    for (let coin = 0; coin < n; coin++) {
        placed++;
        if (placed === rowSize) {  // the row is full: count it and start one a coin longer
            rows++;
            rowSize++;
            placed = 0;
        }
    }
    return rows;
}
