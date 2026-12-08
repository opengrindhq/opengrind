/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumArea(grid) {
    let top = Infinity, bottom = -1, left = Infinity, right = -1;
    for (let i = 0; i < grid.length; i++) {
        for (let j = 0; j < grid[i].length; j++) {
            if (grid[i][j] === 1) {
                top = Math.min(top, i);
                bottom = Math.max(bottom, i);
                left = Math.min(left, j);
                right = Math.max(right, j);
            }
        }
    }
    return (bottom - top + 1) * (right - left + 1);
}
