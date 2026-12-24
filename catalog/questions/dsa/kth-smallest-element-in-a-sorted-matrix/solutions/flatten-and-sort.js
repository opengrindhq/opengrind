/**
 * @param {number[][]} matrix
 * @param {number} k
 * @return {number}
 */
function kthSmallest(matrix, k) {
    const values = [];
    for (const row of matrix) {
        for (const cell of row) {
            values.push(cell);
        }
    }
    values.sort((a, b) => a - b);
    const position = k - 1;  // places are counted from 1, positions from 0
    return values[position];
}
