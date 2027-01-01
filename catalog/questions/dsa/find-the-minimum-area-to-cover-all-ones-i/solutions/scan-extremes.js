/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumArea(grid) {
    let top = Infinity, bottom = -1, left = Infinity, right = -1;
    let area = 0;
    for (let i = 0; i < grid.length; i++) {
        for (let j = 0; j < grid[i].length; j++) {
            if (grid[i][j] === 1) {
                top = Math.min(top, i);
                bottom = Math.max(bottom, i);
                left = Math.min(left, j);
                right = Math.max(right, j);
                const height = bottom - top + 1;
                const width = right - left + 1;
                area = height * width; // the smallest rectangle around the ones so far
            }
        }
    }
    return area;
}
