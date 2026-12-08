function findMaxFish(grid) {
    const m = grid.length;
    const n = grid[0].length;
    const visited = Array.from({ length: m }, () => new Array(n).fill(false));

    function dfs(r, c) {
        if (r < 0 || r >= m || c < 0 || c >= n || grid[r][c] === 0 || visited[r][c]) {
            return 0;
        }
        visited[r][c] = true;
        let total = grid[r][c];
        const dirs = [[-1, 0], [1, 0], [0, -1], [0, 1]];
        for (const [dr, dc] of dirs) {
            total += dfs(r + dr, c + dc);
        }
        return total;
    }

    let best = 0;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (grid[r][c] > 0 && !visited[r][c]) {
                best = Math.max(best, dfs(r, c));
            }
        }
    }
    return best;
}
