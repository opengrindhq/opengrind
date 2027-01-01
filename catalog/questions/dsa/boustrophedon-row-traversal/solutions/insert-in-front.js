/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function waveOrder(grid) {
    const out = [];
    for (let i = 0; i < grid.length; i++) {
        const start = out.length; // where this row's values begin in out
        for (let j = 0; j < grid[i].length; j++) {
            const value = grid[i][j];
            const at = i % 2 === 0 ? out.length : start;
            out.splice(at, 0, value);
        }
    }
    return out;
}
