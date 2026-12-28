/**
 * @param {string[][]} grid
 * @return {boolean}
 */
function hasValidPath(grid) {
    const m = grid.length, n = grid[0].length;
    // reach[j]: bit b is 1 when some path can have balance b at column j.
    // Before the first cell nothing is open, so only balance 0 is possible.
    const reach = new Array(n).fill(0n);
    reach[0] = 1n;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            // reach[j] still holds the cell above. Join in the cell to the left.
            if (j > 0) reach[j] |= reach[j - 1];
            // An open bracket adds one to every balance: move the bits up one place.
            // A closing one moves them down, and bit 0 falls off: it would go below zero.
            if (grid[i][j] === "(") reach[j] <<= 1n;
            else reach[j] >>= 1n;
        }
    }
    return (reach[n - 1] & 1n) === 1n;
}
