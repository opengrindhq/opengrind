/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function diagonalElements(grid) {
    const size = Math.min(grid.length, grid[0].length);
    const out = [];
    for (let i = 0; i < size; i++) out.push(grid[i][i]);
    return out;
}
