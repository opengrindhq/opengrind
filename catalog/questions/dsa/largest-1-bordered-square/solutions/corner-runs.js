/**
 * @param {number[][]} grid
 * @return {number}
 */
function largest1BorderedSquare(grid) {
    const rows = grid.length, cols = grid[0].length;
    const zeros = () => Array.from({length: rows}, () => new Array(cols).fill(0));
    // Consecutive ones that end at each cell, coming from its left and from above.
    const left = zeros(), up = zeros();
    // Consecutive ones that start at each cell, going right and going down, and the smaller of the two.
    const right = zeros(), down = zeros(), limit = zeros();
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c]) {
                left[r][c] = (c > 0 ? left[r][c - 1] : 0) + 1;
                up[r][c] = (r > 0 ? up[r - 1][c] : 0) + 1;
            }
        }
    }
    for (let i = rows - 1; i >= 0; i--) {
        for (let j = cols - 1; j >= 0; j--) {
            if (grid[i][j]) {
                right[i][j] = (j + 1 < cols ? right[i][j + 1] : 0) + 1;
                down[i][j] = (i + 1 < rows ? down[i + 1][j] : 0) + 1;
                limit[i][j] = Math.min(right[i][j], down[i][j]);
            }
        }
    }
    let best = 0;  // side length of the largest bordered square found so far
    for (let row = 0; row < rows; row++) {
        for (let col = 0; col < cols; col++) {
            let size = limit[row][col];
            while (size > best) {
                const farRow = row + size - 1, farCol = col + size - 1;
                const across = left[farRow][farCol], upward = up[farRow][farCol];
                const reach = Math.min(across, upward);
                if (reach >= size) {
                    best = size;
                    break;
                }
                size--;
            }
        }
    }
    return best * best;
}
