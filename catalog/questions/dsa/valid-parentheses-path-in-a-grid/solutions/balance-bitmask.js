/**
 * @param {string[][]} grid
 * @return {boolean}
 */
function hasValidPath(grid) {
    const m = grid.length, n = grid[0].length;
    // reach[j]: bit b is set when some path can reach the cell in column j with balance b.
    const reach = new Array(n).fill(0n);
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            let incoming = i === 0 && j === 0 ? 1n : 0n;
            if (i > 0) incoming |= reach[j];
            if (j > 0) incoming |= reach[j - 1];
            reach[j] = grid[i][j] === "(" ? incoming << 1n : incoming >> 1n;
        }
    }
    return (reach[n - 1] & 1n) === 1n;
}
