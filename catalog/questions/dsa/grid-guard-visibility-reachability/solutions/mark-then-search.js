function canReach(grid, targetRow, targetCol) {
    const n = grid.length, m = grid[0].length;
    const seen = Array.from({length: n}, () => new Array(m).fill(false));
    const dr = [1, -1, 0, 0];
    const dc = [0, 0, 1, -1];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < m; c++) {
            if (grid[r][c] !== 2) continue;
            for (let d = 0; d < 4; d++) {
                let rr = r + dr[d], cc = c + dc[d];
                while (rr >= 0 && rr < n && cc >= 0 && cc < m && grid[rr][cc] === 0) {
                    seen[rr][cc] = true;
                    rr += dr[d];
                    cc += dc[d];
                }
            }
        }
    }
    const safe = (r, c) => grid[r][c] === 0 && !seen[r][c];
    if (!safe(targetRow, targetCol)) return false;
    const visited = Array.from({length: n}, () => new Array(m).fill(false));
    const queue = [];
    for (const [r, c] of [[0, 0], [0, m - 1], [n - 1, 0], [n - 1, m - 1]]) {
        if (safe(r, c) && !visited[r][c]) {
            visited[r][c] = true;
            queue.push([r, c]);
        }
    }
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        if (r === targetRow && c === targetCol) return true;
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && !visited[nr][nc] && safe(nr, nc)) {
                visited[nr][nc] = true;
                queue.push([nr, nc]);
            }
        }
    }
    return false;
}
