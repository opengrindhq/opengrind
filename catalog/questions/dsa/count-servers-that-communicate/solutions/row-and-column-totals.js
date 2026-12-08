/**
 * @param {number[][]} grid
 * @return {number}
 */
function countServers(grid) {
    const m = grid.length, n = grid[0].length;
    const rows = new Array(m).fill(0);
    const cols = new Array(n).fill(0);
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === 1) {
                rows[i]++;
                cols[j]++;
            }
        }
    }
    let total = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            // A server has company when another server shares its row or its column.
            if (grid[i][j] === 1 && (rows[i] > 1 || cols[j] > 1)) total++;
        }
    }
    return total;
}
