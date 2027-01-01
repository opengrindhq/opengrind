function alternatingRings(n, m) {
    const grid = Array.from({ length: n }, () => new Array(m).fill(''));
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            const up = i, down = n - 1 - i;
            const left = j, right = m - 1 - j;
            const ring = Math.min(up, down, left, right);
            grid[i][j] = ring % 2 === 0 ? 'X' : '0';
        }
    }
    return grid;
}
