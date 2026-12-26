function maxCount(m, n, ops) {
    const grid = Array.from({ length: m }, () => new Array(n).fill(0));
    for (const [a, b] of ops) {
        for (let r = 0; r < a; r++) {
            for (let c = 0; c < b; c++) {
                grid[r][c] += 1;
            }
        }
    }
    let most = 0;
    let count = 0;
    for (const row of grid) {
        for (const value of row) {
            if (value > most) {
                most = value;
                count = 0;
            }
            if (value === most) {
                count += 1;
            }
        }
    }
    return count;
}
