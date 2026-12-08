/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumOperations(grid) {
    let total = 0;
    for (let col = 0; col < grid[0].length; col++) {
        let below = -1;  // the value the next cell has to beat
        for (const row of grid) {
            const value = Math.max(row[col], below + 1);
            total += value - row[col];
            below = value;
        }
    }
    return total;
}
