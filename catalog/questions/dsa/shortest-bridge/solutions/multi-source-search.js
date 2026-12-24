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
    // flips holds the water cells changed to reach a cell, or -1 before it is reached.
    const flips = Array.from({ length: n }, () => new Array(n).fill(-1));
    flips[sr][sc] = 0;
    const queue = [[sr, sc]];
    // Collect the first island: every one of its cells joins the queue at 0.
    const stack = [[sr, sc]];
    while (stack.length > 0) {
        const [r, c] = stack.pop();
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < n && grid[nr][nc] === 1 && flips[nr][nc] < 0) {
                flips[nr][nc] = 0;
                queue.push([nr, nc]);
                stack.push([nr, nc]);
            }
        }
    }
    // Grow outward from the whole island at once. Each water cell entered costs one flip.
    let head = 0;
    while (head < queue.length) {
        const [r, c] = queue[head++];
        for (const [dr, dc] of dirs) {
            const nr = r + dr, nc = c + dc;
            if (nr < 0 || nr >= n || nc < 0 || nc >= n || flips[nr][nc] >= 0) continue;
            if (grid[nr][nc] === 1) return flips[r][c];
            flips[nr][nc] = flips[r][c] + 1;
            queue.push([nr, nc]);
        }
    }
    return -1;
}
