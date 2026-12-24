/**
 * @param {number[][]} mat
 * @return {number[]}
 */
function findDiagonalOrder(mat) {
    const m = mat.length, n = mat[0].length;
    // The key: the diagonal number, then the row, counted down the rows on odd diagonals and up them on even ones.
    const cells = [];
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) cells.push([i + j, (i + j) % 2 === 1 ? i : -i, mat[i][j]]);
    }
    cells.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const out = cells.map((cell) => cell[2]);
    return out;
}
