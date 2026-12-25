/**
 * @param {number[]} rowSum
 * @param {number[]} colSum
 * @return {number[][]}
 */
function restoreMatrix(rowSum, colSum) {
    const rows = rowSum.slice();  // what each row still needs
    const cols = colSum.slice();  // what each column still needs
    const grid = rows.map(() => new Array(cols.length).fill(0));
    for (let i = 0; i < rows.length; i++) {
        for (let j = 0; j < cols.length; j++) {
            const rowNeeds = rows[i];
            const colNeeds = cols[j];
            const put = Math.min(rowNeeds, colNeeds);
            grid[i][j] = put;
            rows[i] -= put;
            cols[j] -= put;
        }
    }
    return grid;
}
