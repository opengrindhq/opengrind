function modifiedMatrix(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const colMax = new Array(n).fill(-1);
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            colMax[j] = Math.max(colMax[j], matrix[i][j]);
        }
    }
    return matrix.map((row, i) => row.map((v, j) => (v === -1 ? colMax[j] : v)));
}
