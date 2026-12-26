/**
 * @param {number[]} arr
 * @param {number[][]} mat
 * @return {number}
 */
function firstCompleteIndex(arr, mat) {
    const m = mat.length, n = mat[0].length;
    const rowOf = new Array(m * n + 1), colOf = new Array(m * n + 1);
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            rowOf[mat[r][c]] = r;
            colOf[mat[r][c]] = c;
        }
    }
    const painted = Array.from({ length: m }, () => new Array(n).fill(false));
    for (let step = 0; step < arr.length; step++) {
        const r = rowOf[arr[step]], c = colOf[arr[step]];
        painted[r][c] = true;
        // Only the row and column of the new cell can have just become full: check them.
        if (painted[r].every(cell => cell) || painted.every(row => row[c])) return step;
    }
    return -1;
}
