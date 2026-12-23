/**
 * @param {number[][]} matrix
 * @return {number}
 */
function minFallingPathSum(matrix) {
    const n = matrix.length;
    let best = matrix[0].slice(); // a path that ends in the top row is just that cell
    for (let i = 1; i < n; i++) {
        const above = best; // the smallest sums for the row above
        best = new Array(n);
        for (let j = 0; j < n; j++) {
            // The cells above that can step to column j, kept inside the grid.
            const lo = Math.max(j - 1, 0), hi = Math.min(j + 1, n - 1);
            const cheapest = Math.min(...above.slice(lo, hi + 1));
            best[j] = matrix[i][j] + cheapest;
        }
    }
    return Math.min(...best);
}
