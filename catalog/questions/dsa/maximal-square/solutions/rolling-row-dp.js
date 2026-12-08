function maximalSquare(matrix) {
    const rows = matrix.length;
    const cols = matrix[0].length;
    let previous = new Array(cols + 1).fill(0);
    let best = 0;
    for (let r = 0; r < rows; r++) {
        const current = new Array(cols + 1).fill(0);
        for (let c = 0; c < cols; c++) {
            if (matrix[r][c] === "1") {
                current[c + 1] = Math.min(previous[c], previous[c + 1], current[c]) + 1;
                best = Math.max(best, current[c + 1]);
            }
        }
        previous = current;
    }
    return best * best;
}
