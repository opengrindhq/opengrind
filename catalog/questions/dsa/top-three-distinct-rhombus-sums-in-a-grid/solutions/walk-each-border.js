function getBiggestThree(grid) {
    const m = grid.length, n = grid[0].length;
    const sums = new Set();
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            sums.add(grid[r][c]);
            for (let k = 1; r - k >= 0 && r + k < m && c - k >= 0 && c + k < n; k++) {
                const top = r - k, bottom = r + k, left = c - k, right = c + k;
                let total = 0;
                // Walk the four sides at once, clockwise. Each side starts on a corner and stops before the next one.
                for (let t = 0; t < k; t++) {
                    total += grid[top + t][c + t] + grid[r + t][right - t];
                    total += grid[bottom - t][c - t] + grid[r - t][left + t];
                }
                sums.add(total);
            }
        }
    }
    return [...sums].sort((a, b) => b - a).slice(0, 3);
}
