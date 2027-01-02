/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function diagonalElements(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    const size = Math.min(rows, cols);
    const out = [];
    for (let i = 0; i < size; i++) out.push(grid[i][i]);
    return out;
}
