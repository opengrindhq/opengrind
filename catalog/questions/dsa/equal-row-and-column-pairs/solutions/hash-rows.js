/**
 * @param {number[][]} grid
 * @return {number}
 */
function equalPairs(grid) {
    const n = grid.length;
    // Each row, as a JSON string of its numbers, is a key; rowCounts holds how many rows have each key.
    const rowCounts = new Map();
    for (const row of grid) {
        const key = JSON.stringify(row);
        rowCounts.set(key, (rowCounts.get(key) || 0) + 1);
    }
    let count = 0;
    for (let c = 0; c < n; c++) {
        const column = [];
        for (let k = 0; k < n; k++) {
            column.push(grid[k][c]);
        }
        const found = rowCounts.get(JSON.stringify(column)) || 0; // the rows equal to this column
        count += found;
    }
    return count;
}
