/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {number[][]}
 */
function matrixBlockSum(mat, k) {
    const m = mat.length, n = mat[0].length;
    const rowTotals = Array.from({ length: m }, () => new Array(n + 1).fill(0));
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            rowTotals[r][c + 1] = rowTotals[r][c] + mat[r][c];
        }
    }
    const answer = Array.from({ length: m }, () => new Array(n).fill(0));
    for (let i = 0; i < m; i++) {
        const r1 = Math.max(0, i - k), r2 = Math.min(m - 1, i + k);
        for (let j = 0; j < n; j++) {
            const c1 = Math.max(0, j - k), c2 = Math.min(n - 1, j + k);
            let total = 0;
            for (let r = r1; r <= r2; r++) {
                total += rowTotals[r][c2 + 1] - rowTotals[r][c1];
            }
            answer[i][j] = total;
        }
    }
    return answer;
}
