function getBiggestThree(grid) {
    const m = grid.length, n = grid[0].length;
    // Padded by one row and one column on each side, so every lookup stays inside the arrays.
    const downRight = Array.from({length: m + 2}, () => new Array(n + 2).fill(0));
    const downLeft = Array.from({length: m + 2}, () => new Array(n + 2).fill(0));
    for (let i = 1; i <= m; i++) {
        for (let j = 1; j <= n; j++) {
            const value = grid[i - 1][j - 1];
            const aboveLeft = downRight[i - 1][j - 1];
            const aboveRight = downLeft[i - 1][j + 1];
            downRight[i][j] = value + aboveLeft;
            downLeft[i][j] = value + aboveRight;
        }
    }
    const sums = new Set();
    // From here rows and columns count from 1, as in the padded arrays.
    for (let r = 1; r <= m; r++) {
        for (let c = 1; c <= n; c++) {
            sums.add(grid[r - 1][c - 1]);
            for (let k = 1; r - k >= 1 && r + k <= m && c - k >= 1 && c + k <= n; k++) {
                const top = r - k, bottom = r + k, left = c - k, right = c + k;
                // Each side is named after the one corner it counts, so no corner is counted twice.
                const topSide = downRight[r - 1][right - 1] - downRight[top - 1][c - 1];
                const rightSide = downLeft[bottom - 1][c + 1] - downLeft[r - 1][right + 1];
                const bottomSide = downRight[bottom][c] - downRight[r][left];
                const leftSide = downLeft[r][left] - downLeft[top][c];
                const total = topSide + rightSide + bottomSide + leftSide;
                sums.add(total);
            }
        }
    }
    return [...sums].sort((a, b) => b - a).slice(0, 3);
}
