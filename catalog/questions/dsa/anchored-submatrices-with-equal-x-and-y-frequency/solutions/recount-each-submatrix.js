/**
 * @param {string[][]} grid
 * @return {number}
 */
function numberOfSubmatrices(grid) {
    const rows = grid.length, cols = grid[0].length;
    let total = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            let x = 0, y = 0;
            // Recount every cell of the submatrix from the corner down to (r, c).
            for (let i = 0; i <= r; i++) {
                for (let j = 0; j <= c; j++) {
                    if (grid[i][j] === "X") x++;
                    else if (grid[i][j] === "Y") y++;
                }
            }
            if (x === y && x > 0) total++;
        }
    }
    return total;
}
