// Look along row i, then down column j, for a server other than this one.
function hasCompany(grid, i, j) {
    for (let c = 0; c < grid[0].length; c++) {
        if (c !== j && grid[i][c] === 1) return true;
    }
    for (let r = 0; r < grid.length; r++) {
        if (r !== i && grid[r][j] === 1) return true;
    }
    return false;
}

/**
 * @param {number[][]} grid
 * @return {number}
 */
function countServers(grid) {
    const m = grid.length, n = grid[0].length;
    let total = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === 1 && hasCompany(grid, i, j)) total++;
        }
    }
    return total;
}
