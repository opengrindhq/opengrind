/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {boolean}
 */
function areSimilar(mat, k) {
    for (let i = 0; i < mat.length; i++) {
        const row = mat[i];
        const cols = row.length;
        const leftOver = k % cols;  // a full turn of cols shifts changes nothing
        let shift = leftOver;
        if (i % 2 === 1) {
            shift = (cols - leftOver) % cols;  // right by leftOver is left by the rest of the turn
        }
        for (let j = 0; j < cols; j++) {
            const source = (j + shift) % cols;
            if (row[source] !== row[j]) {
                return false;
            }
        }
    }
    return true;
}
