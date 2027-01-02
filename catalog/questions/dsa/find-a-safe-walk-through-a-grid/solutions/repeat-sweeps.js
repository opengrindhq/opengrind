function findSafeWalk(grid, health) {
    const m = grid.length, n = grid[0].length;
    const best = Array.from({length: m}, () => new Array(n).fill(Infinity));
    best[0][0] = grid[0][0];
    const moves = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    let sweep = 0;
    let lowered = 1;  // so that the first sweep runs
    while (lowered > 0) {
        sweep++;
        lowered = 0;
        for (let i = 0; i < m; i++) {
            for (let j = 0; j < n; j++) {
                let lowest = Infinity;
                for (const [di, dj] of moves) {
                    const a = i + di, b = j + dj;
                    if (a < 0 || a >= m || b < 0 || b >= n) continue;
                    lowest = Math.min(lowest, best[a][b]);
                }
                const cost = lowest + grid[i][j];
                if (cost < best[i][j]) {
                    best[i][j] = cost;
                    lowered++;
                }
            }
        }
    }
    return best[m - 1][n - 1] < health;
}
