/**
 * @param {number[][]} grid
 * @return {boolean}
 */
function canReachWithKey(grid) {
    const n = grid.length;
    const INF = 2;
    const best = Array.from({length: n}, () => new Array(n).fill(INF));
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (i === 0 && j === 0) {
                best[0][0] = grid[0][0];
                continue;
            }
            let prev = INF;
            if (i > 0) prev = Math.min(prev, best[i - 1][j]);
            if (j > 0) prev = Math.min(prev, best[i][j - 1]);
            best[i][j] = Math.min(INF, prev + grid[i][j]);
        }
    }
    return best[n - 1][n - 1] <= 1;
}
