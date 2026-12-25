/**
 * @param {number[][]} matrix
 * @return {number[]}
 */
function luckyNumbers(matrix) {
    const m = matrix.length, n = matrix[0].length;
    // One number for each row: its smallest value.
    const rowMin = [];
    for (let i = 0; i < m; i++) {
        let smallest = matrix[i][0];
        for (let j = 1; j < n; j++) smallest = Math.min(smallest, matrix[i][j]);
        rowMin.push(smallest);
    }
    // One number for each column: its largest value.
    const colMax = [];
    for (let j = 0; j < n; j++) {
        let largest = matrix[0][j];
        for (let i = 1; i < m; i++) largest = Math.max(largest, matrix[i][j]);
        colMax.push(largest);
    }
    // A cell is lucky when it is both of its two numbers.
    const result = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            const value = matrix[i][j];
            const rowLow = rowMin[i], colHigh = colMax[j];
            if (value === rowLow && value === colHigh) result.push(value);
        }
    }
    return result;
}
