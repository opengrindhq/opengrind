/**
 * @param {number[][]} grid
 * @param {number} stampHeight
 * @param {number} stampWidth
 * @return {boolean}
 */
function possibleToStamp(grid, stampHeight, stampWidth) {
    const m = grid.length, n = grid[0].length;
    const covered = Array.from({ length: m }, () => new Array(n).fill(0));
    // Try every place a stamp can go, and mark its cells when none of them is occupied.
    for (let top = 0; top + stampHeight <= m; top++) {
        for (let left = 0; left + stampWidth <= n; left++) {
            const bottom = top + stampHeight, right = left + stampWidth;
            let taken = 0;
            for (let r = top; r < bottom; r++) {
                for (let c = left; c < right; c++) taken += grid[r][c];
            }
            if (taken === 0) {
                for (let r = top; r < bottom; r++) {
                    for (let c = left; c < right; c++) covered[r][c] = 1;
                }
            }
        }
    }
    for (let row = 0; row < m; row++) {
        for (let col = 0; col < n; col++) {
            if (grid[row][col] === 0 && covered[row][col] === 0) return false;
        }
    }
    return true;
}
