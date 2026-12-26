/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxMoves(grid) {
    const rows = grid.length, cols = grid[0].length;
    // A cell's count is the most steps you can make from it. best holds one column of counts.
    let best = new Array(rows).fill(0);
    for (let c = cols - 2; c >= 0; c--) {
        const after = best;  // the counts of the column to the right
        best = new Array(rows).fill(0);
        for (let r = 0; r < rows; r++) {
            const here = grid[r][c];
            const up = r - 1, down = r + 1, right = c + 1;
            for (let nr = up; nr <= down; nr++) {
                if (nr >= 0 && nr < rows && grid[nr][right] > here) {
                    best[r] = Math.max(best[r], after[nr] + 1);
                }
            }
        }
    }
    return Math.max(...best);
}
