/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function diagonalElements(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    const out = [];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (r === c) out.push(grid[r][c]);
        }
    }
    return out;
}
