/**
 * @param {number} n
 * @param {number[][]} mines
 * @return {number}
 */
function orderOfLargestPlusSign(n, mines) {
    const grid = Array.from({length: n}, () => new Array(n).fill(1));
    for (const [mineRow, mineCol] of mines) {
        grid[mineRow][mineCol] = 0;
    }
    // Consecutive ones ending at each cell in each direction, the cell itself included.
    const up = Array.from({length: n}, () => new Array(n).fill(0));
    const left = Array.from({length: n}, () => new Array(n).fill(0));
    const down = Array.from({length: n}, () => new Array(n).fill(0));
    const right = Array.from({length: n}, () => new Array(n).fill(0));
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c]) {
                up[r][c] = (r > 0 ? up[r - 1][c] : 0) + 1;
                left[r][c] = (c > 0 ? left[r][c - 1] : 0) + 1;
            }
        }
    }
    for (let i = n - 1; i >= 0; i--) {
        for (let j = n - 1; j >= 0; j--) {
            if (grid[i][j]) {
                down[i][j] = (i < n - 1 ? down[i + 1][j] : 0) + 1;
                right[i][j] = (j < n - 1 ? right[i][j + 1] : 0) + 1;
            }
        }
    }
    // A plus sign is as big as its shortest arm lets it be.
    const order = Array.from({length: n}, () => new Array(n).fill(0));
    let best = 0;
    for (let row = 0; row < n; row++) {
        for (let col = 0; col < n; col++) {
            order[row][col] = Math.min(up[row][col], down[row][col], left[row][col], right[row][col]);
            best = Math.max(best, order[row][col]);
        }
    }
    return best;
}
