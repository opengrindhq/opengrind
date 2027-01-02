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
    const blocks = n % 2 === 1 ? [[0]] : [[0, 2], [3, 1]];
    const m = n / blocks.length;
    const small = n % 4 !== 0 ? siamese(m) : [];
    const grid = [];
    for (let i = 0; i < n; i++) {
        grid.push([]);
        for (let j = 0; j < n; j++) {
            if (n % 4 === 0) grid[i].push(i * n + j + 1);
            else grid[i].push(small[i % m][j % m] + blocks[Math.floor(i / m)][Math.floor(j / m)] * m * m);
        }
    }
    if (n % 4 === 0) {
        for (let i = 0; i < n; i++) {
            for (let j = 0; j < n; j++) {
                if ((i % 4 === 0 || i % 4 === 3) === (j % 4 === 0 || j % 4 === 3))
                    grid[i][j] = n * n + 1 - grid[i][j];
            }
        }
        return grid;
    }
    if (n % 2 === 1) return grid;
    const k = (n - 2) / 4;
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
