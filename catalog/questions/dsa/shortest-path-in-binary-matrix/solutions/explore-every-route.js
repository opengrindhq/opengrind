/**
 * @param {number[][]} grid
 * @return {number}
 */
function shortestPathBinaryMatrix(grid) {
    const n = grid.length;
    if (grid[0][0] === 1 || grid[n - 1][n - 1] === 1) return -1;
    let best = -1;
    const used = Array.from({ length: n }, () => new Array(n).fill(false));

    function walk(r, c, squares) {
        if (r === n - 1 && c === n - 1) {
            if (best === -1 || squares < best) best = squares;
            return;
        }
        used[r][c] = true;
        for (let dr = -1; dr <= 1; dr++) {
            for (let dc = -1; dc <= 1; dc++) {
                const nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && !used[nr][nc] && grid[nr][nc] === 0) {
                    walk(nr, nc, squares + 1);
                }
            }
        }
        used[r][c] = false;
    }

    walk(0, 0, 1);
    return best;
}
