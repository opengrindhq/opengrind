/**
 * @param {number[][]} grid
 * @return {boolean}
 */
function isPossibleToCutPath(grid) {
    const m = grid.length, n = grid[0].length;
    let reached = reach(grid, m, n);
    if (!reached[m - 1][n - 1]) return true;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if ((i === 0 && j === 0) || (i === m - 1 && j === n - 1)) continue;
            grid[i][j] ^= 1;
            reached = reach(grid, m, n);
            grid[i][j] ^= 1;
            if (!reached[m - 1][n - 1]) return true;
        }
    }
    return false;
}

// Every cell a route of 1s from the top-left corner can get to, row by row.
function reach(grid, m, n) {
    const seen = Array.from({ length: m }, () => new Array(n).fill(false));
    seen[0][0] = true;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === 1 && ((i > 0 && seen[i - 1][j]) || (j > 0 && seen[i][j - 1]))) seen[i][j] = true;
        }
    }
    return seen;
}
