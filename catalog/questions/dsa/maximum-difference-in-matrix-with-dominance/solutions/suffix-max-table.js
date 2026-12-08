/**
 * @param {number[][]} mat
 * @return {number}
 */
function maxDifference(mat) {
    const n = mat.length;
    const NEG = -1000000000;
    const best = [];
    for (let i = 0; i <= n; i++) best.push(new Array(n + 1).fill(NEG));
    for (let i = n - 1; i >= 0; i--) {
        for (let j = n - 1; j >= 0; j--) {
            best[i][j] = Math.max(mat[i][j], best[i + 1][j], best[i][j + 1]);
        }
    }
    let ans = NEG;
    for (let c = 0; c < n - 1; c++) {
        for (let d = 0; d < n - 1; d++) {
            ans = Math.max(ans, best[c + 1][d + 1] - mat[c][d]);
        }
    }
    return ans;
}
