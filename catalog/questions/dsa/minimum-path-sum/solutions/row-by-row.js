function minPathSum(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    const best = new Array(cols).fill(0);
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (r === 0 && c === 0) {
                best[c] = grid[0][0];
            } else if (r === 0) {
                const left = best[c - 1];
                best[c] = left + grid[r][c];
            } else if (c === 0) {
                const above = best[c];
                best[c] = above + grid[r][c];
            } else {
                const above = best[c];  // not written in this row yet: still the row above's total
                const left = best[c - 1];  // just written: this row's total
                best[c] = Math.min(above, left) + grid[r][c];
            }
        }
    }
    return best[cols - 1];
}
