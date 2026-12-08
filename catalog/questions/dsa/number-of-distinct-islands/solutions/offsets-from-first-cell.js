/**
 * @param {number[][]} grid
 * @return {number}
 */
function countDistinctIslands(grid) {
    const n = grid.length, m = grid[0].length;
    const seen = Array.from({ length: n }, () => new Array(m).fill(false));
    const shapes = new Set();
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            if (grid[i][j] !== 1 || seen[i][j]) continue;
            const shape = [];
            const stack = [[i, j]];
            seen[i][j] = true;
            while (stack.length > 0) {
                const [r, c] = stack.pop();
                shape.push([r - i, c - j]);
                for (const [nr, nc] of [[r + 1, c], [r - 1, c], [r, c + 1], [r, c - 1]]) {
                    if (nr >= 0 && nr < n && nc >= 0 && nc < m && grid[nr][nc] === 1 && !seen[nr][nc]) {
                        seen[nr][nc] = true;
                        stack.push([nr, nc]);
                    }
                }
            }
            shape.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
            shapes.add(shape.map((p) => p.join(",")).join(";"));
        }
    }
    return shapes.size;
}
