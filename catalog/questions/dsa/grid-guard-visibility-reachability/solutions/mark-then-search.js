function canReach(grid, targetRow, targetCol) {
    const n = grid.length, m = grid[0].length;
    const ways = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    const seen = Array.from({length: n}, () => new Array(m).fill(false));
    // Each guard walks outward in four directions until something stops its sight.
    const guards = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < m; c++) {
            if (grid[r][c] === 2) guards.push([r, c]);
        }
    }
    for (const [gr, gc] of guards) {
        for (const [dr, dc] of ways) {
            let rr = gr + dr, cc = gc + dc;
            while (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] === 0) {
                seen[rr][cc] = true;
                rr += dr;
                cc += dc;
            }
        }
    }
    const safe = (r, c) => grid[r][c] === 0 && !seen[r][c];
    // Enter at every safe corner and spread over safe cells only.
    if (!safe(targetRow, targetCol)) return false;
    const visited = Array.from({length: n}, () => new Array(m).fill(false));
    const queue = [];
    for (const [row, col] of [[0, 0], [0, m - 1], [n - 1, 0], [n - 1, m - 1]]) {
        if (safe(row, col) && !visited[row][col]) {
            visited[row][col] = true;
            queue.push([row, col]);
        }
    }
    // A moving head takes cells off the front without shifting the array.
    for (let head = 0; head < queue.length; head++) {
        const [row, col] = queue[head];
        if (row === targetRow && col === targetCol) return true;
        const added = [];
        for (const [down, right] of ways) {
            const nr = row + down, nc = col + right;
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && !visited[nr][nc] && safe(nr, nc)) {
                visited[nr][nc] = true;
                added.push([nr, nc]);
            }
        }
        queue.push(...added);
    }
    return false;
}
