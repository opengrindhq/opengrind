/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumObstacles(grid) {
    const rows = grid.length, cols = grid[0].length;
    const cost = Array.from({ length: rows }, () => new Array(cols).fill(Infinity));
    cost[0][0] = 0;
    // A double-ended queue in one array: the front moves left, the back moves right. Each cell joins once,
    // so there is room for every cell on either side. An item is [walls knocked down so far, row, column].
    const cells = rows * cols;
    const queue = new Array(2 * cells);
    let head = cells, tail = cells;
    queue[tail++] = [0, 0, 0];
    const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
    while (head < tail) {
        const [walls, r, c] = queue[head++];
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
            const step = grid[nr][nc];
            if (walls + step < cost[nr][nc]) {
                cost[nr][nc] = walls + step;
                // Open ground costs nothing, so it goes to the front; a wall costs one, so it waits at the back.
                if (step === 0) queue[--head] = [walls + step, nr, nc];
                else queue[tail++] = [walls + step, nr, nc];
            }
        }
    }
    return cost[rows - 1][cols - 1];
}
