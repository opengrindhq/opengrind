/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function numberOfPaths(grid, k) {
    const MOD = 1000000007;
    const m = grid.length;
    const n = grid[0].length;
    let above = null;
    for (let i = 0; i < m; i++) {
        const row = [];
        let left = null;
        for (let j = 0; j < n; j++) {
            const shift = grid[i][j] % k;
            const counts = new Array(k).fill(0);
            if (i === 0 && j === 0) {
                counts[shift] = 1;
            } else {
                for (const source of [i > 0 ? above[j] : null, j > 0 ? left : null]) {
                    if (source === null) continue;
                    for (let r = 0; r < k; r++) {
                        const t = (r + shift) % k;
                        counts[t] = (counts[t] + source[r]) % MOD;
                    }
                }
            }
            row.push(counts);
            left = counts;
        }
        above = row;
    }
    return above[n - 1][0];
}
