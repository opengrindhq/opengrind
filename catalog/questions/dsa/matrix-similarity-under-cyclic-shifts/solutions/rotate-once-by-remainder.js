/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {boolean}
 */
function areSimilar(mat, k) {
    for (let i = 0; i < mat.length; i++) {
        const row = mat[i];
        const m = row.length;
        let s = k % m;
        if (i % 2 === 1) {
            s = (m - s) % m;  // a right shift by s is a left shift by m - s
        }
        for (let j = 0; j < m; j++) {
            if (row[(j + s) % m] !== row[j]) {
                return false;
            }
        }
    }
    return true;
}
