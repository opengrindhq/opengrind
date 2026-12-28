function surfaceArea(grid) {
    const n = grid.length;
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const v = grid[i][j];
            if (v === 0) {
                continue;
            }
            total += 2;  // top and bottom
            for (const [di, dj] of dirs) {
                const ni = i + di, nj = j + dj;
                const neighbour = (ni >= 0 && ni < n && nj >= 0 && nj < n) ? grid[ni][nj] : 0;
                const exposed = Math.max(0, v - neighbour);  // the part of this wall that rises above the neighbour
                total += exposed;
            }
        }
    }
    return total;
}
