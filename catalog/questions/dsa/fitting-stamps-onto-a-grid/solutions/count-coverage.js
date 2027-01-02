/**
 * @param {number[][]} grid
 * @param {number} stampHeight
 * @param {number} stampWidth
 * @return {boolean}
 */
function possibleToStamp(grid, stampHeight, stampWidth) {
    const m = grid.length, n = grid[0].length;
    // occ[i][j] counts the occupied cells above row i and left of column j, so any rectangle needs four lookups.
    const occ = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            const above = occ[i][j + 1], beside = occ[i + 1][j], both = occ[i][j];
            const total = grid[i][j] + above + beside - both;
            occ[i + 1][j + 1] = total;
        }
    }
    // A place the stamp fits writes four marks. Summed later, they add 1 inside the stamp and 0 outside it.
    const diff = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let top = 0; top + stampHeight <= m; top++) {
        for (let left = 0; left + stampWidth <= n; left++) {
            const bottom = top + stampHeight, right = left + stampWidth;
            const taken = occ[bottom][right] - occ[top][right] - occ[bottom][left] + occ[top][left];
            if (taken === 0) {
                diff[top][left] += 1;
                diff[top][right] -= 1;
                diff[bottom][left] -= 1;
                diff[bottom][right] += 1;
            }
        }
    }
    // cover[r + 1][c + 1] is how many stamps lie over cell (r, c): the sum of the marks above and left of it.
    const cover = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            const above = cover[r][c + 1], beside = cover[r + 1][c], both = cover[r][c];
            const count = diff[r][c] + above + beside - both;
            cover[r + 1][c + 1] = count;
            if (grid[r][c] === 0 && count === 0) return false;
        }
    }
    return true;
}
