/**
 * @param {number[][]} grid
 * @return {number}
 */
function countPyramids(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    let total = 0;
    // Step -1 walks from the bottom row up, for pyramids. Step 1 walks from the top row down, for inverse pyramids.
    for (const step of [-1, 1]) {
        const first = step < 0 ? rows - 1 : 0;
        // `below` holds the heights of the row just finished. A zero added at each end stands for the barren
        // ground outside the plot.
        let below = new Array(cols + 2).fill(0);
        for (let i = 0; i < rows; i++) {
            const r = first + i * step;
            const height = new Array(cols + 2).fill(0);
            for (let c = 0; c < cols; c++) {
                if (grid[r][c]) {
                    const smallest = Math.min(below[c], below[c + 1], below[c + 2]);
                    height[c + 1] = smallest + 1;
                    total += smallest;
                }
            }
            below = height;
        }
    }
    return total;
}
