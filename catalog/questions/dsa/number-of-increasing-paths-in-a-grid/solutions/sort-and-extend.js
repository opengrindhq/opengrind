function countPaths(grid) {
    const MOD = 1000000007;
    const m = grid.length, n = grid[0].length;
    const cells = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) cells.push([grid[i][j], i, j]);
    }
    // Biggest values first, so every strictly bigger neighbour is finished before its smaller neighbour.
    cells.sort((p, q) => q[0] - p[0]);
    const steps = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    const ways = Array.from({ length: m }, () => new Array(n).fill(0)); // paths that start at each cell
    let total = 0;
    for (const [v, i, j] of cells) {
        // Every increasing path that goes on into a bigger neighbour.
        let onward = 0;
        for (const [di, dj] of steps) {
            const a = i + di, b = j + dj;
            if (a >= 0 && a < m && b >= 0 && b < n && grid[a][b] > v) onward += ways[a][b];
        }
        // The cell alone, plus all of those.
        ways[i][j] = (1 + onward) % MOD;
        total = (total + ways[i][j]) % MOD;
    }
    return total;
}
