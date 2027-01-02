function findSafeWalk(grid, health) {
    const m = grid.length, n = grid[0].length;
    const best = Array.from({length: m}, () => new Array(n).fill(Infinity));
    best[0][0] = grid[0][0];
    // A double-ended queue kept in one array, with items between head and tail. Each item is the
    // damage so far, the row and the column. Each cell joins once, so the room on each side is enough.
    const half = 2 * m * n + 5;
    const queue = new Array(2 * half);
    let head = half, tail = half;
    queue[tail++] = [grid[0][0], 0, 0];
    const moves = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    while (head < tail) {
        const [damage, i, j] = queue[head++];
        for (const [di, dj] of moves) {
            const a = i + di, b = j + dj;
            if (a < 0 || a >= m || b < 0 || b >= n) continue;
            const cost = damage + grid[a][b];
            if (cost < best[a][b]) {
                best[a][b] = cost;
                if (grid[a][b] === 0) queue[--head] = [cost, a, b];
                else queue[tail++] = [cost, a, b];
            }
        }
    }
    return best[m - 1][n - 1] < health;
}
