/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function countSubmatrices(grid, k) {
    let count = 0;
    for (let bottom = 0; bottom < grid.length; bottom++) {
        for (let right = 0; right < grid[0].length; right++) {
            // Add up the rectangle that ends at row bottom, column right.
            let total = 0;
            for (let r = 0; r <= bottom; r++) {
                for (let c = 0; c <= right; c++) {
                    total += grid[r][c];
                }
            }
            if (total <= k) {
                count++;
            }
        }
    }
    return count;
}
