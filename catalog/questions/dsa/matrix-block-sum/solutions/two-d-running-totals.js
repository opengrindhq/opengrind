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
            table[r + 1][c + 1] = mat[r][c] + table[r][c + 1] + table[r + 1][c] - table[r][c];
        }
    }
    const answer = Array.from({ length: m }, () => new Array(n).fill(0));
    for (let i = 0; i < m; i++) {
        const r1 = Math.max(0, i - k), r2 = Math.min(m - 1, i + k);
        for (let j = 0; j < n; j++) {
            const c1 = Math.max(0, j - k), c2 = Math.min(n - 1, j + k);
            answer[i][j] = table[r2 + 1][c2 + 1] - table[r1][c2 + 1]
                         - table[r2 + 1][c1] + table[r1][c1];
        }
    }
    return answer;
}
