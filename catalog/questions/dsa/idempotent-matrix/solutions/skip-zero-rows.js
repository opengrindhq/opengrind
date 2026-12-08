function isIdempotent(matrix) {
    const n = matrix.length;
    for (let i = 0; i < n; i++) {
        const row = new Array(n).fill(0);
        for (let k = 0; k < n; k++) {
            const a = matrix[i][k];
            if (a !== 0) {
                for (let j = 0; j < n; j++) row[j] += a * matrix[k][j];
            }
        }
        for (let j = 0; j < n; j++) {
            if (row[j] !== matrix[i][j]) return false;
        }
    }
    return true;
}
