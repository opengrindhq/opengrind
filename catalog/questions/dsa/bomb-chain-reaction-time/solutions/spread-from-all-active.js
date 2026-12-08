/**
 * @param {number[][]} grid
 * @return {number}
 */
function detonationTime(grid) {
    const rows = grid.length, cols = grid[0].length;
    const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
    const queue = [];
    let bombs = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] !== 0) bombs++;
            if (grid[r][c] === 2) {
                seen[r][c] = true;
                queue.push([r, c, 1]);
            }
        }
    }
    if (bombs === 0) return 0;
    const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
    let last = 0, exploded = 0;
    for (let head = 0; head < queue.length; head++) {
        const [r, c, minute] = queue[head];
        exploded++;
        last = minute;
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && grid[nr][nc] === 1) {
                seen[nr][nc] = true;
                queue.push([nr, nc, minute + 1]);
            }
        }
    }
    return exploded === bombs ? last : -1;
}
