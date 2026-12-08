function minPathSum(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    const best = new Array(cols).fill(0);
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (r === 0 && c === 0) {
                best[c] = grid[0][0];
            } else if (r === 0) {
                best[c] = best[c - 1] + grid[r][c];
            } else if (c === 0) {
                best[c] = best[c] + grid[r][c];
            } else {
                best[c] = Math.min(best[c], best[c - 1]) + grid[r][c];
            }
        }
    }
    return best[cols - 1];
}
