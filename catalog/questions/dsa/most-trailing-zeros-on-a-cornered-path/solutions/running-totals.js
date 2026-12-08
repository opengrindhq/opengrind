/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxTrailingZeros(grid) {
    const m = grid.length, n = grid[0].length;
    // Each cell packs its count of 2s above its count of 5s, so one addition adds both counts.
    const SHIFT = 2 ** 20;
    const table = () => Array.from({ length: m }, () => new Array(n).fill(0));
    const pack = table(), up = table(), left = table(), down = table(), right = table();
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            let twos = 0, fives = 0;
            let v = grid[r][c];
            while (v % 2 === 0) { v /= 2; twos++; }
            v = grid[r][c];
            while (v % 5 === 0) { v /= 5; fives++; }
            pack[r][c] = twos * SHIFT + fives;
        }
    }
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            up[r][c] = pack[r][c] + (r > 0 ? up[r - 1][c] : 0);
            left[r][c] = pack[r][c] + (c > 0 ? left[r][c - 1] : 0);
        }
    }
    for (let r = m - 1; r >= 0; r--) {
        for (let c = n - 1; c >= 0; c--) {
            down[r][c] = pack[r][c] + (r + 1 < m ? down[r + 1][c] : 0);
            right[r][c] = pack[r][c] + (c + 1 < n ? right[r][c + 1] : 0);
        }
    }
    let best = 0;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            for (const vertical of [up[r][c], down[r][c]]) {
                for (const horizontal of [left[r][c], right[r][c]]) {
                    // Both runs include the corner cell, so take it out once.
                    const total = vertical + horizontal - pack[r][c];
                    best = Math.max(best, Math.min(Math.floor(total / SHIFT), total % SHIFT));
                }
            }
        }
    }
    return best;
}
