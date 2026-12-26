/**
 * @param {number[][]} grid
 * @return {number}
 */
function countDistinctIslands(grid) {
    const m = grid.length, n = grid[0].length;
    const seen = Array.from({length: m}, () => new Array(n).fill(false));
    const shapes = new Set();
    const di = [1, -1, 0, 0], dj = [0, 0, 1, -1];
    for (let si = 0; si < m; si++) {
        for (let sj = 0; sj < n; sj++) {
            if (grid[si][sj] !== 1 || seen[si][sj]) continue;
            seen[si][sj] = true;
            const cells = [];
            const stack = [[si, sj]];
            while (stack.length > 0) {
                const [i, j] = stack.pop();
                cells.push([i, j]);
                for (let d = 0; d < 4; d++) {
                    const ni = i + di[d], nj = j + dj[d];
                    if (ni >= 0 && ni < m && nj >= 0 && nj < n && grid[ni][nj] === 1 && !seen[ni][nj]) {
                        seen[ni][nj] = true;
                        stack.push([ni, nj]);
                    }
                }
            }
            const name = shapeKey(cells);
            shapes.add(name);
        }
    }
    return shapes.size;
}

// The smallest key of the eight copies. Each copy is slid so its smallest row and column are 0.
function shapeKey(cells) {
    let best = null;
    for (let swap = 0; swap < 2; swap++) {
        for (const sx of [1, -1]) {
            for (const sy of [1, -1]) {
                const moved = cells.map(([x, y]) => (swap ? [y * sx, x * sy] : [x * sx, y * sy]));
                const loX = Math.min(...moved.map((p) => p[0]));
                const loY = Math.min(...moved.map((p) => p[1]));
                const key = moved.map(([a, b]) => `${a - loX},${b - loY}`).sort().join(";");
                if (best === null || key < best) best = key;
            }
        }
    }
    return best;
}
