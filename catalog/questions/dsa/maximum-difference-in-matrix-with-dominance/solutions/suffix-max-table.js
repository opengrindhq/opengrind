/**
 * @param {number[][]} mat
 * @return {number}
 */
function maxDifference(mat) {
    const n = mat.length;
    const NEG = -1000000000;
    // best[i][j] is the largest value in rows at or below i and columns at or right of j.
    const best = [];
    for (let i = 0; i <= n; i++) best.push(new Array(n + 1).fill(NEG));
    for (let i = n - 1; i >= 0; i--) {
        for (let j = n - 1; j >= 0; j--) {
            const below = best[i + 1][j];
            const right = best[i][j + 1];
            best[i][j] = Math.max(mat[i][j], below, right);
        }
    }
    let ans = NEG;
    for (let c = 0; c < n - 1; c++) {
        for (let d = 0; d < n - 1; d++) {
            const partner = best[c + 1][d + 1];
            const diff = partner - mat[c][d];
            ans = Math.max(ans, diff);
        }
    }
    return ans;
}
