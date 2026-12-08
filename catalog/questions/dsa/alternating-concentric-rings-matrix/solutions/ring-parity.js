function alternatingRings(n, m) {
    const grid = [];
    for (let i = 0; i < n; i++) {
        const row = [];
        for (let j = 0; j < m; j++) {
            const ring = Math.min(i, j, n - 1 - i, m - 1 - j);
            row.push(ring % 2 === 0 ? 'X' : '0');
        }
        grid.push(row);
    }
    return grid;
}
