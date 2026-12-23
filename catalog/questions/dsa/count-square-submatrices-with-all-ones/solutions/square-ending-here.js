/**
 * @param {number[][]} matrix
 * @return {number}
 */
function countSquares(matrix) {
    const rows = matrix.length, cols = matrix[0].length;
    const best = Array.from({length: rows}, () => new Array(cols).fill(0));
    let total = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (matrix[r][c] === 0) continue;
            if (r === 0 || c === 0) {
                best[r][c] = 1;
            } else {
                const above = best[r - 1][c], left = best[r][c - 1];
                const diagonal = best[r - 1][c - 1];
                const smallest = Math.min(above, left, diagonal);
                best[r][c] = 1 + smallest;
            }
            total += best[r][c];
        }
    }
    return total;
}
