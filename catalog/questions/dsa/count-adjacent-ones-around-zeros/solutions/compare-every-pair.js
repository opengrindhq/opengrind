function countAdjacentOnes(grid) {
    const n = grid.length, m = grid[0].length;
    const zeros = [], ones = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < m; c++) {
            if (grid[r][c] === 0) zeros.push([r, c]);
            else ones.push([r, c]);
        }
    }
    let total = 0;
    for (let i = 0; i < zeros.length; i++) {
        for (let j = 0; j < ones.length; j++) {
            const [r1, c1] = zeros[i];
            const [r2, c2] = ones[j];
            const down = Math.abs(r1 - r2);
            const across = Math.abs(c1 - c2);
            const gap = down + across;
            if (gap === 1) total++;
        }
    }
    return total;
}
