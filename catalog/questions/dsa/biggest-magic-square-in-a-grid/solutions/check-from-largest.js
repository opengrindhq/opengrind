/**
 * @param {number[][]} grid
 * @return {number}
 */
function largestMagicSquare(grid) {
    const m = grid.length, n = grid[0].length;
    // rowSum[i][j]: total of row i before column j. colSum[i][j]: total of column j before row i.
    const rowSum = Array.from({ length: m }, () => new Array(n + 1).fill(0));
    const colSum = Array.from({ length: m + 1 }, () => new Array(n).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            rowSum[i][j + 1] = rowSum[i][j] + grid[i][j];
            colSum[i + 1][j] = colSum[i][j] + grid[i][j];
        }
    }
    // downRight[i][j] and downLeft[i][j] total the diagonals that end just above and left of (i, j).
    const downRight = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    const downLeft = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            downRight[i + 1][j + 1] = downRight[i][j] + grid[i][j];
        }
        for (let j = n - 1; j >= 0; j--) {
            downLeft[i + 1][j] = downLeft[i][j + 1] + grid[i][j];
        }
    }

    for (let k = Math.min(m, n); k >= 2; k--) {
        for (let i = 0; i + k <= m; i++) {
            for (let j = 0; j + k <= n; j++) {
                const target = rowSum[i][j + k] - rowSum[i][j];
                let ok = true;
                for (let t = 0; t < k && ok; t++) {
                    ok = rowSum[i + t][j + k] - rowSum[i + t][j] === target &&
                        colSum[i + k][j + t] - colSum[i][j + t] === target;
                }
                ok = ok && downRight[i + k][j + k] - downRight[i][j] === target;
                ok = ok && downLeft[i + k][j] - downLeft[i][j + k] === target;
                if (ok) return k;
            }
        }
    }
    return 1;
}
