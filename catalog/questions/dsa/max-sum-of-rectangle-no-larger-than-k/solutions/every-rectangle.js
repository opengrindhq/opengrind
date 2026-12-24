/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function maxSumSubmatrix(matrix, k) {
    const rows = matrix.length, cols = matrix[0].length;
    let found = false, best = 0;
    for (let top = 0; top < rows; top++) {
        for (let bottom = top; bottom < rows; bottom++) {
            for (let left = 0; left < cols; left++) {
                for (let right = left; right < cols; right++) {
                    // Add up every cell of this rectangle directly.
                    let total = 0;
                    for (let r = top; r <= bottom; r++) {
                        for (let c = left; c <= right; c++) total += matrix[r][c];
                    }
                    if (total <= k && (!found || total > best)) {
                        best = total;
                        found = true;
                    }
                }
            }
        }
    }
    return best;
}
