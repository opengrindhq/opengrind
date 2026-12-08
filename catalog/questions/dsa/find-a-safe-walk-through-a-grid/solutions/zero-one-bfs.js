function findSafeWalk(grid, health) {
    const m = grid.length, n = grid[0].length;
    const best = Array.from({length: m}, () => new Array(n).fill(Infinity));
    best[0][0] = grid[0][0];
    // A double-ended queue kept in one array, with items between head and tail. Each cell is improved at
    // most twice, so the room on each side is enough for every push.
    const half = 2 * m * n + 5;
    const buf = new Array(2 * half);
    let head = half, tail = half;
    buf[tail++] = [0, 0];
    const moves = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    while (head < tail) {
        const [i, j] = buf[head++];
        for (const [di, dj] of moves) {
            const a = i + di, b = j + dj;
            if (a < 0 || a >= m || b < 0 || b >= n) continue;
            const cost = best[i][j] + grid[a][b];
            if (cost < best[a][b]) {
                best[a][b] = cost;
                if (grid[a][b] === 0) buf[--head] = [a, b];
                else buf[tail++] = [a, b];
            }
        }
    }
    return best[m - 1][n - 1] < health;
}
