function escapeTime(grid, x, y) {
    const n = grid.length, m = grid[0].length;
    const never = n * m + 1;
    const burning = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < m; c++) {
            if (grid[r][c] === 0) burning.push([r, c]);
        }
    }

    // Nothing blocks the fire, so a cell's fire time is the number of steps to the nearest burning cell.
    function fireTime(r, c) {
        if (burning.length === 0) return never;
        const away = burning.map(([br, bc]) => Math.abs(r - br) + Math.abs(c - bc));
        return away.reduce((a, b) => Math.min(a, b));
    }

    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    const dist = grid.map((row) => row.map(() => -1));
    dist[x][y] = 0;
    const queue = [[x, y]];
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        const onEdge = r === 0 || r === n - 1 || c === 0 || c === m - 1;
        const isCorner = (r === 0 || r === n - 1) && (c === 0 || c === m - 1);
        if (onEdge && !isCorner) return dist[r][c];
        const arrival = dist[r][c] + 1;
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] === -1 && arrival < fireTime(nr, nc)) {
                dist[nr][nc] = arrival;
                queue.push([nr, nc]);
            }
        }
    }
    return -1;
}
