/**
 * @param {number[][]} grid
 * @return {number}
 */
function largest1BorderedSquare(grid) {
    const rows = grid.length, cols = grid[0].length;
    const table = () => Array.from({ length: rows }, () => new Array(cols).fill(0));
    const left = table(), up = table(), right = table(), down = table();
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 1) {
                left[r][c] = 1 + (c > 0 ? left[r][c - 1] : 0);
                up[r][c] = 1 + (r > 0 ? up[r - 1][c] : 0);
            }
        }
    }
    for (let r = rows - 1; r >= 0; r--) {
        for (let c = cols - 1; c >= 0; c--) {
            if (grid[r][c] === 1) {
                right[r][c] = 1 + (c + 1 < cols ? right[r][c + 1] : 0);
                down[r][c] = 1 + (r + 1 < rows ? down[r + 1][c] : 0);
            }
        }
    }
    let best = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            let size = Math.min(right[r][c], down[r][c]);
            while (size > best) {
                const br = r + size - 1, bc = c + size - 1;
                if (Math.min(left[br][bc], up[br][bc]) >= size) {
                    best = size;
                    break;
                }
                size--;
            }
        }
    }
    return best * best;
}
