function countPaths(grid) {
    const MOD = 1000000007;
    const m = grid.length, n = grid[0].length;
    const cells = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) cells.push([grid[i][j], i, j]);
    }
    cells.sort((a, b) => b[0] - a[0]);
    const steps = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    const ways = Array.from({ length: m }, () => new Array(n).fill(0));
    let total = 0;
    for (const [v, i, j] of cells) {
        let count = 1;
        for (const [di, dj] of steps) {
            const ni = i + di, nj = j + dj;
            if (ni >= 0 && ni < m && nj >= 0 && nj < n && grid[ni][nj] > v) count += ways[ni][nj];
        }
        ways[i][j] = count % MOD;
        total = (total + ways[i][j]) % MOD;
    }
    return total;
}
