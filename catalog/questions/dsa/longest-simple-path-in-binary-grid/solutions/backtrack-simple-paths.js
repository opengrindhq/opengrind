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
    const visited = Array.from({length: n}, () => new Array(m).fill(false));
    let best = -1;
    const ddx = [-1, 1, 0, 0], ddy = [0, 0, -1, 1];
    function walk(x, y, steps) {
        if (x === dx && y === dy) {
            best = Math.max(best, steps);
            return;
        }
        visited[x][y] = true;
        for (let k = 0; k < 4; k++) {
            const nx = x + ddx[k], ny = y + ddy[k];
            if (nx >= 0 && nx < n && ny >= 0 && ny < m && grid[nx][ny] === 1 && !visited[nx][ny]) {
                walk(nx, ny, steps + 1);
            }
        }
        visited[x][y] = false;
    }
    walk(sx, sy, 0);
    return best;
}
