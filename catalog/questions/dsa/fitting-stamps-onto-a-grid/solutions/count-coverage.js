/**
 * @param {number[][]} grid
 * @param {number} stampHeight
 * @param {number} stampWidth
 * @return {boolean}
 */
function possibleToStamp(grid, stampHeight, stampWidth) {
    const m = grid.length, n = grid[0].length;
    const h = stampHeight, w = stampWidth;
    // occ[i][j] counts the occupied cells above and left of (i, j), so any rectangle needs four lookups.
    const occ = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            occ[i + 1][j + 1] = occ[i][j + 1] + occ[i + 1][j] - occ[i][j] + grid[i][j];
        }
    }
    // Each usable stamp adds 1 at its corners, so a 2D sweep turns the corners into coverage counts.
    const diff = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    if (h <= m && w <= n) {
        for (let i = 0; i + h <= m; i++) {
            for (let j = 0; j + w <= n; j++) {
                if (occ[i + h][j + w] - occ[i][j + w] - occ[i + h][j] + occ[i][j] === 0) {
                    diff[i][j] += 1;
                    diff[i][j + w] -= 1;
                    diff[i + h][j] -= 1;
                    diff[i + h][j + w] += 1;
                }
            }
        }
    }
    const cover = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            cover[i + 1][j + 1] = diff[i][j] + cover[i][j + 1] + cover[i + 1][j] - cover[i][j];
        }
    }
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === 0 && cover[i + 1][j + 1] === 0) return false;
        }
    }
    return true;
}
