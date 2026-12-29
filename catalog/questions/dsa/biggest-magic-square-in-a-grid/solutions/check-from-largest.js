/**
 * @param {number[][]} grid
 * @return {number}
 */
function largestMagicSquare(grid) {
    const m = grid.length, n = grid[0].length;
    // rowSum[r][c]: total of row r before column c. colSum[r][c]: total of column c before row r.
    const rowSum = Array.from({ length: m }, () => new Array(n + 1).fill(0));
    const colSum = Array.from({ length: m + 1 }, () => new Array(n).fill(0));
    // downRight[r][c]: total of the diagonal that runs down and right and ends at cell (r - 1, c - 1).
    // downLeft[r][c]: total of the diagonal that runs down and left and ends at cell (r - 1, c).
    const downRight = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    const downLeft = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let r = 0; r < m; r++) {
        const below = r + 1;
        for (let c = 0; c < n; c++) {
            rowSum[r][c + 1] = rowSum[r][c] + grid[r][c];
            colSum[below][c] = colSum[r][c] + grid[r][c];
            downRight[below][c + 1] = downRight[r][c] + grid[r][c];
            downLeft[below][c] = downLeft[r][c + 1] + grid[r][c];
        }
    }

    for (let side = Math.min(m, n); side >= 2; side--) {
        for (let top = 0; top + side <= m; top++) {
            for (let left = 0; left + side <= n; left++) {
                const bottom = top + side, right = left + side;
                const target = rowSum[top][right] - rowSum[top][left];
                const mainTotal = downRight[bottom][right] - downRight[top][left];
                const otherTotal = downLeft[bottom][left] - downLeft[top][right];
                let ok = mainTotal === target && otherTotal === target;
                for (let step = 0; ok && step < side; step++) {
                    const r = top + step, c = left + step;
                    const rowTotal = rowSum[r][right] - rowSum[r][left];
                    const colTotal = colSum[bottom][c] - colSum[top][c];
                    ok = rowTotal === target && colTotal === target;
                }
                if (ok) return side;
            }
        }
    }
    return 1;
}
