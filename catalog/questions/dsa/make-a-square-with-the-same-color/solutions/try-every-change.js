function canMakeSquare(grid) {
    // These nine changes cover making no change too: a square that is already one color
    // survives a change to any cell outside it.
    for (let cell = 0; cell < 9; cell++) {
        const row = Math.floor(cell / 3), col = cell % 3;
        const before = grid[row][col];
        const after = before === 'B' ? 'W' : 'B';
        const changed = grid.map((line) => [...line]);
        changed[row][col] = after;
        for (let top = 0; top < 2; top++) {
            for (let left = 0; left < 2; left++) {
                const color = changed[top][left];
                const same = changed[top][left + 1] === color
                    && changed[top + 1][left] === color
                    && changed[top + 1][left + 1] === color;
                if (same) return true;
            }
        }
    }
    return false;
}
