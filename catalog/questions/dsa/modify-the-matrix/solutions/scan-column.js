function modifiedMatrix(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const answer = matrix.map((row) => row.slice());
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (matrix[i][j] === -1) {
                // Read the whole column to find its largest value.
                let largest = -1;
                for (let r = 0; r < m; r++) {
                    largest = Math.max(largest, matrix[r][j]);
                }
                answer[i][j] = largest;
            }
        }
    }
    return answer;
}
