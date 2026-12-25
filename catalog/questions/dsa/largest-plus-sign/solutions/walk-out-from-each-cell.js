/**
 * @param {number} n
 * @param {number[][]} mines
 * @return {number}
 */
function orderOfLargestPlusSign(n, mines) {
    const grid = Array.from({length: n}, () => new Array(n).fill(1));
    for (const [mineRow, mineCol] of mines) {
        grid[mineRow][mineCol] = 0;
    }
    // order[r][c]: the order of the largest plus sign centred there.
    const order = Array.from({length: n}, () => new Array(n).fill(0));
    let best = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            let k = 0;
            // Ring k: the four cells k steps away from the centre, which must all hold ones.
            while (r - k >= 0 && r + k < n && c - k >= 0 && c + k < n
                && grid[r - k][c] && grid[r + k][c] && grid[r][c - k] && grid[r][c + k]) {
                k++;
            }
            order[r][c] = k;
            best = Math.max(best, k);
        }
    }
    return best;
}
