/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumVisitedCells(grid) {
    const m = grid.length, n = grid[0].length;
    const INF = Infinity;
    const cells = Array.from({ length: m }, () => new Array(n).fill(INF));
    cells[0][0] = 1;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (i === 0 && j === 0) continue;
            // Only cells in the same row to the left or the same column above can jump here.
            const sources = [];
            for (let k = 0; k < j; k++) if (k + grid[i][k] >= j) sources.push([i, k]);
            for (let k = 0; k < i; k++) if (k + grid[k][j] >= i) sources.push([k, j]);
            let before = INF;
            for (const [r, c] of sources) before = Math.min(before, cells[r][c]);
            cells[i][j] = before + 1;
        }
    }
    return cells[m - 1][n - 1] !== INF ? cells[m - 1][n - 1] : -1;
}
