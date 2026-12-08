/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxProductPath(grid) {
    const MOD = 1000000007n;
    const m = grid.length, n = grid[0].length;
    // best and worst: the largest and the smallest product of any path that reaches each cell.
    // Products reach far past 2^53, so they are BigInt.
    const best = [], worst = [];
    for (let r = 0; r < m; r++) {
        best.push(new Array(n).fill(0n));
        worst.push(new Array(n).fill(0n));
        for (let c = 0; c < n; c++) {
            const v = BigInt(grid[r][c]);
            if (r === 0 && c === 0) {
                best[r][c] = v;
                worst[r][c] = v;
                continue;
            }
            // A negative number swaps the order, so the largest product can come from the smallest one before it.
            const products = [];
            if (r > 0) products.push(v * best[r - 1][c], v * worst[r - 1][c]);
            if (c > 0) products.push(v * best[r][c - 1], v * worst[r][c - 1]);
            best[r][c] = products.reduce((a, b) => (a > b ? a : b));
            worst[r][c] = products.reduce((a, b) => (a < b ? a : b));
        }
    }
    const result = best[m - 1][n - 1];
    if (result < 0n) return -1;
    return Number(result % MOD);
}
