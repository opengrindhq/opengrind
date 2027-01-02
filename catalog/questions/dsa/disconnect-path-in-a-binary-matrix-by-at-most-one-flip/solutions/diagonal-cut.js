/**
 * @param {number[][]} grid
 * @return {boolean}
 */
function isPossibleToCutPath(grid) {
    const m = grid.length, n = grid[0].length;
    // fromStart[i][j]: a route of 1s reaches cell (i, j) from the top-left corner.
    const fromStart = Array.from({ length: m }, () => new Array(n).fill(false));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === 1) {
                if (i === 0 && j === 0) {
                    fromStart[i][j] = true;
                } else {
                    const above = i > 0 && fromStart[i - 1][j];
                    const left = j > 0 && fromStart[i][j - 1];
                    fromStart[i][j] = above || left;
                }
            }
        }
    }
    if (!fromStart[m - 1][n - 1]) return true;
    // toEnd[row][col]: a route of 1s runs from cell (row, col) to the bottom-right corner.
    const toEnd = Array.from({ length: m }, () => new Array(n).fill(false));
    for (let row = m - 1; row >= 0; row--) {
        for (let col = n - 1; col >= 0; col--) {
            if (grid[row][col] === 1) {
                if (row === m - 1 && col === n - 1) {
                    toEnd[row][col] = true;
                } else {
                    const below = row < m - 1 && toEnd[row + 1][col];
                    const right = col < n - 1 && toEnd[row][col + 1];
                    toEnd[row][col] = below || right;
                }
            }
        }
    }
    // Every route takes exactly one cell from each diagonal i + j = d, so gather the route cells of each diagonal.
    const routeCells = Array.from({ length: m + n - 1 }, () => []);
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (fromStart[i][j] && toEnd[i][j]) routeCells[i + j].push([i, j]);
        }
    }
    // A diagonal with one route cell holds the cut. The corners sit on the first and last diagonals, so skip those.
    for (let d = 1; d < m + n - 2; d++) {
        const count = routeCells[d].length;
        if (count === 1) return true;
    }
    return false;
}
