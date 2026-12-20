/**
 * @param {number} m
 * @param {number} n
 * @return {number}
 */
function uniquePaths(m, n) {
    // Every cell of the first row and the first column has one route into it: straight along the edge.
    const ways = Array.from({ length: m }, () => new Array(n).fill(1));
    for (let r = 1; r < m; r++) {
        for (let c = 1; c < n; c++) {
            const above = ways[r - 1][c];  // routes whose last move is down
            const left = ways[r][c - 1];  // routes whose last move is right
            ways[r][c] = above + left;
        }
    }
    return ways[m - 1][n - 1];
}
