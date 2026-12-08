function minSubmatrixSum(mat, k) {
    const MOD = 1000000007;
    const n = mat.length, m = mat[0].length;
    const cells = [];
    let total = 0;
    for (let i = 0; i < n; i++) {
        const rowW = (i + 1) * (n - i);
        for (let j = 0; j < m; j++) {
            const w = rowW * (j + 1) * (m - j);
            cells.push([w, mat[i][j]]);
            total = (total + (w % MOD) * mat[i][j]) % MOD;
        }
    }
    cells.sort((a, b) => b[0] - a[0]);
    let left = k;
    for (const [w, v] of cells) {
        if (left === 0) break;
        const d = Math.min(v, left);
        total = (((total - (d * w) % MOD) % MOD) + MOD) % MOD;
        left -= d;
    }
    return total;
}
