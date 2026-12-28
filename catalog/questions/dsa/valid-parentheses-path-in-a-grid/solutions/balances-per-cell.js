/**
 * @param {string[][]} grid
 * @return {boolean}
 */
function hasValidPath(grid) {
    const m = grid.length, n = grid[0].length;
    // balances[i][j]: every balance some path can have after the cell at row i, column j.
    const balances = Array.from({ length: m }, () => new Array(n));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            const above = i > 0 ? balances[i - 1][j] : [];
            const left = j > 0 ? balances[i][j - 1] : [];
            const arriving = i === 0 && j === 0 ? new Set([0]) : new Set([...above, ...left]);
            const change = grid[i][j] === "(" ? 1 : -1;
            // A balance below zero is a path that has already failed: leave it out.
            const after = new Set();
            for (const b of arriving) {
                if (b + change >= 0) after.add(b + change);
            }
            balances[i][j] = after;
        }
    }
    return balances[m - 1][n - 1].has(0);
}
