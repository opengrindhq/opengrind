function getBiggestThree(grid) {
    const m = grid.length, n = grid[0].length;
    // Padded by one row and one column on each side, so every lookup stays inside the arrays.
    const downRight = Array.from({length: m + 2}, () => new Array(n + 2).fill(0));
    const downLeft = Array.from({length: m + 2}, () => new Array(n + 2).fill(0));
    for (let i = 1; i <= m; i++) {
        for (let j = 1; j <= n; j++) {
            downRight[i][j] = grid[i - 1][j - 1] + downRight[i - 1][j - 1];
            downLeft[i][j] = grid[i - 1][j - 1] + downLeft[i - 1][j + 1];
        }
    }
    const sums = new Set();
    for (let r = 1; r <= m; r++) {
        for (let c = 1; c <= n; c++) {
            sums.add(grid[r - 1][c - 1]);
            for (let k = 1; r - k >= 1 && r + k <= m && c - k >= 1 && c + k <= n; k++) {
                sums.add(downRight[r - 1][c + k - 1] - downRight[r - k - 1][c - 1]
                    + downLeft[r + k - 1][c + 1] - downLeft[r - 1][c + k + 1]
                    + downRight[r + k][c] - downRight[r][c - k]
                    + downLeft[r][c - k] - downLeft[r - k][c]);
            }
        }
    }
    return [...sums].sort((a, b) => b - a).slice(0, 3);
}
