function countPaths(grid, k) {
    const MOD = 1000000007;
    const n = grid.length, m = grid[0].length;

    // Paths from (i, j) to the end that finish on k. total already holds this cell's coins.
    function walk(i, j, total) {
        if (total > k) return 0;  // coins are never negative, so the total can't come back down
        if (i === n - 1 && j === m - 1) return total === k ? 1 : 0;
        let ways = 0;
        if (j + 1 < m) ways += walk(i, j + 1, total + grid[i][j + 1]);
        if (i + 1 < n) ways += walk(i + 1, j, total + grid[i + 1][j]);
        return ways % MOD;
    }

    return walk(0, 0, grid[0][0]);
}
