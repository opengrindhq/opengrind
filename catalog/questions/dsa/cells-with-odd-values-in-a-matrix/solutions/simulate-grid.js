function oddCells(m, n, indices) {
    const grid = Array.from({ length: m }, () => new Array(n).fill(0));
    for (const [r, c] of indices) {
        for (let j = 0; j < n; j++) grid[r][j]++;
        for (let i = 0; i < m; i++) grid[i][c]++;
    }
    let odd = 0;
    for (const row of grid) {
        for (const value of row) odd += value % 2;
    }
    return odd;
}
