function countPaths(grid, k) {
    const MOD = 1000000007;
    const n = grid.length, m = grid[0].length;
    let prev = Array.from({length: m}, () => new Array(k + 1).fill(0));
    for (let i = 0; i < n; i++) {
        const cur = Array.from({length: m}, () => new Array(k + 1).fill(0));
        for (let j = 0; j < m; j++) {
            const c = grid[i][j];
            if (c > k) continue;
            if (i === 0 && j === 0) {
                cur[j][c] = 1;
                continue;
            }
            const add = (src) => {
                for (let s = 0; s + c <= k; s++) {
                    cur[j][s + c] = (cur[j][s + c] + src[s]) % MOD;
                }
            };
            if (i > 0) add(prev[j]);
            if (j > 0) add(cur[j - 1]);
        }
        prev = cur;
    }
    return prev[m - 1][k];
}
