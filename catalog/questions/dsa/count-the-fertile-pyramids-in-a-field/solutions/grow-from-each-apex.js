/**
 * @param {number[][]} grid
 * @return {number}
 */
function countPyramids(grid) {
    const rows = grid.length;
    const cols = grid[0].length;

    // How many rows fit, starting at a fertile apex and moving by `step`, each row one cell wider on both sides.
    const grow = (r, c, step) => {
        let height = 1;
        while (true) {
            const row = r + height * step;
            const left = c - height;
            const right = c + height;
            if (row < 0 || row >= rows || left < 0 || right >= cols) return height;
            for (let col = left; col <= right; col++) {
                if (!grid[row][col]) return height;
            }
            height++;
        }
    };

    let count = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            let added = 0;
            if (grid[r][c]) {
                const pyramid = grow(r, c, 1);
                const inverse = grow(r, c, -1);
                added = (pyramid - 1) + (inverse - 1);
            }
            count += added;
        }
    }
    return count;
}
