/**
 * @param {number[][]} grid
 * @return {number[]}
 */
function waveOrder(grid) {
    const out = [];
    for (let i = 0; i < grid.length; i++) {
        const row = i % 2 === 0 ? grid[i] : [...grid[i]].reverse();
        out.push(...row);
    }
    return out;
}
