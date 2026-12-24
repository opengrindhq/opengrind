/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {number[][]}
 */
function matrixBlockSum(mat, k) {
    const m = mat.length, n = mat[0].length;
    const table = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            const above = table[r][c + 1], left = table[r + 1][c], corner = table[r][c];
            const total = mat[r][c] + above + left - corner;
            table[r + 1][c + 1] = total;
        }
    }
    const answer = Array.from({ length: m }, () => new Array(n).fill(0));
    for (let i = 0; i < m; i++) {
        const r1 = Math.max(0, i - k), r2 = Math.min(m - 1, i + k);
        for (let j = 0; j < n; j++) {
            const c1 = Math.max(0, j - k), c2 = Math.min(n - 1, j + k);
            const whole = table[r2 + 1][c2 + 1];
            const above = table[r1][c2 + 1], left = table[r2 + 1][c1], corner = table[r1][c1];
            answer[i][j] = whole - above - left + corner;
        }
    }
    return answer;
}
