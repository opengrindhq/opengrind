/**
 * @param {number[][]} grid
 * @return {number}
 */
function countServers(grid) {
    const m = grid.length, n = grid[0].length;
    const rows = new Array(m).fill(0);
    const cols = new Array(n).fill(0);
    // First pass: each server adds one to its row's total and one to its column's.
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === 1) {
                rows[i]++;
                cols[j]++;
            }
        }
    }
    let total = 0;
    // Second pass: a server has company when either total is more than itself.
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === 1) {
                const inRow = rows[i], inCol = cols[j];
                if (inRow > 1 || inCol > 1) total++;
            }
        }
    }
    return total;
}
