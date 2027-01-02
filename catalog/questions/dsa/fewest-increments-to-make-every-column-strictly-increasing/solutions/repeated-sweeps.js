/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumOperations(grid) {
    const cells = grid.map((line) => [...line]);
    let total = 0;
    while (true) {
        let raised = 0;  // cells this sweep adds 1 to
        for (let row = 1; row < cells.length; row++) {
            for (let col = 0; col < cells[0].length; col++) {
                if (cells[row][col] <= cells[row - 1][col]) {
                    cells[row][col]++;
                    raised++;
                }
            }
        }
        total += raised;
        if (raised === 0) return total;
    }
}
