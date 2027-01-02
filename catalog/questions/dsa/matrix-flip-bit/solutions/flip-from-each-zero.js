function countFlips(matrix) {
    const n = matrix.length;
    // List every zero before flipping anything, so a flipped cell is never taken for one.
    const zeros = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (matrix[r][c] === 0) zeros.push([r, c]);
        }
    }
    const after = matrix.map((row) => row.slice()); // flip in a copy and leave the input as it was
    let total = 0;
    for (const [i, j] of zeros) {
        let fresh = 0; // flips this zero adds
        for (let k = 0; k < n; k++) {
            // A 1 still left in the zero's row, then one in its column.
            if (after[i][k] === 1) { after[i][k] = 0; fresh++; }
            if (after[k][j] === 1) { after[k][j] = 0; fresh++; }
        }
        total += fresh;
    }
    return total;
}
