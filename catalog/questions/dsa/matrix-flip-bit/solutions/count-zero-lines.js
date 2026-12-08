function countFlips(matrix) {
    const n = matrix.length;
    const zeroRow = new Array(n).fill(false);
    const zeroCol = new Array(n).fill(false);
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (matrix[i][j] === 0) { zeroRow[i] = true; zeroCol[j] = true; }
        }
    }
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (matrix[i][j] === 1 && (zeroRow[i] || zeroCol[j])) total++;
        }
    }
    return total;
}
