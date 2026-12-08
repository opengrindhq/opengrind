function closedIsland(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));

    const flood = (r0, c0) => {
        seen[r0][c0] = true;
        const pending = [[r0, c0]];
        while (pending.length > 0) {
            const [r, c] = pending.pop();
            for (const [dr, dc] of [[-1, 0], [1, 0], [0, -1], [0, 1]]) {
                const nr = r + dr;
                const nc = c + dc;
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] === 0 && !seen[nr][nc]) {
                    seen[nr][nc] = true;
                    pending.push([nr, nc]);
                }
            }
        }
    };

    // Land that touches the edge is never closed, so mark all of it first.
    for (let r = 0; r < rows; r++) {
        for (const c of [0, cols - 1]) {
            if (grid[r][c] === 0 && !seen[r][c]) flood(r, c);
        }
    }
    for (let c = 0; c < cols; c++) {
        for (const r of [0, rows - 1]) {
            if (grid[r][c] === 0 && !seen[r][c]) flood(r, c);
        }
    }

    // Whatever land is still unmarked is closed: one flood per island.
    let count = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 0 && !seen[r][c]) {
                flood(r, c);
                count++;
            }
        }
    }
    return count;
}
