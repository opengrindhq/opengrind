/**
 * @param {number[][]} grid
 * @return {number}
 */
function countPyramids(grid) {
    const rows = grid.length;
    const cols = grid[0].length;

    // Walk the rows from `first`, where the widest rows lie, toward the apexes. `below` and `height` have a
    // zero added at each end, so a cell on the edge sees barren ground outside the plot.
    const countApexes = (first, step) => {
        let below = new Array(cols + 2).fill(0);
        let total = 0;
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
        return total;
    };

    // Pyramids from the bottom row up, then inverse pyramids from the top row down.
    return countApexes(rows - 1, -1) + countApexes(0, 1);
}
