function minFlips(grid) {
    const m = grid.length, n = grid[0].length;
    let rows = 0, cols = 0;
    for (let i = 0; i < m; i++)
        for (let j = 0; j < Math.floor(n / 2); j++)
            if (grid[i][j] !== grid[i][n - 1 - j]) rows++;
    for (let j = 0; j < n; j++)
        for (let i = 0; i < Math.floor(m / 2); i++)
            if (grid[i][j] !== grid[m - 1 - i][j]) cols++;
    return Math.min(rows, cols);
}
