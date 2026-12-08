function shortestPathToFood(grid) {
    const m = grid.length, n = grid[0].length;
    const dist = Array.from({length: m}, () => new Array(n).fill(-1));
    const line = [];
    let head = 0;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === '*') {
                dist[r][c] = 0;
                line.push([r, c]);
            }
        }
    }
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    while (head < line.length) {
        const [r, c] = line[head++];
        if (grid[r][c] === '#') return dist[r][c];
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && dist[nr][nc] === -1 && grid[nr][nc] !== 'X') {
                dist[nr][nc] = dist[r][c] + 1;
                line.push([nr, nc]);
            }
        }
    }
    return -1;
}
