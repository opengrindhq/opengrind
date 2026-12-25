/**
 * @param {number} n
 * @return {number}
 */
function arrangeCoins(n) {
    let rows = 0;
    while (n >= rows + 1) {  // enough coins are left for the next row
        rows++;
        n -= rows;
    }
    return rows;
}
