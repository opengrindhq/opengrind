function alternatingRings(n, m) {
    const grid = Array.from({ length: n }, () => new Array(m).fill(''));
    for (let ring = 0; ring < Math.floor((Math.min(n, m) + 1) / 2); ring++) {
        const bottom = n - 1 - ring;
        const right = m - 1 - ring;
        const ch = ring % 2 === 0 ? 'X' : '0';
        for (let i = ring; i <= bottom; i++) {
            for (let j = ring; j <= right; j++) {
                grid[i][j] = ch;
            }
        }
    }
    return grid;
}
