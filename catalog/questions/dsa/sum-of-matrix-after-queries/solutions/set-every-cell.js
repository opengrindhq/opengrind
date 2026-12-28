/**
 * @param {number} n
 * @param {number[][]} queries
 * @return {number}
 */
function matrixSumQueries(n, queries) {
    const grid = Array.from({ length: n }, () => new Array(n).fill(0));
    for (const [kind, index, value] of queries) {
        if (kind === 0) {
            for (let c = 0; c < n; c++) grid[index][c] = value;
        } else {
            for (let r = 0; r < n; r++) grid[r][index] = value;
        }
    }
    let total = 0;
    for (const row of grid) {
        for (const cell of row) total += cell;
    }
    return total;
}
