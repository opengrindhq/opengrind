function colorBorder(grid, row, col, color) {
    const m = grid.length, n = grid[0].length;
    const start = grid[row][col];
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    const seen = Array.from({ length: m }, () => new Array(n).fill(false));
    const border = [];
    const queue = [[row, col]];
    seen[row][col] = true;
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        let onBorder = false;
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= m || nc < 0 || nc >= n || grid[nr][nc] !== start) {
                onBorder = true;
            } else if (!seen[nr][nc]) {
                seen[nr][nc] = true;
                queue.push([nr, nc]);
            }
        }
        if (onBorder) border.push([r, c]);
    }
    for (const [r, c] of border) grid[r][c] = color;
    return grid;
}
