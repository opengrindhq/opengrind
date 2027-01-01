function modifiedMatrix(matrix) {
    const m = matrix.length, n = matrix[0].length;
    // First pass: the largest value in each column. No cell is below -1.
    const colMax = new Array(n).fill(-1);
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            colMax[j] = Math.max(colMax[j], matrix[i][j]);
        }
    }
    // Second pass: each -1 takes its column's largest value.
    const answer = matrix.map((row) => row.slice());
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            const value = matrix[i][j];
            if (value === -1) {
                answer[i][j] = colMax[j];
            }
        }
    }
    return answer;
}
