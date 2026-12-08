/**
 * @param {string[][]} grid
 * @return {boolean}
 */
function containsCycle(grid) {
    const rows = grid.length, cols = grid[0].length;
    const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (seen[r][c]) continue;
            seen[r][c] = true;
            const queue = [[r, c, -1, -1]];  // cell, then the cell it was reached from
            for (let head = 0; head < queue.length; head++) {
                const [x, y, px, py] = queue[head];
                for (const [dx, dy] of steps) {
                    const nx = x + dx, ny = y + dy;
                    if (nx < 0 || nx >= rows || ny < 0 || ny >= cols || grid[nx][ny] !== grid[x][y]) continue;
                    if (nx === px && ny === py) continue;
                    if (seen[nx][ny]) return true;
                    seen[nx][ny] = true;
                    queue.push([nx, ny, x, y]);
                }
            }
        }
    }
    return false;
}
