/**
 * @param {number[][]} matrix
 * @return {number}
 */
function countSquares(matrix) {
    const rows = matrix.length, cols = matrix[0].length;
    let total = 0;
    for (let top = 0; top < rows; top++) {
        for (let left = 0; left < cols; left++) {
            let side = 1;
            let found = 0;
            while (top + side <= rows && left + side <= cols) {
                let blockOk = true;
                for (let r = top; r < top + side && blockOk; r++) {
                    for (let c = left; c < left + side && blockOk; c++) {
                        if (matrix[r][c] !== 1) blockOk = false;
                    }
                }
                if (!blockOk) break;
                found++;
                side++;
            }
            total += found;
        }
    }
    return total;
}
