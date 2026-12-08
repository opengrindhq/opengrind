/**
 * @param {number[][]} matrix
 * @return {number}
 */
function maxMatrixSum(matrix) {
    let total = 0;
    let negatives = 0;
    let smallest = Infinity;
    for (const row of matrix) {
        for (const x of row) {
            const size = Math.abs(x);
            total += size;
            if (x < 0) {
                negatives++;
            }
            smallest = Math.min(smallest, size);
        }
    }
    // Each move flips two cells, so the count of negatives keeps its parity. An odd count leaves one
    // negative cell, and it is best to leave it on the smallest cell.
    if (negatives % 2 === 0) {
        return total;
    }
    return total - 2 * smallest;
}
