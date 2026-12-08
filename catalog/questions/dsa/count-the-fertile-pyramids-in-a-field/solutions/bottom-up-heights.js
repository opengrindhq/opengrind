/**
 * @param {number[][]} grid
 * @return {number}
 */
function countPyramids(grid) {
    // rows run from the base outward. Padding with a zero at each end lets edge cells see barren ground.
    const countApexes = (rows) => {
        const width = rows[0].length;
        let below = new Array(width + 2).fill(0);
        let total = 0;
        for (const row of rows) {
            const height = new Array(width + 2).fill(0);
            for (let c = 0; c < width; c++) {
                if (row[c]) {
                    height[c + 1] = 1 + Math.min(below[c], below[c + 1], below[c + 2]);
                    total += height[c + 1] - 1;
                }
            }
            below = height;
        }
        return total;
    };
    // A pyramid has its apex on top, so its base is the bottom row. An inverse pyramid is the reverse.
    return countApexes([...grid].reverse()) + countApexes(grid);
}
