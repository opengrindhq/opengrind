/**
 * @param {number[][]} matrix
 * @return {number}
 */
function minFallingPathSum(matrix) {
    const n = matrix.length;
    let best = matrix[0].slice();
    for (let i = 1; i < n; i++) {
        const next = new Array(n);
        for (let j = 0; j < n; j++) {
            let cheapest = best[j];
            if (j > 0) cheapest = Math.min(cheapest, best[j - 1]);
            if (j < n - 1) cheapest = Math.min(cheapest, best[j + 1]);
            next[j] = matrix[i][j] + cheapest;
        }
        best = next;
    }
    return Math.min(...best);
}
