function longestLine(mat) {
    const m = mat.length;
    const n = mat[0].length;
    // Each table holds, for every cell, the run of ones that ends at that cell in one direction.
    const across = Array.from({ length: m }, () => new Array(n).fill(0));
    const down = Array.from({ length: m }, () => new Array(n).fill(0));
    const downRight = Array.from({ length: m }, () => new Array(n).fill(0));
    const downLeft = Array.from({ length: m }, () => new Array(n).fill(0));
    let best = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (mat[i][j] !== 1) continue;
            across[i][j] = (j > 0 ? across[i][j - 1] : 0) + 1;
            down[i][j] = (i > 0 ? down[i - 1][j] : 0) + 1;
            downRight[i][j] = (i > 0 && j > 0 ? downRight[i - 1][j - 1] : 0) + 1;
            downLeft[i][j] = (i > 0 && j + 1 < n ? downLeft[i - 1][j + 1] : 0) + 1;
            best = Math.max(best, across[i][j], down[i][j], downRight[i][j], downLeft[i][j]);
        }
    }
    return best;
}
