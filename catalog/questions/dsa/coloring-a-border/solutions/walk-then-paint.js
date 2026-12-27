function colorBorder(grid, row, col, color) {
    const m = grid.length, n = grid[0].length;
    const start = grid[row][col];
    const seen = Array.from({ length: m }, () => new Array(n).fill(false));
    const border = [];
    const queue = [[row, col]];
    seen[row][col] = true;
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        const sides = []; // the color above, below, left and right; 0 is off the grid
        for (const [nr, nc] of [[r - 1, c], [r + 1, c], [r, c - 1], [r, c + 1]]) {
            const side = nr >= 0 && nr < m && nc >= 0 && nc < n ? grid[nr][nc] : 0;
            sides.push(side);
            if (side === start && !seen[nr][nc]) {
                seen[nr][nc] = true;
                queue.push([nr, nc]);
            }
        }
        const same = sides.filter((side) => side === start).length;
        if (same < 4) border.push([r, c]);
    }
    // Paint only after the walk, so every check above saw the original colors.
    for (const [i, j] of border) grid[i][j] = color;
    return grid;
}
