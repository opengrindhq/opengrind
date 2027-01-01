/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function waveOrder(grid) {
    const out = [];
    for (let i = 0; i < grid.length; i++) {
        const last = grid[i].length - 1;
        for (let t = 0; t <= last; t++) {
            // t counts the cells read in this row; j is the column to read.
            const j = i % 2 === 0 ? t : last - t;
            out.push(grid[i][j]);
        }
    }
    return out;
}
