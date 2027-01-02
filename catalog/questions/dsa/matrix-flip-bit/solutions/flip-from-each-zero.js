function flipFrom(after, i, j) {
    const n = after.length;
    let fresh = 0;
    for (let k = 0; k < n; k++) {
        // A 1 in the zero's row that is not flipped yet.
        if (after[i][k] === 1) { after[i][k] = 0; fresh++; }
        // A 1 in the zero's column that is not flipped yet.
        if (after[k][j] === 1) { after[k][j] = 0; fresh++; }
    }
    return fresh;
}

function countFlips(matrix) {
    const n = matrix.length;
    const after = matrix.map((row) => row.slice()); // flip on a copy, so the original zeros stay readable
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (matrix[i][j] === 0) total += flipFrom(after, i, j);
        }
    }
    return total;
}
