function maximalSquare(matrix) {
    const rows = matrix.length;
    const cols = matrix[0].length;
    let previous = new Array(cols + 1).fill(0);
    let best = 0;
    for (let r = 0; r < rows; r++) {
        const current = new Array(cols + 1).fill(0);
        for (let c = 0; c < cols; c++) {
            let side = 0;
            if (matrix[r][c] === "1") {
                const above = previous[c + 1];
                const left = current[c];
                const diagonal = previous[c];
                const smallest = Math.min(above, left, diagonal);
                side = smallest + 1;
            }
            current[c + 1] = side;
            best = Math.max(best, side);
        }
        previous = current;
    }
    return best * best;
}
