function minFlips(grid) {
    const m = grid.length, n = grid[0].length;
    let row_flips = 0;
    for (let r = 0; r < m; r++) {
        for (let left = 0; left < Math.floor(n / 2); left++) {
            const right = n - 1 - left;
            if (grid[r][left] !== grid[r][right]) row_flips++;  // one flip fixes this pair and touches no other
        }
    }
    let col_flips = 0;
    for (let c = 0; c < n; c++) {
        for (let top = 0; top < Math.floor(m / 2); top++) {
            const bottom = m - 1 - top;
            if (grid[top][c] !== grid[bottom][c]) col_flips++;
        }
    }
    return Math.min(row_flips, col_flips);
}
