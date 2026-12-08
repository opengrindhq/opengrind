/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function countSubmatrices(grid, k) {
    const width = grid[0].length;
    // columnSums[c] holds the total of the rectangle from the top-left cell down to the current row, out to column c.
    const columnSums = new Array(width).fill(0);
    let count = 0;
    for (const row of grid) {
        let running = 0;
        for (let c = 0; c < width; c++) {
            running += row[c];
            columnSums[c] += running;
            if (columnSums[c] <= k) {
                count++;
            }
        }
    }
    return count;
}
