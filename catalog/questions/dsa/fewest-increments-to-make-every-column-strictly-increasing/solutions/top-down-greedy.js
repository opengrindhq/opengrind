/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumOperations(grid) {
    let total = 0;
    for (let col = 0; col < grid[0].length; col++) {
        let above = -1;  // what the cell above ended at; -1 lets the top cell stay
        for (let row = 0; row < grid.length; row++) {
            const value = grid[row][col];
            const ended = Math.max(value, above + 1);
            const added = ended - value;
            total += added;
            above = ended;
        }
    }
    return total;
}
