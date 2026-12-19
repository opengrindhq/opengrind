function setZeroes(matrix) {
    const m = matrix.length, n = matrix[0].length;
    const rows = new Set(), cols = new Set();
    // Read every zero first. Nothing is changed yet, so every zero seen is one the grid was given.
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (matrix[i][j] === 0) {
                rows.add(i);
                cols.add(j);
            }
        }
    }
    // Clear by the sets alone. A zero written here is never read again.
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (rows.has(i) || cols.has(j)) {
                matrix[i][j] = 0;
            }
        }
    }
}
