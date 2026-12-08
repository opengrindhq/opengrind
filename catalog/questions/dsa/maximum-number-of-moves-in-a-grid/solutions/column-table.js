/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxMoves(grid) {
    const rows = grid.length, cols = grid[0].length;
    let best = new Array(rows).fill(0);
    for (let c = cols - 2; c >= 0; c--) {
        const next = new Array(rows).fill(0);
        for (let r = 0; r < rows; r++) {
            for (let nr = r - 1; nr <= r + 1; nr++) {
                if (nr >= 0 && nr < rows && grid[nr][c + 1] > grid[r][c]) {
                    next[r] = Math.max(next[r], best[nr] + 1);
                }
            }
        }
        best = next;
    }
    return Math.max(...best);
}
