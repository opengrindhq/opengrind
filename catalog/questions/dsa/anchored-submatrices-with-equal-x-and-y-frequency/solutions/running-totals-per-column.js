/**
 * @param {string[][]} grid
 * @return {number}
 */
function numberOfSubmatrices(grid) {
    const rows = grid.length, cols = grid[0].length;
    const diff = new Array(cols).fill(0);  // X minus Y over the rectangle from the corner down to the current row
    const xs = new Array(cols).fill(0);    // X count over the same rectangle
    let total = 0;
    for (let r = 0; r < rows; r++) {
        let rowDiff = 0, rowX = 0;
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === "X") {
                rowDiff++;
                rowX++;
            } else if (grid[r][c] === "Y") {
                rowDiff--;
            }
            diff[c] += rowDiff;
            xs[c] += rowX;
            if (diff[c] === 0 && xs[c] > 0) total++;
        }
    }
    return total;
}
