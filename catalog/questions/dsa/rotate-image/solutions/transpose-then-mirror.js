/**
 * @param {number[][]} matrix
 * @return {void}
 */
function rotate(matrix) {
    const size = matrix.length;
    for (let row = 0; row < size; row++) {
        for (let col = row + 1; col < size; col++) {
            [matrix[row][col], matrix[col][row]] = [matrix[col][row], matrix[row][col]];
        }
    }
    for (let row = 0; row < size; row++) {
        matrix[row].reverse();
    }
}
