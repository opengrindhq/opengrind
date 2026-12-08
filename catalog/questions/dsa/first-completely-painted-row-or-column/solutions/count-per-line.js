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
    const rowLeft = new Array(m).fill(n);
    const colLeft = new Array(n).fill(m);
    for (let step = 0; step < arr.length; step++) {
        const r = rowOf[arr[step]], c = colOf[arr[step]];
        rowLeft[r]--;
        colLeft[c]--;
        if (rowLeft[r] === 0 || colLeft[c] === 0) return step;
    }
    return -1;
}
