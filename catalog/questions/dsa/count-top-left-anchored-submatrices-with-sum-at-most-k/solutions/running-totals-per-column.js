/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function countSubmatrices(grid, k) {
    const width = grid[0].length;
    // columnSums[c] holds the total of the rectangle from the top-left cell down to the last row read, out to column c.
    const columnSums = new Array(width).fill(0);
    let count = 0;
    for (let r = 0; r < grid.length; r++) {
        let running = 0; // the sum of row r so far
        for (let c = 0; c < width; c++) {
            running += grid[r][c];
            const above = columnSums[c];
            const total = above + running;
            columnSums[c] = total;
            if (total <= k) {
                count++;
            }
        }
    }
    return count;
}
