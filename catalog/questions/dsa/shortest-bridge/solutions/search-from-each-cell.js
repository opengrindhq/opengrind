function shortestBridge(grid) {
    const n = grid.length;
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    let sr = -1, sc = -1;
    for (let r = 0; r < n && sr < 0; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] === 1) {
                sr = r;
                sc = c;
                break;
            }
        }
    }
    // Collect the first island.
    const mine = Array.from({ length: n }, () => new Array(n).fill(false));
    mine[sr][sc] = true;
    const island = [[sr, sc]];
    const stack = [[sr, sc]];
    while (stack.length > 0) {
        const [r, c] = stack.pop();
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] === 1 && !mine[nr][nc]) {
                mine[nr][nc] = true;
                island.push([nr, nc]);
                stack.push([nr, nc]);
            }
        }
    }
    let best = -1;
    for (const origin of island) {
        // A separate search from this one cell, through water only, stopping at the first step onto the other island.
        const seen = Array.from({ length: n }, () => new Array(n).fill(false));
        seen[origin[0]][origin[1]] = true;
        const queue = [[origin[0], origin[1], 0]];
        let head = 0;
        let found = -1;
        while (head < queue.length && found < 0) {
            const [r, c, flips] = queue[head++];
            for (const [dr, dc] of dirs) {
                const nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= n || nc < 0 || nc >= n || mine[nr][nc] || seen[nr][nc]) continue;
                if (grid[nr][nc] === 1) {
                    found = flips;
                    break;
                }
                seen[nr][nc] = true;
                queue.push([nr, nc, flips + 1]);
            }
        }
        if (found >= 0 && (best < 0 || found < best)) best = found;
    }
    return best;
}
