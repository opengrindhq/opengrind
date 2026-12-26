function findMaxFish(grid) {
    const m = grid.length, n = grid[0].length;
    const visited = Array.from({ length: m }, () => new Array(n).fill(false));
    let best = 0;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            const fresh = grid[r][c] > 0 && !visited[r][c]; // water that no walk has reached yet
            if (!fresh) continue;
            visited[r][c] = true;
            const waiting = [[r, c]];
            let total = 0;
            // The loop moves along the list instead of shifting it, so taking a cell off is constant work.
            for (let i = 0; i < waiting.length; i++) {
                const [y, x] = waiting[i];
                total += grid[y][x];
                for (const [dr, dc] of [[-1, 0], [1, 0], [0, -1], [0, 1]]) {
                    const ny = y + dr, nx = x + dc;
                    if (ny >= 0 && ny < m && nx >= 0 && nx < n && grid[ny][nx] > 0 && !visited[ny][nx]) {
                        visited[ny][nx] = true;
                        waiting.push([ny, nx]);
                    }
                }
            }
            best = Math.max(best, total);
        }
    }
    return best;
}
