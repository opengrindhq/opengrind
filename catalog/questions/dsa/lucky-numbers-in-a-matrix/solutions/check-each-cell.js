/**
 * @param {number[][]} matrix
 * @return {number[]}
 */
function luckyNumbers(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const result = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            const value = matrix[i][j];
            let smallest = value, largest = value;
            for (let k = 0; k < n; k++) smallest = Math.min(smallest, matrix[i][k]);  // read the whole row
            for (let k = 0; k < m; k++) largest = Math.max(largest, matrix[k][j]);    // read the whole column
            if (value === smallest && value === largest) result.push(value);
        }
    }
    return result;
}
