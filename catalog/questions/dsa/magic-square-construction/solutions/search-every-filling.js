function magicSquare(n) {
    const total = n * (n * n + 1) / 2;
    const grid = Array.from({ length: Math.max(n, 0) }, () => new Array(n).fill(0));
    const used = new Array(n * n + 1).fill(false);

    function fits(r, c) {
        let row = 0, column = 0, falling = 0, rising = 0;
        for (let i = 0; i < n; i++) {
            row += grid[r][i];
            column += grid[i][c];
            falling += grid[i][i];
            rising += grid[i][n - 1 - i];
        }
        if (c === n - 1 && row !== total) return false;
        if (r === n - 1) {
            if (column !== total) return false;
            if (c === 0 && rising !== total) return false;
            if (c === n - 1 && falling !== total) return false;
        }
        return true;
    }

    function place(cell) {
        const r = Math.floor(cell / n), c = cell % n;
        for (let value = 1; value <= n * n; value++) {
            if (used[value]) continue;
            grid[r][c] = value;
            used[value] = true;
            if (fits(r, c)) {
                if (c === n - 1) {
                    const fullRows = r + 1;
                    if (fullRows === n) return true;
                }
                if (place(cell + 1)) return true;
            }
            used[value] = false;
            grid[r][c] = 0;
        }
        return false;
    }

    return place(0) ? grid : [];
}
