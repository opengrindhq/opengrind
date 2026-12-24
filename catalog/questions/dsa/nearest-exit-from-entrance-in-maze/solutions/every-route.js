/**
 * @param {string[][]} maze
 * @param {number[]} entrance
 * @return {number}
 */
function nearestExit(maze, entrance) {
    // Walk every route that never revisits a cell, and keep the shortest one that ends at an exit.
    const rows = maze.length, cols = maze[0].length;
    const dr = [-1, 1, 0, 0];
    const dc = [0, 0, -1, 1];
    let best = -1;
    // Each stack entry is [row, col, steps, route]. A cell in a route is stored as row * cols + col.
    const stack = [[entrance[0], entrance[1], 0, new Set([entrance[0] * cols + entrance[1]])]];
    while (stack.length > 0) {
        const [r, c, steps, route] = stack.pop();
        if (steps > 0 && (r === 0 || r === rows - 1 || c === 0 || c === cols - 1)) {
            if (best === -1 || steps < best) best = steps;
            continue;
        }
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && maze[nr][nc] === '.' && !route.has(nr * cols + nc)) {
                stack.push([nr, nc, steps + 1, new Set(route).add(nr * cols + nc)]);
            }
        }
    }
    return best;
}
