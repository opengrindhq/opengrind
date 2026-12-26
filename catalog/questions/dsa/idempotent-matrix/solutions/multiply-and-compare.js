function isIdempotent(matrix) {
    const n = matrix.length;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            let total = 0;
            for (let k = 0; k < n; k++) total += matrix[i][k] * matrix[k][j];
            if (total !== matrix[i][j]) return false;
        }
    }
    return true;
}
