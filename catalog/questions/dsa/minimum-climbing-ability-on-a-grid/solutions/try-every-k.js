function minClimbingAbility(grid, startRow, startCol, endRow, endCol) {
    const rows = grid.length;
    const cols = grid[0].length;

    // Marks the cells the climber can get to with ability k. It stops once it takes the end.
    const reach = (k) => {
        const reached = Array.from({length: rows}, () => new Array(cols).fill(false));
        const waiting = [];
        const visit = (nr, nc) => {
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) return;
            if (grid[nr][nc] !== '.' || reached[nr][nc]) return;
            reached[nr][nc] = true;
            waiting.push([nr, nc]);
        };
        visit(startRow, startCol);
        for (let head = 0; head < waiting.length; head++) {
            const [r, c] = waiting[head];
            if (r === endRow && c === endCol) break;
            visit(r + 1, c);
            visit(r - 1, c);
            visit(r, c + 1);
            visit(r, c - 1);
            // A jump of 1 is the step up, so jumps land from row r - 2 up to row top.
            const top = Math.max(r - k, 0);
            for (let nr = top; nr < r - 1; nr++) visit(nr, c);
        }
        return reached;
    };

    for (let k = 0; k < rows; k++) {
        const reached = reach(k);
        if (reached[endRow][endCol]) return k;
    }
    return -1;
}
