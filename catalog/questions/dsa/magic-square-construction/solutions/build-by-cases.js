function siamese(m) {
    const grid = Array.from({ length: m }, () => new Array(m).fill(0));
    let r = 0, c = Math.floor(m / 2);
    for (let v = 1; v <= m * m; v++) {
        grid[r][c] = v;
        let nr = (r - 1 + m) % m, nc = (c + 1) % m;
        if (grid[nr][nc]) {
            nr = (r + 1) % m;
            nc = c;
        }
        r = nr;
        c = nc;
    }
    return grid;
}

function magicSquare(n) {
    if (n === 2) return [];
    if (n % 2 === 1) return siamese(n);
    if (n % 4 === 0) {
        const grid = Array.from({ length: n }, (_, i) =>
            Array.from({ length: n }, (_, j) => i * n + j + 1));
        for (let i = 0; i < n; i++) {
            for (let j = 0; j < n; j++) {
                if ((i % 4 === 0 || i % 4 === 3) === (j % 4 === 0 || j % 4 === 3))
                    grid[i][j] = n * n + 1 - grid[i][j];
            }
        }
        return grid;
    }
    const m = n / 2, k = (n - 2) / 4;
    const a = siamese(m);
    const grid = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < m; j++) {
            grid[i][j] = a[i][j];
            grid[i][j + m] = a[i][j] + 2 * m * m;
            grid[i + m][j] = a[i][j] + 3 * m * m;
            grid[i + m][j + m] = a[i][j] + m * m;
        }
    }
    for (let i = 0; i < m; i++) {
        const mid = Math.floor(m / 2);
        const lo = i === mid ? 1 : 0;
        const hi = i === mid ? k : k - 1;
        for (let j = 0; j < n; j++) {
            if ((j >= lo && j <= hi) || j >= n - k + 1)
                [grid[i][j], grid[i + m][j]] = [grid[i + m][j], grid[i][j]];
        }
    }
    return grid;
}
