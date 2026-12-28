/**
 * @param {string[][]} grid
 * @return {boolean}
 */
function hasValidPath(grid) {
    const m = grid.length, n = grid[0].length;
    const change = { "(": 1, ")": -1 };

    // balance: brackets opened minus brackets closed, this cell included.
    function walk(i, j, balance) {
        if (balance < 0) return false;
        if (i === m - 1 && j === n - 1) return balance === 0;
        if (i + 1 < m && walk(i + 1, j, balance + change[grid[i + 1][j]])) return true;
        if (j + 1 < n && walk(i, j + 1, balance + change[grid[i][j + 1]])) return true;
        return false;
    }

    return walk(0, 0, change[grid[0][0]]);
}
