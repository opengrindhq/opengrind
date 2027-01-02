/**
 * @param {number[][]} grid
 * @return {number}
 */
function greatestScoreGain(grid) {
    const m = grid.length, n = grid[0].length;
    let best = -Infinity;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            // before: the lowest value among all the cells a move to (i, j) can start from.
            let before = Infinity;
            for (let a = 0; a <= i; a++) {
                for (let b = 0; b <= j; b++) {
                    if (a < i || b < j) before = Math.min(before, grid[a][b]);
                }
            }
            if (before < Infinity) {
                const gain = grid[i][j] - before;
                best = Math.max(best, gain);
            }
        }
    }
    return best;
}
