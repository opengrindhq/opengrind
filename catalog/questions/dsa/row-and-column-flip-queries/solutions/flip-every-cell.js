/**
 * @param {number} m
 * @param {number} n
 * @param {number[][]} queries
 * @return {number[]}
 */
function flipQueries(m, n, queries) {
    // Row 0 and column 0 are unused, so an index from a query is an index here.
    const grid = Array.from({ length: m + 1 }, () => new Array(n + 1).fill(0));
    const out = [];
    for (const [kind, axis, idx] of queries) {
        if (kind === 1) {
            if (axis === 0) {
                for (let c = 1; c <= n; c++) grid[idx][c] ^= 1;
            } else {
                for (let r = 1; r <= m; r++) grid[r][idx] ^= 1;
            }
        } else {
            let zeros = 0;
            if (axis === 0) {
                for (let c = 1; c <= n; c++) if (grid[idx][c] === 0) zeros++;
            } else {
                for (let r = 1; r <= m; r++) if (grid[r][idx] === 0) zeros++;
            }
            out.push(zeros);
        }
    }
    return out;
}
