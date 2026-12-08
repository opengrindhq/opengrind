/**
 * @param {number[][]} grid
 * @return {number}
 */
function shortestPathBinaryMatrix(grid) {
    const n = grid.length;
    if (grid[0][0] === 1 || grid[n - 1][n - 1] === 1) return -1;
    const seen = Array.from({ length: n }, () => new Array(n).fill(false));
    const queue = [[0, 0, 1]];
    seen[0][0] = true;
    let head = 0;
    while (head < queue.length) {
        const [r, c, squares] = queue[head++];
        if (r === n - 1 && c === n - 1) return squares;
        for (let dr = -1; dr <= 1; dr++) {
            for (let dc = -1; dc <= 1; dc++) {
                const nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] === 0) {
                    seen[nr][nc] = true;
                    queue.push([nr, nc, squares + 1]);
                }
            }
        }
    }
    return -1;
}
