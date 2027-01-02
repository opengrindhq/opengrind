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
            // The rectangles above and to the left together cover every cell a move here can start from.
            const above = i > 0 ? lowest[i - 1][j] : Infinity;
            const left = j > 0 ? lowest[i][j - 1] : Infinity;
            const before = Math.min(above, left);
            if (before < Infinity) {
                const gain = grid[i][j] - before;
                best = Math.max(best, gain);
            }
            lowest[i][j] = Math.min(grid[i][j], before);
        }
    }
    return best;
}
