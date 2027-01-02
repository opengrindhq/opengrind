/**
 * @param {number[][]} mat
 * @return {number}
 */
function maxDifference(mat) {
    const n = mat.length;
    let ans = -1000000000;
    for (let c = 0; c < n - 1; c++) {
        for (let d = 0; d < n - 1; d++) {
            // The best first cell for (c, d): the largest value strictly below and strictly to the right.
            let partner = mat[c + 1][d + 1];
            for (let a = c + 1; a < n; a++) {
                for (let b = d + 1; b < n; b++) {
                    partner = Math.max(partner, mat[a][b]);
                }
            }
            const diff = partner - mat[c][d];
            ans = Math.max(ans, diff);
        }
    }
    return ans;
}
