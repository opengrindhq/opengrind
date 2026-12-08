/**
 * @param {number[][]} matrix
 * @return {number[]}
 */
function luckyNumbers(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const rowMin = matrix.map((row) => Math.min(...row));
    const colMax = [];
    for (let j = 0; j < n; j++) {
        let best = -Infinity;
        for (let i = 0; i < m; i++) best = Math.max(best, matrix[i][j]);
        colMax.push(best);
    }
    const result = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (matrix[i][j] === rowMin[i] && matrix[i][j] === colMax[j]) result.push(matrix[i][j]);
        }
    }
    return result;
}
