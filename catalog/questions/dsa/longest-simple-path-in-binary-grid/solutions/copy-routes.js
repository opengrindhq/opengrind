/**
 * @param {number[][]} grid
 * @param {number} sx
 * @param {number} sy
 * @param {number} dx
 * @param {number} dy
 * @return {number}
 */
function longestSimplePath(grid, sx, sy, dx, dy) {
    const n = grid.length, m = grid[0].length;
    if (grid[sx][sy] === 0 || grid[dx][dy] === 0) return -1;
    let best = -1;
    const ddx = [-1, 1, 0, 0], ddy = [0, 0, -1, 1];
    // The route holds every cell used so far, and its last cell is where we stand.
    function walk(route) {
        const [x, y] = route[route.length - 1];
        if (x === dx && y === dy) {
            const steps = route.length - 1;
            best = Math.max(best, steps);
            return;
        }
        for (let k = 0; k < 4; k++) {
            const nx = x + ddx[k], ny = y + ddy[k];
            if (nx < 0 || nx >= n || ny < 0 || ny >= m || grid[nx][ny] === 0) continue;
            if (route.some(([rx, ry]) => rx === nx && ry === ny)) continue;
            walk([...route, [nx, ny]]);
        }
    }
    walk([[sx, sy]]);
    return best;
}
