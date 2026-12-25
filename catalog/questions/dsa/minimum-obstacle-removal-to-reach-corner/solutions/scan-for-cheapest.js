/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumObstacles(grid) {
    const rows = grid.length, cols = grid[0].length;
    const cells = rows * cols;
    const cost = new Array(cells).fill(Infinity);
    cost[0] = 0;
    const done = new Array(cells).fill(false);
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    for (let turn = 1; turn <= cells; turn++) {
        // Find the unfinished cell that is cheapest to reach, by looking at every cell.
        let best = Infinity, at = -1;
        for (let i = 0; i < cells; i++) {
            if (!done[i] && cost[i] < best) {
                best = cost[i];
                at = i;
            }
        }
        if (at === -1) break;
        done[at] = true;
        const r = Math.floor(at / cols), c = at % cols;
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            const nxt = nr * cols + nc;
            if (!done[nxt] && best + grid[nr][nc] < cost[nxt]) cost[nxt] = best + grid[nr][nc];
        }
    }
    return cost[cells - 1];
}
