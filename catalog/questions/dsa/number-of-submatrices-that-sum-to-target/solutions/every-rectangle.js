/**
 * @param {number[][]} matrix
 * @param {number} target
 * @return {number}
 */
function numSubmatrixSumTarget(matrix, target) {
    const rows = matrix.length, cols = matrix[0].length;
    // sums[r][c] is the total of every cell above row r and left of column c.
    const sums = Array.from({ length: rows + 1 }, () => new Array(cols + 1).fill(0));
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            sums[r + 1][c + 1] = matrix[r][c] + sums[r][c + 1] + sums[r + 1][c] - sums[r][c];
        }
    }
    let count = 0;
    for (let top = 0; top < rows; top++) {
        for (let bottom = top; bottom < rows; bottom++) {
            for (let left = 0; left < cols; left++) {
                for (let right = left; right < cols; right++) {
                    const whole = sums[bottom + 1][right + 1];
                    const above = sums[top][right + 1];
                    const beside = sums[bottom + 1][left];
                    const corner = sums[top][left]; // in both above and beside, so it goes back once
                    const total = whole - above - beside + corner;
                    if (total === target) count++;
                }
            }
        }
    }
    return count;
}
