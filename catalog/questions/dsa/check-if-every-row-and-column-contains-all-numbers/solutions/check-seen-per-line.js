function checkValid(matrix) {
    const n = matrix.length;
    for (let i = 0; i < n; i++) {
        const rowSeen = new Uint8Array(n + 1);
        const colSeen = new Uint8Array(n + 1);
        for (let j = 0; j < n; j++) {
            const rVal = matrix[i][j];
            const cVal = matrix[j][i];
            if (rowSeen[rVal] || colSeen[cVal]) {
                return false;
            }
            rowSeen[rVal] = 1;
            colSeen[cVal] = 1;
        }
    }
    return true;
}
