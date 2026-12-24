function closedIsland(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));
    let count = 0;

    const flood = (r0, c0) => {
        seen[r0][c0] = true;
        const stack = [[r0, c0]];
        while (stack.length > 0) {
            const [y, x] = stack.pop();
            // Land on one of its four sides that has no mark yet is part of the same island.
            const joined = [[y - 1, x], [y + 1, x], [y, x - 1], [y, x + 1]].filter(([ny, nx]) =>
                ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] === 0 && !seen[ny][nx]);
            for (const [ny, nx] of joined) {
                seen[ny][nx] = true;
                stack.push([ny, nx]);
            }
        }
    };

    // An island that touches the edge is never closed, so mark all of those first.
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
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 0 && !seen[r][c]) {
                count++;
                flood(r, c);
            }
        }
    }
    return count;
}
