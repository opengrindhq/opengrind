function maximalSquare(matrix) {
    const rows = matrix.length;
    const cols = matrix[0].length;
    let best = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            let size = 0;
            while (r + size < rows && c + size < cols) {
                const side = size + 1;
                if (allOnes(matrix, r, c, side)) {
                    size = side;
                } else {
                    break;
                }
            }
            best = Math.max(best, size);
        }
    }
    return best * best;
}

function allOnes(matrix, r, c, side) {
    for (let i = r; i < r + side; i++) {
        for (let j = c; j < c + side; j++) {
            if (matrix[i][j] !== "1") return false;
        }
    }
    return true;
}
