function countPaths(grid, k) {
    const MOD = 1000000007;
    const n = grid.length, m = grid[0].length;
    const nobody = new Array(k + 1).fill(0);
    let aboveRow = Array.from({length: m}, () => new Array(k + 1).fill(0));
    for (let i = 0; i < n; i++) {
        // row[j][total] is how many paths reach cell (i, j) with exactly that many coins.
        const row = Array.from({length: m}, () => new Array(k + 1).fill(0));
        for (let j = 0; j < m; j++) {
            const coins = grid[i][j];
            const boxes = row[j];
            if (i === 0 && j === 0) {
                if (coins <= k) boxes[coins] = 1;
                continue;
            }
            const above = aboveRow[j];  // all zeros in the first row
            const left = j > 0 ? row[j - 1] : nobody;
            // Totals above k have no box: coins are never negative, so they can't come back down.
            for (let total = coins; total <= k; total++) {
                const before = total - coins;
                boxes[total] = (above[before] + left[before]) % MOD;
            }
        }
        aboveRow = row;
    }
    return aboveRow[m - 1][k];
}
