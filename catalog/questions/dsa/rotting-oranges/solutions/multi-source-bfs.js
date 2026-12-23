/**
 * @param {number[][]} grid
 * @return {number}
 */
function orangesRotting(grid) {
    const rows = grid.length, cols = grid[0].length;
    const tray = grid.map(row => row.slice());
    const queue = [];
    let head = 0;
    let fresh = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (tray[r][c] === 2) queue.push([r, c, 0]);
            else if (tray[r][c] === 1) fresh++;
        }
    }
    let minutes = 0;
    const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
    while (head < queue.length) {
        const [r, c, t] = queue[head++];
        minutes = Math.max(minutes, t);
        const nt = t + 1;
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && tray[nr][nc] === 1) {
                tray[nr][nc] = 2;
                fresh--;
                queue.push([nr, nc, nt]);
            }
        }
    }
    return fresh === 0 ? minutes : -1;
}
