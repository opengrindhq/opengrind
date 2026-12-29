/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimizeInconvenience(grid) {
    const n = grid.length;
    let best = largest(distances(grid));
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === 0) {
                grid[r][c] = 1;
                best = Math.min(best, largest(distances(grid)));
                grid[r][c] = 0;
            }
        }
    }
    return best;
}

function distances(grid) {
    const n = grid.length;
    const dist = grid.map(row => row.map(v => (v === 1 ? 0 : -1)));
    const queue = [];
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (dist[r][c] === 0) queue.push([r, c]);
        }
    }
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        for (let dr = -1; dr <= 1; dr++) {
            for (let dc = -1; dc <= 1; dc++) {
                const nr = r + dr, nc = c + dc;
                if (nr >= 0 && nr < n && nc >= 0 && nc < n && dist[nr][nc] < 0) {
                    dist[nr][nc] = dist[r][c] + 1;
                    queue.push([nr, nc]);
                }
            }
        }
    }
    return dist;
}

function largest(dist) {
    let most = 0;
    for (const row of dist) {
        for (const d of row) most = Math.max(most, d);
    }
    return most;
}
