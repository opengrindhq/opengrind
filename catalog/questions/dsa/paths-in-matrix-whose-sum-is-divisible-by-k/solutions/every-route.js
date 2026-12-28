/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function numberOfPaths(grid, k) {
    const MOD = 1000000007;
    const m = grid.length;
    const n = grid[0].length;
    let count = 0;
    // Each entry is a cell to walk next and the sum of the route up to, but not including, it.
    const stack = [[0, 0, 0]];
    while (stack.length > 0) {
        const [i, j, before] = stack.pop();
        const total = before + grid[i][j];
        if (i === m - 1 && j === n - 1) {
            const leftOver = total % k;
            if (leftOver === 0) count++;
            continue;
        }
        if (i + 1 < m) stack.push([i + 1, j, total]);
        if (j + 1 < n) stack.push([i, j + 1, total]);
    }
    return count % MOD;
}
