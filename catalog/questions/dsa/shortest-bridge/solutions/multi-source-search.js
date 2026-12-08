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
    // Collect the first island; every one of its cells starts the search at distance zero.
    const seen = Array.from({ length: n }, () => new Array(n).fill(false));
    const stack = [[sr, sc]];
    seen[sr][sc] = true;
    const front = [];
    let head = 0;
    while (stack.length > 0) {
        const [r, c] = stack.pop();
        front.push([r, c, 0]);
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && !seen[nr][nc] && grid[nr][nc] === 1) {
                seen[nr][nc] = true;
                stack.push([nr, nc]);
            }
        }
    }
    while (head < front.length) {
        const [r, c, d] = front[head++];
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= n || nc < 0 || nc >= n || seen[nr][nc]) continue;
            if (grid[nr][nc] === 1) return d;
            seen[nr][nc] = true;
            front.push([nr, nc, d + 1]);
        }
    }
    return -1;
}
