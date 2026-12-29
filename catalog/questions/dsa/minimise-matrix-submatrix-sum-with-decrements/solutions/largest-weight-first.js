function countBlocks(mat) {
    const n = mat.length, m = mat[0].length;
    const cells = [];
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            const starts = (i + 1) * (j + 1);  // cells that can be a block's top-left corner
            const ends = (n - i) * (m - j);    // cells that can be its bottom-right corner
            const blocks = starts * ends;      // blocks that hold this cell
            cells.push([blocks, mat[i][j]]);
        }
    }
    return cells;
}

function minSubmatrixSum(mat, k) {
    const MOD = 1000000007;
    const cells = countBlocks(mat);
    let total = 0;
    for (const [w, v] of cells) {
        const share = (w % MOD) * v;
        total = (total + share) % MOD;
    }
    cells.sort((a, b) => b[0] - a[0]);
    let left = k;
    for (const [w, v] of cells) {
        if (left === 0) break;
        const d = Math.min(v, left);
        left -= d;
        const saved = d * w;
        total = ((total - saved % MOD) % MOD + MOD) % MOD;
    }
    return total;
}
