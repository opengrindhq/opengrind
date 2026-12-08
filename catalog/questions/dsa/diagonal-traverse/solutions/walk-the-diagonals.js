/**
 * @param {number[][]} mat
 * @return {number[]}
 */
function findDiagonalOrder(mat) {
    const m = mat.length, n = mat[0].length;
    const out = [];
    for (let d = 0; d < m + n - 1; d++) {
        // Diagonal d holds the cells with row + column = d that lie inside the matrix.
        const top = Math.max(0, d - (n - 1));
        const bottom = Math.min(m - 1, d);
        if (d % 2 === 1) {  // odd: from the top-right end down to the bottom-left end
            for (let r = top; r <= bottom; r++) out.push(mat[r][d - r]);
        } else {  // even: from the bottom-left end up to the top-right end
            for (let r = bottom; r >= top; r--) out.push(mat[r][d - r]);
        }
    }
    return out;
}
