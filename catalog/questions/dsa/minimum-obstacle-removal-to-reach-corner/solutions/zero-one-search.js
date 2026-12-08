/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumObstacles(grid) {
    const rows = grid.length, cols = grid[0].length;
    const cost = new Array(rows * cols).fill(Infinity);
    cost[0] = 0;
    // A double-ended queue in a flat buffer: the front moves left, the back moves right.
    const cap = 8 * rows * cols + 8;
    const buf = new Array(2 * cap);
    let head = cap, tail = cap;
    buf[tail++] = 0;
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    while (head < tail) {
        const at = buf[head++];
        const r = Math.floor(at / cols), c = at % cols;
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            const next = nr * cols + nc;
            const step = grid[nr][nc];
            if (cost[at] + step < cost[next]) {
                cost[next] = cost[at] + step;
                // Open ground costs nothing, so it goes to the front; a wall costs one, so it waits at the back.
                if (step === 0) buf[--head] = next;
                else buf[tail++] = next;
            }
        }
    }
    return cost[rows * cols - 1];
}
