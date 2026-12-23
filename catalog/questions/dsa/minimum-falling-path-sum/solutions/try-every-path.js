/**
 * @param {number[][]} matrix
 * @return {number}
 */
function minFallingPathSum(matrix) {
    const n = matrix.length;

    // The smallest sum of a path from this cell to the bottom row.
    function cheapestFrom(row, col) {
        const value = matrix[row][col];
        if (row === n - 1) return value;
        let cheapest = Infinity;
        for (let nextCol = Math.max(col - 1, 0); nextCol <= Math.min(col + 1, n - 1); nextCol++) {
            const below = cheapestFrom(row + 1, nextCol);
            cheapest = Math.min(cheapest, below);
        }
        return value + cheapest;
    }

    let best = Infinity;
    for (let top = 0; top < n; top++) {
        const total = cheapestFrom(0, top);
        best = Math.min(best, total);
    }
    return best;
}
