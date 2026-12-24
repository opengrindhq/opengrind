function shortestPathToFood(grid) {
    const m = grid.length, n = grid[0].length;
    let best = -1;
    const seen = Array.from({length: m}, () => new Array(n).fill(false));
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];

    function walk(r, c, steps) {
        if (grid[r][c] === '#') {
            if (best === -1 || steps < best) best = steps;
            return;
        }
        seen[r][c] = true;
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < m && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] !== 'X') {
                walk(nr, nc, steps + 1);
            }
        }
        seen[r][c] = false;  // another route may need this cell
    }

    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === '*') walk(r, c, 0);
        }
    }
    return best;
}
