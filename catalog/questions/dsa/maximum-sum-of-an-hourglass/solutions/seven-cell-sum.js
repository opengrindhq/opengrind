/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxSum(grid) {
    const m = grid.length, n = grid[0].length;
    let best = 0;  // every cell is at least 0, so no hourglass total is below 0
    for (let r = 0; r + 2 < m; r++) {
        for (let c = 0; c + 2 < n; c++) {
            const total = grid[r][c] + grid[r][c + 1] + grid[r][c + 2]
                + grid[r + 1][c + 1]
                + grid[r + 2][c] + grid[r + 2][c + 1] + grid[r + 2][c + 2];
            best = Math.max(best, total);
        }
    }
    return best;
}
