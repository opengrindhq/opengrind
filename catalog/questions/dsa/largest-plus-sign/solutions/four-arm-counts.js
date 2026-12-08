/**
 * @param {number} n
 * @param {number[][]} mines
 * @return {number}
 */
function orderOfLargestPlusSign(n, mines) {
    const grid = Array.from({length: n}, () => new Array(n).fill(1));
    for (const [r, c] of mines) {
        grid[r][c] = 0;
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
    for (let r = n - 1; r >= 0; r--) {
        for (let c = n - 1; c >= 0; c--) {
            if (grid[r][c]) {
                down[r][c] = (r < n - 1 ? down[r + 1][c] : 0) + 1;
                right[r][c] = (c < n - 1 ? right[r][c + 1] : 0) + 1;
            }
        }
    }
    let best = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            best = Math.max(best, Math.min(up[r][c], down[r][c], left[r][c], right[r][c]));
        }
    }
    return best;
}
