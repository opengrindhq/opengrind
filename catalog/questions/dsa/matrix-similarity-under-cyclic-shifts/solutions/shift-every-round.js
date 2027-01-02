/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {boolean}
 */
function areSimilar(mat, k) {
    const now = mat.map((row) => row.slice());
    for (let rounds = 1; rounds <= k; rounds++) {
        for (let i = 0; i < now.length; i++) {
            if (i % 2 === 0) {
                now[i].push(now[i].shift());  // the first value goes round to the end
            } else {
                now[i].unshift(now[i].pop());  // the last value goes round to the front
            }
        }
    }
    for (let i = 0; i < mat.length; i++) {
        for (let j = 0; j < mat[i].length; j++) {
            if (now[i][j] !== mat[i][j]) {
                return false;
            }
        }
    }
    return true;
}
