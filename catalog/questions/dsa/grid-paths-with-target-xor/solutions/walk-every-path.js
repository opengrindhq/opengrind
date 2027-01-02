/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function countPathsWithXorValue(grid, k) {
    const MOD = 1000000007;
    const m = grid.length;
    const n = grid[0].length;
    let count = 0;
    // Each entry is a cell to walk next and the XOR of the path up to, but not including, it.
    const stack = [[0, 0, 0]];
    while (stack.length > 0) {
        const [i, j, before] = stack.pop();
        const soFar = before ^ grid[i][j];
        if (i === m - 1 && j === n - 1) {
            const value = soFar;
            if (value === k) count++;
            continue;
        }
        if (i + 1 < m) stack.push([i + 1, j, soFar]);
        if (j + 1 < n) stack.push([i, j + 1, soFar]);
    }
    return count % MOD;
}
