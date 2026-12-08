/**
 * @param {number[][]} grid
 * @return {number}
 */
function greatestScoreGain(grid) {
    const m = grid.length, n = grid[0].length;
    const lowest = Array.from({length: m}, () => new Array(n).fill(Infinity));
    let best = -Infinity;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            let before = Infinity;
            if (i > 0) before = Math.min(before, lowest[i - 1][j]);
            if (j > 0) before = Math.min(before, lowest[i][j - 1]);
            if (before !== Infinity) best = Math.max(best, grid[i][j] - before);
            lowest[i][j] = Math.min(grid[i][j], before);
        }
    }
    return best;
}
