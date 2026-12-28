/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxProductPath(grid) {
    const m = grid.length, n = grid[0].length;
    // Products can pass 2^53, so they are BigInt.
    let best = null;

    function walk(r, c, product) {
        // product: the numbers on this path so far, multiplied together, this cell counted.
        const finish = r === m - 1 && c === n - 1;
        if (finish) {
            if (best === null || product > best) best = product;
            return;
        }
        if (r + 1 < m) walk(r + 1, c, product * BigInt(grid[r + 1][c]));
        if (c + 1 < n) walk(r, c + 1, product * BigInt(grid[r][c + 1]));
    }

    walk(0, 0, BigInt(grid[0][0]));
    const result = best < 0n ? -1 : Number(best % 1000000007n);
    return result;
}
