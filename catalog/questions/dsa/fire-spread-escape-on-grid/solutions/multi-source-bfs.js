function escapeTime(grid, x, y) {
    const n = grid.length, m = grid[0].length;
    const never = n * m + 1;
    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    // The fire time of every cell: the second it catches fire, or never.
    const fire = grid.map((row) => row.map((v) => (v === 0 ? 0 : never)));
    const queue = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < m; c++) {
            if (grid[r][c] === 0) queue.push([r, c]);
        }
    }
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && fire[nr][nc] === never) {
                fire[nr][nc] = fire[r][c] + 1;
                queue.push([nr, nc]);
            }
        }
    }

    // The person's search: a cell is entered only when the arrival is before its fire time.
    const dist = grid.map((row) => row.map(() => -1));
    dist[x][y] = 0;
    const walk = [[x, y]];
    for (let head = 0; head < walk.length; head++) {
        const [r, c] = walk[head];
        const onEdge = r === 0 || r === n - 1 || c === 0 || c === m - 1;
        const isCorner = (r === 0 || r === n - 1) && (c === 0 || c === m - 1);
        if (onEdge && !isCorner) return dist[r][c];
        const arrival = dist[r][c] + 1;
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] === -1 && arrival < fire[nr][nc]) {
                dist[nr][nc] = arrival;
                walk.push([nr, nc]);
            }
        }
    }
    return -1;
}
