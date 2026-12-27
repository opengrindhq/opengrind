/**
 * @param {number[][]} grid
 * @return {number}
 */
function largest1BorderedSquare(grid) {
    const rows = grid.length, cols = grid[0].length;
    let best = 0;  // side length of the largest bordered square found so far
    for (let top = 0; top < rows; top++) {
        for (let left = 0; left < cols; left++) {
            const room = Math.min(rows - top, cols - left);
            for (let size = best + 1; size <= room; size++) {
                const bottom = top + size - 1, right = left + size - 1;
                let bordered = true;
                for (let c = left; c <= right; c++) {
                    if (!grid[top][c] || !grid[bottom][c]) bordered = false;
                }
                for (let r = top; r <= bottom; r++) {
                    if (!grid[r][left] || !grid[r][right]) bordered = false;
                }
                if (bordered) best = size;
            }
        }
    }
    return best * best;
}
